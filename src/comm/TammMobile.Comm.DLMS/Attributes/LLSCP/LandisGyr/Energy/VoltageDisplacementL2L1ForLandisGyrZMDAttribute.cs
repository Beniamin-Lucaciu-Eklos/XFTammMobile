using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models.Helpers;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class VoltageDisplacementL2L1ForLandisGyrZMDAttribute : VoltageDisplacementL2L1BaseIntAttribute
    {
        public VoltageDisplacementL2L1ForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 81, 7, 2, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VoltageDisplacementL2L1ForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            LandisGyrHelper.ApplyDeviceValueConversionIfNeeded(deviceValue, Device.Logger);
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.deg;
        }
    }
}
