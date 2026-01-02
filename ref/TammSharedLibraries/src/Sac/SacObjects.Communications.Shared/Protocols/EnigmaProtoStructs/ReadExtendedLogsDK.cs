using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class ReadExtendedLogsDk : EnigmaStructure, ITShieldMultiReadable
    {
        //Parametri per la scrittura
        public byte ExtendedLogsRequestMode;
        public byte ExtendedLogsChannel;
        //Qui potrei usare direttamente i DateTime e convertire nei metodi di read e write.
        //Ci guadagnerei perchè farei una conversione in meno nella estrazione.
        public uint ExtendedLogsStartDateTime;
        public uint ExtendedLogsEndDateTime;


        //Parametri di lettura
        //public byte[] serialDevice = new byte[8];
        //public byte LogType;
        //public byte PageNumber;
        //public byte LogChannel;
        //public ushort sampleRate;
        //public byte[] futureUse = new byte[4];
        //public byte[] pages = new byte[1024];

        public List<ExtendedLogDK> Logs = new List<ExtendedLogDK>();

        public ReadExtendedLogsDk(EnigmaDeviceType devType) : base(EnigmaStructID.ReadExtendedLogs, devType) { }

        public override void ReadFrom(Stream src)
        {
        }

        public bool ReadFrom(byte structureID, Stream src)
        {
            if (structureID == (byte)EnigmaStructID.DailyReportEND)
            {
                return true;
            }
            else
            {
                if (structureID == (byte)EnigmaStructID.ReadExtendedLogs)
                {
                    ExtendedLogDK logc = new ExtendedLogDK(src);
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
            dst.WriteByte(ExtendedLogsRequestMode);
            dst.WriteByte(ExtendedLogsChannel);
            dst.WriteUInt(ExtendedLogsStartDateTime, Endianess.Big); //Era WriteBEUInt
            dst.WriteUInt(ExtendedLogsEndDateTime, Endianess.Big); //Era WriteBEUInt
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //DateTime? requestStartDate = EnigmaHelper.convertDateTime(ExtendedLogsStartDateTime, EnigmaDeviceType.DK);
            //DateTime? requestEndDate = EnigmaHelper.convertDateTime(ExtendedLogsEndDateTime, EnigmaDeviceType.DK);
            foreach (ExtendedLogDK log in Logs)
            {
                log.ExtractData(sr/*, requestStartDate, requestEndDate*/);
            }
            return true;
        }

        public class ExtendedLogDK
        {
            public string SerialNumber;
            public byte LogType;        // Tipo di log: = 2 Log esteso statistico; = 3 Log esteso continuo; 4 Log off esterno; 5 Log frequenza.
            public byte PageNumber;     // Numero di pagine di log contenute nel datagramma, valori da 1 a 4.
            public byte LogChannel;     // Canale di riferimento.
            public ushort sampleRate;   // Sample rate dei dati contenuti nella pagina log.
            public byte[] futureUse = new byte[4];

            public const int NUMB_OF_PAGES = 4;
            public const int PAGE_LENGTH = 256;

            private byte[][] pages = new byte[NUMB_OF_PAGES][];
            private TimeZoneHelper timeZoneHelper;

            public ExtendedLogDK(Stream src)
            {
                SerialNumber = src.ReadString(8);

                int temp = src.ReadByte();
                if (temp == -1)
                    throw new EndOfStreamException();
                LogType = (byte)temp;


                temp = src.ReadByte();
                if (temp == -1)
                    throw new EndOfStreamException();
                PageNumber = (byte)temp;

                temp = src.ReadByte();
                if (temp == -1)
                    throw new EndOfStreamException();
                LogChannel = (byte)temp;

                //Vedere se è necessario: nel caso di log di missione di OFF metto il canale pari a 11
                //Dovrebbe farlo da soolo, ma se non lo fa lo metto io perchè mi torna comodo dopo quando 
                //faccio la ricerca della CTC per canale. 
                if (LogType == 4)
                    LogChannel = 11;

                sampleRate = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

                futureUse = src.ReadBytes(4);


                //DateTime dtNow = DateTime.Now;
                //string pathString = string.Format("C://Campagne/LogRecords_{0}_Chan_{1}.txt", dtNow.ToString("yyyyMMdd_HHmmss"), LogChannel);
                //string pageString;
                //byte[] pageBa;
                //uint seconds;
                //string line;
                //DateTime? timeStamp;

                //FileStream fs = new FileStream(pathString, FileMode.Create);
                for (int i = 0; i < NUMB_OF_PAGES; i++)
                {
                    //Unico blocco necessario alla estrazione
                    pages[i] = src.ReadBytes(PAGE_LENGTH);
                    if ((LogType == 2) && (sampleRate == 0))
                    {
                        EnigmaDataManager.EstraiValore(pages[i], 4, out sampleRate);
                    }
                    //Unico blocco necessario alla estrazione

                    //seconds = UintHelper.ByteArrToUInt(pages[i], 0, 4);
                    //timeStamp = EnigmaHelper.convertDateTime(seconds, EnigmaDeviceType.DK);
                    //pageString = EnigmaHelper.ByteArrayToString(pages[i]);
                    //line = string.Format("TimeStamp: {0} ", timeStamp.HasValue ? timeStamp.Value.ToString("yyyy-MM-dd HH:mm:ss") : "xxxx-xx-xx xx:xx:xx") + "    " + pageString + System.Environment.NewLine;
                    //pageBa = Encoding.ASCII.GetBytes(line);
                    //fs.Write(pageBa, 0, pageBa.Length);
                }
                //fs.Close();
            }

            public bool ExtractData(IStrategyResult sr)
            {
                if (timeZoneHelper == null)
                {
                    //Se serve, con gli stessi parametri posso creare un EnigmaDataManager!!!
                    timeZoneHelper = new TimeZoneHelper(((EnigmaExtraInfo)sr.InternalInfo).OfgSpan, (TimeZoneHelper.Zone)(((EnigmaExtraInfo)sr.InternalInfo).RemoteZoneByte), (TimeZoneHelper.Zone)(((EnigmaExtraInfo)sr.InternalInfo).DeviceZoneByte));
                }

                DateTime missionStart;
                DateTime missionEnd;
                double logSamplingTime;

                //Con questo metodo leggo l'inizio e la fine delle missioni dalla configurazione dell'apparato
                GetConfigData(sr, LogType, out missionStart, out missionEnd, out logSamplingTime);
                if ((LogType == 2) || (LogType == 3))
                {
                    logSamplingTime = sampleRate;
                }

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
                while (i < NUMB_OF_PAGES)
                {
                    uint firstSampleSeconds = UintHelper.ByteArrToUInt(pages[i], 0, 4);

                    //Se il timestamp del primo campione è 0 o 0xFFFFFFFF sono arrivato alla fine della missione e mi fermo.
                    if ((firstSampleSeconds == 0) || firstSampleSeconds == 0xFFFFFFFF)
                    {
                        break;
                    }

                    //Se è un log di OFF il timestamp del primo campione della pagina potrebbe essere diverso dal timestamp dell'ultimo campione 
                    //della pagina precedente più il tempo di campionamento, ma la differenza non dovrebbe mai superare il secondo perchè il 
                    //timestamp di inizio pagina indica il numero di secondi che segnava il clock quando è stato preso il campione.
                    //Se l'errore è inferiore al secondo vado avanti, altrimenti segnalo il disallineamento.
                    //A questo punto però non posso creare una nuova CTC e lancio una eccezione.
                    double firstSampleSecondsDouble = firstSampleSeconds;
                    double lastSampleTimeStampDouble = 0;
                    if (LogType == 4)
                    {
                        lastSampleTimeStampDouble = ((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt);
                        if (lastSampleTimeStampDouble != 0)
                        {
                            //Il timestamp esatto del primo campione della nuova pagina sarà lastSampleSeconds + currCtc.PERC / 10
                            //firstSampleSecondsDouble è il timestamp del primo campione della nuova pagina approssimato al secondo
                            //quindi sarà sempre lastSampleSeconds + currCtc.PERC / 10 >= firstSampleSecondsDouble 
                            if (((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt) + (currCtc.PERC / 10) - firstSampleSecondsDouble < 1) //Il PERC è in decimi di secondo
                            {
                                firstSampleSecondsDouble = ((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt) + (currCtc.PERC / 10);
                            }
                            else
                            {
                                throw new Exception($"Sampling misalignment: firstSampleTimeStamp = {firstSampleSecondsDouble},  lastSampletimestamp + samplingPeriod = {((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt) + (currCtc.PERC / 10)}, difference = {firstSampleSecondsDouble - ((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt) + (currCtc.PERC / 10)}");
                            }
                        }
                    }

                    //Se è un log continuo o statistico, il tempo di campionamento è espresso in secondi, faccio la verifica che i timestamp 
                    //di pagina siano contigui
                    if (LogType == 2 || LogType == 3)
                    {
                        //Se non sono alla prima pagina, e se il timestamp del primo campione della nuova pagina 
                        //è diverso dal timestamp dell'ultimo campione della vecchia pagina più il tempo di campionamento
                        //allora interrompo la CTC e ne creo una nuova: uguale alla precedente ma con un diversi istante 
                        //di inizio campionamento (DTIC)
                        lastSampleTimeStampDouble = ((EnigmaExtraInfo)sr.InternalInfo).GetLastSampleSeconds(currCtc.Tkt);
                        if ((lastSampleTimeStampDouble != 0) && (firstSampleSecondsDouble != lastSampleTimeStampDouble + (currCtc.PERC / 10)))
                        {
                            //Chiudo la vecchia CTC e ne apro una nuova
                            DateTime? firstSampleDT = EnigmaProtocol.ConvertSecondsToDateTime(firstSampleSecondsDouble, EnigmaDeviceType.DK);
                            //DateTime oldCTCMissionStart = currCtc.DTSC;

                            //Questi due controlli in realtà sono superflui.
                            if (!firstSampleDT.HasValue)
                                throw new Exception($"Invalid sample timestamp {firstSampleSecondsDouble} for first sample of page");

                            //Visto che c'è un disallineamento nella sequenza dei campioni creo una nuova CTC
                            currCtc = AddNewCtc(missionStart, firstSampleDT.Value, logSamplingTime, sr);
                            ((EnigmaExtraInfo)sr.InternalInfo).AddEntry(currCtc.Tkt, 0);
                            ((EnigmaExtraInfo)sr.InternalInfo).CurrCtcId = currCtc.Tkt;
                        }
                    }

                    double tmpLastSampleSeconds;
                    ExtractPage(pages[i], currCtc, firstSampleSecondsDouble, out tmpLastSampleSeconds);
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
                    TYPC = OutType.Canale1 + LogChannel - 1
                };
                switch (LogType)
                {
                    case 2: //Log esteso statistico 
                        //Nei log statistici il datagramma contiene 12 record di 21 campioni.
                        //In ognuno dei 21 campioni i primi due bytes indicano l'intervallo di campionamento in secondi. 
                        //Tuttavia l'intervallo tra un campione ed il successivo è contenuto anche nella configurazione 
                        //del log ed è espresso in minuti. Lo recupero da lì.
                        //No, perchè nella configurazione è sbagliato. Lo recupero dal primo campione della pagina
                        currCtc.TYPS = LogMode.Statistic;
                        currCtc.PERC = samplingTime * 10; //Trasformo in decimi di secondo
                        currCtc.BFMT = "MF2.MF2.MF2.MF2.UI17b.UI17b.UI17b.UI17b.UI17b.XX3b";
                        break;

                    case 3: //Log esteso continuo    
                        //Nei log continui il datagramma contiene 4 pagine di 126 campioni. 
                        //In testa ad ogni pagina c'è il timestamp del primo campione, ma non c'è l'intervallo di campionamento.
                        //L'intervallo tra un campione ed il successivo è contenuto anche nella configurazione del log ed è 
                        //espresso in secondi. Lo recupero da lì.
                        //No Il significato del campo contenuto nella configurazione è cambiato con la versione 0.1.18, adesso
                        //il parametro indica ogni quanti campioni del canale devo estrarre un campione per il log.
                        //Per adesso lascio così perchè... 
                        //ATTUALMENTE NON C'E' MODO DI RECUPERARE IL TEMPO DI CAMPIONAMENTO DEI LOG CONTINUI
                        //E invece si! Prima di leggere i log ho letto anche la configurazione dei canali, 
                        //e nel metodo getConfigData, nel caso di log continuo moltiplico il sampling interval della configurazione
                        //del log per il sampling interval della configurazione del canale.

                        //ATTENZIONE!! in una email del mercoledì 03/04/2019 10:16 Igor Plesca mi dice che il campo 
                        //“Sample rate dei dati contenuti nella pagina log” Della struttura 0xE8 adesso contiene l'intervallo tra i campioni 
                        //della campagna, ossia contiene già il risultato del prodotto tra il tempo di campionamento del canale ed il  
                        //sample rate contenuto nella configurazione della missione. Pertanto uso direttamente questio valore anche nel 
                        //log continuo e, cosa molto importante, non ho più bisogno di richiedere la configurazione dei canali. 
                        //Risparmio un pacchetto.
                        currCtc.TYPS = LogMode.Continuous;
                        currCtc.PERC = samplingTime * 10; //Trasformo in decimi di secondo
                        currCtc.BFMT = "MF2";
                        break;

                    case 4: //Log off esterno
                        //Il log di OFF esterno è uguale al log continuo
                        currCtc.TYPS = LogMode.ExternalOff;
                        currCtc.PERC = samplingTime; //Lascio in decimi di secondo a secondi.
                        currCtc.BFMT = "MF2";
                        break;

                    //case 5: //Log frequenza.
                    //    break;

                    default:
                        throw new Exception($"Invalid log type {LogType} in extractiong logs");
                }

                sr.CTCList.Add(currCtc);
                return currCtc;
            }

            //Legge le date di inizio e fine della ripetizione dalla configurazione delle missioni.
            //Necessario se devo mettere nella CTC le date lette dalla configurazione del Drone
            private void GetConfigData(IStrategyResult sr, byte logType, out DateTime missionStart, out DateTime missionEnd, out double logSamplingTime)
            {
                MissionType missionType = MissionType.Statistic;
                switch (logType)
                {
                    case 2: //Log esteso statistico 
                        missionType = MissionType.Statistic;
                        break;
                    case 3: //Log esteso continuo
                        missionType = MissionType.Continuous;
                        break;
                    case 4: //Log off esterno
                        missionType = MissionType.ExternalOff;
                        break;
                    //case 5: //Log frequenza.
                    //    break;
                    default:
                        throw new Exception($"Invalid log type {logType} in extractiong logs");
                }
                DateTime? mStart = null;
                DateTime? mEnd = null;
                logSamplingTime = 1;

                if ((missionType == MissionType.Continuous) || (missionType == MissionType.Statistic))
                {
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
                }

                if (missionType == MissionType.ExternalOff)
                {
                    MissionOffConfiguration moc = ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).MissionOFFConfig;
                    logSamplingTime = moc.offPeriod;
                    mStart = moc.missionActivationDateTime;
                    mEnd = moc.missionEndDateTime;
                }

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
                    //missionStart = requestStartDate.HasValue ? requestStartDate.Value : DateTime.MinValue;
                    throw new Exception($"Ambiguous mission configuration: Mission found for channel {LogChannel} without a valid start date");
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
                if (currCtc.DAT == null || currCtc.DAT.Length == 0)
                {
                    //E' il primo record della CTC: metto il timestamp del record della pagina nell'inizio missione.
                    DateTime? firstSampleTimeStamp = EnigmaProtocol.ConvertSecondsToDateTime(firstSampleSecondsDouble, EnigmaDeviceType.DK);
                    if (firstSampleTimeStamp.HasValue)
                    {
                        currCtc.DTIC = timeZoneHelper.ConvertDeviceToRemoteTime(firstSampleTimeStamp.Value);
                    }
                }


                switch (currCtc.TYPS)
                {
                    case LogMode.Continuous:
                    case LogMode.ExternalOff:
                        ExtractContinuousPage(page, currCtc, firstSampleSecondsDouble, out lastSampleSeconds);
                        break;

                    case LogMode.Statistic:
                        ExtractStatisticPage(page, currCtc, firstSampleSecondsDouble, out lastSampleSeconds);
                        break;

                    default:
                        throw new Exception("invalid log mode");
                }
            }

            private void ExtractContinuousPage(byte[] page, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds)
            {
                int numbOfBytes = 0;
                DateTime lastSampleTimeStamp = LastSampleTimeStampCalculate(126, 2, page, currCtc, firstSampleSecondsDouble, out lastSampleSeconds, out numbOfBytes);
                currCtc.DTFC = timeZoneHelper.ConvertDeviceToRemoteTime(lastSampleTimeStamp);

                //Aggiungo la pagina al DAT. Tolgo il timestamp in testa e metto solo i campioni
                List<byte> datList = new List<byte>();
                if ((currCtc.DAT != null) && (currCtc.DAT.Length > 0))
                {
                    datList = new List<byte>(currCtc.DAT);
                }

                //Da ogni pagina tolgo il timestamp iniziale 
                //byte[] samples = new byte[PAGE_LENGTH - 4];
                byte[] samples = new byte[numbOfBytes];
                Array.Copy(page, 4, samples, 0, samples.Length);

                datList.AddRange(samples);
                currCtc.DAT = datList.ToArray();
            }

            private void ExtractStatisticPage(byte[] page, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds)
            {
                //Metto la data del campione come data di fine campionamento, in questo modo nel caso di log statistico 
                int numbOfBytes = 0;
                DateTime lastSampleTimeStamp = LastSampleTimeStampCalculate(12, 21, page, currCtc, firstSampleSecondsDouble, out lastSampleSeconds, out numbOfBytes);
                currCtc.DTFC = timeZoneHelper.ConvertDeviceToRemoteTime(lastSampleTimeStamp);


                //Aggiungo la pagina al DAT. Tolgo il timestamp in testa e metto solo i campioni.
                //Da ogni campione tolgo anche l'intervallo di campionamento
                List<byte> datList = new List<byte>();
                if ((currCtc.DAT != null) && (currCtc.DAT.Length > 0))
                {
                    datList = new List<byte>(currCtc.DAT);
                }

                //Da ogni pagina tolgo il timestamp iniziale 
                //Da ogni campione tolgo anche l'intervallo di campionamento.
                //Per comodità riporto sotto il formato della pagina. Scrivo solo i primi 3 campioni. La pagina ne contiene 12
                // timestamp pag.  TS      min(2b)   avg(2b)   max(2b)  dev(2b)  TFL / Alarm info(11b)
                // 5A1D70CC        
                //                 00 3C   17 53     18 AE     19 B1    0B 81    00 03 C0 00 00 00 00 00 00 00 00
                //                 00 3C   17 5E     18 DB     19 EF    0C 01    00 03 C0 00 00 00 00 00 00 00 00
                //                 00 3C   17 E5     18 E7     19 EB    0C 14    00 03 C0 00 00 00 00 00 00 00 00
                byte[] singleSample = new byte[19];

                bool done = false;
                int i = 4 + 2;
                while ((i < page.Length) && (!done))
                {
                    Array.Copy(page, i, singleSample, 0, 19);
                    if (singleSample[0] == 0xFF)
                        done = true;
                    else
                        datList.AddRange(singleSample);

                    i = i + 21;
                }

                currCtc.DAT = datList.ToArray();
            }

            private DateTime LastSampleTimeStampCalculate(int maxNumOfSamples, int sampleLen, byte[] page, CTC currCtc, double firstSampleSecondsDouble, out double lastSampleSeconds, out int numbOfBytes)
            {
                //Calcolo quanti campioni ci sono nella pagina.
                int n;
                for (n = 0; n < maxNumOfSamples; n++)
                {
                    if ((page[4 + (sampleLen * n)] == 0xFF) && (page[4 + (sampleLen * n) + 1] == 0xFF))
                        break;
                }

                //n è il numero di campioni buoni.
                double sampleDelay = 0;
                if (n > 0)
                    sampleDelay = ((n - 1) * currCtc.PERC / 10); //Il timestamp del secondo campione è uguale al timestamp del primo più UN intervallo di campionamento

                lastSampleSeconds = firstSampleSecondsDouble + sampleDelay;
                DateTime? lastSampleTimeStamp = EnigmaProtocol.ConvertSecondsToDateTime(lastSampleSeconds, EnigmaDeviceType.DK);
                if (!lastSampleTimeStamp.HasValue)
                {
                    throw new Exception($"invalid value {lastSampleSeconds} for UnixTime");
                }

                numbOfBytes = sampleLen * n;
                return lastSampleTimeStamp.Value;
            }

            //Questo metodo serve solo per il tool di lettura dei log. 
            //Sempilicamante perchè non voglio rendere pubblico l'array contenente le pagina.
            public byte[][] GetPages()
            {
                byte[][] pagesCopy = new byte[NUMB_OF_PAGES][];
                for (int i = 0; i < pages.Length; i++)
                {
                    if (pages[i] != null)
                    {
                        pagesCopy[i] = new byte[pages[i].Length];
                        Array.Copy(pages[i], pagesCopy[i], pages[i].Length);
                    }
                }
                return pagesCopy;
            }
        }
    }
}