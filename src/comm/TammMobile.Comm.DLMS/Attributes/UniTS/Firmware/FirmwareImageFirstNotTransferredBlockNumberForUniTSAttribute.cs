using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class FirmwareImageFirstNotTransferredBlockNumberForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_UPDATE };

        public FirmwareImageFirstNotTransferredBlockNumberForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareImageFirstNotTransferredBlockNumberForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}