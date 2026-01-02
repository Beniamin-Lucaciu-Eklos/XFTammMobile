using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class MaxDemandActivePowerImportWithTimestampForActarisSL7000Attribute : MaxDemandActivePowerImportWithTimestampAttribute
    {
        public MaxDemandActivePowerImportWithTimestampForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 0, 0, 98, 133, 61, 255 }, 7, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MaxDemandActivePowerImportWithTimestampForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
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
