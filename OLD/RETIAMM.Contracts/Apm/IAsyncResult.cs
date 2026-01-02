using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace TammMobile.Contracts.Apm
{
    public interface IAsyncResult<TResult> : IAsyncResult
    {
        TResult EndInvoke();
        void SetAsCompleted(Exception ex, bool completedSynchronously);
        void SetAsCompleted(TResult result, bool completedSynchronously);
        ITask<TResult> Task { get; }
    }
}
