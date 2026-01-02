using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Tap;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Devices.Comm
{
    public interface IDeviceCommunicator
    {
        Task<IDeviceCommContextHolder> GetExclusiveAccessAsync(IExclusiveAccessConsumer consumer, IDeviceActivityPerformer activityPerformer);

        Task<TrnTaskOutcome<Exception>> WaitForWorkAsync(IDeviceTask doWork, string description, string caller, IDeviceActivityPerformer activityPerformer);

        ITrnLogger Logger { get; }
    }
}