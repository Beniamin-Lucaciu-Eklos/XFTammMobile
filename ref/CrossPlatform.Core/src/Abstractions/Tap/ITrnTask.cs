using System;
using System.Threading;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public interface ITrnTask : IDisposable
    {
        string Description { get; }
        string Title { get; }

        double Progress { get; }
        bool IsIndeterminate { get; }

        bool CanCancel { get; }
        Task<bool> CancelAsync();
        bool IsCancellationRequested { get; }
        bool IsCanceled { get; }

        CancellationToken CancellationToken { get; }

        TimeSpan CancelTimeout { get; }
        TimeSpan TaskTimeout { get; }
        bool IsTimeout { get; }

        bool IsRunning { get; }

        bool IsCompleted { get; }

        bool IsFaulted { get; }

        event EventHandler<TrnTaskProgressEventArgs> ProgressChanged;
    }

    public interface ITrnTask<TResult> : ITrnTask
    {
        Task<TrnTaskOutcome<TResult>> RunAsync();
        Task<TrnTaskOutcome<TResult>> RunOnThreadPoolAsync();
    }
}