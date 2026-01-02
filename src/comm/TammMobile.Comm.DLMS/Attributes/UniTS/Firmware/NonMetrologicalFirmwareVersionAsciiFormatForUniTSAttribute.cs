using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute : NonMetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_NM_ASCII };

        public NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var decodedValue = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();

            SetValue(decodedValue);
        }
    }
}