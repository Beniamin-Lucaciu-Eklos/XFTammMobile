using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Protocols.ModbusWrappers;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

//#define SaveFioEcuEvents

namespace SACObjects.Communications.Strategies
{
    public class FIO_ECU_Socket_Rx_Strategy : BaseStrategy
    {
        const ushort MAX_NUMBER_OF_EVENTS_PER_CONNECTION = 50;

        protected FIO_ECUProtocol _Protocol { get { return (FIO_ECUProtocol)baseProtocol; } }
        protected FIO_ECUDataManager _DataManager { get { return (FIO_ECUDataManager)BaseDataMan; } }

        protected List<TimeSpan> ValidSamplePeriods;

        protected FIOObjectId[] EventLogSet;
        protected FIOObjectId[] AlarmLogSet;
        protected virtual ushort MAX_NUMBER_OF_EVENTS_IN_A_PDU { get { return 13; } } //FIO1 9 byte x 13 record = 117 byte totali; FIO2 9 byte x 22 record = 198 byte totali

        //------------------------------------------------------------------------------------------------
        //   M E T O D I   P U B B L I C I
        //------------------------------------------------------------------------------------------------

        public FIO_ECU_Socket_Rx_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new FIO_ECUDataManager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled); // Il FIO non gestisce il DST nei LOG, per il resto sì!
            ValidSamplePeriods = new List<TimeSpan>
            {
                //TimeSpan.FromHours(1),
                TimeSpan.FromMinutes(15),
                TimeSpan.FromDays(1)
            };
            //Eventi/Allarmi
            EventLogSet = FIO1EventLogSet;
            AlarmLogSet = FIO1AlarmLogSet;
            //

        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            //LoggerManager.Debug($"ID {anagrafica.IDTLT} - Begin of FIO_ECU_Rx_Strategy");
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.FIOECU);
            sr.IDTLT = anagrafica.IDTLT; //<-- Riempire subito questo campo altrimenti il FileStore si arrabbia in fase di scrittura del file se lo trova vuoto
            sr.CommMode = communicationMode;
            bool someDataCollected = false; //Qui viene indicata la presenza di nuovi dati disponibili
            try
            {
                sr.AUX = GetDeviceComposition(); //---------------------- Configurazione del dispositivo
                ((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition = sr.AUX;
                anagrafica.Parameters.parameters.AUX = sr.AUX;

                if (((FIOECUConf)sr.CurrentDeviceConfiguration).DeviceComposition == null)
                    return sr;

                LoggerManager.Info("ID {0} - ECU1 availability: {1}", _Protocol.IsECU1Available, sr.IDTLT);
                LoggerManager.Info("ID {0} - ECU2 availability: {1}", _Protocol.IsECU2Available, sr.IDTLT);

                //SetObject(new FIOECU_LogicalObject(FIOECUObjectId.ParSacAddress), Encoding.ASCII.GetBytes("2.228.97.141    ")); //<-- 16 caratteri
                //SetObject(new FIOECU_LogicalObject(FIOECUObjectId.ParSacAddress), Encoding.ASCII.GetBytes("62.149.207.219  ")); //<-- 16 caratteri

                //SetObject(new FIOECU_LogicalObject(FIOECUObjectId.ParPatrols), new byte[] { 0, 1, 0, 3, 0, 10, 0, 1, 0, 3, 15, 0 });

                //byte[] byResult;
                //Read(new FIOECU_LogicalObject(FIOECUModule.ECU1, FIOECUObjectId.EndOfConventionalDay), out byResult);
                //LoggerManager.Debug("ID {0} - ECU1 End Of Conventional Day: {1}", anagrafica.IDTLT, StringByteHelper.ByteArrayToString(byResult));

                AskForPeriodicData(sr, ref someDataCollected);  //----------------------------------------------------------- Config & Infos

                sr.MeterInfo.ClockDisplacement = AskForClock(sr.DiagnosticInformation).TotalSeconds;  //----------------------------------------- Clock
                AskForDiagnostica(sr);    //------------------------------------------------------------------------------------ DiagnosticInformation
                AskForDbases(sr, ref someDataCollected);   //----------------------------------------------------------------------- Letture
                AskForEvents(sr, ref someDataCollected);   //------------------------------------------------------------------------ Eventi

                AskForAlarms(sr, ref someDataCollected);   //----------------------------------------------------------------------- Allarmi
                //In fase di Post Process viene creata una strategia di supporto ai dati FAST

                SendCommands(sr, new FIOECUCommandsFromMDM());   //----------------------------------------------------------- Comandi
                if ((!someDataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                {
                    LoggerManager.Info("ID {0} - No new data acquired", anagrafica.IDTLT);
                    sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        public override void Terminate()
        {
            LoggerManager.Info("ID {0} - Terminated", anagrafica.IDTLT);
        }

        /// <summary>
        /// La password decifrata presente in anagrafica ha formato diverso a seconda che sia stata estratta dal PDRstore o letta direttamente da db (caso RT) 
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public virtual byte[] GetPassword(string password)
        {
            return StringByteHelper.StringToByteArray(password);
        }

        public override void End()
        {
            try
            {
                LoggerManager.Debug("ID {0} - Sending command END_DATA_COMMUNICATION", anagrafica.IDTLT);
                ActivateCommand(new FioMnemonicObject(FIOObjectId.END_DATA_COMMUNICATION));
                //Mauro Ferrari nella mail del 15-07-2019 conferma che la END_DATA_COMMUNICATION
                //interrompe la comunicazione ed esegue il logout se la comunicazione è cifrata
                //if ((baseProtocol as ModbusSafeProtocol).Logout(GetPassword(anagrafica.Profiles[0].PSW0)) == LoginResult.ProtocolError)
                //{
                //    LoggerManager.Debug("ID {0} - Error sending logout", anagrafica.IDTLT);          
                //}
                LoggerManager.Info("ID {0} - End session", anagrafica.IDTLT);
                baseProtocol.EndSession(true);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception ending session: {1}", ex, anagrafica.IDTLT, ex.Message);
            }
        }

        //------------------------------------------------------------------------------------------------

        /// <summary>
        /// Pubblicazione delle funzioni all'esterno della strategy
        /// </summary>
        /// <param name="rt">Richiesta da eseguire</param>
        /// <param name="sr">Struttura per i risultati (per le Get) o i parametri (per le Set)</param>
        /// <param name="passw"></param>
        /// <returns>Esito esecuzione</returns>
        public override bool ExecuteRequest(Request rt, IStrategyResult sr, byte[] passw)
        {
            return false;
        }

        //------------------------------------------------------------------------------------------------
        //   M E T O D I   P R O T E T T I   E   P R I V A T I
        //------------------------------------------------------------------------------------------------

        /// <summary>
        /// Se le informazioni in anagrafica sono presenti evito di leggere la Configurazione del dispositivo
        /// </summary>
        /// <returns>La stringa di configurazione: indirizzo MODBUS di ECU1 e ECU2, sequenza di Slave per P&CD, per ECU1 e per ECU2 (tutti sepoarati da ';')</returns>
        protected virtual string GetDeviceComposition()
        {
            //TODO (Simone) Inserire in anagrafica (o da qualche altra parte accessibile) la composizione del dispositivo letta l'ultima volta
            //string sFIOECUconfiguration;
            //switch (anagrafica.ADDR)
            //{
            //    case 1:
            //        sFIOECUconfiguration = "0;10;145;124533367;";           //Indirizzo ECU1, Indirizzo ECU2; Sequenza schede P&CD, Sequenza schede ECU1, Sequenza schede ECU2
            //        break;
            //    case 2:
            //        sFIOECUconfiguration = "0;10;145;124533367;124533367";  //Indirizzo ECU1, Indirizzo ECU2; Sequenza schede P&CD, Sequenza schede ECU1, Sequenza schede ECU2
            //        break;
            //    case 0:
            //    default:
            //        sFIOECUconfiguration = string.Empty;
            //        break;
            //}
            string sFIO_configuration = anagrafica.ADDR;

            if (!_Protocol.ValidateFioConfiguration(anagrafica.IDTLT, sFIO_configuration)) //Se la stringa è ben formata NON viene verificata!
            {
                //Se la stringa di configurazione non è ben formata procedo alla scansione del dispositivo per il recupero delle informazioni
                sFIO_configuration = _Protocol.ReadConfiguration(anagrafica.IDTLT);
                if (string.IsNullOrEmpty(sFIO_configuration))
                {
                    executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                    return null;
                }
            }
            return sFIO_configuration;
        }

        //------------------------------------------------------------------------------------------------

        #region Inizializzazione ---------------------------------------------------------------------------------

        readonly private static string[] ParamArrayECUx = new string[] {
            //LOG1
            "1.3.205;0004",     //es. sul 1° slave di tipo 3, a partire dall'indirizzo 205, scrivere l'octet string: 00 04 STOP LOGGING
            "1.3.205;0005",                                                           //ERASE LOGS
            "1.3.214;0384000100011A40",                                               //Campionamento ogni 900 sec <-> 15', memoria ciclica, valori medi, 6720 record <-> 70 giorni
            "1.3.218;0001000200030009000B0000000000000000000000000000000000000000",   //Pu, Pd, %orT, Qm, Qb
            "1.3.205;0003",                                                           //START LOGGING
            //LOG2
            "2.3.205;0004",                                                           //STOP LOGGING
            "2.3.205;0005",                                                           //ERASE LOGS
            "2.3.214;FFFF000100010046",                                               //Campionamento ogni -1 sec <-> 1 giorno, memoria ciclica, valori medi, 70 record <-> 70 giorni
            "2.3.218;00060007000D000B00000000000000000000000000000000000000000000",   //Vb, Vm, Ve, Qb
            "2.3.214;012C000100010120",                                               //Campionamento ogni 300 sec <-> 5min, memoria ciclica, valori medi, 288 record <-> 1 giorno
            "2.3.218;00010002000B000000000000000000000000000000000000000000000000",   //Pin, Pout, Qb
            "2.3.205;0003",                                                           //START LOGGING
            //LOG3
            "3.3.205;0004",                                                           //STOP LOGGING
            "3.3.205;0005",                                                           //ERASE LOGS
            "3.3.214;FFFE00010001000C",                                               //Campionamento ogni -2 sec <-> 1 mese, memoria ciclica, valori medi, 12 record <-> 1 anno
            "3.3.218;00060007000D000000000000000000000000000000000000000000000000",   //Vb, Vm, Ve
            "3.3.205;0003",                                                           //START LOGGING
            ////Event
            //"1.5.203;0001",                                                           //Memoria ciclica
            ////Ora gas
            //"1.1.225;0006"                                                            //Ore 06.00
            ////Status: IDLE
            ////"1.7.234;0000",
            ////"1.7.252;0001"
        };
        readonly private static string[] ParamArrayPeCD = new string[] {
            //Indirizzo SAC
            //"1.1.434;322E3232382E39372E31343100000000",                               //2.228.97.141
            //"1.1.208;000C",                                                           //COMMAND DATI_ALLARMI
            //Patrol
            "1.1.601;00010003001E0001000A0000",                                       //Giornaliera, 3 chiamate, intervallo 30', giorno 1 (non usato), alle ore 10.00
            "1.1.208;000E",                                                           //COMMAND PERIODICHE
//          //alarm calling strategy
//            "1.1.430;0000",
//          //alarm SMS strategy
//            "1.1.520;0000"
        };

        protected virtual bool SetInitParameters()
        {
            bool bResult = true;
            bResult = SetInitParameters(FIOModule.PeCD, ParamArrayPeCD);
            if (_Protocol.IsECU1Available)
                bResult &= SetInitParameters(FIOModule.ECU1, ParamArrayECUx);
            if (_Protocol.IsECU2Available)
                bResult &= SetInitParameters(FIOModule.ECU2, ParamArrayECUx);
            return bResult;
        }

        protected bool SetInitParameters(FIOModule module, string[] ParamArray)
        {
            FioLogicalObject lobjID;
            byte[] byBuffer;
            bool bEsito = true;
            for (int i = 0; i < ParamArray.Length; i++) //il foreach garantisce l'ordine? nel dubbio procedo tramite indice
            {
                if (FIO_ECUDataManager.FIOformatRAWvalue(module.ToString("D") + "." + ParamArray[i], out lobjID, out byBuffer))
                {
                    LoggerManager.Debug("ID {0} - sending RAW command for setup: {1}", anagrafica.IDTLT, lobjID);
                    if (_Protocol.WriteLogicalObject(FIOObjectId.RAW, lobjID, byBuffer, false))
                        continue;
                }
                LoggerManager.Warn("ID {0} - Failure setting INIT parameters", anagrafica.IDTLT);
                bEsito = false;
            }
            return bEsito;
        }
        #endregion

        //------------------------------------------------------------------------------------------------

        /// <summary>
        /// Lettura grandezze di configurazione da effettuare ogni tanto
        /// </summary>
        /// <param name="sr">Strategy Result per l'appoggio dei risultati</param>
        /// <returns>True se la lettura è avvenuta correttamente</returns>
        private bool AskForConfiguration(IStrategyResult sr)
        {
            bool bLetturaCompleta = true;
            //ECU ---------------------------------------------------------------------------------------------
            FIOObjectId[] EcuParameterRequest = new FIOObjectId[] {
                FIOObjectId.MOD_status,
                FIOObjectId.ParRemote,
                FIOObjectId.ParCompensation,
                FIOObjectId.ParProfileDay1Get,
                FIOObjectId.ParProfileDay2Get,
                FIOObjectId.ParProfileDay3Get,
                FIOObjectId.ParProfileDay4Get,
                FIOObjectId.ParProfileDay5Get,
                FIOObjectId.ParProfileDay6Get,
                FIOObjectId.ParProfileDay7Get,
                FIOObjectId.ParLimitation,
                FIOObjectId.ParCommons,
                FIOObjectId.ParFlowMeasure1,
                FIOObjectId.ParFlowMeasure2,
                FIOObjectId.ParRemoteShtdwn,
            };
            //ECU1
            if (_Protocol.IsECU1Available)
                foreach (FIOObjectId item in EcuParameterRequest)
                    bLetturaCompleta &= StoreObject(new FioMnemonicObject(item, FIOChannel.Line1), sr);
            //ECU2
            if (_Protocol.IsECU2Available)
                foreach (FIOObjectId item in EcuParameterRequest)
                    bLetturaCompleta &= StoreObject(new FioMnemonicObject(item, FIOChannel.Line2), sr);

            //P&CD --------------------------------------------------------------------------------------------
            bLetturaCompleta &= StoreObject(new FioMnemonicObject(FIOObjectId.ParPatrols), sr);
            bLetturaCompleta &= StoreObject(new FioMnemonicObject(FIOObjectId.ParSacAddress), sr);
            //-------------------------------------------------------------------------------------------------

            return bLetturaCompleta;
        }

        /// <summary>
        /// Lettura informazioni sul misuratore da effettuare ogni poco
        /// </summary>
        /// <param name="sr">StrategyResult in cui inserire i risultati</param>
        /// <returns>Vero se TUTTE le letture hanno avuto successo</returns>
        private bool AskForMeterInfo(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return false;
            }
            bool bLetturaCompleta = true;
            bLetturaCompleta &= StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware, FIOChannel.Common), sr);
            if (_Protocol.IsECU1Available)
                bLetturaCompleta &= StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware, FIOChannel.Line1), sr);
            if (_Protocol.IsECU2Available)
                bLetturaCompleta &= StoreObject(new FioMnemonicObject(FIOObjectId.VersioneFirmware, FIOChannel.Line2), sr);
            bLetturaCompleta &= StoreObject(new FioMnemonicObject(FIOObjectId.AutonomiaBatterie), sr);
            bLetturaCompleta &= StoreObject(new FioMnemonicObject(FIOObjectId.CampoGSM), sr);

            sr.MeterInfo.CAP = "xxx";
            //sr.MeterInfo.SYNCT = 1;
            return bLetturaCompleta;
        }

        //------------------------------------------------------------------------------------------------

        /// <summary>
        /// Lettura diagnostica del dispositivo
        /// </summary>
        /// <param name="sr">StrategyResult in cui inserire i risultati</param>
        /// <returns>Vero se TUTTE le letture hanno avuto successo</returns>
        protected virtual bool AskForDiagnostica(IStrategyResult sr)
        {
            bool bAllDone = true;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return false;
            }
            //Attenzione: i valori comuni ai diversi dispositivo non sono differenziati. Ad esempio si potrebbe rilevare una segnalazione di "Low Battery" ma non si può sapere da quale dei 2 (3) moduli è originata

            //P&CD: registro 205 e 206 per 24 bit (pag 12)
            bAllDone &= StoreObject(new FioMnemonicObject(FIOObjectId.StatusPeCD), sr);

            //ECUx: registro 229 + registro 203 dello slave FIO-ECU System Database per un totale di (16+8) 24 bit (pag 8 e pag 29)
            // --- ECU1 ----------------------------------
            if (_Protocol.IsECU1Available)
            {
                bAllDone &= StoreObject(new FioMnemonicObject(FIOObjectId.StatusECU, FIOChannel.Line1), sr);
                bAllDone &= StoreObject(new FioMnemonicObject(FIOObjectId.Diagnostic, FIOChannel.Line1), sr);
            }

            // --- ECU2 ----------------------------------
            if (_Protocol.IsECU2Available)
            {
                bAllDone &= StoreObject(new FioMnemonicObject(FIOObjectId.StatusECU, FIOChannel.Line2), sr);
                bAllDone &= StoreObject(new FioMnemonicObject(FIOObjectId.Diagnostic, FIOChannel.Line2), sr);
            }
            return bAllDone;
        }


        #region Periodic data

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - Start reading of meter information", anagrafica.IDTLT);
            bResultFilled |= AskForMeterInfo(sr);
            LoggerManager.Debug("ID {0} - Meter information collected", anagrafica.IDTLT);
        }

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - Start reading of configuration parameters", anagrafica.IDTLT);
            bResultFilled |= AskForConfiguration(sr);
            LoggerManager.Debug("ID {0} - Configuration parameters collected", anagrafica.IDTLT);
        }

        #endregion


        //------------------------------------------------------------------------------------------------

        #region Clocks -------------------------------------------------------------------------------------------
        //Sfasamento degli orologi del FIOECU rispetto all'ora locale, letto durante il check dell'ora, viene usato anche in fase di richiesta dati ai log

        /// <summary>
        /// Verifica della corretta sincronia dei tre orologi
        /// </summary>
        /// <param name="lmdDiagnostica">Lista degli elementi didiagnostica in cui inserire l'eventuale segnalazione di sfasamento</param>
        /// <returns>True se gli orologi sono sincronizati</returns>
        protected TimeSpan AskForClock(List<MeterDiag> lmdDiagnostica)
        {
            List<TimeSpan> lOrologi;
            //Lettura di tutti gli orologi e memorizzazione dello sfasamento rispetto all'ora locale
            lOrologi = ReadClocks();
            //Se almeno uno è fuori sincro dall'ora del SAC o fuori sincro rispetto agli altri li rimetto tutti sull'ora del SAC
            if (!CheckClocksSync(lOrologi, TimeSpan.FromMinutes(1)))
            {
                if (!WriteClocks())
                {
                    lmdDiagnostica.Add(MeterDiag.Disallineamento_clock);
                    return lOrologi.Max();
                }
                else
                {

                }
            }
            return lOrologi.Max();
        }

        /// <summary>
        /// Recupero sfasamenti dei oroogi del FIOECU. Se un orologio non risponde o non è disponibile ritorna cmq uno sfasamento nullo
        /// </summary>
        /// <returns>Lista con i tre sfasamenti</returns>
        protected virtual List<TimeSpan> ReadClocks()
        {
            List<TimeSpan> ldtResult = new List<TimeSpan>();

            TimeSpan tsResult = TimeSpan.Zero;
            DateTime singleClock = ReadClock(FIOObjectId.FIO1ClockPeCD);
            if (singleClock != DateTime.MinValue)
                tsResult = _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) - DateTime.UtcNow;
            //{
            //    DateTime dtSet = (anagrafica.DST == DSTValue.Disabled) ?
            //        _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) :
            //        _DataManager.BaseTime.ConvertLocalToRemoteTime(singleClock);
            //    tsResult = dtSet - DateTime.UtcNow;
            //}

            ldtResult.Add(tsResult);

            tsResult = TimeSpan.Zero;
            if (_Protocol.IsECU1Available)
            {
                singleClock = ReadClock(FIOObjectId.ClockGet, FIOChannel.Line1);
                if (singleClock != DateTime.MinValue)
                    tsResult = _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) - DateTime.UtcNow;
                //{
                //    DateTime dtSet = (anagrafica.DST == DSTValue.Disabled) ?
                //        _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) :
                //        _DataManager.BaseTime.ConvertLocalToRemoteTime(singleClock);
                //    tsResult = dtSet - DateTime.UtcNow;
                //}
            }
            ldtResult.Add(tsResult);

            tsResult = TimeSpan.Zero;
            if (_Protocol.IsECU2Available)
            {
                singleClock = ReadClock(FIOObjectId.ClockGet, FIOChannel.Line2);
                if (singleClock != DateTime.MinValue)
                    tsResult = _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) - DateTime.UtcNow;
                //{
                //    DateTime dtSet = (anagrafica.DST == DSTValue.Disabled) ?
                //        _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) :
                //        _DataManager.BaseTime.ConvertLocalToRemoteTime(singleClock);
                //    tsResult = dtSet - DateTime.UtcNow;
                //}
            }
            ldtResult.Add(tsResult);

            return ldtResult;
        }

        //private TimeSpan DstForDevice(DateTime timestampSAC) //[DST]
        //{
        //    //*if (anagrafica.DST == 'E') //DST della Comunità Europea
        //        return CalendarHelper.GetOffsetDST(timestampSAC);
        //    //*return TimeSpan.Zero;
        //}

        /// <summary>
        /// Recupero dell'ora segnata da un orologio
        /// </summary>
        /// <param name="loID">ID dell'orologio da leggere</param>
        /// <returns>Orario segnato dall'orologio</returns>
        //protected DateTime ReadClock(FIO_LogicalObject loID)
        protected DateTime ReadClock(FIOObjectId Id, bool WithException = false)
        {
            return ReadClock(new FioMnemonicObject(Id), WithException);
        }
        protected DateTime ReadClock(FIOObjectId Id, FIOChannel slave, bool WithException = false)
        {
            return ReadClock(new FioMnemonicObject(Id, slave), WithException);
        }
        public DateTime ReadClock(FioMnemonicObject cObj, bool WithException = false)
        {
            byte[] rxBuffer = ReadObject(cObj, WithException);
            DateTime dtOrario;
            FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out dtOrario);
            if (dtOrario != DateTime.MaxValue)
            {
                LoggerManager.Debug("ID {0} - Clock retrieved {1}: {2}", anagrafica.IDTLT, cObj.id, dtOrario);
                return dtOrario;
            }
            LoggerManager.Warn("ID {0} - Error retrieving clock {1}", anagrafica.IDTLT, cObj.id);
            return DateTime.MinValue;
        }

        /// <summary>
        /// Verifica sincronia orologi: prima viene verificata la sincronia di un orologio con l'ora locale, quindi con gli altri orologi. NON viene considerata l'ora legale.
        /// </summary>
        /// <param name="lOrologi">Lista degli sfasamenti dei tre orologi</param>
        /// <param name="tsTolerance">Tolleranza ammessa negli sfasamenti</param>
        /// <returns>Vero se almeno uno sfasamento ha superato la tolleranza</returns>
        protected bool CheckClocksSync(List<TimeSpan> lOrologi, TimeSpan tsTolerance)
        {
            //DateTime dtAdesso = DateTime.UtcNow + TimeSpan.FromHours(anagrafica.TMZ);
            TimeSpan tsOutSync;
            for (int i = 0; i < lOrologi.Count; i++)
            {
                //Verifica sincro con SAC
                //tsOutSync = lOrologi[i] - dtAdesso;
                if (lOrologi[i].Duration() > tsTolerance)
                {
                    LoggerManager.Info("ID {0} - Clock #{1} is out of sync by {2}", anagrafica.IDTLT, i, lOrologi[i]);
                    return false;
                }
                LoggerManager.Debug("ID {0} - Clock #{1} and SAC time OK ({2})", anagrafica.IDTLT, i, lOrologi[i]);
                for (int j = i + 1; j < lOrologi.Count; j++)
                {
                    //Verifica sincro con altri orologi
                    tsOutSync = lOrologi[i] - lOrologi[j];
                    if (tsOutSync.Duration() > tsTolerance)
                    {
                        LoggerManager.Info("ID {0} - Clock #{1} and clock #{2} are out of sync by {3}", anagrafica.IDTLT, i, j, tsOutSync);
                        return false;
                    }
                    LoggerManager.Debug("ID {0} - Clock #{1} and clock #{2} OK ({3})", anagrafica.IDTLT, i, j, tsOutSync);
                }
            }
            LoggerManager.Debug("ID {0} - No need to synchronize clocks", anagrafica.IDTLT);
            return true;
        }

        /// <summary>
        /// Sincronizzazione dei tre orologi
        /// </summary>
        /// <returns>True se non ci sono stati malfunzionamenti</returns>
        protected virtual bool WriteClocks()
        {
            LoggerManager.Debug("ID {0} - Setting all clocks", anagrafica.IDTLT);
            bool bResult = true;
            bResult &= WriteClock(new FioMnemonicObject(FIOObjectId.FIO1ClockPeCD));
            if (_Protocol.IsECU1Available)
            {
                bResult &= WriteClock(new FioMnemonicObject(FIOObjectId.ClockSet, FIOChannel.Line1));
            }
            if (_Protocol.IsECU2Available)
            {
                bResult &= WriteClock(new FioMnemonicObject(FIOObjectId.ClockSet, FIOChannel.Line2));
            }
            return bResult;
        }

        /// <summary>
        /// Sincronizzazione di un orologio con l'ora locale (il DST NON viene considerato)
        /// </summary>
        /// <param name="loID">ID dell'orologio da sincronizzare</param>
        /// <returns>True se la scrittura è andata a buon fine</returns>
        public bool WriteClock(FioMnemonicObject loID)
        {
            return WriteClock(loID, DateTime.Now);
        }

        public bool WriteClock(FioMnemonicObject loID, DateTime LocalTimestamp)
        {

            DateTime dtSet = _DataManager.BaseTime.ConvertLocalToDeviceTime(LocalTimestamp);

            if (SetObject(loID, FIO_ECUDataManager.FIOFormatValue(dtSet)))
            {
                LoggerManager.Debug("ID {0} - {1} successfully set to {2}", anagrafica.IDTLT, loID.id, dtSet);
                return true;
            }
            else
            {
                LoggerManager.Warn("ID {0} - {1} FAILED set to {2}", anagrafica.IDTLT, loID.id, dtSet);
                return false;
            }
        }

        #endregion

        //------------------------------------------------------------------------------------------------

        #region Eventi / Allarmi ---------------------------------------------------------------------------------

        public static FIOObjectId[] FIO1EventLogSet = new FIOObjectId[] { FIOObjectId.LoggedEventsCnt, FIOObjectId.EventSelector, FIOObjectId.StartEventReading, FIOObjectId.EventRecord, FIOObjectId.EventDelete };
        public static FIOObjectId[] FIO1AlarmLogSet = new FIOObjectId[] { FIOObjectId.LoggedAlarmsCnt, FIOObjectId.AlarmSelector, FIOObjectId.StartAlarmReading, FIOObjectId.AlarmRecord, FIOObjectId.AlarmDelete };

        /// <summary>
        /// Metodo di scansione dei moduli alla ricerca di nuovi Eventi
        /// </summary>
        /// <param name="sr">StratgyResult da riempire con i risultati</param>
        /// <returns>True se sono stati letti degli eventi</returns>
        protected virtual bool AskForEvents(IStrategyResult sr, ref bool bResultFilled)
        {
            return AskForGenericEvents(EventLogSet, sr, ref bResultFilled);
        }

        protected virtual bool AskForAlarms(IStrategyResult sr, ref bool bResultFilled)
        {
            return AskForGenericEvents(AlarmLogSet, sr, ref bResultFilled);
        }

        protected virtual bool AskForGenericEvents(FIOObjectId[] objSet, IStrategyResult sr, ref bool bResultFilled)
        {
            int nEventi;
            bool bError = false;
            EventLogHelper LogHelper = new EventLogHelper(FIOChannel.Common, objSet);
            nEventi = AskForGenericEvents(LogHelper, sr, true, 0);
            UpdateGenericEventsRequestResult(nEventi, ref bResultFilled, ref bError);

            if (_Protocol.IsECU1Available)
            {
                LogHelper.Slave = FIOChannel.Line1;
                nEventi = AskForGenericEvents(LogHelper, sr, true, 0);
                UpdateGenericEventsRequestResult(nEventi, ref bResultFilled, ref bError);
            }
            if (_Protocol.IsECU2Available)
            {
                LogHelper.Slave = FIOChannel.Line2;
                nEventi = AskForGenericEvents(LogHelper, sr, true, 0);
                UpdateGenericEventsRequestResult(nEventi, ref bResultFilled, ref bError);
            }
            return bError;
        }

        protected void UpdateGenericEventsRequestResult(int nEventi, ref bool bNewResults, ref bool bReadingErrors)
        {
            if (nEventi > 0)
                bNewResults = true;
            else if (nEventi < 0)
                bReadingErrors = true;
        }

        //ATTENZIONE il senso del termine ID qui usato non è identico a quello del CTR
        //Non ho trovato un Identificativo univoco dell'Allarme per cui non posso procedere come per il CTR
        //Gli allarmi, quindi, vengono cancellati a seguito di una lettura corretta (anche se non è a norma per i misuratori normali, per il riduttore di pressione si può fare)
        //Migliorato mantenendo un progressivo degli eventi prelevati e confrontandolo con il contenuto del registro degli eventi registrati. Applicando
        //tale progressivo alla memoria ciclica è possibile recuperare solo gli eventi nuovi. Ogni modulo deve però avere il suo progressivo.
        //Per ora bypasso tutto e cancello gli allarmi appena scaricati, quando in futuro si avrà lato DB il supporto a più registri eventi si potrà utilizare
        /// <summary>
        /// Richiede gli eventi del modulo indicato
        /// </summary>
        /// <param name="Modulo">Modulo da interrogare</param>
        /// <param name="sr">StrategyResult di appoggio per i risultati (dovranno poi subire un post-process)</param>
        /// <param name="bDeleteAfterRead">Flag di cancellazione dopo la lettura (da non fare durante le letture RT)</param>
        /// <param name="iAlreadyReadEvents">Numero di eventi da non leggere perchè già letti (usata in RT)</param>
        /// <returns>Numero di eventi letti</returns>
        protected int AskForGenericEvents(EventLogHelper Log, IStrategyResult sr, bool bDeleteAfterRead, ushort iAlreadyReadEvents)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
                return 0;
            }
            //Per limitare il tempo passato a leggere gli eventi introduco un limite massimo per connessione
            ushort usCollectedEvents = 0;
            //ushort uLastSeenEvent = 0;
            ushort usNumberOfEvents;
            try
            {
                //Prima lettura per determinare il numero degli eventi presenti
                byte[] rxBuffer = ReadObject(Log.LoggedCnt, true);
                int iOffset = 0;
                iOffset = FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out usNumberOfEvents);
                LoggerManager.Debug("ID {0} - {1} events queued, {2} already read", sr.IDTLT, usNumberOfEvents, iAlreadyReadEvents);
                //Dal momento che alcuni (i più vecchi) sono già stati letti è come se gli eventi presenti fossero di meno
                usNumberOfEvents -= iAlreadyReadEvents;
                //Ciclo per la lettura di tutti gli eventi
                uint uBlockCounterForLog = 0;
                while (usCollectedEvents < usNumberOfEvents)
                {
                    if (executeResult != MeterCommunicationResult.OK_OK)
                    {
                        LoggerManager.Debug("ID {0} - Procedure stopped for communication errors ({1})", sr.IDTLT, executeResult);
                        return usNumberOfEvents;
                    }
                    if (usCollectedEvents > MAX_NUMBER_OF_EVENTS_PER_CONNECTION)
                    {   //Effettuo qui il controllo per permettere un log nel posto più opportuno
                        LoggerManager.Warn("ID {0} - Collected {1} events. Per connection limit reached. Stop collecting new ones", sr.IDTLT, usCollectedEvents);
                        break;
                    }
                    //Fisso la finestra sul primo allarme da leggere: lastKnownEventID + 1
                    if (!WriteObject(Log.Selector, FIO_ECUDataManager.FIOFormatValue(usCollectedEvents)))
                    {
                        LoggerManager.Warn("ID {0} - Error reading events log", sr.IDTLT);
                        executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                        return usNumberOfEvents;
                    }
                    if (Log.Start != null)  //Il FIO2 non ha bisogno di avviare il processo di lettura quindi non definisce l'oggetto Start
                        if (!WriteObject(Log.Start, FIO_ECUDataManager.FIOFormatValue((ushort)(1))))
                        {
                            LoggerManager.Warn("ID {0} - Error preparing event log for read", sr.IDTLT);
                            executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                            return usNumberOfEvents;
                        }
                    //Calcolo elementi da leggere
                    //ushort nToRead = (ushort)Math.Min(usNumberOfEvents - usLastSeenEvent, MAX_NUMBER_OF_EVENTS_IN_A_PDU);
                    ushort nToRead = (ushort)Math.Min(usNumberOfEvents - usCollectedEvents, MAX_NUMBER_OF_EVENTS_IN_A_PDU);
                    //Lettura striscia di Allarmi
                    LoggerManager.Debug("ID {0} - Prepare to read events block #{1}", sr.IDTLT, ++uBlockCounterForLog);
                    try
                    {
                        ////Lettura indirizzo 0 per determinare la disponibilità
                        //rxBuffer = ReadOject(new FIO_LogicalObject(FIOECUModule.FIO2, 1, FIOECUSlaveType.Event, 0) , 1);
                        //FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out nToRead);
                        //nToRead = (ushort)(nToRead / 9);
                        //nToRead = 6;
                        rxBuffer = _Protocol.ReadMnemonicObject(Log.Record, nToRead, true);

                    }
                    catch (Exception ex) //Vale la pena di intercettare l'eccezione o è meglio interrompere la strategia?
                    {
                        LoggerManager.Warn("ID {0} - Error reading event log: {1}", sr.IDTLT, ex.Message);
                        executeResult = _Protocol.EsitoComunicazione;
                        return usNumberOfEvents;
                    }
                    if (!EstraiDati(Log.Record, rxBuffer, sr))
                    {
                        LoggerManager.Warn("ID {0} - Data extraction failed (from {1} to {2})",
                                                                        sr.IDTLT,
                                                                        usCollectedEvents,
                                                                        usCollectedEvents + nToRead);
                    }
                    //Aggiornamento del numero degli eventi letti per proceere con le eventuali letture successive
                    //usLastSeenEvent += nToRead;
                    usCollectedEvents += nToRead;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, sr.IDTLT, ex.Message);
                //TODO (Simone) c'è stato un errore non gestito, provo a continuare la stategy ritornando un true ma andrebbe verificato meglio
                //return true;
                //meglio return false ???
                //meglio throw ???
            }
            finally
            {
                //Cancellazione eventi letti
                if (usCollectedEvents != 0)
                {
                    //bDeleteAfterRead = false; //Scommentare in debug per lasciare gli eventi in coda
                    if (bDeleteAfterRead)
                    {
                        if (WriteObject(Log.Delete, FIO_ECUDataManager.FIOFormatValue(usCollectedEvents)))
                        {
                            if (Log.Start != null) //Il FIO2 non ha bisogno del comando seguente
                            {
                                if (WriteObject(Log.Start, FIO_ECUDataManager.FIOFormatValue((ushort)(1))))

                                    LoggerManager.Debug("ID {0} - Deleted {1} event(s)", sr.IDTLT, usCollectedEvents);
                                else
                                    LoggerManager.Warn("ID {0} - Error erasing events log", sr.IDTLT);
                            }
                        }
                        else
                            LoggerManager.Warn("ID {0} - Error selecting events to delete", sr.IDTLT);
                    }
                    else
                        LoggerManager.Debug("ID {0} - {1} event(s) left", sr.IDTLT, usCollectedEvents);
                }
            }
            return usCollectedEvents;
        }

        protected class EventLogHelper
        {
            public FioMnemonicObject LoggedCnt { get; protected set; }
            public FioMnemonicObject Selector { get; protected set; }
            public FioMnemonicObject Start { get; protected set; }
            public FioMnemonicObject Record { get; protected set; }
            public FioMnemonicObject Delete { get; protected set; }
            public EventLogHelper(FIOChannel Module, FIOObjectId[] FIOObjectIdSet)
            {
                //if (FIOObjectIdSet.Length != 5)
                //    throw new Exception("Configurazione errata del set di accesso ai LOG");
                System.Diagnostics.Debug.Assert(FIOObjectIdSet.Length == 5, "Configurazione errata del set di accesso ai LOG");
                this.LoggedCnt = new FioMnemonicObject(FIOObjectIdSet[0], Module);
                this.Selector = new FioMnemonicObject(FIOObjectIdSet[1], Module);
                this.Start = (FIOObjectIdSet[2] == FIOObjectId.UNKNOWN) ? null : new FioMnemonicObject(FIOObjectIdSet[2], Module);
                this.Record = new FioMnemonicObject(FIOObjectIdSet[3], Module);
                this.Delete = new FioMnemonicObject(FIOObjectIdSet[4], Module);
            }
            public FIOChannel Slave
            {
                get
                {
                    return this.LoggedCnt.channel;
                }
                set
                {
                    this.LoggedCnt.channel = value;
                    this.Selector.channel = value;
                    this.Start.channel = value;
                    this.Record.channel = value;
                    this.Delete.channel = value;
                }
            }
        }

        #endregion

        //------------------------------------------------------------------------------------------------

        #region DBase --------------------------------------------------------------------------------------------

        /// <summary>
        /// Ricerca slave di LOG tra i due possibili moduli.
        /// Ogni lettura finisce in strategy result come lettura singola, verranno poi riprocessate in PostProcessing
        /// </summary>
        /// <param name="sr">Strategy Result in cui inserire le Readings</param>
        /// <param name="bResultFilled">True se almeno un elemento è stato recuperato</param>
        /// <returns>Vero se TUTTE le letture hanno avuto successo</returns>
        protected virtual bool AskForDbases(IStrategyResult sr, ref bool bResultFilled)
        {
            //Simone TODO: inserire un controllo sull'effettivo LOG in corso
            bResultFilled = false;
            bool bAllDone = true;
            BufferCacheDbHelper logHelper = new BufferCacheDbHelper(sr.IDTLT, _Protocol, FioLogParameters.vartabTemplateFIO1);
            if (_Protocol.IsECU1Available)
            {
                //Il FIO1 ha bisogno di leggere i parametri di linearizzazione perché memorizza nei log solo i valori UInt riportati dal sensore
                StoreObject(new FioMnemonicObject(FIOObjectId.Rec_Analog_In, FIOChannel.Line1), sr);
                bAllDone &= AskDBase(FIOChannel.Line1, ref bResultFilled, FIOModule.ECU1, logHelper);
            }
            if (_Protocol.IsECU2Available)
            {
                //TODO se il dispositivo è presente in archivioFast e sta girando la strategia fast salto la lettura delle costanti e le riprendo dall'archivio
                StoreObject(new FioMnemonicObject(FIOObjectId.Rec_Analog_In, FIOChannel.Line2), sr);
                bAllDone &= AskDBase(FIOChannel.Line2, ref bResultFilled, FIOModule.ECU2, logHelper);
            }
            return bAllDone;
        }

        /// <summary>
        /// Interrogazione dei vari slave di LOG di un Modulo
        /// </summary>
        /// <param name="Modulo">Modulo da esaminare</param>
        /// <param name="sr">Strategy Result in cui inserire le Readings</param>
        /// <param name="bResultFilled">True se almeno un elemento è stato recuperato</param>
        /// <returns>false in caso di errore</returns>
        //protected bool AskDBase(FIOChannel Linea, StrategyResult sr, FioLogParameters.VartabElement[] vte, ref bool bResultFilled)
        //{
        //    if (executeResult != MeterCommunicationResult.OK_OK)
        //    {
        //        LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult));
        //        return false;
        //    }
        //    //Lettura coefficienti per il calcolo delle grandezze analogiche: P, Pu e T (o Apertura)
        //    //Queste tre grandezze vengono loggate in forma di percentuale (in realtà 1/10000) del FondoScala a meno di un Offset (vd pag 10 del manuale ECU)
        //    //Occorre quindi conoscere questi valori per ricostruire il valore reale. Invece di rileggerli ogni volta, forse, potevano trovare posto in anagrafica?

        //    //Anticipata perché usata solo in FIO1
        //    ////TODO se il dispositivo è presente in archivioFast e sta girando la strategia fast salto la lettura delle costanti e le riprendo dall'archivio
        //    //StoreObject(new CompleteObject(FIOObjectId.Rec_Analog_In, _Protocol.Interpreter, Modulo), sr);
        //    FIOModule module = (Linea == FIOChannel.Line2) ? FIOModule.ECU2 : FIOModule.ECU1;
        //    return AskDBase(Linea, vte, ref bResultFilled, module);
        //}

        protected bool AskDBase(FIOChannel Linea, ref bool bResultFilled, FIOModule module, BufferCacheDbHelper logDBserver)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info("ID {0} - DBase request phase skipped for {1}", anagrafica.IDTLT, executeResult);
                return false;
            }
            LoggerManager.Debug("ID {0} - Asking for Dbases", anagrafica.IDTLT);
            try
            {
                for (uint n = 1; _Protocol.IsSlavePresent(module, FIODatabaseType.Logger, n); ++n)
                {
                    if (executeResult != MeterCommunicationResult.OK_OK)
                    {
                        LoggerManager.Debug("ID {0} - Procedure aborted for communication error ({1})", anagrafica.IDTLT, executeResult);
                        return false;
                    }
                    //Finchè ci sono device LOG
                    //BufferCacheDbHelper logDBserver = new BufferCacheDbHelper(anagrafica.IDTLT, _Protocol, Linea, n, vte);
                    if (!logDBserver.SetupHelper(Linea, n))
                    {
                        executeResult = _Protocol.EsitoComunicazione;
                    }
                    if (logDBserver.Ready)
                    {
                        LoggerManager.Debug("ID {0} - Logger slave with sample period of {1}", anagrafica.IDTLT, logDBserver.SamplingTime);
                        //Solo i LOG con periodo di campionamento riconosciuto vengono letti
                        if (ValidSamplePeriods.Contains(logDBserver.SamplingTime))
                        {
                            LoggerManager.Debug("ID {0} - Start procedure to retrieve daily data", anagrafica.IDTLT);
                            bResultFilled |= GetDataDb(logDBserver);
                        }
                        else
                            LoggerManager.Debug("ID {0} - No data to retrieve", anagrafica.IDTLT);
                    }
                    else
                    {
                        LoggerManager.Debug("ID {0} - {1}° Logger slave in module {2} not ready", anagrafica.IDTLT, n, Linea);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
                return false;
            }
            return true;
        }

        protected bool GetDataDb(BufferCacheDbHelper logDbHelper)
        {
            int n = 0;
            //DateTime dtTooMuchYoungSample;
            DateTime dtNewestSampleToReadCT;
            DateTime dtOldestSampleToReadCT;
            if (!DetectTimeLimits(logDbHelper, out dtNewestSampleToReadCT, out dtOldestSampleToReadCT))
                return false;
            try
            {
                DateTime CheckingDay = DateTime.MinValue;
                bool CheckingDayPresent = false;
                uint uiCursor = 0;
                uint uiValidRecords;
                //Simone//Questa è da verificare
                //DateTime dtWaitedTimestampCT = FirstSampleToReadFor(logDbHelper.outType, logDbHelper.SamplingTime, dtOldestSampleToReadCT); // DateTime.MinValue;
                DateTime dtWaitedTimestampCT = dtNewestSampleToReadCT;
                while (true)
                {
                    uiValidRecords = logDbHelper.LoadLogWindow(uiCursor);
                    //Nota: nel FIO1 la finestra appena letta contiene valori validi, nel FIO2 potrebbero esserci anche dei record in più (tutti a 0)


                    //if (iValidRecords <= 0)
                    //    throw new Exception("Condizione non prevista nel recupero dei record del log");
                    //Eventuali interruzioni nel log forzano la lettura di una nuova finestra quindi è solo qui che è possibile incontrare dei buchi
                    //Non posso però ancora procedere con l'aggiornamento della TraceMeasures perchè questa funziona su base giornaliere e potrebbero ancora
                    //essere presenti dei dati a copertura parziale del giorno. Occorre rinviare l'aggiornamento a fine processo di lettura
                    DateTime dtFirstValidSampleCT = _DataManager.BaseTime.ConvertUTCToRemoteTime(logDbHelper.GetTimeStamp(0) - _DataManager.BaseTime.Device.BaseUtcOffset);  // _DataManager.BaseTime.ConvertDeviceToRemoteTime(logDbHelper.GetTimeStamp(0));
                    dtFirstValidSampleCT = _DataManager.BaseTime.ConvertRemoteToConventionalTime(dtFirstValidSampleCT);
                    if (dtWaitedTimestampCT > dtFirstValidSampleCT)
                        n += GetNullReadings(logDbHelper, dtWaitedTimestampCT, dtFirstValidSampleCT);
                    //Nota: l'istruzione precedente forse è inutile per i campioni da trace perchè la creazione di una trace pone tutti i cmapioni per default a 0/null e vengono sovrascritti solo i valori letti

                    //logDbHelper.InsertNullRecords(StandardTime(dtWaitedTimestampCT)); //TODO: Sarebbe comoda ma è complicato gestire gli orari ... da rivedere!
                    //Se la testa della finestra appena letta è più vecchia delle misure mancanti è inutile procedere con le estrazioni
                    if (dtFirstValidSampleCT < dtOldestSampleToReadCT || uiValidRecords == 0) //È inutile procedere anche se ho una finestra senza dati validi
                    {
                        //Conversione in meter readings delle misure estratte
                        n += ExtractReadingsFromDBHelper(logDbHelper, dtOldestSampleToReadCT);//potrei ritardare questa estrazione in una fase successiva
                        //Ma la seguente assegnazione sarebbe da spostare in fase di PP §§§
                        DateTime AdessoConvenzionale = _DataManager.BaseTime.ConvertLocalToRemoteTime(DateTime.Now);
                        AdessoConvenzionale = _DataManager.BaseTime.ConvertRemoteToConventionalTime(AdessoConvenzionale);
                        anagrafica.Parameters.MeasureAcquired(logDbHelper.outType, new DaysInterval(AdessoConvenzionale.Date, dtOldestSampleToReadCT.Date));
                        return true;
                    }

                    //LoggerManager.Debug("ID {0} - Loaded window of {1} records", anagrafica.IDTLT, iValidRecords);
                    for (int i = 0; i < uiValidRecords; i++)
                    {
                        DateTime dtTemp = _DataManager.BaseTime.ConvertUTCToRemoteTime(logDbHelper.GetTimeStamp(i) - _DataManager.BaseTime.Device.BaseUtcOffset);// _DataManager.BaseTime.ConvertDeviceToRemoteTime(logDbHelper.GetTimeStamp(i));
                        dtTemp = _DataManager.BaseTime.ConvertRemoteToConventionalTime(dtTemp);

                        if (dtTemp > dtNewestSampleToReadCT)                              //Evito la lettura dei dati troppo recenti (di oggi) (TODO: da verificare il comportamento in caso di dati mensili)
                            continue;

                        DateTime testDay = TraceMeasuresReferenceDate(dtTemp, logDbHelper.SamplingTime);
                        if (testDay != CheckingDay)
                        {
                            CheckingDay = testDay;
                            CheckingDayPresent = anagrafica.Parameters.IsMeasurePresent(logDbHelper.outType, testDay);
                            LoggerManager.Debug("ID {0} - Day {1:d} for record with '{2}' is {3}", anagrafica.IDTLT, testDay, logDbHelper.outType, (CheckingDayPresent ? "PRESENT" : "MISSING"));
                        }
                        //Anziché verificare (seppure indirettamente) la presenza nel DB, sarebbe preferibile verificare la consistenza con la richiesta temporale effettuata: se è stato chiesto un giorno presente non è bene scartarlo
                        //(§)Modifiche per consentire di leggere fino al momento della chiamata
                        if (!CheckingDayPresent)    //GN
                        {
                            //questo LOG è prolisso e di solo puro DEBUG
                            //LoggerManager.Debug("ID {0} - Extraction of {1}", anagrafica.IDTLT, dtTemp);
                            logDbHelper.EstraiRecord(i);
                            //Se l'ultima misura mancante è stata appena estratta è possibile terminare il processo
                            //via di fuga introdotta per evitare il possibile caso di lettura di una nuova finestra quando i dati utili sono già stati letti
                            bool bEscape;
                            if (logDbHelper.SamplingTime < TimeSpan.FromDays(1))
                            {
                                bEscape = (dtTemp <= dtOldestSampleToReadCT);
                            }
                            else
                            {
                                bEscape = (dtTemp.Date <= dtOldestSampleToReadCT.Date);
                            }
                            if (bEscape)    //Terminazione del processo di estrazione dei record e conversione in meter readings
                            {
                                n += ExtractReadingsFromDBHelper(logDbHelper, dtOldestSampleToReadCT);//potrei ritardare questa estrazione in una fase successiva?
                                anagrafica.Parameters.MeasureAcquired(logDbHelper.outType, new DaysInterval(_DataManager.BaseTime.ConventionalNow.Date, dtOldestSampleToReadCT.Date));
                                return true;
                            }
                            //fine via di fuga
                        }
                        else                      //GN
                            LoggerManager.Debug("ID {0} - Skipping of {1}", anagrafica.IDTLT, dtTemp);     //GN
                    }
                    uiCursor += uiValidRecords;
                    dtWaitedTimestampCT = logDbHelper.GetTimeStamp((int)uiValidRecords);
                    //Nota: se nel frattempo il LOG memorizza un altro campione mi ritroverò a leggere con il prossimo elemento la ripetizione dell'ultimo appena letto
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception loading DB data: {1}", ex, anagrafica.IDTLT, ex.Message);
                n += ExtractReadingsFromDBHelper(logDbHelper, dtOldestSampleToReadCT);          //tentativo di estrazione dei dati eventualmente disponibili
                if (logDbHelper.SamplingTime < TimeSpan.FromDays(1))                     //In caso di errore in lettura devo rimuovere le curve incomplete
                    n -= _DataManager.RejectUncompleteMeasures();
            }
            return n > 0;
        }

        private bool DetectTimeLimits(BufferCacheDbHelper logDbHelper, out DateTime dtNewestSampleToReadCT, out DateTime dtOldestSampleToReadCT)
        {
            try
            {
                //ATTENZIONE ai termini: Il più VECCHIO (oldest) è il timestamp più piccolo (come numero)
                //Calcolo del campione più vecchio disponibile al recupero
                //Nota: ci potrebbe essere un piccolo errore dovuto alla non rilettura del numero di campioni disponibili nel LOG. Se non era al massimo potrebbero essere aumentati nel frattempo
                //Orario del campione più vecchio disponibile (Remote time): (ORA ATTUALE - PERIODO COPERTO DAL DB -  PERIODO DI OFFSET DALL'ULTIMO CAMPIONE (sotto ipotesi che il periodo di campionamento sia un sottomultiplo delle 24h)
                DateTime dtOldestSampleRT = _DataManager.BaseTime.ConvertLocalToRemoteTime(DateTime.Now);
                dtOldestSampleRT = (dtOldestSampleRT - TimeSpan.FromTicks(logDbHelper.SamplingTime.Ticks * (logDbHelper.usSampledRecords - 1)) - TimeSpan.FromTicks(dtOldestSampleRT.TimeOfDay.Ticks % logDbHelper.SamplingTime.Ticks));

                //Dato che il device non supporta l'ora legale apporto l'eventuale correzione e converto in orario convenzionale
                //Orario del campione più vecchio disponibile (conventional time del dispositivo):
                DateTime dtOldestSampleCT = _DataManager.BaseTime.ConvertRemoteToConventionalTime(dtOldestSampleRT);
                LoggerManager.Debug("ID {0} - Oldest sample is dated {1} (conventional device time)", anagrafica.IDTLT, dtOldestSampleCT);
                //Verifico che non sia troppo vecchio ai fini dell'archiviazione IPOTESI: il DTI è espressa in orario convenzionale con eventuale DST
                if (dtOldestSampleCT < anagrafica.DTI)
                {
                    dtOldestSampleCT = anagrafica.DTI - TimeSpan.FromTicks(anagrafica.DTI.TimeOfDay.Ticks % logDbHelper.SamplingTime.Ticks) + logDbHelper.SamplingTime;                                                        //Il primo campione utile è quello registrato DOPO la DTI
                    LoggerManager.Debug("ID {0} - Later activation date {1}: requests postponed to {2} (conventional device time)", anagrafica.IDTLT, anagrafica.DTI, dtOldestSampleCT);
                }
                DateTime adessoCT = _DataManager.BaseTime.ConventionalNow;
                //Occorre limitare ulteriormente la data perché la TraceMeasuresRange è limitata a 72 giorni quidi potrebbero rimanere scoperti alcuni giorni
                TimeSpan TIME_LIMIT = TimeSpan.FromDays(60);    //Purché minore o uguale di quello usato per generare le TraceMeasuresRange
                if (dtOldestSampleCT < adessoCT.Date - TIME_LIMIT)
                {
                    dtOldestSampleCT = (adessoCT.Date - TIME_LIMIT) + logDbHelper.SamplingTime;
                    LoggerManager.Debug("ID {0} - Obsolete samples detected: requests postponed to {1} (conventional device time)", anagrafica.IDTLT, dtOldestSampleCT);
                }

                //dtTooMuchYoungSample = _DataManager.BaseTime.ConventionalNow.Date + logDbHelper.SamplingTime;              //A partire da questa data fino alla più recente i campioni sono troppo 'freschi'
                //(§)Modifiche per consentire di leggere fino al momento della chiamata
                //                dtNewestSampleToReadCT = _DataManager.BaseTime.ConventionalNow.Date;              //Questo è il campione più recente da leggere, i successivi sono troppo 'freschi'
                //dtNewestSampleToReadCT = adessoCT;                                                                                  //11/09/15 Per leggere tutti i campioni presenti nel LOGGER (per GN)
                dtNewestSampleToReadCT = adessoCT.Date;
                dtNewestSampleToReadCT = dtNewestSampleToReadCT - TimeSpan.FromTicks(dtNewestSampleToReadCT.TimeOfDay.Ticks % logDbHelper.SamplingTime.Ticks);   //Questo è il campione più recente da leggere, i successivi sono troppo 'freschi'
                dtOldestSampleToReadCT = LastSampleToReadFor(logDbHelper.outType, logDbHelper.SamplingTime, dtOldestSampleCT);  //Questo è il campione più vecchio da leggere (procedendo a ritroso nel tempo sarà l'ultimo)

                //(§)Modifiche per consentire di leggere fino al momento della chiamata
                //                //Queste righe aggiungono la rilettura dell'ultimo giorno noto alla lettura standard
                //                LoggerManager.Debug("Simone - valore riportato dal Metodo 'LastSampleToReadFor': {0}", dtOldestSampleToReadCT);
                //                if (dtOldestSampleToReadCT == DateTime.MaxValue)
                //                    dtOldestSampleToReadCT = _DataManager.BaseTime.ConventionalNow.Date - TimeSpan.FromDays(1) + logDbHelper.SamplingTime;
                //                else
                //                    dtOldestSampleToReadCT -= TimeSpan.FromDays(1);                            //11/09/15 Per rileggere l'ultimo giorno eventualmente non completo (per GN)
                //                if (dtOldestSampleToReadCT < dtOldestSampleCT)  //Altrimenti c'è il rischio di andare a cercare le misure del giorno precedente la DTI
                //                    dtOldestSampleToReadCT = dtOldestSampleCT;
                //                LoggerManager.Debug("Simone - valore aggiustato per GN: {0}", dtOldestSampleToReadCT);
                //                //--

                if (dtOldestSampleToReadCT >= dtNewestSampleToReadCT)
                {                                                                                                                        //The DB is Up To Date
                    LoggerManager.Debug("ID {0} - Log already read for sampling time of {1}", anagrafica.IDTLT, logDbHelper.SamplingTime);
                    return false;
                }

                LoggerManager.Debug("ID {0} - Oldest sample to read is dated {1} (conventional device time)", anagrafica.IDTLT, dtOldestSampleToReadCT);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception: {1}", ex, anagrafica.IDTLT, ex.Message);
                dtNewestSampleToReadCT = dtOldestSampleToReadCT = DateTime.MaxValue;
                return false;
            }
        }

        /// <summary>
        /// Crea una lista di letture nulle (con validità NULL) per tutte le Grandezze presenti le LOG a partire dalla data iniziale con periodo dato dal LOG fino alla seconda data esclusa
        /// </summary>
        /// <param name="logDbHelper">Oggetto di aiuto per l'accesso al LOG</param>
        /// <param name="dtWaitedTimestamp">Data di inizio delle misure nulle</param>
        /// <param name="dtFirstValidSample">Data di fine che non deve essere presente in lista</param>
        /// <returns>Lista di letture nulle</returns>
        private int GetNullReadings(BufferCacheDbHelper logDbHelper, DateTime dtWaitedTimestamp, DateTime dtFirstValidSample)
        {
            int n = 0;
            for (DateTime dt = dtWaitedTimestamp; dt < dtFirstValidSample; dt += logDbHelper.SamplingTime)
            {
                n += _DataManager.SetMisureNulle(logDbHelper.Canale, logDbHelper.RecordConfiguration, dt);
            }
            return n;
        }

        /// <summary>
        /// Trova il timestamp dell'ultimo campione (il più vecchio) che manca all'archivio (i precedenti sono già stati letti tutti).
        /// </summary>
        /// <param name="grandezza">PhysicalQuantity da richiedere</param>
        /// <param name="samplingtime">Periodo di campionamento</param>
        /// <param name="oldestsampleCT">Timestamp dell'ultimo campione comunque disponibile</param>
        /// <returns>Timestamp in Orario Comvenzionale</returns>
        private DateTime LastSampleToReadFor(OutType grandezza, TimeSpan samplingtime, DateTime oldestsampleCT) //potrei ricavre il periodo dalla grandezza ma lo faccio passare come parametro per far prima
        {
            DateTime dtResult;
            //Le TraceMeasures sono basate sui GIORNI (CONVENZIONALI) quindi trascuro la componente oraria
            //DateTime today = ConventionalTime(DeviceTime(DateTime.Now)).Date;
            DateTime today = _DataManager.BaseTime.ConventionalNow.Date;
            //Se il periodo di campionamento è SubDay la data di oggi non deve essere richiesta ma devo interrompere la verifica al giorno precedente (ieri)
            //In realtà questa condizione viene verificata anche nel chiamante: viene verificata anche qui per evitare un brutto LOG di segnalazione di mancanza del dato di oggi
            if (samplingtime < TimeSpan.FromDays(1))
                today -= TimeSpan.FromDays(1);
            for (dtResult = oldestsampleCT.Date; dtResult <= today; dtResult += TimeSpan.FromDays(1))
            {
                if (!anagrafica.Parameters.IsMeasurePresent(grandezza, dtResult))
                {
                    //questo LOG è prolisso e di solo puro DEBUG
                    LoggerManager.Debug("ID {0} - Record with '{1}' sample dated {2:d} is MISSING from DB and must be requested", anagrafica.IDTLT, grandezza, dtResult);
                    if (samplingtime < TimeSpan.FromDays(1))
                        dtResult += samplingtime;
                    return dtResult;
                }
                else
                {
                    //questo LOG è prolisso e di solo puro DEBUG
                    //LoggerManager.Debug("ID {0} - '{1}' sample dated {2:d} is known", anagrafica.IDTLT, grandezza, dtResult);
                }
            }
            return DateTime.MaxValue;
        }

        /// <summary>
        /// Trova il timestamp del primo campione (il più recente) che manca all'archivio
        /// </summary>
        /// <param name="grandezza">PhysicalQuantity da richiedere</param>
        /// <param name="samplingtime">Periodo di campionamento</param>
        /// <param name="startingSampleCT">Timestamp del campione da cui iniziare la ricerca</param>
        /// <param name="oldestSampleCT">Timestamp del campione di fine ricerca</param>
        /// <returns>Timestamp in Orario Comvenzionale</returns>
        private DateTime FirstSampleToReadFor(OutType grandezza, TimeSpan samplingtime, DateTime oldestSampleCT) //potrei ricavre il periodo dalla grandezza ma lo faccio passare come parametro per far prima
        {
            DateTime todayConventional = _DataManager.BaseTime.ConventionalNow.Date;
            if (samplingtime < TimeSpan.FromDays(1))
                todayConventional -= TimeSpan.FromDays(1);
            for (DateTime dtResult = todayConventional; dtResult <= oldestSampleCT; dtResult -= TimeSpan.FromDays(1))
            {
                if (!anagrafica.Parameters.IsMeasurePresent(grandezza, dtResult))
                {
                    if (samplingtime < TimeSpan.FromDays(1))
                        dtResult += (TimeSpan.FromDays(1) - samplingtime);
                    return dtResult;
                }
            }
            return DateTime.MinValue;
        }

        /// <summary>
        /// Recupera la data di riferimento utilizzata per le TraceMeasuresRange. Per le grandezzze con periodo di campionamento giornaliero è la data stessa della lettura
        /// Per le grandezze con periodo più corto occorre fare un piccolo aggiustamento
        /// </summary>
        /// <param name="conventionaltimestamp"></param>
        /// <param name="samplingtime"></param>
        /// <returns></returns>
        private DateTime TraceMeasuresReferenceDate(DateTime conventionaltimestamp, TimeSpan samplingtime)
        {
            if (samplingtime < TimeSpan.FromDays(1))
                return (conventionaltimestamp - samplingtime).Date;
            return conventionaltimestamp.Date;
        }

        /// <summary>
        /// Decodifica dei byte letti dal dispositivo per ogni misura recuperata
        /// </summary>
        /// <param name="logDbHelper">Oggetto di aiuto per l'accesso al LOG</param>
        /// <returns>Lista di letture (meglio dire misure perché, prima del PostProcess, sono presenti anche i dati delle curve)</returns>
        protected int ExtractReadingsFromDBHelper(BufferCacheDbHelper logDbHelper, DateTime OldestAllowedCT)
        {
            int n = 0;
            foreach (KeyValuePair<DateTime, byte[]> item in logDbHelper.DBRecordIterator())
            {
                //Occorre evitare che un campione vecchio rimasto nel log (ad es. a seguito di un arresto e ripartenza) venga letto e spedito, potrebbe dar vita a una trace incompleta
                DateTime RemoteTimestamp = _DataManager.BaseTime.ConvertUTCToRemoteTime(item.Key - _DataManager.BaseTime.Device.BaseUtcOffset); //Con questo passaggio introduco l'eventuale DST
                //    _DataManager.BaseTime.ConvertDeviceToRemoteTime(item.Key);
                DateTime ConventionalTimestamp = _DataManager.BaseTime.ConvertRemoteToConventionalTime(RemoteTimestamp);
                if (ConventionalTimestamp >= OldestAllowedCT)
                    n += _DataManager.EstraiMisure(item.Value, 0, logDbHelper.Canale, logDbHelper.RecordConfiguration, RemoteTimestamp);  // <-- Nelle letture c'è l'ora dispositivo, deve essere convertita in remota
                else
                    LoggerManager.Warn("ID {0} - Sample of {1} rejected as older than {2} (conventional times)", anagrafica.IDTLT, ConventionalTimestamp, OldestAllowedCT);
            }
            return n;
        }

        /// <summary>
        /// Classe di aiuto per la gestione degli Slave Log DB. Oltre a informazioni varie sullo slave che si occupa del Log gestisce in maniera efficente le letture
        /// dei dati agendo come una cache: una volta selezionata (caricata) la finestra sul lo slave, viene completamente letta in memoria con un unico comando, le
        /// eventuali letture successive avvengono dal buffer in memoria piuttosto che dal dispositivo remoto
        /// Funziona lavorando sull'orario interno che è fisso e non rissente dell'ora legale (usa sempre e solo l'ora solare)
        /// ATTENZIONE i campioni giornalieri (forse anche i mensili) vengono campionati tenendo presente l'ora legale e l'ora gas (quindi, d'estate, alle 5)!
        /// </summary>
        public class BufferCacheDbHelper
        {
            public bool Ready { get; protected set; }
            public OutType outType { get; protected set; }  //Usata per le "trace measures"
            public int Canale { get { return (int)Modulo - 1; } }
            public FioLogParameters.VartabElement[] RecordConfiguration { get { return new List<FioLogParameters.VartabElement>(ParametersConfiguration).ToArray(); } } //Simone Perché questa copia?
            public TimeSpan SamplingTime { get; protected set; }
            public ushort usSampledRecords;

            protected FIO_ECUProtocol protocollo;
            FIOChannel Modulo;
            protected uint Progressivo;
            //const int DATETIME_HEADER_REGISTERS = 1 + 6;
            //const int REGISTRI_TOTALI_FINESTRA = 119;
            //const int REGISTRI_DATI_FINESTRA = REGISTRI_TOTALI_FINESTRA - DATETIME_HEADER_REGISTERS;
            public int DATETIME_WINDOW_HEADER_REGISTERS { get; protected set; } //Quresto dato pubblico potrebbe essere nascosto se vienisse migliorata la scansione FAST
            protected int REGISTRI_TOTALI_FINESTRA;
            public UInt16 DATETIME_RECORD_HEADER_REGISTERS { get; protected set; } //Quresto dato pubblico potrebbe essere nascosto se vienisse migliorata la scansione FAST
            protected int REGISTRI_DATI_FINESTRA;
            protected byte[] Finestra;
            DateTime dtWindowTimeStamp;
            public ushort RecordsWindowCapacity { get; protected set; }
            public ushort RecordLength { get; protected set; }
            FioLogParameters.VartabElement[] ParametersConfiguration;
            protected FioLogParameters.VartabElement[] AvailableParameters;
            ushort SamplePeriod;
            bool StatisticalLogger;
            protected string sHeadLog;  //Simone meglio usare protocollo.RemoteId
            protected uint RegisterNumber_IQTY = 26;    //Sceso da 29 a 26 per consentire la lettura del 4° Logger (statistico) del FIO2: la lettura di troppi parametri genera un ILLEGAL DATA ADDRESS
            protected uint ParametersQuantity = 15;
            protected int ParametersStartIndex = 28;
            /// <summary>
            /// Costruttore di base per predisporre lutilizzo dei Setup: forse sotituibile con Setup Statitici che restituiscono un oggetto BufferCacheDbHelper
            /// </summary>
            protected BufferCacheDbHelper()
            {
                Ready = false;
            }

            /// <summary>
            /// da usare quando sono note le caratteristiche del logger
            /// Fornisce informazioni generali sul Logger e provvede ad accelerare le letture con una sorta di meccanismo di 'predizione' delle letture. 
            /// </summary>
            /// <param name="HeadLog">Stringa per i LOG (l'ID del dispositivo) Doppione di protocollo.RemoteId</param>
            /// <param name="protocollo">Usato per interrogare il device</param>
            /// <param name="vartabTemplate">Array di elementi che descrivono le grandezze loggate</param>
            public BufferCacheDbHelper(string HeadLog, FIO_ECUProtocol protocollo, FioLogParameters.VartabElement[] vartabTemplate) //, FioLogParameters.VartabElement[] vte)
                : this()
            {
                DATETIME_WINDOW_HEADER_REGISTERS = 1 + 6;
                REGISTRI_TOTALI_FINESTRA = 120;
                DATETIME_RECORD_HEADER_REGISTERS = 0;

                REGISTRI_DATI_FINESTRA = REGISTRI_TOTALI_FINESTRA - DATETIME_WINDOW_HEADER_REGISTERS;
                this.protocollo = protocollo;
                this.sHeadLog = HeadLog;
                this.AvailableParameters = vartabTemplate;
            }

            //Ritorna false in caso di eccezione, altrimenti ritorna true e setta il bool Ready per indicare se ci sono elementi da leggere
            public bool SetupHelper(FIOChannel Modulo, uint Progressivo)
            {
                #region Lettura info di base del Logger per stampa su LOG e per determinare i parametri programmati

                //Lettura unica di tutte le grandezze caratterizzanti il LOG
                LoggerManager.Debug("ID {0} - Reading Logger information ({1}°)", sHeadLog, Progressivo);
                byte[] rxBuffer;
                try
                {
                    rxBuffer = protocollo.ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.StoredRecords, Modulo, Progressivo), RegisterNumber_IQTY, true);
                }
                catch (Exception ex)
                {
                    LoggerManager.Warn("ID {0} - Exception requesting info from module: {1}, log element #{2} ({3})", sHeadLog, Modulo, Progressivo, ex.Message);
                    Ready = false;
                    return false;
                }
                ushort usValue;
                FIO_ECUDataManager.EstraiValore(rxBuffer, 0, out usValue);
                usSampledRecords = usValue;
                FIO_ECUDataManager.EstraiValore(rxBuffer, 20, out usValue);
                SamplePeriod = usValue;
                FIO_ECUDataManager.EstraiValore(rxBuffer, 22, out usValue);
                StatisticalLogger = (usValue == 2);
                FIO_ECUDataManager.EstraiValore(rxBuffer, 28, out usValue);
                ushort usRecordsLogCapacity = usValue;                                  //Non usato neppure nei log, andrebbero visualizzati x info

                //Periodo di campionamento
                if (SamplePeriod == 0xFFFF)
                    SamplingTime = new TimeSpan(1, 0, 0, 0);   //Giorni
                else if (SamplePeriod == 0xFFFE)
                    SamplingTime = new TimeSpan(30, 0, 0, 0);  //Sarebbero mesi, approssimo così per ora
                else
                    SamplingTime = new TimeSpan(0, 0, SamplePeriod); //Sample Rate in secondi

                //SamplingTime = new TimeSpan(0, 15, 0);

                //Estrazione parametri loggati e costruzione del vettore di configurazione
                ushort[] LogParameter = new ushort[ParametersQuantity];
                for (int i = 0; i < ParametersQuantity; i++)
                {
                    FIO_ECUDataManager.EstraiValore(rxBuffer, ParametersStartIndex + i * 2, out LogParameter[i]);
                    if (LogParameter[i] == 0)   //Al primo valore uguale a zero devo interrompere la scansione (lo slave logger funziona così)
                        break;
                }

                #endregion

                return SetupHelper(Modulo, Progressivo, LogParameter);
            }

            //public BufferCacheDbHelper(FIO_ECUProtocol protocollo, string HeadLog, FIOChannel Modulo, uint Progressivo, UInt16 RECORDREGISTERSLENGTH)
            //{
            //    SetDataWindowSize();
            //    REGISTRI_DATI_FINESTRA = REGISTRI_TOTALI_FINESTRA - DATETIME_WINDOW_HEADER_REGISTERS;
            //    this.protocollo = protocollo;
            //    this.sHeadLog = HeadLog;


            //    this.Modulo = Modulo;
            //    this.Progressivo = Progressivo;
            //    RecordLength = RECORDREGISTERSLENGTH;

            //    RecordsWindowCapacity = (RecordLength == 0) ? (ushort)0 : (ushort)(REGISTRI_DATI_FINESTRA / RecordLength);
            //    LoggerManager.Debug("ID {0} - ({1}/{2}° Log Slave, RecordLength:={3}",
            //        sHeadLog,
            //        Modulo,
            //        Progressivo,
            //        RecordLength);
            //}

            public bool SetupHelper(FIOChannel Modulo, uint Progressivo, OutType[] LogParametersType)
            {
                UInt16[] ParametersIndex = new UInt16[LogParametersType.Length];
                List<FioLogParameters.VartabElement> helper = AvailableParameters.ToList();
                for (int i = 0; i < LogParametersType.Length; i++)
                {
                    ParametersIndex[i] = (UInt16)helper.FindIndex(t => t.otGrandezza == LogParametersType[i]);
                }
                return SetupHelper(Modulo, Progressivo, ParametersIndex);
            }

            public bool SetupHelper(FIOChannel Modulo, uint Progressivo, FioLogParameters.VartabElement[] LogElements)
            {
                ParametersConfiguration = LogElements;
                return CompleteSetup(Modulo, Progressivo);
            }
            public bool SetupHelper(FIOChannel Modulo, uint Progressivo, UInt16[] LogParameters)
            {
                ParametersConfiguration = SetupConfiguration(LogParameters, AvailableParameters);
                return CompleteSetup(Modulo, Progressivo);
            }
            protected bool CompleteSetup(FIOChannel Modulo, uint Progressivo)
            {
                this.Modulo = Modulo;
                this.Progressivo = Progressivo;
                //Determinazione dell'outType:
                //Le misure vengono lette tutte insieme un record alla volta (tutte le misure effettuate alla stessa ora) quindi le TraceMeasures sarebbero identiche
                //per tutte le grandezze misurate. Scelgo quindi una sola grandezza che sarà significativa anche per tutte le altre
                outType = OutType.None;
                for (int i = 0; i < ParametersQuantity && outType == OutType.None; i++)
                    outType = ParametersConfiguration[i].otGrandezza;
                if (outType == OutType.None)    //Non ci sono parametri da loggare !!
                {
                    //Warning!
                    LoggerManager.Warn("ID {0} - ({1}/{2}° Log Slave) SampleRate:={3}, NO supported parameters available in this log", sHeadLog, Modulo, Progressivo, SamplePeriod);
                    return true;
                }
                dtWindowTimeStamp = DateTime.MinValue;
                FastCopy = new Dictionary<DateTime, byte[]>();
                Ready = (usSampledRecords != 0);// commento daniele && (StatisticalLogger == false);    //Se il LOG non ha ancora registrato nulla (fermo o appena partito) evito di proseguire con la ricerca di inutili letture

                #region Calcolo delle dimensioni di un Record e quindi della capacità (in Record) della Finestra

                string logSampleTypes = string.Empty;
                RecordLength = DATETIME_RECORD_HEADER_REGISTERS;
                foreach (FioLogParameters.VartabElement vtElement in ParametersConfiguration)
                {
                    //Anche i tipi non riconosciuti hanno comunque una grandezza nota
                    if (!StatisticalLogger)
                    {
                        if (vtElement.usRegistersSize != 0)  //Composizione stringa con soli parametri noti
                        {
                            RecordLength += vtElement.usRegistersSize;
                            logSampleTypes += vtElement.otGrandezza.ToString() + "  ";
                        }
                    }
                    else
                    {
                        if (vtElement.usRegistersSize != 0)  //Composizione stringa con soli parametri noti
                        {
                            RecordLength += (ushort)(vtElement.usRegistersSize * 8);
                            logSampleTypes += vtElement.otGrandezza.ToString() + " MIN MED MAX SQM ";
                        }
                    }

                }

                #endregion

                RecordsWindowCapacity = (RecordLength == DATETIME_RECORD_HEADER_REGISTERS) ? (ushort)0 : (ushort)(REGISTRI_DATI_FINESTRA / RecordLength);

                LoggerManager.Debug("ID {0} - ({1}/{2}° Log Slave) SampleRate:={3}, SampledRecords:={4}, RecordLength:={5}, Sample Types: {6}", sHeadLog, Modulo, Progressivo, SamplePeriod, usSampledRecords, RecordLength, logSampleTypes);

                return true;
            }

            public bool SetupHelper(FIOChannel Modulo, uint Progressivo, UInt16 RECORDREGISTERSLENGTH)
            {
                this.Modulo = Modulo;
                this.Progressivo = Progressivo;
                RecordLength = RECORDREGISTERSLENGTH;

                RecordsWindowCapacity = (RecordLength == 0) ? (ushort)0 : (ushort)(REGISTRI_DATI_FINESTRA / RecordLength);
                LoggerManager.Debug("ID {0} - ({1}/{2}° Log Slave, RecordLength:={3}",
                    sHeadLog,
                    Modulo,
                    Progressivo,
                    RecordLength);
                Ready = true;
                return true;
            }


            //protected virtual void SetDataWindowSize()
            //{
            //    DATETIME_WINDOW_HEADER_REGISTERS = 1 + 6;
            //    REGISTRI_TOTALI_FINESTRA = 119;
            //    DATETIME_RECORD_HEADER_REGISTERS = 0;
            //}

            //protected void UpdateParameters(UInt16 RECORDREGISTERSLENGTH)
            //{
            //    RecordLength = RECORDREGISTERSLENGTH;
            //}

            /// <summary>
            /// Processo di caricamento in memoria della finestra dati del dispositivo
            /// </summary>
            /// <param name="iCursor">Numero di record alla base della finestra (cioè il record più recente contenuto nella finestra)</param>
            /// <returns></returns>
            public uint LoadLogWindow(uint uiCursor)
            {
                return LoadLogWindowInfo(uiCursor, out dtWindowTimeStamp, out Finestra);
            }
            /// <summary>
            /// Recupero informazioni dal log
            /// </summary>
            /// <param name="Cursor">Numero di record su cuiposizionare la 'testa' della finestra (il record più recente)</param>
            /// <param name="Protocol">Protocollo da usare per le interrogazioni</param>
            /// <param name="sHeadLog">Stringa di Log</param>
            /// <param name="Module">Modulo da interrogare</param>
            /// <param name="Prog">Numero di logger da interrogare</param>
            /// <param name="RecordCapacit">Numero di record che contiene una finestra</param>
            /// <param name="RecordLen">Numero di registri da cui è composto un record (word)</param>
            /// <param name="BaseTimestamp">Timestamp del record più recente in finestra</param>
            /// <param name="Finestra">Sequenza dati ricercata (finestra)</param>
            /// <returns>Numero di record validi disponibili in finestra</returns>
            public virtual uint LoadLogWindowInfo(uint Cursor, out DateTime BaseTimestamp, out byte[] Finestra)
            {
                LoggerManager.Debug("ID {0} - Request for {1} record(s) (the most recent is {2} records ago)", sHeadLog, RecordsWindowCapacity, Cursor);
                //Set cursore
                byte[] txBuffer = FIO_ECUDataManager.FIOFormatValue((ushort)Cursor);
                protocollo.WriteMnemomonicObject(new FioMnemonicObject(FIOObjectId.LogSelector, Modulo, Progressivo), txBuffer, true);
                //Lettura finestra intera per migliorare le prestazioni (cache)
                Finestra = protocollo.ReadMnemonicObject(new FioMnemonicObject(FIOObjectId.LogRecord, Modulo, Progressivo), (uint)(DATETIME_WINDOW_HEADER_REGISTERS + RecordsWindowCapacity * RecordLength), true);
                //Estrazione numero campioni validi
                ushort usValidRegisters;
                if (FIO_ECUDataManager.EstraiValore(Finestra, 0, out usValidRegisters) == 0)
                    throw new Exception("Errore di interpretazione durante la lettura del numero di campioni validi");
                //Estrazione data della base del blocco
                if (FIO_ECUDataManager.EstraiValore(Finestra, 2, out BaseTimestamp) == 0)   //Parto da 2 perchè il primo registro è il contatore di registri validi (non record!)
                    throw new Exception("Errore di interpretazione durante la decodifica dei dati");
                uint uiValidRecords = (usValidRegisters <= DATETIME_WINDOW_HEADER_REGISTERS) ? 0 : (uint)(usValidRegisters - DATETIME_WINDOW_HEADER_REGISTERS) / RecordLength;
                LoggerManager.Debug("ID {0} - Loaded window of {1} valid records with most recent timestamp of {2}", sHeadLog, uiValidRecords, BaseTimestamp);
                return uiValidRecords;
            }

            /// <summary>
            /// Orario di registrazione di un record della finstra in formato 'device' (quello usato dalla macchina)
            /// </summary>
            /// <param name="i">Zero based index del record nella tabella</param>
            /// <returns>Orario di egistrazione</returns>
            public DateTime GetTimeStamp(int i)
            {
                return dtWindowTimeStamp - TimeSpan.FromTicks(SamplingTime.Ticks * i);
            }

            /// <summary>
            /// Lettura dei byte componenti il record dalla cache e momentaneo inserimento in un dizionario con chiave la data di campionamento
            /// </summary>
            /// <param name="i">Numero del record in finestra da estrarre (zero based)</param>
            public void EstraiRecord(int i)
            {
                byte[] byRecord;
                DateTime dtTimestamp;
                EstrazioneRecordInfo(i, out byRecord, out dtTimestamp);

                if (FastCopy.ContainsKey(dtTimestamp))
                {
                    //Verifico che sia un doppione dovuto allo shift del log per inserimento nuovo campione
                    if (!FastCopy[dtTimestamp].SequenceEqual(byRecord))
                        LoggerManager.Warn("ID {0} - A sample already exist with the same timestamp but different values! Timestamp: {1}, discarded record: {2}", sHeadLog, dtTimestamp, StringByteHelper.ByteArrayToString(byRecord));
                }
                else
                {
                    FastCopy.Add(dtTimestamp, byRecord);
                    //LoggerManager.Debug("ID {0} - Inserted sample with timestamp {1}", sHeadLog, dtTimestamp);
                }
            }

            protected virtual void EstrazioneRecordInfo(int i, out byte[] record, out DateTime timestamp)
            {
                record = new byte[RecordLength * 2];
                Array.Copy(Finestra, (DATETIME_WINDOW_HEADER_REGISTERS + i * RecordLength) * 2, record, 0, RecordLength * 2);
                timestamp = GetTimeStamp(i);
            }

            public void InsertNullRecords(DateTime dtFrom)
            {
                DateTime dtTo = GetTimeStamp(0);   //firt available sample
                for (DateTime dt = dtFrom; dt < dtTo; dt += SamplingTime)
                    InsertNullRecord(dt);
            }

            protected void InsertNullRecord(DateTime timestamp)
            {
                try
                {
                    FastCopy.Add(timestamp, null);
                }
                catch (ArgumentException ex)
                {
                    LoggerManager.Warn("ID {0} - Double set of null record for {1}! {2}", sHeadLog, timestamp, ex.Message);
                }
            }

            /// <summary>
            /// Costruzione del vettore di entità che sono effettivamente loggate nel dispositivo corrente
            /// </summary>
            /// <param name="LogParameter">Vettore di indicazioni delle entità loggate</param>
            /// <returns></returns>
            private FioLogParameters.VartabElement[] SetupConfiguration(ushort[] LogParameter, FioLogParameters.VartabElement[] vte)
            {
                string sPost;
                switch (SamplePeriod)
                {
                    case 300:
                        sPost = "5";
                        break;
                    case 900:
                        sPost = "15";
                        break;
                    case 3600:
                        sPost = "h"; //Attenzione: nel solo caso della Qm si dovrebbe usare 1h!!!!! Risolto nel seguito (brutto ma funziona)
                        break;
                    case 65535:
                        sPost = "g";
                        break;
                    case 65534:
                        sPost = "m";    //<-- da verificare!
                        break;
                    default:
                        sPost = string.Empty;
                        LoggerManager.Warn("ID {0} - No specific outType related to time of {1} seconds", sHeadLog, SamplePeriod);
                        break;
                }

                FioLogParameters.VartabElement[] vtResult = new FioLogParameters.VartabElement[ParametersQuantity];
                for (int i = 0; i < ParametersQuantity; i++)
                {
                    vtResult[i] = vte[LogParameter[i]];
                    string sBase = vte[LogParameter[i]].otGrandezza.ToString();

                    if (string.IsNullOrEmpty(sPost))
                    {
                        //Se non è un sampling time per cui c'è un OutType dedicato allora lascio l'OutType originale
                        vtResult[i].otGrandezza = this.AvailableParameters[LogParameter[i]].otGrandezza;
                    }
                    else
                    {
                        int n = sBase.LastIndexOf('_');
                        if (n > 0)
                        {
                            sBase = sBase.Substring(0, n + 1) + sPost;
                            if (sBase == "Vb_h")
                                sBase = "Qb_h";
                            if (sBase == "Vm_h")
                                sBase = "Qm_1h";
                            if (sBase == "Qm_h")
                                sBase = "Qm_1h";
                            //LoggerManager.Debug("ID {0} - Parameter [{1}] = {2} => '{3}'", sHeadLog, i, vtResult[i].otGrandezza, sBase);
                            //Trap della possibile eccezione dovuto ad un OutType non definito per il SamplingTimeRilevato
                            try
                            {
                                vtResult[i].otGrandezza = (OutType)Enum.Parse(typeof(OutType), sBase, false);
                            }
                            catch (ArgumentException)
                            {
                                LoggerManager.Warn("ID {0} - Parameter '{1}' was not an OutType", sHeadLog, sBase);
                                vtResult[i].otGrandezza = OutType.None;
                            }
                        }
                        else
                        {
                            vtResult[i].otGrandezza = this.AvailableParameters[LogParameter[i]].otGrandezza; // FioLogParameters.vartabTemplateFIO1[LogParameter[i]].otGrandezza;
                        }
                    }
                }
                return vtResult;
            }

            private Dictionary<DateTime, byte[]> FastCopy;

            //------------------------------------------------------------------------------------------------------------------------------- POSTPROCESS HINT   vvv
            //Iteratore creato per mantenere privata la FastCopy
            //TODO - potrebbe essere usato per realizzare una struttura con tutte le informazioni per potere rimandare l'estrazione vera e propria alla fase di PostProcess
            public IEnumerable DBRecordIterator()
            {
                return FastCopy.AsEnumerable();
            }
            // Introdurre in fase di PostProcessing l'attività di decodifica della Response
            //public class FIOECU_PostProcessUnit
            //{
            //    public readonly int Canale;
            //    public readonly TimeSpan SamplingPeriod;
            //    public readonly DateTime Timestamp;
            //    public readonly byte[] Response;
            //    public FIOECU_PostProcessUnit(int Canale, TimeSpan SamplingPeriod, byte[] Response, DateTime Timestamp)
            //    {
            //        this.Canale = Canale;
            //        this.SamplingPeriod = SamplingPeriod;
            //        this.Response = Response; //Basata una copia del puntatore?
            //        this.Timestamp = Timestamp;
            //    }
            //}
            //------------------------------------------------------------------------------------------------------------------------------- POSTPROCESS HINT   ^^^            
        }

        #endregion

        //------------------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------------------
        //--FINE BUFFER HELPER----------------------------------------------------------------------------
        //------------------------------------------------------------------------------------------------
        //------------------------------------------------------------------------------------------------

        //protected bool SendCommands(StrategyResult sr, CommandsFromMDM<FioObjectReport> CommandEncoder, bool commit)
        protected bool SendCommands(IStrategyResult sr, CommandsFromMDM<FioObjectReport> CommandEncoder)
        {
            if (_Protocol.EsitoComunicazione != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info("ID {0} - Send commands phase skipped for {1}", anagrafica.IDTLT, executeResult);
                return false;
            }

            bool bAllDone = false;
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                bAllDone = true;
                try
                {
                    List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands); //Mantiene l'ordine dei comandi? Per alcune scitture l'ultimo comando deve essere quello di esecuzione
                    foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                    {
                        LoggerManager.Debug("ID {0} - Gruppo di comandi con ticket {1}", sr.IDTLT, commandsGroup.Ticket);

                        MeterCommandResult mcr = new MeterCommandResult();
                        mcr.DataExe = _DataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                        mcr.Ticket = commandsGroup.Ticket;
                        mcr.Esito = StatoComando.Ok;

                        //Spostare eventuale comando di MODstatus in coda al gruppo ... e se era già l'ultimo?  Poco male ... poco lavoro in più 
                        //ATTENZIONE: in reltà sono diversi i gruppi di comandi che prevedono che un ben determinato comando resti in coda al gruppo, non è solo ModStatus!!!
                        if (commandsGroup.Commands.Count > 1)
                        {
                            ShiftCommand("ModStatus", commandsGroup.Commands);
                        }
                        foreach (StrategyCommand sc in commandsGroup.Commands)
                        {
                            if ((sc.Command == CommandName.Download) || (sc.Key.ToLower() == "firmware") || (sc.Key.ToLower() == "download"))
                            {
                                DownloadFirmware(sc.Value, mcr);
                            }
                            else if (!SendSingleCommand(sr.IDTLT, CommandEncoder, sc))
                            {
                                executeResult = ((ModbusProtocol)baseProtocol).EsitoComunicazione;
                                mcr.Esito = executeResult == MeterCommunicationResult.NOK_HostNotResponding ? StatoComando.Timeout : StatoComando.Ko;
                                break;
                            }
                        }
                        sr.CommandResults.Add(mcr);
                        //Se fallisce anche un solo comando fallisce tutta la sessione
                        if (mcr.Esito == StatoComando.Ok)
                        {
                            LoggerManager.Debug("ID {0} - Commit all...", sr.IDTLT);
                        }
                        else
                        {
                            bAllDone = false;
                            LoggerManager.Warn("ID {0} - Reject all...", sr.IDTLT);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("ID {0} - Exception executing SAC commands: {1}", ex, sr.IDTLT, ex.Message);
                }
                if (sr.CommandResults.Count > 0) //if (commit)
                    availableCommands.SetResult(sr.CommandResults);
            }
            else
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication error ({1})", sr.IDTLT, executeResult);
            }
            return bAllDone;
        }

        #region firmware download

        //downloadEnabled attualmente non serve. Lo lascio perchè potrebbe essere 
        //comodo nel caso cui si voglia inserire un comando di stop download
        bool downloadEnabled = true;
        protected virtual bool DownloadFirmware(string commandString, MeterCommandResult mcr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn("ID {0}: Per un errore di tipo {1} non eseguo il metodo", anagrafica.IDTLT, executeResult);
                return false;
            }

            downloadEnabled = true;
            string[] values = commandString.Split(';');
            string fileName = values[0];
            string activationTimeStr = values[values.Length - 1];
            string completeFileName = string.Empty;

            LoggerManager.Debug("FileName = {0}", fileName);

            //Questo sostituisce il controllo di presenza del file
            uint fileSize = (uint)availableCommands.FirmwareCache.GetSize(fileName);
            if (fileSize == 0)
            {
                LoggerManager.Warn("Firmware file {0} non trovato, procedura di download abortita.", completeFileName);
                mcr.Esito = StatoComando.Ko;
                return false;
            }

            uint segmLength = getSegmentLength();
            uint currSegmLength = segmLength;
            const uint flashBlockLen = 4096;

            uint address = 0;
            ushort firmwareCRC = 0x0000;

            {
                //uint fileSize = (uint)FirmwareCache.GetSize(fileName);
                int numberOfSegments = (int)fileSize / (int)segmLength;
                if (fileSize % segmLength > 0)
                {
                    numberOfSegments++;
                }

                LoggerManager.Debug("fileSize = {0}, segmLength = {1}, numberOfSegments = {2}", fileSize, segmLength, numberOfSegments);

                //GESTIONE FILES H e L
                byte slave;
                Area area;
                if (!getSlaveAndAreaValues(fileName, out slave, out area))
                {
                    mcr.Esito = StatoComando.Ko;
                    return false;
                }

                float downloadProgressPercent = 0;
                while (address < fileSize && downloadEnabled)
                {
                    if (executeResult != MeterCommunicationResult.OK_OK)
                    {
                        mcr.Esito = StatoComando.Ko;
                        return false;
                    }
                    try
                    {
                        if (address % flashBlockLen == 0)
                        {
                            if (!((FIO_ECUProtocol)baseProtocol).FlashBlockErase(slave, area, (ushort)(address / flashBlockLen)))
                            {
                                mcr.Esito = StatoComando.Ko;
                                return false;
                            }
                        }
                        currSegmLength = Math.Min(segmLength, (uint)(fileSize - address));
                        byte[] tmpSegment;
                        availableCommands.FirmwareCache.Read(fileName, address, currSegmLength, out tmpSegment);

                        segmentCRCCalculate(address, ref firmwareCRC, tmpSegment);

                        if (!((FIO_ECUProtocol)baseProtocol).WriteFrame(slave, area, address, tmpSegment))
                        {
                            mcr.Esito = StatoComando.Ko;
                            return false;
                        }

                        address = address + currSegmLength;
                        downloadProgressPercent = (float)address / (float)fileSize * (float)100;
                        LoggerManager.Debug("Download progress percentage: {0:0.0}%.", downloadProgressPercent);
                    }
                    catch (Exception e)
                    {
                        LoggerManager.Error("Exception: " + e.Message, e);
                        mcr.Esito = StatoComando.Ko;
                        return false;
                    }
                }

                if (downloadEnabled)
                {
                    if (!firmwareValidate(activationTimeStr, slave, area, fileSize, firmwareCRC))
                    {
                        mcr.Esito = StatoComando.Ko;
                        return false;
                    }
                }
                else
                {
                    LoggerManager.Warn("Download interruption command");
                }

                return true;
            }
        }

        protected virtual uint getSegmentLength()
        {
            return 1024;
        }

        protected virtual bool getSlaveAndAreaValues(string fileName, out byte slave, out Area area)
        {
            slave = 0;
            area = Area.UpgradeFirmware;
            return true;
        }

        //public virtual void StopDownloadFirmware()
        //{
        //    downloadEnabled = false;
        //}

        protected virtual bool firmwareValidate(string activationTimeStr, byte slave, Area area, uint fileSize, ushort firmwareCRC)
        {
            if (activationTimeStr == DateTime.MinValue.ToString("dd/MM/yyyy"))
            {
                LoggerManager.Info("Immediate firmware validation");
                return ((FIO_ECUProtocol)baseProtocol).ValidateImmediately(slave, area, fileSize, firmwareCRC);
            }
            else
            {
                DateTime activationDate;
                if (!DateTime.TryParse(activationTimeStr, out activationDate))
                {
                    activationDate = new DateTime(2000, 1, 1);
                }
                LoggerManager.Info("Firmware validation date: {0}", activationDate.ToString());
                return ((FIO_ECUProtocol)baseProtocol).ValidateWithTime(slave, area, fileSize, firmwareCRC, activationDate);
            }
        }

        protected virtual void segmentCRCCalculate(uint address, ref ushort firmwareCRC, byte[] tmpSegment)
        {
            if (address == 0)
            {
                firmwareCRC = CRC16_MODBUS_l.Crc.Calculate(tmpSegment, 0, tmpSegment.Length);
            }
            else
            {
                firmwareCRC = CRC16_MODBUS_l.Crc.CalculateContinue(firmwareCRC, tmpSegment);
            }
            LoggerManager.Debug("firmwareCRC = 0x{0:X2}", firmwareCRC);
        }

        #endregion

        void ShiftCommand(string key, List<StrategyCommand> lsc)
        {
            StrategyCommand operativeCommand = lsc.FirstOrDefault(t => t.Key == key);
            if (operativeCommand != null)
            {
                lsc.Remove(operativeCommand);
                lsc.Add(operativeCommand);
            }
        }

        bool SendSingleCommand(string id_log, CommandsFromMDM<FioObjectReport> CommandEncoder, StrategyCommand sc)
        {
            bool esito = true;
            //Ogni comando potrebbe essere implementato tramite più istruzioni di Write
            List<FioObjectReport> lObjReports;
            lObjReports = CommandEncoder.Encode(sc);
            if (lObjReports == null)
            {
                LoggerManager.Warn("ID {0} - Ticket {1}: {2}", id_log, sc.Ticket, CommandEncoder.ErrorMessage);
                esito = false;
            }
            else
            {
                for (int i = 0; esito == true && i < lObjReports.Count; i++)
                    //esito = WriteObject(lObjReports[i].spObject, lObjReports[i].Report); //Invece delle Write potrei usare il metodo che forza automaticamente l'eventuale Validazione
                    esito = SetObject(lObjReports[i].spObject, lObjReports[i].Report);     //in questo modo non è necessario memorizzare in lista l'apposito comando di validazione
            }
            return esito;
        }

        #region Protected code for communications with the protocol: Wrappers per le Read and Write

        //Nota: i metodi di lettura generano eccezione dopo il fallimento di alcuni (3) tentativi. Le Write invece ritornano semplicemente false e vengono gestite da codice.
        //È il caso di uniformare? L'eccezione è comoda per saltare tutta la strategia senza bisogno di intestare ad ogni metodo il controllo sull'Execute Result

        /// <summary>
        /// Richiesta dati relativi ad un oggetto e memorizzazione dei valori ottenuti in StrategyResult
        /// </summary>
        /// <param name="lobjId">Oggetto logico da leggere</param>
        /// <param name="sr">Contenitore per i risultati</param>
        /// <returns>True se i valori sono stati correttamente inseriti</returns>
        public bool StoreObject(FioMnemonicObject cObj, IStrategyResult sr)      //Resa public per consentirne l'uso da pannello di configurazione
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("ID {0} - Skipping procedure for communication errors ({1}) ", sr.IDTLT, executeResult);
                return false;
            }
            byte[] result = ReadObject(cObj, false);
            if (result == null)
            {
                LoggerManager.Debug("ID {0} - No data for '{1}'", anagrafica.IDTLT, cObj.id);
                return false;
            }
            //LoggerManager.Warn("ID {0} - Failed to read '{1}'", sr.IDTLT, lobjId.ObjectId);
            //executeResult = ((ModbusBaseProtocol)baseProtocol).CommunicationResult;
            //return false;
            if (!EstraiDati(cObj, result, sr))
            {
                LoggerManager.Warn("ID {0} - Failed to extract '{1}'", sr.IDTLT, cObj.id);
                return false;
            }
            return true;
        }

        //protected byte[] ReadObject(FioMnemonicObject cObj, uint uiQty, bool WithException)
        protected byte[] ReadObject(FioMnemonicObject cObj, bool WithException)
        {
            try
            {
                byte[] result = _Protocol.ReadMnemonicObject(cObj, 1, WithException);
                if (result == null)
                    executeResult = _Protocol.EsitoComunicazione;
                return result;
            }
            catch (Exception)
            {
                if (_Protocol.EsitoComunicazione == MeterCommunicationResult.NOK_HostNotResponding)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                throw;
            }
        }


        /// <summary>
        /// Prepara un oggetto FIOECUObjectReport da passare al DataManager per l'estrazione vera e propria
        /// </summary>
        /// <param name="lobjId">Identificatore del'oggetto FIO interrogato</param>
        /// <param name="buffer">PDU di risposta ottenuta dal device</param>
        /// <param name="sr">Strategy result per contenere le informazioni estratte</param>
        /// <returns></returns>
        //protected bool EstraiDati(FIO_LogicalObject lobjId, byte[] buffer, StrategyResult sr)
        protected bool EstraiDati(FioMnemonicObject cObj, byte[] buffer, IStrategyResult sr)
        {
            LoggerManager.Debug("ID {0} - Extracting '{1}'", sr.IDTLT, cObj.id);
            FioObjectReport request = new FioObjectReport(cObj, buffer);
            return BaseDataMan.EstraiDati(request, sr);
        }

        /// <summary>
        /// Esegue una Write + CommandRegister
        /// </summary>
        /// <param name="objId">Oggetto logico su cui effettuare la scrittura</param>
        /// <param name="buffer">Dati da scrivere</param>
        /// <returns>True solo se entrambi i metodi sono stati eseguiti con successo</returns>
        protected bool SetObject(FioMnemonicObject objFIO, byte[] buffer)
        {
            if (WriteObject(objFIO, buffer))
                return ActivateCommand(objFIO);
            return false;
        }

        /// <summary>
        /// Scrittura di un buffer di dati ad un indirizzo logico
        /// </summary>
        /// <param name="objId">Indirizzo logico di destinazione</param>
        /// <param name="buffer">Dati da scrivere</param>
        /// <returns>True in caso di conferma dal device</returns>
        protected bool WriteObject(FioMnemonicObject objId, byte[] buffer)
        {
            if (buffer == null || buffer.Length == 0)
                return false;
            return _Protocol.WriteMnemomonicObject(objId, buffer, false);
        }

        /// <summary>
        /// Scrittura di un registro per la validazione di un comando (vd. ad es. registro 208 del P&CD)
        /// </summary>
        /// <param name="objId">Comando</param>
        /// <returns>True in caso di conferma dal device</returns>
        protected bool ActivateCommand(FioMnemonicObject objId)
        {
            //if (objId.Comando == null)
            //    return true;
            ////Il modulo, tipo e progressivo del registro viene estratto dall'oggetto da validare, l'indirizzo viene estratto da FIOECUValidationCommandInfo
            //FIO_LogicalObject cmdObj = new FIO_LogicalObject(objId.Modulo, objId.Progressivo, objId.Tipo, (FIOECUObjectId)objId.Comando.Register);
            //return _Protocol.TryWriteLogicalRegs(cmdObj, FIO_ECUDataManager.FIOFormatValue(FIOECUValidationCommandInfo.GetValue(objId.Comando)));

            return _Protocol.WriteCommandActivation(objId, false);
            //FIOECUObjectReport attivazione = objId.GetActivationCommand();
            //return (attivazione == null) ? true : _Protocol.TryWriteLogicalRegs(attivazione.completeObject.Obj, attivazione.Report);
        }

        #endregion
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    //ATTENZIONE Mentre la classe precedente è la base per la strategia dell'ExplorerDL, la classe seguente è derivata da quella dell'ExplorerDL
    public class FIOECUCommandsFromMDM : ExplorerDLCommandsFromMDM  //CommandsFromMDM<FioObjectReport>
    {
        /* Molti dei seguenti comandi sono previsti per il FIO1, dove possibile sarà opportuno mantenere il più possibile la struttura attuale ma in alcuni casi andranno ridfiniti per il FIO2 */

        /// <summary>
        /// Esegue la ricerca della stringa Key per verificare se corrisponde ad un Comando implementato, in caso affermativo effettua il
        /// parse dei parametri e prepara la lista di messaggi da inviare per l'esecuzione della richiesta.
        /// In caso di anomalia viene riportato il valore 'null' e la variabile ErrorMessage contiene la descrizione dell'anomalia.
        /// </summary>
        /// <param name="sKey">Comando da implementare</param>
        /// <param name="value">Stringa di parametri</param>
        /// <returns>Se il comando e i parametri sono validi riporta la lista dei messaggi</returns>
        protected override List<FioObjectReport> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.FIOECU_SETPOINT:        //FIOECU_SETPOINT: float setpoint
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            float fTmp;
                            fTmp = float.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            return Command_SetPoint(fTmp);
                        }
                        break;
                    case MdmCommand.FIOECU_COMPENSATION:    //FIOECU_COMPENSATION: float fFlowMax, float P1, float P2, float P3, float P4, float P5, float P6, float P7, float P8, float P9, float P10
                        iParameterRequired = 11;
                        if (sValues.Length == 11)
                        {
                            float fFlowMax;
                            fFlowMax = float.Parse(sValues[0]);
                            float[] fPressure = new float[10];
                            for (int i = 0; i < 10; i++)
                                fPressure[i] = float.Parse(sValues[i + 1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            return Command_Compensation(fFlowMax, fPressure);
                        }
                        break;
                    case MdmCommand.FIOECU_SETPROFILING:         //FIOECU_PROFILE: float a1, float a2, ... // 7gg x ( Prest + 7fasce * (P + Qlim + Hb + Mb + He + Me)) = 7x(1 + 7x6) = 301
                        iParameterRequired = 301;
                        if (sValues.Length == 301 || sValues.Length == 252)   //FIO2 usa 49 parametri in più
                        {
                            int n = sValues.Length;
                            float[] fFloat = new float[n];
                            for (int i = 0; i < n; i++)
                                fFloat[i] = float.Parse(sValues[i].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            return Command_SetProfiling(fFloat);
                        }
                        break;
                    case MdmCommand.FIOECU_FLOWMEASUREMENT:     //FIOECU_FLOWMEASURE: (float) RelDens; (float) Ktemp; (ushort) SetCmd; <CAMPO_VUOTO>; (ushort) RegID; (ushort) PresChannel
                        iParameterRequired = 7; //7 parametri per uniformità con il FIO2
                        if (sValues.Length == 7)
                        {
                            float RelDens = float.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            //float Ktemp = float.Parse(sValues[1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            //ushort SetCmd = ushort.Parse(sValues[2]);
                            ////string RegType = StringByteHelper.DecodeOctetStringAsAsciiString(sValues[3], false);
                            //ushort RegID = ushort.Parse(sValues[4]);
                            //ushort PresChannel = ushort.Parse(sValues[5]);
                            //return Command_FlowMeasure(RelDens, Ktemp, SetCmd, RegID, PresChannel);
                            return Command_FlowMeasurement(RelDens);
                        }
                        break;
                    case MdmCommand.FIOECU_CNTUP:           //FIOECU_CNTUP: (ushort) CntUp
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            ushort usCntUp = ushort.Parse(sValues[0]);
                            return Command_CntUp(usCntUp);
                        }
                        break;
                    case MdmCommand.FIOECU_CNTDWN:          //FIOECU_CNTDWN: (ushort) CntDwn
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            ushort usCntDw = ushort.Parse(sValues[0]);
                            return Command_CntDw(usCntDw);
                        }
                        break;
                    case MdmCommand.FIOECU_CNTCOM:          //FIOECU_CNTCOM: (float) CntCom
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            float fCntCom = ushort.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            return Command_CntCom(fCntCom);
                        }
                        break;
                    case MdmCommand.FIOECU_CNT:          //CNTUP1;CNTUP2;CNTDOWN1;CNTDOWN2
                        iParameterRequired = 4;
                        if (sValues.Length == 4)
                        {
                            UInt16?[] Counters = new UInt16?[4];
                            for (int i = 0; i < 4; i++)
                            {
                                if (string.IsNullOrEmpty(sValues[i]))
                                    Counters[i] = null;
                                else
                                    Counters[i] = ushort.Parse(sValues[i]);
                            }
                            return Command_Cnt(Counters);
                        }
                        break;
                    case MdmCommand.FIOECU_SMSALARM:        //FIOECU_SMSALARM: ushort Mode, ushort Interval, string number1, bool Ack1, string number2, bool Ack2, string number3, bool Ack3
                        iParameterRequired = 8;
                        if (sValues.Length == 8)
                        {
                            ushort usMode = ushort.Parse(sValues[0]);
                            ushort usInterval = ushort.Parse(sValues[1]);
                            bool bAck1 = (ushort.Parse(sValues[3]) != 0);
                            bool bAck2 = (ushort.Parse(sValues[5]) != 0);
                            bool bAck3 = (ushort.Parse(sValues[7]) != 0);
                            return Command_SmsAlarm(usMode, usInterval, sValues[1], bAck1, sValues[3], bAck2, sValues[5], bAck3);
                        }
                        break;
                    case MdmCommand.FIOECU_MODSTATUS:       //FIOECU_MODSTATUS: ushort nuovo_stato
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            ushort usTmp;
                            usTmp = ushort.Parse(sValues[0]);
                            return Command_ModStatus(usTmp);
                        }
                        break;
                    case MdmCommand.FIOECU_FLOWLIMIT:       //FIOECU_FLOWLIMIT: ushort Mode, float Qlim, float DeadBand, float InsBand, float Pmin, int Trq, int Tmax_q
                        iParameterRequired = 7;
                        if (sValues.Length == 7)
                        {
                            ushort usMode = ushort.Parse(sValues[0]);
                            float fQlim = float.Parse(sValues[1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float fDeadBand = float.Parse(sValues[2].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float fInsBand = float.Parse(sValues[3].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float fPmin = float.Parse(sValues[4].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            int iTrq = int.Parse(sValues[5]);
                            int iTmax_q = int.Parse(sValues[6]);
                            return Command_FlowLimit(usMode, fQlim, fDeadBand, fInsBand, fPmin, iTrq, iTmax_q);
                        }
                        break;
                    case MdmCommand.FIOECU_COMMON:          //FIOECU_COMMON: float DeadBand, float InsBand, float PuMax, float PuMin, [ushort DurInc, ushort DurDec, ushort Trp, ushort Tmax, float Velocity]
                        iParameterRequired = 9;
                        if (sValues.Length == 9)
                        {
                            float fDeadBand = float.Parse(sValues[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float fInsBand = float.Parse(sValues[1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float fPuMax = float.Parse(sValues[2].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float fPuMin = float.Parse(sValues[3].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

                            ushort usDurInc = ushort.Parse(sValues[4]);
                            ushort usDurDec = ushort.Parse(sValues[5]);
                            ushort usTrp = ushort.Parse(sValues[6]);
                            ushort usTmax = ushort.Parse(sValues[7]);
                            float fVelocity = float.Parse(sValues[8].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

                            return Command_Common(fDeadBand, fInsBand, fPuMax, fPuMin, usDurInc, usDurDec, usTrp, usTmax, fVelocity);
                        }
                        break;
                    //Comandi Fase 2
                    //case MdmCommand.REMOTEDISCONNECT:    //FIOECU_CUSTOMDISCONNECTION: (bool) Mode
                    case MdmCommand.FIOECU_CUSTOMDISCONNECTION:    //FIOECU_CUSTOMDISCONNECTION: (bool) Mode
                        iParameterRequired = 4;
                        if (sValues.Length == 4)
                        //    {
                        //        bool bClose = (ushort.Parse(sValues[0]) != 0);
                        {
                            bool bClose = (ushort.Parse(sValues[0]) != 0);
                            float Psmin = float.Parse(sValues[1].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            float QLim = float.Parse(sValues[2].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                            //DateTime startOfReduction = DateTime.Parse(sValues[3] + " " + sValues[4]);
                            //DateTime startOfReduction = DateTime.Parse(sValues[3], System.Globalization.CultureInfo.InvariantCulture);
                            DateTime startOfReduction = SACUtils.UnpackDateTime(sValues[3]).Value;
                            return Command_CustomDisconnection(bClose, startOfReduction, Psmin, QLim);
                            //    break;
                        }
                        break;
                    //
                    //Definito nella classe base ---------------------------------------------------------------------------------------------------
                    //case MdmCommand.FIOECU_PATROL:          //FIOECU_PATROL: ushort Freq, ushort Calls, ushort Interval, ushort Day, ushort Hour, ushort Minute
                    //    iParameterRequired = 6;
                    //    if (sValues.Length == 6)
                    //    {
                    //        ushort usFrequency = ushort.Parse(sValues[0]);
                    //        ushort usCalls = ushort.Parse(sValues[1]);
                    //        ushort usInterval = ushort.Parse(sValues[2]);
                    //        ushort usDay = ushort.Parse(sValues[3]);
                    //        ushort usHour = ushort.Parse(sValues[4]);
                    //        ushort usMinute = ushort.Parse(sValues[5]);
                    //        return Command_Patrol(usFrequency, usCalls, usInterval, usDay, usHour, usMinute);
                    //    }
                    //    break;
                    //Definito nella classe base ---------------------------------------------------------------------------------------------------
                    //case MdmCommand.FIOECU_DIGITALDEFAULSTATUS:
                    //    iParameterRequired = 4;
                    //    if (sValues.Length == 4)
                    //    {
                    //        bool bStatus_DI1 = (ushort.Parse(sValues[0]) != 0);
                    //        bool bStatus_DI2 = (ushort.Parse(sValues[1]) != 0);
                    //        bool bStatus_DI3 = (ushort.Parse(sValues[2]) != 0);
                    //        bool bStatus_DI4 = (ushort.Parse(sValues[3]) != 0);
                    //        return Command_DigitalInputDefaultStatus(bStatus_DI1, bStatus_DI2, bStatus_DI3, bStatus_DI4);
                    //    }
                    //    break;
                    //Definito nella classe base ---------------------------------------------------------------------------------------------------
                    // @albe da provare in caso ricommentare e spostare su FIO2_socket_rx_strategy

                    case MdmCommand.FIOECU_ANALOGINPUTS_1:
                    case MdmCommand.FIOECU_ANALOGINPUTS_2:
                    case MdmCommand.FIOECU_ANALOGINPUTS_3:
                    case MdmCommand.FIOECU_ANALOGINPUTS_4:
                    case MdmCommand.FIOECU_ANALOGINPUTS_5:
                    case MdmCommand.FIOECU_ANALOGINPUTS_6:
                        iParameterRequired = 23;
                        if (sValues.Length == 23)
                        {
                            float[] Levels = new float[7];
                            bool[] Alarms = new bool[7];
                            bool[] Events = new bool[7];
                            ushort InputNumber = (ushort)((ushort.Parse(sValues[0]) - 1) % 6);        //Numero di ingresso analogico 0-5 (da MDM 1-6)
                            ushort VarTabIndex = (ushort)(((ushort.Parse(sValues[1]) - 1) % 36) + 1); //Indice della grandezza controllata (fissi a Pd, Pu, T/%, Qa, Qb, Qc per il FIO1)
                            for (int i = 0; i < 7; i++)
                            {
                                Levels[i] = float.Parse(sValues[2 + i].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);   //LevelFLS
                            }
                            for (int i = 0; i < 7; i++)
                            {
                                Alarms[i] = (ushort.Parse(sValues[9 + i]) != 0);
                            }
                            for (int i = 0; i < 7; i++)
                            {
                                Events[i] = (ushort.Parse(sValues[16 + i]) != 0);
                            }
                            return Command_AnalogInput(InputNumber, VarTabIndex, Levels, Alarms, Events);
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



        //Implementazione di comandi
        protected List<FioObjectReport> Command_SetPoint(float fSetpoint)
        {
            //CompleteObject co = new CompleteObject(FIOObjectId.ParRemote, _Interpreter);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParRemote);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //AddCompleteCommand(spObj, FIO_ECUDataManager.FIOFormatValue(fSetpoint), lObjectReports);
            lObjectReports.Add(new FioObjectReport(spObj, FIO_ECUDataManager.FIOFormatValue(fSetpoint)));
            return lObjectReports;
        }
        protected List<FioObjectReport> Command_Compensation(float fFlow, float[] fPressures)
        {
            List<byte> lbyFullMessage = new List<byte>();
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fFlow));                         //Valore
            for (int i = 0; i < 10; i++)
                lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fPressures[i]));             //Valore

            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //Buffer di valori
            lObjectReports.Add(new FioObjectReport(new FioMnemonicObject(FIOObjectId.ParCompensationSet), lbyFullMessage.ToArray()));
            //Comando di validazione
            lObjectReports.Add(new FioObjectReport(new FioMnemonicObject(FIOObjectId.PasSetCmd, FIOChannel.Line1), FIO_ECUDataManager.FIOFormatValue((UInt16)3)));
            return lObjectReports;
        }
        protected List<FioObjectReport> Command_SetProfiling(float[] fFloat)      //FIO 1 e FIO2 differcono per la Qlim (di fascia)
        {
            if (fFloat.Length != 301 && fFloat.Length != 252)
                return null;
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //Per limitazione del MODBUS (?) invio un giorno alla volta
            int iCnt = 0;
            FIOObjectId[] ParProfiles = new FIOObjectId[] { FIOObjectId.ParProfileDay1Set, FIOObjectId.ParProfileDay2Set, FIOObjectId.ParProfileDay3Set, FIOObjectId.ParProfileDay4Set,
                                                            FIOObjectId.ParProfileDay5Set, FIOObjectId.ParProfileDay6Set, FIOObjectId.ParProfileDay7Set };
            for (int g = 0; g < 7; g++)
            {
                List<byte> lbyFullMessage = new List<byte>(172); // (Prest + (7fasce * ( Hs + Ms + He + Me + Ps + Qlim))) * 4 = (1 + 7 * 6) * 4 = 172
                //creazione messaggio
                lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fFloat[iCnt++]));          //Prest
                for (int f = 0; f < 7; f++)
                {
                    for (int j = 0; j < 5; j++)
                        lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fFloat[iCnt++]));      //Start, End, Pset
                    if (fFloat.Length == 301)
                        lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fFloat[iCnt++]));      //Qlim
                }
                //for (int i = 0; i < 36; i++, iCnt++)
                //    lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fFloat[iCnt]));          //Valore

                lObjectReports.Add(new FioObjectReport(new FioMnemonicObject(ParProfiles[g], FIOChannel.Line1), lbyFullMessage.ToArray()));            //Comando 1..7
            }
            //lobj = _Interpreter.Logical(FIOObjectId.PasSetCmd);
            byte[] byBuffer = FIO_ECUDataManager.FIOFormatValue((UInt16)1);
            lObjectReports.Add(new FioObjectReport(new FioMnemonicObject(FIOObjectId.PasSetCmd, FIOChannel.Line1), byBuffer));                                //Comando di aggiornamento immediato
            return lObjectReports;
        }
        protected List<FioObjectReport> Command_FlowMeasurement(float fRelDens)
        {
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();

            List<byte> lbyFullMessage1 = new List<byte>();
            lbyFullMessage1.AddRange(FIO_ECUDataManager.FIOFormatValue(fRelDens));                      //RelDens
            //lbyFullMessage1.AddRange(FIO_ECUDataManager.FIOFormatValue(fKtemp));                        //Ktemp
            //lbyFullMessage1.AddRange(FIO_ECUDataManager.FIOFormatValue(usSetCmd));                      //SetCmd
            //CompleteObject co1 = new CompleteObject(FIOObjectId.ParFlowMeasure1, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            FioMnemonicObject spObj1 = new FioMnemonicObject(FIOObjectId.ParFlowMeasure1, FIOChannel.Line1);
            lObjectReports.Add(new FioObjectReport(spObj1, lbyFullMessage1.ToArray()));

            ////CompleteObject co2 = new CompleteObject(FIOObjectId.ParFlowMeasureID, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            //FioMnemonicObject spObj2 = new FioMnemonicObject(FIOObjectId.ParFlowMeasureID, FIOChannel.Line1);            
            //lObjectReports.Add(new FioObjectReport(spObj2, FIO_ECUDataManager.FIOFormatValue(usRegID)));

            ////CompleteObject co3 = new CompleteObject(FIOObjectId.ParFlowMeasure2, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            //FioMnemonicObject spObj3 = new FioMnemonicObject(FIOObjectId.ParFlowMeasure2, FIOChannel.Line1);            
            //lObjectReports.Add(new FioObjectReport(spObj3, FIO_ECUDataManager.FIOFormatValue(usPresChannel)));

            return lObjectReports;
        }
        protected List<FioObjectReport> Command_CntUp(ushort usCntUp)
        {
            //CompleteObject co = new CompleteObject(FIOObjectId.Counters, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.Counters, FIOChannel.Line1);

            byte[] byBody = FIO_ECUDataManager.FIOFormatValue(usCntUp);                                          //Body

            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, byBody));
            return lObjectReports;
        }
        protected List<FioObjectReport> Command_CntDw(ushort usCntDw)
        {
            //CompleteObject co = new CompleteObject(FIOObjectId.CounterUP, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.CounterUP, FIOChannel.Line1);
            byte[] byBody = FIO_ECUDataManager.FIOFormatValue(usCntDw);                                          //Body

            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, byBody));
            return lObjectReports;
        }
        protected List<FioObjectReport> Command_CntCom(float fCntCom)
        {
            //CompleteObject co = new CompleteObject(FIOObjectId.CounterCOM, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.CounterCOM, FIOChannel.Line1);
            byte[] byBody = FIO_ECUDataManager.FIOFormatValue(fCntCom);                                             //Corpo

            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, byBody));
            return lObjectReports;
        }
        protected List<FioObjectReport> Command_Cnt(UInt16?[] Counters)
        {
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            FIOObjectId[] CommandCounter = new FIOObjectId[] { FIOObjectId.CounterUP, FIOObjectId.CounterDOWN, FIOObjectId.CounterUP2, FIOObjectId.CounterDOWN2 };
            for (int i = 0; i < 4; i++)
            {
                if (Counters[i].HasValue)
                {
                    FioMnemonicObject spObj = new FioMnemonicObject(CommandCounter[i], FIOChannel.Default);
                    byte[] byBody = FIO_ECUDataManager.FIOFormatValue(Counters[i].Value);                                         //Corpo
                    lObjectReports.Add(new FioObjectReport(spObj, byBody));
                }
            }
            return lObjectReports;
        }
        protected List<FioObjectReport> Command_SmsAlarm(ushort usMode, ushort usInterval, string sNumber1, bool usAck1, string sNumber2, bool usAck2, string sNumber3, bool usAck3)
        {
            if (sNumber1.Length > 16 || sNumber2.Length > 16 || sNumber3.Length > 16)
                throw new Exception("Invalid 'Number' parameter in SetSmsAlarm");
            if (usMode > 2)
                throw new Exception("Invalid 'Mode' parameter in SetSmsAlarm");

            sNumber1 = sNumber1.PadRight(16, ' ');  //TODO Verifica: Meglio lo spazio o il carattere '\0'?
            sNumber2 = sNumber2.PadRight(16, ' ');
            sNumber3 = sNumber3.PadRight(16, ' ');

            List<byte> lbyFullMessage = new List<byte>();

            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usMode));             //Corpo
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usInterval));         //
            lbyFullMessage.AddRange(Encoding.ASCII.GetBytes(sNumber1));                     //
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usAck1 ? 1 : 0));     //
            lbyFullMessage.AddRange(Encoding.ASCII.GetBytes(sNumber2));                     //
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usAck2 ? 1 : 0));     //
            lbyFullMessage.AddRange(Encoding.ASCII.GetBytes(sNumber3));                     //
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usAck3 ? 1 : 0));     //

            //CompleteObject co = new CompleteObject(FIOObjectId.SmsAlarms, _Interpreter);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.SmsAlarms, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //AddCompleteCommand(spObj, lbyFullMessage.ToArray(), lObjectReports);
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));

            return lObjectReports;
        }

        //Implementazione VIRTUALE di comandi
        protected virtual List<FioObjectReport> Command_ModStatus(ushort modus)
        {
            if ((modus & 0xFF7F) > 3)
            {
                ErrorMessage = string.Format("Invalid Operation Mode: '{0}'", modus);
                return null;
            }

            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.MOD_status);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, FIO_ECUDataManager.FIOFormatValue(modus)));

            //Il comando di validazione deve essere inviato da solo per permettere il set contemporaneo di più valori
            //FioMnemonicObject validationObj = new FioMnemonicObject(FIOObjectId.MOD_SetCmd);
            //lObjectReports.Add(new FioObjectReport(validationObj, FIO_ECUDataManager.FIOFormatValue((UInt16)1)));

            return lObjectReports;
        }
        protected virtual List<FioObjectReport> Command_FlowLimit(UInt16 usMode, float fQlim, float fDeadBand, float fInsBand, float fPmin, int iTrq, int iTmax_q)
        {
            List<byte> lbyFullMessage = new List<byte>();
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usMode));                         //Enable
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fQlim));                          //Qlim
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fDeadBand));                      //DeadBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fInsBand));                       //InsBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fPmin));                          //Pmin
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((float)iTrq));                    //Trq
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((float)iTmax_q));                 //Tmax_q
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((ushort)0));                      //LIM_SetCmd <- Attivazione compresa nel corpo

            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParLimitation, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));
            return lObjectReports;
        }
        protected virtual List<FioObjectReport> Command_Common(float fDeadBand, float fInsBand, float fPuMax, float fPuMin, ushort usDurInc, ushort usDurDec, ushort usTrp, ushort usTmax, float fVelocity)
        {
            List<byte> lbyFullMessage = new List<byte>();
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usDurInc));                       //DurInc
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usDurDec));                       //DurDec
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usTrp));                          //Trp
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usTmax));                         //Tmax

            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue((float)0));                       //4 byte non usati

            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fDeadBand));                      //DeadBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fInsBand));                       //InsBand
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fPuMax));                         //PuMax
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fPuMin));                         //PuMin
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(fVelocity));                      //Velocity
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(0));                              //Spare
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(1));                              //Abilitazione   <- Abilitazione compresa nel corpo

            //CompleteObject co = new CompleteObject(FIOObjectId.ParCommons, _Interpreter);               //Comando 1 (comprensivo di attivazione)
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParCommons, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));
            return lObjectReports;
        }
        protected virtual List<FioObjectReport> Command_CustomDisconnection(bool Close, DateTime timestamp, float P, float Q)
        {
            //COME PROCEDERE CON LO SHUTDOWN? COME SI AGISCE SUI DUE REGISTRI? ATTESA INFO DA FIORENTINI
            ErrorMessage = string.Format("Command for REMOTE SHUTDOWN not implemented yet");
            return null;
            //FIOECU_LogicalObject lobj;
            //if (Close)
            //{   //BLOCCO
            //    lobj = new FIOECU_LogicalObject(FIOECUModule.ECU1, FIOECUObjectId.EUMSet);      //Comando
            //}
            //else
            //{   //RESET
            //    lobj = new FIOECU_LogicalObject(FIOECUModule.ECU1, FIOECUObjectId.EUMReset);    //Comando
            //}
            //List<FIOECUObjectReport> lObjectReports = new List<FIOECUObjectReport>();
            //lObjectReports.Add(new FIOECUObjectReport(lobj, FIO_ECUDataManager.FIOFormatValue((ushort)1)));
            //return lObjectReports;
        }

        //Implementazione OVERRIDE di comandi di: 'CommandsFromMDM'
        //protected override List<FioObjectReport> Command_WakeUp1(char tipo, int intervalInSeconds, int o_start, int m_start, int s_start, int o_end, int m_end, int s_end)
        protected override List<FioObjectReport> Command_WakeUp1(CallingWindow cw)
        {
            byte[] txBuffer = StringByteHelper.StringToByteArray("000100030005000000000000");          //Configurazione base delle patrol
            //Intervallo 1 giorno, 3 tentativi, 5 minuti di attesa tra un tentativo fallito ed il successivo
            switch (cw.type)
            {
                case 'F':
                    txBuffer[9] = (byte)cw.start_hour;
                    txBuffer[11] = (byte)cw.start_minute;
                    break;
                case 'R':
                    //Generazione ora pseudo casuale (in realtà il dispositivo chiamerà sempre alla stessa ora)
                    int tmpStartInMinuti = 60 * cw.start_hour + cw.start_minute;
                    int maxEndInMinuti = 60 * cw.end_hour + cw.end_minute;
                    int realStartInMinuti = RandomGenerator.Next(tmpStartInMinuti, maxEndInMinuti);
                    txBuffer[9] = (byte)(realStartInMinuti / 60);
                    txBuffer[11] = (byte)(realStartInMinuti % 60);
                    break;
                default:
                    LoggerManager.Warn("Primo parametro invalido per la configurazione di una Patrol: sono accettati 'F' e 'R' mentre è arrivato un '{0}'", cw.type);
                    return null;
            }

            //CompleteObject co = new CompleteObject(FIOObjectId.ParPatrols, _Interpreter);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParPatrols, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //AddCompleteCommand(spObj, txBuffer, lObjectReports);
            lObjectReports.Add(new FioObjectReport(spObj, txBuffer));

            return lObjectReports;
        }
        protected override List<FioObjectReport> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            if (tipo.ToUpper() != "GPRS")
            {
                ErrorMessage = string.Format("'{0}' type not implemented for FIO device (only 'GPRS')", tipo);
                return null;
            }
            if (indirizzo.Length > 16)
            {
                ErrorMessage = string.Format("Address field is too long: '{0}' is {1} chars long when the max is 16", indirizzo, indirizzo.Length);
                return null;
            }
            if (porta != 0 && porta != 667)
            {
                indirizzo = indirizzo + ":" + porta.ToString();
                if (indirizzo.Length > 16)
                {
                    ErrorMessage = string.Format("Address field is too long: '{0}' is {1} chars long when the max is 16", indirizzo, indirizzo.Length);
                    return null;
                }
            }
            //CompleteObject co = new CompleteObject(FIOObjectId.ParSacAddress, _Interpreter);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParSacAddress, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //AddCompleteCommand(spObj, Encoding.ASCII.GetBytes(indirizzo.PadRight(16, '\0')), lObjectReports);
            lObjectReports.Add(new FioObjectReport(spObj, Encoding.ASCII.GetBytes(indirizzo.PadRight(16, '\0'))));

            return lObjectReports;
        }

        //Implementazione OVERRIDE di comandi di: 'ExplorerDLCommandsFromMDM'
        protected override List<FioObjectReport> Command_Patrol(ushort usFrequency, ushort usCalls, ushort usInterval, ushort usDay, ushort usHour, ushort usMinute)
        {
            List<byte> lbyFullMessage = new List<byte>();
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usFrequency));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usCalls));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usInterval));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usDay));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usHour));
            lbyFullMessage.AddRange(FIO_ECUDataManager.FIOFormatValue(usMinute));

            //CompleteObject co = new CompleteObject(FIOObjectId.ParPatrols, _Interpreter);
            FioMnemonicObject spObj = new FioMnemonicObject(FIOObjectId.ParPatrols, FIOChannel.Line1);
            List<FioObjectReport> lObjectReports = new List<FioObjectReport>();
            //AddCompleteCommand(spObj, lbyFullMessage.ToArray(), lObjectReports);
            lObjectReports.Add(new FioObjectReport(spObj, lbyFullMessage.ToArray()));

            return lObjectReports;
        }
        //protected override List<FioObjectReport> Command_DisconnectControl(string dummy)
        //{
        //Le seguenti righe sono pronte per l'utilizzo con più parametri di Shutdown e Reset
        //protected List<FIOECUObjectReport> Command_RemoteShtdwn(ushort usMode)
        //{
        //    ////COME PROCEDERE CON LO SHUTDOWN? COME SI AGISCE SUI DUE REGISTRI? ATTESA INFO DA FIORENTINI
        //    //ErrorMessage = string.Format("Command for REMOTE SHUTDOWN not implemented yet");
        //    //return null;
        //    FIOECU_LogicalObject lobj;
        //    byte[] byBody;
        //    if ((usMode & 0x10) != 0)
        //    {   //BLOCCO
        //        lobj = new FIOECU_LogicalObject(FIOECUModule.ECU1, FIOECUObjectId.EUMSet);      //Comando
        //        byBody = FIO_ECUDataManager.FIOFormatValue(usMode);                             //Corpo
        //    }
        //    else
        //    {   //RESET
        //        lobj = new FIOECU_LogicalObject(FIOECUModule.ECU1, FIOECUObjectId.EUMReset);    //Comando
        //        byBody = FIO_ECUDataManager.FIOFormatValue(usMode & 0xFF7F);                    //Corpo
        //    }

        //    List<FIOECUObjectReport> lObjectReports = new List<FIOECUObjectReport>();
        //    lObjectReports.Add(new FIOECUObjectReport(lobj, byBody));
        //    return lObjectReports;
        //}
    }

    //-------------------------------------------------------------------------------------------------------------------------------
    //##############################################################################################################################
    //##############################################################################################################################
    //#######################################      ###  ###       ######       #####################################################
    //#######################################  #######  ###  ###  ###########  #####################################################
    //#######################################  #######  ###  ###  ###########  #####################################################
    //#######################################      ###  ###  ###  ######       #####################################################
    //#######################################  #######  ###  ###  ######  ##########################################################
    //#######################################  #######  ###  ###  ######  ##########################################################
    //#######################################  #######  ###       ######       #####################################################
    //##############################################################################################################################
    //##############################################################################################################################
    //-------------------------------------------------------------------------------------------------------------------------------

}