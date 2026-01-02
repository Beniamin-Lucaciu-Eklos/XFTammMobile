using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class MGOfflineFrameCounterForUniTSAttribute : MGOfflineFrameCounterBaseAttribute
    {
        public MGOfflineFrameCounterForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 43, 1, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MGOfflineFrameCounterForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}