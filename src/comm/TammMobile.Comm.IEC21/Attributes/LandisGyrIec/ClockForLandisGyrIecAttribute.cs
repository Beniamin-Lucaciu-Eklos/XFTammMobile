using System.Globalization;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Clock;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Iec.Iec62056.Iskra;

namespace TammMobile.Comm.IEC21.Attributes.LandisGyrIec
{
    public class ClockForLandisGyrIecAttribute : IEC62056ClockAttribute
    {
        public ClockForLandisGyrIecAttribute(ITMDevice device)
            : base("C001", '2', device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockForLandisGyrIecAttribute), SupportedModelParams);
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
