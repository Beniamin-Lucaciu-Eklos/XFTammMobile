using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Firmware
{
    public class MetrologicalFirmwareVersionForUniTSLandisGyr169Attribute : MetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_M_LANDISGYR_169 };

        public MetrologicalFirmwareVersionForUniTSLandisGyr169Attribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalFirmwareVersionForUniTSLandisGyr169Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            SetValue(string.Format("{0}.{1}", bytes[0], bytes[1]));
        }
    }
}