using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnDisposableAction : IDisposable
    {
        private bool _disposed;
        private Action _disposeDelegate;

        [DebuggerStepThrough]
        public TrnDisposableAction(Action disposeDelegate, string description = null)
        {
            _disposeDelegate = disposeDelegate ?? throw new ArgumentNullException(nameof(disposeDelegate));
            Description = description;
        }

        public string Description { get; }

        [DebuggerStepThrough]
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                _disposed = true;
                try
                {
                    _disposeDelegate?.Invoke();
                }
                catch (Exception ex)
                {
                    _ = ex;
                }
                finally
                {
                    _disposeDelegate = null;
                }
            }
        }
    }

    public class TrnDisposableActionAsync : IAsyncDisposable
    {
        private bool _disposed;
        private Func<ValueTask> _asyncDisposeDelegate;

        [DebuggerStepThrough]
        public TrnDisposableActionAsync(Action disposeDelegate)
        {
            disposeDelegate = disposeDelegate ?? throw new ArgumentNullException(nameof(disposeDelegate));

            _asyncDisposeDelegate = () =>
            {
                try
                {
                    disposeDelegate?.Invoke();
                    return new ValueTask();
                }
                catch (Exception ex)
                {
                    return new ValueTask(Task.FromException(ex));
                }
            };
        }

        [DebuggerStepThrough]
        public TrnDisposableActionAsync(Func<ValueTask> asyncDisposeDelegate)
        {
            _asyncDisposeDelegate = asyncDisposeDelegate ?? throw new ArgumentNullException(nameof(asyncDisposeDelegate));
        }

        [DebuggerStepThrough]
        public async ValueTask DisposeAsync()
        {
            if (!_disposed)
            {
                _disposed = true;

                try
                {
                    await DisposeCoreAsync().ConfigureAwait(false);

#pragma warning disable CA1816 // Dispose methods should call SuppressFinalize
                    GC.SuppressFinalize(this);
#pragma warning restore CA1816 // Dispose methods should call SuppressFinalize
                }
                catch (Exception ex)
                {
                    await Task.FromException(ex).ConfigureAwait(false);
                }
            }
        }

        protected virtual async ValueTask DisposeCoreAsync()
        {
            if (_asyncDisposeDelegate is not null)
            {
                try
                {
                    await (_asyncDisposeDelegate?.Invoke() ?? default).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _ = ex;
                    //nothing to do here
                }
                finally
                {
                    _asyncDisposeDelegate = null;
                }
            }
        }
    }
}