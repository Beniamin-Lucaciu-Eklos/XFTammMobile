using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models.Helpers;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class InstantaneousVoltageL1ForLandisGyrZMDAttribute : InstantaneousVoltageL1BaseIntAttribute
    {
        public InstantaneousVoltageL1ForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 32, 7, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(InstantaneousVoltageL1ForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            LandisGyrHelper.ApplyDeviceValueConversionIfNeeded(deviceValue, Device.Logger);
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.V;
        }
    }
}
