using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests
{
    public partial class ExtensionsTester
    {
        // utils: https://www.timeanddate.com/time/dst/statistics.html

        [Fact]
        public void TestDaylightTransitionsForItaly()
        {
            DateTime dtStart = new DateTime(2020, 3, 29, 3, 0, 0);
            DateTime dtEnd = new DateTime(2020, 10, 25, 1, 0, 0);
            DateTime dtAny = new DateTime(2020, 6, 2);

            TimeZoneInfo tmzIta = TrnDateTimeHelper.GetItalianTimeZoneInfo();
            var daylightSavingsTransitionStartDay = dtStart.GetDaylightSavingsTransitionStartDay(tmzIta);
            var daylightSavingsTransitionEndDay = dtStart.GetDaylightSavingsTransitionEndDay(tmzIta);

            Assert.True(dtStart.Year == daylightSavingsTransitionStartDay.Value.Year && dtStart.Month == daylightSavingsTransitionStartDay.Value.Month && dtStart.Day == daylightSavingsTransitionStartDay.Value.Day);

            Assert.True(dtStart.Year == daylightSavingsTransitionEndDay.Value.Year && dtEnd.Month == daylightSavingsTransitionEndDay.Value.Month && dtEnd.Day == daylightSavingsTransitionEndDay.Value.Day);

            Assert.True(dtStart.IsDaylightSavingsTransitionStartDay(tmzIta));
            Assert.False(dtAny.IsDaylightSavingsTransitionStartDay(tmzIta));

            Assert.True(dtEnd.IsDaylightSavingsTransitionEndDay(tmzIta));
            Assert.False(dtAny.IsDaylightSavingsTransitionEndDay(tmzIta));
        }


        /* Note: Tonga does not currently observe daylight saving time, though they did in the Southern Hemisphere summers between 1992 and 2002 as well as the 2016—2017 summer, utilising UTC+14:00
          https://en.wikipedia.org/wiki/Time_in_Tonga
         */
        [Fact]
        public void TestDaylightTransitionsForTonga()
        {
            TimeZoneInfo tmzTonga = TrnDateTimeHelper.GetTimeZoneInfo("Tonga Standard Time");
            var date2023Start = tmzTonga.GetDaylightTransitionStartForYear(2023);
            var date2023End = tmzTonga.GetDaylightTransitionEndForYear(2023);
            var date2022Start = tmzTonga.GetDaylightTransitionStartForYear(2022);
            var date2022End = tmzTonga.GetDaylightTransitionEndForYear(2022);
            var date2021Start = tmzTonga.GetDaylightTransitionStartForYear(2021);
            var date2021End = tmzTonga.GetDaylightTransitionEndForYear(2021);
            var date2020Start = tmzTonga.GetDaylightTransitionStartForYear(2020);
            var date2020End = tmzTonga.GetDaylightTransitionEndForYear(2020);
            var date2019Start = tmzTonga.GetDaylightTransitionStartForYear(2019);
            var date2019End = tmzTonga.GetDaylightTransitionEndForYear(2019);
            var date2018Start = tmzTonga.GetDaylightTransitionStartForYear(2018);
            var date2018End = tmzTonga.GetDaylightTransitionEndForYear(2018);
            var date2017Start = tmzTonga.GetDaylightTransitionStartForYear(2017);
            var date2017End = tmzTonga.GetDaylightTransitionEndForYear(2017);
            var date2016Start = tmzTonga.GetDaylightTransitionStartForYear(2016);
            var date2016End = tmzTonga.GetDaylightTransitionEndForYear(2016);
            var date2015Start = tmzTonga.GetDaylightTransitionStartForYear(2015);
            var date2015End = tmzTonga.GetDaylightTransitionEndForYear(2015);

            Assert.True(!date2023Start.HasValue && !date2023End.HasValue && !date2022Start.HasValue && !date2022End.HasValue && !date2021Start.HasValue && !date2021End.HasValue && !date2020Start.HasValue && !date2020End.HasValue && !date2019Start.HasValue && !date2019End.HasValue && !date2018Start.HasValue && !date2018End.HasValue && !date2015Start.HasValue && !date2015End.HasValue);

            Assert.True(date2017Start.HasValue && date2017End.HasValue && date2016Start.HasValue && date2016End.HasValue);

            Assert.True(date2017Start.Value.IsDaylightSavingsTransitionStartDay(tmzTonga));
            Assert.True(date2017End.Value.IsDaylightSavingsTransitionEndDay(tmzTonga));
            Assert.True(date2016Start.Value.IsDaylightSavingsTransitionStartDay(tmzTonga));
            Assert.True(date2016End.Value.IsDaylightSavingsTransitionEndDay(tmzTonga));
        }

        [Fact]
        public void TestAsUnspecified()
        {
            DateTime dt = DateTime.Now;

            DateTime dtUnspecified = dt.AsUnspecified();

            Assert.True(dtUnspecified.Year == dt.Year);
            Assert.True(dtUnspecified.Month == dt.Month);
            Assert.True(dtUnspecified.Day == dt.Day);
            Assert.True(dtUnspecified.Hour == dt.Hour);
            Assert.True(dtUnspecified.Minute == dt.Minute);
            Assert.True(dtUnspecified.Second == dt.Second);
            Assert.True(dtUnspecified.Kind == DateTimeKind.Unspecified);
        }

        [Fact]
        public void TestNullableAsUnspecified()
        {
            DateTime? dt = null;

            DateTime? dtUnspecified = dt.AsUnspecified();

            Assert.Null(dtUnspecified);

            DateTime? dtWithValue = DateTime.Now;

            dtUnspecified = dtWithValue.AsUnspecified();

            Assert.NotNull(dtUnspecified);
            Assert.True(dtUnspecified.Value.Year == dtWithValue.Value.Year);
            Assert.True(dtUnspecified.Value.Month == dtWithValue.Value.Month);
            Assert.True(dtUnspecified.Value.Day == dtWithValue.Value.Day);
            Assert.True(dtUnspecified.Value.Hour == dtWithValue.Value.Hour);
            Assert.True(dtUnspecified.Value.Minute == dtWithValue.Value.Minute);
            Assert.True(dtUnspecified.Value.Second == dtWithValue.Value.Second);
            Assert.True(dtUnspecified.Value.Kind == DateTimeKind.Unspecified);
        }
    }
}