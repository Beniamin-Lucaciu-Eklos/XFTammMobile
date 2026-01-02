using TammMobile.Comm.Dlms.Attributes.DlmsBase.Batteries;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Batteries
{
    public class Battery1RemainingUseTimeForUniTSAttribute : Battery1RemainingUseTimeBaseAttribute
    {
        public Battery1RemainingUseTimeForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 96, 6, 6, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery1RemainingUseTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
