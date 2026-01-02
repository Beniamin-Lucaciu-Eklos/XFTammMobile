using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Apm
{
    public abstract class SchedulerBase : IDisposable
    {
        private object _syncRoot;
        private Thread _thScheduler;
        private ManualResetEvent _playing;
        protected ManualResetEvent _queryCancel;
        private AutoResetEvent _arePauseAcknowledged;
        private ManualResetEvent _queryShutdown;
        protected AutoResetEvent _intervalChanged;
        private readonly ITrnLogger _logger;

        public SchedulerBase(ITrnLogger logger)
        {
            _syncRoot = new object();
            _playing = new ManualResetEvent(false);
            _queryCancel = new ManualResetEvent(false);
            _arePauseAcknowledged = new AutoResetEvent(false);
            _queryShutdown = new ManualResetEvent(false);
            _intervalChanged = new AutoResetEvent(false);
            _logger = logger;

            CreateAndStartSchedulerThread();
        }

        private void CreateAndStartSchedulerThread()
        {
            Log(() => nameof(CreateAndStartSchedulerThread));

            _playing.Reset();
            _queryCancel.Reset();
            _arePauseAcknowledged.Reset();
            _queryShutdown.Reset();
            _intervalChanged.Reset();

            _thScheduler = new Thread(new ThreadStart(async () => await PerformScheduleAsync().ConfigureAwait(false)));
            _thScheduler.Name = ToString();
            _thScheduler.IsBackground = true;
            _thScheduler.Start();
        }

        protected abstract TimeSpan GetInterval();

        protected abstract Task DoScheduledWorkAsync();

        public void Play()
        {
            _playing.Set();
        }

        public void Pause(TimeSpan? timeout)
        {
            lock (_syncRoot)
            {
                Log(() => "ENTER Pause");

                _playing.Reset();
                _queryCancel.Set();

                Log(() => "WAIT FOR Pause ACK");

                if (!_arePauseAcknowledged.WaitOne(timeout ?? TimeSpan.Zero))
                {
                    Log(() => $"{Caller} - Pause timeout - ABORT");
                    _thScheduler.Abort();
                    _thScheduler.Join();
                    CreateAndStartSchedulerThread();
                }

                Log(() => "EXIT Pause");
            }
        }

        public void NotifyIntervalChanged()
        {
            _intervalChanged.Set();
        }

        private async Task PerformScheduleAsync()
        {
            WaitHandle[] waitHandles = new WaitHandle[] { _queryShutdown, _playing, _queryCancel };
            try
            {
                while (true)
                {
                    Log(() => "WAIT ANY");

                    WaitHandle.WaitAny(waitHandles);

                    if (_queryShutdown.WaitOne(0))
                        break;

                    if (_queryCancel.WaitOne(0))
                    {
                        Log(() => "QUERY CANCEL DETECTED: ACK");
                        _queryCancel.Reset();
                        _arePauseAcknowledged.Set();
                        continue;
                    }

                    if (_playing.WaitOne(0))
                    {
                        Stopwatch swSchedule = Stopwatch.StartNew();
                        TimeSpan tsInterval = SafeGetInterval();

                        await DoScheduledWorkAsync().ConfigureAwait(false);

                        Log(() => "WAITING FOR ELAPSED INTERVAL");

                        while (swSchedule.Elapsed < tsInterval)
                        {
                            if (_queryShutdown.WaitOne(0)
                                || !_playing.WaitOne(0)
                                || _intervalChanged.WaitOne(0)
                                || _queryCancel.WaitOne(0))
                                break;

                            await Task.Delay(1000).ConfigureAwait(false);
                        }

                        Log(() => "END WAITING FOR ELAPSED INTERVAL");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                //intentionally not rethrown
            }
            finally
            {
                Log(() => "POLL THREAD ENDS");
            }
        }

        private TimeSpan SafeGetInterval()
        {
            TimeSpan pollInterval = GetInterval();
            pollInterval = pollInterval.TotalMilliseconds > 0 ? pollInterval : TimeSpan.FromMilliseconds(1000);
            return pollInterval;
        }

        private void Log(Func<string> message)
        {
            _logger.WriteTrace(b => b.Add($"{Caller} - {message()}").AddTag(TMLogTag.TaskExecution.ToString()));
        }

        public abstract string Caller { get; }

        public ManualResetEvent QueryCancel { get { return _queryCancel; } }

        public void Dispose()
        {
            try
            {
                Pause(TimeSpan.Zero);
                _queryShutdown.Set();
                _thScheduler.Join();

                _playing.Dispose();
                _queryCancel.Dispose();
                _arePauseAcknowledged.Dispose();
                _queryShutdown.Dispose();
                _intervalChanged.Dispose();
            }
            catch (Exception ex)
            {
                _logger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}
