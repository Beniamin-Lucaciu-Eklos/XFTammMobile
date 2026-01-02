using Quartz;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Scheduling;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Device
{
    public class CommDeviceAliveKeeperEx
    {
        private const string JobKey = "CommDevicePingJob";
        private const string TriggerKey = "CommDevicePingJobTrigger";

        public readonly TMGenericScheduler<DevicePingBackgroundJob> _pingScheduler;

        private SchedulerSettings _schedulerSettings;
        private CancellationTokenSource _cts;

        private readonly ITrnLogger _logger;

        public CommDeviceAliveKeeperEx(ITrnLogger logger)
        {
            _logger = logger;
            _pingScheduler = new TMGenericScheduler<DevicePingBackgroundJob>(JobKey, TriggerKey, _logger);
        }

        public async Task StartOrResumeJobAsync(IDeviceAdapter adapter, IDeviceCommunicator communicator)
        {
            try
            {
                var alreadyScheduled = await _pingScheduler.CheckIfJobIsAlreadyScheduled().ConfigureAwait(false);

                if (!alreadyScheduled)
                {
                    _schedulerSettings = GetSettingsFromDeviceCommParameters(adapter);

                    await _pingScheduler.ScheduleRecurringJobAsync
                    (
                       interval: _schedulerSettings.JobInterval,
                       initialDelay: _schedulerSettings.JobInterval,
                       maxCount: _schedulerSettings.MaxJobExecutionCount
                    )
                    .ConfigureAwait(false);

                    SetupFailedJobListener();

                    _cts = new CancellationTokenSource(_schedulerSettings.MaxExecutionTime);

                    await _pingScheduler.StartJobAsync(_cts.Token).ConfigureAwait(false);

                    _logger.WriteTrace($"{JobKey} started", TMLogTag.DeviceActivity);
                }
                else
                {
                    await _pingScheduler.ResumeJobAsync().ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        public async Task PauseJobAsync()
        {
            try
            {
                var paused = await _pingScheduler.SafePauseJobAsync().ConfigureAwait(false);

                if (paused)
                {
                    _logger.WriteTrace($"{JobKey} paused", TMLogTag.DeviceActivity);

                    await Task.Delay(_schedulerSettings.ExclusiveAccessDelay).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public async Task ResumeJobAsync()
        {
            try
            {
                await _pingScheduler.ResumeJobAsync().ConfigureAwait(false);

                _logger.WriteTrace($"{JobKey} resumed", TMLogTag.DeviceActivity);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public async Task DeleteJobAsync()
        {
            try
            {
                await _pingScheduler.DeleteJobAsync().ConfigureAwait(false);

                _logger.WriteTrace($"{JobKey} deleted", TMLogTag.DeviceActivity);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public async Task ShutDownSchedulerAsync()
        {
            try
            {
                await _pingScheduler.ShutDownSchedulerAsync().ConfigureAwait(false);

                _cts?.Dispose();

                _logger.WriteTrace("Scheduler has been shut down", TMLogTag.DeviceActivity);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private SchedulerSettings GetSettingsFromDeviceCommParameters(IDeviceAdapter adapter)
        {
            var deviceInterval = adapter?.Device?.Model?.CommParameters?.CommDeviceAliveKeeperJobInterval;

            var deviceAccessDelay = adapter?.Device?.Model?.CommParameters?.CommDeviceAliveKeeperExclusiveAccessDelay;

            var deviceMaxJobExecutionCount = adapter?.Device?.Model?.CommParameters?.CommDeviceAliveKeeperMaxJobExecutionCount;

            var deviceMaxExecutionTime = adapter?.Device?.Model?.CommParameters?.CommDeviceAliveKeeperMaxExecutionTime;

            var deviceMaxFailedJobRetries = adapter?.Device?.Model?.CommParameters?.CommDeviceAliveKeeperMaxFailedJobRetries;

            return new SchedulerSettings()
            {
                ExclusiveAccessDelay = deviceAccessDelay.Value,
                JobInterval = deviceInterval.Value,
                MaxExecutionTime = deviceMaxExecutionTime.Value,
                MaxJobExecutionCount = deviceMaxJobExecutionCount,
                MaxFailedJobRetries = deviceMaxFailedJobRetries,
            };
        }

        private void SetupFailedJobListener()
        {
            if (_schedulerSettings.MaxFailedJobRetries is not null)
            {
                IJobListener jobListener = new JobListener(_schedulerSettings.MaxFailedJobRetries.Value);

                _pingScheduler.AddListener(jobListener);
            }
        }
    }
}
