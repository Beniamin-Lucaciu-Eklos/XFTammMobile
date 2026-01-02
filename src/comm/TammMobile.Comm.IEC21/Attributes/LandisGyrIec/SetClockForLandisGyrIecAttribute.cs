using System.Globalization;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Clock;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Iec.Iec62056.Iskra;

namespace TammMobile.Comm.IEC21.Attributes.LandisGyrIec
{
    public class SetClockForLandisGyrIecAttribute : IEC62056ClockAttribute
    {
        public SetClockForLandisGyrIecAttribute(ITMDevice device)
            : base("C001", "1", '2', device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SetClockForLandisGyrIecAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            Value = IskraHelper.ParseRawDateTime(value[0]);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string value = Value.ToString("yyMMddHHmmssfff", CultureInfo.InvariantCulture);

                IEC21TypedValue typedValue = new IEC21TypedValue { { Register, value } };
                return typedValue;
            }
        }
    }
}
