using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SharedDataStore
{
    public class DeviceParameters
    {
        public Parameters parameters;
        public Dictionary<OutType, DaysIntervalsCollection> MeasuresRange;
        public Dictionary<OutType, DateTime> MeasuresLastTime; //Attenzione al DST, meglio usare un UTC?
        public string TktCommunicationTest;

        public DeviceParameters()
        {
            parameters = new Parameters();
            MeasuresRange = new Dictionary<OutType, DaysIntervalsCollection>();
            MeasuresLastTime = new Dictionary<OutType, DateTime>();
        }

        public DeviceParameters(Parameters DTM)
        {
            MeasuresRange = new Dictionary<OutType, DaysIntervalsCollection>();
            MeasuresLastTime = new Dictionary<OutType, DateTime>();
            if (DTM != null)
            {
                parameters = DTM;
                StoreTmEntry(parameters.TM1);
                StoreTmEntry(parameters.TM2);
                StoreTmEntry(parameters.TM3);
                StoreTmEntry(parameters.TM4);
                StoreTmEntry(parameters.TM5);
                StoreTmEntry(parameters.TM6);
                StoreTmEntry(parameters.TM7);
            }
            else
            {
                parameters = new Parameters();
            }
        }

        #region MeasuresRange

        public int MaxDaysStored = 70;  //Per gli Unit Test è utile poter ampliare il MaxDaysStored quindi non è più definita const
        private const char KEYSEPARATOR = '$';

        #region gestione campo TM

        public void StoreTmEntry(string s)
        {
            if (string.IsNullOrEmpty(s))
                return;

            if (s.Contains(DaysInterval.BEGIN_END_SEPARATOR))        //Probabilmente è una TraceMeasureRange
                StoreDayInterval(s);
            else if (s.Contains(LAST_TIME_KEY_SEPARATOR))
                StoreLastTime(s);
        }


        private void StoreDayInterval(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                string[] sTmp = s.Split(KEYSEPARATOR);
                OutType otGrandezza = (OutType)(Enum.Parse(typeof(OutType), sTmp[0]));
                DaysIntervalsCollection diTmpList = new DaysIntervalsCollection();
                diTmpList.Import(sTmp.Skip(1));
                if (MeasuresRange == null)
                    MeasuresRange = new Dictionary<OutType, DaysIntervalsCollection>();
                //MeasuresRange.Add(otGrandezza, diTmpList);  //Nel caso un OutType sia presente più volte la seconda volta genera ecccezione (rimane solo il primo)

                if (MeasuresRange.TryGetValue(otGrandezza, out DaysIntervalsCollection tmp))
                    tmp.InsertDaysInterval(diTmpList);        //ANOMALIA sarebbe opportuno un LOG di avviso ma non ne ho disponibilità
                else
                    MeasuresRange.Add(otGrandezza, diTmpList);
            }
        }

        /// <summary>
        /// Scambia il vecchio dizionario delle MeasureRange con uno nuovo
        /// </summary>
        /// <param name="MeasuresRange">Nuovo dizionario da usare</param>
        /// <returns>Vecchio dizionario</returns>
        public Dictionary<OutType, DaysIntervalsCollection> Import(Dictionary<OutType, DaysIntervalsCollection> MeasuresRange)
        {
            Dictionary<OutType, DaysIntervalsCollection> result = this.MeasuresRange;
            this.MeasuresRange = MeasuresRange;
            return result;
        }

        /// <summary>
        /// Scambia il vecchio dizionario delle MeasuresLastTime con uno nuovo
        /// </summary>
        /// <param name="MeasuresRange">Nuovo dizionario da usare</param>
        /// <returns>Vecchio dizionario</returns>
        public Dictionary<OutType, DateTime> Import(Dictionary<OutType, DateTime> MeasuresLastTime)
        {
            Dictionary<OutType, DateTime> result = this.MeasuresLastTime;
            this.MeasuresLastTime = MeasuresLastTime;
            return result;
        }

        public string CreateTMAndTrim(OutType Tipo, DaysIntervalsCollection Intervalli, DateTime Now, DateTime Dti)
        {
            //Gli intervalli per i dati di fatturazione DFA devono sempre
            //iniziare con il primo del mese perchè la funzione che li usa se li aspetta così
            DateTime TrimDate = Now.AddDays(-MaxDaysStored);
            if (TrimDate < Dti)
                TrimDate = Dti;
            if (IsBillingMeasure(Tipo))
                TrimDate = new DateTime(TrimDate.Year,TrimDate.Month,1);
            Intervalli.Trim(TrimDate);
            return CreateTM(Tipo, Intervalli);
        }

        public static bool IsBillingMeasure(OutType Tipo)
        {
            if (Tipo == OutType.DFA)
                return true;

            if (Tipo.ToString().EndsWith("_pf"))
                return true;
            else
                return false;
        }

        public static string CreateTM(OutType Tipo, DaysIntervalsCollection Intervalli)
        {
            if (Intervalli?.CountDays > 0)
            {
                return $"{Tipo}{KEYSEPARATOR}{Intervalli}"; 
            }
            return null;           
        }

        public bool AggiornaDTMCache(string[] NewTraceMeasure)
        {
            parameters.TM1 = NewTraceMeasure[0];
            parameters.TM2 = NewTraceMeasure[1];
            parameters.TM3 = NewTraceMeasure[2];
            parameters.TM4 = NewTraceMeasure[3];
            parameters.TM5 = NewTraceMeasure[4];
            parameters.TM6 = NewTraceMeasure[5];
            parameters.TM7 = NewTraceMeasure[6];
            return true;
        }


        //public bool AggiornaDTMCache(string NewTraceMeasure, int index)
        //{
        //    switch (index)
        //    {
        //        case 0:
        //            parameters.TM1 = NewTraceMeasure;
        //            return true;
        //        case 1:
        //            parameters.TM2 = NewTraceMeasure;
        //            return true;
        //        case 2:
        //            parameters.TM3 = NewTraceMeasure;
        //            return true; 
        //        case 3:
        //            parameters.TM4 = NewTraceMeasure;
        //            return true;
        //        case 4:
        //            parameters.TM5 = NewTraceMeasure;
        //            return true;
        //        case 5:
        //            parameters.TM6 = NewTraceMeasure;
        //            return true;
        //        case 6:
        //            parameters.TM7 = NewTraceMeasure;
        //            return true;
        //        default:
        //            return false;
        //    }
        //}

        #endregion

        public bool IsMeasurePresent(OutType otGrandezza, DateTime date)
        {
            DaysIntervalsCollection mp;
            if (MeasuresRange.TryGetValue(otGrandezza, out mp))
                return mp.Contains(date.Date);
            return false;
        }
        public DateTime GetYoungestTimestamp(OutType otGrandezza)
        {
            DaysIntervalsCollection mp = GetMeasurePresences(otGrandezza);
            return mp == null ? DateTime.MinValue : mp.Youngest;
        }

        private DaysIntervalsCollection GetMeasurePresences(OutType grandezza)
        {
            DaysIntervalsCollection mp;
            if (!MeasuresRange.TryGetValue(grandezza, out mp))
                return null;
            return mp;
        }

        public DateTime GetOldestTimestamp(OutType otGrandezza)
        {
            DaysIntervalsCollection mp = GetMeasurePresences(otGrandezza);
            return mp == null ? DateTime.MinValue : mp.Oldest;
        }

        /// <summary>
        /// Memorizzazione di una data (tiene conto anche della periodicità della misura)
        /// </summary>
        /// <param name="otGrandezza">Grandezza titolare</param>
        /// <param name="date">Giorno da memorizzare</param>
        /// <returns>false se il giorno era già presente</returns>
        public bool MeasureAcquiredWithPeriod(OutType otGrandezza, DateTime date)
        {
            DaysIntervalsCollection diList = GetDaysIntervalForUpdate(otGrandezza);
            if (IsBillingMeasure(otGrandezza))
            {               
                if (diList.ContainsInMonth(date.Year, date.Month))
                    return false;
                else
                {   DaysInterval interval = GetMensile(date);
                    diList.InsertDaysInterval(interval);
                    return true;
                }
            }
            else
            {
                return diList.InsertSingleDay(date.Date);
            }        
        }

        /// <summary>
        /// Memorizzazione di una data
        /// </summary>
        /// <param name="otGrandezza">Grandezza titolare</param>
        /// <param name="date">Giorno da memorizzare</param>
        /// <returns>false se il giorno era già presente</returns>
        public bool MeasureAcquired(OutType otGrandezza, DateTime date)
        {
            DaysIntervalsCollection diList = GetDaysIntervalForUpdate(otGrandezza);
            return diList.InsertSingleDay(date.Date);
        }
        public void RemoveMeasure(OutType otGrandezza, DateTime date)
        {
            DaysIntervalsCollection diList = GetDaysIntervalForUpdate(otGrandezza);
            diList.RemoveSingleDay(date.Date);
        }

        private DaysInterval GetMensile(DateTime timestamp)
        {
            DateTime primoDelMese = new DateTime(timestamp.Year, timestamp.Month, 1);
            ushort usGiorniDelMese = (ushort)DateTime.DaysInMonth(timestamp.Year, timestamp.Month);
            return new DaysInterval(primoDelMese, usGiorniDelMese);
        }

        private DaysIntervalsCollection GetDaysIntervalForUpdate(OutType otGrandezza)
        {
            return MeasuresRange.GetOrCreateWithLock(otGrandezza);
        }
        public void MeasureAcquired(OutType otGrandezza, DaysInterval diRange)
        {
            DaysIntervalsCollection diList = GetDaysIntervalForUpdate(otGrandezza);
            diList.InsertDaysInterval(diRange);
        }

        /// <summary>
        /// Recupera la lista degli intervalli che mancano all'appello per il PDR e per la grandezza specificati. Gli estremi sono compresi nella ricerca
        /// </summary>
        /// <param name="dtStart"></param>
        /// <param name="dtEnd"></param>
        /// <returns></returns>
        public DaysIntervalsCollection GetMissings(OutType otGrandezza, DateTime dtStart, DateTime dtEnd)
        {
            if (dtStart > dtEnd)
            {
                return new DaysIntervalsCollection();
            }

            if (!MeasuresRange.ContainsKey(otGrandezza))
            {
                DaysIntervalsCollection dilResult = new DaysIntervalsCollection();
                dilResult.InsertDaysInterval(new DaysInterval(dtStart, dtEnd));
                return dilResult;
            }
            DaysIntervalsCollection dilPresence = MeasuresRange[otGrandezza];
            return dilPresence.GetMissings(dtStart, dtEnd);
        }

      

        /// <summary>
        /// Verifica la presenza della misura per tutti i giorni in un intervallo
        /// </summary>
        /// <param name="otGrandezza"></param>
        /// <param name="startDate"></param>
        /// <param name="days">numero di giorni richiesti oltre quello di partenza</param>
        /// <returns></returns>
        public bool AreAllMeasuresPresent(OutType otGrandezza, DateTime startDate, int days)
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
            return GetFirstMissingAfter(otGrandezza, myStart) > myEnd;
        }

        public DateTime GetFirstMissingAfter(OutType otGrandezza, DateTime seed)
        {
            return GetMeasurePresences(otGrandezza)?.GetFirstMissingAfter(seed) ?? seed.AddDays(1);
        }


        #endregion

        #region MeasureLastTime

        #region Gestione del campo TM


        private const char LAST_TIME_KEY_SEPARATOR = ':';
        private const char LAST_TIME_RECORD_SEPARATOR = ';';
        private const string LAST_TIME_DATE_FORMAT = "yyyyMMddHHmmss";


        // Popolamento del dizionario 

        /// <summary>
        /// Popola il dizionario MeasuresLastTime prendendo i dati dalle stringhe contenute
        /// nei campi Parameters.TM. Di solito si usa la TM1
        /// </summary>
        /// <param name="lastTimeString">La stringa da parsare per popolare il dizionario</param>
        private void StoreLastTime(string lastTimeString)
        {
            //Esempio  Tot_Vb_g:20230613000000;Pu:20230610235900
            string[] lastTimeRecords = lastTimeString.Split(LAST_TIME_RECORD_SEPARATOR);
            if (lastTimeRecords.Length == 0)
                return;

            foreach (string ltRecord in lastTimeRecords)
            {
                string[] lastTimeRecord = ltRecord.Split(LAST_TIME_KEY_SEPARATOR);
                if (lastTimeRecord.Length != 2)
                    continue;

                if (!Enum.TryParse(lastTimeRecord[0], out OutType outType))
                    continue;

                if (!DateTime.TryParseExact(lastTimeRecord[1], LAST_TIME_DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime))
                    continue;

                MeasuresLastTime.Add(outType, dateTime);
            }
        }

        // Popolamento della TM

        public string GetTmLastTimeString()
        {
            return string.Join(LAST_TIME_RECORD_SEPARATOR.ToString(), MeasuresLastTime.Select(t => CreateTmLastTimeRecordString(t)));
        }

        public string CreateTmLastTimeRecordString(KeyValuePair<OutType, DateTime> t)
        {
            return $"{t.Key}{LAST_TIME_KEY_SEPARATOR}{t.Value.ToString(LAST_TIME_DATE_FORMAT)}";
        }


        #endregion Gestione del campo TM

        public DateTime GetLastTimestampReadFromLog(OutType Grandezza)
        {                  
            DateTime result;
            if (MeasuresLastTime.TryGetValue(Grandezza, out result))
                return result;
            return DateTime.MinValue;
        }

        public DateTime GetLastTimestampReadFromLog()
        {
            if ((MeasuresLastTime != null) && (MeasuresLastTime.Count > 0))
                return MeasuresLastTime.Max(t => t.Value);
            return DateTime.MinValue;
        }

        public DateTime GetOldestLastTimestampReadFromLog()
        {
            if ((MeasuresLastTime != null) && (MeasuresLastTime.Count > 0))
                return MeasuresLastTime.Min(t => t.Value);
            return DateTime.MinValue;
        }

        public bool IsMontlyMeasurePresent(OutType otGrandezza, int year, int month)
        {
            DaysIntervalsCollection mp;
            if (!MeasuresRange.TryGetValue(otGrandezza, out mp))
                return false;
            return mp.ContainsInMonth(year, month);
        }

        public bool UpdateLast(OutType Grandezza, DateTime timestamp)
        {
            try
            {
                DateTime ActualValue;
                if (!MeasuresLastTime.TryGetValue(Grandezza, out ActualValue))
                {
                    MeasuresLastTime[Grandezza] = timestamp;
                }
                else
                {
                    if (timestamp > ActualValue)
                        MeasuresLastTime[Grandezza] = timestamp;
                    else
                        return false;
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        #endregion
    }
}
