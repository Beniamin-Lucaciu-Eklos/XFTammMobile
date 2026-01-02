using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using System;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using System.Threading.Tasks;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Clock
{
    public class ClockTimeForJanzSAttribute : ClockTimeForUniTSAttribute
    {
        private TimeZoneInfo deviceTimezone;
        private DateTime toWriteDateTime;

        public ClockTimeForJanzSAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockTimeForJanzSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return GetClockTypedValue();
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            base.SetValue(valuesForReading, valuesForWriting);

            toWriteDateTime = valuesForWriting.LocalDateTime.IsValid
                ? valuesForWriting.LocalDateTime.Value
                : DateTime.Now;
            deviceTimezone = (valuesForWriting.TimeZone.IsValid && valuesForWriting.TimeZone.Value.HasValue)
                ? valuesForWriting.TimeZone.Value.ToTimeZoneInfo()
                : valuesForReading.TimeZone.Value.ToTimeZoneInfo();
        }

        private Tsm.Dlms.Type.DlmsData GetClockTypedValue()
        {
            KnownTimeZoneValue? knowTimeZone = deviceTimezone.ToKnownTimeZone();
            bool isDaylight = knowTimeZone.HasValue
                ? knowTimeZone.Value.SupportsDLS() && deviceTimezone.IsDaylightSavingTime(toWriteDateTime)
                : false;
            TimeZoneInfo.AdjustmentRule ar = deviceTimezone.GetAdjustmentRuleFromDate(toWriteDateTime);
            double deviation = deviceTimezone.BaseUtcOffset.TotalMinutes;
            if (ar != null && isDaylight)
                deviation += ar.DaylightDelta.TotalMinutes;

            byte[] deviationBytes = deviation.ToTwoBigEndianBytes();
            
            return new Tsm.Dlms.Type.DlmsOctetString(new byte[]{(byte)(Value.Value.Year >> 8),
                                                                (byte)(Value.Value.Year & 0xff),
                                                                (byte)Value.Value.Month,
                                                                Value.Value.DayOfMonth,
                                                                0xff,//DayOfWeek
                                                                Value.Value.Hour,
                                                                Value.Value.Minute,
                                                                Value.Value.Second,
                                                                0xff,//Hundredths
                                                                deviationBytes[1],//Deviation
                                                                deviationBytes[0],//Deviation
                                                                0xFF });//Status
        }
    }
}