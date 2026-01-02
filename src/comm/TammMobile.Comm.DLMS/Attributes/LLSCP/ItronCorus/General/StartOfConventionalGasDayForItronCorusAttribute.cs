using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.General
{
    public class StartOfConventionalGasDayForItronCorusAttribute : StartOfConventionalGasDayBaseAttribute
    {
        public StartOfConventionalGasDayForItronCorusAttribute(ITMDevice device)
            : base(DLMSDateTimeProtocolMode.AsHourTimeFormat, new byte[] { 7, 0, 0, 9, 3, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
