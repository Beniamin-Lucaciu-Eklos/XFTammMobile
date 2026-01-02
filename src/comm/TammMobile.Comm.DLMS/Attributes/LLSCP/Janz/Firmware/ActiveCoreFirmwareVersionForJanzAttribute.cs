using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Firmware
{
    public class ActiveCoreFirmwareVersionForJanzAttribute : MetrologicalFirmwareVersionAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_M;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_M };

        public ActiveCoreFirmwareVersionForJanzAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 0, 2, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveCoreFirmwareVersionForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
        }
    }
}
