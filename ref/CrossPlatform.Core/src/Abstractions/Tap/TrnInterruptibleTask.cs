using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnInterruptibleTask : IAsyncDisposable
    {
        private readonly TrnAsyncLock _asyncLock = new TrnAsyncLock();
        private readonly ITrnLogger Logger;

        private string _name;
        private Thread _worker;
        private readonly Func<CancellationToken, Task> _doWorkAsync;
        private CancellationTokenSource _ctsWork;

        private ManualResetEventSlim _isRunning = new ManualResetEventSlim();

        public TrnInterruptibleTask(string name, Func<CancellationToken, Task> doWorkAsync, TimeSpan defaultStopTimeout, ITrnLogger logger)
        {
            _name = name;
            _doWorkAsync = doWorkAsync;
            DefaultStopTimeout = defaultStopTimeout;
            Logger = logger;
        }

        public async Task StartAsync()
        {
            using (await _asyncLock.LockAsync().ConfigureAwait(false))
            {
                if (_isRunning.IsSet)
                {
                    throw new InvalidOperationException($"{nameof(TrnInterruptibleTask)} {_name} already started");
                }

                _ctsWork = new CancellationTokenSource();

                _worker = new Thread(DoWork)
                {
                    Name = _name,
                    IsBackground = true
                };
                _worker.Start();
                _isRunning.Set();
            }
        }

        private void DoWork()
        {
            try
            {
                Logger.WriteTrace("Start");

                using (CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(_ctsWork.Token))
                {
                    _doWorkAsync?.Invoke(cts.Token).Wait();
                }
            }
            catch (OperationCanceledException)
            {
                Logger.WriteTrace("Cancellation");
            }
            catch (Exception ex)
            {
                Logger.WriteTrace(ex);
            }
            finally
            {
                Logger.WriteTrace("Stop");
                _isRunning?.Reset();
            }
        }

        public async Task StopAsync(TimeSpan stopTimeout, CancellationToken cancellationToken)
        {
            using (_asyncLock.LockAsync())
            {
                if (_isRunning?.IsSet ?? false && _worker is not null)
                {
                    _ctsWork.Cancel();
                    try
                    {
                        using (var ctsClose = new TrnTimedCancellationTokenSource(stopTimeout, cancellationToken))
                        {
                            Logger.WriteTrace("WaitingCancellationAcknowledge");

                            await _isRunning.WaitOneAsync(ctsClose.Delay, ctsClose.Token).ConfigureAwait(false);

                            if (_isRunning.IsSet)
                            {
                                try
                                {
                                    Logger.WriteTrace("ForcingInterrupt");
                                    _worker.Interrupt();
                                    _worker.Join(stopTimeout);
                                }
                                catch (Exception ex)
                                {
                                    Logger.WriteTrace(ex, "ForcingInterrupted");
                                }

                                Logger.WriteTrace("WaitingCancellationAcknowledge");

                                await _isRunning.WaitOneAsync(ctsClose.Token).ConfigureAwait(false);
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteTrace(ex, "StopWithException");
                    }
                    finally
                    {
                        _ctsWork?.Dispose();
                        _ctsWork = null;
                        _worker = null;
                    }
                }

                _isRunning?.Reset();
            }
        }

        public TimeSpan DefaultStopTimeout { get; }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await DisposeCoreAsync().ConfigureAwait(false);
            }
            catch
            {
                //nothing to do here
            }
            finally
            {
#pragma warning disable CA1816 // Dispose methods should call SuppressFinalize
                GC.SuppressFinalize(this);
#pragma warning restore CA1816 // Dispose methods should call SuppressFinalize
            }
        }

        protected virtual async ValueTask DisposeCoreAsync()
        {
            try
            {
                try
                {
                    await StopAsync(DefaultStopTimeout, CancellationToken.None).ConfigureAwait(false);
                }
                catch
                {
                    //nothing to do here
                }

                _isRunning?.Dispose();
                _isRunning = null;
            }
            catch
            {
                //nothing to do here
            }
        }
    }
}
