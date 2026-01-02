using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.Firmware
{
    public class NonMetrologicalFirmwareVersionForUniTSMeterItaliaAttribute : NonMetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM_METERITALIA };

        public NonMetrologicalFirmwareVersionForUniTSMeterItaliaAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForUniTSMeterItaliaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            this.Value = string.Format("{0}.{1}.{2}{3}.{4}{5}", bytes[0].ToASCIIDecodedStringEmptyIfNull(), bytes[1].ToASCIIDecodedStringEmptyIfNull(), bytes[2].ToASCIIDecodedStringEmptyIfNull(), bytes[3].ToASCIIDecodedStringEmptyIfNull(), bytes[4].ToASCIIDecodedStringEmptyIfNull(), bytes[5].ToASCIIDecodedStringEmptyIfNull());
        }
    }
}