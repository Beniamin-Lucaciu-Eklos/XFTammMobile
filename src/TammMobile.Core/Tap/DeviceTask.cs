using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Tap
{
    public interface IDeviceTask : ITrnTask<Exception>
    {
        event EventHandler<TaskProgressRequestConfirmationEventArgs> ProgressRequestConfirmation;

        void RequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest);
    }

    public class DeviceTask : TrnTask<Exception>, IDeviceTask
    {
        public event EventHandler<TaskProgressRequestConfirmationEventArgs> ProgressRequestConfirmation;

        public DeviceTask(string title, CancellationToken cancellationToken, ITrnLogger logger)
            : this(title, null, null, null, null, cancellationToken, logger)
        {
        }

        public DeviceTask(string title,
                            Func<ITrnTask<Exception>, Task<TrnTaskOutcome<Exception>>> doWork,
                            TimeSpan? taskTimeout,
                            TimeSpan? cancelTimeout,
                            TimeSpan? canCancelAfterInterval,
                            CancellationToken cancellationToken,
                            ITrnLogger logger)
            : base(title, doWork, taskTimeout, cancelTimeout, canCancelAfterInterval, cancellationToken, logger)
        {
        }

        public void RequestConfirmation(TaskProgressRequestConfirmationEventArgs e)
        {
            if (!IsCanceled)
            {
                RaiseProgressRequestConfirmation(e);
            }
        }

        protected virtual void RaiseProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs e)
        {
            ProgressRequestConfirmation?.Invoke(this, e);
        }
    }
}
