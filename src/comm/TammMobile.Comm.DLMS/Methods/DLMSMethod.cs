using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods
{
    public abstract class DLMSMethod<T> : DLMSFieldBase<T>
    {
        public DLMSMethod(byte[] obis, ushort classId, byte id, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(obis, classId, id, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public DLMSMethod(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
            ReadMode = TammDeviceFieldReadMode.None;
            WriteMode = TammDeviceFieldWriteMode.Exec;
        }

        protected override void OnAcquireValue(object value)
        {
            //nothing to do here
        }

        public override T Value { get; protected set; }
    }
}