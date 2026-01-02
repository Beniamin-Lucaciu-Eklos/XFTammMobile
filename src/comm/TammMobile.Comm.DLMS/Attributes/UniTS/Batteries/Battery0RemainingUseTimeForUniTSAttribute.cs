using TammMobile.Comm.Dlms.Attributes.DlmsBase.Batteries;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Batteries
{
    public class Battery0RemainingUseTimeForUniTSAttribute : Battery0RemainingUseTimeBaseAttribute
    {
        public Battery0RemainingUseTimeForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 6, 6, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery0RemainingUseTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
