using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class VoltageCurrentDisplacementL3ForActarisSL7000Attribute : VoltageCurrentDisplacementL3BaseShortAttribute
    {
        public VoltageCurrentDisplacementL3ForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 1, 1, 81, 7, 62, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VoltageCurrentDisplacementL3ForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.ApplyGmeRawValueConversionByTargetUnitMeasureIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.deg;
        }
    }
}
