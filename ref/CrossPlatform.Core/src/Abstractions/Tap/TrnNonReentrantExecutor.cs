using System;
using System.Threading;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnNonReentrantExecutor<T>
    {
        private readonly ManualResetEvent _mreNonReentrant = new ManualResetEvent(false);
        private readonly Func<T, Task> _executeMethod;
        private Task _doWork;

        public TrnNonReentrantExecutor(Func<Task> executeMethod)
            : this(x => executeMethod())
        {
        }

        public TrnNonReentrantExecutor(Func<T, Task> executeMethod)
        {
            _executeMethod = executeMethod;
        }

        public async Task ExecuteAsync(T parameter)
        {
            if (_mreNonReentrant.WaitOne(0))
                return;

            _mreNonReentrant.Set();
            try
            {
                if (_doWork is null || _doWork.IsCompleted)
                    _doWork = _executeMethod(parameter);

                await _doWork.ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
            finally
            {
                _mreNonReentrant.Reset();
            }
        }

        public bool IsRunning => !_doWork?.IsCompleted ?? false;
    }
}