using TammMobile.Comm.IEC21.Attributes.IEC62056.Clock;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Iec.Iec62056.Iskra;

namespace TammMobile.Comm.IEC21.Attributes.Iskra
{
    public class ClockForIskraAttribute : IEC62056ClockAttribute
    {
        public ClockForIskraAttribute(ITMDevice device)
            : base("0.9.4", "1", '1', device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockForIskraAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            Value = IskraHelper.ParseRawDateTime(value[0]);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string value = IskraHelper.BuildRawDateTime(Value);

                IEC21TypedValue typedValue = new IEC21TypedValue { { Register, value } };
                return typedValue;
            }
        }
    }
}
