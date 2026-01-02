using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Protocols.ModbusWrappers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class FIO2_Socket_Strategy : FIO_ECU_Socket_Tx_Strategy
    {
        protected new FIO2DataManager _DataManager { get { return (FIO2DataManager)BaseDataMan; } }

        public class ModbusListHelper
        {
            //Publics
            //public List<OutType> LoggedEntitiesType()
            //{
            //    return LoggedEntities().Select(t => t.otGrandezza).ToList();
            //}
            public IEnumerable<FioLogParameters.VartabElement> LoggedEntities()
            {
                return VartabLoggedIndex.Where(t => t != 0).Select(t => VartabTemplate[t]);
            }
            public TimeSpan SamplingTime;
            public int? Count;

            public ModbusListHelper(FIO_ECUProtocol protocollo, FIOChannel Canale, uint Progressivo)
            {
                VartabTemplate = FioLogParameters.vartabTemplateFIO2;
                this.protocollo = protocollo;
                FioLogicalObject x = new FioLogicalObject(FIOModule.FIO2, Progressivo, FIODatabaseType.Logger, 0);
                SlaveModbusAddress = protocollo.SlaveModbusAddress(x);
                this.Canale = Canale;
                this.Progressivo = Progressivo;
                //Valori in USO nel FIO2
                CONFIG_REGISTERS = 28;    //Sceso da 29 a 26 per consentire la lettura del 4° Logger (statistico) del FIO2: la lettura di troppi parametri genera un ILLEGAL DATA ADDRESS, passato a 28 per leggere lo stato
                PARAMETERS_QUANTITY = 15;
                CONFIG_PARAMETERS_START_INDEX = 16;
                START_READ_WINDOW_POSITION = 1000;
                RECORD_HEADER_REGISTERS = 3;
            }

            public bool SetupHelper()
            {
                #region Lettura info di base del Logger per stampa su LOG e per determinare i parametri programmati

                //Lettura unica di tutte le grandezze caratterizzanti il LOG
                LoggerManager.Debug("ID {0} - Reading Logger information ({1}°)", sHeaderLog, Progressivo);
                byte[] rxBuffer;
                try
                {
                    rxBuffer = protocollo.ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.StoredRecords, Canale, Progressivo), CONFIG_REGISTERS, true);
                }
                catch (Exception ex)
                {
                    LoggerManager.Warn("ID {0} - Exception requesting info from module: {1}, log element #{2} ({3})", sHeaderLog, Canale, Progressivo, ex.Message);
                    //Ready = false;
                    return false;
                }
                ushort usValue;
                bool LoggerActive;
                //Stato del LOGGER
                FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out usValue);
                LoggerActive = (usValue != 0);
                //Numero di record in memoria  + 2 * 2 da qui in poi

                FIO_ECUDataManager.EstraiValore(rxBuffer, 4, out usValue);
                Count = usValue;
                //Periodo di campionamento
                FIO_ECUDataManager.EstraiValore(rxBuffer, 24, out usValue);
                if (usValue == 0xFFFF)
                    SamplingTime = new TimeSpan(1, 0, 0, 0);   //Giorni
                else if (usValue == 0xFFFE)
                    SamplingTime = new TimeSpan(30, 0, 0, 0);  //Sarebbero mesi, approssimo così per ora
                else
                    SamplingTime = new TimeSpan(0, 0, usValue); //Sample Rate in secondi
                //Tipo di Logger: medio o statistico
                FIO_ECUDataManager.EstraiValore(rxBuffer, 26, out usValue);
                StatisticalLogger = (usValue == 2);
                //FIO_ECUDataManager.EstraiValore(rxBuffer, 28, out usValue);
                //ushort usRecordsLogCapacity = usValue;                                  //Non usato neppure nei log, andrebbero visualizzati x info


                //Estrazione parametri loggati e costruzione del vettore di configurazione
                VartabLoggedIndex = new ushort[PARAMETERS_QUANTITY];
                for (int i = 0; i < PARAMETERS_QUANTITY; i++)
                {
                    FIO_ECUDataManager.EstraiValore(rxBuffer, (CONFIG_PARAMETERS_START_INDEX + i) * 2, out VartabLoggedIndex[i]);
                    if (VartabLoggedIndex[i] == 0)   //Al primo valore uguale a zero devo interrompere la scansione (lo slave logger funziona così)
                        break;
                }

                #endregion

                return CompleteSetup() ? LoggerActive : false;  //Se il setup fallisce ritorna False, altrimenti dipende dallo stato del logger
            }
            public bool SetupHelper(OutType[] LogParametersType)
            {
                VartabLoggedIndex = new UInt16[LogParametersType.Length];
                List<FioLogParameters.VartabElement> helper = VartabTemplate.ToList();
                for (int i = 0; i < LogParametersType.Length; i++)
                {
                    VartabLoggedIndex[i] = (UInt16)helper.FindIndex(t => t.otGrandezza == LogParametersType[i]);
                }
                return CompleteSetup();
            }

            public bool ReadConfig(DateTime BeginTimestamp, DateTime EndTimestamp)
            {
                if (Count == 0)
                    return false;
                this.BeginRequest = BeginTimestamp;
                this.EndRequest = EndTimestamp;
                return true;
            }
            public List<MeasureDescriptor> ReadAll(DateTime BeginTimestamp, DateTime EndTimestamp)
            {
                try
                {
                    List<MeasureDescriptor> Result = new List<MeasureDescriptor>();
                    if (ReadConfig(BeginTimestamp, EndTimestamp))
                    {
                        while (ReadBlock(Result)) { }
                    }
                    return Result;
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Id {0} - Log extraction procedure skipped, exception: {1}", protocollo.RemoteID, ex.Message);
                    return null;
                }
            }
            public bool ReadBlock(List<MeasureDescriptor> Logs)
            {
                //List<MeasureDescriptor> tmp = new List<MeasureDescriptor>(); //I risultati sono appoggiati qui per poi verificare se sono 'interessanti' o meno
                //Lettura finestra
                //int sizeReg = RecordsWindowCapacity * RecordLength;
                //uint offset = Cursor * RecordLength;
                byte[] Finestra = protocollo.ReadHoldingRegisters(SlaveModbusAddress, NextReadWindowPosition, WindowRegistersSize);
                if (Finestra == null)
                {
                    if (protocollo.ErrorCode == (int)MODBUS_Error_Code.ILLEGAL_DATA_ADDRESS)
                    {
                        string tmp = string.Empty;
                        if (Logs.Count > 0)
                            tmp = string.Format(": measure older than {0} are lost", Logs.Min(t => t.Timestamp_R));
                        LoggerManager.Debug("ID {0} - End of memory error{1}", protocollo.RemoteID, tmp);
                        return false;
                    }
                    throw new Exception("Error reading Logs");
                }
                NextReadWindowPosition += (UInt16)(Finestra.Length / 2);    //La posizione della finestra è in Registri
                //Estrazione misure
                DateTime timestamp;
                for (int i = 0; i < RecordPerWindow; i++)
                {
                    int offset = i * RecordLength * 2;
                    FIO_ECUDataManager.EstraiCompactDateTime(Finestra, offset, out timestamp);
                    if (timestamp == DateTime.MaxValue)
                        return false;
                    //Verifica del Timestamp per il controllo sulla prosecuzione
                    //Se il timestamp è molto vecchio potrebbe essere futto di un reset del clock, lo scarto per cercare di procedere oltre
                    if (timestamp < TIMESTAMP_VALIDITY_LIMIT)
                        continue;
                    if (timestamp < BeginRequest)
                        return false;
                    if (timestamp < EndRequest)
                        Logs.AddRange(EstrazioneRecord(Finestra, offset + RECORD_HEADER_REGISTERS * 2, timestamp));
#if DEBUG
                    LoggerManager.Debug("Id {0} - Read record with timestamp {1}", protocollo.RemoteID, timestamp);
#endif
                }
                //Logs.AddRange(tmp);
                //Verifica letture residue: se sono cominciati ad arrivare dati troppo vecchi è possibile interrompere la lettura
                return true;
            }

            protected bool CompleteSetup()
            {
                if (!LoggedEntities().Any(t => t.otGrandezza != OutType.None))
                {
                    //Warning!
                    LoggerManager.Warn("ID {0} - ({1}/{2}° Log Slave) SampleRate={3}\", NO supported parameters available in this log", sHeaderLog, Canale, Progressivo, SamplingTime.TotalSeconds);
                    return false;
                }
                #region Calcolo delle dimensioni di un Record e quindi della capacità (in Record) della Finestra. Serve per posizionare la finestra per le successive letture

                /* La dimensione del Record (in Registri) è utile sia nel FIO1 che nel FIO2 per il corretto posizionamento della finestra di rilettura:
                 * FIO1
                 * Il posizionamento della finestra di rilettura viene effettuato indicando il numero di Record
                 * Però Non è noto a priori quanti Record validi sono presenti in finestra. È noto però il numero di registri validi, cooscendo la dimensione di un Record
                 * è possibile risalire al numero di Record letti.
                 * FIO2
                 * Il posizionamento della finestra di rilettura viene effettuato indicando il numero di Registro nella mappa modbus
                 * Con la dimensione del singolo Record è possibile risalire alla posizione desiderata
                 */
                RecordLength = RECORD_HEADER_REGISTERS;
                List<string> logSampleTypes = new List<string>(VartabLoggedIndex.Length);
                foreach (FioLogParameters.VartabElement vtElement in LoggedEntities())
                {
                    //Anche i tipi non riconosciuti hanno comunque una grandezza nota
                    if (!StatisticalLogger)
                    {
                        if (vtElement.usRegistersSize != 0)  //Composizione stringa con soli parametri noti
                        {
                            RecordLength += vtElement.usRegistersSize;
                            logSampleTypes.Add(vtElement.otGrandezza.ToString());
                        }
                    }
                    else
                    {
                        if (vtElement.usRegistersSize != 0)  //Composizione stringa con soli parametri noti
                        {
                            RecordLength += (ushort)(vtElement.usRegistersSize * 8);
                            logSampleTypes.Add(vtElement.otGrandezza.ToString() + " (MIN MED MAX SQM)");
                        }
                    }
                }

                string sLogTypes = string.Join(", ", logSampleTypes.ToArray());

                #endregion

                RecordPerWindow = GetRecordPerWindow(RecordLength);
                WindowRegistersSize = (UInt16)(RecordPerWindow * RecordLength);

                //RecordsWindowCapacity = (RecordLength == RECORD_HEADER_REGISTERS) ? (ushort)0 : (ushort)(REGISTRI_DATI_FINESTRA / RecordLength);

                LoggerManager.Debug("ID {0} - ({1}/{2}° Log Slave) SampleRate={3}\"; SampledRecords={4}; RecordLength={5}; Sample Types: {6}", sHeaderLog, Canale, Progressivo, SamplingTime.TotalSeconds, Count, RecordLength, sLogTypes);

                //Preparazione per il primo posizionamento della finestra
                FirstReadingWindowPreset();

                //return !(Count == 0); //Artificio per tenere conto che in caso di NULL deve tornare true per consentire la lettura per il RT
                return true;
            }
            //protected UInt16 GetWindowRegistersSize(int RecordLength)
            //{
            //    //Dipende dal numero massimo di record leggibili senza 'sforare' la dimensione del pacchetto Modbus di 256 byte
            //    int MAX_SIZE = 250 / 2; //125 Registri
            //    return (UInt16)((MAX_SIZE / RecordLength) * RecordLength);
            //}
            protected virtual int GetRecordPerWindow(int RecordLength)
            {
                //Dipende dal numero massimo di record leggibili senza 'sforare' la dimensione del pacchetto Modbus di 256 byte
                int MAX_SIZE = 250 / 2; //125 Registri
                return MAX_SIZE / RecordLength;
            }
            protected virtual void FirstReadingWindowPreset()
            {
                NextReadWindowPosition = 1000;
            }

            private List<MeasureDescriptor> EstrazioneRecord(byte[] buffer, int offset, DateTime timestamp)
            {
                List<MeasureDescriptor> lMisure = new List<MeasureDescriptor>();
                for (int c = 0; c < VartabLoggedIndex.Length; c++)
                {
                    FioLogParameters.VartabElement LogParameter = VartabTemplate[VartabLoggedIndex[c]];
                    if (LogParameter.otGrandezza != OutType.None)   //Simone//È possibile? da altre parti ho dsto per scontato che non fosse possibile                    
                    {
                        MeasureDescriptor md = new MeasureDescriptor();
                        md.Grandezza = LogParameter.otGrandezza;
                        md.Timestamp_R = timestamp;
                        //md.IdLinea = GetLineaFor(LogParameter);
                        switch (LogParameter.tSourceType)
                        {
                            case FioLogParameters.FIOECUvartabType.varTab_NONE:
                                continue;
                            case FioLogParameters.FIOECUvartabType.varTab_UINT:
                                ushort usTmp;
                                offset = FIO_ECUDataManager.EstraiValore(buffer, offset, out usTmp);
                                md.Valore = usTmp;
                                break;
                            case FioLogParameters.FIOECUvartabType.varTab_ULONG:
                                uint uiTmp;
                                offset = FIO_ECUDataManager.EstraiValore(buffer, offset, out uiTmp);
                                md.Valore = uiTmp;
                                break;
                            case FioLogParameters.FIOECUvartabType.varTab_FLOAT:
                                float fTmp;
                                offset = FIO_ECUDataManager.EstraiValore(buffer, offset, out fTmp);
                                md.Valore = fTmp;
                                break;
                            default:
                                throw new Exception(string.Format("FIO vartab Type {0} sconosciuto", LogParameter.tSourceType));
                        }
                        md.Check = ValidityCheck.Ok; //Nel dubbio lo considero valido, se la diagnostica è presente verrà adeguato in seguito
                        lMisure.Add(md);
                    }
                }
                return lMisure;
            }
            //FIO1 ma forse è meglio fare la conversione in fase di composizione delle CTV
            //public override List<MeasureDescriptor> EstrazioneRecord(byte[] buffer, int offset, DateTime timestamp)
            //{
            //    List<MeasureDescriptor> tmp = base.EstrazioneRecord(buffer, offset, timestamp);
            //    foreach (MeasureDescriptor item in tmp)
            //    {
            //        UnitConverter(item);        //Converte le misure analogiche secondo i parametri forniti in fase di Setup
            //    }
            //    return tmp;
            //}

            private int GetLineaFor(FioLogParameters.VartabElement grandezza)
            {
                switch (Canale)
                {
                    case FIOChannel.Default:
                        return grandezza.Channel;
                    case FIOChannel.Common:
                        return 0;
                    case FIOChannel.Line1:
                        return 1;
                    case FIOChannel.Line2:
                        return 2;
                }
                throw new Exception();
            }

            //Privates
            readonly DateTime TIMESTAMP_VALIDITY_LIMIT = new DateTime(2010, 1, 1);
            private FIOChannel Canale;
            private uint Progressivo;
            private byte SlaveModbusAddress;
            private string sHeaderLog { get { return protocollo.RemoteID; } }
            private FIO_ECUProtocol protocollo;
            private UInt16[] VartabLoggedIndex;
            private FioLogParameters.VartabElement ParameterConfiguration(int Index) { return VartabTemplate[VartabLoggedIndex[Index]]; }
            private bool StatisticalLogger;
            private DateTime BeginRequest, EndRequest;  //Timestamp della richiesta di estrazione
            private UInt16 NextReadWindowPosition;         //Indice di record per FIO1, indirizzo di memoria in FIO2
            //Costatnti calcolate in fase di Setup
            private int RecordLength;
            protected UInt16 WindowRegistersSize;
            protected int RecordPerWindow;
            //Costanti dipendenti dall'implementazione (FIO2/FIO1)
            protected uint CONFIG_REGISTERS;
            protected uint PARAMETERS_QUANTITY;
            protected int CONFIG_PARAMETERS_START_INDEX;
            protected int START_READ_WINDOW_POSITION;
            protected UInt16 RECORD_HEADER_REGISTERS;
            protected FioLogParameters.VartabElement[] VartabTemplate;
        }

        public class BufferCacheDbHelper2 : BufferCacheDbHelper
        {
            //ATTENZIONE:
            public BufferCacheDbHelper2(string HeadLog, FIO_ECUProtocol protocollo) //, FioLogParameters.VartabElement[] vte)
                : base(HeadLog, protocollo, null)
            {
                DATETIME_WINDOW_HEADER_REGISTERS = 0;
                REGISTRI_TOTALI_FINESTRA = 120;             //In realtà potrebbe essere molto maggiore ma devo limitare per la ridotta capacità di trasporto del modbus
                DATETIME_RECORD_HEADER_REGISTERS = 3;

                REGISTRI_DATI_FINESTRA = REGISTRI_TOTALI_FINESTRA - DATETIME_WINDOW_HEADER_REGISTERS;
                this.protocollo = protocollo;
                this.sHeadLog = HeadLog;
                this.AvailableParameters = FioLogParameters.vartabTemplateFIO2;
            }

            public override uint LoadLogWindowInfo(uint Cursor, out DateTime BaseTimestamp, out byte[] Finestra)
            {
                LoggerManager.Debug("ID {0} - Request for {1} record(s) (the most recent is {2} records ago)", sHeadLog, RecordsWindowCapacity, Cursor);
                //Set cursore

                int sizeReg = RecordsWindowCapacity * RecordLength;
                uint offset = Cursor * RecordLength;
                FioLogicalObject x = new FioLogicalObject(FIOModule.FIO2, Progressivo, FIODatabaseType.Logger, (ushort)(1000 + offset));
                Finestra = protocollo.ReadLogicalObject(FIOObjectId.LogRecord, x, (uint)sizeReg, true);
                if (FIO_ECUDataManager.EstraiCompactDateTime(Finestra, 0, out BaseTimestamp) == 0)
                    return 0;
                //    throw new Exception("Errore di interpretazione durante la decodifica dei dati");
                //uint uiValidRecords = RecordsWindowCapacity;
                int iValidRecords;
                for (iValidRecords = 1; iValidRecords < RecordsWindowCapacity; iValidRecords++) //Inutile partire da 0 perchè è stato verificato poche righe prima
                {
                    DateTime dummy;
                    int indice = iValidRecords * RecordLength * 2;
                    if (FIO_ECUDataManager.EstraiCompactDateTime(Finestra, indice, out dummy) == indice)
                        break;
                    //else  //Log troppo verboso
                    //    LoggerManager.Debug("ID {0} - Index {1} of window contains timestamp of {2}", sHeadLog, iValidRecords, dummy);
                }
                LoggerManager.Debug("ID {0} - Loaded window of {1} valid records with most recent timestamp of {2}", sHeadLog, iValidRecords, BaseTimestamp);
                return (uint)iValidRecords;
            }
            protected override void EstrazioneRecordInfo(int i, out byte[] record, out DateTime timestamp)
            {
                int size = (RecordLength - DATETIME_RECORD_HEADER_REGISTERS) * 2;
                record = new byte[size];
                Array.Copy(Finestra, (i * RecordLength + DATETIME_RECORD_HEADER_REGISTERS) * 2, record, 0, size);
                FIO_ECUDataManager.EstraiCompactDateTime(Finestra, i * RecordLength * 2, out timestamp);
            }
        }

        protected override DateTime GetTimestampOfRecord(DateTime MostRecentRecordInWindow, int RecordIndex, BufferCacheDbHelper supportReader, byte[] Window)
        {
            int iOffset = (supportReader.DATETIME_WINDOW_HEADER_REGISTERS + RecordIndex * supportReader.RecordLength) * 2;
            DateTime dt;
            FIO2DataManager.EstraiCompactDateTime(Window, iOffset, out dt);
            return _DataManager.BaseTime.ConvertUTCToRemoteTime(dt - _DataManager.BaseTime.Device.BaseUtcOffset);
        }

        public override void OffLineExecute(IStrategyResult sr)
        {
            base.OffLineExecute(sr);
            if (sr.Events != null && sr.Events.Any())
            {
                uint FreshCodeve = sr.Events.Max(t => t.ProgressivoEvento);
                StrategyFreshInfoManager.Update(sr.IDTLT, FreshCodeve);
            }
            if (sr.SamplesList != null && sr.SamplesList.Any())
            {
                DateTime FreshMeasureTimestamp = sr.SamplesList.Max(t => t.TimeStamp);
                StrategyFreshInfoManager.Update(sr.IDTLT, FreshMeasureTimestamp);
            }
        }

        #region --------------------- R X -------------------------------------

        protected override ushort MAX_NUMBER_OF_EVENTS_IN_A_PDU { get { return 6; } } // FIO2 9 byte x 22 record = 198 byte totali ma se chiedo più di 6 si blocca!!!

        public FIO2_Socket_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new FIO2DataManager(new TimeSpan(6, 0, 0), (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled);  // Il FIO non gestisce il DST nei LOG, per il resto sì!
            base.EventLogSet = FIO2EventLogSet;
            base.AlarmLogSet = FIO2AlarmLogSet;

            REC_ALARMS_REGISTERS = 10;   //Attenzione è cambiato in alcune mappe modbus 10 in versione 24, 9 in vers, 18, 9 in vers. 17, 
            REC_ALARMS_FOR_WINDOW = 12; //(255 - 5?) / 2 / REC_ALARMS_REGISTERS  =  12.5      era 11;
        }

        protected static FIOObjectId[] FIO2EventLogSet = new FIOObjectId[] { FIOObjectId.LoggedEventsCnt, FIOObjectId.EventSelector, FIOObjectId.UNKNOWN, FIOObjectId.EventRecord, FIOObjectId.EventDelete };
        protected static FIOObjectId[] FIO2AlarmLogSet = new FIOObjectId[] { FIOObjectId.LoggedAlarmsCnt, FIOObjectId.AlarmSelector, FIOObjectId.UNKNOWN, FIOObjectId.AlarmRecord, FIOObjectId.AlarmDelete };

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {


            /*
            // TEST BEGIN 1
            LoggerManager.Debug("ID {0} - Begin of TEST 1", anagrafica.IDTLT);
            _Protocol.WriteRegisters(7, 907, Encoding.ASCII.GetBytes("MYDUMMYGLOBALKEY"));
            _Protocol.WriteRegisters(7, 915, new byte[] { 0, 0 });
            _Protocol.WriteRegisters(7, 906, new byte[] { 0, 1 });
            LoggerManager.Debug("ID {0} - End of TEST 1", anagrafica.IDTLT);
            //TEST END 1
            */


            /*
            // TEST BEGIN 2
            LoggerManager.Debug("ID {0} - Begin of TEST 2", anagrafica.IDTLT);
            if (_Protocol.Login(Encoding.ASCII.GetBytes(ModbusSafeProtocol.LOGIN_USERNAME), StringByteHelper.StringToByteArray(anagrafica.Profiles[0].KEY_MANAGEMENT)) != LoginResult.LoginOk)
                LoggerManager.Debug("ID {0} - Login Failed", anagrafica.IDTLT);
            else
            {
                byte[] result = _Protocol.ReadRegisters(1, 219, 6);
                if (result != null)
                    LoggerManager.Debug("ID {0} - {1}", anagrafica.IDTLT, StringByteHelper.ByteArrayToString(result));
                else
                    LoggerManager.Debug("ID {0} - No Result", anagrafica.IDTLT);
            }
            //_Protocol.WriteRegisters(7, 906, new byte[] { 0, 0 });
            LoggerManager.Debug("ID {0} - End of TEST 2", anagrafica.IDTLT);
            //TEST END 2
            */
            /*

            // TEST BEGIN 3 //Go ciphered
            LoggerManager.Debug("ID {0} - Begin of TEST 3", anagrafica.IDTLT);
            //if (_Protocol.Login(Encoding.ASCII.GetBytes(ModbusSafeProtocol.LOGIN_USERNAME), StringByteHelper.StringToByteArray(anagrafica.Profiles[0].KEY_MANAGEMENT)) != LoginResult.LoginOk)
            //    LoggerManager.Debug("ID {0} - Login Failed", anagrafica.IDTLT);
            //_Protocol.ReadRegisters(1, 219, 6);
            _Protocol.WriteRegisters(7, 906, new byte[] { 0xFF, 0xFF });
            LoggerManager.Debug("ID {0} - End of TEST 3", anagrafica.IDTLT);
            //TEST END 3

            */

            //LoggerManager.Debug("ID {0} - Begin of TEST 4", anagrafica.IDTLT);

            //LoggerManager.Debug("ID {0} - Go clear");
            //_Protocol.WriteRegisters(7, 906, new byte[] { 0x00, 0x00 });

            /*
            if (_Protocol.Login(Encoding.ASCII.GetBytes(ModbusSafeProtocol.LOGIN_USERNAME), StringByteHelper.StringToByteArray(anagrafica.Profiles[0].KEY_MANAGEMENT)) != LoginResult.LoginOk)
            {
                LoggerManager.Debug("ID {0} - Login Failed", anagrafica.IDTLT);
            }
            else
            {
                LoggerManager.Debug("ID {0} - READ", anagrafica.IDTLT);
                byte[] result = _Protocol.ReadRegisters(1, 213, 6);
                if (result != null)
                    LoggerManager.Debug("ID {0} - {1}", anagrafica.IDTLT, StringByteHelper.ByteArrayToString(result));
                else
                    LoggerManager.Debug("ID {0} - No Result", anagrafica.IDTLT);
            }
            LoggerManager.Debug("ID {0} - End of TEST 4", anagrafica.IDTLT);
            */

            LoggerManager.Debug("ID {0} - Begin of FIO2_Rx_Strategy", anagrafica.IDTLT);
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.FIOECU);

            sr.CurrentDeviceConfiguration.Encryption = (_Protocol is FIO_Secure_Protocol) ? "ENC" : "CLEAR"; // Per scrivere l'informazione su DB ed utilizzarla quando si deve fare outbound

            sr.IDTLT = anagrafica.IDTLT; //<-- Riempire subito questo campo altrimenti il FileStore si arrabbia in fase di scrittura del file se lo trova vuoto
            sr.CommMode = communicationMode;

            //if (!_Protocol.IsSecure)
            //{
            //    LoggerManager.Debug("ID {0} - Go secure");
            //    _Protocol.WriteRegisters(7, 906, new byte[] { 0xFF, 0xFF });
            //    sr.CommunicationResult = MeterCommunicationResult.KO_SecurityMissing;
            //    return sr;
            //}

            if (_Protocol.IsSecure)
            {
                if (_Protocol.Login(StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0), StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT)) != LoginResult.LoginOk)
                {
                    LoggerManager.Debug("ID {0} - Login Failed", anagrafica.IDTLT);
                    sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                    return sr;
                }
            }
            //return sr;   //STOP TEST
            bool bNewDataPresence = false; //Qui viene indicata la presenza di nuovi dati disponibili
            try
            {
                sr.IDTLT = anagrafica.IDTLT; //<-- Riempire subito questo campo altrimenti il FileStore si arrabbia in fase di scrittura del file se lo trova vuoto
                sr.CommMode = communicationMode;
                // scommentare post allarmi 
                //sr.CommMode = SetAllamMode(communicationMode);

                sr.AUX = GetDeviceComposition(); //---------------------- Configurazione del dispositivo
                ((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition = sr.AUX;
                anagrafica.Parameters.parameters.AUX = sr.AUX;

                if (((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition == null)
                    return sr;

                ushort uLine;
                if (GetLineNumber(out uLine))
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Numero Linee {uLine}");
                else
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Numero Linee non disponibile versione FirmWare Obsoleta");


                //bool bNewDataPresent = false;
                sr.MeterInfo.ClockDisplacement = AskForClock(sr.DiagnosticInformation).TotalSeconds;  //------------------------------------------------- Clock
                AskForPeriodicData(sr, ref bNewDataPresence); //---------------------------------------------------------------------- Config & Infos

                AskForDiagnostica(sr);    //--------------------------------------------------------------------------------------------- Diagnostica

                AskForDbases(sr);                         //--------------------------------------------------------------------------------- Letture
                AskForEvents(sr, ref bNewDataPresence);   //---------------------------------------------------------------------------------- Eventi
                AskForAlarms(sr, ref bNewDataPresence);   //--------------------------------------------------------------------------------- Allarmi
                if (anagrafica.DTUPP == DateTime.MinValue && anagrafica.PUPP != 0)
                {
                    if (SetInitParameters()) //---------------------------------------------------------Initialize - Configura log e allarmi come da def
                    {
                        sr.ComunicInfo.parameters = ComInfo.PeriodicDataRead.Done;
                    }
                }
                SendCommands(sr, new FIO2CommandsFromMDM());   //---------------------------------------------------------------------- Comandi
                                                               //                AskDBaseForRealTime(sr);
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");

            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Strategy terminated by exception {ex.Message}", ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            sr.CommunicationResult = executeResult;
            // gestire solo arruolamento 
            LoggerManager.Info($"ID {anagrafica.IDTLT} - sr.CommunicationResult: {sr.CommunicationResult}");
            if ((!bNewDataPresence) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Nessun risultato acquisito");
                if (sr.ComunicInfo.parameters == ComInfo.PeriodicDataRead.NotDone)
                    sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            }
            return sr;
        }

        const string CONFIGURAZIONE_FIO2 = "0;0;;123333457;";

        /// <summary>
        /// Se le informazioni in anagrafica sono presenti evito di leggere la Configurazione del dispositivo
        /// </summary>
        /// <returns>La stringa di configurazione: indirizzo MODBUS di ECU1 e ECU2, sequenza di Slave per P&CD, per ECU1 e per ECU2 (tutti sepoarati da ';')</returns>
        protected override string GetDeviceComposition()
        {
            _Protocol.ValidateFioConfiguration(anagrafica.IDTLT, CONFIGURAZIONE_FIO2);
            return CONFIGURAZIONE_FIO2;
        }

        #region Inizializzazione del dispositivo

        readonly private static string[] ParamArrayFIO2 = new string[] {
            //Indirizzo SAC
            //"1.2.241;322E3232382E39372E31343100000000",                                        //2.228.97.141
            //Patrol
            //"1.4.232;000100007FFF000600000000003C0003322E3232382E39372E31343100000000000000000000",  //RIPETIZIONE CONFIGURAZIONE CHE DOVREBBE ESSERE DI DEFAULT + SAC ADDRESS
            //alarm SMS strategy
            //"1.1.520;0000"
            //Logger 1: iN FASE DI TEST LOGGO ANCHE I 30" PER 1 ORA DELLE GRANDEZZE DEL 15'
            "1.3.205;0004",                                                             //STOP LOGGING
            "1.3.205;0005",                                                             //ERASE LOGS
            "1.3.214;001E00010001003C0003000400010002000E000F00110012002100220000",
            "1.3.205;0003",                                                             //START LOGGING
            //Logger 2: 15':  Pd_15, T_15 + (per ciascuna linea) Pu_15, Qm_15, Qb_15, Apertura_15
            "2.3.205;0004",                                                             //STOP LOGGING
            "2.3.205;0005",                                                             //ERASE LOGS
            "2.3.214;0384000100011A400003000400010002000E000F00110012002100220000",
            "2.3.205;0003",                                                             //START LOGGING
            //Logger 3: 24h:  (per ciascuna linea) Vm_g, Vb_g, Ve_g, Qb_g
            "3.3.205;0004",                                                             //STOP LOGGING
            "3.3.205;0005",                                                             //ERASE LOGS
            "3.3.214;FFFF00010001004600050008000600090007000A001100120000",
            "3.3.205;0003",                                                             //START LOGGING
        };
        // 1.292 per testare le linee
        readonly private static string[] ParamArrayFIO2Ex2Lines = new string[] {
            //Indirizzo SAC
            //"1.2.241;322E3232382E39372E31343100000000",                           //2.228.97.141
            //Patrol
            //"1.4.232;000100007FFF000600000000003C0003322E3232382E39372E31343100000000000000000000",  //RIPETIZIONE CONFIGURAZIONE CHE DOVREBBE ESSERE DI DEFAULT + SAC ADDRESS
            //alarm SMS strategy
            //"1.1.520;0000"           
            // blocca log
            "1.3.205;0004",
            "2.3.205;0004",
            "3.3.205;0004",
            // erase Log
            "1.3.205;0005",
            "2.3.205;0005",
            "3.3.205;0005",

            // Deconfig log durante i test visto che serve 
            "1.3.214;03840001000100100000",
            "2.3.214;003c0001000100100000",
            "3.3.214;00050001000100100000",
            // Config log di def 5 minuti 
            "3.3.214;012C0001000107E00001002100030011000C0013001F000200220000",
            // Config log di def 15 minuti  
            "2.3.214;03840001000161A800010002000300040011001200100013001D001E001F002000210022002300240000",
            // to do 60
            "1.3.214;0E1000010001138800050006000700080009000A000B000C000D0000",

            // Fa partire solo i 5 minuti Log 3 ! 
            "3.3.205;0003",
        };
        // to to levare i valori della linea 2 
        readonly private static string[] ParamArrayFIO2Ex1Lines = new string[] {
            //Indirizzo SAC
            //"1.2.241;322E3232382E39372E31343100000000",                                        //2.228.97.141
            //Patrol
            //"1.4.232;000100007FFF000600000000003C0003322E3232382E39372E31343100000000000000000000",  //RIPETIZIONE CONFIGURAZIONE CHE DOVREBBE ESSERE DI DEFAULT + SAC ADDRESS
            //alarm SMS strategy
            //"1.1.520;0000"
            // blocca log
            "1.3.205;0004",
            "2.3.205;0004",
            "3.3.205;0004",
            // erase Log
            "1.3.205;0005",
            "2.3.205;0005",
            "3.3.205;0005",

            // Deconfig log durante i test visto che serve 
            "1.3.214;03840001000100100000",
            "2.3.214;003c0001000100100000",
            "3.3.214;00050001000100100000",
            // Config log di def 5 minuti 
            "3.3.214;012C0001000107E00001002100030011000C0013001F000200220000",
            // Config log di def 15 minuti  
            "2.3.214;03840001000161A800010002000300040011001200100013001D001E001F002000210022002300240000",
            // to do 60
            "1.3.214;0E1000010001138800050006000700080009000A000B000C000D0000",

            // Fa partire solo i 5 minuti Log 3 ! 
            "3.3.205;0003",
        };

        private static string[] ParamArrayFIO2Ex = new string[] {
            // blocca log
            "1.3.205;0004",
            "2.3.205;0004",
            "3.3.205;0004",
            // erase Log
            "1.3.205;0005",
            "2.3.205;0005",
            "3.3.205;0005",
            // Deconfig log durante i test visto che serve 
            "1.3.214;03840001000100100000",
            "2.3.214;003c0001000100100000",
            "3.3.214;00050001000100100000",

        };


        // con senza ptank e pu
        readonly private static string Log3a5Min1lines = "3.3.214;012C0001000107E0000100210003000C0013001F0000";
        readonly private static string Log3a5Min2lines = "3.3.214;012C0001000107E0000100210003000C0013001F000200220000";

        readonly private static string Log2a15Min1lines = "2.3.214;03840001000161A8000100030004001100100013001D001E001F00200021002300240000";
        readonly private static string Log2a15Min2lines = "2.3.214;03840001000161A800010002000300040011001200100013001D001E001F002000210022002300240000";

        readonly private static string Log1a60Min1lines = "1.3.214;0E10000100011388000500060007000B000C000D0000";
        readonly private static string Log1a60Min2lines = "1.3.214;0E1000010001138800050006000700080009000A000B000C000D0000";

        // Fa partire solo i 5 minuti Log 3 ! 
        readonly private static string StartLog3 = "3.3.205;0003";
        //readonly private static string StartLog2 = "2.3.205;0003";
        //readonly private static string StartLog1 = "1.3.205;0003";

        protected bool ConfigLog(ushort uLine)
        { //metti i Log2a15Min1lines e EntryPointNotFoundException le soglie
            bool bResult = true;
            //ushort uLine;
            if (!ReadUint(FIOObjectId.NumberLine, out uLine))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Failure reading number of lines");
                return false;
            }
            // andrebbe salvata questa configurazione !
            if (uLine == 2)
            {
                string[] ParamArray = new string[]
                {
                    // patrol 
                    //"1.4.232;000100007FFF000600000000003C0003322E3232382E39372E31343100000000000000000000",
                    // stop log 
                    "1.3.205;0004",
                    "2.3.205;0004",
                    "3.3.205;0004",
                    // erase Log
                    "1.3.205;0005",
                    "2.3.205;0005",
                    "3.3.205;0005",

                    // Deconfig log 
                    "1.3.214;03840001000100100000",
                    "2.3.214;003c0001000100100000",
                    "3.3.214;00050001000100100000",
                    Log1a60Min2lines,
                    Log3a5Min2lines,
                    Log2a15Min2lines,
                    StartLog3,
                };
                bResult = SetInitParameters(FIOModule.FIO2, ParamArray);
                LoggerManager.Info("ID {0} - configurazione Log per {1} linee ", anagrafica.IDTLT, uLine.ToString());
            }
            else if (uLine == 1)
            {
                string[] ParamArray = new string[]
                {
                    // patrol  ERRATA 
                    //"1.4.232;000100007FFF000600000000003C0003322E3232382E39372E31343100000000000000000000",
                    // stop log 
                    "1.3.205;0004",
                    "2.3.205;0004",
                    "3.3.205;0004",
                    // erase Log
                    "1.3.205;0005",
                    "2.3.205;0005",
                    "3.3.205;0005",

                    // Deconfig log 
                    "1.3.214;03840001000100100000",
                    "2.3.214;003c0001000100100000",
                    "3.3.214;00050001000100100000",
                    Log1a60Min1lines,
                    Log3a5Min1lines,
                    Log2a15Min1lines,
                    StartLog3,
                };
                bResult = SetInitParameters(FIOModule.FIO2, ParamArray);
                LoggerManager.Info("ID {0} - configurazione Log per {1} linee ", anagrafica.IDTLT, uLine.ToString());
            }
            else
            {
                bResult = false;
                LoggerManager.Info("ID {0} - numero di linee non corretto {1}", anagrafica.IDTLT, uLine.ToString());
            }
            return bResult;
        }

        protected override bool SetInitParameters()
        {
            // ora legale
            if (anagrafica.DST == DSTValue.Europe)
            {
                LoggerManager.Info("ID {0} -Configuro il Day light saving", anagrafica.IDTLT);
                // Abilito il flag sul fio 
                UInt16 usTmp = 1;
                if (!WriteObject(new FioMnemonicObject(FIOObjectId.DayLightSaving), FIO_ECUDataManager.FIOFormatValue(usTmp)))
                {
                    LoggerManager.Error("ID {0} -Configurazione il Day light saving", anagrafica.IDTLT);
                    // non esco continuo comunque a fare le configurazioni
                }


            }
            // leggi le configurazioni float PdFS, PuFS, Pu2FS, PtankFS 
            // bool Pu2Sensor, PTankSensor, Vf2Sensor = false; 
            // lo prendo dal numero di linee ... fatto per i log 
            LoggerManager.Info("ID {0} - Inizio Configurazione Log e soglie allarmi ", anagrafica.IDTLT);
            // sfrutto RtMacroBlock2 203, 60
            ushort uLine;
            if (!GetLineNumber(out uLine))
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, FIOObjectId.NumberLine);
                return false;
            }
            //if (!ReadUint(FIOObjectId.NumberLine, out uLine))
            //{
            //    LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, FIOObjectId.NumberLine);
            //    return false;
            //}
            byte[] result = ReadObject(new FioMnemonicObject(FIOObjectId.RtMacroBlock2, FIOChannel.Line1), false);
            if (result == null)
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, FIOObjectId.RtMacroBlock2);
                return false;
            }
            // da leggere 
            float PdFS, PuFS, Pu2FS, PtankFS; // PdFS 204, PuFS 211, Pu2FS 218, PtankFS 225
            uint Pu2SensorType, PtankSensorType; // uLine su master table leggila da sola , Pu2SensorType 217 ,PtankSensorType 224


            bool Pu2Sensor = false, PTankSensor = false, Vf2Sensor = false; // Pu2Sensor Pu2SensorType <> 0 , PTankSensor PtankSensorType <> 0, Vf2Sensor uLine = 1 

            // RtMacroBlock2 203, 60 
            int iOffset = 2;

            if (!EstraiValore(result, iOffset, out PdFS))
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, "PdFS");
                return false;
            }
            iOffset = 16;

            if (!EstraiValore(result, iOffset, out PuFS))
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, "PuFS");
                return false;
            }
            iOffset = 28;
            if (!EstraiValore(result, iOffset, out Pu2SensorType))
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, "Pu2SensorType");
                return false;
            } // OFFSET DOVREBBE ESSERE A 30 
            if (!EstraiValore(result, iOffset, out Pu2FS))
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, "Pu2FS");
                return false;
            }
            iOffset = 42;
            if (!EstraiValore(result, iOffset, out PtankSensorType))
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, "PtankSensorType");
                return false;
            }// OFSET DOVREBBE ESSERE A 44
            if (!EstraiValore(result, iOffset, out PtankFS))
            {
                LoggerManager.Error("ID {0} - No data for '{1}. Impossibile proseguire con le configurazioni'", anagrafica.IDTLT, "PtankFS");
                return false;
            }

            // Configurazione dei LOG 
            if (!ConfigLog(uLine))
            {
                LoggerManager.Error("ID {0} - errore nella configurazione log . Impossibile proseguire con le configurazioni'", anagrafica.IDTLT);
                return false;
            }
            LoggerManager.Info("ID {0} - Fine Configurazione LOG ", anagrafica.IDTLT);
            bool bResult = true;
            if (uLine == 2)
                Vf2Sensor = true;
            if (Pu2SensorType > 0)
                Pu2Sensor = true;
            if (PtankSensorType > 0)
                PTankSensor = true;

            if (bResult)
                bResult = ConfigAllarm(PdFS, PuFS, Pu2FS, PtankFS, Pu2Sensor, PTankSensor, Vf2Sensor);

            return bResult;
        }
        public static bool EstraiValore(byte[] buffer, int iOffset, out float fResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                fResult = 0;
                return false;
            }
            byte[] swapped = new byte[4];
            swapped[3] = buffer[iOffset++];
            swapped[2] = buffer[iOffset++];
            swapped[1] = buffer[iOffset++];
            swapped[0] = buffer[iOffset++];
            fResult = BitConverter.ToSingle(swapped, 0);
            return true;
        }
        public static bool EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                uiResult = 0;
                return false;
            }
            uiResult = buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            return true;
        }
        protected bool ConfigAllarm(float PdFS, float PuFS, float Pu2FS, float PtankFS, bool Pu2Sensor, bool PTankSensor, bool Vf2Sensor)
        {
            LoggerManager.Info("ID {0} - Inizio Configurazione soglie allarmi ", anagrafica.IDTLT);

            float[] Levels = new float[7];
            bool[] Alarms = new bool[7];
            bool[] Events = new bool[7];
            ushort VarTabIndex;

            //  G1 Pu1 
            #region G1
            VarTabIndex = 1;// pu1 da TAB_ALL_AI 

            Levels[0] = PuFS * 1.05F; // FLS 
            Levels[1] = PuFS;
            Levels[2] = PuFS * 0.75F;
            Levels[3] = PuFS * 0.50F;
            Levels[4] = PuFS * 0.05F;
            Levels[5] = PuFS * 0.025F;
            Levels[6] = 0; // 

            Alarms[0] = true;
            Alarms[1] = true;
            Alarms[2] = false;
            Alarms[3] = false;
            Alarms[4] = false;
            Alarms[5] = true;
            Alarms[6] = false;

            Events[0] = true;
            Events[1] = true;
            Events[2] = false;
            Events[3] = false;
            Events[4] = true;
            Events[5] = true;
            Events[6] = false;

            byte[] buffer = SetRec_All_Ai(VarTabIndex, Levels, Alarms, Events);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.Rec_All_Ai1, FIOChannel.Line1);
            // se necessario attivarlo devi modificare il FIOObjectId (il setobject lo fa da solo) 
            if (!SetObject(spObj, buffer))
                return false;
            #endregion

            // G2 Pu2
            #region G2
            if (Pu2Sensor)
            {
                VarTabIndex = 2;// 

                Levels[0] = Pu2FS * 1.05F;
                Levels[1] = Pu2FS;
                Levels[2] = Pu2FS * 0.75F;
                Levels[3] = Pu2FS * 0.50F;
                Levels[4] = Pu2FS * 0.05F;
                Levels[5] = Pu2FS * 0.025F;
                Levels[6] = 0;

                buffer = SetRec_All_Ai(VarTabIndex, Levels, Alarms, Events);
                FioMnemonicObject spRec_All_Ai2 = new FioMnemonicObject(FIOObjectId.Rec_All_Ai2, FIOChannel.Line1);
                if (!SetObject(spRec_All_Ai2, buffer))
                    return false;
            }
            #endregion 

            // G3 Pd
            #region Pd
            VarTabIndex = 3; // pd 
            Levels[0] = PdFS * 1.05F;
            Levels[1] = PdFS;
            Levels[2] = PdFS * 0.75F;
            Levels[3] = PdFS * 0.50F;
            Levels[4] = PdFS * 0.05F;
            Levels[5] = PdFS * 0.025F;
            Levels[6] = 0;

            Alarms[0] = false;

            buffer = SetRec_All_Ai(VarTabIndex, Levels, Alarms, Events);
            FioMnemonicObject spRec_All_Ai3 = new FioMnemonicObject(FIOObjectId.Rec_All_Ai3, FIOChannel.Line1);
            if (!SetObject(spRec_All_Ai3, buffer))
                return false;

            #endregion

            // G4 Ptank 
            #region G4
            if (PTankSensor)
            {
                VarTabIndex = 32;
                Levels[0] = PtankFS * 1.05F; // FLS 
                Levels[1] = PtankFS;
                Levels[2] = PtankFS * 0.75F;
                Levels[3] = PtankFS * 0.50F;
                Levels[4] = PtankFS * 0.015F;
                Levels[5] = 0;
                Levels[6] = 0; // ?? 

                Alarms[0] = true;
                Alarms[1] = true;
                Alarms[2] = false;
                Alarms[3] = false;
                Alarms[4] = false;
                Alarms[5] = true;
                Alarms[6] = false;

                Events[0] = true;
                Events[1] = true;
                Events[2] = false;
                Events[3] = false;
                Events[4] = true;
                Events[5] = true;
                Events[6] = false;

                buffer = SetRec_All_Ai(VarTabIndex, Levels, Alarms, Events);
                FioMnemonicObject spRec_All_Ai4 = new FioMnemonicObject(FIOObjectId.Rec_All_Ai4, FIOChannel.Line1);
                if (!SetObject(spRec_All_Ai4, buffer))
                    return false;
            }
            #endregion

            // G5 Vf1 
            #region G5

            VarTabIndex = 29;

            Levels[0] = 200;
            Levels[1] = 160;
            Levels[2] = 150; // valore assoluto
            Levels[3] = 50;
            Levels[4] = 10;
            Levels[5] = 5;
            Levels[6] = 0;

            Alarms[0] = false;
            Alarms[1] = false;
            Alarms[2] = false;
            Alarms[3] = false;
            Alarms[4] = false;
            Alarms[5] = false;
            Alarms[6] = false;

            Events[0] = false;
            Events[1] = false;
            Events[2] = true;
            Events[3] = false;
            Events[4] = false;
            Events[5] = false;
            Events[6] = false;
            buffer = SetRec_All_Ai(VarTabIndex, Levels, Alarms, Events);
            FioMnemonicObject spRec_All_Ai5 = new FioMnemonicObject(FIOObjectId.Rec_All_Ai5, FIOChannel.Line1);
            if (!SetObject(spRec_All_Ai5, buffer))
                return false;
            #endregion

            // G6 Vf2
            #region G6
            VarTabIndex = 30;
            buffer = SetRec_All_Ai(VarTabIndex, Levels, Alarms, Events);
            FioMnemonicObject spRec_All_Ai6 = new FioMnemonicObject(FIOObjectId.Rec_All_Ai6, FIOChannel.Line1);
            if (!SetObject(spRec_All_Ai6, buffer))
                return false;
            #endregion

            LoggerManager.Info("ID {0} - FINE Configurazione soglie allarmi ", anagrafica.IDTLT);
            return true;
        }


        protected byte[] SetRec_All_Ai(ushort VarTabIndex, float[] Levels, bool[] Alarms, bool[] Events)
        {
            List<byte> lbyBodyMessage = new List<byte>();
            lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(VarTabIndex));
            int iAlarmWord = 0,
                iEventWord = 0;
            for (int i = 0; i < 7; i++)
            {
                lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(Levels[i]));
                iAlarmWord = (iAlarmWord << 1) | ((Alarms[i]) ? 1 : 0);
                iEventWord = (iEventWord << 1) | ((Events[i]) ? 1 : 0);
            }
            //Purtroppo la maschera è leggermente diversa, occorre spostare il bit0 in fondo (b6)
            UInt16 usAlarmWord = (UInt16)((iAlarmWord >> 1) | (((iAlarmWord & 1) != 0) ? 0x40 : 0));
            UInt16 usEventWord = (UInt16)((iEventWord >> 1) | (((iEventWord & 1) != 0) ? 0x40 : 0));

            lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usEventWord));
            lbyBodyMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usAlarmWord));
            return lbyBodyMessage.ToArray();
        }

        #endregion

        #region Periodic data

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return;
            }
            LoggerManager.Debug("ID {0} - Start reading of meter information", anagrafica.IDTLT);
            //bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware, FIOChannel.Common), sr); spostato in ConfigurationParameters
            bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.AutonomiaBatterie), sr);
            bResultFilled |= StoreObject(new FioMnemonicObject(FIOObjectId.CampoGSM), sr);
            sr.MeterInfo.CAP = "xxx";
            LoggerManager.Debug("ID {0} - Meter information collected", anagrafica.IDTLT);
        }

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResult)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return;
            }
            try
            {
                bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware, FIOChannel.Common), sr); //TODO Simone: verificare se, essendo su FIO2, sia possibile rimuovere la specifica del FIOChannel.Common
                bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.AutoConnect), sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - AskForMeterConfigurationParameters exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
        }

        #endregion

        #region CLOCK

        /// <summary>
        /// Recupero sfasamenti dell'orologio del FIO2
        /// </summary>
        /// <returns>Lista con un solo sfasamento</returns>
        protected override List<TimeSpan> ReadClocks()
        {
            List<TimeSpan> ldtResult = new List<TimeSpan>();

            TimeSpan tsResult = TimeSpan.Zero;
            try
            {
                DateTime singleClock = ReadClock(FIOObjectId.ClockGet);
                if (singleClock != DateTime.MinValue)
                {
                    tsResult = _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) - DateTime.UtcNow;
                }
                ldtResult.Add(tsResult);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
            return ldtResult;
        }

        /// <summary>
        /// Sincronizzazione dell'orologio
        /// </summary>
        /// <returns>True se non ci sono stati malfunzionamenti</returns>
        protected override bool WriteClocks()
        {
            LoggerManager.Debug("ID {0} - Setting clock", anagrafica.IDTLT);
            return WriteClock(new FioMnemonicObject(FIOObjectId.ClockSet));
        }

        #endregion

        /// <summary>
        /// Lettura diagnostica del dispositivo
        /// </summary>
        /// <param name="sr">StrategyResult in cui inserire i risultati</param>
        /// <returns>Vero se TUTTE le letture hanno avuto successo</returns>
        protected override bool AskForDiagnostica(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return false;
            }
            return StoreObject(new FioMnemonicObject(FIOObjectId.Diagnostic), sr);
        }

        #region Eventi (allarmi)

        protected UInt16 REC_ALARMS_FOR_WINDOW;// = 9; //11;
        protected UInt16 REC_ALARMS_REGISTERS;// = 13; //10

        protected override bool AskForEvents(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info("ID {0} - Event request phase skipped for {1}", anagrafica.IDTLT, executeResult);
                return false;
            }
            ushort DB_CodEve;
            //if (!UInt16.TryParse(anagrafica.CODEVE1, out DB_CodEve))
            //{
            //    LoggerManager.Error("ID {0} - ERROR converting CODEVE1 to UInt16!", anagrafica.IDTLT);
            //    return false;
            //}
            DB_CodEve = GetLastCodeve();
            return AskForGenericEvents(FIODatabaseType.Event, DB_CodEve, sr, ref bResultFilled);
        }

        protected UInt16 GetLastCodeve()
        {
            UInt16 DB_Value;
            UInt16.TryParse(anagrafica.CODEVE1, out DB_Value);
            UInt16 Fresh_Value = (UInt16)StrategyFreshInfoManager.Load(anagrafica.IDTLT).Codeve;
            return (DB_Value > Fresh_Value) ? DB_Value : Fresh_Value;
        }

        /// <summary>
        /// Lettura Eventi
        /// </summary>
        /// <param name="objSet">Array di identificatori degli oggetti implicati nella lettura</param>
        /// <param name="sr">Struttura per la raccolta dei risultati</param>
        /// <param name="bResultFilled">Flag che qualche dato è stao ricevuto</param>
        /// <returns>Flag che tutto è andato bene</returns>
        protected bool AskForGenericEvents(FIODatabaseType dbType, UInt16 LastKnown, IStrategyResult sr, ref bool bResultFilled)
        {
            try
            {
                //Rinunciando all'estrazione in PP leggo una intera finestra e procedo alla estrazione fino all'evento già noto (o, meglio, fino all'ultimo evento mancante visto che nel FIO2 è presente un progressivo per identificarli)
                uint iOffset = 0;
                uint sizeReg = (uint)(REC_ALARMS_FOR_WINDOW * REC_ALARMS_REGISTERS);
                List<MeterEvent> tmpLista = new List<MeterEvent>();

                while (true)
                {
                    //Lettura finestra EVENTI (per ora tralascio la possibilità degli ALLARMI)
                    FioLogicalObject x = new FioLogicalObject(FIOModule.FIO2, 1, dbType, (ushort)(1000 + iOffset));
                    byte[] bWindowBuffer = _Protocol.ReadLogicalObject((dbType == FIODatabaseType.Alarm) ? FIOObjectId.AlarmRecord : FIOObjectId.EventRecord, x, sizeReg, true);

                    //Estrazione eventi
                    if (!_DataManager.ExtractRecEvents(bWindowBuffer, REC_ALARMS_FOR_WINDOW, LastKnown, tmpLista))
                    {
                        if (tmpLista.Any())
                        {
                            //Aggiornamento per evitare le riletture degli eventi
                            //Simone//Verificare che la lista degli eventi riportata all'MDM non crei problemi (alcune volte potrebbe essere vuota)
                            anagrafica.CODEVE1 = tmpLista.Max(t => t.ProgressivoEvento).ToString();
                            sr.Events.AddRange(tmpLista.Distinct(new MeterEventEqualityComparer()));
                        }
                        LoggerManager.Debug("Id {0} - Read {1} events - Last known {2}", anagrafica.IDTLT, tmpLista.Count, LastKnown);
                        return true;
                    }
                    iOffset += sizeReg;
                }
                //FIOObjectId recordId = (dbType == FIODatabaseType.Alarm) ? FIOObjectId.LoggedAlarmsCnt : FIOObjectId.LoggedEventsCnt;
                //UInt16 usCnt;
                //if (!ReadUint(recordId, out usCnt))
                //    return false;
                //LoggerManager.Debug("ID {0} - Current event counter is {1}", anagrafica.IDTLT, usCnt);
                //if (usCnt > LastKnown)
                //{
                //    List<MeterEvent> tmpLista;
                //    do
                //    {
                //        LoggerManager.Debug("ID {0} - Detected {1} new event(s) after {2}", anagrafica.IDTLT, usCnt - LastKnown, LastKnown);
                //        tmpLista = LoadRecAllarms(dbType, 0, usCnt, LastKnown);
                //        UInt16 usNuovoCnt;
                //        if (!ReadUint(recordId, out usNuovoCnt))
                //            return false;
                //        if (usNuovoCnt == usCnt)    //Se nel frattempo c'è stato un nuovo evento butto tutte le letture e ricomincio da capo
                //            break;
                //        usCnt = usNuovoCnt;
                //    } while (true);

                //    if (tmpLista == null)
                //        return false;
                //    if (tmpLista.Any())
                //    {
                //        sr.Events.AddRange(tmpLista);
                //        bResultFilled = true;
                //    }
                //}
                //return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception extracting Events: {1}", ex, anagrafica.IDTLT, ex.Message);
                return false;
            }
        }

        protected List<MeterEvent> LoadRecAllarms(FIODatabaseType dbType, UInt16 Offset, UInt16 Current, UInt16 LastKnown)
        {
            LoggerManager.Debug("ID {0} - Reading new events between {1} and {2}", anagrafica.IDTLT, Current, LastKnown + 1);
            UInt16 topRecord = Current;
            UInt16 bottomRecord = LastKnown;
            int records;
            int offsetRegisters;
            int sizeReg = 0;
            List<MeterEvent> lResult = new List<MeterEvent>();
            while (Current > bottomRecord)
            {
                records = Math.Min((Current - bottomRecord), REC_ALARMS_FOR_WINDOW);
                sizeReg = records * REC_ALARMS_REGISTERS;
                topRecord = (UInt16)(bottomRecord + records);
                offsetRegisters = (Current - topRecord) * REC_ALARMS_REGISTERS;
                LoggerManager.Debug("ID {0} - Reading new events between {1} and {2}", anagrafica.IDTLT, topRecord, bottomRecord + 1);
                FioLogicalObject x = new FioLogicalObject(FIOModule.FIO2, 1, dbType, (ushort)(1000 + Offset + offsetRegisters));
                byte[] bWindowBuffer = _Protocol.ReadLogicalObject((dbType == FIODatabaseType.Alarm) ? FIOObjectId.AlarmRecord : FIOObjectId.EventRecord, x, (uint)sizeReg, true);

                lResult.AddRange(_DataManager.ExtractRecAlarms(bWindowBuffer, topRecord, bottomRecord));
                bottomRecord = topRecord;
            }
            return lResult;

            //Altra possibilità, forse migliore perché impedisce il loop infinito (verificato con fio2-testGN
            //Calcolo il numero di eventi da leggere
            //Procedo con la lettura dall'indice del più recente all'indice del più vecchio
            //Se nel corso della lettura arrivano nuovi eventi gli indici non corrisponderanno più: il più vecchio sarà sfuggito alla lettura e ci sarà
            //un doppione tra gli eventi letti.
            //A fine ciclo quindi effettuo una nuova lettura del contatore eventi e se differente dal precedente procedo alla lettura (in testa)
            //dei nuovi eventi e (in coda) di quelli che mi sono 'scappati'
        }

        #endregion

        #region Allarmi
        protected CommunicationMode SetAllamMode(CommunicationMode communicationMode)
        {
            if (CheckCallingAlarm() > 0)
                return CommunicationMode.Alarm;
            return communicationMode;

        }
        protected UInt16 CheckCallingAlarm()
        {
            UInt16 usAll;
            if (!ReadUint(FIOObjectId.LoggedAlarmsCnt, out usAll))
                return 0; // segnare errore 
            if (usAll != 0)
                return usAll;
            return 0;
        }
        protected override bool AskForAlarms(IStrategyResult sr, ref bool bResultFilled)
        {
            //Meglio non eseguire per non avere conflitti con i progressivi
            //ushort DB_CodEve;
            //DB_CodEve = UInt16.Parse(anagrafica.CODEVE2);
            //return AskForGenericEvents(FIODatabaseType.Alarm, DB_CodEve, sr, ref bResultFilled);
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info("ID {0} - Alarm request phase skipped for {1}", anagrafica.IDTLT, executeResult);
                return false;
            }


            //Cancellazione degli allarmi
            UInt16 usTmp;
            if (!ReadUint(FIOObjectId.LoggedAlarmsCnt, out usTmp))
                return false;



            LoggerManager.Debug("ID {0} - Detected {1} active alarm(s)", anagrafica.IDTLT, usTmp);


            if (usTmp != 0)
            {
                //chiamata in allarme 
                // RDB.GRA = A
                //sr.CommMode = CommunicationMode.Alarm;
                // 
                if (!WriteObject(new FioMnemonicObject(FIOObjectId.AlarmDelete), FIO_ECUDataManager.FIOFormatValue(usTmp)))
                {
                    LoggerManager.Error("ID {0} - Error deleting alarms", anagrafica.IDTLT);
                    return false;
                }
                LoggerManager.Debug("ID {0} - {1} alarm(s) removed", anagrafica.IDTLT, usTmp);
            }
            return false;
        }

        #endregion
        protected bool GetLineNumber(out ushort uLine)
        {
            //ushort uLine;
            if (!ReadUint(FIOObjectId.NumberLine, out uLine))
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - No data for '{FIOObjectId.NumberLine}'");
                return false;
            }
            return true;
        }
        //Metodo di comodo per leggere registri Uint
        protected bool ReadUint(FIOObjectId registerId, out UInt16 usResult)
        {
            byte[] result = ReadObject(new FioMnemonicObject(registerId, FIOChannel.Default), false);
            if (result == null)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Error reading {registerId}");
                usResult = 0;
                return false;
            }
            if (FIO_ECUDataManager.EstraiValore(result, 0, out usResult) == 0)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Wrong buffer size received for {registerId}");
                usResult = 0;
                return false;
            }
            return true;
        }

        #region DBases

        /// <summary>
        /// Ricerca slave di LOG
        /// Ogni lettura finisce in strategy result come lettura singola, verranno poi riprocessate in PostProcessing
        /// </summary>
        /// <param name="sr">Strategy Result in cui inserire le Readings</param>
        /// <param name="bResultFilled">True se almeno un elemento è stato recuperato</param>
        /// <returns>Vero se TUTTE le letture hanno avuto successo</returns>
        protected bool AskForDbases(IStrategyResult sr)
        {
            ModbusListHelper helper = GetMinimumHelper();
            if (helper != null)
                return ReadLogger(sr, helper);
            return false;
        }

        protected virtual ModbusListHelper GetMinimumHelper()
        {
            ModbusListHelper helper1 = new ModbusListHelper(_Protocol, FIOChannel.Default, 1);
            ModbusListHelper helper2 = new ModbusListHelper(_Protocol, FIOChannel.Default, 2);
            ModbusListHelper helper3 = new ModbusListHelper(_Protocol, FIOChannel.Default, 3);
            TimeSpan Sampling1 = helper1.SetupHelper() ? helper1.SamplingTime : TimeSpan.MaxValue;
            TimeSpan Sampling2 = helper2.SetupHelper() ? helper2.SamplingTime : TimeSpan.MaxValue;
            TimeSpan Sampling3 = helper3.SetupHelper() ? helper3.SamplingTime : TimeSpan.MaxValue;
            if (Sampling1 < Sampling2 && Sampling1 < Sampling3)
            {
                LoggerManager.Debug("Id {0} - Read record from Logger #1", anagrafica.IDTLT);
                return helper1;
            }
            if (Sampling2 < Sampling3)
            {
                LoggerManager.Debug("Id {0} - Read record from Logger #2", anagrafica.IDTLT);
                return helper2;
            }
            if (Sampling3 != TimeSpan.MaxValue)
            {
                LoggerManager.Debug("Id {0} - Read record from Logger #3", anagrafica.IDTLT);
                return helper3;
            }
            return null;
        }

        protected bool ReadLogger(IStrategyResult sr, ModbusListHelper LoggerHelper)
        {
            //Get limiti in Device Time
            DateTime BeginRequest = GetBeginOfRequest();
            BeginRequest = _DataManager.BaseTime.ConvertRemoteToUTC(BeginRequest) + _DataManager.BaseTime.Device.BaseUtcOffset + TimeSpan.FromSeconds(1);
            LoggerManager.Debug("Id {0} - Read missing LOGS since {1}", sr.IDTLT, BeginRequest);
            DateTime EndRequest = DateTime.UtcNow + _DataManager.BaseTime.Device.BaseUtcOffset;
            List<MeasureDescriptor> Result = LoggerHelper.ReadAll(BeginRequest, EndRequest);
            if (Result == null)
                return false;
            _DataManager.InsertLogsInSingleSamples(sr, Result);
            //_DataManager.ClearMeasuresContainer(); Questo si può fare solo se siamo sicuri che non ci sono misure di tipo diverso di quelle del log
            return true;
        }

        protected DateTime GetBeginOfRequest()
        {
            //Timestamp espressi in RemoteTime
            IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();
            DateTime[] possible_begin = new DateTime[4];
            possible_begin[0] = pdrInfoSource.GetLastTimestamp(anagrafica.KPDR, anagrafica.IDTLT);
            possible_begin[1] = StrategyFreshInfoManager.Load(anagrafica.IDTLT).LastMeasure;
            possible_begin[2] = anagrafica.DTI;
            possible_begin[3] = DateTime.Today - TimeSpan.FromDays(30); //Inserito come sicurezza per evitare di chiedere troppi dati
            return possible_begin.Max();
        }

        #endregion

        protected override FIOECUCommandsFromMDM GetSpecificCommand
        {
            get
            {
                return new FIO2CommandsFromMDM();
            }
        }

        #endregion

        #region --------------------- T X -------------------------------------

        //Al contrario del caso standard, in cui vado a leggere la composizione del LOG, qui sono io ad imporre la composizione!
        static readonly FioLogParameters.VartabElement[] LogElementsFio2 = new FioLogParameters.VartabElement[] {
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Pu, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT, Channel = 1 },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Pu, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT, Channel = 2 },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.P, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Qb, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT, Channel = 1 },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Qb, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT, Channel = 2 },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Apertura, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT, Channel = 1 },
                new FioLogParameters.VartabElement() { otGrandezza = OutType.Apertura, tSourceType = FioLogParameters.FIOECUvartabType.varTab_FLOAT, Channel = 2 }
            };

        protected override FioLogParameters.VartabElement[] getLogElements()
        {
            return LogElementsFio2;
        }

        /// <summary>
        /// _Verifica, ed eventuale inizializzazione, dei log veloci su ciascun canale
        /// </summary>
        /// <returns>True se almeno un canale è pronto</returns>
        protected override bool CheckFastLog()
        {
            InfoLog = new ScanLogInfo[2];

            EcuDatabases.FastLogEnabled = CheckFastLog(FIOModule.FIO2);
            InfoLog[0] = PrepareScanLogFor(GetLastTimestampReadFromLog(true));

            EcuDatabases.SacTimeToCheckForLogOfLine1 = EcuDatabases.SacTimeToCheckForLogOfLine2 = (EcuDatabases.FastLogEnabled) ? DateTime.MinValue : DateTime.MaxValue;
            return EcuDatabases.FastLogEnabled;
        }


        /// <summary>
        /// Lettura dati in RealTimeStandard dai canali disponibili
        /// </summary>
        /// <param name="sr">Struttura dati di supporto</param>
        /// <returns>True se qualche dato è stato ricevuto</returns>
        protected override bool ExecuteRealTimeDataReading(IStrategyResult sr)
        {
            bool bResult = false;
            //GSM signal strength
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.CampoGSM), sr);
            //Diagnostica
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Diagnostic), sr);
            //MaintenanceStatus.
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.MaintenanceStatus), sr);
            ////Stato della Limitazione di portata
            //bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.LIM_status), sr);
            //Portata calcolata corretta linea 1
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Qb1), sr);
            //Portata calcolata corretta linea 2
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Qb2), sr);
            ////Ingressi digitali -> Inseriti nella RtMacroBlock2
            //bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.DigICurrentValue), sr);
            ////Setpoint della pressione
            //bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.P_SetPoint), sr);
            //Allarmi analogici e digitali: più efficiente delle due spezzature ma con una risposta superiore ai 256 byte e quindi non legale pe MODBUS
            //bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Rec_All_All), sr);
            //Allarmi analogici
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Rec_All_Ai), sr);
            //Allarmi digitali
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Rec_All_Dig), sr);  //Potrebbe essere rimosso se non ci interessano più
            //Grandezze Analogiche + Ingressi Digitali
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.RtMacroBlock2), sr);

            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.RtMacroBlockStatus), sr);

            //contatori
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.Counters), sr);      //con una sola lettura acquisisco coefficienti di linearizzazione e valori per tutte e tre le grandezze analogiche
            return bResult;
        }


        /// <summary>
        /// Lettura dati in RealTimeStandard dai canali disponibili
        /// </summary>
        /// <param name="sr">Struttura dati di supporto</param>
        /// <returns>True se qualche dato è stato ricevuto</returns>
        protected override bool ExecuteRealTimeReadingStd(IStrategyResult sr)
        {
            bool bResult = ExecuteRealTimeDataReading(sr);
            //bResult |= RealTimeECUFastLog(sr, DateTime.Now); Purtroppo la struttura dati dove inserire i record di LOG è il discriminante per la gestione 24h, per utilizzizare i log 30" nella STD occorre cambiare questa discriminante

            AskForEvents(sr, ref bResult);
            return bResult;
        }


        protected override void SetupSpecifiDataStructures(RealTimeDataResults rtdrBuffer, RealTimeDataResults rtdrWork, int n)
        {
            //Instanziazione oggetti per copia di accesso per letture asincrone
            rtdrBuffer.rtParameter = new FIO_RealTimeParameter(n);
            rtdrBuffer.rtReading = new FIO2_RealTimeReading();

            //Instanziazione oggetti per copia di lavoro in strategia
            rtdrWork.rtParameter = new FIO_RealTimeParameter(n);                       //Pezzi di dati saranno copiati da qui alla struttura principale quando disponibili
            rtdrWork.rtReading = new FIO2_RealTimeReading();                              //L'intera struttura viene swappata con la principale quando dati più freschi sono disponibili
            rtdrWork.lLoggedMeasures = (rtdrBuffer.lLoggedMeasures == null) ? null : new List<RecordLOG>(); //Un valore null indica che non c'è bisogno del log
            rtdrWork.IDTLT = rtdrBuffer.IDTLT;
            rtdrWork.Cost = Costruttore.FIORENTINI_FIO2;
        }

        protected override bool RealTimeReadingsECUFastSample(IStrategyResult sr)
        {
            bool bResult = false;
            //Macroblocco Master        (1)
            //bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.RtMacroBlock7), sr);   
            //Macroblocco Acquisizione  (2)
            bResult |= StoreObject(new FioMnemonicObject(FIOObjectId.RtMacroBlock2), sr);
            //Macroblocco Allarmi       (7)

            //Macroblocco Sistema FIO   (9)

            return bResult;
        }

        protected override BufferCacheDbHelper BuildDBHelper()
        {
            return new BufferCacheDbHelper2(anagrafica.IDTLT, _Protocol);
        }

        protected override void ParametersRequestForECU(FIOChannel module, IStrategyResult sr)
        {
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.FIO_mode, module));
            ParameterToLoad.Add(new FioMnemonicObject(FIOObjectId.AirRelativeDensity, module));
            base.ParametersRequestForECU(module, sr);
        }

        #endregion

        #region firmware download
        protected override uint getSegmentLength()
        {
            return 1024;
        }

        protected override bool getSlaveAndAreaValues(string fileName, out byte slave, out Area area)
        {
            byte[] tmpSegment;
            availableCommands.FirmwareCache.Read(fileName, 0, 6, out tmpSegment);
            string fileType = Encoding.ASCII.GetString(tmpSegment);

            area = Area.UpgradeFirmware;
            if (string.Equals(fileType, "FIO2 H", StringComparison.Ordinal))
            {
                slave = 0;
            }
            else if (string.Equals(fileType, "FIO2 L", StringComparison.Ordinal))
            {
                slave = 1;
            }
            else
            {
                LoggerManager.Warn("This is not a FIO2 firmware file");
                slave = 0;
                return false;
            }
            return true;
        }

        #endregion
    }
    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class FIO2CommandsFromMDM : FIOECUCommandsFromMDM
    {
        /// <summary>
        /// Esegue la ricerca della stringa Key per verificare se corrisponde ad un Comando implementato, in caso affermativo effettua il
        /// parse dei parametri e prepara la lista di messaggi da inviare per l'esecuzione della richiesta.
        /// In caso di anomalia viene riportato il valore 'null' e la variabile ErrorMessage contiene la descrizione dell'anomalia.
        /// </summary>
        /// <param name="sKey">Comando da implementare</param>
        /// <param name="value">Stringa di parametri</param>
        /// <returns>Se il comando e i parametri sono validi riporta la lista dei messaggi</returns>
        //protected override List<FioObjectReport> Encode(MdmCommand CommandCode, string value)
        //{
        //    int iParameterRequired = -1;
        //    string[] sValues = value.Split(';');
        //    try
        //    {
        //        switch (CommandCode)
        //        {
        //            case MdmCommand.RIFTEL10:
        //            iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel10(sValues[0], sValues[1], porta);
        //                }
        //                break;
        //            case MdmCommand.RIFTEL20:
        //                iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel20(sValues[0], sValues[1], porta);
        //                }
        //                break;
        //            case MdmCommand.RIFTEL30:
        //                iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel30(sValues[0], sValues[1], porta);
        //                }
        //                break;
        //            case MdmCommand.RIFTEL40:
        //                iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel40(sValues[0], sValues[1], porta);
        //                }
        //                break;

        //            case MdmCommand.RIFTEL50:
        //                iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel40(sValues[0], sValues[1], porta);
        //                }
        //                break;

        //            case MdmCommand.RIFTEL60:
        //                iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel40(sValues[0], sValues[1], porta);
        //                }
        //                break;
        //            case MdmCommand.RIFTEL70:
        //                iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel40(sValues[0], sValues[1], porta);
        //                }
        //                break;
        //            case MdmCommand.RIFTEL80:
        //                iParameterRequired = 3;
        //                if (sValues.Length == 3)
        //                {
        //                    ushort porta;
        //                    ushort.TryParse(sValues[2], out porta);
        //                    return Command_RifTel40(sValues[0], sValues[1], porta);
        //                }
        //                break;


        //            //Comandi Fase 2
        //            case MdmCommand.FIO2_FLOWMEASURECONFIG:     //(int) Linea; (bool 0/1) DirectMeasure; (UInt16) FreqPress; (int) TipoPeso; (string) RegType
        //                iParameterRequired = 5;
        //                if (sValues.Length == 5)
        //                {
        //                    int Linea = int.Parse(sValues[0]);
        //                    bool DirectMeasure = (sValues[1] == "1");
        //                    ushort FreqPress = ushort.Parse(sValues[2]);
        //                    int TipoPeso = int.Parse(sValues[3]);
        //                    string RegType = sValues[4];
        //                    return Command_FlowMeasureConfig(Linea, DirectMeasure, FreqPress, TipoPeso, RegType);
        //                }
        //                break;
        //            //case MdmCommand.FIO2_FLOWMEASURESETUP:     //(float) Density; (float) K01; (float) Kf1; (float) K02; (float) Kf2
        //            //    iParameterRequired = 5;
        //            //    if (sValues.Length == 5)
        //            //    {
        //            //        float Density = float.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //            //        float K01 = float.Parse(sValues[1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //            //        float Kf1 = float.Parse(sValues[2].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //            //        float K02 = float.Parse(sValues[3].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //            //        float Kf2 = float.Parse(sValues[4].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //            //        return Command_FlowMeasureSetup(Density, K01, Kf1, K02, Kf2);
        //            //    }
        //            //    break;
        //            case MdmCommand.FIOECU_FLOWMEASUREMENT:     //FIOECU_FLOWMEASURE: (float) RelDens; (float) Ktemp; (ushort) SetCmd; <CAMPO_VUOTO>; (ushort) RegID; (ushort) PresChannel
        //                iParameterRequired = 7;
        //                if (sValues.Length == 7)
        //                {
        //                    float RelDens = float.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //                    float K0_1 = float.Parse(sValues[2].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //                    float Kf_1 = float.Parse(sValues[3].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //                    float K0_2 = float.Parse(sValues[5].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //                    float Kf_2 = float.Parse(sValues[6].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        //                    //string RegType = StringByteHelper.DecodeOctetStringAsAsciiString(sValues[3], false);
        //                    return Command_FlowMeasurement(RelDens, sValues[1], K0_1, Kf_1, sValues[4], K0_2, Kf_2);
        //                }
        //                break;

        //            default:
        //                return base.Encode(CommandCode, value);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //Log errore nel parsing
        //        ErrorMessage = string.Format("Exception parsing command '{0}': {1}", CommandCode, ex.ToString());
        //        return null;
        //    }
        //    ErrorMessage = string.Format("Wrong number of parameters for '{0}' command: provided {1} instead of {2}", CommandCode, sValues.Length, iParameterRequired);
        //    return null;
        //}

        protected override List<FioObjectReport> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.RIFTEL10:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort.TryParse(sValues[2], out ushort porta);
                            return Command_RifTel10(sValues[0], sValues[1], porta);
                        }
                        break;
                    case MdmCommand.RIFTEL20:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort.TryParse(sValues[2], out ushort porta);
                            return Command_RifTel20(sValues[0], sValues[1], porta);
                        }
                        break;
                    case MdmCommand.RIFTEL30:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort.TryParse(sValues[2], out ushort porta);
                            return Command_RifTel30(sValues[0], sValues[1], porta);
                        }
                        break;
                    case MdmCommand.RIFTEL40:
                    case MdmCommand.RIFTEL50:
                    case MdmCommand.RIFTEL60:
                    case MdmCommand.RIFTEL70:
                    case MdmCommand.RIFTEL80:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort.TryParse(sValues[2], out ushort porta);
                            return Command_RifTel40(sValues[0], sValues[1], porta);
                        }
                        break;
                    //Comandi Fase 2
                    case MdmCommand.FIO2_FLOWMEASURECONFIG:     //(int) Linea; (bool 0/1) DirectMeasure; (UInt16) FreqPress; (int) TipoPeso; (string) RegType
                        iParameterRequired = 5;
                        if (sValues.Length == 5)
                        {
                            int Linea = int.Parse(sValues[0]);
                            bool DirectMeasure = (sValues[1] == "1");
                            ushort FreqPress = ushort.Parse(sValues[2]);
                            int TipoPeso = int.Parse(sValues[3]);
                            string RegType = sValues[4];
                            return Command_FlowMeasureConfig(Linea, DirectMeasure, FreqPress, TipoPeso, RegType);
                        }
                        break;
                    //case MdmCommand.FIO2_FLOWMEASURESETUP:     //(float) Density; (float) K01; (float) Kf1; (float) K02; (float) Kf2
                    //    iParameterRequired = 5;
                    //    if (sValues.Length == 5)
                    //    {
                    //        float Density = float.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                    //        float K01 = float.Parse(sValues[1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                    //        float Kf1 = float.Parse(sValues[2].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                    //        float K02 = float.Parse(sValues[3].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                    //        float Kf2 = float.Parse(sValues[4].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                    //        return Command_FlowMeasureSetup(Density, K01, Kf1, K02, Kf2);
                    //    }
                    //    break;
                    case MdmCommand.FIOECU_FLOWMEASUREMENT:     //FIOECU_FLOWMEASURE: (float) RelDens; (float) Ktemp; (ushort) SetCmd; <CAMPO_VUOTO>; (ushort) RegID; (ushort) PresChannel
                        iParameterRequired = 7;
                        if (sValues.Length == 7)
                        {
                            float RelDens = float.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float K0_1 = float.Parse(sValues[2].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float Kf_1 = float.Parse(sValues[3].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float K0_2 = float.Parse(sValues[5].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float Kf_2 = float.Parse(sValues[6].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            //string RegType = StringByteHelper.DecodeOctetStringAsAsciiString(sValues[3], false);
                            return Command_FlowMeasurement(RelDens, sValues[1], K0_1, Kf_1, sValues[4], K0_2, Kf_2);
                        }
                        break;

                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = string.Format("Exception parsing command '{0}': {1}", CommandCode, ex.ToString());
                return null;
            }
            ErrorMessage = string.Format("Wrong number of parameters for '{0}' command: provided {1} instead of {2}", CommandCode, sValues.Length, iParameterRequired);
            return null;
        }

        protected List<FioObjectReport> Command_FlowMeasureConfig(int Linea, bool DirectMeasure, UInt16 FreqPress, int TipoPeso, string RegType)
        {
            FIOObjectId[] IdVector = (Linea != 2)
                ? new FIOObjectId[] { FIOObjectId.InputCounterType, FIOObjectId.PulseTypeSelector1, FIOObjectId.FlowMeasureBlock1 }
                : new FIOObjectId[] { FIOObjectId.InputCounterType, FIOObjectId.PulseTypeSelector2, FIOObjectId.FlowMeasureBlock2 };
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            FioMnemonicObject spObj;
            List<byte> SuperBuffer = new List<byte>(20);    //Per il blocco dati su FIO_SYSTEM
            if (DirectMeasure)
            {
                byte[] buffer;                              //Per il Blocco dati su ACQUISITION (necessario solo per misure dirette)
                //FreqPres indica 0:HF 1:BF
                buffer = FIO_ECUDataManager.FIOFormatValue(FreqPress);
                spObj = new FioMnemonicObject(IdVector[0], FIOChannel.Default);
                lObjectReports.Add(new FioObjectReport(spObj, buffer));

                UInt32 config;
                config = (TipoPeso == 4) ? 0x00010000 : (UInt32)TipoPeso;
                //Netto         Lordo
                buffer = FIO_ECUDataManager.FIOFormatValue(config);
                spObj = new FioMnemonicObject(IdVector[1], FIOChannel.Default);
                lObjectReports.Add(new FioObjectReport(spObj, buffer));

                SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)0));
                SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)Linea)); //Non servirebbe ma ci devo scrivere qualcosa
            }
            else
            {
                SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)1));
                SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue(FreqPress));
            }
            SuperBuffer.AddRange(Encoding.ASCII.GetBytes(RegType.PadRight(16, ' ').Substring(0, 16)));
            spObj = new FioMnemonicObject(IdVector[2], FIOChannel.Default);
            lObjectReports.Add(new FioObjectReport(spObj, SuperBuffer.ToArray()));

            return lObjectReports;
        }

        protected List<FioObjectReport> Command_FlowMeasurement(float Density, string unused1, float K01, float Kf1, string unused, float K02, float Kf2)
        {
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            FioMnemonicObject spObj;
            byte[] buffer;
            buffer = FIO_ECUDataManager.FIOFormatValue(Density);
            spObj = new FioMnemonicObject(FIOObjectId.AirRelativeDensity, FIOChannel.Default);
            lObjectReports.Add(new FioObjectReport(spObj, buffer));

            List<byte> SuperBuffer = new List<byte>(8);
            SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue(K01));
            SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue(Kf1));
            spObj = new FioMnemonicObject(FIOObjectId.IndirectFloConstantsLine1, FIOChannel.Default);
            lObjectReports.Add(new FioObjectReport(spObj, SuperBuffer.ToArray()));

            SuperBuffer = new List<byte>(8);
            SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue(K02));
            SuperBuffer.AddRange(FIO_ECUDataManager.FIOFormatValue(Kf2));
            spObj = new FioMnemonicObject(FIOObjectId.IndirectFloConstantsLine2, FIOChannel.Default);
            lObjectReports.Add(new FioObjectReport(spObj, SuperBuffer.ToArray()));

            return lObjectReports;
        }

        protected override List<FioObjectReport> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            switch (tipo.ToUpper())
            {
                case "GSM":
                case "GPRS":
                    return Command_RifCentro(tipo, indirizzo, porta, FIOObjectId.CallCentroInfo1);
                case "SMS":
                case "MAIL":
                    return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo1);
                default:
                    ErrorMessage = string.Format("'{0}' type not implemented for this device", tipo);
                    return null;
            }
        }

        protected List<FioObjectReport> Command_RifTel20(string tipo, string indirizzo, ushort porta)
        {

            switch (tipo.ToUpper())
            {
                case "GSM":
                case "GPRS":
                    return Command_RifCentro(tipo, indirizzo, porta, FIOObjectId.CallCentroInfo2);
                case "SMS":
                case "MAIL":
                    return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo2);
                default:
                    ErrorMessage = string.Format("'{0}' type not implemented for this device", tipo);
                    return null;
            }
        }
        protected List<FioObjectReport> Command_RifTel30(string tipo, string indirizzo, ushort porta)
        {
            switch (tipo.ToUpper())
            {
                case "GSM":
                case "GPRS":
                    return Command_RifCentro(tipo, indirizzo, porta, FIOObjectId.CallCentroInfo3);
                case "SMS":
                case "MAIL":
                    return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo3);
                default:
                    ErrorMessage = string.Format("'{0}' type not implemented for this device", tipo);
                    return null;
            }

        }
        protected List<FioObjectReport> Command_RifTel40(string tipo, string indirizzo, ushort porta)
        {
            switch (tipo.ToUpper())
            {
                case "GSM":
                case "GPRS":
                    return Command_RifCentro(tipo, indirizzo, porta, FIOObjectId.CallCentroInfo4);
                case "SMS":
                case "MAIL":
                    return Command_RifTel(tipo, indirizzo, porta, FIOObjectId.CallStrategyInfo4);
                default:
                    ErrorMessage = string.Format("'{0}' type not implemented for this device", tipo);
                    return null;
            }

        }


        private List<FioObjectReport> Command_RifCentro(string tipo, string indirizzo, ushort porta, FIOObjectId Id)
        {

            string sCompleteAddress = indirizzo;
            if (porta != 0)
                sCompleteAddress += ":" + porta.ToString();
            if (sCompleteAddress.Length > 22)
            {
                ErrorMessage = string.Format("Address field is too long: '{0}' is {1} byte long when the max is 22", indirizzo, indirizzo.Length);
                return null;
            }
            byte[] txBuffer = new byte[22];

            Array.Copy(Encoding.ASCII.GetBytes(sCompleteAddress), 0, txBuffer, 0, sCompleteAddress.Length);

            FioMnemonicObject spObj = new FioMnemonicObject(Id, FIOChannel.Default);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, txBuffer));
            return lObjectReports;
        }


        private List<FioObjectReport> Command_RifTel(string tipo, string indirizzo, ushort porta, FIOObjectId Id)
        {
            // da rifare tipo per forza sms ! 
            // in primo buffer attivo => sempre 1 
            string sCompleteAddress = indirizzo;
            //if (porta != 0)
            //    sCompleteAddress += ":" + porta.ToString();
            if (sCompleteAddress.Length > 40)
            {
                ErrorMessage = string.Format("Address field is too long: '{0}' is {1} byte long when the max is 22", indirizzo, indirizzo.Length);
                return null;
            }
            byte[] txBuffer = new byte[42];
            // portare il buffer a 42
            switch (tipo.ToUpper())
            {
                case "SMS":
                case "MAIL":
                    txBuffer[1] = 0x01; // attivo notification vi sms O via mail 
                    break;
                //case "GSM":
                //    txBuffer[1] = 0x01;
                //    break;
                //case "GPRS":
                //    txBuffer[1] = 0x02;
                //    break;

                default:
                    ErrorMessage = string.Format("'{0}' type not implemented for this device", tipo);
                    return null;
            }
            Array.Copy(Encoding.ASCII.GetBytes(sCompleteAddress), 0, txBuffer, 2, sCompleteAddress.Length);

            FioMnemonicObject spObj = new FioMnemonicObject(Id, FIOChannel.Default);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, txBuffer));

            // con le modifiche web 
            // sara in porta piu avanti 
            byte[] actBuff = new byte[2];
            actBuff[1] = 0x02;
            FioMnemonicObject spObjAct = new FioMnemonicObject(FIOObjectId.SMSActive, FIOChannel.Default);
            // To do Modificare web per farlo arrivare nel terzo parametro (porta) per il tipo sms 
            lObjectReports.Add(new FioObjectReport(spObjAct, actBuff));


            return lObjectReports;
        }

        protected override List<FioObjectReport> Command_ModStatus(ushort modus)
        {
            if ((modus & 0xFF7F) > 3)
            {
                ErrorMessage = string.Format("Invalid Operation Mode: '{0}'", modus);
                return null;
            }
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();

            //UInt16 usBackPresuureEnable = (UInt16) (((modus & 0x0080) == 0) ? 0 : 1);
            //FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.BackPressureEnable);
            //lObjectReports.Add(new FioObjectReport(spObj, FIO_ECUDataManager.FIOFormatValue(usBackPresuureEnable)));

            //FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.MOD_status);
            //lObjectReports.Add(new FioObjectReport(spObj, FIO_ECUDataManager.FIOFormatValue((UInt16)(modus & 0xFF7F))));
            UInt32 uFio2OPC_mode = (UInt32)(((modus & 0x0080) == 0) ? 0 : 0x10000);
            uFio2OPC_mode += (UInt32)(modus & 0xFF7F);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.FIO2OPCmode);
            lObjectReports.Add(new FioObjectReport(spObj, FIO_ECUDataManager.FIOFormatValue(uFio2OPC_mode)));

            return lObjectReports;

        }
        protected override List<FioObjectReport> Command_FlowLimit(UInt16 usMode, float fQlim, float fDeadBand, float fInsBand, float fPmin, int iTrq, int iTmax_q)
        {
            List<byte> lbyFullMessage = new List<byte>();
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usMode));                         //Enable
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fQlim));                          //Qlim
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fDeadBand));                      //DeadBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fInsBand));                       //InsBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fPmin));                          //Pmin
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt32)iTrq));                   //Trq
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt32)iTmax_q));                //Tmax_q
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((ushort)0));                      //LIM_SetCmd <- Attivazione compresa nel corpo

            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParLimitation, FIOChannel.Default);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));
            return lObjectReports;
        }
        protected override List<FioObjectReport> Command_Common(float fDeadBand, float fInsBand, float fPuMax, float fPuMin, ushort usDurInc, ushort usDurDec, ushort usTrp, ushort usTmax, float fVelocity)
        {
            List<byte> lbyFullMessage = new List<byte>();
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usDurInc));                       //DurInc
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usDurDec));                       //DurDec
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usTrp));                          //Trp
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usTmax));                         //Tmax

            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)0));                      //BckPTrheshold
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)0));                      //2 byte non usati

            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fDeadBand));                      //DeadBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fInsBand));                       //InsBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fPuMax));                         //PuMax
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fPuMin));                         //PuMin
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fVelocity));                      //Velocity
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(1));                              //Abilitazione   <- Abilitazione compresa nel corpo

            //CompleteObject co = new CompleteObject(FIOObjectId.ParCommons, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParCommons, FIOChannel.Default);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));
            return lObjectReports;
        }
        protected override List<FioObjectReport> Command_CustomDisconnection(bool Close, DateTime timestamp, float P, float Q)
        {
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParRemoteShtdwn, FIOChannel.Default);

            List<byte> lbyFullMessage = new List<byte>();
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((ushort)((Close) ? 1 : 0)));      //Enable
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((ushort)0));                      //Ignored
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((ushort)0));                      //Ignored
            //if (timestamp.IsDaylightSavingTime())                                                //§§§ da rivedere con il nuovo BaseTime
            //    timestamp -= TimeSpan.FromHours(1);            
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)timestamp.Year));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)timestamp.Month));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)timestamp.Day));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)timestamp.Hour));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((UInt16)timestamp.Minute));

            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(P));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(Q));

            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //AddCompleteCommand(spObj, lbyFullMessage.ToArray(), lObjectReports);
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));


            return lObjectReports;
        }
    }

    class StrategyFreshInfo
    {
        public UInt32 Codeve;
        public DateTime LastMeasure;
        public bool SetupDone;
    }
    static class StrategyFreshInfoManager
    {
        static Dictionary<string, StrategyFreshInfo> FreshInfo = new Dictionary<string, StrategyFreshInfo>();
        public static void Store(string Id, StrategyFreshInfo LastInfo)
        {
            FreshInfo[Id] = LastInfo;
        }
        public static void Update(string Id, DateTime LastMeasure)
        {
            StrategyFreshInfo tmp = Load(Id);
            if (tmp.LastMeasure < LastMeasure)
                tmp.LastMeasure = LastMeasure;
        }
        public static void Update(string Id, UInt32 Codeve)
        {
            StrategyFreshInfo tmp = Load(Id);
            if (tmp.Codeve < Codeve)
                tmp.Codeve = Codeve;
        }
        public static void Update(string Id, bool setup_done)
        {
            StrategyFreshInfo tmp = Load(Id);
            tmp.SetupDone = setup_done;
        }
        public static StrategyFreshInfo Load(string Id)
        {
            StrategyFreshInfo Result;
            if (!FreshInfo.TryGetValue(Id, out Result))
            {
                Result = new StrategyFreshInfo();
                FreshInfo[Id] = Result;
            }
            return Result;
        }
        public static bool Contains(string id)
        {
            return FreshInfo.ContainsKey(id);
        }
    }
}
