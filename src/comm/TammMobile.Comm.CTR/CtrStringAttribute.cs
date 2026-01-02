using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr;

public abstract class CtrStringAttribute : CtrDeviceField<string>
{
    public CtrStringAttribute(CtrObj objId, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(objId, device, microOpeParam, modelParams)
    {
        WriteMode = TammDeviceFieldWriteMode.Register;
    }

    public override string Value { get; protected set; }
}