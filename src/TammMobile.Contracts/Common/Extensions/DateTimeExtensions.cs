using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Collections.ObjectModel;
using DBEnum;
using CommonResources = TammMobile.Resources.Common.Resources;
using TammMobile.Contracts;
using System.Threading;

namespace TammMobile.Common.Extensions
{
    public static class DateTimeExtensions
    {
        public const string DateFormatString = "dd/MM/yyyy";
        public const string TimeFormatString = "HH:mm";
        public const string ItalianTimeFormatString = "HH.mm";
        public const string IT_DateTimeFormat = "dd/MM/yyyy HH.mm";
        public const string FullDateTimeFormatString = "dd/MM/yyyy HH.mm.ss";
        public const string DateTimeFormatString = "dd/MM/yyyy HH:mm";

        public static string PackTimeHHmm(this TimeSpan? value)
        {
            return PackTimeHHmm(value != null ? DateTime.Now.Date.Add(value.Value) : (DateTime?)null);
        }

        public static string PackTimeHHmm(this TimeSpan value)
        {
            return PackTimeHHmm(DateTime.Now.Date.Add(value));
        }

        public static string PackTimeHHmm(this DateTime? value)
        {
            string hoursAndMinutes = value?.ToString("HHmm", CultureInfo.InvariantCulture);
            return hoursAndMinutes;
        }

        public static TimeSpan? UnPackTimeHHmm(this string value)
        {
            if (value.IsNullOrEmpty())
                return null;

            TimeSpan? tsUnPacked = null;

            string hoursAndminutes = value.With(x => x.PadLeft(4, '0'), null);
            if (!hoursAndminutes.IsNullOrEmpty())
            {
                int hours;
                int minutes;

                bool validHours = int.TryParse(hoursAndminutes.Substring(0, 2), out hours) && hours < 24;
                bool validMinutes = int.TryParse(hoursAndminutes.Substring(2, 2), out minutes) && minutes <= 59;

                if (validHours && validMinutes)
                {
                    tsUnPacked = new TimeSpan(hours, minutes, 0);
                }
            }

            return tsUnPacked;
        }

        public static string PackDateYYYYMMDD(this DateTime? value)
        {
            string dtPacked = value?.ToString("YYYYMMdd", CultureInfo.InvariantCulture);
            return dtPacked;
        }

        public static DateTime? UnPackDateYYYYMMDD(this string value)
        {
            DateTime? dtUnPacked = null;

            int? year = value.SubstringSafe(0, 4).TryParseAsInt();
            int? month = value.SubstringSafe(4, 2).TryParseAsInt();
            int? day = value.SubstringSafe(6, 2).TryParseAsInt();

            if (year != null && month != null && day != null)
            {
                dtUnPacked = new DateTime(year.Value, month.Value, day.Value);
            }

            return dtUnPacked;
        }

        public static string PackDateTimeyyyyMMddHHmmss(this DateTime value)
        {
            return value.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        }

        public static string PackDateTimeyyyyMMddHHmmss(this DateTime? value)
        {
            return value?.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        }

        public static DateTime? UnPackDateTimeyyyyMMddHHmmss(this string value)
        {
            DateTime dtParsed;
            return DateTime.TryParseExact(value, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed) ? dtParsed : (DateTime?)null;
        }

        public static string PackDateTimeyyyyMMddHHmm(this DateTime value)
        {
            return value.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);
        }

