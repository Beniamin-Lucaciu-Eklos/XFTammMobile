using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Firmware
{
    public class MetrologicalFirmwareVersionForItronRF1sVGAttribute : MetrologicalFirmwareVersionAttribute
    {
        public MetrologicalFirmwareVersionForItronRF1sVGAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalFirmwareVersionForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            SetValue(byValue.ToASCIIDecodedStringEmptyIfNull());
        }
    }
}