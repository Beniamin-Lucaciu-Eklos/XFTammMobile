using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Firmware
{
    internal class NonMetrologicalFirmwareVersionForUniTSWaterTechAttribute : NonMetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM_WATERTECH };

        public NonMetrologicalFirmwareVersionForUniTSWaterTechAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForUniTSWaterTechAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            this.Value = string.Format("{0}{1}{2}{3}", bytes[bytes.Length - 4], bytes[bytes.Length - 3], bytes[bytes.Length - 2], bytes[bytes.Length - 1]);
        }

    }
}
