using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualServices;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Entities;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public class VirtualServiceLongRunningTaskMock : IVirtualServiceLongRunningTask
    {
        public string TaskName { get; set; } = "Test";
        public string Tag { get; set; } = "Test";
        private TimeSpan Delay { get; set; }
        private IHealthVirtualService Health = new HealthVirtualServiceSingleton();
        private CancellationToken CancellationToken { get; set; }

        public VirtualServiceLongRunningTaskMock(int delay, CancellationToken token)
        {
            Delay = TimeSpan.FromMilliseconds(delay);
            CancellationToken = token;
        }

        public Task StartNew(Func<Task> operation)
        {
            var task = Task.Factory.StartNew(async () =>
            {
                var health = Health[TaskName];
                try
                {
                    CancellationToken.ThrowIfCancellationRequested();
                    await operation().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    health.SetStatus(HealthItemVirtualService.HealthItemStatus.Error, ex.Message);
                    throw;
                }

                health.SetStatus(HealthItemVirtualService.HealthItemStatus.Stopped);
            }).Unwrap().ContinueWith(tsk =>
            {
                if (!tsk.IsCanceled && tsk.Exception != null)
                {
                    throw tsk.Exception.InnerException;
                }
            }, TaskContinuationOptions.None);
            return task;
        }
    }

    public class VirtualServiceLongRunningTaskForRunTestTask : IVirtualServiceLongRunningTask
    {
        public string TaskName { get; set; } = "";
        private TimeSpan Delay { get; set; }
        private CancellationToken CancellationToken { get; set; }
        public string Tag { get; set; } = "";
        private IHealthVirtualService Health;
        private ConcurrentDictionary<string, CheckVirtualServiceRun> TaskOperations;
        public VirtualServiceLongRunningTaskForRunTestTask(int delay, CancellationToken token, IHealthVirtualService health, ConcurrentDictionary<string, CheckVirtualServiceRun> taskOperations)
        {
            Delay = TimeSpan.FromSeconds(delay);
            CancellationToken = token;
            Health = health ?? new HealthVirtualServiceSingleton();
            TaskOperations = taskOperations;
        }

        public Task StartNew(Func<Task> operation)
        {
            return Task.Factory.StartNew(() =>
            GetVirtualServiceLongDelayAsync(operation).Wait(), TaskCreationOptions.LongRunning);
        }

        private async Task GetVirtualServiceLongDelayAsync(Func<Task> operation)
        {
            await Task.CompletedTask;
            TaskOperations[TaskName].Status = HealthItemVirtualService.HealthItemStatus.Running;
            TaskOperations[TaskName].UpdateDate = DateTime.Now.AddSeconds(10);

            TaskOperations[TaskName].Completed = true;
        }
    }
}









