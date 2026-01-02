using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.Firmware
{
    public class FirmwareImageTransferBlockForUniTSMethod : DLMSMethod<DLMSImageTransferBlockInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_UPDATE };

        public FirmwareImageTransferBlockForUniTSMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSImageTransferBlockInfo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareImageTransferBlockForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return Value.TypedValue; } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }
    }
}
