using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes
{
    public abstract class FiorentiniAquoAttribute<T> : FiorentiniAquoDeviceField<T>
    {
        public FiorentiniAquoAttribute(byte command, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(command, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public override T Value { get; protected set; }
    }
}