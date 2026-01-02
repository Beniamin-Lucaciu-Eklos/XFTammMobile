using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class DeviceStatusForItronGallusAttribute : DeviceStatusAttribute
    {
        public DeviceStatusForItronGallusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 96, 52, 0, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            const byte NotConfigured = 3;
            const byte Maintenance = 4;
            const byte Normal = 6;
            byte byValue = (byte)value;

            if (byValue == NotConfigured)
                SetValue(DeviceStatus.NotConfigured);
            else if (byValue == Maintenance)
                SetValue(DeviceStatus.Maintenance);
            else if (byValue == Normal)
                SetValue(DeviceStatus.Normal);
            else
                SetValue(DeviceStatus.InError);
        }
    }
}