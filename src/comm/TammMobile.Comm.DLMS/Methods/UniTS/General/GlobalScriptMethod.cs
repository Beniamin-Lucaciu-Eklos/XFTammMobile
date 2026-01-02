using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.General
{
    public abstract class GlobalScriptMethod : DLMSMethod<ushort>
    {
        protected abstract ushort ScriptID { get; }

        public GlobalScriptMethod(ITMDevice device, MicroOperationParam SupportedMicroOpeParam, TammDeviceFieldModelParam[] SupportedModelParams)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue => new Tsm.Dlms.Type.DlmsLongUnsigned(Value);

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ScriptID);
        }
    }
}
