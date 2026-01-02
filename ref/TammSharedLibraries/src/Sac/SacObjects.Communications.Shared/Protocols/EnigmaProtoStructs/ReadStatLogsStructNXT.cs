//#define NXT_STAT_MISSION_DUMP

using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class ReadStatLogsStructNxt : EnigmaStructure
    {
        //Parametri per la scrittura
        byte LogChannel;
        public byte RequestMode;
        public uint requestStartDate;
        public uint requestEndDate;
        public byte ProgressiveNumber;
        public ushort SectorNumber;

        //Parametri per la lettura
        //string SerialNumber;
        //public byte RequestMode;
        //public uint requestStartDate;
        //public uint requestEndDate;
        //public byte ProgressiveNumber;
        //public ushort SectorNumber;

        public List<StatLogNXT> Logs = new List<StatLogNXT>();


        public ReadStatLogsStructNxt(EnigmaStructID dkStruct, EnigmaDeviceType devType) : base(dkStruct, devType)
        {
            // Channel da 1 a 12
            LogChannel = (byte)((byte)dkStruct - (byte)EnigmaStructID.ReadingsLogStatChannel1 + 1);
            RequestMode = 0;  // Richiesta solo per data
            ProgressiveNumber = 0;
            SectorNumber = 0;
        }

        public override void ReadFrom(Stream src)
        {
            Logs = new List<StatLogNXT>(); //Ad ogni lettura svuoto la lista per evitare di estrarre due volte le stesse strutture StatLogNXT
            LogChannel = (byte)(structureID - (byte)EnigmaStructID.ReadingsLogStatChannel1 + 1);
            StatLogNXT logc = new StatLogNXT(src, LogChannel);
            Logs.Add(logc);
            //return false;
        }

        public override void WriteTo(Stream dst)
        {
            dst.WriteByte(RequestMode);
            dst.WriteUInt(requestStartDate, Endianess.Big); //Era WriteBEUInt
            dst.WriteUInt(requestEndDate, Endianess.Big); //Era WriteBEUInt
            dst.WriteByte(ProgressiveNumber);
            dst.WriteUShort(SectorNumber, Endianess.Big); //Era WriteBEUShort
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
        }


        public override bool ExtractData(IStrategyResult sr)
        {
            foreach (StatLogNXT log in Logs)
            {
                log.ExtractData(sr);
            }
            return true;
        }

        public class StatLogNXT
        {
            string SerialNumber;
            public byte RequestMode;
            public uint requestStartDate;
            public uint requestEndDate;
            public byte ProgressiveNumber;
            public ushort SectorNumber;

            public const int NUMB_OF_PAGES_STAT_LOG = 40;
            public const int PAGE_LENGTH_STAT_LOG = 25;

            StatRecordNXT[] records = new StatRecordNXT[NUMB_OF_PAGES_STAT_LOG];
            TimeZoneHelper timeZoneHelper;
            private byte LogChannel = 0;

            public StatLogNXT(Stream src, byte logChannel)
            {
                LogChannel = logChannel;

                //Leggo il serial number 
                SerialNumber = src.ReadString(8);

                //Leggo il RequestMode
                int temp = src.ReadByte();
                if (temp == -1)
                    throw new EndOfStreamException();
                RequestMode = (byte)temp;

                //Leggo il date time di attivazione della missione
                requestStartDate = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

                //Leggo il date time di fine missione
                requestEndDate = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

                //Leggo il ProgressiveNumber
                temp = src.ReadByte();
                if (temp == -1)
                    throw new EndOfStreamException();
                ProgressiveNumber = (byte)temp;

                //Leggo il tempo di SectorNumber
                SectorNumber = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

#if NXT_STAT_MISSION_DUMP
                //Blocco di debug per scrittura su file
                DateTime dtNow = DateTime.Now;
                string pathString = string.Format("C://Campagne/LogRecords_NXT_Stat_{0}_Chan{1}.txt", dtNow.ToString("yyyyMMdd_HHmmss"), logChannel);
                string pageString;
                byte[] pageBa;
                byte missionID = 0;
                uint seconds;
                string line;
                DateTime? timeStamp;
                FileStream fs = new FileStream(pathString, FileMode.Create);
                //Blocco di debug per scrittura su file
                bool firstTime = true;
#endif

                for (int i = 0; i < NUMB_OF_PAGES_STAT_LOG; i++)
                {
                    records[i] = new StatRecordNXT();
                    records[i].recordBuffer = src.ReadBytes(PAGE_LENGTH_STAT_LOG);
                    records[i].RecordExtract();

#if NXT_STAT_MISSION_DUMP
                    //Blocco di debug per scrittura su file
                    if (firstTime)
                    {
                        line = string.Format("channelSampleTime: {0}  numbOfSamples: {1} recordTime: {2}", records[i].channelSampleTime, records[i].numbOfSamples, records[i].recordTime) + System.Environment.NewLine;
                        pageBa = Encoding.ASCII.GetBytes(line);
                        fs.Write(pageBa, 0, pageBa.Length);
                        firstTime = false;
                        missionID = records[i].missionID;
                    }

                    seconds = records[i].sampleTimeStamp;
                    timeStamp = EnigmaHelper.convertSecondsToDateTime(seconds, EnigmaDeviceType.NXT);
                    pageString = EnigmaHelper.ByteArrayToString(records[i].recordBuffer);// + System.Environment.NewLine;
                    line = pageString + "    " + string.Format("Missione: {0} -- timeStamp: {1}", missionID, timeStamp.HasValue ? timeStamp.Value.ToString("yyyy-MM-dd HH:mm:ss") : "xxxx-xx-xx xx:xx:xx") + System.Environment.NewLine;
                    pageBa = Encoding.ASCII.GetBytes(line);
                    fs.Write(pageBa, 0, pageBa.Length);
                    //Blocco di debug per scrittura su file
#endif
                }
#if NXT_STAT_MISSION_DUMP
                //Blocco di debug per scrittura su file
                fs.Close();
                //Blocco di debug per scrittura su file
#endif
            }


            public bool ExtractData(IStrategyResult sr)
            {
                if (timeZoneHelper == null)
                {
                    //Se serve, con gli stessi parametri posso creare un EnigmaDataManager!!!
                    timeZoneHelper = new TimeZoneHelper(((EnigmaExtraInfo)sr.InternalInfo).OfgSpan, (TimeZoneHelper.Zone)(((EnigmaExtraInfo)sr.InternalInfo).RemoteZoneByte), (TimeZoneHelper.Zone)(((EnigmaExtraInfo)sr.InternalInfo).DeviceZoneByte));
                }

                DateTime missionStart;
                //DateTime missionEnd;
                double logSamplingTime;

                //Dalla configurazione delle missioni recupero la durata del campione statistico.
                GetConfigData(sr, out logSamplingTime);

                //In configurazione le date non sono popolate. Leggo le date che arrivano dalla trama.
                //Attenzione: Quello che arriva dalla trama è in ZipTime
                missionStart = EnigmaProtocol.ConvertSecondsToDateTime(requestStartDate, EnigmaDeviceType.NXT).Value;
                //missionEnd = EnigmaHelper.convertSecondsToDateTime(requestEndDate, EnigmaDeviceType.NXT).Value;

                //Devo aggiungere una sola CTC per missione.
                // * Ad un primo esame si potrebbe pensare che è sufficiente fare la ricerca in base al guid della CTC ma non è così. Infatti se arrivassero i dati
                //relativi ad un'altra missione su un canale diverso continuerei ad agganciarli alla CTC corrente invece devo interrompere la CTC corrente ed 
                //iniziarne una nuova. Per questo è necessario fare la ricerca almeno sulla base del guid e del canale.
                // * Mi pare che non sia necessario fare la ricerca per la data di inizio missione: infatti, anche se a causa della discontinuità nei log, posso avere
                //due missioni diverse per lo stesso canale, queste verrebbero distinte perchè hanno guid differenti.
                // * Credo che anche l'IDTLT non sia necessario perchè tutte le CTC della strategyResult hanno lo stesso IDTLT.
                CTC currCtc = sr.CTCList.FindLast(ctc => (ctc.TYPC == OutType.Canale1 + LogChannel - 1) && (ctc.Tkt == ((EnigmaExtraInfo)sr.InternalInfo).CurrCtcId));
                if (currCtc == null)
                {
                    //Qui in realtà conosco anche la data di fine missione e potrei mettere direttamente la DTFC prendendola dal pacchetto.
                    //Per omogeneità con tutto il resto uso la data di campionamento dell'ultimo campione della missione
                    currCtc = AddNewCtc(missionStart, /*missionEnd,*/ missionStart, logSamplingTime, sr);
                    ((EnigmaExtraInfo)sr.InternalInfo).AddEntry(currCtc.Tkt, 0);
                    ((EnigmaExtraInfo)sr.InternalInfo).CurrCtcId = currCtc.Tkt;
                }

                int i = 0;
                double lastSampleTimeStampDouble = 0;
                while (i < NUMB_OF_PAGES_STAT_LOG)
                {
                    if (!records[i].IsAValidRecord())
                    {
                        i++;
                        continue;
                    }

                    uint firstSampleSeconds = records[i].sampleTimeStamp;
                    double firstSampleSecondsDouble = firstSampleSeconds;

                    //Se non sono alla prima pagina, e se il timestamp del primo campione della nuova pagina 
                    //è diverso dal timestamp dell'ultimo campione della vecchia pagina più il tempo di campionamento
                    //allora interrompo la CTC e ne creo una nuova: uguale alla precedente ma con un diversi istante 
                    //di inizio campionamento (DTIC)

                    lastSampleTimeStampDouble = ((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt);
                    if ((lastSampleTimeStampDouble != 0) && (firstSampleSecondsDouble != lastSampleTimeStampDouble + (currCtc.PERC / 10)))
                    {
                        //Chiudo la vecchia CTC e ne apro una nuova
                        DateTime? firstSampleDT = EnigmaProtocol.ConvertSecondsToDateTime(firstSampleSecondsDouble, EnigmaDeviceType.NXT);
                        //DateTime oldCTCMissionStart = currCtc.DTSC;

                        //Questi due controlli in realtà sono superflui.
                        if (!firstSampleDT.HasValue)
                            throw new Exception($"Invalid sample timestamp {firstSampleSecondsDouble} for first sample of page");

                        //Visto che c'è un disallineamento nella sequenza dei campioni creo una nuova CTC
                        currCtc = AddNewCtc(missionStart, firstSampleDT.Value, logSamplingTime, sr);
                        ((EnigmaExtraInfo)sr.InternalInfo).AddEntry(currCtc.Tkt, 0);
                        ((EnigmaExtraInfo)sr.InternalInfo).CurrCtcId = currCtc.Tkt;
                    }


                    double tmpLastSampleSeconds;
                    ExtractPage(records[i], currCtc, firstSampleSecondsDouble, out tmpLastSampleSeconds);
                    ((EnigmaExtraInfo)sr.InternalInfo).UpdateLastSampleSeconds(currCtc.Tkt, tmpLastSampleSeconds);
                    i++;
                }

                return true;
            }

            private CTC AddNewCtc(DateTime missionStart, DateTime samplingStart, double samplingTime, IStrategyResult sr)
            {
                CTC currCtc = new CTC
                {
                    IDTLT = SerialNumber,
                    DTL = DateTime.Now,
                    DTSC = timeZoneHelper.ConvertDeviceToRemoteTime(missionStart),
                    DTIC = timeZoneHelper.ConvertDeviceToRemoteTime(samplingStart),
                    SENT = string.Empty,
                    TYPC = OutType.Canale1 + LogChannel - 1,
                    //Nei log statistici il datagramma contiene 40 pagine di un record ciascono: ogni record è lungo 25 bytes.
                    //Il byte 0 indica il numero progressivo di missione
                    //I bytes 1-4  indicano il timestamp del campione (della pagina)  
                    //I restanti bytes compongono il campione.
                    //L'intervallo di campionamento non è presente è conservato nella struttuta di configurazione ed espresso in minuti.
                    //quello che ho qui è già stato convertito in secondi e devo convertirlo in decimi per uniformarmi a quanto fatto col Drone
                    TYPS = LogMode.Statistic,
                    PERC = samplingTime * 10, //Trasformo in decimi di secondo
                    BFMT = "MF2.MF2.MF2.MF2.UI17b.UI17b.UI17b.UI17b.UI17b.XX3b"
                };

                sr.CTCList.Add(currCtc);
                return currCtc;
            }

            //Legge le date di inizio e fine della ripetizione dalla configurazione delle missioni.
            //Necessario se devo mettere nella CTC le date lette dalla configurazione del Drone
            private void GetConfigData(IStrategyResult sr, out double logSamplingTime)
            {
                MissionType missionType = MissionType.Statistic;
                logSamplingTime = 1;

                List<MissionConfiguration> mcList = ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).Missions.FindAll(mcconf => (mcconf.channelNumber == LogChannel) && (mcconf.MissionType == missionType));
                if (mcList.Count == 0)
                    throw new Exception($"Mission configuration not found for channel {LogChannel} and mission type {missionType}");

                if (mcList.Count > 1)
                    throw new Exception($"Ambiguous mission configuration: Found {mcList.Count} mission configurations for channel {LogChannel} and mission type {missionType}");

                MissionConfiguration mc = mcList[0];
                if (mc == null)
                    throw new Exception($"Ambiguous mission configuration: Found {mcList.Count} mission configurations for channel {LogChannel} and mission type {missionType}");

                //Attenzione: nella configurazione dei log statistici il sampling time è in minuti. 
                //Nei calcoli per la data di inizio della varie pagine mi serve in secondi, perchè moltiplico per 60.
                //Nella CTC invece verrà messo in decimi di secondo, per uniformarci al Drone, e verrà moltiplicato per 10
                //nel momento di creare una nuova CTC.
                logSamplingTime = mc.sampling * 60;
            }

            private void ExtractPage(StatRecordNXT record, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds)
            {
                if ((currCtc.DAT == null) || (currCtc.DAT.Length == 0))
                {
                    //È il primo record della CTC: metto il timestamp del record della pagina nell'inizio missione.
                    DateTime? firstSampleTimeStamp = EnigmaProtocol.ConvertSecondsToDateTime(firstSampleSecondsDouble, EnigmaDeviceType.NXT);
                    if (firstSampleTimeStamp.HasValue)
                    {
                        currCtc.DTIC = timeZoneHelper.ConvertDeviceToRemoteTime(firstSampleTimeStamp.Value);
                    }
                }

                ExtractStatisticPage(record, currCtc, firstSampleSecondsDouble, out lastSampleSeconds);
            }

            private void ExtractStatisticPage(StatRecordNXT record, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds)
            {
                lastSampleSeconds = firstSampleSecondsDouble; //c'è un campione per pagina: il timestamp dell'ultimo è uguale al timestamp del primo
                DateTime? lastSampleTimeStamp = EnigmaProtocol.ConvertSecondsToDateTime(lastSampleSeconds, EnigmaDeviceType.NXT);
                currCtc.DTFC = timeZoneHelper.ConvertDeviceToRemoteTime(lastSampleTimeStamp.Value);

                if ((record.recordBuffer[4] == 0xFF) && (record.recordBuffer[5] == 0xFF))
                {
                    return;
                }

                List<byte> datList = new List<byte>();
                if ((currCtc.DAT != null) && (currCtc.DAT.Length > 0))
                {
                    datList = new List<byte>(currCtc.DAT);
                }

                //Aggiungo al DAT solo la parte relativa ai minifloat
                byte[] singleSample = record.MinifloatValuesExtract();
                if (singleSample != null)
                {
                    datList.AddRange(singleSample);
                }
                currCtc.DAT = datList.ToArray();
            }

        }

        public class StatRecordNXT
        {
            public byte missionID;
            public uint sampleTimeStamp;
            public ushort channelSampleTime;
            public uint numbOfSamples;
            public ulong recordTime;

            public byte[] recordBuffer;

            //Missione  //Timestamp   //minifloat      //11 -- 17 17 17 17 17 
            //02        21635B98      1C1A1C411C4E0323 00A004800000000000000000

            public bool IsAValidRecord()
            {
                if (recordBuffer == null)
                    return false;

                if (recordBuffer[0] == 0xFF)
                    return false;

                uint firstSampleSeconds = UintHelper.ByteArrToUInt(recordBuffer, 1, 4);

                if (firstSampleSeconds == 0xFFFFFFFF)
                    return false;

                return true;
            }

            //Estrae alcuni valori dal buffere e popola i campi della classe.
            public void RecordExtract()
            {
                //Negli 11 bit a partire dal bit 0 del byte 13 di ogni record trovo il tempo di campionamento
                //del canale su cui è statafatta la missione. Nei successivi 13 bit trovo il numero di 
                //campioni di canale necessari a terminare il record statistico. Moltiplicando questi due valori 
                //riuscirei a calcolare il la durarta del campione e non avrei bisogno di leggere la configurazione
                //della missione.
                //Purtroppo però ho visto, durante le prove, che il numero di campioni non è sempre veritiero.
                //Nella estrazione di una trama ho visto che veniva segnato un campione in più quindi, se avessi 
                //moltiplicato il numero di campioni per il tempo di campionamento del canale avrei ottenuto un 
                //intervallo maggiore della differenza dei due timestamp consecutivi.
                //quindi continuo a leggere la strutture di configurazione delle missioni e da essa leggo il tempo 
                //di durata del record statistico.

                //Missione  //Timestamp   //minifloat      //11 -- 17 17 17 17 17 
                //02        21635B98      1C1A1C411C4E0323 00A004800000000000000000

                missionID = recordBuffer[0];
                sampleTimeStamp = UintHelper.ByteArrToUInt(recordBuffer, 1, 4);

                //Estrazione del tempo di campionamento del canale
                byte[] chanSampleTimeBytes = new byte[2];
                //devo copiare 11 bits che partono dal bit di indice 0 del byte di indice 13
                BitHelper.BitCopy(recordBuffer, 13, 7, chanSampleTimeBytes, 0, 2, 11, true);
                EnigmaDataManager.EstraiValore(chanSampleTimeBytes, 0, out channelSampleTime);

                //Estrazione del numero di campioni mediati 
                byte[] numbOfSamplesBytes = new byte[4];
                //devo copiare 17 bits che partono dal bit di indice 4 del byte di indice 14
                BitHelper.BitCopy(recordBuffer, 14, 4, numbOfSamplesBytes, 1, 0, 17, true);

                EnigmaDataManager.EstraiValore(numbOfSamplesBytes, 0, out numbOfSamples);

                //Calcolo del tempo di durata del campione
                recordTime = channelSampleTime * numbOfSamples;
            }

            //Estrae dal buffer i bytes relativi a minimo, medio maz varianza etc... 
            //Questi byte vengono restituiti al chiamante che provvederè a metterli nella CTC
            public byte[] MinifloatValuesExtract()
            {

                //Missione  //Timestamp   //minifloat      //11 -- 17 17 17 17 17 
                //02        21635B98      1C1A1C411C4E0323 00A004800000000000000000

                byte[] singleSample;

                int i = 1 + 4;
                //Copio i bytes relativi ai quattro minifloat
                singleSample = new byte[19];
                Array.Copy(recordBuffer, i, singleSample, 0, 8);
                if (singleSample[0] == 0xFF)
                {
                    return null;
                }
                else
                {
                    //Devo copiare la restante parte del record dentro singleSample
                    BitHelper.BitCopy(recordBuffer, i + 9, 4, singleSample, 8, 7, 17 * 5, true);  //verifica gli indici qui

                    return singleSample;
                }
            }

        }
    }
}
