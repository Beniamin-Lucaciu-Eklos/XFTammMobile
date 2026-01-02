using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Entities;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualService.HealthItemVirtualService;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public interface IVirtualServiceTester
    {
        public void Start();
        public void Close();
        public Task[] ShowVirtualServices { get; }
    }

    public static class VirtualServicesTesterUtils
    {
        private const int StartCheckDelayMs = 200;
        private const int HealthCheckDelayMs = 50;

        public static async Task TestVirtualServiceRunAsync(IVirtualServiceTester virtualService, List<string> taskKeys, List<bool> taskEnabled)
        {
            Assert.True(taskKeys.Count == taskEnabled.Count);

            var startTestDate = DateTime.Now;
            var vsHealths = new HealthVirtualServiceSingleton();

            virtualService.Start();
            // wait to be sure that the enabled tasks are started and they have updated their health status
            await Task.Delay(StartCheckDelayMs);

            var healths = vsHealths.GetHealths();

            // check the presence of tasks in the Health info
            foreach (string taskKey in taskKeys)
            {
                Assert.True(healths.ContainsKey(taskKey));
            }

            List<DateTime> startRefresh = new List<DateTime>(taskKeys.Count);
            for (int idx = 0; idx < taskKeys.Count; idx++)
            {
                startRefresh.Add(healths[taskKeys[idx]].LastRefresh);
                if (taskEnabled[idx])
                {
                    Assert.True(startRefresh[idx] > startTestDate, $"startRefresh[{idx}] > startTestDate");
                    Assert.Contains(healths[taskKeys[idx]].Status,
                        new List<HealthItemStatus>() { HealthItemStatus.Running, HealthItemStatus.Delay });
                }
                else
                {
                    Assert.Equal(HealthItemStatus.Disabled, healths[taskKeys[idx]].Status);
                }
            }

            // wait at least one complete run of the tasks
            await Task.Delay(HealthCheckDelayMs);

            healths = vsHealths.GetHealths();

            List<DateTime> endRefresh = new List<DateTime>(taskKeys.Count);
            for (int idx = 0; idx < taskKeys.Count; idx++)
            {
                endRefresh.Add(healths[taskKeys[idx]].LastRefresh);
                if (taskEnabled[idx])
                {
                    Assert.True(endRefresh[idx] > startRefresh[idx], $"endRefresh[{idx}] > startRefresh[{idx}]");
                    Assert.Contains(healths[taskKeys[idx]].Status,
                        new List<HealthItemStatus>() { HealthItemStatus.Running, HealthItemStatus.Delay });
                }
                else
                {
                    Assert.Equal(HealthItemStatus.Disabled, healths[taskKeys[idx]].Status);
                }
            }

            virtualService.Close();
            Task.WaitAll(virtualService.ShowVirtualServices);
        }
        public static async Task TestVirtualServiceRunAsync<T, Tconfiguration>(T virtualService, ConcurrentDictionary<string, CheckVirtualServiceRun> taskOperations, List<string> forcedDisabledTaskSubNames = null)
              where T : class, IMdmVirtualService<Tconfiguration> where Tconfiguration : IVirtualServiceConfiguration
        {
            virtualService.Start();
            Task.WaitAll(virtualService.ShowVirtualServices);
            virtualService.Close();
            foreach (var item in taskOperations)
            {
                var operation = item.Value;
                if (operation.Enabled) {
                    if (forcedDisabledTaskSubNames != null && forcedDisabledTaskSubNames.Where(x => operation.TaskName.Contains(x)).Count() > 0)
                    {
                        Assert.True(operation.Status == HealthItemStatus.Disabled, $"{operation.TaskName} is should be forced to be Disabled and status is { operation.Status.ToString() }");
                        Assert.True(operation.StartDate.Equals(operation.UpdateDate));
                    }
                    else
                    {
                        Assert.True(operation.Status == HealthItemStatus.Running, $"{operation.TaskName} is enabled and status is { operation.Status.ToString() }");
                        Assert.True(operation.StartDate < operation.UpdateDate);
                    }
                } else
                {
                    Assert.True(operation.Status == HealthItemStatus.Disabled, $"{operation.TaskName} is disabled and status is { operation.Status.ToString() }");
                    Assert.True(operation.StartDate.Equals(operation.UpdateDate));
                }
            }
            await Task.CompletedTask;
        }
    }
}
