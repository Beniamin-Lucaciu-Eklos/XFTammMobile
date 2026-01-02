using TammMobile.Comm.Device;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Comm.IEC21.Layers;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.IEC21
{
    public abstract class DeviceActivityTaskForIEC21 : DeviceActivityTask<IEC21DeviceAdapter, IIEC21IdentityData, IEC21TMDeviceField, IEC21Settings>
    {
        public DeviceActivityTaskForIEC21(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }
    }
}
