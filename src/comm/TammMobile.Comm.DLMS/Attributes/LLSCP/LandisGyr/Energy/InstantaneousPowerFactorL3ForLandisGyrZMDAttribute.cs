using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models.Helpers;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class InstantaneousPowerFactorL3ForLandisGyrZMDAttribute : InstantaneousPowerFactorL3BaseAttribute
    {
        public InstantaneousPowerFactorL3ForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 73, 7, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(InstantaneousPowerFactorL3ForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            LandisGyrHelper.ApplyDeviceValueConversionIfNeeded(deviceValue, Device.Logger);
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.Undefined;
        }
    }
}
