using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Firmware
{
    public class NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute : NonMetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM_LANDISGYR_169 };

        public NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            SetValue(string.Format("{0}.{1}.{2}.{3}", bytes[0], bytes[1], bytes[2], bytes[3]));
        }
    }
}