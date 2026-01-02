using SACObjects.Communications.Protocols;
using System;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr;

public abstract class CtrGetRegisterDeviceField<T> : CtrDeviceField<T>
{
    public CtrGetRegisterDeviceField(CtrObj objId, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(objId, device, microOpeParam, modelParams)
    {
    }

    protected override void OnAcquireValue(TMSacStrategyResult value)
    {
        throw new NotImplementedException();
    }

    public override T Value { get; protected set; }
}
