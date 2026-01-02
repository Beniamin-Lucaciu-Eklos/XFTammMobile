using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualServices;
using Terranova.WebApi.VirtualServices;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Abstractions.VirtualService
{
    public interface IMdmVirtualService<TConfiguration>
    {
        Task[] ShowVirtualServices { get; }
        void Start();
        void Close();
    }

    public static class UtilsService
    {
        public static void SetDefaultValue<T>(T confDB, T confDefault)
        {
            PropertyInfo[] properties = confDB.GetType().GetProperties();
            foreach (PropertyInfo property in properties)
            {
                var internalType = property.DeclaringType;

                if (property.GetValue(confDB) == null)
                {
                    property.SetValue(confDB, property.GetValue(confDefault));
                    continue;
                }
                if (internalType.IsClass)
                {
                    SetDefaultValue(property.GetValue(confDB), property.GetValue(confDefault));
                    continue;
                }
                if (internalType.IsPrimitive ||
                    new Type[] {
                    typeof(Enum),
                    typeof(String),
                    typeof(Decimal),
                    typeof(DateTime),
                    typeof(DateTimeOffset),
                    typeof(TimeSpan),
                    typeof(Guid),
                    typeof(Object) //correct to this, just in this context
                    }.Contains(internalType))
                {
                    property.SetValue(confDB, property.GetValue(confDefault));
                }

            }
        }
    }

    public abstract class MdmVirtualService<TUnitOfWork, TConfiguration> : TrnEIPVirtualService<TUnitOfWork>, IMdmVirtualService<TConfiguration> where TUnitOfWork : IMdmUnitOfWork where TConfiguration : IVirtualServiceConfiguration
    {
        protected TaskVirtualServiceConfiguration InternalDefaultConfiguration = new TaskVirtualServiceConfiguration().SetDefault();
        protected virtual CancellationTokenSource CancellationTokenSource { get; private set; }
        protected Dictionary<string, VirtualServicesIntance> VirtualServices { get; set; } = new Dictionary<string, VirtualServicesIntance>();
        protected IHealthVirtualService _Health = new HealthVirtualServiceSingleton();

        public Task[] ShowVirtualServices
        {
            get
            {
                List<Task> TaskList = new List<Task>();
                foreach (var service in VirtualServices)
                {
                    if (service.Value.ThWork != null)
                    {
                        TaskList.Add(service.Value.ThWork);
                    }
                }
                return TaskList.ToArray();

            }
        }

        protected virtual string GetConfigurationParamName()
        {
            VirtualServiceAttribute attr = (VirtualServiceAttribute)Attribute.GetCustomAttribute(this.GetType(), typeof(VirtualServiceAttribute));

            return attr.ResourceCode;
        }

        protected virtual TConfiguration GetVirtualServiceConfiguration()
        {
            VirtualServiceAttribute attr = (VirtualServiceAttribute)Attribute.GetCustomAttribute(this.GetType(), typeof(VirtualServiceAttribute));
            var configuration = UnitOfWork.Framework.GetVirtualServiceConfigurationByHostIdOrDefault<TConfiguration>(GetConfigurationParamName(), UnitOfWork.Context.Application.Settings.HostId);
            var defaultConfiguration = configuration.GetDefault();

            UtilsService.SetDefaultValue(configuration, defaultConfiguration);

            var health = _Health[$"{attr.ResourceCode}"];
            health.SetBaseInfo(attr.ResourceCode, UnitOfWork.Context.Application.Settings.HostId, MdmConstants.AllTasksName);
            health.Configuration = configuration.SerializeAsJson(UnitOfWork.Context);
            health.SetStatus(HealthItemVirtualService.HealthItemStatus.Running);
            return configuration;
        }

        public MdmVirtualService(string serviceName, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(serviceName, provider, logger)
        {
            CancellationTokenSource = new CancellationTokenSource();
        }

        protected virtual IVirtualServiceLongRunningTask BuildVirtualServiceLongRunningTask(int delay)
        {
            return new VirtualServiceLongRunningTask(delay, UnitOfWork, CancellationTokenSource.Token, _Health);
        }

        protected void CreateTask<T>(string serviceName, string taskName, T uowForLongRunningTask, Func<int, int, Task> operation, TaskVirtualServiceConfiguration taskConfiguration) where T : IMdmUnitOfWork
        {
            string taskFullName = $"{serviceName}-{taskName}";

            var health = _Health[taskFullName];
            health.SetBaseInfo(serviceName, UnitOfWork.Context.Application.Settings.HostId, taskName);

            if (taskConfiguration == null || taskConfiguration.Enabled)
            {
                health.SetStatus(HealthItemVirtualService.HealthItemStatus.Stopped);
                VirtualServices.Add(taskName, new VirtualServicesIntance());

                int maxItemsPerIteration = taskConfiguration?.MaxItemsPerIteration ?? InternalDefaultConfiguration.MaxItemsPerIteration.Value;
                int maxIterations = taskConfiguration?.MaxIterations ?? InternalDefaultConfiguration.MaxIterations.Value;

                UnitOfWork.Logger.WriteInfo(@$"Start {taskName} in ({serviceName}) => Max items per iteration: {maxItemsPerIteration}, Max iterations: {maxIterations}", Tag);
                UnitOfWork.Logger.WriteInfo(@$"{taskName} in ({serviceName}) => configuration {taskConfiguration.SerializeAsJson(UnitOfWork.Context)}", Tag);

                var serviceLoop = BuildVirtualServiceLongRunningTask(taskConfiguration?.Delay ?? InternalDefaultConfiguration.Delay.Value);
                serviceLoop.TaskName = taskFullName;
                serviceLoop.Tag = Tag;
                VirtualServices[taskName].UnitWork = uowForLongRunningTask;
                VirtualServices[taskName].ThWork = serviceLoop.StartNew(() => operation(maxItemsPerIteration, maxIterations));
            }
            else
            {
                health.SetStatus(HealthItemVirtualService.HealthItemStatus.Disabled);
                UnitOfWork.Logger.WriteInfo($"{taskName} in ({serviceName}) service is disabled ", Tag);
            }
        }

        protected int GetMaxItemsPerIterationOrDefault(int? maxItemsPerIteration)
        {
            int result = maxItemsPerIteration ?? InternalDefaultConfiguration.MaxItemsPerIteration.Value;

            return result;
        }

        protected int GetMaxIterationsOrDefault(int? maxIterations)
        {
            int result = maxIterations ?? InternalDefaultConfiguration.MaxIterations.Value;

            return result;
        }

        protected override void OnStop()
        {
            Logger.WriteDebug("Stopping", Tag);
            try
            {
                Logger.WriteInfo($"Stop Requested");

                CancellationTokenSource.Cancel();

                List<Task> TaskList = new List<Task>();

                foreach (var service in VirtualServices)
                {
                    if (service.Value.ThWork != null)
                    {
                        TaskList.Add(service.Value.ThWork);
                    }
                }

                Task.WaitAll(TaskList.ToArray());

                VirtualServiceAttribute attr = (VirtualServiceAttribute)Attribute.GetCustomAttribute(this.GetType(), typeof(VirtualServiceAttribute));
                var health = _Health[$"{attr.ResourceCode}"];
                health.SetStatus(HealthItemVirtualService.HealthItemStatus.Stopped);
                Logger.WriteDebug("Stopped", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, Tag);
            }
            finally
            {
                foreach (var service in VirtualServices)
                {
                    try
                    {
                        service.Value.UnitWork?.Dispose();
                    }
                    catch (Exception exDisposing)
                    {
                        Logger.WriteError(exDisposing, Tag);
                    }

                }
            }
        }
    }
}
