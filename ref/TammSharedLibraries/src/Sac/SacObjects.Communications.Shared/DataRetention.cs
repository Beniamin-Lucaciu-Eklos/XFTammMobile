using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class DataRetention
    {
        /// <summary>
        /// Gestisce l'archiviazione verso l'esterno (Redis o altro)
        /// </summary>
        readonly IDataStore Store;

        /// <summary>
        /// Idtlt del meter
        /// </summary>
        readonly string Id;

        /// <summary>
        /// Determina per quanti giorni dalla lettura i dati permangono su Redis
        /// </summary>
        readonly int TTL_DAYS;

        /// <summary>
        /// Indica se il meter gestisce il cambio ora legale per cui ci aspettiamo curve di 23 e 25 campioni per le orarie
        /// e 92 e 100 per le quartorarie
        /// </summary>
        readonly bool UseDST;

        /// <summary>
        /// Indica il giorno di inizio dell'ora legale dell'anno in corso. Viene popolato ed è significativo solo in caso in cui UseDST = true
        /// </summary>
        private readonly DateTime? StartDst = null;

        /// <summary>
        /// Indica il giorno di fine dell'ora legale dell'anno in corso. Viene popolato ed è significativo solo in caso in cui UseDST = true
        /// </summary>
        private readonly DateTime? EndDst = null;

        /// <summary>
        /// Contiene le misure fornite dal meter (totalizzatori o consumi)
        /// </summary>
        List<MeasureDescriptor> Container;

        public delegate List<MeterTrace> TraceBuilding(string Id, IEnumerable<MeasureDescriptor> SubDayReading);

        readonly TraceBuilding BuildDataTraces;

        public readonly ReadOnlyCollection<OutType> WitheldTypes;

        private readonly int IncompleteDaysToRemove; // Numero di giorni da considerare per la rimozione delle curve incomplete (default 1, ovvero l'ultimo giorno)
        private const int DEFAULTINCOMPLETEDAYSTOREMOVE = 1; // Valore di default per IncompleteDaysToRemove

        public bool ReportLastIncompleteTrace { get; set; } = false; //Indica se vogliamo restituire anche l'ultima curva incompleta (quella che non ha 24 campioni per le orarie o 96 per le quartorarie)

        public DataRetention(string Idtlt, int TTL, TimeZoneHelper timeZone, TraceBuilding Builder, IDataStore DataStore, params OutType[] witheldTypes)
            : this(Idtlt, TTL, timeZone, Builder, DEFAULTINCOMPLETEDAYSTOREMOVE, DataStore, witheldTypes ?? new OutType[0])
        { }

        public DataRetention(string Idtlt, int TTL, TimeZoneHelper timeZone, TraceBuilding Builder, int incompleteDaysToRemove, IDataStore DataStore, params OutType[] witheldTypes)
        { 
            Container = new List<MeasureDescriptor>();
            Id = Idtlt;
            Store = DataStore;
            TTL_DAYS = TTL;
            UseDST = timeZone.Remote.SupportsDaylightSavingTime;
            BuildDataTraces = Builder;
            IncompleteDaysToRemove = incompleteDaysToRemove;  // Clyde
            //WitheldTypes = new ReadOnlyCollection<OutType>(witheldTypes ?? new OutType[0]);
            WitheldTypes = new ReadOnlyCollection<OutType>(witheldTypes);

            //Se il device gestisce il DST, allora calcolo inizio e fine del periodo di ora legale.
            //Lo faccio nel costruttore, così non dovrò più farlo
            if (UseDST)
            {
                //Occorre calcolare il giorno di inizio e fine DST per ogni singolo Device perché potrebbe essere su una Time Zone diversa
                //int Year = DateTime.Today.Year;  //*!* Questa istruzione crea un problema con l'esecuzione di test che usano vecchie trame (datate con un anno precedente)
                //TimeZoneInfo.AdjustmentRule adjRule = timeZone.Remote.GetAdjustmentRuleForYear(Year);
                //if (adjRule != null)
                //{
                //    StartDst = adjRule.GetDaylightTransitionStartForYear(Year);
                //    EndDst = adjRule.GetDaylightTransitionEndForYear(Year);
                //}
                (StartDst, EndDst) = timeZone.Remote.GetCachedDaylightTransitionForYear(DateTime.Today.Year);
            }
        }

        #region Metodi di lettura e scrittura verso esterno (Redis o altro)

        private bool WriteStore(List<MeasureDescriptor> x = null)
        {
            Store.DelStore(Id);
            if (x is null)
                LoggerManager.Warn($"WriteStore: List is null for Id {Id}");
            return Store.WriteStore(Id, x ?? Container);
        }

        /// <summary>
        /// Solo test, non usare
        /// </summary>
        /// <param name="Lmr"></param>
        /// <returns></returns>
        public bool WriteStore_Test(List<MeasureDescriptor> Lmr)
        {
            return Store.WriteStore(Id, Lmr);
        }

        private void ReadStore()
        {
            List<MeasureDescriptor> Lmd = Store.ReadStore(Id);
            if (Lmd != null)
            {
                Container = Container.Union(Lmd).ToList();
            }
        }

        private List<MeasureDescriptor> MergeStore(IEnumerable<MeasureDescriptor> lmr)
        {
            List<MeasureDescriptor> Lmd = Store.ReadStore(Id) ?? new List<MeasureDescriptor>();
            return lmr?.Union(Lmd).ToList() ?? Lmd;
        }

        #endregion

        #region Metodi pubblici

        /// <summary>
        /// Aggiunge la misura ricevuta dal campo
        /// </summary>
        /// <param name="Reading"></param>
        public void Insert(MeasureDescriptor Reading)
        {
            Container.Add(Reading);
        }

        /// <summary>
        /// Svuota il Container per evitare che il processamento di altri pacchetti crei risultati
        /// inattesi in caso di riprocessamento e test
        /// </summary>
        public void Clear()
        {
            Container.Clear();
        }

        /// <summary>
        /// Restituisce la più recente misura presente con time = ofg (quindi giornaliera)
        /// </summary>
        /// <param name="Type"></param>
        /// <param name="ofg"></param>
        /// <returns></returns>
        public MeasureDescriptor GetMostRecentDaily(OutType Type, TimeSpan Ofg)
        {
            try
            {
                //Se ce ne sono più di uno prendo il più recente
                //return Container.Where(t => t.Grandezza == Type && t.Timestamp_R.TimeOfDay == Ofg).OrderBy(t=>t.Timestamp_R).OrderByDescending(t => t.Timestamp_R).FirstOrDefault();

                //Corrisponde ad un MinBy di .Net6
                //Ha il vantaggio di non ordinare tutto l'elenco ma prendere solo l'elemento che contiene il campo minore (se ce ne fossero più di uno prende il primo perchè ho un '>', con '>=' prenderei l'ultimo)
                return GetDailies(Type, Ofg).Aggregate((v, x) => v == null || x.Timestamp_R > (v?.Timestamp_R ?? DateTime.MinValue) ? x : v);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Restituisce le misure presenti di vari giorni con lo stesso orario
        /// </summary>
        /// <param name="Type"></param>
        /// <param name="ofg"></param>
        /// <returns></returns>
        public IEnumerable<MeasureDescriptor> GetDailies(OutType type, TimeSpan timeOfDay)
        {
            return Container.Where(t => t.Grandezza == type && t.Timestamp_R.TimeOfDay == timeOfDay);
        }

        public List<MeterTrace> BuildTrace(OutType TypeIn, bool GetLastIncompleteTrace)
        {
            return BuildTrace(TypeIn, TypeIn, GetLastIncompleteTrace);
        }

        public List<MeterTrace> BuildTrace(OutType TypeIn, OutType TypeOut, bool GetLastIncompleteTrace)
        {
            //Leggo i valori salvati su Redis acquisiti con le comunicazioni precedenti 
            //Le eventuali misure doppie sono state cancellate
            ReadStore();

            List<MeterTrace> Completed = BuildDataTraces(Id, GetSubDayReadings(TypeIn, TypeOut));
            if (!GetLastIncompleteTrace)
                CleanLastDay(Completed);

            //Cancello tutti i valori che sono "scaduti" 
            DateTime LastTimeStamp = DateTime.Now.Date - TimeSpan.FromDays(TTL_DAYS);
            Container.RemoveAll(t => t.FirstTimeRead < LastTimeStamp && t.Grandezza == TypeIn);

            //Aggiorno Redis
            WriteStore();

            return Completed;
        }

        #endregion

        #region Per uso interno al MeasureStorage

        public List<MeterTrace> BuildTraces(IEnumerable<MeasureDescriptor> md)
        {
            //Leggo i valori salvati su Redis acquisiti con le comunicazioni precedenti 
            //Le eventuali misure doppie sono state cancellate
            List<MeasureDescriptor> LocalStore = MergeStore(md);

            List<MeterTrace> Result = new List<MeterTrace>();
            foreach (var gruppo in LocalStore.GroupBy(t => t.Grandezza))
            {
                List<MeterTrace> SameTypeTrace = BuildDataTraces(Id, gruppo);
                if (!ReportLastIncompleteTrace)
                    CleanLastDay(SameTypeTrace);
                Result.AddRange(SameTypeTrace);
            }

            //Cancello tutti i valori che sono "scaduti" 
            DateTime LastTimeStamp = DateTime.Now.Date - TimeSpan.FromDays(TTL_DAYS);
            LocalStore.RemoveAll(t => t.FirstTimeRead < LastTimeStamp);  //Cancello gli scaduti, di qualunque tipo siano

            //Aggiorno Redis
            WriteStore(LocalStore);

            return Result;
        }


        #endregion

        #region metodi interni

        /// <summary>
        /// Prepara le SubDayReadings e le rende disponibili
        /// Se TypeIn e TypeOut coincidono non devo fare trasformazioni (solo ordinamento) altrimenti devo 
        /// preparare una lista di TypeOut a partire da TypeIn (in genere convertire totalizzatori in portate)
        /// </summary>
        /// <param name="TypeIn"></param>
        /// <param name="TypeOut"></param>
        private List<MeasureDescriptor> GetSubDayReadings(OutType TypeIn, OutType TypeOut)
        {
            IEnumerable<MeasureDescriptor> result = Container.Where(t => t.Grandezza == TypeIn).OrderBy(t => t.Timestamp_R);
            if (TypeIn != TypeOut)
            {
                //Ipotizzo in questo caso che l'InputType sia un Totalizzatore e l'Output Type un consumo quindi procedo con una differenza tra due elementi successivi
                TimeSpan Period = DataHelper.GetSamplePeriod(TypeIn);
                result = Enumerable.Zip(result, result.Skip(1), (a, b) => CreateDemand(a, b, Period, TypeOut)).Where(t => t != null);
            }
            return result.ToList();
        }

        private MeasureDescriptor CreateDemand(MeasureDescriptor Mr1, MeasureDescriptor Mr2, TimeSpan Period, OutType Type)
        {
            //Controllo che i 2 timestamp siano distanziati correttamente altrimenti non inserisco niente e rimarrà il buco
            //Il controllo va un po' rilassato, non serve sia esattamente Period, va bene anche se è minore così possiamo gestire il fine DST
            //Il giorno d'inizio DST il campione delle 02:00 non c'è quindi occorre gestire la distanza di 2 ore tra quello dell'01:00 e quello delle 03:00

            if (TimeSpan.FromTicks(Mr2.Timestamp_R.Ticks) - TimeSpan.FromTicks(Mr1.Timestamp_R.Ticks) <= Period)
            {
                return new MeasureDescriptor()
                {
                    Timestamp_R = Mr2.Timestamp_R,
                    Valore = Math.Round(Mr2.Valore - Mr1.Valore, 5),
                    Grandezza = Type,
                    Check = (Mr1.Check == ValidityCheck.Ok && Mr2.Check == ValidityCheck.Ok) ? ValidityCheck.Ok : ValidityCheck.Invalid
                };
            }
            else
            {
                //Controllo se il giorno è l'inizio DST
                if (StartDst.Value.Date == Mr2.Timestamp_R.Date && Mr2.Timestamp_R.Hour == 3)
                {
                    if (TimeSpan.FromTicks(Mr2.Timestamp_R.Ticks) - TimeSpan.FromTicks(Mr1.Timestamp_R.Ticks) == TimeSpan.FromHours(2))
                        return new MeasureDescriptor()
                        {
                            Timestamp_R = Mr2.Timestamp_R,  
                            Valore = Math.Round(Mr2.Valore - Mr1.Valore, 5),
                            Grandezza = Type,
                            Check = (Mr1.Check == ValidityCheck.Ok && Mr2.Check == ValidityCheck.Ok) ? ValidityCheck.Ok : ValidityCheck.Invalid
                        };
                }
            }
            return null;
        }


        /// <summary>
        /// Restituisce una lista di date da "pulire" (ovvero da considerare per la rimozione delle curve incomplete).
        /// Se l'ultimo MeterTrace contiene un solo valore valido, restituisce le ultime due date distinte (in ordine decrescente).
        /// Altrimenti restituisce solo la data più recente.
        /// </summary>
        /// <param name = "Ltr" > Lista di MeterTrace da analizzare</param>
        /// <returns>Lista di date da pulire</returns>
        /// <summary>
        private List<DateTime> GetDaysToClean(List<MeterTrace> traces)
        {
            IOrderedEnumerable<DateTime> orderedDates = traces
                .Select(t => t.ReferenceDate)
                .Distinct()
                .OrderByDescending(d => d);

                DateTime maxDate = orderedDates.First();
                MeterTrace lastTrace = traces.First(t => t.ReferenceDate == maxDate);
                int validCount = lastTrace.Check.Count(c => c != ValidityCheck.Null);

            return (validCount == 1)
                 ? orderedDates.Take(IncompleteDaysToRemove).ToList()
                 : new List<DateTime> { maxDate };
        }


        //Attenzione, la pulizia avviene in base ai ReferenceDate più recenti indipendentemente dal PhysicalQuantity
        private void CleanLastDay(List<MeterTrace> Ltr)
        {

            if (Ltr.Count > 0)
            {
                // Ritorna i giorni da controllare, (1 o 2 a seconda dei casi)
                List<DateTime> orderedDates = GetDaysToClean(Ltr);

                foreach (DateTime DtRef in orderedDates)
                {
                    MeterTrace trace = Ltr.FirstOrDefault(t => t.ReferenceDate == DtRef);
                    if (trace == null) continue;

                    int ValuesNumber = trace.Check.Count(w => w != ValidityCheck.Null);
                    DataHelper.Period periodo = DataHelper.GetPeriodFromOutType(trace.PhysicalQuantity);

                    // Valori attesi di default
                    int TargetValueHour = 24, TargetValueQuarter = 96;

                    // Gestione ora legale
                    if (UseDST)
                    {
                        if (DtRef == StartDst)
                        {
                            TargetValueHour = 23;
                            TargetValueQuarter = 92;
                        }
                        else if (DtRef == EndDst)
                        {
                            TargetValueHour = 25;
                            TargetValueQuarter = 100;
                        }
                    }

                    // Rimuove il giorno se incompleto
                    if ((periodo == DataHelper.Period.Hour && ValuesNumber < TargetValueHour) ||
                        (periodo == DataHelper.Period.QuarterHour && ValuesNumber < TargetValueQuarter))
                    {
                        Ltr.RemoveAll(t => t.ReferenceDate == DtRef);
                    }
                }
            }
        }

        #endregion
    }
}
