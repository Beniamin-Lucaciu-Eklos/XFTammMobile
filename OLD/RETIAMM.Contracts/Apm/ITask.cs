using TammMobile.Contracts.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Apm
{
    public interface ITask : IDisposable
    {
        void Cancel(int timeoutMsecs);
        bool Cancelable { get; }
        bool Canceled { get; }
        bool Completed { get; }

        WeakActionEvent<TaskProgressChangedEventArgs> ProgressChanged { get; set; }
        WeakActionEvent<EventArgs> CancelableChanged { get; set; }
        WeakActionEvent<TaskProgressUIVisibilityEventArgs> UIVisibilityChanged { get; set; }
        WeakActionEvent<TaskProgressRequestConfirmationEventArgs> ProgressRequestConfirmation { get; set; }

        string ProgressDescription { get; }
        int ProgressPercentage { get; }

        bool IsProgressIndeterminate { get; }

        bool IsUIVisible { get; }
    }

    public interface ITask<TResult> : ITask
    {
        IAsyncResult<TResult> Begin(Action<IAsyncResult<TResult>> callback, int? overallTimeout);

        ITaskResult<TResult> End(IAsyncResult<TResult> asyncResult);

        ITaskResult<TResult> ExecuteSync();

        ITaskResult<TNestedResult> ExecuteNested<TNestedResult>(ITask<TNestedResult> taskNested);
    }
}