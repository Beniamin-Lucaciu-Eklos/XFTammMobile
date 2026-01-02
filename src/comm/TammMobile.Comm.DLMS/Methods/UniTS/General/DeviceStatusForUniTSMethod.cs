using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.General
{
    public class DeviceStatusForUniTSMethod : DeviceStatusMethod
    {
        public DeviceStatusForUniTSMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}