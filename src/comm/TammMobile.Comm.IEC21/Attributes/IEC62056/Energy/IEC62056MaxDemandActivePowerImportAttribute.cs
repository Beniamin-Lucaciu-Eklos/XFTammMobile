using TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC62056.Energy
{
    //TMBL [GME_CODE_REVIEW] not in ReadOut
    public class IEC62056MaxDemandActivePowerImportAttribute : IECMaxDemandActivePowerImportObisBaseAttribute
    {
        public IEC62056MaxDemandActivePowerImportAttribute(ITMDevice device)
            : base("1.2.0", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC62056MaxDemandActivePowerImportAttribute), SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.IEC62056ApplyDeviceValueConversionIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.kW;
        }
    }
}
