using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Clock
{
    public class IEC21MetersitClockDaylightSavingsEndAttribute : IEC21MetersitClockDaylightSavingsAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.AUTO_DLS };

        public IEC21MetersitClockDaylightSavingsEndAttribute(ITMDevice device)
            : base("21", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitClockDaylightSavingsEndAttribute), SupportedModelParams);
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

        protected override string ValueFromTimeZoneIdentifier(string timezoneIdentifier)
        {
            string strValue;

            if (timezoneIdentifier == KnownTimeZoneId.WEuropeStandardTimeId || timezoneIdentifier == KnownTimeZoneId.FLEStandardTimeId)
            {
                strValue = "4278908675";
            }
            else if (timezoneIdentifier == KnownTimeZoneId.GMTStandardTimeId)
            {
                strValue = "4278908674";
            }
            else
            {
                strValue = "4294967295";
            }
            return strValue;
        }
    }
}
