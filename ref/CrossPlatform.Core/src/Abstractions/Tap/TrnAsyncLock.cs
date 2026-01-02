using System;
using System.Threading;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnAsyncLock : IDisposable
    {
        private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1, 1);

        public async Task<TrnAsyncLock> LockAsync()
        {
            await _semaphoreSlim.WaitAsync().ConfigureAwait(false);
            return this;
        }

        public void Dispose()
        {
            _semaphoreSlim.Release();
        }
    }
}
