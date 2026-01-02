using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.Firmware
{
    public class FirmwareImageActivationForUniTSMethod : DLMSMethod<sbyte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_UPDATE };


        public FirmwareImageActivationForUniTSMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareImageActivationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsUnsigned((byte)0); } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }
    }
}
