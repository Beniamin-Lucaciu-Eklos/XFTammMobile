using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnTask<TResult> : ITrnTask<TResult>
    {
        public event EventHandler<TrnTaskProgressEventArgs> ProgressChanged;
        public event EventHandler<EventArgs> CanCancelChanged;

        private readonly TaskCompletionSource<TrnTaskOutcome<TResult>> _completionSource;
        private readonly CancellationTokenSource _ctsCancel;
        private readonly CancellationTokenSource _ctsTimeout;
        private readonly CancellationTokenSource _ctsLinked;
        private readonly ManualResetEventSlim _canCancel;
        private readonly TimeSpan? _canCancelAfterInterval;

        private readonly Func<ITrnTask<TResult>, Task<TrnTaskOutcome<TResult>>> _doWork;

        private DateTime? _startedAt;

        public TrnTask(string title, ITrnLogger logger)
            : this(title, null, null, null, null, default, logger)
        {
        }

        public TrnTask(string title, CancellationToken cancellationToken, ITrnLogger logger)
            : this(title, null, null, null, null, cancellationToken, logger)
        {
        }

        public TrnTask(string title, TimeSpan? taskTimeout, ITrnLogger logger)
        : this(title, null, taskTimeout, null, null, default, logger)
        {
        }

        public TrnTask(string title, Func<ITrnTask<TResult>, Task<TrnTaskOutcome<TResult>>> doWork, ITrnLogger logger)
            : this(title, doWork, null, null, null, default, logger)
        {
        }

        public TrnTask(string title,
                        Func<ITrnTask<TResult>, Task<TrnTaskOutcome<TResult>>> doWork,
                        TimeSpan? taskTimeout,
                        TimeSpan? cancelTimeout,
                        TimeSpan? canCancelAfterInterval,
                        CancellationToken cancellationToken,
                        ITrnLogger logger)
        {
            Title = title;

            TaskTimeout = taskTimeout ?? Timeout.InfiniteTimeSpan;
            _ctsTimeout = new CancellationTokenSource(TaskTimeout);

            CancelTimeout = cancelTimeout ?? Timeout.InfiniteTimeSpan;
            _ctsCancel = new CancellationTokenSource();

            _ctsLinked = CancellationTokenSource.CreateLinkedTokenSource(_ctsCancel.Token, _ctsTimeout.Token, cancellationToken);
            _completionSource = new TaskCompletionSource<TrnTaskOutcome<TResult>>();

            _canCancelAfterInterval = canCancelAfterInterval;
            _canCancel = new ManualResetEventSlim(_canCancelAfterInterval is null);

            _doWork = doWork;

            Logger = logger;

            IsIndeterminate = true;
        }

        public virtual bool CanPerform(string description)
        {
            if (!IsCancellationRequested)
            {
                RaiseProgressChanged(new TrnTaskProgressEventArgs(description));
                return true;
            }
            else
                return false;
        }

        public virtual bool CanPerform(string description, int percentage)
        {
            if (!IsCancellationRequested)
            {
                RaiseProgressChanged(new TrnTaskProgressEventArgs(description, percentage));
                return true;
            }
            else
                return false;
        }

        public virtual Task<TrnTaskOutcome<TResult>> RunOnThreadPoolAsync()
        {
            return RunCoreAsync(true);
        }

        public virtual Task<TrnTaskOutcome<TResult>> RunAsync()
        {
            return RunCoreAsync(false);
        }

        private async Task<TrnTaskOutcome<TResult>> RunCoreAsync(bool onThreadPool)
        {
            TrnTaskOutcome<TResult> result;
            CancellationTokenSource ctsCanCancelAfter = null;
            try
            {
                if (IsRunning)
                    throw new InvalidOperationException("Task already running");

                if (_canCancelAfterInterval is not null)
                {
                    ctsCanCancelAfter = new CancellationTokenSource(_canCancelAfterInterval.Value);
                    ctsCanCancelAfter.Token.Register(() => CanCancel = true);
                }

                _startedAt = DateTime.Now;

                if (onThreadPool)
                    result = await Task.Run(DoWorkAsync, _ctsLinked.Token).ConfigureAwait(false);
                else
                    result = await DoWorkAsync().ConfigureAwait(false);

                _completionSource.SetResult(result);
            }
            catch (Exception ex)
            {
                result = new TrnTaskOutcome<TResult>(ex);
                _completionSource.SetException(ex);
            }
            finally
            {
                ctsCanCancelAfter?.Dispose();
            }

            return result;
        }

        protected virtual Task<TrnTaskOutcome<TResult>> DoWorkAsync()
        {
            if (_doWork is not null)
                return _doWork(this);
            else
                return Task.FromResult(new TrnTaskOutcome<TResult>(default(TResult)));
        }

        public virtual async Task<bool> CancelAsync()
        {
            if (!CanCancel)
            {
                return false;
            }

            if (IsCancellationRequested)
                return false;

            if (!IsCompleted)
            {
                _ctsCancel.Cancel();
                Task taskTimeout = Task.Delay(Timeout.InfiniteTimeSpan, _ctsTimeout.Token);
                await Task.WhenAny(_completionSource.Task, taskTimeout).ConfigureAwait(false);
            }

            return IsCompleted;
        }

        protected void ThrowIfCanceled()
        {
            if (IsCancellationRequested)
                throw new TrnCanceledException();
        }

        private void RaiseProgressChanged(TrnTaskProgressEventArgs e)
        {
            IsIndeterminate = e.IsIndeterminate;

            Progress = e.ProgressPercentage;

            Description = e.ProgressDescription;

            ProgressChanged?.Invoke(this, e);
        }

        protected virtual void RaiseCanCancelChanged(EventArgs e)
        {
            CanCancelChanged?.Invoke(this, e);
        }

        protected async Task WaitWithProgressAsync(int seconds, string waitMessage)
        {
            bool previousIsIndeterminate = IsIndeterminate;
            IsIndeterminate = false;

            try
            {
                for (int i = 0; i < seconds; i++)
                {
                    int progress = (i + 1) * 100 / seconds;
                    if (!CanPerform(waitMessage, progress))
                    {
                        throw new TaskCanceledException();
                    }

                    await Task.Delay(TimeSpan.FromSeconds(1)).ConfigureAwait(false);
                }
            }
            finally
            {
                IsIndeterminate = previousIsIndeterminate;
            }
        }

        public string Title { get; protected set; }

        public string Description { get; protected set; }

        public double Progress { get; protected set; }

        public bool IsIndeterminate { get; private set; }

        public bool CanCancel
        {
            get => _canCancel.Wait(0);
            set
            {
                if (value)
                    _canCancel.Set();
                else
                    _canCancel.Reset();

                RaiseCanCancelChanged(new EventArgs());
            }
        }

        public bool IsCancellationRequested => !IsCompleted && _ctsLinked.IsCancellationRequested;

        public bool IsCanceled => _completionSource.Task.IsCanceled;

        public CancellationToken CancellationToken => _ctsLinked.Token;

        public TimeSpan CancelTimeout { get; private set; }

        public TimeSpan TaskTimeout { get; private set; }

        public bool IsTimeout => !IsCompleted && _ctsTimeout.IsCancellationRequested;

        public bool IsRunning => _startedAt is not null && !IsCompleted;

        public bool IsCompleted => _completionSource.Task.IsCompleted;

        public bool IsFaulted => _completionSource.Task.IsFaulted;

        public ITrnLogger Logger { get; }

        protected virtual TResult DefaultResult { get; } = default(TResult);

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    _ctsTimeout?.Dispose();
                    _ctsCancel?.Dispose();
                    _ctsLinked?.Dispose();
                    _canCancel.Dispose();
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }

    public class TrnTask : TrnTask<bool>
    {
        public TrnTask(string title, ITrnLogger logger)
            : this(title, null, null, null, CancellationToken.None, logger)
        {
        }

        public TrnTask(string title,
                        Func<ITrnTask<bool>, Task<TrnTaskOutcome<bool>>> doWork,
                        TimeSpan? taskTimeout,
                        TimeSpan? cancelTimeout,
                        CancellationToken cancellationToken,
                        ITrnLogger logger)
            : base(title, doWork, taskTimeout, cancelTimeout, null, cancellationToken, logger)
        {
        }
    }
}