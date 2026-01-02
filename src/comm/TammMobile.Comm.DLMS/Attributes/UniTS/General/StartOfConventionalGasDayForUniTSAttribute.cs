using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class StartOfConventionalGasDayForUniTSAttribute : StartOfConventionalGasDayBaseAttribute
    {
        public StartOfConventionalGasDayForUniTSAttribute(ITMDevice device)
            : base(DLMSDateTimeProtocolMode.AsDateTimeFormat, new byte[] { 7, 0, 0, 9, 3, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
