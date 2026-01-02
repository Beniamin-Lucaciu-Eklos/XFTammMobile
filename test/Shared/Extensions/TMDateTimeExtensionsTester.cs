using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Core;
using Xunit;

namespace TammMobile.Tests.Core.Extensions
{
    public class TMDateTimeExtensionsTester
    {
        [Fact]        
        public void TestIsDaylightSaving()
        {
            var dateTime = DateTime.Now;

            Dictionary<KnownTimeZoneValue, bool> dicExpectedValues = new() {
                {KnownTimeZoneValue.HawaiianStandardTime, false },
                {KnownTimeZoneValue.AlaskanStandardTime, true },
                {KnownTimeZoneValue.IranStandardTime, false },
                {KnownTimeZoneValue.WEuropeStandardTime, true },
                {KnownTimeZoneValue.AtlanticStandardTime, true },
                {KnownTimeZoneValue.AzerbaijanStandardTime, false },
                {KnownTimeZoneValue.MountainStandardTime, true },
                {KnownTimeZoneValue.CentralAsiaStandardTime, false },
                {KnownTimeZoneValue.ChinaStandardTime, false },
                {KnownTimeZoneValue.CentralStandardTime, true },
                {KnownTimeZoneValue.EasternStandardTime, true },
                {KnownTimeZoneValue.FLEStandardTime, true },
                {KnownTimeZoneValue.GMTStandardTime, true },
                {KnownTimeZoneValue.RussianStandardTime, false },
                {KnownTimeZoneValue.WestAsiaStandardTime, false },
                {KnownTimeZoneValue.PacificStandardTime, true },
            };

            foreach (var value in dicExpectedValues)
            {
               // dateTime.CheckIsDaylightSavingTime(value.Key);
                Assert.True(value.Value == dateTime.CheckIsDaylightSavingTime(value.Key), $"{value.Key} not expected");
            }

       
        }
    }
}
