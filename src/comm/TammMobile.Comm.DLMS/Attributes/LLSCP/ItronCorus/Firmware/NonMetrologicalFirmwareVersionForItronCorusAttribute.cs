using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Firmware
{
    public class NonMetrologicalFirmwareVersionForItronCorusAttribute : NonMetrologicalFirmwareVersionAttribute
    {
        public NonMetrologicalFirmwareVersionForItronCorusAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 16, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            string firmwareVersion = byValue.ToASCIIDecodedStringEmptyIfNull();
            SetValue(firmwareVersion);
        }
    }
}