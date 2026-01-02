using TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC62056.Energy
{
    public class IEC62056InstantaneousPowerFactorL3Attribute : IECInstantaneousPowerFactorL3ObisBaseAttribute
    {
        public IEC62056InstantaneousPowerFactorL3Attribute(ITMDevice device)
            : base("73.7.0", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC62056InstantaneousPowerFactorL3Attribute), SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.ApplyDeviceValueConversionIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.Undefined;
        }
    }
}
