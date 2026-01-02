using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Firmware
{
    public class NonMetrologicalFirmwareVersionForItronRF1sVGAttribute : NonMetrologicalFirmwareVersionAttribute
    {
        public NonMetrologicalFirmwareVersionForItronRF1sVGAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 16, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            SetValue(byValue.ToASCIIDecodedStringEmptyIfNull());
        }
    }
}