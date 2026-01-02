using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Methods.LLSCP.ItronGallus.General
{
    public class DeviceStatusForItronGallusMethod : DeviceStatusMethod
    {
        public DeviceStatusForItronGallusMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 10, 1, 102, 255 }, 9, 1, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForItronGallusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}