using System;
using System.Threading.Tasks;
using TammMobile.Core.Tap;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Core.Activities
{
    public interface IDeviceActivityPerformer : IExclusiveAccessConsumer
    {
        Task DisconnectAsync();

        Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? visibilityAfterInterval);
        Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? overallTimeout, TimeSpan? visibilityAfterInterval);
    }
}