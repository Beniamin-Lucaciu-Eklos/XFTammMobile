using Microsoft.Extensions.DependencyInjection;
using Quartz;
using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.MVVM.Forms.App;

namespace TammMobile.Comm.Device
{
    [DisallowConcurrentExecution]
    public class DevicePingBackgroundJob : IJob, IExclusiveAccessConsumer
    {
        private static readonly TimeSpan DefaultExclusiveAccessTimeout = TimeSpan.FromMilliseconds(5000);
        private readonly IDeviceCommunicator _communicator;

        public DevicePingBackgroundJob()
        {
            QueryCancel = new ManualResetEvent(false);
            _communicator = MvvmApplication.Current.Services.GetRequiredService<IDeviceCommContext>().Communicator;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var communicator = _communicator;
            try
            {
                context.CancellationToken.ThrowIfCancellationRequested();

                using (IDeviceCommContextHolder commHolder = await communicator.GetExclusiveAccessAsync(this, null).ConfigureAwait(false))
                {
                    if (commHolder.ContextAcquired)
                    {
                        communicator.Logger.WriteTrace("Start pinging...", TMLogTag.DeviceActivity);

                        var activity = CreatePingActivity(commHolder);

                        using (var tPing = DeviceActivityTaskFactory.CreateForPing(activity, commHolder.Context.Adapter))
                        {
                            var outcome = await tPing.RunAsync().ConfigureAwait(false);

                            if (outcome.Exception is not null)
                                throw outcome.Exception;

                            communicator.Logger.WriteTrace("Ping executed", TMLogTag.DeviceActivity);
                        }
                    }
                    else
                        communicator.Logger.WriteWarning("Ping not executed, context not acquired", TMLogTag.DeviceActivity);
                }
            }
            catch (OperationCanceledException)
            {
                communicator.Logger.WriteTrace($"Cancellation has been requested for {nameof(DevicePingBackgroundJob)}", TMLogTag.DeviceActivity);

                await context.Scheduler.PauseJob(context.JobDetail.Key);

                communicator.Logger.WriteTrace($"{nameof(DevicePingBackgroundJob)} succesfully unscheduled", TMLogTag.DeviceActivity);
            }
            catch (Exception ex)
            {
                communicator.Logger.WriteError(ex);
                throw new JobExecutionException(ex, refireImmediately: false);
            }
        }

        private IDeviceActivity CreatePingActivity(IDeviceCommContextHolder commHolder)
        {
            var stage = new TMStage(nameof(DevicePingBackgroundJob), new TrnMobileUser(), commHolder.Context.Adapter.Logger);

            stage.Device.Acquire(commHolder.Context.Adapter.Device);
            var activity = stage.CreateTemporaryActivity(DeviceActivityCode.ReadDiagnostics);
            activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);

            return activity;
        }

        public ManualResetEvent QueryCancel { get; }

        public string ExclusiveAccessCaller => nameof(DevicePingBackgroundJob);

        public TimeSpan? ExclusiveAccessTimeout => DefaultExclusiveAccessTimeout;

        public bool ExclusiveAccessSilently => true;

        public ManualResetEvent ExclusiveAccessQueryCancel => QueryCancel;
    }
}
