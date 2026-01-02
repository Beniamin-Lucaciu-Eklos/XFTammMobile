using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class NonMetrologicalFirmwareVersionForUniTSAttribute : NonMetrologicalFirmwareVersionAttribute
    {
        public NonMetrologicalFirmwareVersionForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 1, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}