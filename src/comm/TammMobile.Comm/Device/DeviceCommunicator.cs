using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Tap;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Device;

public class DeviceCommunicatorEx : IDeviceCommunicator
{
    private static readonly TimeSpan WaitingForExclusiveTimeout = TimeSpan.FromMilliseconds(15000);

    private readonly AutoResetEvent _areContext;
    private readonly IDeviceCommContext _context;

    public DeviceCommunicatorEx(IDeviceCommContext context, ITrnLogger logger)
    {
        _context = context;
        Logger = logger;
        _areContext = new AutoResetEvent(true);
    }

    public async Task<IDeviceCommContextHolder> GetExclusiveAccessAsync(IExclusiveAccessConsumer consumer, IDeviceActivityPerformer activityPerformer)
    {
        Action<Func<string>> log = message => Logger.WriteTrace($"{nameof(GetExclusiveAccessAsync)} for {consumer.ExclusiveAccessCaller}: {message()}", TMLogTag.DeviceActivity);

        WaitHandle[] waitHandles = new WaitHandle[] { _areContext, consumer.ExclusiveAccessQueryCancel };

        bool acquired = false;

        if (consumer.ExclusiveAccessSilently)
        {
            log(() => "SILENTLY BEGIN WAITING FOR ACCESS");

            WaitHandle.WaitAny(waitHandles);
            acquired = !consumer.ExclusiveAccessQueryCancel.WaitOne(0);

            log(() => $"SILENTLY {(acquired ? "ACQUIRED" : "NOT ACQUIRED")}");
        }
        else
        {
            log(() => $"WAITING FOR ACCESS - CANCEL REQUEST:{consumer.ExclusiveAccessQueryCancel.WaitOne(0)}");

            var taskWait = new DeviceTask("ClosingBackgroundTasks".GetClientResource(),
                                    t =>
                                    {
                                        WaitHandle.WaitAny(waitHandles, WaitingForExclusiveTimeout);
                                        return Task.FromResult(new TrnTaskOutcome<Exception>(null));
                                    },
                                    null, null, null, CancellationToken.None, Logger);

            var waitResult = await WaitForWorkAsync(taskWait, "ClosingBackgroundTasks".GetClientResource(), consumer.ExclusiveAccessCaller, activityPerformer)
                                .ConfigureAwait(false);

            acquired = !consumer.ExclusiveAccessQueryCancel.WaitOne(0) && waitResult.IsSuccess;

            log(() => acquired ? "ACQUIRED" : "NOT ACQUIRED");
        }

        if (acquired)
        {
            return new DeviceCommContextHolder(_context, () => _areContext.Set());
        }
        else
        {
            return new DeviceCommContextHolder(null, () => { });
        }
    }

    public Task<TrnTaskOutcome<Exception>> WaitForWorkAsync(IDeviceTask doWork, string description, string caller, IDeviceActivityPerformer activityPerformer)
    {
        TimeSpan visibilityAfterInterval = TimeSpan.FromMilliseconds(500);

        return activityPerformer.ExecuteAsync(description, doWork, visibilityAfterInterval);
    }

    public ITrnLogger Logger { get; }
}