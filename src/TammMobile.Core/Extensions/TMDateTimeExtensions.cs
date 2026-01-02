using DBEnum;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core
{
    public static class TMDateTimeExtensions
    {
        public static string SecondsToYearsAndMonthsAndHours(this long? seconds)
        {
            if (seconds is null)
                return string.Empty;
            try
            {
                DateTime dtExpiration = DateTime.Today.Add(TimeSpan.FromSeconds(seconds.Value));
                return dtExpiration.ToYearsAndMonthsAndDaysAndHoursSince(DateTime.Today);
            }
            catch
            {
                return string.Empty;
            }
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

            return string.Format(Resources.Common.Resources.YearsAndMonthsAndDaysAndHoursFormat, years, months, days, hours);
        }

        public static KnownTimeZoneValue? ToKnownTimeZone(this TimeZoneInfo tzi)
        {
            return tzi?.Id.TryParseDbDescription<KnownTimeZoneValue>();
        }

        public static TimeZoneInfo ToTimeZoneInfo(this KnownTimeZoneValue? knownTimeZone)
        {
            return knownTimeZone is not null ? knownTimeZone.Value.ToTimeZoneInfo() : null;
        }

        public static TimeSpan ToBaseUtcOffset(this KnownTimeZoneValue? knownTimeZone)
        {
            short deviation = knownTimeZone.GetTimeZoneDeviation();

            return new TimeSpan(0, deviation, 0);
        }

        public static TimeZoneInfo ToTimeZoneInfo(this KnownTimeZoneValue knownTimeZone)
        {
            string dbDescription = knownTimeZone.GetDbDescription();

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(dbDescription); //Sostituire la FindSystemTimeZoneById...
            return tzi;
        }

        public static KnownTimeZoneValue? ToKnownTimeZone(this short offsetMinutes)
        {
            foreach (KnownTimeZoneValue knownTimeZone in EnumHelper.GetConstants<KnownTimeZoneValue>())
            {
                short deviation = knownTimeZone.GetTimeZoneDeviation();

                if (offsetMinutes == deviation)
                    return knownTimeZone;
            }
            return null;
        }

        public static void ToggleAssignTo(this TimeSpan? value, Action<TimeSpan?> assign)
        {
            TimeSpan tsForToggle = TimeSpan.MaxValue;
            assign(tsForToggle);
            assign(value);
        }

        public static bool CheckIsDaylightSavingTime(this DateTime dateTime, KnownTimeZoneValue timeZone)
        {
            var timeZones = TimeZoneInfo.GetSystemTimeZones();
            var baseUtcOffset = ((KnownTimeZoneValue?)timeZone).ToBaseUtcOffset();
            foreach (var zone in timeZones)
            {
                bool isInRangeUtcOffset = zone.BaseUtcOffset >= baseUtcOffset && zone.BaseUtcOffset <= baseUtcOffset;
                if (!isInRangeUtcOffset)
                    continue;

                var adjustmentRule = zone.GetAdjustmentRuleFromDate(dateTime.Date);
                if (adjustmentRule is not null)
                {
                    var daylightStart = GetTransitionDate(adjustmentRule.DaylightTransitionStart, dateTime.Year);
                    var daylightEnd = GetTransitionDate(adjustmentRule.DaylightTransitionEnd, dateTime.Year);
                    if (dateTime.Date >= daylightStart && dateTime.Date <= daylightEnd)
                    {
                        TimeZoneInfo customTimeZoneWithSpecificDst = TimeZoneInfo.CreateCustomTimeZone(
                            id: "Custom Time Zone with Specific DST",
                            baseUtcOffset: baseUtcOffset,
                            displayName: zone.DisplayName,
                            standardDisplayName: "Custom Standard Time",
                            daylightDisplayName: "Custom Daylight Time",
                            adjustmentRules: new[] { adjustmentRule });

                        var isAutoDST = customTimeZoneWithSpecificDst.IsDaylightSavingTime(dateTime);
                        return isAutoDST;
                    }
                }
            }

            return false;
        }

        private static DateTime GetTransitionDate(TimeZoneInfo.TransitionTime transition,
            int year)
        {
            return (transition.IsFixedDateRule)
                ? new DateTime(year, transition.Month, transition.Day,
                    transition.TimeOfDay.Hour, transition.TimeOfDay.Minute,
                    transition.TimeOfDay.Second)
                : GetNonFixedTransitionDate(transition, year);
        }

        private static DateTime GetNonFixedTransitionDate(
            TimeZoneInfo.TransitionTime transition, int year)
        {
            var calendar = CultureInfo.CurrentCulture.Calendar;
            int startOfWeek = transition.Week * 7 - 6;
            int firstDayOfWeek = (int)calendar.GetDayOfWeek(new DateTime(year,
                transition.Month, 1));

            int changeDayOfWeek = (int)transition.DayOfWeek;

            int transitionDay = (firstDayOfWeek <= changeDayOfWeek)
                ? startOfWeek + (changeDayOfWeek - firstDayOfWeek)
                : startOfWeek + (7 - firstDayOfWeek + changeDayOfWeek);

            if (transitionDay > calendar.GetDaysInMonth(year, transition.Month))
                transitionDay -= 7;

            return new DateTime(year, transition.Month, transitionDay,
                transition.TimeOfDay.Hour, transition.TimeOfDay.Minute,
                transition.TimeOfDay.Second);
        }
    }
}