        public static string PackDateTimeyyyyMMddHHmm(this DateTime? value)
        {
            return value?.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);
        }

        public static DateTime? UnPackDateTimeyyyyMMddHHmm(this string value)
        {
            DateTime dtParsed;
            return DateTime.TryParseExact(value, "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed) ? dtParsed : (DateTime?)null;
        }

        public static string ToYearsAndMonthsAndDaysAndHoursSince(this DateTime dtUpTo, DateTime dtFrom)
        {
            int[] monthDays = new int[12] { 31, -1, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            int increment = 0;

            if (dtFrom.Day > dtUpTo.Day)
            {
                increment = monthDays[dtFrom.Month - 1];
            }

            int days, months, years;
            int hours = 0;

            if (increment == -1)
            {
                if (DateTime.IsLeapYear(dtFrom.Year))
                {
                    increment = 29;
                }
                else
                {
                    increment = 28;
                }
            }

            if (increment != 0)
            {
                days = (dtUpTo.Day + increment) - dtFrom.Day;
                increment = 1;
            }
            else
            {
                days = dtUpTo.Day - dtFrom.Day;
            }

            if ((dtFrom.Month + increment) > dtUpTo.Month)
            {
                months = (dtUpTo.Month + 12) - (dtFrom.Month + increment);
                increment = 1;
            }
            else
            {
                months = (dtUpTo.Month) - (dtFrom.Month + increment);
                increment = 0;
            }

            years = dtUpTo.Year - (dtFrom.Year + increment);

            hours = dtUpTo.Hour - dtFrom.Hour;

            return string.Format(CommonResources.YearsAndMonthsAndDaysAndHoursFormat, years, months, days, hours);
        }

        public static DateTime ToNextMonthFirstDay(this DateTime value)
        {
            DateTime dtNextMonth = value.AddMonths(1);
            DateTime dtNextMonthFirstDay = new DateTime(dtNextMonth.Year, dtNextMonth.Month, 1).Date;
            return dtNextMonthFirstDay;
        }

        public static int ToTotalSecondsFromMidnight(this DateTime value)
        {
            int totalSeconds = (value.Hour * 3600) + (value.Minute * 60) + value.Second;
            return totalSeconds;
        }

        public static DateTime ParseAsDateTime(this string value)
        {
            List<string> formatsList = new List<string>
            {
                string.Format("{0} {1}", DateFormatString, TimeFormatString),
                string.Format("{0} {1}", DateFormatString, ItalianTimeFormatString)
            };
            DateTime dtParsed = DateTime.ParseExact(value, formatsList.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None);
            return dtParsed;
        }

        public static TimeSpan ParseAsTime(this string value)
        {
            List<string> formatsList = new List<string>
            {
                string.Format("{0}", TimeFormatString),
                string.Format("{0}", ItalianTimeFormatString)
            };
            DateTime dtParsed = DateTime.ParseExact(value, formatsList.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None);
            TimeSpan tsParsed = dtParsed - dtParsed.Date;
            return tsParsed;
        }

        public static DateTime? TryParseAsDateTime(this string value)
        {
            List<string> formatsList = new List<string>
            {
                string.Format("{0} {1}", DateFormatString, TimeFormatString),
                string.Format("{0} {1}", DateFormatString, ItalianTimeFormatString)
            };

            DateTime dtParsed;
            bool parsed = DateTime.TryParseExact(value, formatsList.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed);
            return parsed ? (DateTime?)dtParsed : null;
        }

        public static TimeSpan? TryParseAsTime(this string value)
        {
            List<string> formatsList = new List<string>
            {
                string.Format("{0}", TimeFormatString),
                string.Format("{0}", ItalianTimeFormatString)
            };

            DateTime dtParsed;
            TimeSpan? tsParsed = null;
            if (DateTime.TryParseExact(value, formatsList.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed))
                tsParsed = dtParsed - dtParsed.Date;

            return tsParsed;
        }

        public static TimeSpan? ExtractTime(this DateTime? value)
        {
            return value.With(x => new TimeSpan(x.Value.Hour, x.Value.Minute, x.Value.Second), (TimeSpan?)null);
        }

        //public static DateTime UnixSecondsToLocalTime(this uint seconds)
        //{
        //    DateTime dtUtc = seconds.UnixSecondsToUtcTime();
        //    return dtUtc.ToLocalTime();
        //}

        public static DateTime UnixSecondsToUtcTime(this uint seconds)
        {
            DateTime dtUtc = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(seconds);
            return dtUtc;
        }

        public static uint ToUnixSeconds(this DateTime dt)
        {
            DateTime dtEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            uint seconds = Convert.ToUInt32((dt - dtEpoch).TotalSeconds, CultureInfo.InvariantCulture);
            return seconds;
        }

        public static TimeZoneInfo.AdjustmentRule GetAdjustmentRuleFromDate(this TimeZoneInfo timeZone, DateTime date)
        {
            TimeZoneInfo.AdjustmentRule adjustmentRule = null;

            TimeZoneInfo.AdjustmentRule[] adjustments = timeZone.GetAdjustmentRules();

            if (adjustments != null && adjustments.Length > 0)
                adjustmentRule = adjustments.FirstOrDefault(x => date >= x.DateStart && date <= x.DateEnd);

            return adjustmentRule;
        }

        public static KnownTimeZoneValue? ToKnownTimeZone(this TimeZoneInfo tzi)
        {
            KnownTimeZoneValue knownTimeZone;
            return DBEnum<KnownTimeZoneValue>.TryParseDBDescription(tzi.Id, out knownTimeZone) ? knownTimeZone : (KnownTimeZoneValue?)null;
        }

        public static TimeZoneInfo ToTimeZoneInfo(this KnownTimeZoneValue? knownTimeZone)
        {
            return knownTimeZone?.ToTimeZoneInfo();
        }

        public static TimeZoneInfo ToTimeZoneInfo(this KnownTimeZoneValue knownTimeZone)
        {
            ReadOnlyCollection<TimeZoneInfo> timeZones = TimeZoneInfo.GetSystemTimeZones();
            TimeZoneInfo tzi = timeZones.FirstOrDefault(x => x.Id == DBEnum<KnownTimeZoneValue>.GetDBDescription(knownTimeZone, DBEnum<KnownTimeZoneValue>.GetDBValue(knownTimeZone)));
            return tzi;
        }

        public static KnownTimeZoneValue? ToKnownTimeZone(this short offsetMinutes)
        {
            ReadOnlyCollection<TimeZoneInfo> timeZones = TimeZoneInfo.GetSystemTimeZones();
            TimeZoneInfo tzi = timeZones.FirstOrDefault(x => x.BaseUtcOffset.TotalMinutes == offsetMinutes);

            foreach (KnownTimeZoneValue knownTimeZone in DBEnum<KnownTimeZoneValue>.GetConstants())
            {
                string timeZoneID = DBEnum<KnownTimeZoneValue>.GetDBDescription(knownTimeZone, DBEnum<KnownTimeZoneValue>.GetDBValue(knownTimeZone));
                TimeZoneInfo tzi2 = timeZones.FirstOrDefault(x => x.Id == timeZoneID);
                if (tzi2 != null && tzi2.BaseUtcOffset.TotalMinutes == offsetMinutes)
                    return knownTimeZone;
            }
            return null;
        }

        public static string AsFormattedDateTimeString(this DateTime value)
        {
            return AsFormattedDateTimeString((DateTime?)value);
        }

        public static string AsFormattedDateTimeString(this DateTime value, string format)
        {
            return AsFormattedDateTimeString((DateTime?)value, format);
        }

        public static string AsFormattedDateTimeString(this DateTime? value)
        {
            return AsFormattedDateTimeString(value, FullDateTimeFormatString);
        }

        public static string AsFormattedDateTimeString(this DateTime? value, string format)
        {
            return value?.ToString(format, Thread.CurrentThread.CurrentUICulture);
        }

        public static DateTime? GetLastDateTime(this IEnumerable<DateTime?> dateTimes)
        {
            return dateTimes.Any(x => x.HasValue) ?
                (DateTime?)dateTimes.Where(x => x.HasValue)
                       .Max(y => y.Value) : null;
        }
    }
}
