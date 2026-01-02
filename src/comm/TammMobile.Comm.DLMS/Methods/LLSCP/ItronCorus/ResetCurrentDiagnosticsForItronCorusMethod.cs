using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.LLSCP.ItroCorus.General
{
    public class ResetCurrentDiagnosticsForItronCorusMethod : DLMSMethod<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET };
        private const ushort ScriptID = 1;

        public ResetCurrentDiagnosticsForItronCorusMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 10, 0, 18, 255 }, 9, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ResetCurrentDiagnosticsForItronCorusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsLongUnsigned(Value); } }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ScriptID);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), ValueException);
        }
    }
}