//#define NXT_CONT_MISSION_DUMP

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
    public class ReadContLogsStructNxt : EnigmaStructure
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

        public List<ContLogNXT> Logs = new List<ContLogNXT>();

        public ReadContLogsStructNxt(EnigmaStructID dkStruct, EnigmaDeviceType devType) : base(dkStruct, devType)
        {
            // Channel da 1 a 12
            LogChannel = (byte)((byte)dkStruct - (byte)EnigmaStructID.ReadingsLogContChannel1 + 1);
            RequestMode = 0;  // Richiesta solo per data
            ProgressiveNumber = 0;
            SectorNumber = 0;
        }

        public override void ReadFrom(Stream src)
        {
            Logs = new List<ContLogNXT>();
            LogChannel = (byte)(structureID - (byte)EnigmaStructID.ReadingsLogContChannel1 + 1);
            ContLogNXT logc = new ContLogNXT(src, LogChannel);
            Logs.Add(logc);
            //return false;
        }

        public bool ReadFrom(byte structureID, Stream src)
        {
            if (structureID == (byte)EnigmaStructID.DailyReportEND)
            {
                return true;
            }
            else
            {
                if ((structureID >= (byte)EnigmaStructID.ReadingsLogContChannel1) && (structureID <= (byte)EnigmaStructID.ReadingsLogContChannel12))
                {
                    LogChannel = (byte)(structureID - (byte)EnigmaStructID.ReadingsLogContChannel1 + 1);
                    ContLogNXT logc = new ContLogNXT(src, LogChannel);
                    Logs.Add(logc);
                    return false;
                }
                else
                {
                    // struttura non attesa, vado avanti? Dico al Wrapper di fermarsi
                    return true;
                }
            }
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
            foreach (ContLogNXT log in Logs)
            {
                log.ExtractData(sr);
            }
            return true;
        }


        public class ContLogNXT
        {
            string SerialNumber;
            public byte RequestMode;      //Modalità di richiesta: usiamosempre 0: modalità per data 
            public uint pagesStartDate;
            public uint pagesEndDate;
            public byte ProgressiveNumber;
            public ushort SectorNumber;

            public const int NUMB_OF_PAGES_CONT_LOG = 8;
            public const int PAGE_LENGTH_CONT_LOG = 127;

            ContRecordNXT[] records = new ContRecordNXT[NUMB_OF_PAGES_CONT_LOG];

            private TimeZoneHelper timeZoneHelper;
            private byte LogChannel = 0;
            public ushort sampleRate;


            public ContLogNXT(Stream src, byte logChannel)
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
                pagesStartDate = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

                //Leggo il date time di fine missione
                pagesEndDate = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

                //Leggo il ProgressiveNumber
                temp = src.ReadByte();
                if (temp == -1)
                    throw new EndOfStreamException();
                ProgressiveNumber = (byte)temp;

                //Leggo il SectorNumber
                SectorNumber = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

#if NXT_CONT_MISSION_DUMP
                //Blocco di debug per scrittura su file
                DateTime dtNow = DateTime.Now;
                string pathString = string.Format("C://Campagne/LogRecords_NXT_Cont_{0}_Chan{1}.txt", dtNow.ToString("yyyyMMdd_HHmmss"), logChannel);
                string pageString;
                byte[] pageBa;
                byte missionID;
                uint seconds;
                string line;
                ushort samplingTime;
                DateTime? timeStamp;
                FileStream fs = new FileStream(pathString, FileMode.Create);
                //Blocco di debug per scrittura su file
#endif

                for (int i = 0; i < NUMB_OF_PAGES_CONT_LOG; i++)
                {
                    //Unico blocco necessario alla estrazione
                    records[i] = new ContRecordNXT();
                    records[i].recordBuffer = src.ReadBytes(PAGE_LENGTH_CONT_LOG);
                    records[i].RecordExtract();

                    if ((sampleRate == 0) && records[i].IsAValidRecord())
                    {
                        sampleRate = records[i].sampleInterval;
                    }
                    //Unico blocco necessario alla estrazione

#if NXT_CONT_MISSION_DUMP
                    //Blocco di debug per scrittura su file
                    missionID = records[i].missionID;
                    seconds = records[i].sampleTimeStamp;
                    samplingTime = records[i].sampleInterval;
                    timeStamp = EnigmaHelper.convertSecondsToDateTime(seconds, EnigmaDeviceType.NXT);
                    pageString = EnigmaHelper.ByteArrayToString(records[i].recordBuffer);// + System.Environment.NewLine;
                    line = string.Format("Missione: {0} -- timeStamp: {1} -- samplingTime {2}", missionID, timeStamp.HasValue ? timeStamp.Value.ToString("yyyy-MM-dd HH:mm:ss") : "xxxx-xx-xx xx:xx:xx", samplingTime) + "    " + pageString +  System.Environment.NewLine;
                    pageBa = Encoding.ASCII.GetBytes(line);
                    fs.Write(pageBa, 0, pageBa.Length);
                    //Blocco di debug per scrittura su file
#endif
                }
#if NXT_CONT_MISSION_DUMP
                //Blocco di debug per scrittura su file
                fs.Close();
#endif
            }


            public bool ExtractData(IStrategyResult sr)
            {
                if (sampleRate == 0)
                {
                    //significa che il samplerate non è mai stato inizializzato
                    //quindi non c'è mai stato un record valido.
                    return false;
                }

                if (timeZoneHelper == null)
                {
                    //Se serve, con gli stessi parametri posso creare un EnigmaDataManager!!!
                    timeZoneHelper = new TimeZoneHelper(((EnigmaExtraInfo)sr.InternalInfo).OfgSpan, (TimeZoneHelper.Zone)(((EnigmaExtraInfo)sr.InternalInfo).RemoteZoneByte), (TimeZoneHelper.Zone)(((EnigmaExtraInfo)sr.InternalInfo).DeviceZoneByte));
                }

                DateTime missionStart;
                //DateTime missionEnd;
                double logSamplingTime;

                //Anche il tempo di campionamento viene recuperato dalla tama. 
                //Non ho bisogno di leggere la configurazione delle missioni.
                //getConfigData(sr, out missionStart, out missionEnd, out logSamplingTime);

                //In configurazione le date non sono popolate. Leggo le date che arrivano dalla trama.
                //Attenzione: Quello che arriva dalla trama è in ZipTime
                missionStart = EnigmaProtocol.ConvertSecondsToDateTime(pagesStartDate, EnigmaDeviceType.NXT).Value;
                //missionEnd = CalendarHelper.unixTimeToDateTime(pagesEndDate);
                logSamplingTime = sampleRate;

                //Devo aggiungere una sola CTC per missione.
                // * Ad un primo esame si potrebbe pensare che è sufficiente fare la ricerca in base al guid della CTC ma non è così. Infatti se arrivassero i dati
                //relativi ad un'altra missione su un canale diverso continuerei ad agganciarli alla CTC corrente invece devo interrompere la CTC corrente ed 
                //iniziarne una nuova. Per questo è necessario fare la ricerca almeno sulla base del guid e del canale.
                // * Mi pare che non sia necessario fare la ricerca per la data di inizio missione: infatti, anche se a causa della discontinuità nei log, posso avere
                //due missioni diverse per lo stesso canale, queste verrebbero distinte perchè hanno guid differenti.
                // * Credo che anche l'IDTLT non sia necessario perchè tutte le CTC della strategyResult hanno lo stesso IDTLT.
                CTC currCtc = sr.CTCList.FindLast(ctc => (/*(ctc.IDTLT == SerialNumber) && (ctc.DTSC == missionStart) &&*/ (ctc.TYPC == OutType.Canale1 + LogChannel - 1) && (ctc.Tkt == ((EnigmaExtraInfo)sr.InternalInfo).CurrCtcId)));
                if (currCtc == null)
                {
                    currCtc = AddNewCtc(missionStart, missionStart, logSamplingTime, sr);
                    ((EnigmaExtraInfo)sr.InternalInfo).AddEntry(currCtc.Tkt, 0);
                    ((EnigmaExtraInfo)sr.InternalInfo).CurrCtcId = currCtc.Tkt;
                }

                int i = 0;
                while (i < NUMB_OF_PAGES_CONT_LOG)
                {
                    if (!records[i].IsAValidRecord())
                    {
                        i++;
                        continue;
                    }

                    byte currentPageMissionID = records[i].missionID;
                    uint firstSampleSeconds = records[i].sampleTimeStamp;
                    double firstSampleSecondsDouble = firstSampleSeconds;

                    //Se è un log continuo, il tempo di campionamento è espresso in secondi, faccio la verifica che i timestamp 
                    //di pagina siano contigui

                    //Se non sono alla prima pagina, e se il timestamp del primo campione della nuova pagina 
                    //è diverso dal timestamp dell'ultimo campione della vecchia pagina più il tempo di campionamento
                    //allora interrompo la CTC e ne creo una nuova: uguale alla precedente ma con un diversi istante 
                    //di inizio campionamento (DTIC)
                    if ((((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt) != 0) && (firstSampleSecondsDouble != ((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt) + (currCtc.PERC / 10)))
                    {
                        //Chiudo la vecchia CTC e ne apro una nuova
                        DateTime? firstSampleDT = EnigmaProtocol.ConvertSecondsToDateTime(firstSampleSecondsDouble, EnigmaDeviceType.NXT);
                        DateTime oldCTCMissionStart = currCtc.DTSC;

                        //Questi due controlli in realtà sono superflui.
                        if (!firstSampleDT.HasValue)
                            throw new Exception($"Invalid sample timestamp {firstSampleSecondsDouble} for first sample of page");

                        //Visto che c'è un disallineamento nella sequenza dei campioni creo una nuova CTC
                        currCtc = AddNewCtc(missionStart, firstSampleDT.Value, logSamplingTime, sr);
                        ((EnigmaExtraInfo)sr.InternalInfo).AddEntry(currCtc.Tkt, 0);
                        ((EnigmaExtraInfo)sr.InternalInfo).CurrCtcId = currCtc.Tkt;
                    }


                    double tmpLastSampleSeconds;
                    ExtractPage(records[i].recordBuffer, currCtc, firstSampleSecondsDouble, out tmpLastSampleSeconds);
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
                    //Log esteso continuo    
                    //Nei log continui il datagramma contiene 8 pagine di 63 campioni. 
                    //In testa ad ogni pagina c'è il mission id ma non c'è l'intervallo di campionamento.
                    //L'intervallo tra un campione ed il successivo è contenuto anche nella configurazione del log ed è 
                    //espresso in secondi. Lo recupero da lì.
                    TYPS = LogMode.Continuous,
                    PERC = samplingTime * 10, //Trasformo in decimi di secondo
                    BFMT = "MF2"
                };
                sr.CTCList.Add(currCtc);
                return currCtc;
            }

            //Legge il tempo di campionamento della missione.
            private void GetConfigData(IStrategyResult sr, out DateTime missionStart, out DateTime missionEnd, out double logSamplingTime)
            {
                MissionType missionType = MissionType.Continuous;
                DateTime? mStart = null;
                DateTime? mEnd = null;
                logSamplingTime = 1;

                List<MissionConfiguration> mcList = ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).Missions.FindAll(mcconf => (mcconf.channelNumber == LogChannel) && (mcconf.MissionType == missionType));
                if (mcList.Count == 0)
                    throw new Exception($"Mission configuration not found for channel {LogChannel} and mission type {missionType}");

                if (mcList.Count > 1)
                    throw new Exception($"Ambiguous mission configuration: Found {mcList.Count} mission configurations for channel {LogChannel} and mission type {missionType}");

                MissionConfiguration mc = mcList[0];
                if (mc == null)
                    throw new Exception($"Ambiguous mission configuration: Found {mcList.Count} mission configurations for channel {LogChannel} and mission type {missionType}");

                logSamplingTime = mc.sampling;
                mStart = mc.activationDateTime;
                mEnd = mc.endRegistration;

                //Qui invece ho trovato la configurazione della missione.
                if (mStart.HasValue)
                {
                    //Se c'è la data di inizio missione ce la metto.
                    missionStart = mStart.Value;
                }
                else
                {
                    //Se la missione non ha una data di inizio è un errore. La data di inizio deve esserci sempre.
                    //Potrei lanciare una eccezione ma preferisco recuperare dei dati e mettere nella CTC la data di inizio dell'intervallo di richiesta.
                    //throw new Exception(string.Format("Ambiguous mission configuration: Mission found for channel {0} without a valid start date", LogChannel));
                    missionStart = DateTime.MinValue;
                }

                if (mEnd.HasValue)
                {
                    //Se c'è la data di fine missione ce la metto.
                    missionEnd = mEnd.Value;
                }
                else
                {
                    //Se invece manca la data di fine missione allora siamo in presenza di una missione infinita.
                    //Nella CTC la data di fine non può essere nulla perciò metto il MaxValue.
                    missionEnd = DateTime.MaxValue;
                }
            }

            private void ExtractPage(byte[] page, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds)
            {
                if ((currCtc.DAT == null) || (currCtc.DAT.Length == 0))
                {
                    //E' il primo record della CTC: metto il timestamp del record della pagina nell'inizio missione.
                    DateTime? firstSampleTimeStamp = EnigmaProtocol.ConvertSecondsToDateTime(firstSampleSecondsDouble, EnigmaDeviceType.NXT);
                    if (firstSampleTimeStamp.HasValue)
                    {
                        currCtc.DTIC = timeZoneHelper.ConvertDeviceToRemoteTime(firstSampleTimeStamp.Value);
                    }
                }

                ExtractContinuousPage(page, currCtc, firstSampleSecondsDouble, out lastSampleSeconds);
            }

            private void ExtractContinuousPage(byte[] page, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds)
            {
                int numbOfBytes = 0;
                DateTime lastSampleTimeStamp = LastSampleTimeStampCalculate(60, 2, page, currCtc, firstSampleSecondsDouble, out lastSampleSeconds, out numbOfBytes);
                currCtc.DTFC = timeZoneHelper.ConvertDeviceToRemoteTime(lastSampleTimeStamp);

                //Aggiungo la pagina al DAT. Tolgo il timestamp in testa e metto solo i campioni
                List<byte> datList = new List<byte>();
                if ((currCtc.DAT != null) && (currCtc.DAT.Length > 0))
                {
                    datList = new List<byte>(currCtc.DAT);
                }

                //Da ogni pagina tolgo il mission ID ed il timestamp iniziale 
                //byte[] samples = new byte[PAGE_LENGTH_CONT_LOG - 7];
                byte[] samples = new byte[numbOfBytes];
                Array.Copy(page, 7, samples, 0, samples.Length);

                datList.AddRange(samples);
                currCtc.DAT = datList.ToArray();
            }


            private DateTime LastSampleTimeStampCalculate(int maxNumOfSamples, int sampleLen, byte[] page, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds, out int numbOfBytes)
            {
                //Calcolo quanti campioni ci sono nella pagina.
                int n = 0;
                for (n = 0; n < maxNumOfSamples; n++)
                {
                    if ((page[7 + (sampleLen * n)] == 0xFF) && (page[7 + (sampleLen * n) + 1] == 0xFF))
                        break;
                }

                //n è il numero di campioni buoni.
                double sampleDelay = 0;
                if (n > 0)
                    sampleDelay = ((n - 1) * currCtc.PERC / 10); //Il timestamp del secondo campione è uguale al timestamp del primo più UN intervallo di campionamento

                lastSampleSeconds = firstSampleSecondsDouble + sampleDelay;
                DateTime? lastSampleTimeStamp = EnigmaProtocol.ConvertSecondsToDateTime(lastSampleSeconds, EnigmaDeviceType.NXT);
                if (!lastSampleTimeStamp.HasValue)
                {
                    throw new Exception($"invalid value {lastSampleSeconds} for UnixTime");
                }

                numbOfBytes = sampleLen * n;
                return lastSampleTimeStamp.Value;
            }
        }

        public class ContRecordNXT
        {
            public byte missionID;
            public uint sampleTimeStamp;
            public ushort sampleInterval;

            public byte[] recordBuffer;

            //missionID  sampleTimeStamp  sampleInterval  samples
            //03         226AECE4         0001            0000000022D822D8219621961FE71FE7219621961FE71FE71FE71FE7000000001FE71FE72196219622D822D822D822D81FE71FE722D822D81FE71FE71FE71FE71FE71FE71FE71FE7000000001FE71FE722D822D81FE71FE71FE71FE722D822D81FE71FE7000000001FE71FE71FE71FE72196219621962196


            public bool IsAValidRecord()
            {
                if (recordBuffer == null)
                    return false;

                if (recordBuffer[0] == 0xFF)
                    return false;

                uint firstSampleSeconds = UintHelper.ByteArrToUInt(recordBuffer, 1, 4);

                if (firstSampleSeconds == 0xFFFFFFFF)
                    return false;

                ushort sampleRate;
                EnigmaDataManager.EstraiValore(recordBuffer, 5, out sampleRate);
                if (sampleRate == 0xFFFF)
                    return false;

                return true;
            }

            //Estrae alcuni valori dal buffere e popola i campi della classe.
            public void RecordExtract()
            {
                missionID = recordBuffer[0];
                sampleTimeStamp = UintHelper.ByteArrToUInt(recordBuffer, 1, 4);
                sampleInterval = (ushort)(UintHelper.ByteArrToUInt(recordBuffer, 5, 2));
            }
        }
    }
}
