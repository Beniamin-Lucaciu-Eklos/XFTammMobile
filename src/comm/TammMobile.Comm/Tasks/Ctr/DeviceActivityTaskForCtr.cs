using System;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Device;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Ctr;

public abstract class DeviceActivityTaskForCtr : DeviceActivityTask<CtrDeviceAdapter, ICtrIdentityData, CtrDeviceField, CtrSettings>
{
    public DeviceActivityTaskForCtr(CtrDeviceAdapter adapter, IDeviceActivity activity)
        : base(adapter, activity)
    {
    }

    protected override void PreparePendingOperations()
    {
        throw new NotImplementedException();
    }
}