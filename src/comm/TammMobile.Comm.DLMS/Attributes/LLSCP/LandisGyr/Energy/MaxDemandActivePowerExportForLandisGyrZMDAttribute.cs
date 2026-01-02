using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Energy
{
    public class MaxDemandActivePowerExportForLandisGyrZMDAttribute : MaxDemandActivePowerExportBaseIntAttribute
    {
        public MaxDemandActivePowerExportForLandisGyrZMDAttribute(ITMDevice device)
            : base(new byte[] { 1, 1, 2, 6, 1, 255 }, 7, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MaxDemandActivePowerExportForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.ApplyGmeRawValueConversionByTargetUnitMeasureIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.W;
        }
    }
}
