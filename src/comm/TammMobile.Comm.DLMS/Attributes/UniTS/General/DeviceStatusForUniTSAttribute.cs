using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class DeviceStatusForUniTSAttribute : DeviceStatusAttribute
    {
        public DeviceStatusForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 96, 5, 0, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
