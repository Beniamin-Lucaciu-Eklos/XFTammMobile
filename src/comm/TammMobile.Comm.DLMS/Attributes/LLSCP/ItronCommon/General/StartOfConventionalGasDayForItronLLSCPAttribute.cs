using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.General
{
    public class StartOfConventionalGasDayForItronLLSCPAttribute : StartOfConventionalGasDayBaseAttribute
    {
        public StartOfConventionalGasDayForItronLLSCPAttribute(ITMDevice device)
            : base(DLMSDateTimeProtocolMode.AsHourOctectsTimeFormat, new byte[] { 7, 0, 0, 9, 3, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
