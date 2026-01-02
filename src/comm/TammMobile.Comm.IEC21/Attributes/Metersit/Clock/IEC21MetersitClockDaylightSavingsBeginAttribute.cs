using System.Linq;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Clock
{
    public class IEC21MetersitClockDaylightSavingsBeginAttribute : IEC21MetersitClockDaylightSavingsAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.AUTO_DLS };

        public IEC21MetersitClockDaylightSavingsBeginAttribute(ITMDevice device)
            : base("20", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitClockDaylightSavingsBeginAttribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            KnownTimeZoneValue? knownTimeZone;

            if (Enumerable.SequenceEqual(Value, ValueFromTimeZoneIdentifier(KnownTimeZoneId.GMTStandardTimeId)))
                knownTimeZone = KnownTimeZoneValue.GMTStandardTime;
            else
                knownTimeZone = KnownTimeZoneValue.WEuropeStandardTime;

            valuesForReading.TimeZone.SetValue(knownTimeZone, ValueException);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value);
                return tv;
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.TimeZone.SetValue(valuesForWriting.TimeZone.Value, valuesForWriting.TimeZone.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TimeZone.Invalidate(exInvalidate);
        }

        protected override string ValueFromTimeZoneIdentifier(string timezoneIdentifier)
        {
            string strValue;

            if (timezoneIdentifier == KnownTimeZoneId.WEuropeStandardTimeId || timezoneIdentifier == KnownTimeZoneId.FLEStandardTimeId)
            {
                strValue = "4278449922";
            }
            else if (timezoneIdentifier == KnownTimeZoneId.GMTStandardTimeId)
            {
                strValue = "4278449921";
            }
            else
            {
                strValue = "4294967295";
            }

            return strValue;
        }
    }
}
