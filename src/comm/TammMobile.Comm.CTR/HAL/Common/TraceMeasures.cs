using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public class TraceMeasures
    {
        public const int MaxDaysStored = 70;
        public const int MaxMonthsStored = 2; //Sono costretto (per il momento) a forzare i mesi a 2 perché nell'elettrico i DFA vengono memorizzati come letture e le letture vengono verificate al massimo per 2 mesi
        private static readonly TraceMeasures _instance;
        private const char keySeparator = '$';
        //private XmlSerializableDictionary<string, List<string>> _traceMeasuresRanges;
        //public class DaysInterval //: System.Collections.IEnumerable
        //{
        //    public DateTime Start;
        //    public ushort Duration;
        //    public DateTime End
        //    {
        //        get
        //        {
        //            return Start.AddDays(Duration - 1);
        //        }
        //        set
        //        {
        //            if (value < Start)
        //                throw new ArgumentException("Data finale di un intervallo inferiore a quella iniziale");
        //            Duration = (ushort)((value - Start).TotalDays + 1);                    
        //        }
        //    }
        //    public DaysInterval(DateTime dtStart, DateTime dtEnd)
        //    {
        //        dtStart = dtStart.Date;
        //        dtEnd = dtEnd.Date;
        //        if (dtStart <= dtEnd)
        //        {
        //            Start = dtStart;
        //            Duration = (ushort)((dtEnd - dtStart).TotalDays + 1);
        //        }
        //        else
        //        {
        //            Start = dtEnd;
        //            Duration = (ushort)((dtStart - dtEnd).TotalDays + 1);
        //        }
        //    }
        //    public DaysInterval(DateTime dtStart, ushort usDuration)
        //    {
        //        Start = dtStart.Date;
        //        Duration = usDuration;
        //    }
        //    //System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        //    //{
        //    //    for (int i = 0; i <= Duration; i++)
        //    //    {
        //    //        yield return Start + TimeSpan.FromDays(i);
        //    //    }
        //    //}
        //}

        //public class DaysIntervalsCollection //: System.Collections.IEnumerable
        //{
        //    const string DATE_IN_STRING_FORMAT = "yyyyMMdd";
        //    public DaysIntervalsCollection()
        //    {
        //        Lista = new List<DaysInterval>();
        //    }
        //    public DaysIntervalsCollection(List<DaysInterval> Lista)
        //    {
        //        this.Lista = Lista;
        //    }
        //    private List<DaysInterval> Lista; //Lista di intervalli da tenere ordinata secondo start
        //    public void InsertDaysInterval(DaysInterval di)
        //    {
        //        //Modifica: Inserire al posto 'giusto' e verificare dall'indice preceente al successivo
        //        if (Lista.Count == 0)
        //        {
        //            Lista.Add(di);
        //        }
        //        else
        //        {
        //            int i = Lista.FindLastIndex(k => k.Start < di.Start);
        //            Lista.Insert(i + 1, di);
        //            for (int n = Math.Max(i, 0); n < Math.Min(i + 3, Lista.Count - 1); n++)
        //            {
        //                if (Lista[n].End.AddDays(1) >= Lista[n + 1].Start)
        //                {
        //                    if (Lista[n].End < Lista[n + 1].End)
        //                    {
        //                        //Lista[n].Duration = (ushort)((Lista[n + 1].End - Lista[n].Start).Days + 1);
        //                        Lista[n].End = Lista[n + 1].End;
        //                    }
        //                    Lista.RemoveAt(n + 1);
        //                    n--;
        //                }
        //            }
        //        }
        //    }
        //    public void InsertDaysInterval(DaysIntervalsCollection dis)
        //    {
        //        foreach (DaysInterval item in Lista)
        //        {
        //            InsertDaysInterval(item);
        //        }
        //    }
        //    public string[] Export(char sepBeginEnd)
        //    {
        //        string[] sResult = new string[Lista.Count];
        //        for (int i = 0; i < Lista.Count; i++)
        //        {
        //            sResult[i] = Lista[i].Start.ToString(DATE_IN_STRING_FORMAT) + sepBeginEnd + Lista[i].End.ToString(DATE_IN_STRING_FORMAT);
        //        }
        //        return sResult;
        //    }
        //    public bool Import(IEnumerable<string> text)
        //    {
        //        Lista = new List<DaysInterval>();
        //        try
        //        {
        //            foreach (string item in text)
        //            {
        //                DateTime dayStart = DateTime.ParseExact(item.Substring(0, 8), DATE_IN_STRING_FORMAT, CultureInfo.InvariantCulture);
        //                DateTime dayEnd = DateTime.ParseExact(item.Substring(8 + 1, 8), DATE_IN_STRING_FORMAT, CultureInfo.InvariantCulture);
        //                DaysInterval dayInterval = new DaysInterval(dayStart, dayEnd);
        //                Lista.Add(dayInterval);
        //            }
        //            return true;
        //        }
        //        catch (Exception)
        //        {
        //            return false;
        //        }
        //    }
        //    public bool Contains(DateTime day)
        //    {
        //        DaysInterval diTmp = Lista.FindLast(di => di.Start <= day);
        //        return (diTmp == null) ? false : (diTmp.Start.AddDays(diTmp.Duration) > day);
        //    }
        //    //public int Count
        //    //{
        //    //    get
        //    //    {
        //    //        int iResult = 0;
        //    //        foreach (DaysInterval item in Lista)
        //    //        {
        //    //            iResult += item.Duration;
        //    //        }
        //    //        return iResult;
        //    //    }
        //    //}

        //    public DaysIntervalsCollection GetMissings(DateTime dtBegin, DateTime dtEnd)
        //    {
        //        DaysIntervalsCollection dicResult = new DaysIntervalsCollection();
        //        if (Lista.Count == 0)
        //        {
        //            dicResult.InsertDaysInterval(new DaysInterval(dtBegin, dtEnd));
        //            return dicResult;
        //        }
        //        //Verifica tutto prima o tutto dopo
        //        if (dtEnd < Lista[0].Start.AddDays(-1) || Lista.Last().End.AddDays(1) < dtBegin)
        //        {
        //            dicResult.InsertDaysInterval(new DaysInterval(dtBegin, dtEnd));
        //            return dicResult;
        //        }

        //        //Verifica che tutta la richiesta sia interna all'ultima fascia
        //        if (dtBegin >= Lista.Last().Start && dtEnd <= Lista.Last().End)
        //        {
        //            return dicResult;
        //        }

        //        DateTime xStart;
        //        //scansione della lista delle presenze per la ricerca delle assenze
        //        int index = Lista.FindLastIndex(di => di.Start <= dtBegin);
        //        if (index < 0 || Lista[index].End < dtBegin)
        //        {
        //            xStart = dtBegin;
        //        }
        //        else
        //        {
        //            xStart = Lista[index].End.AddDays(1);
        //        }
        //        index++;
        //        while (index < Lista.Count)
        //        {
        //            dicResult.InsertDaysInterval(new DaysInterval(xStart, Lista[index].Start.AddDays(-1)));
        //            xStart = Lista[index].End.AddDays(1);
        //            if (xStart > dtEnd)
        //                return dicResult;
        //            index++;
        //        }
        //        dicResult.InsertDaysInterval(new DaysInterval(xStart, dtEnd));
        //        return dicResult;
        //    }

        //    /// <summary>
        //    /// Ricava una lista di intervalli di giorni, di una durata massima
        //    /// </summary>
        //    /// <param name="maxConsecutiveDays">Massimo numero di giorni di cui è composto ogni intervallo</param>
        //    /// <returns></returns>
        //    public List<DaysInterval> Split(ushort maxConsecutiveDays)
        //    {
        //        List<DaysInterval> diChunks = new List<DaysInterval>();
        //        foreach (DaysInterval daysInterval in Lista)
        //        {
        //            diChunks.Add(daysInterval);
        //            while (daysInterval.Duration > maxConsecutiveDays)
        //            {
        //                daysInterval.Duration -= maxConsecutiveDays;
        //                diChunks.Add(new DaysInterval(daysInterval.End.AddDays(1), maxConsecutiveDays));
        //            }
        //        }
        //        return diChunks;
        //    }
        //}

        public class MeasurePresences : Common.DaysIntervalsCollection
        {
            const string DATE_IN_STRING_FORMAT = "yyyyMMdd";
            public string[] Export(char sepBeginEnd)
            {
                string[] sResult = new string[Lista.Count];
                for (int i = 0; i < Lista.Count; i++)
                {
                    sResult[i] = Lista[i].Start.ToString(DATE_IN_STRING_FORMAT) + sepBeginEnd + Lista[i].End.ToString(DATE_IN_STRING_FORMAT);
                }
                return sResult;
            }
            public bool Import(IEnumerable<string> text)
            {
                Lista = new List<Common.DaysInterval>();
                try
                {
                    foreach (string item in text)
                    {
                        DateTime dayStart = DateTime.ParseExact(item.Substring(0, 8), DATE_IN_STRING_FORMAT, CultureInfo.InvariantCulture);
                        DateTime dayEnd = DateTime.ParseExact(item.Substring(8 + 1, 8), DATE_IN_STRING_FORMAT, CultureInfo.InvariantCulture);
                        Common.DaysInterval dayInterval = new Common.DaysInterval(dayStart, dayEnd);
                        Lista.Add(dayInterval);
                    }
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        private Dictionary<string, Dictionary<OutType, MeasurePresences>> _traceMeasuresRanges2 = null;
        //+-- PDR1
        //     +-- TotVmG
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 4
        //     +-- TotVbG
        //          +--------- 24/01/2013, 2
        //     +-- PH
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 4
        //+-- PDR2
        //     +-- TotVmG
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 3
        //     +-- PH
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 3
        //     etc

        private object _syncRoot = new object();

        static TraceMeasures()
        {
            _instance = new TraceMeasures();
        }

        private TraceMeasures()
        {
            // TODO
            //_traceMeasuresRanges2 = new Dictionary<string, Dictionary<OutType, MeasurePresences>>();
            //Store.TraceMeasuresReader.AddTraceMeasuresRenewHandler(Reload);
        }

        public static TraceMeasures Instance { get { return _instance; } }

        public void Reload()
        {
            // TODO
            //lock (_syncRoot)
            //{
            //    XmlSerializableDictionary<string, List<string>> OldStyle_traceMeasuresRanges = Store.TraceMeasuresReader.GetTraceMeasuresStore();
            //    _traceMeasuresRanges2 = ConvertStringStyleDiz(OldStyle_traceMeasuresRanges);
            //}
        }

        #region Conversione da stringhe a strutture più complesse

        private Dictionary<string, Dictionary<OutType, MeasurePresences>> ConvertStringStyleDiz(XmlSerializableDictionary<string, List<string>> oldstyle)
        {
            Dictionary<string, Dictionary<OutType, MeasurePresences>> newStyle = new Dictionary<string, Dictionary<OutType, MeasurePresences>>();
            foreach (KeyValuePair<string, List<string>> kvpID in oldstyle)
            {
                Dictionary<OutType, MeasurePresences> otDiz = BuildOutTypeDictionary(kvpID.Value);
                newStyle.Add(kvpID.Key, otDiz);
            }
            return newStyle;
        }

        private Dictionary<OutType, MeasurePresences> BuildOutTypeDictionary(List<string> oldStyleRecords)
        {
            Dictionary<OutType, MeasurePresences> otDiz = new Dictionary<OutType, MeasurePresences>();
            foreach (string item in oldStyleRecords)
            {
                string[] sTmp = item.Split(keySeparator);
                OutType otGrandezza = (OutType)(Enum.Parse(typeof(OutType), sTmp[0]));
                MeasurePresences diTmpList = new MeasurePresences();
                diTmpList.Import(sTmp.Skip(1));
                otDiz.Add(otGrandezza, diTmpList);
            }
            return otDiz;
        }

        //private List<DaysInterval> BuildDaysIntervals(string[] sIntervalli)
        //{
        //    //Attenzione: la stringa di indice 0 contiene la Grandezza
        //    List<DaysInterval> diTmpList = new List<DaysInterval>();
        //    for (int i = 1; i < sIntervalli.Length; i++)
        //    {
        //        DateTime dayStart = DateTime.ParseExact(sIntervalli[i].Substring(0, 8), "yyyyMMdd", CultureInfo.InvariantCulture);
        //        DateTime dayEnd = DateTime.ParseExact(sIntervalli[i].Substring(9, 8), "yyyyMMdd", CultureInfo.InvariantCulture);
        //        DaysInterval dayInterval = new DaysInterval(dayStart, dayEnd);
        //        diTmpList.Add(dayInterval);
        //    }
        //    return diTmpList;
        //}

        #endregion

        public bool IsMeasurePresent(string pdr, string measureName, DateTime date)
        {
            OutType otGrandezza = (OutType)(Enum.Parse(typeof(OutType), measureName));
            return IsMeasurePresent(pdr, otGrandezza, date);
        }
        public bool IsMeasurePresent(string pdr, OutType otGrandezza, DateTime date)
        {
            Dictionary<OutType, MeasurePresences> measuresDiz;
            if (!_traceMeasuresRanges2.TryGetValue(pdr, out measuresDiz))
                return false;
            MeasurePresences mp;
            if (!measuresDiz.TryGetValue(otGrandezza, out mp))
                return false;
            return mp.Contains(date.Date);

            //date = date.Date;
            //if (!_traceMeasuresRanges2.ContainsKey(pdr))
            //    return false;
            //if (!_traceMeasuresRanges2[pdr].ContainsKey(otGrandezza))
            //    return false;
            //return (_traceMeasuresRanges2[pdr])[otGrandezza].Contains(date);
        }
        public bool IsMontlyMeasurePresent(string pdr, OutType otGrandezza, int year, int month)
        {
            Dictionary<OutType, MeasurePresences> measuresDiz;
            if (!_traceMeasuresRanges2.TryGetValue(pdr, out measuresDiz))
                return false;
            MeasurePresences mp;
            if (!measuresDiz.TryGetValue(otGrandezza, out mp))
                return false;
            return mp.ContainsInMonth(year, month);
        }

        public DateTime GetFirstMissingAfter(string pdr, OutType otGrandezza, DateTime seed)
        {
            MeasurePresences mp = GetMeasurePresences(pdr, otGrandezza);
            return mp == null ? seed.AddDays(1) : mp.GetFirstMissingAfter(seed);
        }
        public DateTime GetOldestTimestamp(string pdr, OutType otGrandezza)
        {
            MeasurePresences mp = GetMeasurePresences(pdr, otGrandezza);
            return mp == null ? DateTime.MinValue : mp.Oldest;
        }
        private MeasurePresences GetMeasurePresences(string id, OutType grandezza)
        {
            Dictionary<OutType, MeasurePresences> measuresDiz;
            if (!_traceMeasuresRanges2.TryGetValue(id, out measuresDiz))
                return null;
            MeasurePresences mp;
            if (!measuresDiz.TryGetValue(grandezza, out mp))
                return null;
            return mp;
        }

        //public bool IsMeasuredPresent(string pdr, string measureName, DateTime date)
        //{
        //    bool retVal = false;
        //    string format = "yyyyMMdd";
        //    DateTime startDate;
        //    DateTime endDate;
        //    CultureInfo provider = CultureInfo.InvariantCulture;

        //    lock (_syncRoot)
        //    {
        //        if(_traceMeasuresRanges.ContainsKey(pdr))
        //        {
        //            foreach (string strEntry in _traceMeasuresRanges[pdr])
        //            {
        //                string[] stringParts = strEntry.Split(keySeparator);
        //                if (measureName == stringParts[0])
        //                {
        //                    //trovata la grandezza per il pdr
        //                    //LoggerManager.GetInstance().Write(string.Format("Trovata la grandezza {0} per il pdr {1}, riga {2}", measureName, pdr, strEntry), LoggerLevel.Information, LoggerType.TextFile);
        //                    for (int i = 1; i < stringParts.Length; i++)
        //                    {
        //                        string[] dates = stringParts[i].Split('-');
        //                        if (dates.Length == 2)
        //                        {
        //                            startDate = DateTime.ParseExact(dates[0], format, provider);
        //                            endDate = DateTime.ParseExact(dates[1], format, provider);
        //                            //LoggerManager.GetInstance().Write(string.Format("startDate.ToString() = {0}", startDate.ToString()), LoggerLevel.Information, LoggerType.TextFile);
        //                            //LoggerManager.GetInstance().Write(string.Format("endDate.ToString() = {0}", endDate.ToString()), LoggerLevel.Information, LoggerType.TextFile);
        //                            if ((startDate <= date) && (date <= endDate))
        //                            {
        //                                //LoggerManager.GetInstance().Write(string.Format("la data {0} è nel range", date.ToString()), LoggerLevel.Information, LoggerType.TextFile);
        //                                retVal = true;
        //                                break;
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    return retVal;
        //}

        public void MeasureAcquired(string pdr, string measureName, DateTime date)
        {
            OutType otGrandezza = (OutType)(Enum.Parse(typeof(OutType), measureName));
            MeasureAcquired(pdr, otGrandezza, date);
        }
        public void MeasureAcquired(string pdr, OutType otGrandezza, DateTime date)
        {
            MeasurePresences diList = GetDaysIntervalForUpdate(pdr, otGrandezza);
            diList.InsertSingleDay(date.Date);
        }
        public void MeasureAcquired(string pdr, OutType otGrandezza, Common.DaysInterval diRange)
        {
            MeasurePresences diList = GetDaysIntervalForUpdate(pdr, otGrandezza);
            diList.InsertDaysInterval(diRange);
        }

        private MeasurePresences GetDaysIntervalForUpdate(string pdr, OutType otGrandezza)
        {
            Dictionary<OutType, MeasurePresences> otDiz = _traceMeasuresRanges2.GetOrCreate(pdr);
            return otDiz.GetOrCreate(otGrandezza);
        }

        //private void UpdateDaysIntevalList(List<DaysInterval> diList, DateTime date)
        //{
        //    //Verifica presenza data (ed eventuale inserimento)
        //    date = date.Date;
        //    DaysInterval diMinor = diList.FindLast(di => di.Start <= date);
        //    if (diMinor != null)
        //        if (diMinor.Start.AddDays(diMinor.Duration) > date)
        //            return; //La data segnalata è già compresa
        //    DaysInterval diMaior = diList.Find(di => di.Start > date);
        //    //Ricerco le condizioni ....
        //    uint ConditionBytes = 0;
        //    if (diMinor != null)
        //        if (diMinor.Start.AddDays(diMinor.Duration) == date)
        //            ConditionBytes |= 1;
        //    if (diMaior != null)
        //        if (diMaior.Start.AddDays(-1) == date)
        //            ConditionBytes |= 2;
        //    //..... in base alle quali viene modificata la lista
        //    switch (ConditionBytes)
        //    {
        //        case 1:     //Allungo il precedente
        //            diMinor.Duration++;
        //            break;
        //        case 2:     //Anticipo e allungo il successivo
        //            diMaior.Start = diMaior.Start.AddDays(-1);
        //            diMaior.Duration++;
        //            break;
        //        case 3:     //Unisco precedente e successivo
        //            diMinor.Duration += (ushort)(diMaior.Duration + 1);
        //            diList.Remove(diMaior);
        //            break;
        //        default:    //Creo un nuovo intervallo di un giorno
        //            DaysInterval diSingolo = new DaysInterval(date, 1);
        //            int index = (diMinor == null) ? -1 : diList.IndexOf(diMinor);
        //            diList.Insert(index + 1, diSingolo);
        //            break;
        //    }
        //}

        /// <summary>
        /// Recupera la lista degli intervalli che mancano all'appello per il PDR e per la grandezza specificati. Gli estremi sono compresi nella ricerca
        /// </summary>
        /// <param name="dtStart"></param>
        /// <param name="dtEnd"></param>
        /// <returns></returns>
        public Common.DaysIntervalsCollection GetMissings(string sID, OutType otGrandezza, DateTime dtStart, DateTime dtEnd)
        {
            //Precondizioni che generano una lista di dati completamente mancanti
            MeasurePresences dilResult = new MeasurePresences();

            if (dtStart > dtEnd)
            {
                return dilResult;
            }

            if (!_traceMeasuresRanges2.ContainsKey(sID) ||
                !_traceMeasuresRanges2[sID].ContainsKey(otGrandezza))
            {
                dilResult.InsertDaysInterval(new Common.DaysInterval(dtStart, dtEnd));
                return dilResult;
            }
            MeasurePresences dilPresence = _traceMeasuresRanges2[sID][otGrandezza];
            return dilPresence.GetMissings(dtStart, dtEnd);
        }

        public static bool IsCtrTraceMeasuredAcquired(StrategyResult sr, DateTime when, CTRObjProps objProps)
        {
            var acquired = from t in sr.Trace
                           where t.DataRif.Date == when.Date && t.Grandezza == objProps.destNameCode
                           select t;
            return acquired.Count() > 0;
        }
    }
}
