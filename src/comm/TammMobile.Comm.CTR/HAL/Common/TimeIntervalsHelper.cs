using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    /// <summary>
    /// Singolo intervallo di tempo
    /// </summary>
    public class TimeInterval
    {
        public DateTime Start;
        public TimeSpan Duration;
        public DateTime End
        {
            get
            {
                return Start + Duration;
            }
            set
            {
                if (value < Start)
                    throw new ArgumentException("Data finale di un intervallo inferiore a quella iniziale");
                Duration = value - Start;
            }
        }
        public TimeInterval(DateTime dtStart, DateTime dtEnd)
        {
            if (dtStart <= dtEnd)
            {
                Start = dtStart;
                End = dtEnd;
            }
            else
            {
                Start = dtEnd;
                End = dtStart;
            }
        }
        public TimeInterval(DateTime Start, TimeSpan Duration)
        {
            this.Start = Start;
            this.Duration = Duration;
        }

        public bool overlaps(TimeInterval ti)
        {
            return (
                ((this.Start < ti.Start) && (this.Start.AddSeconds(this.Duration.TotalSeconds) > ti.Start)) ||
                ((ti.Start < this.Start) && (ti.Start.AddSeconds(ti.Duration.TotalSeconds) > this.Start))
                );
        }
    }
    public class TimeIntervalsCollection : System.Collections.IEnumerable
    {
        protected List<TimeInterval> Lista; //Lista di intervalli da tenere ordinata secondo start

        public TimeIntervalsCollection()
        {
            Lista = new List<TimeInterval>();
        }

        /// <summary>
        /// Iteratore per l'enumerazione di tutti gli intervalli presenti nella collezione
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            foreach (TimeInterval item in Lista)
            {
                yield return item;
            }
        }

        public void Add(TimeInterval ti)
        {
            //Modifica: Inserire al posto 'giusto' e verificare dall'indice preceente al successivo
            if (Lista.Count == 0)
            {
                Lista.Add(ti);
            }
            else
            {
                int i = Lista.FindLastIndex(k => k.Start < ti.Start);
                Lista.Insert(i + 1, ti);
                for (int n = Math.Max(i, 0); n < Math.Min(i + 3, Lista.Count - 1); n++)
                {
                    if (Lista[n].End >= Lista[n + 1].Start)
                    {
                        if (Lista[n].End < Lista[n + 1].End)
                        {
                            Lista[n].End = Lista[n + 1].End;
                        }
                        Lista.RemoveAt(n + 1);
                        n--;
                    }
                }
            }
        }
        public void AddRange(TimeIntervalsCollection tic)
        {
            foreach (TimeInterval item in tic)
            {
                Add(item);
            }
        }
    }

    //---------------------------------------------------------------------------------------------------

    /// <summary>
    /// Singolo intervallo di giorni consecutivi
    /// </summary>
    public class DaysInterval : System.Collections.IEnumerable
    {
        private DateTime start;
        public DateTime Start
        {
            get { return start; }
            set
            {
                if (value > start.AddDays(Duration))
                    throw new ArgumentException("Data iniziale di un intervallo superiore a quella finale");
                Duration -= (ushort)((value - start).TotalDays);
                start = value;
            }
        }
        public ushort Duration;
        public DateTime End
        {
            get
            {
                return start.AddDays(Duration - 1);
            }
            set
            {
                if (value < start)
                    throw new ArgumentException("Data finale di un intervallo inferiore a quella iniziale");
                Duration = (ushort)((value - start).TotalDays + 1);
            }
        }
        public DaysInterval(DateTime dtStart, DateTime dtEnd)
        {
            dtStart = dtStart.Date;
            dtEnd = dtEnd.Date;
            if (dtStart <= dtEnd)
            {
                start = dtStart;
                Duration = (ushort)((dtEnd - dtStart).TotalDays + 1);
            }
            else
            {
                start = dtEnd;
                Duration = (ushort)((dtStart - dtEnd).TotalDays + 1);
            }
        }
        public DaysInterval(DateTime dtStart, ushort usDuration)
        {
            start = dtStart.Date;
            Duration = usDuration;
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            for (int i = 0; i <= Duration; i++)
            {
                yield return start + TimeSpan.FromDays(i);
            }
        }
    }

    /// <summary>
    /// Collezione di intervalli di giorni
    /// </summary>
    public class DaysIntervalsCollection : System.Collections.IEnumerable
    {
        protected List<DaysInterval> Lista; //Lista di intervalli da tenere ordinata secondo start

        public DaysIntervalsCollection()
        {
            Lista = new List<DaysInterval>();
        }
        public DaysIntervalsCollection(List<DaysInterval> Lista)
        {
            this.Lista = Lista;
        }

        /// <summary>
        /// Inserimento di un singolo giorno all'interno della collezione
        /// </summary>
        /// <param name="dt">Data da inserire</param>
        public void InsertSingleDay(DateTime dt)
        {
            InsertDaysInterval(new DaysInterval(dt, 1));
        }
        /// <summary>
        /// Inserimento di un singolo intervallo di giorni all'interno della collezione
        /// </summary>
        /// <param name="di">Intervallo di giorni</param>
        public void InsertDaysInterval(DaysInterval di)
        {
            //Modifica: Inserire al posto 'giusto' e verificare dall'indice preceente al successivo
            if (Lista.Count == 0)
            {
                Lista.Add(di);
            }
            else
            {
                int i = Lista.FindLastIndex(k => k.Start < di.Start);
                Lista.Insert(i + 1, di);
                for (int n = Math.Max(i, 0); n < Math.Min(i + 3, Lista.Count - 1); n++)
                {
                    if (Lista[n].End.AddDays(1) >= Lista[n + 1].Start)
                    {
                        if (Lista[n].End < Lista[n + 1].End)
                        {
                            //Lista[n].Duration = (ushort)((Lista[n + 1].End - Lista[n].Start).Days + 1);
                            Lista[n].End = Lista[n + 1].End;
                        }
                        Lista.RemoveAt(n + 1);
                        n--;
                    }
                }
            }
        }
        /// <summary>
        /// Inserimento di una collezione di intervalli di giorni all'interno della collezione (Merge di due collezioni)
        /// </summary>
        /// <param name="dis">Collezione di intervalli da aggiungere</param>
        public void InsertDaysInterval(DaysIntervalsCollection dis)
        {
            foreach (DaysInterval item in Lista)
            {
                InsertDaysInterval(item);
            }
        }
        /// <summary>
        /// Verifica di presenza in collezione di uno specifico giorno
        /// </summary>
        /// <param name="day">Giorno da verificare</param>
        /// <returns></returns>
        public bool Contains(DateTime day)
        {
            DaysInterval diTmp = Lista.FindLast(di => di.Start <= day);
            return (diTmp == null) ? false : (diTmp.Start.AddDays(diTmp.Duration) > day);
        }

        /// <summary>
        /// Verifica di presenza in collezione di almeno un giorno del mese indicato
        /// </summary>
        /// <param name="year">Anno del mese da verificare</param>
        /// <param name="month">Mese da verificare</param>
        /// <returns></returns>
        public bool ContainsInMonth(int year, int month)
        {
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddDays(DateTime.DaysInMonth(firstDayOfMonth.Year, firstDayOfMonth.Month) - 1);
            //Verifico che sia valida una delle seguenti condizioni:
            //L'inizio dell'intervallo è compreso nel mese.
            //La fine dell'intervallo è compreso nel mese.
            //L'inizio dell'intervallo è precedente all'inizio del mese e la fine dell'intervallo è successiva alla fine del mese
            List<DaysInterval> diList = Lista.FindAll(di =>
                (di.Start >= firstDayOfMonth && di.Start <= lastDayOfMonth) ||
                (di.End >= firstDayOfMonth && di.End <= lastDayOfMonth) ||
                (di.Start < firstDayOfMonth && di.End > lastDayOfMonth));
            return ((diList != null) && (diList.Count() > 0));
        }

        /// <summary>
        /// conteggio del numero totale di giorni presenti nella collezione
        /// </summary>
        public int CountDays
        {
            get
            {
                int iResult = 0;
                foreach (DaysInterval item in Lista)
                {
                    iResult += item.Duration;
                }
                return iResult;
            }
        }
        /// <summary>
        /// Il giorno più vecchio della collezione
        /// </summary>
        public DateTime Oldest
        {
            get
            {
                //return Lista.Min(m=>m.Start); La lista è ordinata, inutile cercare
                if (Lista.Count == 0)
                    return DateTime.MinValue;
                return Lista[0].Start;
            }
        }
        /// <summary>
        /// Il giorno più recente della collezione
        /// </summary>
        public DateTime Youngest
        {
            get
            {
                //return Lista.Max(m => m.End); La lista è ordinata, inutile cercare
                if (Lista.Count == 0)
                    return DateTime.MinValue;
                return Lista.Last().End;
            }
        }
        /// <summary>
        /// Il primo giorno mancante dalla collezione successivo a quello indicato
        /// </summary>
        /// <param name="seed">Giorno di partenza</param>
        /// <returns>Il giorno cercato</returns>
        /// <remarks>Al momento non è usato ma potrebbe essere utile per agevolare le richieste giornaliere</remarks>
        public DateTime GetFirstMissingAfter(DateTime seed)
        {
            seed = seed.Date.AddDays(1);
            DaysInterval di = Lista.LastOrDefault(t => t.Start <= seed);
            if (di == null)
                return seed;
            if (di.End <= seed)
                return seed;
            return di.End.AddDays(1);
        }

        /// <summary>
        /// Recupero degli intervalli di giorni, compresi tra due date, ASSENTI dalla collezione (Simile ad una DIFFERENZA tra le due collezioni)
        /// </summary>
        /// <param name="dtBegin">Giorno di partenza della ricerca</param>
        /// <param name="dtEnd">Giorno di termine della ricerca</param>
        /// <returns>Collezione di intervalli mancanti</returns>
        /// <remarks>Questa prima versione aveva dei problemi, da cancellare quando sicuri che la nuova sia melgio</remarks>
        //public DaysIntervalsCollection GetMissings2(DateTime dtBegin, DateTime dtEnd)
        //{
        //    DaysIntervalsCollection dicResult = new DaysIntervalsCollection();
        //    if (Lista.Count == 0)
        //    {
        //        dicResult.InsertDaysInterval(new DaysInterval(dtBegin, dtEnd));
        //        return dicResult;
        //    }
        //    //Verifica tutto prima o tutto dopo
        //    if (dtEnd < Lista[0].Start.AddDays(-1) || Lista.Last().End.AddDays(1) < dtBegin)
        //    {
        //        dicResult.InsertDaysInterval(new DaysInterval(dtBegin, dtEnd));
        //        return dicResult;
        //    }

        //    //Verifica che tutta la richiesta sia interna all'ultima fascia
        //    if (dtBegin >= Lista.Last().Start && dtEnd <= Lista.Last().End)
        //    {
        //        return dicResult;
        //    }

        //    DateTime xStart;
        //    //scansione della lista delle presenze per la ricerca delle assenze
        //    int index = Lista.FindLastIndex(di => di.Start <= dtBegin);
        //    if (index < 0 || Lista[index].End < dtBegin)
        //    {
        //        xStart = dtBegin;
        //    }
        //    else
        //    {
        //        xStart = Lista[index].End.AddDays(1);
        //    }
        //    index++;
        //    while (index < Lista.Count)
        //    {
        //        dicResult.InsertDaysInterval(new DaysInterval(xStart, Lista[index].Start.AddDays(-1)));
        //        xStart = Lista[index].End.AddDays(1);
        //        if (xStart > dtEnd)
        //            return dicResult;
        //        index++;
        //    }
        //    dicResult.InsertDaysInterval(new DaysInterval(xStart, dtEnd));
        //    return dicResult;
        //}
        public DaysIntervalsCollection GetMissings(DateTime dtBegin, DateTime dtEnd)
        {
            //Copia delle presenze per avere flessibilità di impiego (possibilità di modificare gli elementi senza modificare l'archivio)
            List<DaysInterval> Presences = new List<DaysInterval>(Lista.Count);
            foreach (DaysInterval item in Lista)
                Presences.Add(new DaysInterval(item.Start, item.Duration));

            //Taglio presenze prima dell'inizio
            DaysInterval Block = Presences.FindLast(t => t.Start < dtBegin);
            if (Block != null)
            {
                if (Block.End >= dtBegin)
                    Block.Start = dtBegin;
                Presences.RemoveAll(t => t.Start < dtBegin);
            }
            //Taglio presenze dopo la fine
            Block = Presences.Find(t => t.End > dtEnd);
            if (Block != null)
            {
                if (Block.Start <= dtEnd)
                    Block.End = dtEnd;
                Presences.RemoveAll(t => t.End > dtEnd);
            }
            //Inversione per passare dalle presenze alle mancanze
            List<DaysInterval> Missings = new List<DaysInterval>();
            DateTime MissingBegin = dtBegin;
            TimeSpan ONE_DAY = TimeSpan.FromDays(1);
            foreach (DaysInterval item in Presences)
            {
                if (item.Start > MissingBegin)
                    Missings.Add(new DaysInterval(MissingBegin, item.Start - ONE_DAY));
                MissingBegin = item.End + ONE_DAY;
            }
            if (MissingBegin <= dtEnd)
                Missings.Add(new DaysInterval(MissingBegin, dtEnd));
            return new DaysIntervalsCollection(Missings);
        }

        /// <summary>
        /// Ricava una lista di intervalli di giorni, di una durata massima
        /// </summary>
        /// <param name="maxConsecutiveDays">Massimo numero di giorni di cui è composto ogni intervallo</param>
        /// <returns>Lista di intervalli</returns>
        public List<DaysInterval> Split(ushort maxConsecutiveDays)
        {
            List<DaysInterval> diChunks = new List<DaysInterval>();
            foreach (DaysInterval daysInterval in Lista)
            {
                diChunks.Add(daysInterval);
                while (daysInterval.Duration > maxConsecutiveDays)
                {
                    daysInterval.Duration -= maxConsecutiveDays;
                    diChunks.Add(new DaysInterval(daysInterval.End.AddDays(1), maxConsecutiveDays));
                }
            }
            return diChunks;
        }

        /// <summary>
        /// Iteratore per l'enumerazione di tutti i giorni presenti nella collezione
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            for (int i = 0; i <= Lista.Count - 1; i++)
            {
                foreach (DateTime item in Lista[i])
                {
                    yield return item;
                }
            }
        }

        public List<DaysInterval> GetMissingIntervals()
        {
            return Lista;
        }
    }

}
