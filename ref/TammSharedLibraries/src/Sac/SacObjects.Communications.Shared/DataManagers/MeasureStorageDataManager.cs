using SACObjects.Abstractions.SharedHelpers;
using PersistentStore;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public abstract class MeasureStorageDataManager : BaseDataManager
    {
        protected bool ExtendOutTypes { get; set; }

        private List<MeasureDescriptor> MeasuresContainerPri;
        private List<MeasureDescriptor> MeasuresContainerSec;
        protected List<MeasureDescriptor> MeasuresContainer;

        public TimeZoneHelper BaseTime { get; set; }

        public MeasureStorageDataManager()
        {
            BaseTime = new TimeZoneHelper();
            ExtendOutTypes = false;
            MeasuresContainerPri = new List<MeasureDescriptor>();
            MeasuresContainer = MeasuresContainerPri;
        }
        public MeasureStorageDataManager(TimeSpan OFG, TimeZoneHelper.Zone remoteZoneCode, bool? automaticDST)
        {
            if (OFG < TimeSpan.Zero || OFG.TotalHours > 23)
            {
                LoggerManager.Error($"OFG {OFG} is out of range");
                throw new ArgumentOutOfRangeException($"OFG {OFG} is out of range");
            }
            BaseTime = new TimeZoneHelper(OFG, remoteZoneCode, automaticDST);
            ExtendOutTypes = false;
            MeasuresContainerPri = new List<MeasureDescriptor>();
            MeasuresContainer = MeasuresContainerPri;
        }

        public MeasureStorageDataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, TimeZoneHelper.Zone DeviceZone)
        {
            if (OFG < TimeSpan.Zero || OFG.TotalHours > 23)
            {
                LoggerManager.Error($"OFG {OFG} is out of range");
                throw new ArgumentOutOfRangeException($"OFG {OFG} is out of range");
            }
            BaseTime = new TimeZoneHelper(OFG, RemoteZone, DeviceZone);
            ExtendOutTypes = false;
            MeasuresContainerPri = new List<MeasureDescriptor>();
            MeasuresContainer = MeasuresContainerPri;
        }

        protected void SetStandardDataRetention(string idtlt, params OutType[] outTypes) 
        {
            DataStore = new DataRetention(idtlt, 2, BaseTime, BuildDataTraces, Abstractions.SacApplication.Current.GetDataStore(), outTypes);  // Clyde
            ExtendOutTypes = true;
        }

        protected void CollectForSingleSamples(bool mode)
        {
            if (mode)
            {
                MeasuresContainer = MeasuresContainerSec ?? new List<MeasureDescriptor>();
            }
            else
                MeasuresContainer = MeasuresContainerPri;
        }
        /// <summary>
        /// Determina il giorno convenzionale cui fa riferimento un campione misurato nel timestamp indicato
        /// </summary>
        /// <param name="TimeStamp">Istante in cui viene campionata la misura</param>
        /// <returns>Il giorno CONVENZIONALE cui fa RIFERIMENTO</returns>
        protected DateTime GetReferenceDay(DateTime TimeStamp)
        {
            try
            {
                DateTime dtTimeStamp_RC = BaseTime.ConvertRemoteToConventionalTime(TimeStamp);
                //if (dtTimeStamp_RC.TimeOfDay == TimeSpan.Zero)
                if (dtTimeStamp_RC.TimeOfDay < TimeSpan.FromSeconds(30))
                    return dtTimeStamp_RC.AddDays(-1).Date;
                return dtTimeStamp_RC.Date;
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Recupera l'ora di inizio e fine relative all'intervallo di giorni ed al periodo di campionamento indicato tenendo conto dell'OFG e del DST
        /// </summary>
        /// <param name="dbPeriod">Periodo richiesto</param>
        /// <param name="daysInterval">Intervallo di giorni richiesto</param>
        /// <param name="tsStart">Orario di inizio</param>
        /// <param name="tsEnd">Orario di fine</param>
        /// <returns>Sempre true salvo che per periodi di fatturazione quando start e end sono nello stesso mese</returns>
        public virtual void GetDeviceTimeInterval(DataHelper.Period dbPeriod, DaysInterval daysInterval, out DateTime tsStart, out DateTime tsEnd)
        {
            //Nel considerare le finestre, per coprire tutto l'arco temporale, considero l'orario di termine esteso di un periodo meno un secondo
            //Ad es. se devo considerare l'intervallo dalle 16.00 alle 17.00 chiederò dalle 16.00.00 alle 17.59.59
            //Ad es. se devo considerare l'intervallo dal 12/01 al 14/01 chiederò dal 12/01 06.00.00 al 15/01 05.59.59
            TimeSpan tsInterval;
            switch (dbPeriod)
            {
                case DataHelper.Period.Billing:
                    tsStart = BaseTime.ConvertConventionalToDeviceTime(new DateTime(daysInterval.Start.Year, daysInterval.Start.Month, 1));
                    if (daysInterval.Start.Day != 1)            //Se il giorno di start non è il primo del mese ...
                        tsStart = tsStart.AddMonths(1);         // ... passo al mese successivo
                    tsEnd = BaseTime.ConvertConventionalToDeviceTime(new DateTime(daysInterval.End.Year, daysInterval.End.Month, 1)).AddMonths(1).AddSeconds(-1);
                    //Controlli precedenti hanno accertato di non passare due giorni dello stesso mese con lo StartDay diverso da 1
                    return;
                case DataHelper.Period.Day:
                    tsInterval = TimeSpan.Zero;
                    break;
                case DataHelper.Period.Hour:
                    tsInterval = TimeSpan.FromHours(1);
                    break;
                case DataHelper.Period.QuarterHour:
                    tsInterval = TimeSpan.FromMinutes(15);
                    break;
                default:
                    throw new Exception("Undefined period");
            }
            tsStart = BaseTime.ConvertConventionalToDeviceTime(daysInterval.Start) + tsInterval;
            tsEnd = BaseTime.ConvertConventionalToDeviceTime(daysInterval.End).AddDays(1).AddSeconds(-1) + tsInterval;
        }

        /// <summary>
        /// Verifica che la misura registrata sia aderente all'ora prevista.
        /// L'ora teorica di campionamento viene presunta dall'orario più vicino congruente con il tipo di grandezza
        /// </summary>
        /// <param name="md">Descrittore della misura</param>
        /// <returns>Vero se l'orario è abbastanza vicino all'ora teorica (1')</returns>
        protected bool DelayedSample(MeasureDescriptor md)
        {
            TimeSpan tsPeriodo = DataHelper.GetSamplePeriod(md.Grandezza);
            if (tsPeriodo >= TimeSpan.FromDays(30) || tsPeriodo == TimeSpan.Zero)
                return false;
            if (tsPeriodo == TimeSpan.FromDays(1))
                return !DelayIsAcceptable(md.Timestamp_R.TimeOfDay - BaseTime.OFG);
            return ((md.Timestamp_R.TimeOfDay.Ticks % tsPeriodo.Ticks) >= TimeSpan.FromMinutes(1).Ticks);
        }

        /// <summary>
        /// Verifica che il timetamp sia entro un limite massimo dal valore di riferiemnto 
        /// </summary>
        /// <param name="DeltaTime">Differenza tra orario reale di campionamento ed orario teorico</param>
        /// <returns>True se entro il limite di ... +60"</returns>
        protected static bool DelayIsAcceptable(TimeSpan DeltaTime)
        {
            return DeltaTime >= TimeSpan.Zero && DeltaTime.TotalSeconds < 60;
        }

        /// <summary>
        /// Acquisizione misure con attenzione ad evitare i doppioni
        /// </summary>
        /// <param name="news">Nuove misure da inserire</param>
        protected virtual void AcquireMeasures(IEnumerable<MeasureDescriptor> news)
        {
            IEnumerable<MeasureDescriptor> tmp = news.Except(MeasuresContainer);
            MeasuresContainer.AddRange(tmp);
            //MeasuresContainer.Union(news);
        }

        /// <summary>
        /// Acquisizione misura con attenzione ad evitare i doppioni ed eventuale sostituzione di misura nulla
        /// </summary>
        public bool StoreMeasure(DateTime timestamp, OutType grandezza, double valore, ValidityCheck validity, DateTime communicationTimestamp)
        {
            return StoreMeasure(timestamp, grandezza, valore, validity, 0, communicationTimestamp);
        }

        /// <summary>
        /// Acquisizione misura con attenzione ad evitare i doppioni ed eventuale sostituzione di misura nulla
        /// </summary>
        /// <param name="news">Nuove misure da inserire</param>
        public bool StoreMeasure(DateTime timestamp, OutType grandezza, double valore, ValidityCheck validity, int fascia, DateTime communicationTimestamp)
        {
            //Si potrebbe inserire qui un controllo sull'orario della misura
            //e trasformarla in istantanea se non conforme alla tipologia dichiarata
            //Occorrono però i parametri per la verifica: tolleranza in +/- ed OFG per le misure giornaliere (che potrebbero essere prese dal BaseTime!!)
            MeasureDescriptor md = MeasuresContainer.FirstOrDefault(t => t.Timestamp_R == timestamp && t.Grandezza == grandezza && t.Fascia == fascia);
            if (md == null)
            {
                md = new MeasureDescriptor();       //Assente: va inserito
                MeasuresContainer.Add(md);
            }
            else if (md.Check != ValidityCheck.Null)
            {
                return false;                       //Presente non nullo: errore
            }
            else if (validity == ValidityCheck.Null)
            {
                return true;                        //Presente ma nuovo e vecchio entrambi nulli: niente da fare
            }
            md.Check = validity;
            md.Grandezza = grandezza;
            md.Timestamp_R = timestamp;
            md.Valore = valore;
            md.Fascia = fascia;
            md.FirstTimeRead = communicationTimestamp;
            return true;
        }

        /// <summary>
        /// Strumento per raggruppare in un unico punto le chiamate opportune per la costruzione di una StrategyResult con le informazioni raccolte nello Storage
        /// </summary>
        /// <param name="sr"></param>
        /// <remarks>Introdotta il 10/07/2024 il suo uso potrebbe essere esteso a strategie precedenti... da verificare</remarks>
        public void FinalizeResult(IStrategyResult sr, DateTime dti)
        {
            if (ExtendOutTypes)
            {
                ExtendHourlyOutTypes();
                ExtendInstantOutTypes();
            }
            //Pulizia dopo la promozione delle misure per evitare che un falso giornaliero diventi orario
            ReadingsCleanUp(sr.IDTLT, dti);

            MeasuresContainer = MeasuresContainer.Distinct().ToList();
            ReadingsAggregation(sr);
            //I duplicati dovrebbero essere spariti prima dell'aggregazione, ma potrebbe esserci state
            //inserzioni dirette in sr.readings e/o sr.trace qiuindi meglio ripulire
            RemoveDuplicates(sr);
        }

        #region Ripulitura delle letture ====================================================================================

        /// <summary>
        /// Rimozione eventuali duplicati. Utile per evitare che la doppia lettura di una misura mancante porti alla loro reciproca cancellazione
        /// </summary>
        /// <param name="sr"></param>
        private void RemoveDuplicates(IStrategyResult sr)
        {
            sr.Readings = sr.Readings.Distinct(new MeterReadingComparer()).ToList();
            sr.Trace = sr.Trace.Distinct(new MeterTraceComparer()).ToList();
        }

        public void EarlyReadingsRemove(string sIDTLT, DateTime dti)
        {
            //MeasuresContainer.RemoveAll(t => t.Timestamp_R < dti);
            MeasureDescriptor[] mdToRemove = MeasuresContainer.Where(t => t.Timestamp_R < dti).ToArray();
            if (mdToRemove.Length > 0)
            {
                foreach (MeasureDescriptor item in mdToRemove)
                {
                    MeasuresContainer.Remove(item);
                    LoggerManager.Warn($"ID {sIDTLT} - Measure '{item.Grandezza}' of {item.Valore} at {item.Timestamp_R} removed for DTI={dti}");
                }
            }
        }

        /// <summary>
        /// Rimozione delle misure raccolte con istante di campionamento effettivo troppo diverso dal teorico
        /// </summary>
        /// <remarks>
        /// Un controllo simile è già stato fatto in fase di estrazione per capire se le misure richieste erano state effettivamente recuperate
        /// Qui serve essenzialmnente per le misure recuperate al di fuori della AskDBase (tipo CFxx)
        /// </remarks>
        /// <param name="sIDTLT">ID per log</param>
        protected virtual void ReadingsCleanUp(string sIDTLT, DateTime? dti = null)
        {
            //Qui è troppo presto per rimuovere i duplicati perché in alcuni casi ci possono essere (ad es. le ore ambigue
            //di fine DST) devo attendere dopo l'aggragazione delle curve

            //Rimozione misure precedenti la DTI
            if (dti.HasValue)
                EarlyReadingsRemove(sIDTLT, dti.Value);

            MeasureDescriptor[] mdToRemove = MeasuresContainer.Where(md => DelayedSample(md)).ToArray();
            if (mdToRemove.Length > 0)
            {
                foreach (MeasureDescriptor item in mdToRemove)
                {
                    ReadingsCleanUp(sIDTLT, item);
                }
                LoggerManager.Debug($"ID {sIDTLT} - {mdToRemove.Length} measures were out of sync!");
            }
            else
                LoggerManager.Debug($"ID {sIDTLT} - All {MeasuresContainer.Count} measures are well synchronized");
        }

        /// <summary>
        /// Aggiunge una misura giornaliera se esiste la corrispondente misura oraria
        /// </summary>
        protected void ExtendHourlyOutTypes()
        {
            //Per ora scrivo qui le grandezze da monitorare ma potrebbe essere opportuno recuperarle tramite un metodo virtuale
            (OutType Oraria, OutType Giornaliera)[] varianto = new (OutType, OutType)[]
            {
                (OutType.Tot_Vm_h, OutType.Tot_Vm_g),
                (OutType.Tot_Vb_h, OutType.Tot_Vb_g),
            };

            List<MeasureDescriptor> InsertWaiting = new List<MeasureDescriptor>();
            foreach (var (Oraria, Giornaliera) in varianto)
            {
                foreach (MeasureDescriptor md in MeasuresContainer.Where(t => t.Grandezza == Oraria && t.Timestamp_R.TimeOfDay == BaseTime.OFG && t.Check == ValidityCheck.Ok))
                {
                    if (MeasuresContainer.FirstOrDefault(t => t.Grandezza == Giornaliera && t.Timestamp_R == md.Timestamp_R) is null)
                        InsertWaiting.Add(new MeasureDescriptor(md.Timestamp_R, Giornaliera, md.Valore, md.Check, md.FirstTimeRead));
                }
            }
            MeasuresContainer.AddRange(InsertWaiting);
        }

        /// <summary>
        /// Se sono presenti grandezze istantanee potrebbero essere rinominate e/o duplicate per parteipare alla costruzione delle curve
        /// Ad es. nell'MBus non c'è modo diretto per individuare un giornaliero da un istantaneo, dipende dall'orario dello storage
        /// </summary>
        protected void ExtendInstantOutTypes()
        {
            //Per ora scrivo qui le grandezze da monitorare ma potrebbe essere opportuno recuperarle tramite un metodo virtuale
            (OutType TipoBase, OutType Giornaliera, OutType Oraria)[] varianto = new (OutType, OutType, OutType)[]
            {
                (OutType.Tot_Vm, OutType.Tot_Vm_g, OutType.Tot_Vm_h)
            };

            foreach (var (TipoBase, Giornaliera, Oraria) in varianto)
            {
                List<MeasureDescriptor> SubJudicePlus = new List<MeasureDescriptor>();
                List<MeasureDescriptor> SubJudiceChng = new List<MeasureDescriptor>();
                foreach (MeasureDescriptor misura in MeasuresContainer.Where(t => t.Grandezza == TipoBase))
                {
                    DateTime conventionalDate = BaseTime.ConvertRemoteToConventionalTime(misura.Timestamp_R);
                    //if (IsInizioGiorno(conventionalDate) && !MeasuresContainer.Any(t => t.Grandezza == Giornaliera && t.Timestamp_R == misura.Timestamp_R && t.Fascia == misura.Fascia))
                    if (IsInizioGiorno(conventionalDate))
                    {
                        //Trasformo la misura in giornaliera (perché in ogni caso è da portare a casa) se è doppia la rimuoverò in seguito
                        misura.Grandezza = Giornaliera;
                        //Prendo nota di una nuova misura oraria che non sia già presente (sarà aggiunta in lista solo se ce ne sono anche altre)
                        if (!MeasuresContainer.Any(t => t.Grandezza == Oraria && t.Timestamp_R == misura.Timestamp_R && t.Fascia == misura.Fascia))
                            SubJudicePlus.Add(new MeasureDescriptor() { Check = misura.Check, Timestamp_R = misura.Timestamp_R, Valore = misura.Valore, Grandezza = Oraria, FirstTimeRead = misura.FirstTimeRead });
                    }
                    else if (IsInizioOra(conventionalDate) && !MeasuresContainer.Any(t => t.Grandezza == Oraria && t.Timestamp_R == misura.Timestamp_R && t.Fascia == misura.Fascia))
                        SubJudiceChng.Add(misura);
                }

                //Se ci sono più grandezze orarie per lo stesso giorno posso cambiare le misure istantanee in misure orarie
                //Serve per evitare che una singola misura istantanea campionata (per caso) ad un'ora esatta venga trasformata in una Trce di un solo elemento
                if (SubJudiceChng.Count > 0 &&
                   (SubJudiceChng.GroupBy(t => t.Timestamp_R.Date).Any(t => t.Count() > 1) || MeasuresContainer.Any(t => t.Grandezza == Oraria)))
                    SubJudiceChng.ForEach(t => t.Grandezza = Oraria); //Trasformo le inst in orarie

                //Se ci sono altre grandezze orarie posso aggiungere le grandezze in attesa
                //Serve per evitare che una singola misura istantanea campionata (per caso) ad inizio giorno venga trasformata in una Trace di un solo elemento
                if (SubJudicePlus.Count > 0 && MeasuresContainer.Any(t => t.Grandezza == Oraria))
                    MeasuresContainer.AddRange(SubJudicePlus);
            }
        }



        /// <summary>
        /// Grandezze registrate come 'orarie' devono essere presenti anche come 'giornaliere' o 'mensili'
        /// </summary>
        protected void AdjustOutTypes0()
        {
            (OutType Oraria, OutType Mensile, OutType Giornaliera)[] varianto = new (OutType, OutType, OutType)[]
            {
                (OutType.Tot_Vm_h, OutType.Tot_Vm_m, OutType.Tot_Vm_g),
                (OutType.Tot_Vb_h, OutType.Tot_Vb_m, OutType.Tot_Vb_g),
            };

            List<MeasureDescriptor> InsertWaiting = new List<MeasureDescriptor>();
            foreach (var (Oraria, Mensile, Giornaliera) in varianto)
            {
                foreach (MeasureDescriptor md in MeasuresContainer.Where(t => t.Grandezza == Oraria && t.Timestamp_R.TimeOfDay == BaseTime.OFG && t.Check == ValidityCheck.Ok))
                {
                    if (md.Timestamp_R.Day == 1)    //è una giornaliera del primo del mese
                    {
                        if (MeasuresContainer.FirstOrDefault(t => t.Grandezza == Mensile && t.Timestamp_R == md.Timestamp_R) is null)
                            InsertWaiting.Add(new MeasureDescriptor() { Check = ValidityCheck.Ok, Timestamp_R = md.Timestamp_R, Valore = md.Valore, Grandezza = Mensile });
                    }
                    else                           //la giornaliera la aggiungo solo se non è mensile (confermato da Giorgio il 03/07/2024)
                    {
                        if (MeasuresContainer.FirstOrDefault(t => t.Grandezza == Giornaliera && t.Timestamp_R == md.Timestamp_R) is null)
                            InsertWaiting.Add(new MeasureDescriptor() { Check = ValidityCheck.Ok, Timestamp_R = md.Timestamp_R, Valore = md.Valore, Grandezza = Giornaliera });
                    }
                }
            }
            MeasuresContainer.AddRange(InsertWaiting);
        }

        /// <summary>
        /// Se sono presenti grandezze istantanee potrebbero essere rinominate e/o duplicate per parteipare alla costruzione delle curve
        /// Ad es. nell'MBus non c'è modo diretto per individuare un giornaliero da un istantaneo, dipende dall'orario dello storage
        /// </summary>
        protected void AdjustOutTypes1()
        {
            (OutType TipoBase, OutType Mensile, OutType Giornaliera, OutType Oraria)[] varianto = new (OutType, OutType, OutType, OutType)[]
            {
                (OutType.Tot_Vm, OutType.Tot_Vm_m, OutType.Tot_Vm_g, OutType.Tot_Vm_h)
            };

            foreach (var (TipoBase, Mensile, Giornaliera, Oraria) in varianto)
            {
                List<MeasureDescriptor> SubJudice = new List<MeasureDescriptor>();
                foreach (MeasureDescriptor misura in MeasuresContainer.Where(t => t.Grandezza == TipoBase))
                {
                    DateTime conventionalDate = BaseTime.ConvertRemoteToConventionalTime(misura.Timestamp_R);
                    if (IsInizioMese(conventionalDate))
                    {
                        misura.Grandezza = Mensile;
                        //Non va inserita come giornaliera (confermato da Giorgio il 03/07/2024)
                        //MeasuresContainer.Add(new MeasureDescriptor() { Check = misura.Check, Timestamp_R = misura.Timestamp_R, Valore = misura.Valore, Grandezza = element.Giornaliera });
                        //La grandezza oraria invece va aggiunta solo se nel container ci sono altre grandezze orarie
                        SubJudice.Add(new MeasureDescriptor() { Check = misura.Check, Timestamp_R = misura.Timestamp_R, Valore = misura.Valore, Grandezza = Oraria });
                    }
                    else if (IsInizioGiorno(conventionalDate))
                    {
                        misura.Grandezza = Giornaliera;
                        SubJudice.Add(new MeasureDescriptor() { Check = misura.Check, Timestamp_R = misura.Timestamp_R, Valore = misura.Valore, Grandezza = Oraria });
                    }
                    else if (IsInizioOra(conventionalDate))
                        misura.Grandezza = Oraria;
                }
                //Se ci sono altre grandezze orarie posso aggiungere le grandezze in attesa
                if (SubJudice.Count > 0 && MeasuresContainer.Any(t => t.Grandezza == Oraria))
                    MeasuresContainer.AddRange(SubJudice);
            }
        }

        bool IsInizioMese(DateTime dt)
        {
            return dt.Day == 1 && dt.TimeOfDay < TimeSpan.FromSeconds(1);
        }
        bool IsInizioGiorno(DateTime dt)
        {
            return dt.TimeOfDay < TimeSpan.FromSeconds(1);
        }
        bool IsInizioOra(DateTime dt)
        {
            TimeSpan x = dt.TimeOfDay;
            return x.Minutes == 0 && x.Seconds == 0;
        }

        protected virtual void ReadingsCleanUp(string sIDTLT, MeasureDescriptor item)
        {
            LogDelayedMeasure(sIDTLT, item.Grandezza, item.Valore, item.Timestamp_R);
            //Anziché rimuovere direttamente la misura cerco prima di trasformarla in istantanea
            string tmp = item.Grandezza.ToString();
            if (tmp.EndsWith("_g") || tmp.EndsWith("_h") || tmp.EndsWith("_1h") || tmp.EndsWith("_15") || tmp.EndsWith("_5"))
            {
                tmp = tmp.Substring(0, tmp.LastIndexOf("_"));
                OutType instant;
                if (Enum.TryParse(tmp, out instant))
                {
                    item.Grandezza = instant;
                    return;
                }
            }
            //Solo se non ci sono riuscito la rimuovo dalla lista delle misure
            MeasuresContainer.Remove(item);
            //Probabilmente andrebbe aggiunta la corrispondente con validità NULL ma è già fatto in altre strategie derivate, per ora meglio astenersi in attesa di REFACTORY
        }

        protected virtual void LogDelayedMeasure(string idtlt, OutType grandezza, double valore, DateTime timestamp)
        {
            LoggerManager.Warn($"ID {idtlt} - Measure out of sync: '{grandezza}' of {valore} at {timestamp}");
        }

        //Se il misuratore non gestisce il DST,occorre correggere i dati letti
        protected void DstShift()
        {
            if (MeasuresContainer.Count > 0)
            {
                //Ipotizzo che il cambio di orario sia sempre di 1 ora
                (DateTime? BegingDst, DateTime? EndDst) = BaseTime.Remote.GetCachedDaylightTransitionForYear(MeasuresContainer.First().Timestamp_R.Year);
                if (BegingDst != null && EndDst != null)
                {
                    MeasuresContainer.ForEach(m =>
                    {
                        if (m.Timestamp_R >= BegingDst && m.Timestamp_R < EndDst)   //Se è in DST
                        {
                            m.Timestamp_R += TimeSpan.FromHours(1);
                        }
                        else if (m.Timestamp_R == EndDst)                           //Se è l'ora di fine DST (ora ambigua)
                        {
                            m.Timestamp_R += TimeSpan.FromSeconds(1);
                        }
                    });
                }
            }
        }

        #endregion

        #region Informazioni sulle misure acquisite (utile per aggiornamento delle TraceMeasures)

        public MeasureDescriptor[] MeasuresAcquired(OutType ot)
        {
            return MeasuresContainer.Where(t => t.Grandezza == ot).ToArray();
        }

        #endregion

        #region Aggregazione delle letture ====================================================================================

        public void UpdateFirstTimeReadIfMinValue(DateTime startComm)
        {
            foreach (var md in MeasuresContainer)
            {
                if (md.FirstTimeRead == DateTime.MinValue)
                {
                    md.FirstTimeRead = startComm;
                }
            }
        }


        protected virtual void ReadingsAggregation(IStrategyResult sr)
        {

            UpdateFirstTimeReadIfMinValue(sr.CommunicationStartTime);

            //Billing ----> SuperDay
            //sr.StTable.AddRange(BuildDataBillings(MeasuresContainer.Where(lettura => IsBillingSample(lettura))));                   //SuperGiornaliero
            sr.Readings.AddRange(BuildBillingReadings(MeasuresContainer.Where(lettura => IsBillingSample(lettura))));               //SuperGiornaliero senza MeterTables

            //Trace ------> SubDay
            sr.Trace.AddRange(BuildMultipleDataTraces(sr.IDTLT, MeasuresContainer.Where(lettura => IsTraceSample(lettura))));              //SubGiornaliero

            //Attenzione! Nei Panasonic c'è la possibilità di processare due volte lo stesso MeasureDescriptor e quindi
            //c'è la possibilità di inserire due volte la stessa Trace o la stessa Reading. Per eliminare le traces doppie
            //avevo inserito la riga sottostante, ma è inutile chiamare la Distinct se non ce ne è bisogno.
            //Per adesso ho spostato la chiamata nel dataManager dei Panasonic perchè questo è il primo caso in cui la  
            //Distinct è necessaria. Se fosse necessaria anche per altri meter potremmo rimetterla qui.
            //sr.Trace = sr.Trace.Distinct(new MeterTraceComparer()).ToList();

            //Measure ----> Day (con estrazione di alcuni totalizzatori che trovano posto nelle curve
            //Giornaliero
            ConvertMeasuresToReadings(sr.IDTLT, MeasuresContainer.Where(lettura => IsDailySample(lettura)), sr.Readings);

            //Aggregatore di fasce per limitazione dell'Export da RetiAMM per il Picco del massimo
            sr.Readings.AddRange(MaxFromRates(MeasuresContainer.Where(lettura => IsMaxFascia(lettura))));
            //Istantanei -> Valori letti al momento della connessione
            sr.Readings.AddRange(ConvertMeasuresToReadings(MeasuresContainer.Where(lettura => IsInstantSample(lettura))));


            if (MeasuresContainerSec != null)
            {
                if (string.IsNullOrEmpty(sr.InternalInfo.KPDR))
                    LoggerManager.Warn("ID {0} - Missing KPDR to populate SingleSamples", sr.IDTLT);
                sr.SamplesList.AddRange(MergeMeasuresInSingleSamples(sr.IDTLT, sr.InternalInfo.KPDR));
            }
        }

        private bool IsBillingSample(MeasureDescriptor md)
        {
            return DataHelper.GetSamplePeriod(md.Grandezza) > TimeSpan.FromDays(1);
        }
        protected bool IsTraceSample(MeasureDescriptor md)
        {
            TimeSpan tsTmp = DataHelper.GetSamplePeriod(md.Grandezza);
            return (tsTmp < TimeSpan.FromDays(1) && tsTmp != TimeSpan.Zero);
        }
        private bool IsDailySample(MeasureDescriptor md)
        {
            return DataHelper.IsDailyMeasure(md.Grandezza);
        }

        static readonly OutType[] NotForInstant = new OutType[] { OutType.Diagnostica };

        private bool IsInstantSample(MeasureDescriptor md)
        {
            if (NotForInstant.Contains(md.Grandezza))    //Filtraggio grandezze non destinate ai valori istantanei
                return false;
            return DataHelper.IsInstantMeasure(md.Grandezza);
        }

        #region Fusione Massimi di Fascia

        static readonly Dictionary<OutType, OutType> MergeRateConverter = new Dictionary<OutType, OutType>() { { OutType.EMaxP_m, OutType.PiccoPotAtt_pf }, { OutType.EMaxPexp_m, OutType.PiccoPotAttExp_pf } };
        private bool IsMaxFascia(MeasureDescriptor md)
        {
            return MergeRateConverter.ContainsKey(md.Grandezza);
        }
        protected List<MeterReading> MaxFromRates(IEnumerable<MeasureDescriptor> md)
        {
            List<MeterReading> result = new List<MeterReading>();
            foreach (var grandezza in md.GroupBy(t => t.Grandezza))
            {
                foreach (var timestamp in grandezza.GroupBy(t => t.Timestamp_R))
                {
                    MeterReading md_temp = new MeterReading()
                    {
                        TariffId = 0,
                        PhysicalQuantity = MergeRateConverter[grandezza.Key],
                        Timestamp = timestamp.Key,
                        Value = timestamp.Max(t => t.Valore),
                        Check = timestamp.Any(t => t.Check == ValidityCheck.Ok) ? ValidityCheck.Ok : ValidityCheck.Null,
                    };
                    result.Add(md_temp);
                }
            }
            return result;
        }

        #endregion

        private static readonly OutType[] InvalidTypeForReadings = new OutType[] { OutType.Parametri };

        protected List<MeterReading> ConvertMeasuresToReadings(IEnumerable<MeasureDescriptor> lmd)
        {
            List<MeterReading> lResult = new List<MeterReading>();
            if (lmd != null)
            {
                foreach (MeasureDescriptor item in lmd)
                {
                    //La misura viene aggiunta alla lista solo se l'OutType non è tra quelli considerati invalidi (ad es. Parametri per la Billing dell'Elettrico)
                    if (!InvalidTypeForReadings.Contains(item.Grandezza))
                        lResult.Add(ConvertMeasureToReading(item));
                }
            }
            return lResult;
        }

        private MeterReading ConvertMeasureToReading(MeasureDescriptor item)
        {
            return new MeterReading() { Timestamp = item.Timestamp_R, PhysicalQuantity = item.Grandezza, Value = item.Valore, Check = item.Check, TariffId = (byte)item.Fascia };
        }
        //------------------- Billing -----------------------------------------------------------------------------------------

        /// <summary>
        /// Costruzione meter readings di fatturazione in base ai dati raccolti con periodo di campionamento superiore al giorno
        /// </summary>
        /// <param name="superDayReading">Le misure raccolte (SuperGiornaliere)</param>
        /// <returns>Lista di readings di fatturazione</returns>
        private List<MeterReading> BuildBillingReadings(IEnumerable<MeasureDescriptor> superDayReading)
        {
            List<MeterReading> lResult = new List<MeterReading>();
            foreach (var dayReads in superDayReading.GroupBy(lettura => lettura.Timestamp_R.Date)) //Il date serve per raccogliere grandezze eventualmente lette (e capionate) in registri diversi che potrebbero avere timestamp leggermente diversi
            {
                List<MeterReading> mt = BuildBillingMeterReadings(dayReads.Key, dayReads);
                if (mt != null)
                    lResult.AddRange(mt);
            }
            return lResult;
        }

        /// <summary>
        /// Costruzione delle tabelle di fatturazione in base ai dati raccolti con periodo di campionamento superiore al giorno
        /// </summary>
        /// <param name="superDayReading">Le misure raccolte (SuperGiornaliere)</param>
        /// <returns>Lista di tabelle di fatturazione</returns>
        //private List<MeterTable> BuildDataBillings(IEnumerable<MeasureDescriptor> superDayReading)
        //{
        //    //Le letture super-giornaliere finiscono nelle relative tabelle di fatturazione
        //    List<MeterTable> lResult = new List<MeterTable>();
        //    //foreach (var dayReads in superDayReading.GroupBy(lettura => GetReferenceDay(lettura.Timestamp_R)))  //Modificato per semplificare il recupero del dayReads.Key (dtRef)
        //    foreach (var dayReads in superDayReading.GroupBy(lettura => lettura.Timestamp_R.Date)) //Il date serve per raccogliere grandezze eventualmente lette (e capionate) in registri diversi che potrebbero avere timestamp leggermente diversi
        //    {
        //        MeterTable mt = BuildBillingTable(dayReads.Key, dayReads);
        //        if (mt != null)
        //            lResult.Add(mt);
        //    }
        //    return lResult;
        //}



        protected virtual List<MeterReading> BuildBillingMeterReadings(DateTime dtRef, IEnumerable<MeasureDescriptor> letture)
        {

            IEnumerable<MeasureDescriptor> vb_pf = letture.Where(q => q.Grandezza == OutType.Tot_Vb_pf);
            IEnumerable<MeasureDescriptor> vm_pf = letture.Where(q => q.Grandezza == OutType.Tot_Vm_pf);

            if (vb_pf.Count() == 0 || vm_pf.Count() == 0)
                return null;

            List<MeterReading> result = new List<MeterReading>();

            result.Add(new MeterReading()
            {
                Value = vb_pf.First().Valore,
                Check = ValidityCheck.Ok,
                //in LET viene salvata come Tot_Vb_g e TLE chiusura mese
                PhysicalQuantity = OutType.Tot_Vb_pf,
                Timestamp = BaseTime.ConvertConventionalToRemoteTime(dtRef)
            });

            result.Add(new MeterReading()
            {
                Value = vm_pf.First().Valore,
                Check = ValidityCheck.Ok,
                //in LET viene salvata come Tot_Vm_g e TLE chiusura mese
                PhysicalQuantity = OutType.Tot_Vm_pf,
                Timestamp = BaseTime.ConvertConventionalToRemoteTime(dtRef)
            });

            return result;
        }

        /// <summary>
        /// Costruzione di una tabella con tutte le misure che fanno riferimento alla data indicata
        /// </summary>
        /// <param name="dtRef">Data di riferiemnto delle letture</param>
        /// <param name="letture">Insieme di tutte le misure riferite alla data indicata</param>
        /// <returns>Tabella di fatturazione</returns>
        //protected virtual MeterTable BuildBillingTable(DateTime dtRef, IEnumerable<MeasureDescriptor> letture)
        //{
        //    return null; // BillingTable rimpiazzata da meter readings
        //    /*
        //    //Creazione tabella standard del GAS, l'elettrico o altri dovranno fare l'override
        //    BillingTable billing = new BillingTable();
        //
        //    //billing.DataS = dtRef; ATTENZIONE dtRef riporta il giorno precedente la lettura (il mese cui fa riferimento è il precedente!)
        //    //billing.DataS = BaseTime.StandardTime(dtRef.AddDays(1)); //Ma le letture in generale vengono etichettate con la data di campionamento //Modificato a seguito della semplificazione introdotta in BuildDataBillings
        //    billing.DataS = BaseTime.ConvertConventionalToRemoteTime(dtRef); //Timestamp di riferimento (la tabella potrebbe essere frutto di raccolta dati tra registri diversi)
        //    billing.Tipo = TipoTable.TableDatiFatt;
        //    billing.Stato = ValidityCheck.Ok;
        //    HashSet<OutType> hsPresences = new HashSet<OutType>();
        //
        //    foreach (var item in letture)
        //    {
        //        switch (item.Grandezza)
        //        {
        //            case OutType.Tot_Vm_pf:
        //                billing.Tot_Vm = item.Valore;
        //                break;
        //            case OutType.Tot_Vme_pf:
        //                billing.Tot_VmAl = item.Valore;
        //                break;
        //            case OutType.Tot_Vb_pf:
        //                billing.Tot_Vb = item.Valore;
        //                break;
        //            case OutType.Tot_Ve_f1:
        //                billing.Tot_VmAl_F1 = item.Valore;
        //                break;
        //            case OutType.Tot_Ve_f2:
        //                billing.Tot_VmAl_F2 = item.Valore;
        //                break;
        //            case OutType.Tot_Ve_f3:
        //                billing.Tot_VmAl_F3 = item.Valore;
        //                break;
        //            case OutType.Tot_Vcor_f1:
        //                billing.Tot_Vb_F1 = item.Valore;
        //                break;
        //            case OutType.Tot_Vcor_f2:
        //                billing.Tot_Vb_F2 = item.Valore;
        //                break;
        //            case OutType.Tot_Vcor_f3:
        //                billing.Tot_Vb_F3 = item.Valore;
        //                break;
        //            default:
        //                continue;
        //        }
        //        hsPresences.Add(item.Grandezza);
        //        billing.Stato = BillingValidity(billing.Stato, item.Check);
        //    }
        //    return (hsPresences.Count == 9) ? billing : null;    //Se qualche campione manca all'appello la richiesta dovrà essere ripetuta
        //    */
        //}

        /// <summary>
        /// Metodo per decidere come varia la validità della tabella al variare della validità dei suoi componenti.
        /// Modo complicato per dire che basta un campione Invalido per invalidare la tabella, quindi basta un Nullo per annullare la tabella, altrimenti è Valida
        /// </summary>
        /// <param name="billingValidity">Validità precedente</param>
        /// <param name="sampleValidity">Validità del campione</param>
        /// <returns>Validità risultante</returns>
        protected ValidityCheck BillingValidity(ValidityCheck CurrentBillingValidity, ValidityCheck sampleValidity)
        {
            switch (sampleValidity)
            {
                case ValidityCheck.Invalid:                     //Basta un invalido per rendere invalida la tabella
                    return ValidityCheck.Invalid;
                case ValidityCheck.Null:                         //Basta un null per rendere null la tabella
                    if (CurrentBillingValidity == ValidityCheck.Ok)     //Ma solo se è valido altrimenti resta come è
                        return ValidityCheck.Null;
                    break;
                case ValidityCheck.Ok:                           //Non cambia nulla
                    break;
                //case ValidityCheck.SkipSavingForBug:             //TODO Che gli faccio?
                //case ValidityCheck.OutOfRange:
                default:
                    break;
            }
            return CurrentBillingValidity;
        }

        //------------------- Measures ----------------------------------------------------------------------------------------

        /// <summary>
        /// Inserimento dei totalizzatori nelle readings
        /// </summary>
        /// <param name="sHeaderLog">Descrizione per log</param>
        /// <param name="readings">Misure disponibili</param>
        /// <param name="lmr">Lista delle misure</param>
        protected virtual void ConvertMeasuresToReadings(string sHeaderLog, IEnumerable<MeasureDescriptor> readings, List<MeterReading> lmr)
        {
            foreach (MeasureDescriptor item in readings)
            {
                lmr.Add(ConvertMeasureToReading(item));
            }

            LoggerManager.Debug($"ID {sHeaderLog} - {readings.Count()} readings converted");
        }

        public List<MeterTrace> BuildMultipleDataTraces(string sHeaderLog, IEnumerable<MeasureDescriptor> subDayReading)
        {
            //Le letture subgiornaliere finiscono nelle relative curve giornaliere
            List<MeterTrace> Result = new List<MeterTrace>();

            if (DataStore?.WitheldTypes?.Count > 0)
            {
                Result.AddRange(DataStore.BuildTraces(subDayReading.Where(t => DataStore.WitheldTypes.Contains(t.Grandezza))));
                subDayReading = subDayReading.Where(t => !DataStore.WitheldTypes.Contains(t.Grandezza));
            }
            Result.AddRange(BuildDataTraces(sHeaderLog, subDayReading));
            return Result;
        }

        /// <summary>
        /// Costruzione (iniziale) delle curve con i campioni sub-giornaleri disponibili
        /// </summary>
        /// <param name="subDayReading">Misure con periodo di campionamento inferiore al giorno</param>
        /// <returns>Lista di Trace (da completare con i totalizzatori)</returns>
        public List<MeterTrace> BuildDataTraces(string sHeaderLog, IEnumerable<MeasureDescriptor> subDayReading)
        {
            //Le letture subgiornaliere finiscono nelle relative curve giornaliere
            List<MeterTrace> lResult = new List<MeterTrace>();

            foreach (var day in subDayReading.GroupBy(lettura => GetReferenceDay(lettura.Timestamp_R)))
            {
                if (day.Key == DateTime.MinValue || day.Key == DateTime.MaxValue)
                {
                    LoggerManager.Warn($"ID {sHeaderLog} - Found DateTime out of synch, skipping data");
                }
                else
                {
                    bool bTraceInDST = BaseTime.DstConventionalDay(day.Key);
                    foreach (var grandezza in day.GroupBy(lettura => lettura.Grandezza))
                    {
                        MeterTrace mt = BuildMeterTraceForAFullDay(grandezza.Key, day.Key, bTraceInDST);
                        lResult.Add(mt);

                        TimeSpan periodo = DataHelper.GetSamplePeriod(grandezza.Key);
                        //PrintForDebug(grandezza);
                        mt.TraceReadingTime = DateTime.MinValue;
                        foreach (var item in grandezza)
                        {
                            //int n = GetTraceSlot(item.Timestamp_R, periodo, bTraceInDST);
                            int n = GetBaseTraceSlot(item.Timestamp_R, periodo);
                            if (n < 0 || n >= mt.Check.Length)
                            {
                                LoggerManager.Warn("ID {0} - No space for timestamp {1} in {2} trace", sHeaderLog, item.Timestamp_R, grandezza.Key);
                            }
                            else
                            {
                                Insert(item, mt, n, sHeaderLog, periodo);
                                if (mt.TraceReadingTime < item.FirstTimeRead)
                                    mt.TraceReadingTime = item.FirstTimeRead;
                            }
                        }
                        //Nel giorno di inizio DST il campione dell'ora che non esiste DEVE essere invalido!
                        FixDstStartInvalid(mt);
                    }
                }
            }
            //Particolarità: le curve di Tot_Vm_h generano curve di Qm_1h
            lResult.AddRange(FlowGeneration(lResult.Where(t => t.PhysicalQuantity == OutType.Tot_Vm_h)));
            return lResult;
        }

        //Vale solo per trace orarie!!!
        private IEnumerable<MeterTrace> FlowGeneration(IEnumerable<MeterTrace> totVmTraces)
        {
            List<MeterTrace> lNew = new List<MeterTrace>();
            foreach (MeterTrace mt in totVmTraces)
            {
                MeterTrace mtQm = new MeterTrace()
                {
                    PhysicalQuantity = OutType.Qm_1h,
                    ReferenceDate = mt.ReferenceDate,
                    Check = Enumerable.Repeat(ValidityCheck.Null, mt.Check.Length).ToArray(),
                    Values = new double[25],
                    TariffId = new byte[25],
                    TraceReadingTime = mt.TraceReadingTime
                };
                //Per semplicità calcolo tutti i campioni come se fosse un giorno di 24 campioni
                //Calcolo del primo campione
                if (mt.Check[0] == ValidityCheck.Ok)
                {
                    //Per popolare il primo valore della trace devo trovare l'ultimo totalizzatore del giorno precedente (che è sempre quello di posto 23)
                    DateTime prevDay = mt.ReferenceDate.AddDays(-1);
                    MeterTrace prevTrace = totVmTraces.FirstOrDefault(t => t.ReferenceDate == prevDay);
                    if (prevTrace?.Check[23] == ValidityCheck.Ok)
                    {
                        mtQm.Check[0] = ValidityCheck.Ok;
                        mtQm.Values[0] = (mt.Values[0] * 1000 - prevTrace.Values[23] * 1000) / 1000.0; //Faccio questa operazione strana per evitare troppi decimali
                    }
                }
                //Calcolo dei rimanenti 23
                for (int i = 1; i < 24; i++)
                {
                    if (mt.Check[i - 1] == ValidityCheck.Ok && mt.Check[i] == ValidityCheck.Ok)
                    {
                        mtQm.Check[i] = ValidityCheck.Ok;
                        mtQm.Values[i] = (mt.Values[i] * 1000 - mt.Values[i - 1] * 1000) / 1000.0; //Faccio questa operazione strana per evitare troppi decimali
                    }
                }
                AdjustForDst(mt, mtQm);
                lNew.Add(mtQm);
            }
            //ritorno solo le MeterTrace che hanno almeno un campo valido
            return lNew.Where(t => t.Check.Any(c => c == ValidityCheck.Ok));
        }

        /// <summary>
        /// Corregge la curva di consumi per i giorni di cambio DST
        /// </summary>
        /// <param name="mt">Curva di totalizzatori</param>
        /// <param name="mtQm">Curva di consumi da accomodare</param>
        private void AdjustForDst(MeterTrace mt, MeterTrace mtQm)
        {
            (DateTime? BeginDst, DateTime? EndDst) = BaseTime.Remote.GetCachedDaylightTransitionForYear(mt.ReferenceDate.Year);

            //Se non esiste il DST non devo fare nulla
            if (!BeginDst.HasValue && !EndDst.HasValue)
                return;

            //A questo punto controllo se è la curva di un giorno da 23 campioni
            DateTime beginDSTconv = BaseTime.ConvertRemoteToConventionalTime(BeginDst.Value);
            if (beginDSTconv.Date == mt.ReferenceDate)
            {
                //Il campione dell'ora inesistente deve essere annullato e devo aggiornare il valore successivo
                int x = beginDSTconv.TimeOfDay.Hours - 1;  //2 in italia per l'acqua, potrebbe creare problemi se l'ora legale scattasse alle 1
                mtQm.Check[x] = ValidityCheck.Null;
                mtQm.Values[x] = 0;
                if (mt.Check[x - 1] == ValidityCheck.Ok && mt.Check[x + 1] == ValidityCheck.Ok)
                {
                    mtQm.Check[x + 1] = ValidityCheck.Ok;
                    mtQm.Values[x + 1] = (mt.Values[x + 1] * 1000 - mt.Values[x - 1] * 1000) / 1000.0; //Faccio questa operazione strana per evitare troppi decimali
                }
            }

            //E a questo punto controllo se è la curva di un giorno da 25 campioni
            DateTime EndDstConv = BaseTime.ConvertRemoteToConventionalTime(EndDst.Value);
            if (EndDstConv.Date == mt.ReferenceDate)
            {
                //I due campioni adiacenti all'ora extra devono essere aggiornati
                int x = EndDstConv.TimeOfDay.Hours;  //3 in italia per l'acqua
                //Primo campione da accomodare
                if (mt.Check[24] == ValidityCheck.Ok && mt.Check[x] == ValidityCheck.Ok)
                {
                    mtQm.Check[24] = ValidityCheck.Ok;
                    mtQm.Values[24] = (mt.Values[24] * 1000 - mt.Values[x] * 1000) / 1000.0; //Faccio questa operazione strana per evitare troppi decimali
                }
                else
                {
                    mtQm.Check[24] = ValidityCheck.Null;
                    mtQm.Values[24] = 0;
                }
                //Secondo campione da accomodare
                if (mt.Check[x + 1] == ValidityCheck.Ok && mt.Check[24] == ValidityCheck.Ok)
                {
                    mtQm.Check[x + 1] = ValidityCheck.Ok;
                    mtQm.Values[x + 1] = (mt.Values[x + 1] * 1000 - mt.Values[24] * 1000) / 1000.0; //Faccio questa operazione strana per evitare troppi decimali
                }
                else
                {
                    mtQm.Check[x + 1] = ValidityCheck.Null;
                    mtQm.Values[x + 1] = 0;
                }
            }
        }


        private void Insert(MeasureDescriptor item, MeterTrace mt, int n, string sHeaderLog, TimeSpan periodo)
        {
            if (mt.Check[n] != ValidityCheck.Null)
            {   // Attenzione!! le date ambigue vanno dalle 02:00 alle 02:59:59 quindi il Timestamp delle 3 non viene riconosciuto ambiguo (invece negli elettrici abbiamo due timestamp 03:00 il secondo dei quali va portato in posizione 99)
                if (BaseTime.Remote.IsAmbiguousTime(item.Timestamp_R) || BaseTime.Remote.IsAmbiguousTime(item.Timestamp_R.AddSeconds(-1)))
                {
                    LoggerManager.Debug("ID {0} - Detected ambiguous time measure already present {1} at {2}", sHeaderLog, item.Grandezza, item.Timestamp_R);
                    //TimeSpan EndOfDST = GetTransitionInfo(GetDstAdjustment(BaseTime.Remote, item.Timestamp_R.Year).DaylightTransitionEnd, item.Timestamp_R.Year).TimeOfDay;
                    //TimeSpan EndOfDST = BaseTime.Remote.GetAdjustmentRuleForYear(item.Timestamp_R.Year).GetDaylightTransitionEndForYear(item.Timestamp_R.Year).TimeOfDay;
                    (DateTime? _, DateTime? b) = BaseTime.Remote.GetCachedDaylightTransitionForYear(item.Timestamp_R.Year);
                    TimeSpan EndOfDST = b.HasValue ? b.Value.TimeOfDay : TimeSpan.Zero;
                    int Delta = (mt.Check.Length - (int)((EndOfDST - BaseTime.OFG).Ticks / periodo.Ticks) + 1) % mt.Check.Length;
                    n += Compensate(Delta);
                    //int Delta = mt.Check.Length - GetBaseTraceSlot(item.Timestamp_R.Date + EndOfDST, periodo) - 1;
                    //n += Delta;

                }
                if (mt.Check[n] != ValidityCheck.Null)
                    LoggerManager.Debug("ID {0} - Detected measure already present {1} at {2}", sHeaderLog, item.Grandezza, item.Timestamp_R); //, item.Valore, mt.Valori[n]);
            }
            Insert(item, mt, n);
        }

        protected virtual void Insert(MeasureDescriptor item, MeterTrace mt, int n)
        {
            mt.Check[n] = item.Check;
            mt.Values[n] = item.Valore;
        }

        /// <summary>
        /// Funzione di debug per stampare nel log le misure acquisite
        /// </summary>
        /// <param name="grandezza"></param>
        protected void PrintForDebug(IGrouping<OutType, MeasureDescriptor> grandezza)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine();
            sb.Append("PhysicalQuantity:" + grandezza.Key.ToString());
            sb.AppendLine();
            int pp = 0;
            sb.Append(string.Format("{0,-5} {1,-25} {2,-10} ", "Index", "Timestamp", "Valore"));
            sb.AppendLine();
            foreach (var iten in grandezza)
            {
                sb.Append(string.Format("{0,-5} {1,-25} {2,-10} ", pp.ToString(), iten.Timestamp_R.ToString(), iten.Valore.ToString()));
                sb.AppendLine();
                pp++;
            }
            string result = sb.ToString();
            LoggerManager.Debug(result);
        }

        protected virtual int Compensate(int delta)
        {
            return delta;
        }

        protected virtual bool FixDstStartInvalid(MeterTrace mt)
        {
            //Occorre calcolare il giorno di inizio DST per ogni singolo Device perché potrebbe essere su una Time Zone diversa
            int year = mt.ReferenceDate.Year;
            //TimeZoneInfo.AdjustmentRule adjRule = BaseTime.Remote.GetAdjustmentRuleForYear(year);
            //if (adjRule == null)
            //    return false;
            //DateTime DstStart = adjRule.GetDaylightTransitionStartForYear(year);

            (DateTime? DstStart, DateTime? _) = BaseTime.Remote.GetCachedDaylightTransitionForYear(year);
            if (DstStart.HasValue)
            {

                DateTime DstStartConventionalDay = BaseTime.ConvertRemoteToConventionalTime(DstStart.Value).Date;
                if (mt.ReferenceDate.Date != DstStartConventionalDay)
                    return false;

                //Calcolo dello/degli slot per forzatura
                double dBaseSlot = DstStart.Value.TimeOfDay.TotalHours - BaseTime.OFG.TotalHours; //uso il double nella speranza che possa aiutare nel caso di campionamenti suborari in zone con DST non nell'ora piena
                if (dBaseSlot < 0)
                    dBaseSlot += 24;
                int nSamplesPerHour = mt.Check.Length / 25;
                int iStartNullSlot = 24 * nSamplesPerHour - (int)((24.0 - dBaseSlot) * nSamplesPerHour);
                for (int i = 0; i < nSamplesPerHour; i++)
                    mt.Check[iStartNullSlot + i] = ValidityCheck.Null; //22-11-2017 Si è scelto di marcare i dati mancanti tra le 2 e le 3 come null e non invalid. Questo perchè invalid è riservato a misure che il meter riconosce affette da errore, in questo caso semplicemente non ci sono.
                return true;
            }
            else
                return false; //Non c'è il DST per questo anno, non devo fare nulla
        }

        //private static TimeZoneInfo.AdjustmentRule GetDstAdjustment(TimeZoneInfo tzi, int year)
        //{
        //    TimeZoneInfo.AdjustmentRule[] adjustments = tzi.GetAdjustmentRules();
        //    // Iterate adjustment rules for time zone 
        //    foreach (TimeZoneInfo.AdjustmentRule adjustment in adjustments)
        //    {
        //        // Determine if this adjustment rule covers year desired 
        //        if (adjustment.DateStart.Year <= year && adjustment.DateEnd.Year >= year)
        //            return adjustment;
        //    }
        //    return null;
        //}
        //private static DateTime GetTransitionInfo(TimeZoneInfo.TransitionTime transition, int year)
        //{
        //    // For non-fixed date rules, get local calendar
        //    System.Globalization.Calendar cal = System.Globalization.CultureInfo.CurrentCulture.Calendar;
        //    // Get first day of week for transition 
        //    // For example, the 3rd week starts no earlier than the 15th of the month 
        //    int startOfWeek = transition.Week * 7 - 6;
        //    // What day of the week does the month start on? 
        //    int firstDayOfWeek = (int)cal.GetDayOfWeek(new DateTime(year, transition.Month, 1));
        //    // Determine how much start date has to be adjusted 
        //    int transitionDay;
        //    int changeDayOfWeek = (int)transition.DayOfWeek;

        //    if (firstDayOfWeek <= changeDayOfWeek)
        //        transitionDay = startOfWeek + (changeDayOfWeek - firstDayOfWeek);
        //    else
        //        transitionDay = startOfWeek + (7 - firstDayOfWeek + changeDayOfWeek);

        //    // Adjust for months with no fifth week 
        //    if (transitionDay > cal.GetDaysInMonth(year, transition.Month))
        //        transitionDay -= 7;

        //    return new DateTime(year, transition.Month, transitionDay) + transition.TimeOfDay.TimeOfDay;
        //}

        //private void SelectSet(MeasureDescriptor md, MeterTrace mt, int n)
        //{
        //    if (mt.Check[n] != ValidityCheck.Ok)
        //    {
        //        mt.Check[n] = md.Check;
        //        mt.Valori[n] = md.Valore;
        //        return;
        //    }
        //    if (md.Check == ValidityCheck.Ok)
        //    {
        //        //In questo caso sono entrambi validi, dovrebbero essere uguali o, al limite, uno potrebbe valere 0: pendo il maggiore
        //        if (mt.Valori[n] < md.Valore)
        //            mt.Valori[n] = md.Valore;
        //    }
        //}

        ///// <summary>
        ///// Indicatore dello slot della trace in cui memorizzre il valore misurato ad un determinato istante
        ///// </summary>
        ///// <param name="Timestamp">Istante della misura</param>
        ///// <param name="periodo">Periodo di campionamneto della misura</param>
        ///// <param name="bActiveDST">Indicatore di giorno convenzionale iniziato in regime di DST</param>
        ///// <returns></returns>
        //private int GetTraceSlot(DateTime Timestamp, TimeSpan periodo, bool bActiveDST)
        //{
        //    return GetBaseTraceSlot(Timestamp, periodo) + FixForDST(Timestamp, bActiveDST, periodo); //IsDaylightSavingTime da usare sul TimeZoneInfo.Remote TODO
        //}

        ///// <summary>
        ///// Nel giorno della doppia ora occorre incrementare lo slot per gli orari dopo lo shift
        ///// Mentre il primo campione del regime DST deve essere arretrato di un periodo
        ///// </summary>
        ///// <param name="Timestamp">Istante della misura</param>
        ///// <param name="bDayWithDST">Indicazione se la curva (il giorno) è in regime DST</param>
        ///// <param name="periodo">Periodo di campionamento</param>
        ///// <returns>Indicazione del numero di slot di cui shiftare rispetto alla normalità</returns>
        ///// <remarks>
        ///// Questo è un punto crtico: ogni apparato si comporta in maniera diversa.
        ///// Il codice seguente prevede il caso standard in cui l'ora del cambio non dovrebbe esistere
        ///// ed i valori vengono assegnati all'ora seguente (ad es. i consumi avvenuti tra le 1.00 e le 2.00
        ///// vengono registrati con timestamp delle 3.00 perché le 2.00 non esistono
        ///// </remarks>
        //protected virtual int FixForDST(DateTime Timestamp, bool bDayWithDST, TimeSpan periodo)
        //{
        //    bool bTimeWithDST = BaseTime.IsRemoteDst(Timestamp);
        //    if (!bTimeWithDST && bDayWithDST)
        //        return (int)(TimeSpan.FromHours(1).Ticks / periodo.Ticks);      //Slot senza ora legale per Trace in ora legale (Basato su Delta = 1 ora)
        //    if (BaseTime.dtFirstDSTShift == Timestamp)
        //        return -(int)(TimeSpan.FromHours(1).Ticks / periodo.Ticks);     //Arretramento delprimo campione in ora legale (Basato su Delta = 1 ora)
        //    return 0;
        //}

        /// <summary>
        /// Calcolo dello slot di pertinenza rispetto ad un determianto periodo di campionamento
        /// </summary>
        /// <param name="cv">Orario di cui ricavare lo slot nella curva</param>
        /// <param name="periodo">Periodo di campionamento (sottomultiplo del giorno!!!)</param>
        /// <returns>Numero di slot (0 based)</returns>
        private int GetBaseTraceSlot(DateTime dt, TimeSpan periodo)
        {
            TimeSpan ts = new TimeSpan(BaseTime.ConvertRemoteToConventionalTime(dt).TimeOfDay.Ticks + periodo.Ticks / 2);
            if (ts.Ticks <= periodo.Ticks)
                ts = TimeSpan.FromDays(1);
            return (int)(ts.Ticks / periodo.Ticks) - 1;       //Periodo sottomultiplo di un giorno!!!!
        }

        public void ClearMeasuresContainer()
        {
            MeasuresContainer.Clear();
        }

        public void ClearMeasuresContainer(MeasureDescriptor md, IEnumerable<OutType> sisters)
        {
            HashSet<OutType> grandezze = new HashSet<OutType>(sisters);
            MeasuresContainer.Remove(md);
            MeasuresContainer.RemoveAll(t => grandezze.Contains(t.Grandezza) && (t.Timestamp_R == md.Timestamp_R || DeviceParameters.IsBillingMeasure(t.Grandezza) && t.Timestamp_R.Month == md.Timestamp_R.Month));
        }

        public void ClearMeasuresContainer(MeasureDescriptor md)
        {
            MeasuresContainer.Remove(md);
        }

        //------------------- SingleSamples ------------------------------------------------------------------------

        // Questo sostituisce il vecchio metodo di costruzione della CTV sulla base dei dati 
        // contenuti in un MeasureContainer. Ma l'estrazione di un MeasureContainer è uguale a quella di un SingleSemple.
        // Ha ancora senso passare per il MeasureContainer?

        /// <summary>
        /// Questo sostituisce il vecchio metodo di costruzione della CTV sulla base dei dati 
        /// contenuti in un MeasureContainer.
        /// </summary>
        /// <param name="idtlt"></param>
        /// <param name="kpdr"></param>
        /// <returns></returns>
        List<SingleSample> MergeMeasuresInSingleSamples(string idtlt, string kpdr)
        {
            List<SingleSample> result = new List<SingleSample>();
            DateTime adesso = DateTime.Now;
            foreach (MeasureDescriptor md in MeasuresContainerSec)
            {
                SingleSample ss = new SingleSample();
                ss.TimeStamp = md.Timestamp_R; //md.timestamp_R è la data di campionamento e non la data di lettura 
                ss.PhysicalQuantity = md.Grandezza;
                ss.Value = md.Valore;
            }
            MeasuresContainerSec = null;    //Non serve più, forse così posso anticipare il rilascio delle risorse
            return result;
        }

        #endregion

        #region Creazione strutture di default per i DBases ===================================================================

        /// <summary>
        /// Preparazione della trace per ospitare i campioni rilevati
        /// </summary>
        /// <param name="ot"></param>
        /// <param name="day">Il giorno per cui è richiesta la trace</param>
        /// <param name="bIsDST">Ora legale attiva sul primo campione</param>
        /// <returns>La meter trace da riempire</returns>
        /// <remarks>La base della trace è l'OFG quindi i campioni che vi troveranno posto potrebbero essere stati rilevati in due giorni diversi</remarks>
        private MeterTrace BuildMeterTraceForAFullDay(OutType ot, DateTime day, bool bIsDST)
        {
            //Il period è recuperabile dall'ultimo carattere dell parametro OutType
            DataHelper.Period period;
            int measureCount;
            string nomeParametro = ot.ToString();

            if (nomeParametro.EndsWith("_15"))
            {
                period = DataHelper.Period.QuarterHour;
                measureCount = 100;
            }
            else if (nomeParametro.EndsWith("_h") || nomeParametro.EndsWith("_1h"))
            {
                period = DataHelper.Period.Hour;
                measureCount = 25;
            }
            else
                throw new Exception("OutType '" + nomeParametro + "' non previsto per una trace");

            //TODO: verificare tutti i valori
            MeterTrace mt = new MeterTrace();
            mt.TraceReadingTime = DateTime.Now;
            mt.SummerTime = bIsDST;
            mt.Period = (byte)period;
            mt.ReferenceDate = day.Date;
            mt.ForceWriting = ForceMerge(mt.ReferenceDate);
            mt.PhysicalQuantity = ot;
            mt.Check = new ValidityCheck[measureCount];
            for (int i = 0; i < measureCount; i++)
                mt.Check[i] = ValidityCheck.Null;

            mt.TariffId = new byte[measureCount];
            mt.Values = new double[measureCount];
            return mt;
        }

        public virtual bool ForceMerge(DateTime dt)
        {
            return false;
        }

        #endregion

        public DateTime GetLatestTimestampForSample(OutType ot)
        {
            if (!MeasuresContainer.Any(r => r.Grandezza == ot))
                return DateTime.MinValue;
            return MeasuresContainer.Where(r => r.Grandezza == ot).Max(t => t.Timestamp_R);
        }
        public DateTime GetLatestNotNullTimestampForSample(OutType ot)
        {
            if (!MeasuresContainer.Any(r => r.Check != ValidityCheck.Null && r.Grandezza == ot))
                return DateTime.MinValue;
            return MeasuresContainer.Where(r => r.Check != ValidityCheck.Null && r.Grandezza == ot).Max(t => t.Timestamp_R);
        }
    }
}
