using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Firmware
{
    public class MetrologicalFirmwareVersionForItronGallusAttribute : MetrologicalFirmwareVersionAttribute
    {
        public MetrologicalFirmwareVersionForItronGallusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 0, 2, 1, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalFirmwareVersionForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;
            string fullVersions = byValue.ToASCIIDecodedStringEmptyIfNull();
            int separatorPosition = fullVersions.IndexOf("-");
            SetValue(fullVersions.Substring(0, separatorPosition));
        }
    }
}