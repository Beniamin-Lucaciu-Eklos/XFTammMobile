using SACObjects.Abstractions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SACObjects.Abstractions.SharedHelpers
{
    public static class CalendarHelper
    {
        public static DateTime FirstDayOfMonth(DateTime Timestamp)
        {
            return new DateTime(Timestamp.Year, Timestamp.Month, 1);
        }
        public static DateTime LastDayOfMonth(DateTime Timestamp)
        {
            return FirstDayOfMonth(Timestamp).AddMonths(1).AddDays(-1);
        }

        public static DateTime GetStartOfDaylightSaving(int year)
        {
            try
            {
                return SacApplication.Current.GetDateTimeService().CurrentTimeZone.GetDaylightChanges(year).Start;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        public static DateTime GetEndOfDaylightSaving(int year)
        {
            try
            {
                return SacApplication.Current.GetDateTimeService().CurrentTimeZone.GetDaylightChanges(year).End;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        ////Determina se la prima ora del giorno (convenzionale) indicato è in DST
        //public static bool DstDay(DateTime convdate, TimeSpan ofg)
        //{
        //    if (ofg <= new TimeSpan(2, 0, 0))
        //        return (convdate > CalendarHelper.GetStartOfDaylightSaving(convdate.Year) && convdate <= CalendarHelper.GetEndOfDaylightSaving(convdate.Year)); //Elettrico
        //    else
        //        return (convdate >= CalendarHelper.GetStartOfDaylightSaving(convdate.Year) && convdate < CalendarHelper.GetEndOfDaylightSaving(convdate.Year)); //GAS
        //}

        /// <summary>
        /// Calcola l'intervallo di tempo da introdurre come DST per l'anno indicato
        /// </summary>
        /// <param name="year">Anno in cui calcolare il DST</param>
        /// <returns>Quantitativo di DST per l'anno indicato</returns>
        public static TimeSpan GetIntervalOfDaylightSaving(int year)
        {
            try
            {
                return SacApplication.Current.GetDateTimeService().CurrentTimeZone.GetDaylightChanges(year).Delta;
            }
            catch
            {
                return TimeSpan.Zero;
            }
        }

        /// <summary>
        /// Verifica se al momento del timestamp sarebbe da applicare il DST
        /// </summary>
        /// <param name="dtWithoutDST"></param>
        /// <returns></returns>
        public static bool TimeStampInDstRange(DateTime dtWithoutDST)
        {
            return dtWithoutDST > GetStartOfDaylightSaving(dtWithoutDST.Year) && dtWithoutDST < GetEndOfDaylightSaving(dtWithoutDST.Year);
        }

        /// <summary>
        /// Se il timestamp è in fascia di DST riporta il quantitativo di tempo di cui andrebbe modificato, 0 altrimenti
        /// </summary>
        /// <param name="timestamp">Ora da verificare</param>
        /// <returns>Quantitativo di tempo da applicare al timestamp per portarlo in regime di DST</returns>
        public static TimeSpan GetOffsetDST(DateTime timestamp)
        {
            return TimeStampInDstRange(timestamp) ? GetIntervalOfDaylightSaving(timestamp.Year) : TimeSpan.Zero;
        }

        ///// <summary>
        ///// Ritorna l'ora attuale nel fuso passato come parametro. Viene mantenuta l'ora legale ipotizzando che valga ugualmente.
        ///// </summary>
        ///// <param name="timezoneOffset">Fuso orario destinazione</param>
        ///// <returns>Ora attuale nel fuso destinazione </returns>
        //public static DateTime GetNowTranslatedToSite(sbyte timezoneOffset)
        //{
        //    DateTime now = DateTime.Now;
        //    double localTimezoneOffset = TimeZone.CurrentTimeZone.GetUtcOffset(now).TotalHours;
        //    if (now.IsDaylightSavingTime())        //se in regime di ora legale ....
        //        localTimezoneOffset--;             //... devo ridurre di uno la differenza tra la mia ora ed il GMT
        //    return now.AddHours(timezoneOffset - localTimezoneOffset); //Applico la differenza di fusi all'ora attuale. L'eventuale ora legale si ripercuote sull'ora finale
        //}

        /// <summary>
        /// Ritorna l'orario locale passato come parametro nel fuso nel fuso passato come parametro. 
        /// Viene mantenuta l'ora legale ipotizzando che valga ugualmente.
        /// </summary>
        /// <param name="timezoneOffset">Fuso orario destinazione</param>
        /// <returns>Ora attuale nel fuso destinazione </returns>
        //public static DateTime GetDateTimeTranslatedToSite(DateTime original, sbyte timezoneOffset)
        //{
        //    double localTimezoneOffset = TimeZone.CurrentTimeZone.GetUtcOffset(original).TotalHours;
        //    if (original.IsDaylightSavingTime())        //se in regime di ora legale ....
        //        localTimezoneOffset--;             //... devo ridurre di uno la differenza tra la mia ora ed il GMT
        //    return original.AddHours(timezoneOffset - localTimezoneOffset); //Applico la differenza di fusi all'ora attuale. L'eventuale ora legale si ripercuote sull'ora finale
        //}

        /// <summary>
        /// Verifica se la data è nelle 'vicinanze' del primo del mese
        /// </summary>
        /// <param name="LessDay"></param>
        /// <param name="MoreDay"></param>
        /// <returns></returns>
        public static bool IsNearMonthBegin(DateTime x, int less, int more)
        {
            return x.Day <= more || x.AddDays(less).Day < x.Day;
        }

        /// <summary>
        /// Metodo di validazione di una data/ora senza ricorrere alle gestione delle eccezioni
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <param name="day"></param>
        /// <param name="hour"></param>
        /// <param name="minute"></param>
        /// <param name="second"></param>
        /// <returns>True se i parametri passati formano una data/ora valida (a prescindere da considerazioni di DST)</returns>
        public static bool IsAValidDate(int year, int month, int day, int hour, int minute, int second)
        {
            //Il costruttore della date dime lancia due eccezioni: la ArgumentOutOfRangeException e la 
            //ArgumentException. tutto il controllo sulle date che segue è fatto per impedire che un costruttore 
            //chiamato con questi parametri lanci la ArgumentOutOfRangeException.
            //La ArgumentException invece viene lanciata quando la data costruita ha un numero di ticks pari a
            //DateTime.MinValue o a DateTime.MaxValue. Non sono in grado di calcolare questi due valori di numero
            //di tick ma so che il DateTime.MinValue corrisponde alla data 00:00:00.0000000, January 1, 0001.
            //mentre il DateTime.MaxValue corrisponde alla data  23:59:59.9999999, December 31, 9999. 
            //Quindi se faccio in modo che i numeri relativi a queste due date non passino il controllo avro'
            //evitato anche i casi che lanciano la ArgumentException. Per questo motivo giudico non valide le
            //date aventi anno 1 e anno 9999. Tanto non avro' mai date interessanti con questi anni

            //if (((year < 1) || (year > 9999)) ||
            if (year < 2 || year > 9998 ||
                month < 1 || month > 12 ||
                day < 1 || day > DateTime.DaysInMonth(year, month) ||
                hour < 0 || hour > 23 ||
                minute < 0 || minute > 59 ||
                second < 0 || second > 59)
            {
                return false;
            }
            return true;
        }

    }

    public static class EpochLibrary
    {
        public class Epoch
        {
            public Epoch(DateTime x) { Value = x; }
            public Epoch(int year, DateTimeKind kind) { Value = new DateTime(year, 1, 1, 0, 0, 0, kind); }

            public readonly DateTime Value;
            /// <summary>
            /// Calcola il DateTime corrispondente all'Epoch Time indicato
            /// </summary>
            public DateTime ToDateTime(uint mtime)
            {
                return Value + TimeSpan.FromSeconds(mtime);
            }
            /// <summary>
            /// Calcola il DateTime corrispondente all'Epoch Time indicato
            /// </summary>
            public DateTime ToDateTime(double mtime)
            {
                return Value + TimeSpan.FromSeconds(mtime);
            }
            /// <summary>
            /// Calcola l'Epoch Time (numero di secondi dall EPOCH) corrispondente al DateTime indicato
            /// </summary>
            public uint FromDateTime(DateTime timestamp)
            {
                if (Value.Kind == DateTimeKind.Utc && timestamp.Kind == DateTimeKind.Local)
                    throw new ArgumentException("DateTime not in UTC", "timestamp");
                return timestamp >= Value ? (uint)(timestamp - Value).TotalSeconds : 0;
            }
        }
        //EPOCH is 01/01/1970 at 00:00:00 UTC
        public static readonly Epoch Unix = new Epoch(1970, DateTimeKind.Utc);
        //EPOCH is 01/01/2000 at 00:00:00 UTC
        public static readonly Epoch ZigBee = new Epoch(2000, DateTimeKind.Utc);
        //EPOCH is 01/01/2001 at 00:00:00
        public static readonly Epoch Millenniumm = new Epoch(2001, DateTimeKind.Unspecified);
        //EPOCH is 01/01/1970 at 00:00:00 Local
        public static readonly Epoch UintLocal = new Epoch(1970, DateTimeKind.Unspecified);
    }

    public static class TimeZoneExtensions
    {
        static class DaysOfDstChange
        {
            static Dictionary<int, Dictionary<TimeZoneInfo, (DateTime, DateTime)>> Diz;
            static DaysOfDstChange()
            {
                Diz = new Dictionary<int, Dictionary<TimeZoneInfo, (DateTime, DateTime)>>();
            }
            public static bool GetFor(int year, TimeZoneInfo tz, out DateTime DstBegin, out DateTime DstEnd)
            {
                lock (Diz)
                {
                    if (!Diz.TryGetValue(year, out Dictionary<TimeZoneInfo, (DateTime, DateTime)> yearDiz))
                    {
                        yearDiz = new Dictionary<TimeZoneInfo, (DateTime, DateTime)>();
                        Diz[year] = yearDiz;
                    }
                    if (yearDiz.TryGetValue(tz, out (DateTime, DateTime) result))
                    {
                        DstBegin = result.Item1;
                        DstEnd = result.Item2;
                    }
                    else
                    {
                        TimeZoneInfo.AdjustmentRule adjustmentRule = tz.GetAdjustmentRuleForYear(year);
                        DateTime? a = adjustmentRule?.GetDaylightTransitionStartForYear(year);
                        DateTime? b = adjustmentRule?.GetDaylightTransitionEndForYear(year);
                        if (a.HasValue && b.HasValue)
                        {
                            DstBegin = a.Value;
                            DstEnd = b.Value;
                        }
                        else
                        {
                            DstBegin = DstEnd = DateTime.MinValue;
                        }
                        yearDiz[tz] = (DstBegin, DstEnd);
                    }
                }
                return (DstBegin > DateTime.MinValue && DstEnd < DateTime.MaxValue);
            }
        }

        /// <summary>
        /// Gets the Daylight Savings Time start date for the given year.
        /// </summary>
        /// <param name="adjustmentRule"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public static (DateTime?, DateTime?) GetCachedDaylightTransitionForYear(this TimeZoneInfo timeZoneInfo, int year)
        {
            if (DaysOfDstChange.GetFor(year, timeZoneInfo, out DateTime DstBegin, out DateTime DstEnd))
                return (DstBegin, DstEnd);
            return (null, null);
        }


        /// <summary>
        /// Gets the TimeZoneInfo.AdjustmentRule in effect for the given year.
        /// </summary>
        /// <param name="timeZoneInfo"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        private static TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForYear(this TimeZoneInfo timeZoneInfo, int year)
        {
            return timeZoneInfo.GetAdjustmentRules().FirstOrDefault(adjustment => adjustment.DateStart.Year <= year && adjustment.DateEnd.Year >= year);
        }

        /// <summary>
        /// Gets the Daylight Savings Time start date for the given year.
        /// </summary>
        /// <param name="adjustmentRule"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        private static DateTime GetDaylightTransitionStartForYear(this TimeZoneInfo.AdjustmentRule adjustmentRule, int year)
        {
            return adjustmentRule.DaylightTransitionStart.GetDateTimeForYear(year);
        }

        /// <summary>
        /// Gets the Daylight Savings Time end date for the given year.
        /// </summary>
        /// <param name="adjustmentRule"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        private static DateTime GetDaylightTransitionEndForYear(this TimeZoneInfo.AdjustmentRule adjustmentRule, int year)
        {
            return adjustmentRule.DaylightTransitionEnd.GetDateTimeForYear(year);
        }

        /// <summary>
        /// Gets the date of the transition for the given year.
        /// </summary>
        /// <param name="transitionTime"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        private static DateTime GetDateTimeForYear(this TimeZoneInfo.TransitionTime transitionTime, int year)
        {
            if (transitionTime.IsFixedDateRule)
            {
                return GetFixedDateRuleDate(transitionTime, year);
            }
            else
            {
                return GetFloatingDateRuleDate(transitionTime, year);
            }
        }

        private static DateTime GetFixedDateRuleDate(TimeZoneInfo.TransitionTime transitionTime, int year)
        {
            return new DateTime(year,
                               transitionTime.Month,
                               transitionTime.Day,
                               transitionTime.TimeOfDay.Hour,
                               transitionTime.TimeOfDay.Minute,
                               transitionTime.TimeOfDay.Second,
                               DateTimeKind.Unspecified);
        }

        private static DateTime GetFloatingDateRuleDate(TimeZoneInfo.TransitionTime transitionTime, int year)
        {
            // For non-fixed date rules, get local calendar
            Calendar localCalendar = CultureInfo.CurrentCulture.Calendar;

            // Get first day of week for transition
            // For example, the 3rd week starts no earlier than the 15th of the month
            int startOfWeek = transitionTime.Week * 7 - 6;

            // What day of the week does the month start on?
            int firstWeedayOfMonth = (int)localCalendar.GetDayOfWeek(new DateTime(year, transitionTime.Month, 1));

            // Determine how much start date has to be adjusted
            int transitionDay;
            int changeDayOfWeek = (int)transitionTime.DayOfWeek;
            if (firstWeedayOfMonth <= changeDayOfWeek)
                transitionDay = startOfWeek + (changeDayOfWeek - firstWeedayOfMonth);
            else
                transitionDay = startOfWeek + 7 - firstWeedayOfMonth + changeDayOfWeek;

            // Adjust for months with no fifth week
            if (transitionDay > localCalendar.GetDaysInMonth(year, transitionTime.Month))
                transitionDay -= 7;

            return new DateTime(year,
                       transitionTime.Month,
                       transitionDay,
                       transitionTime.TimeOfDay.Hour,
                       transitionTime.TimeOfDay.Minute,
                       transitionTime.TimeOfDay.Second,
                       DateTimeKind.Unspecified);
        }
    }
}