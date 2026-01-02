using TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC62056.Energy
{
    public class IEC62056ActiveEnergyExportAttribute : IECActiveEnergyExportObisBaseAttribute
    {
        public IEC62056ActiveEnergyExportAttribute(ITMDevice device)
            : base("2.8.0", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC62056ActiveEnergyExportAttribute), SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.IEC62056ApplyDeviceValueConversionIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.kWh;
        }
    }
}
