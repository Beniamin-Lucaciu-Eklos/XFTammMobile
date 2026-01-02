using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using TimeZoneConverter;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class DateTimeExtensions
{
    public const string ItalianTimeFormatString = "HH:mm";
    private const string TimeFormatStringWithPoint = "HH.mm";
    public const string ItalianDateFormatString = "dd/MM/yyyy";
    public const string EnglishDateFormatString = "MM/dd/yyyy";
    private const string ItalianFullDateTimeFormatString = "dd/MM/yyyy HH:mm:ss";
    private const string EnglishFullDateTimeFormatString = "MM/dd/yyyy HH:mm:ss";
    private const string ItalianDateTimeWithoutSecondsFormatString = "dd/MM/yyyy HH:mm";
    private const string EnglishDateTimeWithoutSecondsFormatString = "MM/dd/yyyy HH:mm";

    /// <summary>
    /// Checks if not MinValue nor MaxValue
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsValid(this DateTime value)
    {
        return value != DateTime.MinValue && value != DateTime.MaxValue;
    }

    /// <summary>
    /// Checks if not null nor MinValue nor MaxValue
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool IsValid(this DateTime? value)
    {
        return value is not null && value != DateTime.MinValue && value != DateTime.MaxValue;
    }

    public static bool Expired(this DateTime expirationDate, DateTime? other = null)
    {
        return Expired((DateTime?)expirationDate, other);
    }

    public static bool Expired(this DateTime? expirationDate, DateTime? other = null)
    {
        return expirationDate.HasValue && expirationDate.Value.CompareTo(other ?? DateTime.Now) < 0;
    }

    public static uint ToUIntMilliseconds(this TimeSpan timeSpan)
    {
        return Convert.ToUInt32(timeSpan.TotalMilliseconds);
    }

    public static int ToIntMilliseconds(this TimeSpan timeSpan)
    {
        return Convert.ToInt32(timeSpan.TotalMilliseconds);
    }

    public static string ToISO8601(this DateTime value)
    {
        return value.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'", CultureInfo.InvariantCulture);
    }

    public static string TryPackTimeHHmm(this TimeSpan? value)
    {
        return TryPackTimeHHmm(value is not null ? DateTime.Now.Date.Add(value.Value) : null);
    }

    public static string PackTimeHHmm(this TimeSpan value)
    {
        return PackTimeHHmm(DateTime.Now.Date.Add(value));
    }

    public static string TryPackTimeHHmmss(this TimeSpan? value)
    {
        return TryPackTimeHHmmss(value is not null ? DateTime.Now.Date.Add(value.Value) : null);
    }

    public static string PackTimeHHmmss(this TimeSpan value)
    {
        return PackTimeHHmmss(DateTime.Now.Date.Add(value));
    }

    public static string TryPackTimeHHmm(this DateTime? value)
    {
        string hoursAndMinutes = value is not null ? value.Value.ToString("HHmm", CultureInfo.InvariantCulture) : null;
        return hoursAndMinutes;
    }

    public static string TryPackTimeHHmmss(this DateTime? value)
    {
        string hhmmss = value is not null ? value.Value.ToString("HHmmss", CultureInfo.InvariantCulture) : null;
        return hhmmss;
    }

    public static string PackTimeHHmm(this DateTime value)
    {
        string hoursAndMinutes = value.ToString("HHmm", CultureInfo.InvariantCulture);
        return hoursAndMinutes;
    }

    public static string PackTimeHHmmss(this DateTime value)
    {
        string hhmmss = value.ToString("HHmmss", CultureInfo.InvariantCulture);
        return hhmmss;
    }

    public static TimeSpan? TryUnPackTimeHHmm(this string value)
    {
        if (value.IsNullOrWhiteSpace())
            return null;

        TimeSpan? tsUnPacked = null;

        string hhmm = value?.PadLeft(4, '0');
        if (!hhmm.IsNullOrWhiteSpace())
        {
            int hours;
            int minutes;

            bool validHours = int.TryParse(hhmm.Substring(0, 2), out hours) && hours < 24;
            bool validMinutes = int.TryParse(hhmm.Substring(2, 2), out minutes) && minutes <= 59;

            if (validHours && validMinutes)
            {
                tsUnPacked = new TimeSpan(hours, minutes, 0);
            }
        }

        return tsUnPacked;
    }

    public static TimeSpan? TryUnPackTimeHHmmss(this string value)
    {
        if (value.IsNullOrWhiteSpace())
            return null;

        TimeSpan? tsUnPacked = null;

        string hhmmss = value.PadLeft(6, '0');
        if (!hhmmss.IsNullOrWhiteSpace())
        {
            int hours;
            int minutes;
            int seconds;

            bool validHours = int.TryParse(hhmmss.Substring(0, 2), out hours) && hours < 24;
            bool validMinutes = int.TryParse(hhmmss.Substring(2, 2), out minutes) && minutes <= 59;
            bool validSeconds = int.TryParse(hhmmss.Substring(4, 2), out seconds) && seconds <= 59;

            if (validHours && validMinutes && validSeconds)
            {
                tsUnPacked = new TimeSpan(hours, minutes, seconds);
            }
        }

        return tsUnPacked;
    }

    public static string TryPackDate(this DateTime? value, string format)
    {
        return TryPackDate(value, format, CultureInfo.InvariantCulture);
    }

    public static string TryPackDate(this DateTime? value, string format, CultureInfo ci)
    {
        string dtPacked = value is not null ? value.Value.ToString(format, ci) : null;
        return dtPacked;
    }

    public static string PackDateTimeyyyyMMddHHmmss(this DateTime value)
    {
        return value.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
    }

    public static string PackDateTimeyyyyMMddHHmmssfff(this DateTime value)
    {
        return value.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
    }

    public static string PackDateyyyyMMdd(this DateTime value)
    {
        return value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
    }

    public static string TryPackDateTimeyyyyMMddHHmmss(this DateTime? value)
    {
        return value is not null ? value.Value.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) : null;
    }

    public static string TryPackDateTimeyyyyMMddHHmmssfff(this DateTime? value)
    {
        return value is not null ? value.Value.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture) : null;
    }

    public static DateTime? TryUnPackDateTimeyyyyMMddHHmmss(this string value)
    {
        DateTime dtParsed;
        return DateTime.TryParseExact(value, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed) ? dtParsed : (DateTime?)null;
    }

    public static DateTime? TryUnPackDateTimeddMMyyHHmmss(this string value)
    {
        DateTime dtParsed;
        return DateTime.TryParseExact(value, "ddMMyyHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed) ? dtParsed : (DateTime?)null;
    }

    public static string PackDateTimeyyyyMMddHHmm(this DateTime value)
    {
        return value.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);
    }

    public static string TryPackDateTimeyyyyMMddHHmm(this DateTime? value)
    {
        return value is not null ? value.Value.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture) : null;
    }

    public static DateTime? TryUnPackDateTimeyyyyMMddHHmm(this string value)
    {
        DateTime dtParsed;
        var result = DateTime.TryParseExact(value, "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed) ? dtParsed : (DateTime?)null;
        return result;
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

    public static DateTime? TryParseAsDateTime(this string value, string format, CultureInfo cultureInfo, DateTimeStyles styles)
    {
        if (DateTime.TryParseExact(value, format, cultureInfo, styles, out DateTime parsed))
            return parsed;

        return null;
    }

    public static TimeSpan ParseAsTime(this string value)
    {
        List<string> formatsList = new List<string>();
        formatsList.Add(string.Format("{0}", ItalianTimeFormatString));
        formatsList.Add(string.Format("{0}", TimeFormatStringWithPoint));
        DateTime dtParsed = DateTime.ParseExact(value, formatsList.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None);
        TimeSpan tsParsed = dtParsed - dtParsed.Date;
        return tsParsed;
    }

    public static TimeSpan? TryParseAsTime(this string value)
    {
        List<string> formatsList = new List<string>();
        formatsList.Add(string.Format("{0}", ItalianTimeFormatString));
        formatsList.Add(string.Format("{0}", TimeFormatStringWithPoint));

        DateTime dtParsed;
        TimeSpan? tsParsed = null;
        if (DateTime.TryParseExact(value, formatsList.ToArray(), CultureInfo.InvariantCulture, DateTimeStyles.None, out dtParsed))
            tsParsed = dtParsed - dtParsed.Date;

        return tsParsed;
    }

    public static TimeSpan? TryExtractTime(this DateTime? value)
    {
        return value.IfNotNull(x => new TimeSpan(x.Value.Hour, x.Value.Minute, x.Value.Second), () => (TimeSpan?)null);
    }

    public static DateTime UnixSecondsToLocalTime(this uint seconds)
    {
        DateTime dtUtc = seconds.UnixSecondsToUtcTime();
        return dtUtc.ToLocalTime();
    }

    public static DateTime UnixSecondsToUtcTime(this uint seconds)
    {
        DateTime dtUtc = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(seconds);
        return dtUtc;
    }

    public static uint ToUnixSeconds(this DateTime dt)
    {
        DateTime dtEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        uint seconds = System.Convert.ToUInt32((dt - dtEpoch).TotalSeconds, CultureInfo.InvariantCulture);
        return seconds;
    }

    public static TimeZoneInfo.AdjustmentRule GetAdjustmentRuleFromDate(this TimeZoneInfo timeZone, DateTime date)
    {
        TimeZoneInfo.AdjustmentRule adjustmentRule = null;

        TimeZoneInfo.AdjustmentRule[] adjustments = timeZone.GetAdjustmentRules();

        if (adjustments is not null && adjustments.Length > 0)
            adjustmentRule = adjustments.FirstOrDefault(x => date >= x.DateStart && date <= x.DateEnd);

        return adjustmentRule;
    }

    public static string GetDateFormat(this CultureInfo ci)
    {
        return ci.TwoLetterISOLanguageName == "it" ? ItalianDateFormatString : EnglishDateFormatString;
    }

    public static string AsFormattedDateString(this DateTime value)
    {
        var ci = CultureInfo.CurrentCulture;
        return AsFormattedDateStringCore((DateTime?)value, GetDateFormat(ci), ci);
    }

    public static string AsFormattedDateString(this DateTime value, CultureInfo ci)
    {
        return AsFormattedDateStringCore((DateTime?)value, GetDateFormat(ci), ci);
    }

    public static string AsFormattedDateString(this DateTime? value)
    {
        var ci = CultureInfo.CurrentCulture;
        return AsFormattedDateStringCore(value, GetDateFormat(ci), ci);
    }

    public static string AsFormattedDateString(this DateTime? value, CultureInfo ci)
    {
        return AsFormattedDateStringCore(value, GetDateFormat(ci), ci);
    }

    private static string AsFormattedDateStringCore(this DateTime? value, string formatDate, CultureInfo ci)
    {
        return value is not null ? value.Value.ToString(formatDate, ci) : null;
    }

    public static string GetDateTimeFormat(this CultureInfo ci)
    {
        return ci.TwoLetterISOLanguageName == "it" ? ItalianFullDateTimeFormatString : EnglishFullDateTimeFormatString;
    }

    public static string GetDateTimeWithoutSecondsFormat(this CultureInfo ci)
    {
        return ci.TwoLetterISOLanguageName == "it" ? ItalianDateTimeWithoutSecondsFormatString : EnglishDateTimeWithoutSecondsFormatString;
    }

    public static string AsFormattedDateTimeString(this DateTime value)
    {
        var ci = CultureInfo.CurrentCulture;
        return AsFormattedDateTimeStringCore((DateTime?)value, ci.GetDateTimeFormat(), ci);
    }

    public static string AsFormattedDateTimeString(this DateTime value, string format)
    {
        return AsFormattedDateTimeStringCore((DateTime?)value, format, CultureInfo.CurrentCulture);
    }

    public static string AsFormattedDateTimeString(this DateTime? value)
    {
        var ci = CultureInfo.CurrentCulture;
        return AsFormattedDateTimeStringCore(value, ci.GetDateTimeFormat(), ci);
    }

    public static string AsFormattedDateTimeString(this DateTime? value, string format)
    {
        return AsFormattedDateTimeStringCore(value, format, CultureInfo.CurrentCulture);
    }

    public static string AsFormattedDateTimeString(this DateTime? value, string format, CultureInfo cultureInfo)
    {
        return AsFormattedDateTimeStringCore(value, format, cultureInfo);
    }

    private static string AsFormattedDateTimeStringCore(this DateTime? value, string format, CultureInfo cultureInfo)
    {
        return value is not null ? value.Value.ToString(format, cultureInfo) : null;
    }

    public static DateTime? GetLastDateTime(this IEnumerable<DateTime?> dateTimes)
    {
        return dateTimes.Any(x => x.HasValue) ?
            (DateTime?)dateTimes.Where(x => x.HasValue)
                   .Max(y => y.Value) : null;
    }

    public static TimeSpan HHmmOnly(this TimeSpan value)
    {
        return new TimeSpan(value.Hours, value.Minutes, 0);
    }

    public static TimeSpan? HHmmOnly(this TimeSpan? value)
    {
        return value is not null ? new TimeSpan(value.Value.Hours, value.Value.Minutes, 0) : null;
    }

    public static DateTime? GetDaylightSavingsTransitionStartDay(this DateTime referenceDate, TimeZoneInfo timeZone)
    {
        var daylightTransitionStartForYear = timeZone.GetDaylightTransitionStartForYear(referenceDate.Year);
        return daylightTransitionStartForYear;
    }

    public static DateTime? GetDaylightSavingsTransitionEndDay(this DateTime referenceDate, TimeZoneInfo timeZone)
    {
        var daylightTransitionEndForYear = timeZone.GetDaylightTransitionEndForYear(referenceDate.Year);
        return daylightTransitionEndForYear;
    }

    public static bool IsDaylightSavingsTransitionStartDay(this DateTime referenceDate, TimeZoneInfo timeZone)
    {
        var daylightTransitionStartForYear = timeZone.GetDaylightTransitionStartForYear(referenceDate.Year);

        if (!daylightTransitionStartForYear.HasValue)
            return false;

        bool isDaylightTransitionStartDay = referenceDate.Year == daylightTransitionStartForYear.Value.Year && referenceDate.Month == daylightTransitionStartForYear.Value.Month && referenceDate.Day == daylightTransitionStartForYear.Value.Day;

        return isDaylightTransitionStartDay;
    }

    public static bool IsDaylightSavingsTransitionEndDay(this DateTime referenceDate, TimeZoneInfo timeZone)
    {
        var daylightTransitionEndForYear = timeZone.GetDaylightTransitionEndForYear(referenceDate.Year);

        if (!daylightTransitionEndForYear.HasValue)
            return false;

        bool isDaylightTransitionEndDay = referenceDate.Year == daylightTransitionEndForYear.Value.Year && referenceDate.Month == daylightTransitionEndForYear.Value.Month && referenceDate.Day == daylightTransitionEndForYear.Value.Day;

        return isDaylightTransitionEndDay;
    }

    public static DateTime? GetDaylightTransitionStartForYear(this TimeZoneInfo timeZoneInfo, int year)
    {
        TimeZoneInfo.AdjustmentRule adjustmentRule = timeZoneInfo.GetAdjustmentRuleForYear(year);
        return adjustmentRule?.DaylightTransitionStart.GetDateForYear(year);
    }

    public static DateTime? GetDaylightTransitionEndForYear(this TimeZoneInfo timeZoneInfo, int year)
    {
        TimeZoneInfo.AdjustmentRule adjustmentRule = timeZoneInfo.GetAdjustmentRuleForYear(year);
        return adjustmentRule?.DaylightTransitionEnd.GetDateForYear(year);
    }

    public static TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForYear(this TimeZoneInfo timeZoneInfo, int year)
    {
        TimeZoneInfo.AdjustmentRule[] adjustments = timeZoneInfo.GetAdjustmentRules();
        foreach (TimeZoneInfo.AdjustmentRule adjustment in adjustments)
        {
            // Determine if this adjustment rule covers year desired 
            if (adjustment.DateStart.Year <= year && adjustment.DateEnd.Year >= year)
            {
                return adjustment;
            }
        }
        return null;
    }

    public static DateTime GetDateForYear(this TimeZoneInfo.TransitionTime transitionTime, int year)
    {
        if (transitionTime.IsFixedDateRule)
        {
            var dateByFixedDateRule = new DateTime(year, transitionTime.Month, transitionTime.Day, transitionTime.TimeOfDay.Hour, transitionTime.TimeOfDay.Minute, transitionTime.TimeOfDay.Second, DateTimeKind.Unspecified);
            return dateByFixedDateRule;
        }
        else
        {
            var dateTransitionTime = GetTransitionDay(transitionTime, year);
            return dateTransitionTime;
        }
    }

    private static DateTime GetTransitionDay(TimeZoneInfo.TransitionTime transition, int year)
    {
        DateTime transitionDateTime;

        // For non-fixed date rules, get local calendar
        Calendar cal = CultureInfo.InvariantCulture.Calendar;

        // Get first day of week for transition
        // For example, the 3rd week starts no earlier than the 15th of the month
        int startOfWeek = transition.Week * 7 - 6;
        // What day of the week does the month start on?
        int firstDayOfWeek = (int)cal.GetDayOfWeek(new DateTime(year, transition.Month, 1));
        // Determine how much start date has to be adjusted
        int transitionDay;
        int changeDayOfWeek = (int)transition.DayOfWeek;

        if (firstDayOfWeek <= changeDayOfWeek)
            transitionDay = startOfWeek + (changeDayOfWeek - firstDayOfWeek);
        else
            transitionDay = startOfWeek + (7 - firstDayOfWeek + changeDayOfWeek);

        // Adjust for months with no fifth week
        if (transitionDay > cal.GetDaysInMonth(year, transition.Month))
            transitionDay -= 7;

        transitionDateTime = new DateTime(year, transition.Month, transitionDay, transition.TimeOfDay.Hour, transition.TimeOfDay.Minute, transition.TimeOfDay.Second);

        return transitionDateTime;
    }

    public static DateTime AsUnspecified(this DateTime date)
    {
        var dateUnspecified = new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, DateTimeKind.Unspecified);
        return dateUnspecified;
    }

    public static DateTime? AsUnspecified(this DateTime? date)
    {
        return date.HasValue ? AsUnspecified(date.Value) : date;
    }

    /// <summary>
    /// Retrieves a TimeZoneInfo instance based on an IANA or Windows time zone ID, cross-platform compatible.
    /// </summary>
    public static TimeZoneInfo GetTimeZoneInfo(this string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
            throw new ArgumentNullException(nameof(timeZoneId));

        try
        {
            if (IsWindows())
            {
                return TimeZoneInfo.FindSystemTimeZoneById(TZConvert.IanaToWindows(timeZoneId));
            }
            else
            {
                if (TZConvert.KnownIanaTimeZoneNames.Contains(timeZoneId))
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
                }
                else
                {
                    string iana = TZConvert.WindowsToIana(timeZoneId);
                    return TimeZoneInfo.FindSystemTimeZoneById(iana);
                }
            }
        }
        catch (Exception ex)
        {
            throw new TimeZoneNotFoundException($"Time zone ID '{timeZoneId}' is not valid on the current platform.", ex);
        }
    }

    public static string ToIanaTimeZone(this string windowsTimeZoneId) => TZConvert.WindowsToIana(windowsTimeZoneId);

    public static string ToWindowsTimeZone(this string ianaTimeZoneId) => TZConvert.IanaToWindows(ianaTimeZoneId);

    public static string GetLocalTimeZoneId()
    {
        var localTz = TimeZoneInfo.Local;
        return IsWindows() ? localTz.Id : TZConvert.WindowsToIana(localTz.Id);
    }

    /// <summary>
    /// Converts a DateTime from one time zone to another, handling ambiguous and invalid times.
    /// </summary>
    public static DateTime ConvertTime(this DateTime dateTime, string fromTimeZoneId, string toTimeZoneId)
    {
        var fromTz = GetTimeZoneInfo(fromTimeZoneId);
        var toTz = GetTimeZoneInfo(toTimeZoneId);

        if (dateTime.Kind == DateTimeKind.Unspecified)
        {
            if (fromTz.IsInvalidTime(dateTime))
                throw new ArgumentException($"The time {dateTime} does not exist in {fromTz.Id} (DST gap?).");

            if (fromTz.IsAmbiguousTime(dateTime))
            {
                var offsets = fromTz.GetAmbiguousTimeOffsets(dateTime);
                dateTime = new DateTimeOffset(dateTime, offsets[0]).UtcDateTime;
            }
        }

        var utc = TimeZoneInfo.ConvertTimeToUtc(dateTime, fromTz);
        return TimeZoneInfo.ConvertTimeFromUtc(utc, toTz);
    }

    /// <summary>
    /// Converts a DateTimeOffset to another time zone.
    /// </summary>
    public static DateTimeOffset ConvertTimeOffset(this DateTimeOffset dateTimeOffset, string toTimeZoneId)
    {
        var toTz = GetTimeZoneInfo(toTimeZoneId);
        return TimeZoneInfo.ConvertTime(dateTimeOffset, toTz);
    }

    /// <summary>
    /// Converts an ambiguous DateTime and returns both possible interpretations in the target time zone.
    /// </summary>
    public static (DateTime First, DateTime Second)? ConvertAmbiguousTime(this DateTime ambiguousTime, string fromTimeZoneId, string toTimeZoneId)
    {
        var fromTz = GetTimeZoneInfo(fromTimeZoneId);
        var toTz = GetTimeZoneInfo(toTimeZoneId);

        if (!fromTz.IsAmbiguousTime(ambiguousTime))
            return null;

        var offsets = fromTz.GetAmbiguousTimeOffsets(ambiguousTime);
        var dto1 = new DateTimeOffset(ambiguousTime, offsets[0]).UtcDateTime;
        var dto2 = new DateTimeOffset(ambiguousTime, offsets[1]).UtcDateTime;

        return (
            TimeZoneInfo.ConvertTimeFromUtc(dto1, toTz),
            TimeZoneInfo.ConvertTimeFromUtc(dto2, toTz)
        );
    }

    /// <summary>
    /// Returns two DateTimeOffset interpretations of an ambiguous time.
    /// </summary>
    public static (DateTimeOffset First, DateTimeOffset Second)? GetAmbiguousOffsets(this DateTime ambiguousTime, string timeZoneId)
    {
        var tz = GetTimeZoneInfo(timeZoneId);
        if (!tz.IsAmbiguousTime(ambiguousTime))
            return null;

        var offsets = tz.GetAmbiguousTimeOffsets(ambiguousTime);
        return (
            new DateTimeOffset(ambiguousTime, offsets[0]),
            new DateTimeOffset(ambiguousTime, offsets[1])
        );
    }

    /// <summary>
    /// Returns the two possible time offsets (TimeSpan) for an ambiguous local time.
    /// </summary>
    public static (TimeSpan First, TimeSpan Second)? GetAmbiguousTimeSpans(this DateTime ambiguousTime, string timeZoneId)
    {
        var tz = GetTimeZoneInfo(timeZoneId);
        if (!tz.IsAmbiguousTime(ambiguousTime))
            return null;

        var offsets = tz.GetAmbiguousTimeOffsets(ambiguousTime);
        return (offsets[0], offsets[1]);
    }

    /// <summary>
    /// Determines if the current platform is Windows.
    /// </summary>
    private static bool IsWindows() => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
}