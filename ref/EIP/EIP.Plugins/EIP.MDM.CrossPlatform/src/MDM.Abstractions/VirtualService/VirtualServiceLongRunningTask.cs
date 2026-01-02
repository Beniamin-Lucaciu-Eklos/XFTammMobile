using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;

namespace Terranova.EIP.Plugin.MDM.Abstractions.VirtualServices
{
    public interface IVirtualServiceLongRunningTask
    {
        string TaskName { get; set; }
        string Tag { get; set; }
        Task StartNew(Func<Task> operation);
    }

    public class VirtualServiceLongRunningTask : IVirtualServiceLongRunningTask
    {
        public string TaskName { get; set; } = "";
        private TimeSpan Delay { get; set; }
        private CancellationToken CancellationToken { get; set; }
        private ITrnUnitOfWork UnitOfWork { get; set; }
        public string Tag { get; set; } = "";
        private IHealthVirtualService Health;
        public VirtualServiceLongRunningTask(int delay, ITrnUnitOfWork uow, CancellationToken token, IHealthVirtualService health)
        {
            Delay = TimeSpan.FromSeconds(delay);
            CancellationToken = token;
            UnitOfWork = uow;
            Health = health ?? new HealthVirtualServiceSingleton();
        }

        public Task StartNew(Func<Task> operation)
        {
            var task = Task.Factory.StartNew(() =>
            GetVirtualServiceLongDelayAsync(operation), TaskCreationOptions.LongRunning).Unwrap();
            return task;

            //Replaced .Unwrap() with .Wait(), to returning a Task
        }

        private async Task GetVirtualServiceLongDelayAsync(Func<Task> operation)
        {
            var health = Health[TaskName];
            while (true)
            {
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    health.SetStatus(HealthItemVirtualService.HealthItemStatus.Running);

                    Stopwatch stopWatch = new Stopwatch();
                    stopWatch.Start();
                    await operation().ConfigureAwait(false);
                    stopWatch.Stop();

                    if (stopWatch.Elapsed.TotalSeconds > 4)
                    {
                        UnitOfWork.Logger.WriteInfo($"{TaskName} elapsed {stopWatch.Elapsed.TotalSeconds} seconds", Tag);
                    }

                    health.SetStatus(HealthItemVirtualService.HealthItemStatus.Delay);
                    await Task.Delay(Delay, CancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException ex)
                {
                    _ = ex;
                    break;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError($"Error in task {TaskName}", Tag);
                    UnitOfWork.Logger.WriteError(ex);
                    health.SetStatus(HealthItemVirtualService.HealthItemStatus.Error, ex.Message);
                    await Task.Delay(Delay, CancellationToken).ConfigureAwait(false);
                }

            }
            health.SetStatus(HealthItemVirtualService.HealthItemStatus.Stopped);
        }
    }
}
