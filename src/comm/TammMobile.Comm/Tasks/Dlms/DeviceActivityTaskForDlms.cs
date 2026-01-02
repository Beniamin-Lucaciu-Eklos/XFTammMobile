using System;
using TammMobile.Comm.Device;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Layers;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Dlms
{
    public abstract class DeviceActivityTaskForDlms : DeviceActivityTask<DLMSDeviceAdapter, IDLMSIdentityData, DLMSFieldBase, DLMSSettings>
    {
        public DeviceActivityTaskForDlms(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }
    }
}
