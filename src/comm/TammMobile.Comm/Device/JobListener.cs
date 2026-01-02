using Quartz;
using Quartz.Listener;
using System.Threading;
using System.Threading.Tasks;

namespace TammMobile.Comm.Device
{
    /// <summary>
    /// It performs actions based on events occuring within the scheduler
    /// </summary>
    /// <remarks>
    /// Job-related events include a notification that the job is about to be executed, 
    /// and a notification when the job has completed execution
    /// </remarks>
    internal class JobListener : JobListenerSupport
    {
        private int _currentFailedJobCount = 0;
        private readonly int _maxFailedJobCount = 0;

        public override string Name => nameof(JobListener);

        public JobListener(int maxFailedJobCount)
        {
            _maxFailedJobCount = maxFailedJobCount;
        }

        public override async Task JobWasExecuted(IJobExecutionContext context, JobExecutionException jobException, CancellationToken cancellationToken = default)
        {
            _currentFailedJobCount = jobException is not null ? ++_currentFailedJobCount : 0;

            if (_currentFailedJobCount == _maxFailedJobCount)
                await context.Scheduler.PauseJob(context.JobDetail.Key);
        }
    }
}
