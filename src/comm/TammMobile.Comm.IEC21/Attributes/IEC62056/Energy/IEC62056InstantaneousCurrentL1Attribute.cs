using TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC62056.Energy
{
    public class IEC62056InstantaneousCurrentL1Attribute : IECInstantaneousCurrentL1ObisBaseAttribute
    {
        public IEC62056InstantaneousCurrentL1Attribute(ITMDevice device)
            : base("31.7.0", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC62056InstantaneousCurrentL1Attribute), SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.ApplyDeviceValueConversionIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.A;
        }
    }
}
