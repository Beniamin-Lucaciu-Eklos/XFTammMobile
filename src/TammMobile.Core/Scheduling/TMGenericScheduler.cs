using Quartz;
using Quartz.Impl;
using Quartz.Impl.Matchers;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Scheduling
{
    /// <summary>
    /// Generic scheduler that can be used to schedule different type of quartz job
    /// </summary>
    /// <typeparam name="TJob">A class implementing the IJob interface</typeparam>
    public class TMGenericScheduler<TJob>
        where TJob : IJob
    {
        protected readonly JobKey JobKey;
        protected readonly TriggerKey TriggerKey;
        protected TimeSpan JobInterval;
        protected IScheduler Scheduler;
        protected readonly ITrnLogger _logger;

        public TMGenericScheduler(string jobKey, string triggerKey, ITrnLogger logger)
        {
            JobKey = new JobKey(jobKey);
            TriggerKey = new TriggerKey(triggerKey);
            _logger = logger;
        }

        /// <summary>
        /// Schedule a recurring job asynchronously
        /// </summary>
        /// <param name="interval">Interval between two job executions</param>
        /// <param name="initialDelay">Initial delay before triggering the job</param>
        /// <param name="maxCount">Executions max count</param>
        /// <param name="jobParameters">Job parameters</param>
        /// <remarks>It creates a new scheduler, if an existing one is not available already</remarks>
        /// <returns></returns>
        public virtual async Task ScheduleRecurringJobAsync(TimeSpan interval, TimeSpan initialDelay, int? maxCount = null, Dictionary<string, object> jobParameters = null)
        {
            try
            {
                await CreateSchedulerIfNeededAsync().ConfigureAwait(false);

                if (await CheckIfJobIsAlreadyScheduled().ConfigureAwait(false))
                {
                    _logger.WriteTrace($"Job {JobKey.Group}.{JobKey.Name} already scheduled");
                    return;
                }

                var job = CreateJob(jobParameters);

                var trigger = CreateRecurringTrigger(interval, maxCount);

                await ScheduleJobAsync(job, trigger, initialDelay).ConfigureAwait(false);

                _logger.WriteTrace($"Job {JobKey.Group}.{JobKey.Name} has been succesfully scheduled");
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Start the scheduled job asynchronously
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>A task representing the asynchronous operation</returns>
        public virtual async Task StartJobAsync(CancellationToken cancellationToken)
        {
            try
            {
                if (Scheduler is null)
                    throw new InvalidOperationException("Scheduler must be initialized before starting the job");

                cancellationToken.Register(async () => await SafePauseJobAsync().ConfigureAwait(false));

                TriggerState triggerState = await Scheduler.GetTriggerState(TriggerKey).ConfigureAwait(false);

                if (triggerState == TriggerState.Paused)
                    await Scheduler.ResumeJob(JobKey, cancellationToken).ConfigureAwait(false);
                else
                    await Scheduler.TriggerJob(JobKey, cancellationToken).ConfigureAwait(false);

                _logger.WriteTrace($"{JobKey} started");
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Pause the current job
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        public async Task PauseJobAsync()
        {
            try
            {
                if (Scheduler is null)
                    throw new InvalidOperationException("Scheduler must be initialized before pausing the job");

                await Scheduler.PauseJob(JobKey).ConfigureAwait(false);

                _logger.WriteTrace($"{JobKey} paused");
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        public async Task<bool> SafePauseJobAsync()
        {
            try
            {
                await PauseJobAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Resume the current job
        /// </summary>
        /// <remarks>If the current job has not been paused yet, it triggers it</remarks>
        /// <returns>A task representing the asynchronous operation</returns>
        public async Task ResumeJobAsync()
        {
            try
            {
                if (Scheduler is null)
                    throw new InvalidOperationException("Scheduler must be initialized before resuming the job");

                TriggerState triggerState = await Scheduler.GetTriggerState(TriggerKey);

                if (triggerState == TriggerState.Paused)
                    await Scheduler.ResumeJob(JobKey).ConfigureAwait(false);
                else
                    await Scheduler.TriggerJob(JobKey).ConfigureAwait(false);

                _logger.WriteTrace($"{JobKey} resumed");
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Delete the current job asynchronously
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        public async Task<bool> DeleteJobAsync()
        {
            try
            {
                if (Scheduler is null)
                    return false;

                await Scheduler.DeleteJob(JobKey).ConfigureAwait(false);

                _logger.WriteTrace($"{JobKey} deleted");

                return true;
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Shut down the scheduler
        /// </summary>
        /// <param name="waitForJobsToComplete">If true, wait for the job to complete 
        /// before shutting down the scheduler</param>
        /// <remarks>Once a scheduler has been shut down, it cannot be restarted</remarks>
        /// <returns></returns>
        public async Task ShutDownSchedulerAsync(bool waitForJobsToComplete = true)
        {
            try
            {
                if (Scheduler is null)
                    return;

                await Scheduler.Shutdown(waitForJobsToComplete: true).ConfigureAwait(false);

                _logger.WriteTrace("Scheduler shut down");
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
            finally
            {
                Scheduler = null;
            }
        }

        /// <summary>
        /// Check if the current job has been already scheduled
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        public async Task<bool> CheckIfJobIsAlreadyScheduled()
        {
            try
            {
                if (Scheduler is null)
                    return false;

                return await Scheduler.CheckExists(JobKey).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Add a job listener to the scheduler for the current job
        /// </summary>
        /// <param name="listener">IJobListener</param>
        /// <exception cref="InvalidOperationException"></exception>
        public void AddListener(IJobListener listener)
        {
            if (Scheduler is null)
                throw new InvalidOperationException("Scheduler must be initialized first.");

            if (listener is not null)
                Scheduler.ListenerManager.AddJobListener(listener, KeyMatcher<JobKey>.KeyEquals(JobKey));
        }

        protected async Task ScheduleJobAsync(IJobDetail job, ITrigger trigger, TimeSpan initialDelay)
        {
            await Scheduler.ScheduleJob(job, trigger).ConfigureAwait(false);

            await Scheduler.StartDelayed(initialDelay).ConfigureAwait(false);
        }

        protected async Task CreateSchedulerIfNeededAsync()
        {
            if (Scheduler is not null)
            {
                _logger.WriteWarning($"Scheduler has been already created, skipping...");
                return;
            }

            Scheduler = await new StdSchedulerFactory().GetScheduler().ConfigureAwait(false);
        }

        protected virtual IJobDetail CreateJob(Dictionary<string, object> jobParameters = null)
        {
            var jobBuilder = JobBuilder.Create<TJob>().WithIdentity(JobKey);

            if (jobParameters is not null)
            {
                var jobMap = new JobDataMap();

                foreach (var key in jobParameters.Keys)
                    jobMap.Add(key, jobParameters[key]);

                jobBuilder.UsingJobData(jobMap);
            }

            return jobBuilder.Build();
        }

        protected virtual ITrigger CreateRecurringTrigger(TimeSpan interval, int? maxCount = null)
        {
            Action<SimpleScheduleBuilder> builder = (x =>
            {
                if (maxCount is null || maxCount == 0)
                    x.WithInterval(interval).RepeatForever();
                else
                    x.WithInterval(interval).WithRepeatCount(maxCount.Value);
            });

            return TriggerBuilder
              .Create()
              .WithIdentity(TriggerKey)
              .ForJob(JobKey)
              .WithSimpleSchedule(builder)
              .Build();
        }

        public bool IsJobScheduled { get; private set; }
    }
}
