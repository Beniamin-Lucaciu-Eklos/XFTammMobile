using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.CtzInfo;

namespace SACObjects.Communications.DataManagers
{
    public class ContazNBIoTDataManager : BaseDataManager
    {
        public TimeZoneHelper BaseTime;
        protected UTF8Encoding utf8Encoding;
        private readonly object packetLock;
        public CtzDeviceType deviceType = CtzDeviceType.Hub;

        protected int ofg;
        protected TimeZoneHelper.Zone remoteZoneCode;
        protected TimeZoneHelper.Zone deviceZoneCode;

        public ContazNBIoTDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            if ((ofgc < 0) || (ofgc > 23))
            {
                throw new ArgumentOutOfRangeException($"OFG {ofgc} is out of range");
            }

            this.ofg = ofgc;
            this.remoteZoneCode = remoteZoneCode;
            this.deviceZoneCode = deviceZoneCode;

            CreateBaseTimeZoneHelper(ofgc, remoteZoneCode, deviceZoneCode);
            utf8Encoding = new UTF8Encoding(false, true);
            packetLock = new object();
        }
        protected void CreateBaseTimeZoneHelper(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            bool retVal = false;

            //Ogni pacchetto è processato in un task a sè stante.
            //Per come è strutturato il protocollo di Contazara non dovrebbe accadere mai, ma in teoria
            //è possibile che due pacchetti vengano processati allo stesso momento, questo comporterebbe
            //una possibile concorrenza nell'accesso ai campi della StrategyResult. 
            //Se poi i due pacchetti contenessero dei record provenienti dallo stesso meter, si avrebbe 
            //una possibilità di concorrenza di accesso alla lista di meterReading ed alla diagnostica.
            //Metto un lock per fare in modo che si attenda di finire di processare un pacchetto prima
            //di iniziare a processare il pacchetto successivo. 
            lock (packetLock)
            {
                byte[] receivedPacket = (byte[])dataPack;

                //Attenzione, se metto un blocco try catch all'interno di un lock, in caso di eccezione 
                //esco dal lock. Va bene. In caso di eccezione smetto di processare il pacchetto corrente
                //e posso iniziare a processare quello successivo.
                try
                {
                    CtzPacketType packetType = CtzObjectInfo.getPacketType(receivedPacket);

                    switch (packetType)
                    {
                        case CtzPacketType.Read:
                            return ExtractObjects(receivedPacket, sr);

                        case CtzPacketType.DataRecord:
                            return ExtractDataRecordPacket(receivedPacket, sr);
                    }
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"Exception in data extraction: {e}");
                    return retVal;
                }
            }
            return retVal;
        }

        #region estrazione oggetti

        private bool ExtractObjects(byte[] receivedPacket, IStrategyResult sr)
        {
            //Estraggo il tipo di oggetto letto
            CtzObjects ctZobj = (CtzObjects)receivedPacket[3];
            int index = 6;

            switch (ctZobj)
            {
                case CtzObjects.Programmation:
                    return ExtractProgrammation(receivedPacket, sr, ref index);

                case CtzObjects.Clock:
                    return ExtractClock(receivedPacket, sr, ref index);

                case CtzObjects.Status:
                    return ExtractStatus(receivedPacket, sr, ref index);

                case CtzObjects.ConnectionParams:
                    return ExtractConnectionParams(receivedPacket, sr, ref index);

                case CtzObjects.OfflineProgram:
                    return ExtractOfflineProgram(receivedPacket, sr, ref index);
            }
            return false;
        }

        #region estrazione Oggetto 1

        protected virtual bool ExtractProgrammation(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            try
            {
                //Estrazione di Tries
                ((CtzExtraInfo)sr.InternalInfo).connectionActive = receivedPacket[index++];

                ExtractManualConnectionsNumber(receivedPacket, sr, ref index);

                int fieldLen = 9;
                string tmpStr = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                ((CtzExtraInfo)sr.InternalInfo).connectionPassword = tmpStr.TrimEnd('\x0');
                index += fieldLen;

                //Estrazione delle M struct contenenti gli istanti di connessione per chiamate dati
                byte[][] dataConnectionMStructs = new byte[MAX_READ][];
                for (int i = 0; i < MAX_READ; i++)
                {
                    dataConnectionMStructs[i] = new byte[5];
                    Array.Copy(receivedPacket, index, dataConnectionMStructs[i], 0, 5);
                    index += 5;
                }
                ((CtzExtraInfo)sr.InternalInfo).dataConnectionMStructs = dataConnectionMStructs;

                //Estrazione della M struct contenente l'istante di connessione della chiamata di servizio
                byte[] serviceConnectionMStruct = new byte[5];
                Array.Copy(receivedPacket, index, serviceConnectionMStruct, 0, 5);
                index += 5;
                ((CtzExtraInfo)sr.InternalInfo).serviceConnectionMStruct = serviceConnectionMStruct;
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Error in extracting programmation parameters");
                return false;
            }
            return true;
        }


        protected virtual void ExtractManualConnectionsNumber(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
        }

        #endregion estrazione Oggetto 1

        #region estrazione Oggetto 8

        protected virtual bool ExtractConnectionParams(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            //Per rilevare gli errori di estrazione potrei mettere un blocco try - catch per ogni dato estratto
            //Ma le possibili eccezioni sono soprattutto quelle relative all'indice o al fatto che l'array è nullo.
            //Se ci sono ecezioni di questo tipo non sono in grado di continuare l'estrazione per il dato successivo 
            //perchè il pacchetto o l'indice non sono come dovebbero essere. 
            //Quindi metto un solo blocco try - catch ed in caso di eccezione dichiaro che l'estrazione è fallita ed 
            //abbandono il pacchetto.

            try
            {
                //Estrazione del numero identificativo
                int fieldLen = 9;
                string tmpStr = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                //ATTENZIONE!!! ogni volta che chiedo l'oggetto devo sovrascrivere quello precedente
                //if (sr.CurrentDeviceConfiguration.SimData == null)
                sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup();

                sr.CurrentDeviceConfiguration.SimData.TelephoneNumber = tmpStr.TrimEnd('\x0');
                index += fieldLen;

                //Estrazione dell' APN
                fieldLen = 25;
                tmpStr = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                sr.CurrentDeviceConfiguration.SimData.APN = tmpStr.TrimEnd('\x0');
                index += fieldLen;

                //Estrazione dello username
                fieldLen = 17;
                tmpStr = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                sr.CurrentDeviceConfiguration.SimData.Username = tmpStr.TrimEnd('\x0');
                index += fieldLen;

                //Estrazione della password
                //fieldLen = 17;
                tmpStr = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                sr.CurrentDeviceConfiguration.SimData.Password = tmpStr.TrimEnd('\x0');
                index += fieldLen;

                //Creo il SAC reference group per indirizzo ip e porta dei due server
                //ATTENZIONE!!! ogni volta che chiedo l'oggetto devo sovrascrivere quello precedente
                sr.CurrentDeviceConfiguration.SacReferences = new SACReferenceGroup();
                sr.CurrentDeviceConfiguration.SacReferences.Entries = new List<SACReferenceGroupEntry>();

                //Estrazione dell' hostIP
                SACReferenceGroupEntry hostSrgEntry = new SACReferenceGroupEntry();

                fieldLen = 16;
                tmpStr = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                hostSrgEntry.IP = tmpStr.TrimEnd('\x0');
                index += fieldLen;

                //Estrazione del ServiceIP
                SACReferenceGroupEntry serviceSrgEntry = new SACReferenceGroupEntry();
                //fieldLen = 16;
                tmpStr = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                serviceSrgEntry.IP = tmpStr.TrimEnd('\x0');
                index += fieldLen;

                //Estrazione della local port
                fieldLen = 2;
                ushort tmpUs = BitConverter.ToUInt16(receivedPacket, index);

                ((CtzExtraInfo)sr.InternalInfo).localPort = tmpUs;
                index += fieldLen;

                //Estrazione della Host port
                //fieldLen = 2;
                tmpUs = BitConverter.ToUInt16(receivedPacket, index);
                hostSrgEntry.Porta = tmpUs.ToString();
                sr.CurrentDeviceConfiguration.SacReferences.Entries.Add(hostSrgEntry);
                index += fieldLen;

                //Estrazione della Service port
                //fieldLen = 2;
                tmpUs = BitConverter.ToUInt16(receivedPacket, index);
                serviceSrgEntry.Porta = tmpUs.ToString();
                sr.CurrentDeviceConfiguration.SacReferences.Entries.Add(serviceSrgEntry);
                index += fieldLen;

                //Estrazione di ScanPorts
                ((CtzExtraInfo)sr.InternalInfo).scanPortOrTimeRetry = receivedPacket[index++];

                //Estrazione di Tries
                ((CtzExtraInfo)sr.InternalInfo).tries = receivedPacket[index++];
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Error in extracting connection parameters");
                return false;
            }
            return true;
        }

        #endregion estrazione Oggetto 8

        #region estrazione Oggetto 6

        private bool ExtractOfflineProgram(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            ((CtzExtraInfo)sr.InternalInfo).RdmStructs = null;
            ((CtzExtraInfo)sr.InternalInfo).RdmStructs = GetRdmStructs(receivedPacket, sr.IDTLT, ref index);
            if (((CtzExtraInfo)sr.InternalInfo).RdmStructs == null)
                LoggerManager.Warn($"Id {sr.IDTLT} - Error in extracting offline program");

            return ((CtzExtraInfo)sr.InternalInfo).RdmStructs != null;
        }

        private byte[][] GetRdmStructs(byte[] receivedPacket, string idtlt, ref int index)
        {
            //Verifico che il pacchetto ricevuto sia una read dell'oggetto 6
            CtzPacketType receivedPacketType = CtzObjectInfo.getPacketType(receivedPacket);
            if (receivedPacketType != CtzPacketType.Read)
            {
                LoggerManager.Warn($"ID {idtlt}: can't extract rdm structs from {receivedPacketType} packet type");
                return null;
            }

            CtzObjects ctZobj = (CtzObjects)receivedPacket[3];
            if (ctZobj != CtzObjects.OfflineProgram)
            {
                LoggerManager.Warn($"ID {idtlt}: can't extract rdm structs from {ctZobj} object");
                return null;
            }

            byte active = receivedPacket[index++];

            byte[][] rdmStructs = new byte[CtzInfo.MAX_READ][];
            try
            {
                for (int i = 0; i < CtzInfo.MAX_READ; i++)
                {
                    rdmStructs[i] = new byte[6];
                    Array.Copy(receivedPacket, index, rdmStructs[i], 0, 6);
                    index += 6;
                }
            }
            catch (Exception)
            {
                LoggerManager.Warn($"ID {idtlt}: can't extract rdm structs from {ctZobj} object");
                return null;
            }
            return rdmStructs;
        }

        #endregion estrazione Oggetto 6

        #region estrazione Oggetto 2

        private bool ExtractClock(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            try
            {
                //int index = 6;
                ClockValue clockValue = new ClockValue();

                byte change = receivedPacket[index++];
                byte seconds = receivedPacket[index++];
                byte minutes = receivedPacket[index++];
                byte hour = receivedPacket[index++];
                byte day = receivedPacket[index++];
                byte dayOfWeek = receivedPacket[index++];
                byte month = receivedPacket[index++];
                int year = (int)BitConverter.ToUInt16(receivedPacket, index);

                clockValue.IsLegal = change == 1; //Che poi mica lo uso
                clockValue.When = new DateTime(year, month, day, hour, minutes, seconds);
                clockValue.Gmt = BaseTime.TMZ; //Metto il TMZ del device. Preso da anagrafica
                sr.InternalInfo.clockValue = clockValue;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} Error in decoding clock {e.Message}");
                return false;
            }
            return true;
        }

        #endregion estrazione Oggetto 2

        #region estrazione Oggetto 4

        protected virtual bool ExtractStatus(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            bool goodExtraction = ExtractGsmSignalQuality(receivedPacket, sr, ref index);

            //Spostandomi avanti di 26 bytes arrivo fino ad OnTime
            //OnTime è il primo long del pacchetto. 
            //Qui come long intendo un intero di 4 bytes come definito nella documentazione di Contazara
            index += 26;

            //Spostandomi avanti di 8 bytes arrivo fino ad CzTime
            index += 8;

            goodExtraction &= ExtractBatteryTimeValues(receivedPacket, sr, ref index);

            //Spostandomi avanti di 8 bytes arrivo fino ad Rsrp
            //Rsrp è un int (sempre secondo la documentazione di Contazara è un intero su 2 bytes)
            index += 8;

            goodExtraction &= ExtractSignalQualityValues(receivedPacket, sr, ref index);

            if (!goodExtraction)
                LoggerManager.Warn($"Id {sr.IDTLT} Error in extracting status");

            return goodExtraction;
        }

        protected bool ExtractGsmSignalQuality(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            try
            {
                byte gsmSq = receivedPacket[index++];
                int gsmSignal = RadioLevel.ConvertCSQ(gsmSq);

                //Mi limito a fare il log senza popolare RadioSignal1 perchè verrà popolato con Rsrp che è presente
                //più "a valle" nello stesso pacchetto.
                //sr.MeterInfo.RadioSignal1 = gsmSignal;
                LoggerManager.Debug($"Id {sr.IDTLT} - gsmSq:{gsmSq} [0 31]  gsmSignal:{gsmSignal}dBm [-51 -113]");
                return true;
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Error in extracting values for Gsm Signal Quality");
                return false;
            }
        }

        protected bool ExtractBatteryTimeValues(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            //Mi calcolo il valore dell'indice alla fine di questo blocco. Così, in caso di errore posso saltare il blocco
            //e continuare con l'estrazione dell'oggetto
            int endIndex = index + 16;
            string lastExtractedParam = string.Empty;
            try
            {
                //Estrazione di CzTime
                int fieldLen = 4;
                int CzTime = BitConverter.ToInt32(receivedPacket, index);
                index += fieldLen;
                lastExtractedParam = "CzTime";

                //Salto l'estrazione di SelTime
                index += fieldLen;

                //Estraggo NBOffTime
                int NBOffTime = BitConverter.ToInt32(receivedPacket, index);
                index += fieldLen;
                lastExtractedParam = "NBOffTime";

                //Estraggo NBOnTime
                int NBOnTime = BitConverter.ToInt32(receivedPacket, index);
                index += fieldLen;
                lastExtractedParam = "NBOnTime";

                LoggerManager.Debug($"Id {sr.IDTLT} - NBOffTime:{NBOffTime} NBOnTime:{NBOnTime} CzTime:{CzTime}");

                //Parametri per il calcolo della batteria
                if (((CtzExtraInfo)sr.InternalInfo).BatteryParams == null)
                    ((CtzExtraInfo)sr.InternalInfo).BatteryParams = new int[3];
                ((CtzExtraInfo)sr.InternalInfo).BatteryParams[0] = NBOffTime;
                ((CtzExtraInfo)sr.InternalInfo).BatteryParams[1] = NBOnTime;
                ((CtzExtraInfo)sr.InternalInfo).BatteryParams[2] = CzTime;
            }
            catch (Exception)
            {
                index = endIndex;
                LoggerManager.Warn($"Id {sr.IDTLT} Error in extracting values for battery time calculation. Last correctly extracted param is {lastExtractedParam}");
                return false;
            }

            return true;
        }

        protected bool ExtractSignalQualityValues(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            //Mi calcolo il valore dell'indice alla fine di questo blocco. Così, in caso di errore posso saltare il blocco
            //e continuare con l'estrazione dell'oggetto
            int endIndex = index + 10;
            string lastExtractedParam = string.Empty;
            try
            {
                //In una vecchia email del 12/06/2019 alle 22:00 Javier ci aveva detto che i valori relativi
                //alla qualità del segnale radio sono espressi i Centibel. Per lungo tempo li abbiamo esposti
                //così come ci venivano dal meter. Dovevamo convertirli in Decibel ma abbiamo trovato due modi
                //per fare la conversione e non sapevamo quale usare
                //Durante la riunione del 04/12/2023 ho chiesto a Javier come potevamo convertire i Centibel
                //in Cecibel e lui ha detto che secondo la documentazione del costruttore del modem è sufficiente
                //dividere per 10.
                //Estrazione Rsrp
                int fieldLen = 2;
                double Rsrp = ((double)BitConverter.ToInt16(receivedPacket, index)) / 10; //Divido per 10 per passare da contibel a decibel
                index += fieldLen;
                lastExtractedParam = "Rsrp";

                //Estrazione Rsrq
                double Rsrq = ((double)BitConverter.ToInt16(receivedPacket, index)) / 10; //Divido per 10 per passare da contibel a decibel
                index += fieldLen;
                lastExtractedParam = "Rsrq";

                //Estrazione Rssi
                double Rssi = ((double)BitConverter.ToInt16(receivedPacket, index)) / 10; //Divido per 10 per passare da contibel a decibel
                index += fieldLen;
                lastExtractedParam = "Rssi";

                //Estrazione Ecl
                short Ecl = BitConverter.ToInt16(receivedPacket, index);
                index += fieldLen;
                lastExtractedParam = "Ecl";

                //Estrazione Snr
                double Snr = ((double)BitConverter.ToInt16(receivedPacket, index)) / 10; //Divido per 10 per passare da contibel a decibel
                index += fieldLen;
                lastExtractedParam = "Snr";

                //LoggerManager.Debug($"Id {sr.IDTLT} - Rsrp:{Rsrp}cB [-1234 -458]  Rsrq:{Rsrq}cB [-x -108]  Rssi:{Rssi}[?] Ecl:{Ecl} [0,1,2,255]  Snr:{Snr}cB [-88 300]");
                LoggerManager.Debug($"Id {sr.IDTLT} - Rsrp:{Rsrp}dB [-123,4 -45,8]  Rsrq:{Rsrq}dB [-x -10,8]  Rssi:{Rssi}[?] Ecl:{Ecl} [0,1,2,255]  Snr:{Snr}dB [-8,8 30,0]");

                //Inserimento dei dati in StrategyResult
                //Segnale GSM
                sr.MeterInfo.RadioSignal1 = Rsrp;
                sr.MeterInfo.RadioSignal2 = Ecl;
            }
            catch (Exception)
            {
                index = endIndex;
                LoggerManager.Warn($"Id {sr.IDTLT} Error in extracting signal quality values. Last correctly extracted param is {lastExtractedParam}");
                return false;
            }
            return true;
        }

        #endregion estrazione Oggetto 4

        #endregion estrazione oggetti

        #region estrazione record

        private bool ExtractDataRecordPacket(byte[] receivedPacket, IStrategyResult sr)
        {
            int index = 4;

            ushort packetLen = BitConverter.ToUInt16(receivedPacket, index);
            index += 2;
            LoggerManager.Debug($"Id {sr.IDTLT} - packet length: {packetLen}");

            ushort packetID = BitConverter.ToUInt16(receivedPacket, index);
            index += 2;

            CtzRecordInfo recordInfo = null;
            bool jumped = true;

            do
            {
                int startRecordIndex = index;
                bool extracted = false;

                //Metto un blocco try-catch per parare eventuali eccezioni non gestite durante l'estrazione del record.
                //In caso di eccezione tento di saltare il record e passare a quello successivo.
                try
                {
                    extracted = ExtractSingleRecord(receivedPacket, ref index, out recordInfo);
                }
                catch (Exception)
                {
                    LoggerManager.Warn($"Id {sr.IDTLT} Exception in extracting record");
                    extracted = false;
                }
                if ((extracted) && (recordInfo != null))
                {
                    //Metto un blocco try-catch per parare eventuali eccezioni non gestite che possono esser lanciate
                    //durante l'aggiornamento della StrategyResult.
                    //Anche qui in caso di eccezione tento di saltare il record e passare a quello successivo.
                    try
                    {
                        if (!SaveDataFromRecord(sr, recordInfo))
                        {
                            jumped = JumpRecord(receivedPacket, recordInfo.RecordType, ref index, startRecordIndex);
                        }
                    }
                    catch (Exception e)
                    {
                        LoggerManager.Warn($"Id {sr.IDTLT} Exception in extracting record: {e}");
                        jumped = JumpRecord(receivedPacket, recordInfo.RecordType, ref index, startRecordIndex);
                    }
                }
                else
                {
                    //Cado qui se non sono riuscito ad estrarre il record o se recordInfo è null. 
                    //Se recordInfo è null non ho modo di saltare il record e metto jumped a false uscire dal while
                    //ed interrompere l'estrazione dei record del pacchetto.
                    //Se invece non sono riuscito ad estrarre il record ma il RecordInfo non è null provo a saltare 
                    //il record di cui ho fallito l'estrazione per passare a quello successivo.
                    //In realtà recordInfo non può essere null. 
                    LoggerManager.Warn($"Id {sr.IDTLT} Warning: record extraction failed");
                    jumped = recordInfo != null && JumpRecord(receivedPacket, recordInfo.RecordType, ref index, startRecordIndex);
                }
            }
            while ((index < packetLen - 4) && (jumped));
            if (!jumped)
                LoggerManager.Warn($"Id {sr.IDTLT} Warning: can't extract next records in this frame");

            return true; //Vedi se è il caso di restituire false quando fallisce la decodifica di qualche record.
        }

        private bool SaveDataFromRecord(IStrategyResult sr, CtzRecordInfo recordInfo)
        {
            //Se è un NBMeter (meter integrato) e sono arrivato fino qui sicuramente è in anagrafica e non devo verificare.
            //Non creo la StrategyResultLite e aggiorno direttamente la StrategyResult.
            //Nel caso di NBMeter devo prevedre il caso in cui l'IDTLT della parte meter sia deverso dall'IDTLT
            //della parte hub, pertanto non verifico l'uguaglianza dei due IDTLT ed assegno i consumi all'NBMeter
            if ((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter))
            {
                LoggerManager.Debug($"Id {sr.IDTLT} Hub-part Idtlt: {sr.IDTLT} {recordInfo.GetIdentyStringForNBMeter()}");
                recordInfo.UpdateStrategyResultLite(sr, CtzDeviceType.NbMeter);
                return true;
            }

            //Se il deviceType è un hub e sono riuscito ad estrarre il record del meter cablato
            //significa che sono riuscito a creare il RecordDecoder e quindi il meter cablato è
            //censito in anagrafica
            if (deviceType == CtzDeviceType.Hub)
            {
                IReadOnlyDictionary<DateTime, IStrategyResultLite> currDictionary = null;

                LoggerManager.Debug($"Id {sr.IDTLT} Hub Idtlt: {sr.IDTLT} {recordInfo.GetIdentyStringForWiredMeter()}");

                IStrategyResultLite srLite = null;
                if (sr.InnerResultsAdapter.TryGetValue(recordInfo.Idtlt, out currDictionary))
                {
                    //C'è già una strategyResultLite per questo meter. Ce ne deve essere una sola.
                    if (currDictionary.Count > 1)
                        LoggerManager.Warn($"Id {sr.IDTLT} Warning: {currDictionary.Count} StrategyResultLite present for meter {recordInfo.Idtlt}");

                    srLite = currDictionary.First().Value;
                    //Qui non passo al metodo la variabile deviceType, ma specifico CtzDeviceType.Hub
                    recordInfo.UpdateStrategyResultLite(srLite, CtzDeviceType.Hub);
                }
                else
                {
                    //Non c'è ancora nessuna strategyResultLite per il meter che ha inviato questo record.
                    srLite = recordInfo.CreateStrategyResultLite();//Il metodo crea una strategyResultLite completa della lettura contenuta nel record.
                    if (srLite != null)
                    {
                        var newDictionary = new Dictionary<DateTime, IStrategyResultLite>();
                        newDictionary[DateTime.Now] = srLite;
                        sr.InnerResultsAdapter.SetValue(recordInfo.Idtlt, newDictionary);
                    }
                }
                return true;
            }

            return false;
        }


        private bool ExtractSingleRecord(byte[] receivedPacket, ref int index, out CtzRecordInfo recordInfo)
        {
            recordInfo = new CtzRecordInfo();
            if (!ExtractRecordHeader(receivedPacket, ref index, recordInfo))
                return false;

            if (!ExtractRecordIndex(receivedPacket, ref index, recordInfo))
                return false;

            if (!ExtractBasicRecord(receivedPacket, ref index, recordInfo))
                return false;

            CtzRecordManager recordManager = CreateRecordManager(recordInfo);

            if (recordManager == null)
            {
                LoggerManager.Warn($"Warning: can't find record reader for record from {recordInfo.Idtlt}");
                return false;
            }
            else
            {
                return recordManager.ExtractRecord(receivedPacket, ref index);
            }
        }

        //Per adesso il CtzRecordManager è l'unico record manager disponibile, ma in futuro ci potrebbero essere
        //dei meter di costruttori diversi da Contazara agganciati a degli hub Contazara. In tal caso ci potranno 
        //essere diversi recordManager in grado di estrarre record di formato diverso.
        protected CtzRecordManager CreateRecordManager(CtzRecordInfo recordInfo)
        {
            //Se è un NBMeter creo un recordManager con i dati del DataManager
            //Qui il check del costruttore non è necessrio perchè è già stato fatto al momento
            //della ricezione del primo pacchetto.
            if ((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter))
                return new CtzRecordManager(ofg, remoteZoneCode, deviceZoneCode, recordInfo);

            StrategyRegistryEnhanced meterRegistry;

            //Faccio qui la identification sul seriale del dispositivo che ha inviato il record
            if (SearchMeterRegistry(recordInfo, out meterRegistry))
            {
                switch (meterRegistry.COST)
                {
                    case Costruttore.CONTAZARA_HUB:
                    case Costruttore.CONTAZARA_WIRED_METER:
                    case Costruttore.CONTAZARA_NBMETER:
                        bool constructorError = CheckForCtzConstructorError(meterRegistry, recordInfo.Idtlt);
                        if (!constructorError)
                            return new CtzRecordManager(meterRegistry.OFGC, meterRegistry.TMZ, recordInfo);
                        break;

                    default:
                        break;
                }
            }

            return null;
        }

        public bool SearchMeterRegistry(CtzRecordInfo recordInfo, out StrategyRegistryEnhanced meterRegistry)
        {
            //Lo shortSerialNumber è uguale al longSerialNumber a cui sono state tolte le lettere
            //Potrebbe eccadere che due meter con longSerialNumber diversi abbiano lo stesso shortSerialNumber.
            //Per questo faccio prima la ricerca del longSerialNumber. Se non trovo niente faccio la ricerca
            //per lo shortSerialNumber. Purtroppo però, attualmente tutti i meter sono censiti con lo shortSerialNumber,
            //perchè i meter vecchi hanno solo quello e perchè i meter nuovi già in campo sono stati censiti con lo short.
            //Pertanto la ricerca con il longSerialNumber è destinata a fallire nella maggior parte dei casi.
            IdentifyData identifyData = new IdentifyData();

            IPdrInfoSource limitedPdrSource = SacApplication.Current.GetLimitedPdrInfoSource();

            if (!string.IsNullOrEmpty(recordInfo.LongSerialNumber))
            {
                identifyData.idtlt = recordInfo.LongSerialNumber;
                if (limitedPdrSource.GetRegistryByIDTLT(identifyData, out meterRegistry) && (meterRegistry != null))
                {
                    LoggerManager.Info($"MeterRegistry found via Long Serial number (BField): {recordInfo.LongSerialNumber}");
                    recordInfo.SerNumType = CtzRecordInfo.SerialNumberType.LongSerial;
                    return true;
                }
            }

            identifyData.idtlt = recordInfo.SerialNumber;
            if (limitedPdrSource.GetRegistryByIDTLT(identifyData, out meterRegistry) && (meterRegistry != null))
            {
                LoggerManager.Info($"MeterRegistry found via Serial number: {recordInfo.SerialNumber}");
                recordInfo.SerNumType = CtzRecordInfo.SerialNumberType.ShortSerial;
                return true;
            }
            return false;
        }

        protected virtual bool ExtractBasicRecord(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            //Nei CZBus2.0 il BasicRecord contiene anche l'extended serial number (BFIELD).
            //Anche nei record orari il BasicRecord contiene l'extended serial number.
            //C'era un secondo controllo, che verificava che il nibble basso del tipo di record fosse 3, il controllo
            //serviva ad includere i record orari, ma era inutile perchè nella email di Javier di 
            //lunedì 14/10/2019 08:53 si dice che i record orari fanno parte del protocollo CZBus2.0 e come tali hanno 
            //il bit più significativo alzato. Quindi rientrano nel primo controllo.
            if ((recordInfo.RecordType & 0x80) == 0x80)
            {
                int fieldLen = 12;
                recordInfo.LongSerialNumber = utf8Encoding.GetString(receivedPacket, index, fieldLen);
                index += fieldLen;
            }

            return true;
        }

        private bool CheckForCtzConstructorError(StrategyRegistryEnhanced meterRegistry, string serialNumber)
        {
            if (meterRegistry.COST == Costruttore.CONTAZARA_HUB)
            {
                LoggerManager.Warn($"Warning: {serialNumber} is a meter but is registered as an HUB");
                return true;
            }

            //In realtà questo caso qui non si presenterà mai perchè questo tipo di errore è intercettato a monte.
            if (((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter)) &&
                (meterRegistry.COST != Costruttore.CONTAZARA_NBMETER))
            {
                LoggerManager.Warn($"Warning: {serialNumber} is an NbMeter or a StaticMeter but it is registered as {meterRegistry.COST}");
                return true;
            }

            if ((deviceType == CtzDeviceType.Hub) && (meterRegistry.COST != Costruttore.CONTAZARA_WIRED_METER))
            {
                LoggerManager.Warn($"Warning: {serialNumber} is a wired meter but it but is registered as {meterRegistry.COST}");
                return true;
            }

            return false;
        }

        protected virtual bool GetRecordLength(byte[] receivedPacket, byte recordType, int startRecordIndex, out int recordLen)
        {
            recordLen = -1;
            int cz2000BasicRecordLen = 30;
            int extFieldLength = 24;
            int cz20BasicRecordLen = 40;
            int mem2000Length = 256;
            switch (recordType)
            {
                case 0x00:
                    //Lettura basica  Protocollo CZ2000
                    recordLen = cz2000BasicRecordLen;
                    break;

                case 0x01:
                    //Lettura estesa Protocollo CZ2000
                    recordLen = cz2000BasicRecordLen + extFieldLength;
                    break;

                case 0x02:
                    //Lettura completa Protocollo CZ2000
                    recordLen = cz2000BasicRecordLen + mem2000Length;
                    break;

                case 0x80:
                    //Lettura basica  Protocollo CzBus2.0
                    recordLen = cz20BasicRecordLen;
                    break;

                case 0x81:
                    //Lettura estesa Protocollo CzBus2.0
                    recordLen = cz20BasicRecordLen + extFieldLength;
                    break;

                case 0x82:
                    //Lettura completa Protocollo CzBus2.0
                    recordLen = cz20BasicRecordLen;
                    recordLen += GetPagesLength(receivedPacket, recordLen, startRecordIndex);
                    break;
            }

            //Se ancora non ho trovato la lunghezza del record vedo se è un record orario
            if (recordLen == -1)
            {
                //Record orario: tipo 0xN3 con il byte 7 alzato perchè è un record del protocollo CzBus2.0
                //Quindi N va da 9 a F. Ci sono 3 bytes per esprimere il numero di giorni contenuti nel record
                //quindi un record orario può contenere un massimo di 7 giorni. Proprio il massimo numero di 
                //giorni che un meter riesce a contenere. 
                byte protocolType = (byte)(recordType & 0xF0);
                if (((protocolType >= 0x90) && (protocolType <= 0xF0)) &&  //Condizione sul Nibble alto
                    ((recordType & 0x0F) == 0x03))                         //Condizione sul Nibble basso
                {
                    int numbOfSamples = ((byte)(recordType & 0x7F) >> 4) * 24;
                    recordLen = 2 * numbOfSamples + 55;
                }
            }

            //Se ancora non ho trovato la lunghezza del record è un record di tipo sconosciuto
            if (recordLen == -1)
            {
                LoggerManager.Warn($"Unknown record type 0x{recordType:X2}. Can't jump record.");
                return false;
            }
            return true;
        }

        public virtual int GetPagesLength(byte[] receivedPacket, int currentRecordLen, int startRecordIndex)
        {
            int pagesLength = 0;
            int tmpIndex = startRecordIndex + currentRecordLen;
            byte pageLength;
            byte pageNum;
            do
            {
                pageLength = receivedPacket[tmpIndex++];
                pageNum = receivedPacket[tmpIndex++];
                tmpIndex = tmpIndex + pageLength - 1;
                pagesLength = pagesLength + pageLength + 1;
                //La lunghezza di una pagina è data dal valore del campo length più un byte
            }
            while ((pageNum & 0x80) == 0);

            return pagesLength;
        }

        protected virtual bool JumpRecord(byte[] receivedPacket, byte recordType, ref int index, int startRecordIndex)
        {
            bool ok = GetRecordLength(receivedPacket, recordType, startRecordIndex, out int recordLen);
            if (!ok)
            {
                LoggerManager.Warn($"Can't find record length for record type 0x{recordType:X2}. Can't jump record.");
                return false;
            }

            //Fino qui ho calcolato il recordLen dei vari tipi di pacchetto
            index = startRecordIndex + recordLen;
            LoggerManager.Debug($"Jumping to index {index}");
            return true;
        }


        private bool ExtractRecordHeader(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            byte registryType = receivedPacket[index++];

            byte recordType = receivedPacket[index++];
            if (!ExtractTimeStamp(receivedPacket, ref index, out DateTime timeStamp))
                return false;

            int fieldLen = 8;
            string serialNumber = utf8Encoding.GetString(receivedPacket, index, fieldLen);
            index += fieldLen;

            byte firmware = receivedPacket[index++];

            byte version = receivedPacket[index++];

            LoggerManager.Debug($"[Basic record] registryType: {registryType}, recordType: 0x{recordType:X2}, timestamp: {timeStamp}, serialNumber: {serialNumber}, firmware: {firmware}, version: {version}");

            if (!recordInfo.TrySetRecordType(recordType))
                return false;

            recordInfo.registryType = registryType;
            recordInfo.timeStamp = timeStamp;
            recordInfo.SerialNumber = serialNumber;
            recordInfo.firmware = firmware;
            recordInfo.version = version;

            return true;
        }

        private bool ExtractTimeStamp(byte[] receivedPacket, ref int index, out DateTime dt)
        {
            dt = DateTime.MinValue;
            try
            {
                int seconds = receivedPacket[index++];
                int minutes = receivedPacket[index++];
                int hour = receivedPacket[index++];
                int day = receivedPacket[index++];
                int month = receivedPacket[index++];
                int year = (int)BitConverter.ToUInt16(receivedPacket, index);
                index += 2;

                dt = new DateTime(year, month, day, hour, minutes, seconds);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error extracting Timestamp {e.Message}");
                return false;
            }
            return true;
        }

        private bool ExtractRecordIndex(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            //Sulla base del tipo di record, o meglio del tipo di device, CZ2000 o CzBus2.0 
            //devo usare il BAS di 3 o 5 bytes per estrarre il valore dai 6 bytes dell'index
            //Devo usare il CzBus2.0 se (((recordInfo.recordType & 0x80) == 0x80) || ((recordInfo.recordType & 0x0F) == 0x03))
            switch (recordInfo.RecordType & 0xF0)
            {
                case 0x00:
                    return ExtractCZ2000RecordIndex(receivedPacket, ref index, recordInfo);

                //Se è 0x80 il record è un CzBus2.0
                //Se è 0xN3 è un record orario ed è gestibile con CzBus2.0
                default:
                    return ExtractCZBus20RecordIndex(receivedPacket, ref index, recordInfo);
            }
        }


        private bool ExtractCZBus20RecordIndex(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            //00 00 00 00 01 86 Index
            //35 60 30 BAS

            //calcolo il valore
            int fieldLen = 6;

            byte[] baVal = new byte[fieldLen];
            Array.Copy(receivedPacket, index, baVal, 0, fieldLen);
            long? mantissa = BcdHelper.BcdLongUnpack(baVal, true);
            if (!mantissa.HasValue)
            {
                LoggerManager.Warn($"Error in deconding index from bytes {StringByteHelper.ByteArrayToString(baVal)}");
                return false;
            }
            index += 6;

            //estraggo l'esponente
            int expValue = (byte)(receivedPacket[index] & 0x0F);

            //Estraggo il segno dell'esponente
            if ((receivedPacket[index] & 0x10) > 0)
                expValue = -expValue;

            //Si deve esporre il volume in metri cubi, perciò sulla base della 
            //unità di misura si deve apportare una correzione all'esponente.
            byte unit = (byte)((receivedPacket[index++] & 0xE0) >> 5);
            if (!recordInfo.TrySetUnit(unit))
                return false;

            //1 means litres, 2 means m3 NO!!! è il contrario
            //Nella sua email del lunedì 30/09/2019 08:42 Javier converma che "1 means m3 and 2 means liters".
            if (unit == 2)
                expValue -= 3;

            recordInfo.expValue = expValue;
            ComposeExpValue(mantissa.Value, recordInfo.expValue, out recordInfo.value);
            LoggerManager.Debug($"Record Index: {recordInfo.value}");


            //Estraggo altri valori dal BAS: estraggo il valore di batteria
            //Uso il batteryLevel per calcolare una percentuale. 
            byte batteryPercentage = 0xFF;
            byte batteryLevel = receivedPacket[index++];
            if ((batteryLevel >= 0x30) && (batteryLevel <= 0x6F))
            {
                batteryPercentage = (byte)(((batteryLevel - 0x30) * 100) / (0x6F - 0x30));
            }
            else
            {
                LoggerManager.Warn($"Invalid value for battery level: {batteryLevel}");
                batteryLevel = 0;
            }
            recordInfo.batteryPercentage = batteryPercentage;

            //Uso il batteryLevel per popolare anche la diagnostica. 
            //Imposto le soglie secondo quanto detto da Javier nella sua email del 06/09/2019 08:10 
            byte veryLowThreshold = 0x35;
            byte lowThreshold = 0x3F;

            List<MeterDiag> recordDiag = new List<MeterDiag>();
            if (batteryLevel < veryLowThreshold)
                recordDiag.Add(MeterDiag.Guasto_alimentazione);

            if ((batteryLevel >= veryLowThreshold) && (batteryLevel < lowThreshold))
                recordDiag.Add(MeterDiag.Low_battery);

            //Uso il batteryLevel per popolare la durata residua.
            recordInfo.batteryCharge = (batteryLevel < lowThreshold) ? -1 : 999999;


            //Estraggo altri valori dal BAS: estraggo la diagnostica
            byte diag = receivedPacket[index++];
            if (diag >= 0x30)
                diag = (byte)(diag - 0x30);

            if ((diag & 0x01) > 0)
                recordDiag.Add(MeterDiag.Allarme_hardware);

            if ((diag & 0x02) > 0)
                recordDiag.Add(MeterDiag.Tampering);

            //Nella email di Javier di mercoledì 06/11/2019 19:18 si dice che  
            //questo bit indica solo che il meter sta consumando. Non è interessante.
            //if ((diag & 0x04) > 0)
            //    recordDiag.Add(MeterDiag.NoConsumptionIs);

            if ((diag & 0x08) > 0)
                recordDiag.Add(MeterDiag.Flusso_inverso);

            if ((diag & 0x10) > 0)
                recordDiag.Add(MeterDiag.Perdita_rilevata);

            //Nella email di Javier di mercoledì 06/11/2019 19:18 si dice che  
            //questo bit indica la presenza di almeno un allarme nella lettura estesa.
            //qui non lo considero.
            //if ((diag & 0x20) > 0)
            //    recordDiag.Add(MeterDiag.Allarme_generico);

            if (recordDiag.Count > 0)
                recordInfo.UpdateRecordDiag(recordDiag);

            return true;
        }


        //Rimettere private
        private bool ExtractCZ2000RecordIndex(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            //00 07 39 91 52 00     Index (Devo usare solo i primi 5 bytes)
            //40 00 33 00 00        BAS

            //calcolo il valore
            int fieldLen = 5;

            //Rappresentazione BCD
            byte[] baVal = new byte[fieldLen];
            Array.Copy(receivedPacket, index, baVal, 0, fieldLen);
            long? mantissa = BcdHelper.BcdLongUnpack(baVal, true);
            if (!mantissa.HasValue)
            {
                LoggerManager.Warn($"Error in deconding index from bytes {StringByteHelper.ByteArrayToString(baVal)}");
                return false;
            }
            index += 6;

            byte unit = (byte)(receivedPacket[index] & 0x0F);

            //Unit = 0 means decilitre, Unit = 1 means litre, Unit = 2 means decalitre, and so on.
            //Come al solito devo esprimere il volume in metri cubi perciò devo modificare l'esponente:
            //++++++++++++++++++++++++++++++++++++++++++++++++
            // valore |   unità   | fattore molt | esponente |
            //++++++++++++++++++++++++++++++++++++++++++++++++
            //   0    | decilitri |    10000     |    -4     |
            //++++++++++++++++++++++++++++++++++++++++++++++++
            //   1    |   litri   |     1000     |    -3     |
            //++++++++++++++++++++++++++++++++++++++++++++++++
            //   2    | decalitri |      100     |    -2     |
            //++++++++++++++++++++++++++++++++++++++++++++++++
            //   3    | ettolitri |       10     |    -1     |
            //++++++++++++++++++++++++++++++++++++++++++++++++
            //   4    | metri cubi|        1     |     0     |
            //++++++++++++++++++++++++++++++++++++++++++++++++

            //Adotto la seguente regola generale: exp = Unit -4
            int expValue = unit - 4;
            recordInfo.expValue = expValue;
            ComposeExpValue(mantissa.Value, recordInfo.expValue, out recordInfo.value);
            LoggerManager.Debug($"Record Index: {recordInfo.value}");


            //Estraggo altri valori dal BAS: estraggo la diagnostica
            List<MeterDiag> recordDiag = new List<MeterDiag>();
            byte diag = (byte)((receivedPacket[index] & 0xF0) >> 4);

            if ((diag & 0x01) > 0)
                recordDiag.Add(MeterDiag.Allarme_generico);

            if ((diag & 0x08) > 0)
                recordDiag.Add(MeterDiag.Perdita_rilevata);

            //if (recordDiag.Count > 0)
            //    recordInfo.recordDiag = recordDiag;
            index += 2;

            //Estraggo altri valori dal BAS: estraggo il valore di batteria
            byte batteryFlags = (byte)((receivedPacket[index] & 0xF0) >> 4);
            if (batteryFlags > 3)
            {
                LoggerManager.Warn($"Invalid value for battery flags: {batteryFlags}");
            }


            //3 means ok, 1 means low battery (meter to be replaced), 0 means very low battery.
            if (batteryFlags == 1)
                recordDiag.Add(MeterDiag.Low_battery);

            if (batteryFlags == 0)
                recordDiag.Add(MeterDiag.Guasto_alimentazione);

            if (recordDiag.Count > 0)
                recordInfo.UpdateRecordDiag(recordDiag);


            //Uso il valore della batteria per popolare la carica
            if (batteryFlags == 3)
                recordInfo.batteryCharge = 999999;
            else
                recordInfo.batteryCharge = -1;

            index += 3;
            return true;
        }

        public static bool ComposeExpValue(long mantissa, int expValue, out double value)
        {
            return ComposeExpValueNumeric(mantissa, expValue, out value);
        }

        private static bool ComposeExpValueNumeric(long mantissa, int expValue, out double value)
        {
            value = Math.Pow(10, expValue) * mantissa;
            return true;
        }


        #endregion estrazione record

        #region estrazione risposte pachetti firmware

        public static int GetAckedFirmwareSegment(byte[] receivedPacket, string idtlt)
        {
            int ackedPacket = -1;
            CtzPacketType receivedPacketType = CtzObjectInfo.getPacketType(receivedPacket);
            if ((receivedPacketType != CtzPacketType.FirmwarePageOk) && (receivedPacketType != CtzPacketType.FirmwarePageFail))
            {
                LoggerManager.Warn($"ID {idtlt} - Error: received packet {receivedPacketType} expected packet {CtzPacketType.FirmwarePageOk} (FirmwarePageOk) or {CtzPacketType.FirmwarePageFail} (FirmwarePageFail)");
                return int.MinValue;
            }

            int length = (int)BitConverter.ToUInt16(receivedPacket, 4);
            if (length > 0)
            {
                ackedPacket = (int)BitConverter.ToUInt16(receivedPacket, 6);
            }
            return ackedPacket;
        }

        #endregion estrazione risposte pachetti firmware

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
        }

        //Il calcolo dell'energia della batteria è eseguito secondo quanto indicato nel documento 
        //NB IoT devices: Battery consumption algorithm Revised: 11/Dec/2019
        public void RemainingBatteryCalculate(IStrategyResult sr, CtzDeviceType deviceType, DateTime dti)
        {
            //I dati per il calcolo della batteria vengono letti nell'oggetto 4.
            //Questo oggetto viene letto con le periodiche, quindi può accadere 
            //che i dati dell'oggetto 4 non siano presenti nella StrategyResult.
            if (((CtzExtraInfo)sr.InternalInfo).BatteryParams == null)
                return;

            //Se il deviceType è sconosciuto non sono in grado di capire se è un hub o un meter integrato.
            //e quindi non sono in grado di fare il calcolo.
            //In realtà questa condizione non si verifica mai perchè se trovo una versione firmware
            //da cui non sono in grado di stabilire il tipo di apparato suppongo che sia un Hub.
            if (deviceType == CtzDeviceType.Unknown)
                return;
            double a, b, c;
            double totalCharge;
            double consumedCharge;
            double remainingCharge;
            if ((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter))
            {
                //Meter integrato
                a = ((CtzExtraInfo)sr.InternalInfo).BatteryParams[0] * 0.071;
                b = ((CtzExtraInfo)sr.InternalInfo).BatteryParams[1] * 35;
                c = ((CtzExtraInfo)sr.InternalInfo).BatteryParams[2] * 6;
                totalCharge = 10400;
            }
            else
            {
                int numbOfMeters = sr.InnerResultsAdapter.Count;
                if (numbOfMeters == 0)
                    return;

                //Hub.
                a = ((CtzExtraInfo)sr.InternalInfo).BatteryParams[0] * 0.103;
                b = ((CtzExtraInfo)sr.InternalInfo).BatteryParams[1] * 35;
                c = ((CtzExtraInfo)sr.InternalInfo).BatteryParams[2] * (15 + 2 * numbOfMeters);
                totalCharge = 20800;
            }

            consumedCharge = (a + b + c) / 3600;
            remainingCharge = totalCharge - consumedCharge;

            //Calcolo il remaining battery lifetime come indicato nella email di Javier di lunedì 11/05/2020 17:21
            //Calcolo il tempo trascorso dalla installazione del dispositivo (da DTI)
            //In realtà questo non è corretto perchè dovrei calcolare il tempo trascorso dall'ultimo cambio di batteria.
            DateTime now = DateTime.Now;

            //Se ho una DTI nel futuro esco
            if (dti > now)
                return;

            double elapsedTime = (now - dti).TotalHours;
            double remainingTime = remainingCharge * elapsedTime / consumedCharge;

            //BatteryCharge2 ==> BATC: Batteria Correttore
            //BatteryCharge3 ==> BATD: Batteria DataLogger
            //BatteryCharge4 ==> BATM: Batteria Modem
            //Questa è la batteria dell'HUB. Quindi popolo BatteryCharge4 che finisce nella batteria del modem.
            sr.MeterInfo.BatteryModem = remainingTime;

            string logString = $"Id {sr.IDTLT} - Battery remaining lifetime calculation completed. Remaining battery time is {remainingTime} hours.";
            if (remainingTime > 8760)
                logString = logString + $" That is {remainingTime / 8760} years.";
            LoggerManager.Debug(logString);
        }
    }

    public class CtzRecordInfo
    {
        public byte registryType = 0xFF;
        public byte OFG = 0xFF;

        private byte privRecordType = 0xFF;
        public byte RecordType
        {
            get { return privRecordType; }
        }

        //1 means litres, 2 means m3 NO!!! è il contrario
        //Nella sua email del lunedì 30/09/2019 08:42 Javier converma che "1 means m3 and 2 means liters".
        private byte privUnit = 0;
        public byte Unit
        {
            get { return privUnit; }
        }

        public DateTime timeStamp = DateTime.MinValue;
        public byte firmware = 0xFF;
        public byte version = 0xFF;
        public double value = double.MinValue;
        public byte batteryPercentage = 0xFF;
        public double batteryCharge = 999999;


        private SerialNumberType serNumType = SerialNumberType.Unknown;

        public SerialNumberType SerNumType
        {
            set
            {
                if (serNumType != SerialNumberType.Unknown)
                    throw new ArgumentException($"Record serial number type already set to {serNumType}");

                if (value != SerialNumberType.Unknown)
                    serNumType = value;
            }

            get { return serNumType; }
        }

        private string serialNumber = string.Empty;
        public string SerialNumber
        {
            set
            {
                if (!string.IsNullOrEmpty(serialNumber))
                    throw new ArgumentException($"Record serial number already set to {serialNumber}");

                string trimmed = value.TrimEnd('\x0');
                if (!string.IsNullOrEmpty(trimmed))
                    serialNumber = trimmed;
            }

            get { return serialNumber; }
        }

        private string longSerialNumber = string.Empty;
        public string LongSerialNumber
        {
            set
            {
                if (!string.IsNullOrEmpty(longSerialNumber))
                    throw new ArgumentException($"Record serial number already set to {longSerialNumber}");

                string trimmed = value.TrimEnd('\x0');
                if (!string.IsNullOrEmpty(trimmed))
                    longSerialNumber = trimmed;
            }

            get { return longSerialNumber; }
        }

        public string Idtlt
        {
            get
            {
                if (serNumType == SerialNumberType.ShortSerial)
                    return serialNumber;

                if (serNumType == SerialNumberType.LongSerial)
                    return longSerialNumber;

                throw new FormatException($"Serial number type not set yet");
            }
        }



        //Dedicati al record giornaliero
        public double hourlyRecordTotalizerValue = double.MinValue;
        public double[] hourlyRecordSamples = null;
        public byte tracePeriod = 0; // se vale 04 sono trace orarie
        public int expValue = int.MinValue;
        //Sulla documentazione c'è scritto che è "Minute of initial date for hour registers" quindi 
        //sembrerebbe l'istante di inizio registrazione del campione più vecchio.
        //In realtà secondo le email di Javier di mercoledì 15/07/2020 11:36 e mercoledì 15/07/2020 12:11
        //è l'esatto opposto, ossia è l'istante di fine registrazione del campione piu recente.
        public DateTime lastSampleClosureTimeStamp = DateTime.MinValue;

        public List<MeterDiag> recordDiag = null;

        public void UpdateRecordDiag(List<MeterDiag> newDiag)
        {
            if ((newDiag != null) && (newDiag.Count > 0))
            {
                if (recordDiag == null)
                    recordDiag = newDiag;
                else
                    recordDiag = recordDiag.Union(newDiag).ToList();
            }
        }

        public bool TrySetRecordType(byte rectype)
        {
            if (IsAValidRecordType(rectype))
            {
                privRecordType = rectype;
                return true;
            }
            else
            {
                LoggerManager.Warn($"Invalid value 0x{rectype:X2} for record type");
                return false;
            }
        }

        public bool TrySetUnit(byte unit)
        {
            //1 means litres, 2 means m3 NO!!! è il contrario
            //Nella sua email del lunedì 30/09/2019 08:42 Javier converma che "1 means m3 and 2 means liters".
            if ((unit != 1) && (unit != 2))
            {
                LoggerManager.Warn($"Invalid value {unit} for 'unit' field");
                return false;
            }
            privUnit = unit;
            return true;
        }

        private bool IsAValidRecordType(byte rectype)
        {
            byte high = (byte)(rectype >> 4);
            byte low = (byte)(rectype & 0x0F);

            //I record di tipo 0, 1, e 2 possono essere presenti con protocollo di tipo 0 e di tipo 8
            if ((low < 3) && ((high == 0) || (high == 8)))
                return true;

            //Il record di tipo 3 è presente solo nel protocollo di tipo 8, ma la parte alta del byte
            //indica il tipo di protocollo ed il numero di giorni contenuti nel record, quindi il valore
            //di high parte da 9 perchè il record contiene almeno un giorno
            if ((low == 3) && (high > 8))
                return true;

            //Il record di tipo 4 è presente, solo nel protocollo di tipo 8. Per quanto ne so, la parte
            //alta del byte non contiene altre informazioni, quindi sarà sempre esattamente uguale a 8
            if ((low == 4) && (high == 8))
                return true;

            return false;
        }

        //Il metodo crea una strategyResultLite completa della lettura contenuta nel record.
        public IStrategyResultLite CreateStrategyResultLite()
        {
            IStrategyResultLite tmpSrLite;
            try
            {
                tmpSrLite = SacApplication.Current.CreateStrategyResultLite();
                UpdateStrategyResultLite(tmpSrLite, CtzDeviceType.Hub);
            }
            catch (Exception)
            {
                return null;
            }
            return tmpSrLite;
        }

        public void UpdateStrategyResultLite(IStrategyResultLite srLite, CtzDeviceType deviceType)
        {
            DateTime lastReadingTimeStamp = DateTime.MinValue;
            DateTime lastTraceTimeStamp = DateTime.MinValue;
            DateTime lastDataTimeStamp = DateTime.MinValue;

            if ((srLite.Readings != null) && (srLite.Readings.Count > 0))
                lastReadingTimeStamp = srLite.Readings.Max(r => r.Timestamp);

            if ((srLite.Trace != null) && (srLite.Trace.Count > 0))
                lastTraceTimeStamp = srLite.Trace.Max(mt => mt.ReferenceDate);

            lastDataTimeStamp = lastReadingTimeStamp > lastTraceTimeStamp ? lastReadingTimeStamp : lastTraceTimeStamp;

            //Se è un record giornaliero estraggo una meterTrace e una meterReading, altrimenti solo una meterReading.
            if ((RecordType & 0x0F) == 0x03)
            {
                AddMeterTraces(srLite);
            }
            AddMeterReading(srLite);

            //Qui devo fare il merge anche della diagnostica e del livello batteria e versione firmware.
            //In realtà non faccio il merge ma prendo quello più recente. Per stabilire se il record che sto processando
            //è il più recente confronto il timestamp del record che sto processando con i timestamps di tutte le
            //MeterReadings o MeterTrace già associate a questa StrategyResultLite
            if (timeStamp > lastDataTimeStamp)
            {
                //if (batteryPercentage != 0xFF)
                //{
                //    LoggerManager.Debug($"Battery percentage for meter {serialNumber} is {batteryPercentage}");
                //}

                //BatteryCharge2 ==> BATC: Batteria Correttore
                //BatteryCharge3 ==> BATD: Batteria DataLogger
                //BatteryCharge4 ==> BATM: Batteria Modem
                //Questa è la batteria del meter. Quindi popolo BatteryCharge3 che finisce nella batteria del datalogger.
                //In caso di meter integrato non devo preoccuparmi perchè la batteria della parte hub viene messa in 
                //BatteryCharge4 che finisce nela batteria del modem
                srLite.MeterInfo.BatteryDataLogger = batteryCharge;


                //Versione firmware
                if (deviceType == CtzDeviceType.Hub)
                {
                    //Se sono in un meter normale devo mettere solo la versione firmware del meter.
                    //Voglio mettere la versione firmware contenuta nell'ultimo record del meter quindi
                    //sovrascrivo la versione firmware ogni volta.
                    srLite.MeterInfo.VF = firmware.ToString() + "." + version.ToString();
                }
                else if ((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter))
                {
                    //Se invece sono in un meter integrato metto la versione dirmware della parte hub poi "/" e poi
                    //la versione firmware della parte meter. Anche in questo caso voglio che alla fine risulti la 
                    //VF contenuta nell'ultimo record quindi sovrascrivo ogni volta.
                    //Qui posso fare tranquillamente il cast da StrategyResultLite a IStrategyResult perchè nel caso di meter
                    //integrato chiamo il metodo updateStrategyResultLite passandogli la IStrategyResult del meter integrato e 
                    //non la StrategyResultLite del meter normale.
                    srLite.MeterInfo.VF = ((CtzExtraInfo)((IStrategyResult)srLite).InternalInfo).HubVFInNBMeter + "/" + firmware.ToString() + "." + version.ToString();
                }

                //Diagnostica
                if (deviceType == CtzDeviceType.Hub)
                {
                    //Se sono in un meter normale, hub e meter sono separati quindi il device che sta dialogando col SAC è di tipo HUB
                    //Se sono in un meter normale nella StratgyResultLight ci potrebbe essere la diagnostica estratta dai
                    //precedenti record, visto che voglio la diagnostica più recente sovrascrivo la diagnostica del precedente
                    //record con la diagnostica del record attuale.
                    if (recordDiag != null)
                        srLite.DiagnosticInformation = recordDiag;
                }
                else if ((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter))
                {
                    //Se invece sono in un meter integrato nella IStrategyResult ci potrebbe essere anche la diagnostica 
                    //della parte hub, perciò non posso sovrascrivere la diagnostica con quella del record attuale.
                    //Vorrei fare l'unione della diagnostica dell'hub con quella dell'ultimo record, ma se qui faccessi,
                    //l'unione della diagnostica della strategia con quella del record allora non potrei escludere tutti 
                    //i record precedenti. E allora come posso fare?
                    //Mi salvo nella internal info la diagnostica della parte Hub e la uso per fare il merge della diagnostica
                    //della parte hub con quella dell'ultimo record. Uso poi questa diagnostica mergiata per sovrascrivere la
                    //diagnostica in StrategyResult.
                    //Qui posso fare tranquillamente il cast da StrategyResultLite a IStrategyResult perchè nel caso di meter
                    //integrato chiamo il metodo updateStrategyResultLite passandogli la IStrategyResult del meter integrato e 
                    //non la StrategyResultLite del meter normale.

                    //Qui facevo direttamente la Union tra srLite.DiagnosticInformation e recordDiag, ma se recorDiag era null
                    //la Union dava eccezione.
                    srLite.DiagnosticInformation = ((CtzExtraInfo)((IStrategyResult)srLite).InternalInfo).HubDiagInNBMeter;
                    if (recordDiag != null)
                        srLite.DiagnosticInformation = srLite.DiagnosticInformation.Union(recordDiag).ToList();
                }
            }
        }

        private void AddMeterTraces(IStrategyResultLite srLite)
        {
            //I campioni orari presenti nel recordInfo derivano dalla estrazionedi un record di tipo 0xN3.
            //Dove N è il numero di giorni i cui campioni sono contenuti nel record.
            //Ricorda: il bit 7 è alto perchè il protocollo è CzBus2.0

            //Gestisco tutti i tipi di record orario
            AddDataFromRecordTypeN3(srLite);
        }


        private void AddDataFromRecordTypeN3(IStrategyResultLite srLite)
        {
            //Se durante l'estrazione c'è stato un errore hourlyRecordSamples potrebbe essere null.
            if ((hourlyRecordSamples == null) || (hourlyRecordSamples.Length == 0))
            {
                LoggerManager.Warn("Missing samples. Don't store record");
                return;
            }

            int meterTraceLen = 24;
            //Istante di fine registrazione del primo (più vecchio) campione della meterTrace 
            int firstSampleClosureHour = (OFG == 0xFF) ? 1 : OFG + 1;
            if (firstSampleClosureHour == 24)
                firstSampleClosureHour = 0;

            bool isWithinTwoMinutes = (lastSampleClosureTimeStamp.Minute >= 58) || (lastSampleClosureTimeStamp.Minute < 2);// da 58:00 a 01:59

            //Ammetto una meterTrace se il suo timestamp è a meno di due minuti da un'ora esatta. 
            //N.B. La condizione (lastSampleClosureTimeStamp.Minute < 2) include il caso di ora esatta: minuti 0 e secondi 0
            if (isWithinTwoMinutes)
            {
                //Istante di chiusura del campione più recente arrivato dal meter.
                //La data nel pachetto è ammissibile. Adesso la rendo precisa per fare meglio i conti.
                DateTime lastSampleClosureTimeStampRounded = lastSampleClosureTimeStamp.Date.AddHours(lastSampleClosureTimeStamp.Hour);
                if (lastSampleClosureTimeStamp.Minute >= 58)
                {
                    lastSampleClosureTimeStampRounded = lastSampleClosureTimeStampRounded.AddHours(1);
                }


                //Trovo la posizione, all'interno della MeterTrace, del campione più recente arrivato dal meter.
                int indexInMT = lastSampleClosureTimeStampRounded.Hour - firstSampleClosureHour;
                if (indexInMT < 0)
                {
                    indexInMT = indexInMT + 24;
                }

                DateTime sampleClosureTime = lastSampleClosureTimeStampRounded;
                DateTime firstSampleClosureTime;

                MeterTrace mt = null;
                //A partire dalla posizione, all'interno della MeterTrace, del campione più recente arrivato dal meter
                //Inizio a popolare la meterTrace con gli altri campioni ricevuti dal meter.
                //Considerando che nell'elenco dei campioni arrivati dal meter il campione più recente è il primo
                //(ossia quello di indice più basso), mentre nella MeterTrace il campione più recente deve essere 
                //quello inserito per ultimo (ossia quello con indice più alto), quando popolo la MeterTrace con i 
                //campioni ricevuti dal meter devo fare in modo che mentre l'indice dei campioni ricevuti dal meter
                //aumenta, l'indice dei campioni della MeterTrace diminuisce.
                //Quando arrivo a zero con l'indice dei campioni nella MeterTrace devo creare una nuova MeterTrace.
                for (int indexInSamples = 0; indexInSamples < hourlyRecordSamples.Length; indexInSamples++, indexInMT--, sampleClosureTime = sampleClosureTime.AddHours(-1))
                {
                    //Devo creare una MT all'inizio e poi una ogni "traceLen" campioni
                    if ((indexInSamples == 0) || (indexInMT == -1))
                    {
                        if (indexInMT == -1)
                        {
                            indexInMT = meterTraceLen - 1;
                        }

                        firstSampleClosureTime = sampleClosureTime.AddHours(-indexInMT);

                        //Se ho già creato una MeterTrace con la stessa data provo a completarla
                        //Ma poi potrò avere due MeterTraces uguali. Ne devo prendere una sola.
                        mt = srLite.Trace.FirstOrDefault(mtr => mtr.ReferenceDate == firstSampleClosureTime.Date);
                        if (mt == null)
                        {
                            mt = new MeterTrace();
                            //Data di riferimento e data di lettura
                            mt.ReferenceDate = firstSampleClosureTime.Date;//Rivedere
                            mt.SummerTime = mt.ReferenceDate.IsDaylightSavingTime(); //Anche questo: rivedere
                            mt.TraceReadingTime = DateTime.Now; //Su quale fuso?
                            mt.PhysicalQuantity = OutType.Qm_1h;
                            mt.Values = new double[meterTraceLen];
                            mt.Check = new ValidityCheck[meterTraceLen];
                            for (int i = 0; i < meterTraceLen; i++)
                            {
                                mt.Check[i] = ValidityCheck.Null;
                            }
                        }

                        if (hourlyRecordTotalizerValue != double.MinValue)
                        {
                            MeterReading mr = new MeterReading();
                            mr.Value = hourlyRecordTotalizerValue;
                            mr.Check = ValidityCheck.Ok;

                            OutType outType = OutType.Tot_Vm;

                            //Se l'orario combacia con OFG lo marco come un totalizzatore giornaliero
                            if ((lastSampleClosureTimeStampRounded.Hour == OFG) &&
                                (lastSampleClosureTimeStampRounded.Minute == 0) &&
                                (lastSampleClosureTimeStampRounded.Second == 0))
                                outType = OutType.Tot_Vm_g;

                            mr.PhysicalQuantity = outType;
                            mr.Timestamp = lastSampleClosureTimeStampRounded;

                            srLite.Readings.Add(mr);
                        }

                        //Devo mettere il forceWriting a true solo a quelle MeterTraces a cui mancano i campioni iniziali
                        //Quando creo una MeterTrace lo metto a true, se poi inserisco il primo campione allora lo rimetto a false.
                        mt.ForceWriting = true;

                        //Aggiungo la MeterTrace alla SR
                        srLite.Trace.Add(mt);
                    }

                    if (mt != null)
                    {
                        mt.Values[indexInMT] = hourlyRecordSamples[indexInSamples];
                        //Se il campione ha valore negativo lo dichiaro non valido.
                        //mt.Check[indexInMT] = ValidityCheck.Ok;
                        mt.Check[indexInMT] = hourlyRecordSamples[indexInSamples] >= 0 ? ValidityCheck.Ok : ValidityCheck.Invalid;

                        //Devo mettere il forceWriting a true solo a quelle MeterTraces a cui mancano i campioni iniziali
                        //Quando creo una MeterTrace lo metto a true, se poi inserisco il primo campione allora lo rimetto a false.
                        if (indexInMT == 0)
                            mt.ForceWriting = false;
                    }
                }
            }
            else
            {
                LoggerManager.Warn($"Invalid timestamp: {lastSampleClosureTimeStamp}. Don't store trace.");
            }
            srLite.Trace = srLite.Trace.Distinct(new MeterTraceComparer()).ToList();
        }

        private void AddMeterReading(IStrategyResultLite srLite)
        {
            MeterReading mr = CreateMeterReading();
            if (mr != null)
                srLite.Readings.Add(mr);
        }

        private MeterReading CreateMeterReading()
        {
            MeterReading mr = null;
            OutType outType = OutType.Tot_Vm;

            //Se l'orario combacia con OFG lo marco come un totalizzatore di fine giorno
            if ((timeStamp.Hour == OFG) && (timeStamp.Minute == 0) && (timeStamp.Second == 0))
                outType = OutType.Tot_Vm_g;

            if ((value != double.MinValue) && (timeStamp != DateTime.MinValue))
            {
                mr = new MeterReading();
                mr.Value = value;
                mr.Timestamp = timeStamp;
                mr.Check = ValidityCheck.Ok;
                mr.PhysicalQuantity = outType;
            }
            return mr;
        }

        public string GetIdentyStringForNBMeter()
        {
            return $"Meter-part Idtlt: {serialNumber} Meter-part BField: {longSerialNumber}";
        }

        public string GetIdentyStringForWiredMeter()
        {
            return $"Meter Idtlt: {serialNumber} Meter BField: {longSerialNumber}";
        }

        public enum SerialNumberType
        {
            Unknown = 0,
            LongSerial = 1,
            ShortSerial = 2
        }
    }


    //Per adesso il CtzRecordManager è l'unico record manager disponibile, ma in futuro ci potrebbero essere
    //Dei meter di costruttori diversi da Contazara agganciati a degli hub Contazara. In tal caso ci potranno 
    //essere diversi recordManager in grado di estrarre record di formato diverso.
    //Quando sarà potremmo creare un RecordManager base ed una serie di classi derivate. Probabilmente allora
    //sarà il caso di togliere di qui questa classe e metterela in un file a sè stante.
    public class CtzRecordManager
    {
        private readonly CtzRecordInfo recordInfo;

        private TimeZoneHelper baseTime;
        public CtzRecordManager(int ofg, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode, CtzRecordInfo recordInfo)
        {
            this.recordInfo = recordInfo;
            recordInfo.OFG = (byte)ofg;

            CreateBaseTimeZoneHelper(ofg, remoteZoneCode, deviceZoneCode);
        }

        public CtzRecordManager(int ofg, int tmz, CtzRecordInfo recordInfo) : this(ofg, (TimeZoneHelper.Zone)tmz, (TimeZoneHelper.Zone)tmz, recordInfo)
        {
        }

        private void CreateBaseTimeZoneHelper(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            baseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
        }

        public bool ExtractRecord(byte[] receivedPacket, ref int index)
        {
            byte recordType = (byte)(recordInfo.RecordType & 0x0F);
            //Solo se il meter è censito creo la strategyResultLite.

            bool retVal = true;
            if (recordType == 0x00)
            {
                //Non devo fare niente. Ho già estrato il record base per avere l'IDTLT 
            }
            else if (recordType == 0x01)
            {
                if (!ExtractExtendedRecord(receivedPacket, ref index, recordInfo))
                    retVal = false;
            }
            else if (recordType == 0x02)
            {
                if (!ExtractFullRecord(receivedPacket, ref index, recordInfo))
                    retVal = false;
            }
            else if (recordType == 0x03)
            {
                if (!ExtractHourRegistersRecord(receivedPacket, ref index, recordInfo))
                    retVal = false;
            }
            else if (recordType == 0x04)
            {
                //Record sconosciuto. Ho già estratto il totalizzatore. Ignoro il resto.
                index += 20;
            }
            else
            {
                LoggerManager.Debug($"Invalid value {recordInfo.RecordType}, for recordType.");
                retVal = false;
            }
            LoggerManager.Debug($"index: {index}, receivedPacket.Length: {receivedPacket.Length}");
            return retVal;
        }

        private bool ExtractExtendedRecord(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            //In una email di Javier Santacruz di Contazara del 31/05/2019 07:56 si dice che il campo esteso dei record
            //emessi con il protocollo CZ2000 (CzBus1.0) e CzBus2.0 sono uguali. Si riporta anche un file con il seguente esempio:
            /*
                Ext Field - CzBus 2.0 example
                00 00 00 00 00 00 00 00 18 10 00 00 61 1F 38 90 8A DA 30 00 E5 7D 10 00
                0000000000000000 181000 006 11F3890 8 ADA3000 E 57D1000

                Starts:	385			From:	181000
                Time no flow: 79820936 s	From:	11F3890
                Time leak flow:	120528 s	From:	ADA3000
                Time normal flow: 60328	s	From:	57D1000


                Ext Field - CZ2000 example  
                EB 8A 1A 00 00 00 00 06 67 60 60 00 2A 7D 53 D2 87 48 B1 00 A2 2B 1C 10 
                EB8A1A0000000006 676060 002 A7D53D2 8 748B100 A 22B1C10 

                Starts:	394870			From:	676060
                Time no flow: 379251664 s	From:	A7D53D2
                Time leak flow:	901688 s	From:	748B100
                Time normal flow: 14735632 s	From:	22B1C10
            */

            //Record di tipi Cz2000
            byte protocolType = (byte)(recordInfo.RecordType & 0x80);
            if ((protocolType == 0x00) || (protocolType == 0x80))
            {
                //00 00 00 00 00 00 00 00 18 10 00 00 E0 BD 38 90 8A DA 30 00 E5 7D 10 00   INFORMAZIONE ESTESA DEL CzBus2.0
                byte[] startsBytes = new byte[3];
                byte[] noFlowBytes = new byte[4];
                byte[] leakFlowBytes = new byte[4];
                byte[] normalFlowBytes = new byte[4];

                //posizionamento iniziale
                index += 8;
                int fieldLen = 3;
                Array.Copy(receivedPacket, index, startsBytes, 0, fieldLen);
                NibbleHelper.swapNibbles(startsBytes);
                uint starts = UintHelper.ByteArrToUInt(startsBytes, 0, (uint)fieldLen);
                index += fieldLen;
                index += 1;

                fieldLen = 4;
                Array.Copy(receivedPacket, index, noFlowBytes, 0, fieldLen);
                NibbleHelper.leftShift(noFlowBytes);
                NibbleHelper.swapNibbles(noFlowBytes);
                uint noFlow = UintHelper.ByteArrToUInt(noFlowBytes, 0, (uint)fieldLen);
                noFlow *= 8;
                index += fieldLen;

                Array.Copy(receivedPacket, index, leakFlowBytes, 0, fieldLen);
                NibbleHelper.leftShift(leakFlowBytes);
                NibbleHelper.swapNibbles(leakFlowBytes);
                uint leakFlow = UintHelper.ByteArrToUInt(leakFlowBytes, 0, (uint)fieldLen);
                leakFlow *= 8;
                index += fieldLen;

                Array.Copy(receivedPacket, index, normalFlowBytes, 0, fieldLen);
                NibbleHelper.leftShift(normalFlowBytes);
                NibbleHelper.swapNibbles(normalFlowBytes);
                uint normalFlow = UintHelper.ByteArrToUInt(normalFlowBytes, 0, (uint)fieldLen);
                normalFlow *= 8;
                index += fieldLen;

                string prototypeString = protocolType == 0x00 ? "CZ2000 (CzBus1.0)" : "CzBus2.0";
                LoggerManager.Debug($"[Extended record {prototypeString}] starts:{starts} noFlow:{noFlow}s, leakFlow:{leakFlow}s, normalFlow:{normalFlow}s");
            }
            else
            {
                LoggerManager.Warn("Invalid protocol type");
            }
            return true;
        }

        private bool ExtractFullRecord(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            byte protocolType = (byte)(recordInfo.RecordType & 0x80);
            string prototypeString = protocolType == 0x00 ? "CZ2000 (CzBus1.0)" : "CzBus2.0";

            if (protocolType == 0x00)
            {
                //Informazione completa del CZ2000
                index += 256;
            }
            else
            {

                byte pageLength;
                byte pageNum;
                //Nella email di Javier di lunedì 18/11/2019 12:34 Javier conferma che si deve 
                //verificare il valore del byte "Firmware" e non quello del byte "Version".
                //Nello stesso record troverò solo pagine relative allo stesso meter. 
                //Creo un unico PageManager per estrarre tutte le pagine del record.
                CtzPageManager pageManager = CtzPageManager.GetCtzPageManager(recordInfo.firmware);
                do
                {
                    pageLength = receivedPacket[index++];
                    pageNum = receivedPacket[index++];
                    pageManager.ExtractPage(receivedPacket, ref index, recordInfo, pageLength, pageNum);
                }
                while ((pageNum & 0x80) == 0);
            }
            LoggerManager.Debug($"[Full record {prototypeString}]");
            return true;
        }

        //Estrae i record di tipo 0xN3 dove N è il numero di giorni.
        //Attenzione: nella email di Javier di lunedì 14/10/2019 08:53 si dice che per tutti i record del protocollo
        //CzBus2.0 il bit più significativo è alto. Pertanto il record che contiene i campioni di un giorno non è lo 0x13
        //ma è lo 0x93. Dobbiamo tenerlo presente quando si estrae il numero di giorni dal tipo di record.
        private bool ExtractHourRegistersRecord(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo)
        {
            if (!ExtractTimeStampForHourlyRecord(receivedPacket, ref index, out DateTime startTraceDt))
                return false;

            LoggerManager.Debug($"First Record Timestamp: {startTraceDt}");
            recordInfo.lastSampleClosureTimeStamp = startTraceDt;

            //IndexRegIH 6 BYTE Total volume corresponding to the last hour register
            int fieldLen = 6;
            byte[] baVal = new byte[fieldLen];
            Array.Copy(receivedPacket, index, baVal, 0, fieldLen);
            long? mantissa = BcdHelper.BcdLongUnpack(baVal, true);
            if (!mantissa.HasValue)
            {
                LoggerManager.Warn($"Error in deconding index from bytes {StringByteHelper.ByteArrayToString(baVal)}");
                return false;
            }
            index += 6;

            //NRepRegIH 1 BYTE Number of cycles of base period(01h)
            index++;

            //PeriodRegIH 1 BYTE Base period(04h - hour)
            recordInfo.tracePeriod = receivedPacket[index++];

            //ResolRegIH 1 BYTE Volume resolution, as power of 10 from display unit.
            //Ho chiesto spiegazione a Javier, e lui nella email di lunedì 30/09/2019 08:42 mi ha detto che: 
            //1) Nel BAS viene espressa l'unità di misura base del meter
            //2) I campioni orari vengono espressi in una unità di misura maggiore o uguale a quella base del meter. 
            //3) ResolRegIH contiene l'esponente (positivo) per calcolare l'unità di misura dei campioni sulla 
            //   base della unità di misura base del meter.
            //Ad esempio: 
            //First byte of BAS: 0x35 >> "meter unit" is centilitres.
            //ResolRegIH: 0x02 >> that means that hourly registers unit is 10 ^ 2 * "meter unit"
            //As a result, hourly registers unit is litters.
            //Io devo riportare tutto a metri cubi, quando ho letto il BAS ho già calcolato l'esponente per riportare
            //il totalizzatore a metri cubi, quindi per riportare anche i campioni orari in metri cubi devo aggiungere 
            //il valore contenuto in ResolRegIH all'esponente che avevo calcolato al momento della lettura del bas
            //Esempio:
            //First byte of BAS: 0x35 >> "meter unit" is centilitres. Perciò l'esponente per riportare il a m3 è -5.
            //ResolRegIH: 0x02 >> that means that hourly registers unit is 10 ^ 2 * "meter unit", perciò l'esponente per 
            //riportare i campioni a m3 è -5 + 2 = -3

            //Attenzione: nelle email di Javier di lunedì 02/03/2020 14:29 e di martedì 03/03/2020 07:28 si dice che 
            //in realtà il vero valore della correzione dell'esponente non è riportato su tutto il campo ResolRegIH, ma 
            //è codificato solo sui primi due bits meno significatici di ResolRegIH. 
            //I possibili valori sono 0, 1, 2, 3 ed il valore tipico è 2.
            //In un meter di test ho trovato ResolRegIH == 4. Javier ha detto che era un errore di configurazione del meter.
            //Per evitare altri errori di questo tipo prendo in considerazione soli i due bit meno significativi di ResolRegIH.

            byte resolRegIHbyte = receivedPacket[index++];
            int resolRegIH = resolRegIHbyte & 0x03;
            if (resolRegIHbyte != resolRegIH)
                LoggerManager.Warn($"Value of field \"ResolRegIH\": {resolRegIHbyte}. Extracting resolution value: {resolRegIH}.");

            int sampleExpValue = recordInfo.expValue + resolRegIH;

            //Attenzione: nella email di Javier di lunedì 14/10/2019 08:53 si dice che la correzione dell'esponente
            //contenuta nel campo ResolRegIH vale solo per i campioni e non per l'indice. L'indice relativo al primo
            //campione deve essere calcolato con lo stesso esponente riportato nel BAS. 
            ContazNBIoTDataManager.ComposeExpValue(mantissa.Value, recordInfo.expValue, out recordInfo.hourlyRecordTotalizerValue);

            //Attenzione: nella email di Javier di lunedì 14/10/2019 08:53 si dice che per tutti i record del protocollo
            //CzBus2.0 il bit più significativo è alto. Per estrarre il numero di giorni abbasso il bit più significativo
            //mettendo il byte ricevuto in end con 0x7F
            int numbOfSamples = ((byte)(recordInfo.RecordType & 0x7F) >> 4) * 24;
            recordInfo.hourlyRecordSamples = new double[numbOfSamples];
            for (int i = 0; i < numbOfSamples; i++)
            {
                double value = double.MinValue;
                //Prima i campioni orari erano decodificati come interi unsigned su due bytes, ma a seguito della estrazione
                //di alcuni campioni orari con valore 65535 abbiamo chiesto a Contazara quale fosse il significato del valore
                //0xFFFF e Contazara ha risposto che, al contrario di quanto pensavamo, i campioni orari sono codificati
                //come interi CON segno. Vedi email di Javier di giovedì 16/07/2020 12:51 e di martedì 21/07/2020 14:50
                short sampleMantissa = BitConverter.ToInt16(receivedPacket, index);
                if (ContazNBIoTDataManager.ComposeExpValue(sampleMantissa, sampleExpValue, out value))
                {
                    recordInfo.hourlyRecordSamples[i] = value;
                    LoggerManager.Debug($"Extracting hourly sample [{i}]: {recordInfo.hourlyRecordSamples[i]}");
                }
                index += 2;
            }
            return true;
        }

        #region estrazioni
        private bool ExtractTimeStampForHourlyRecord(byte[] receivedPacket, ref int index, out DateTime dt)
        {
            dt = DateTime.MinValue;
            try
            {
                int seconds = 0;
                int minutes = BcdHelper.BCDtoINT(receivedPacket[index++]);
                int hour = BcdHelper.BCDtoINT(receivedPacket[index++]);
                int dayOfWeek = BcdHelper.BCDtoINT(receivedPacket[index++]);
                int day = BcdHelper.BCDtoINT(receivedPacket[index++]);
                int month = BcdHelper.BCDtoINT(receivedPacket[index++]);
                int year = BcdHelper.BCDtoINT(receivedPacket[index++]);

                dt = new DateTime(year + 2000, month, day, hour, minutes, seconds);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error extracting Timestamp {e.Message}");
                return false;
            }
            return true;
        }

        #endregion estrazioni

    }

    public class CtzPageManager
    {
        protected byte[] ExpectedPagesLength;
        public static CtzPageManager GetCtzPageManager(byte firmware)
        {
            switch (firmware)
            {
                case 3:
                    return new CtzPageManagerV3();

                case 4:
                    return new CtzPageManagerV4();

                case 5:
                    return new CtzPageManagerV5();
            }
            return new CtzPageManager();
        }

        public virtual bool ExtractPage0(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo, byte pageLength)
        {
            return ExtractPageDefault(receivedPacket, ref index, recordInfo, pageLength);
        }

        //public virtual bool ExtractPage1(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo, byte pageLength)
        //{
        //    return ExtractPageDefault(receivedPacket, ref index, recordInfo, pageLength);
        //}

        public virtual bool ExtractPage1(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo, byte pageLength)
        {
            if (pageLength != ExpectedPagesLength[1])
            {
                LoggerManager.Warn($"Unexpected page length: effective length {pageLength}, expected length: {ExpectedPagesLength[1]}");
                index = index + pageLength - 1;
                return false;
            }

            byte alarmStatus = receivedPacket[index + pageLength - 2];
            ExtractDiag(alarmStatus, recordInfo);
            index = index + pageLength - 1;
            return true;
        }

        public virtual bool ExtractPage2(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo, byte pageLength)
        {
            return ExtractPageDefault(receivedPacket, ref index, recordInfo, pageLength);
        }

        public virtual bool ExtractPage3(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo, byte pageLength)
        {
            return ExtractPageDefault(receivedPacket, ref index, recordInfo, pageLength);
        }

        public bool ExtractPageDefault(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo, byte pageLength)
        {
            index = index + pageLength - 1;
            return true;
        }

        public bool ExtractPage(byte[] receivedPacket, ref int index, CtzRecordInfo recordInfo, byte pageLength, byte pageNum)
        {
            //Il bit più alto del pageNum indica che si sta processando l'ultima pagina.
            //Devo abbassarlo per ottenere il vero pageNum
            byte realPageNum = (byte)(pageNum & 0x7F);
            switch (realPageNum)
            {
                case 0:
                    return ExtractPage0(receivedPacket, ref index, recordInfo, pageLength);

                case 1:
                    return ExtractPage1(receivedPacket, ref index, recordInfo, pageLength);

                case 2:
                    return ExtractPage2(receivedPacket, ref index, recordInfo, pageLength);

                case 3:
                    return ExtractPage3(receivedPacket, ref index, recordInfo, pageLength);

                default:
                    return ExtractPageDefault(receivedPacket, ref index, recordInfo, pageLength);
            }
        }

        protected void ExtractDiag(byte diag, CtzRecordInfo recordInfo)
        {
            List<MeterDiag> recordDiag = new List<MeterDiag>();

            if ((diag & 0x01) > 0)
                recordDiag.Add(MeterDiag.HighConsumption);

            if ((diag & 0x02) > 0)
                recordDiag.Add(MeterDiag.LowConsumption);

            if ((diag & 0x04) > 0)
                recordDiag.Add(MeterDiag.NightTimeVolume);

            if ((diag & 0x08) > 0)
                recordDiag.Add(MeterDiag.Portata_contatore_fuori_limite);

            recordInfo.UpdateRecordDiag(recordDiag);
        }
    }

    public class CtzPageManagerV3 : CtzPageManager
    {
        public CtzPageManagerV3()
        {
            ExpectedPagesLength = new byte[] { 105, 101, 101, 98 };
        }
    }

    public class CtzPageManagerV4 : CtzPageManager
    {
        public CtzPageManagerV4()
        {
            ExpectedPagesLength = new byte[] { 105, 104, 104 };
        }
    }

    public class CtzPageManagerV5 : CtzPageManagerV4
    {
        public CtzPageManagerV5()
        {
            ExpectedPagesLength = new byte[] { 105, 101, 101, 98 };
        }
    }
}
