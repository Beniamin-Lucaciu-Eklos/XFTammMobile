using TammMobile.Comm.IEC21.Attributes.IEC62056.Clock;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Iec.Iec62056.Emh;

namespace TammMobile.Comm.IEC21.Attributes.Emh
{
    public class ClockForEmhAttribute : IEC62056ClockAttribute
    {
        public ClockForEmhAttribute(ITMDevice device)
            : base("C003", "1", '2', device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockForEmhAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            Value = EmhHelper.ParseRawDateTime(value[0]);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string value = EmhHelper.BuildRawDateTime(Value);

                IEC21TypedValue typedValue = new IEC21TypedValue { { Register, value } };
                return typedValue;
            }
        }
    }
}
