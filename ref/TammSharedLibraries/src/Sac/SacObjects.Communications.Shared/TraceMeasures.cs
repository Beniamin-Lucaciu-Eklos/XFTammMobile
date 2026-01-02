using PersistentStore;
using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class TraceMeasures
    {
        public const int MaxDaysStored = 69;
        public const int MaxMonthsStored = 2; //Sono costretto (per il momento) a forzare i mesi a 2 perché nell'elettrico i DFA vengono memorizzati come letture e le letture vengono verificate al massimo per 2 mesi
        public const int MaxDaysTraceStored = 30; //Viene usato solo per le curve orarie del Fiorentini
        private const char keySeparator = '$';

        private Dictionary<string, Dictionary<OutType, DaysIntervalsCollection>> _traceMeasuresRanges2;
        //+-- KPDR1
        //     +-- Tot_Vm_g
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 4
        //     +-- Tot_Vb_g
        //          +--------- 24/01/2013, 2
        //     +-- P_h
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 4
        //+-- KPDR2
        //     +-- Tot_Vm_g
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 3
        //     +-- P_h
        //          +--------- 24/01/2013, 2
        //          +--------- 28/01/2013, 3
        //     etc

        #region Singleton stuff
        private static readonly TraceMeasures _instance;
        static TraceMeasures()
        {
            _instance = new TraceMeasures();
        }

        private TraceMeasures()
        {
            //LoggerManager.Debug("Inizialization of TraceMeasureRange");
            //LocalLoad();
        }

        public static TraceMeasures Instance { get { return _instance; } }
        #endregion

        public void LocalLoad()
        {
            ITraceMeasuresReader traceMeasuresReader = SacApplication.Current.GetTraceMeasuresReader();
            _traceMeasuresRanges2 = ConvertFromStringStyleDiz(traceMeasuresReader.GetTraceMeasuresStore());
        }

        public bool RemoteLoad()
        {
            try
            {
                LoggerManager.Debug("[TraceMeasureRange refresh] - Begin");
                ICacheReader cacheReader = SacApplication.Current.GetCacheReader();

                Dictionary<string, Dictionary<OutType, DaysIntervalsCollection>> tmp = cacheReader.ReadTraceMeasureRangeFromSACRT();
                if (tmp == null)
                {
                    //Dovrei fermare lo stopwatch?
                    LoggerManager.Info($"[TraceMeasureRange refresh] - Failed");
                    return false;
                }
                _traceMeasuresRanges2 = tmp;
                //serializzo su FS i dati appena ricevuti
                //TODO Potrei evitare di fare qui questa conversione ma comunque serve per generare il file XML (in attesa che venga binarizzato anche lui)

                ITraceMeasureWriter traceMeasureWriter = SacApplication.Current.GetTraceMeasureWriter();
                traceMeasureWriter.RenewTraceMeasure(TraceMeasures.ConvertToStringStyleDiz(_traceMeasuresRanges2));

                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("[TraceMeasureRange refresh] - Exception: " + ex.Message, ex);
                return false;
            }
        }

        #region Conversione da stringhe a strutture più complesse

        private Dictionary<string, Dictionary<OutType, DaysIntervalsCollection>> ConvertFromStringStyleDiz(Dictionary<string, List<string>> oldstyle)
        {
            if (oldstyle != null)
                return oldstyle.ToDictionary(k => k.Key, v => BuildOutTypeDictionary(v.Value));
            return new Dictionary<string, Dictionary<OutType, DaysIntervalsCollection>>();
            //Dictionary<string, Dictionary<OutType, Common.DaysIntervalsCollection>> newStyle = new Dictionary<string, Dictionary<OutType, Common.DaysIntervalsCollection>>();
            //foreach (KeyValuePair<string, List<string>> kvpID in oldstyle)
            //    {
            //        Dictionary<OutType, Common.DaysIntervalsCollection> otDiz = BuildOutTypeDictionary(kvpID.Value);
            //        newStyle.Add(kvpID.Key, otDiz);
            //    }
            //return newStyle;
        }

        private Dictionary<OutType, DaysIntervalsCollection> BuildOutTypeDictionary(List<string> oldStyleRecords)
        {
            Dictionary<OutType, DaysIntervalsCollection> otDiz = new Dictionary<OutType, DaysIntervalsCollection>();
            foreach (string item in oldStyleRecords)
            {
                string[] sTmp = item.Split(keySeparator);
                OutType otGrandezza = (OutType)(Enum.Parse(typeof(OutType), sTmp[0]));
                DaysIntervalsCollection diTmpList = new DaysIntervalsCollection();
                diTmpList.Import(sTmp.Skip(1));
                otDiz.Add(otGrandezza, diTmpList);
            }
            return otDiz;
        }

        //Metodo usato per la serializzazione su file
        public static Dictionary<string, List<string>> ConvertToStringStyleDiz(Dictionary<string, Dictionary<OutType, DaysIntervalsCollection>> fastSD)
        {
            //Ricostruzione SD nel formato ormai standard
            Dictionary<string, List<string>> sD = new Dictionary<string, List<string>>();
            foreach (var item in fastSD)
            {
                List<string> values = new List<string>();
                foreach (var subitem in item.Value)
                {
                    values.Add($"{subitem.Key}{keySeparator}{subitem.Value}");
                }
                sD.Add(item.Key, values);
            }
            return sD;
        }

        #endregion

        public bool IsMeasurePresent(string KPDR, OutType otGrandezza, DateTime date)
        {
            Dictionary<OutType, DaysIntervalsCollection> measuresDiz;
            if (_traceMeasuresRanges2.TryGetValue(KPDR, out measuresDiz))
            {
                DaysIntervalsCollection mp;
                if (measuresDiz.TryGetValue(otGrandezza, out mp))
                    return mp.Contains(date.Date);
            }
            return false;
        }

        /// <summary>
        /// Verifica la presenza della misura per tutti i giorni in un intervallo
        /// </summary>
        /// <param name="KPDR"></param>
        /// <param name="otGrandezza"></param>
        /// <param name="startDate"></param>
        /// <param name="days">numero di giorni richiesti oltre quello di partenza</param>
        /// <returns></returns>
        public bool AreAllMeasuresPresent(string KPDR, OutType otGrandezza, DateTime startDate, int days)
        {
            DateTime myStart, myEnd;
            if (days >= 0)
            {
                myStart = startDate.AddDays(-1);
                myEnd = myStart.AddDays(days);
            }
            else
            {
                myStart = startDate.AddDays(days - 1);
                myEnd = startDate;
            }
            //Nota: il giorno di Start è stato ridotto di 1 perchè il seguente metodo cerca il primo *dopo* quello indicato
            return GetFirstMissingAfter(KPDR, otGrandezza, myStart) > myEnd;
        }

        public bool IsMontlyMeasurePresent(string KPDR, OutType otGrandezza, int year, int month)
        {
            Dictionary<OutType, DaysIntervalsCollection> measuresDiz;
            if (!_traceMeasuresRanges2.TryGetValue(KPDR, out measuresDiz))
                return false;
            DaysIntervalsCollection mp;
            if (!measuresDiz.TryGetValue(otGrandezza, out mp))
                return false;
            return mp.ContainsInMonth(year, month);
        }

        public DateTime GetFirstMissingAfter(string KPDR, OutType otGrandezza, DateTime seed)
        {
            DaysIntervalsCollection mp = GetMeasurePresences(KPDR, otGrandezza);
            return mp == null ? seed.AddDays(1) : mp.GetFirstMissingAfter(seed);
        }

        public DateTime GetYoungestTimestamp(string KPDR, OutType otGrandezza)
        {
            DaysIntervalsCollection mp = GetMeasurePresences(KPDR, otGrandezza);
            return mp == null ? DateTime.MinValue : mp.Youngest;
        }

        public DateTime GetOldestTimestamp(string KPDR, OutType otGrandezza)
        {
            DaysIntervalsCollection mp = GetMeasurePresences(KPDR, otGrandezza);
            return mp == null ? DateTime.MinValue : mp.Oldest;
        }

        private DaysIntervalsCollection GetMeasurePresences(string KPDR, OutType grandezza)
        {
            Dictionary<OutType, DaysIntervalsCollection> measuresDiz;
            if (!_traceMeasuresRanges2.TryGetValue(KPDR, out measuresDiz))
                return null;
            DaysIntervalsCollection mp;
            if (!measuresDiz.TryGetValue(grandezza, out mp))
                return null;
            return mp;
        }

        /// <summary>
        /// Memorizzazione di una data
        /// </summary>
        /// <param name="KPDR">ID del dispositivo titolare</param>
        /// <param name="otGrandezza">Grandezza titolare</param>
        /// <param name="date">Giorno da memorizzare per i due titolari</param>
        /// <returns>false se il giorno era già presente</returns>
        public bool MeasureAcquired(string KPDR, OutType otGrandezza, DateTime date)
        {
            DaysIntervalsCollection diList = GetDaysIntervalForUpdate(KPDR, otGrandezza);
            return diList.InsertSingleDay(date.Date);
        }

        public void MeasureAcquired(string KPDR, OutType otGrandezza, DaysInterval diRange)
        {
            DaysIntervalsCollection diList = GetDaysIntervalForUpdate(KPDR, otGrandezza);
            diList.InsertDaysInterval(diRange);
        }

        private DaysIntervalsCollection GetDaysIntervalForUpdate(string KPDR, OutType otGrandezza)
        {
            Dictionary<OutType, DaysIntervalsCollection> otDiz = _traceMeasuresRanges2.GetOrCreateWithLock(KPDR);
            return otDiz.GetOrCreateWithLock(otGrandezza);
        }

        /// <summary>
        /// Recupera la lista degli intervalli che mancano all'appello per il PDR e per la grandezza specificati. Gli estremi sono compresi nella ricerca
        /// </summary>
        /// <param name="dtStart"></param>
        /// <param name="dtEnd"></param>
        /// <returns></returns>
        public DaysIntervalsCollection GetMissings(string KPDR, OutType otGrandezza, DateTime dtStart, DateTime dtEnd)
        {
            if (dtStart > dtEnd)
            {
                return new DaysIntervalsCollection();
            }

            if (!_traceMeasuresRanges2.ContainsKey(KPDR) || !_traceMeasuresRanges2[KPDR].ContainsKey(otGrandezza))
            {
                DaysIntervalsCollection dilResult = new DaysIntervalsCollection();
                dilResult.InsertDaysInterval(new DaysInterval(dtStart, dtEnd));
                return dilResult;
            }
            DaysIntervalsCollection dilPresence = _traceMeasuresRanges2[KPDR][otGrandezza];
            return dilPresence.GetMissings(dtStart, dtEnd);
        }

        //public static bool IsCtrTraceMeasuredAcquired(StrategyResult sr, DateTime when, CTRObjProps objProps)
        //{
        //    //var acquired = from t in sr.Trace
        //    //               where t.DataRif.Date == when.Date && t.PhysicalQuantity == objProps.destNameCode
        //    //               select t;
        //    //return acquired.Count() > 0;
        //    return sr.Trace.Any(t => t.ReferenceDate.Date == when.Date && t.PhysicalQuantity == objProps.destNameCode);
        //}

        public bool GetDaysIntervalByKpdr(string KPDR, out Dictionary<OutType, DaysIntervalsCollection> DaysInterval)
        {
            return _traceMeasuresRanges2.TryGetValue(KPDR, out DaysInterval);
        }
    }
}
