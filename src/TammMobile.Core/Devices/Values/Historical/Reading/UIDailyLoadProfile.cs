using System;
using System.Globalization;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public class UIDailyLoadProfile
    {
        public double TotalVolume { get; set; }

        public double TotalVolumeUnderAlarm { get; set; }

        public DateTime LocalDateTime { get; set; }

        public string TotalVolumeDescription { get; protected set; }

        public string TotalVolumeUnderAlarmDescription { get; protected set; }

        public void SetTotalVolumeDescription(string resourceKey)
        {
            string format = ResourcesHelper.GetResourceString(resourceKey);

            TotalVolumeDescription = string.Format(format, UIExtensions.FormatAsUIVolume(TotalVolume));
        }

        public void SetTotalVolumeUnderAlarmDescription(string resourceKey)
        {
            string format = ResourcesHelper.GetResourceString(resourceKey);

            TotalVolumeUnderAlarmDescription = string.Format(format, UIExtensions.FormatAsUIVolume(TotalVolumeUnderAlarm));
        }

        public string LocalTimeDescription
        {
            get { return LocalDateTime.AsFormattedDateTimeString(CultureInfo.CurrentCulture.GetDateTimeWithoutSecondsFormat()); }
        }

        public DateTime GetDisplayDateTime()
        {
            return LocalDateTime;
        }
    }
}
