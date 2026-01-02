using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;

namespace TammMobile.Comm.Ctr.Maps;

public static class CtrOperationMapResolver
{
    public static DeviceOperationMap DoIt(DeviceModelKind modelKind, DeviceModelVersionKind modelVersion)
    {
        switch (modelKind)
        {
            default:
                return CtrDeviceOperationMap.Instance;
        }
    }
}
