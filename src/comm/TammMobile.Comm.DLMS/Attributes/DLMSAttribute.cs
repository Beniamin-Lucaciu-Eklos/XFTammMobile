using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms
{
    public abstract class DLMSAttribute<T> : DLMSFieldBase<T>
    {
        protected DLMSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(obis, classId, id, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        protected DLMSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }
    }
}