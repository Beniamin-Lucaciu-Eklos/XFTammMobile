using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;

namespace TammMobile.Core.Devices.Comm
{
    public interface IDeviceCommContext
    {
        IPhysicalLayer PhysicalLayer { get; }

        IDeviceAdapter Adapter { get; }

        IDeviceCommunicator Communicator { get; }

        Task UseDeviceAsync(ITMDevice device);

        Task ForgetAdaptersAndProxiesAsync();

        Task StartOrResumeBackgroundWorksAsync();

        Task PauseBackgroundWorksAsync(TimeSpan? timeout, IDeviceActivityPerformer activityPerformer);
        
        Task StopBackgroundWorksAsync();
    }
}