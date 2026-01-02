using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class MetrologicalFirmwareVersionForUniTSAttribute : MetrologicalFirmwareVersionAttribute
    {
        public MetrologicalFirmwareVersionForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalFirmwareVersionForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
