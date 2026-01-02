using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute : MetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_M_ASCII };

        public MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var decodedValue = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();

            SetValue(decodedValue);
        }
    }
}
