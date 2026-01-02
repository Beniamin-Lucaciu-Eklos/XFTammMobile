using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.Firmware
{
    public class FirmwareImageTransferInitiateForUniTSMethod : DLMSMethod<DLMSImageTransferInitiateInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_UPDATE };

        public FirmwareImageTransferInitiateForUniTSMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSImageTransferInitiateInfo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareImageTransferInitiateForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return Value.TypedValue; } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }
    }
}
