using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class VEForItronGallusAttribute : VEForUniTSAttribute
    {
        public VEForItronGallusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 12, 83, 0, 255 }, 3, 2, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VEForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}