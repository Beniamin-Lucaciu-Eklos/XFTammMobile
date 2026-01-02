using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.MdmCoreOperationsVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class MdmCoreOperationsVirtualService : MdmVirtualService<IMdmUnitOfWork, MdmCoreOperationsVirtualServiceConfiguration>
    {
        public MdmCoreOperationsVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.CoreOperations), provider, logger)
        {
        }

        protected override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return new MdmV1UnitOfWork(context);
        }

        protected virtual IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            return context;
        }

        public virtual IEventTriggerV1UnitOfWork BuildEventTriggerV1UnitOfWork()
        {
            return DependencyResolverV1.GetEventTriggerV1UnitOfWork(BuildContext());
        }

        public virtual IWorkOrderV1UnitOfWork BuildWorkOrderV1ServiceV1UnitOfWork()
        {
            return DependencyResolverV1.GetWorkOrdersV1UnitOfWork(BuildContext());
        }

        public virtual ICommunicationsTraceLoggedV1UnitOfWork BuildCommunicationsTraceLoggedV1UnitOfWork()
        {
            return DependencyResolverV1.GetCommunicationsTraceLoggedV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForProcessBufferedCommunicationsTrace(configuration);

                StartTaskForUnmarkForCleanupData(configuration);

                StartTaskForCommunicationsTraceLoggedCleanUp(configuration);

                StartTaskForReloadPluginConfiguration(configuration);

                StartTaskForSendMetaMetrics(configuration);

                StartTaskForMetricsExporterRecreate(configuration);

                StartTaskForAddZeroToMetrics(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        public virtual void StartTaskForUnmarkForCleanupData(MdmCoreOperationsVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmCoreOperationsVirtualServiceConfiguration.ServiceName, MdmCoreOperationsVirtualServiceConfiguration.UnmarkForCleanupTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IEventTriggerV1UnitOfWork internaluow = BuildEventTriggerV1UnitOfWork())
                    {
                        await internaluow.EventTriggerV1Service.UnmarkForCleanupAsync(CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.Telemanagement.UnmarkStandAloneAndGenericCommandsForCleanupAsync(CancellationTokenSource.Token).ConfigureAwait(false);

                        await internaluow.Telemanagement.UnmarkAllWorkOrderDataForCleanupAsync(CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.UnmarkForCleanup);
        }

        public virtual void StartTaskForCommunicationsTraceLoggedCleanUp(MdmCoreOperationsVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmCoreOperationsVirtualServiceConfiguration.ServiceName, MdmCoreOperationsVirtualServiceConfiguration.CommunicationsTraceLoggedCleanUpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    var thresholdDays = configuration.CommunicationsTraceLoggedCleanUpDays ?? MdmCoreOperationsVirtualServiceConfiguration.DefaultCommunicationsTraceLoggedCleanUpDays;
                    using (ICommunicationsTraceLoggedV1UnitOfWork internaluow = BuildCommunicationsTraceLoggedV1UnitOfWork())
                    {
                        await internaluow.CommunicationsTraceLoggedV1Service.CleanUpItemsAsync(maxItemsPerIteration, maxIterations, thresholdDays, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.CommunicationsTraceLoggedCleanUp);
        }

        public virtual void StartTaskForProcessBufferedCommunicationsTrace(MdmCoreOperationsVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmCoreOperationsVirtualServiceConfiguration.ServiceName, MdmCoreOperationsVirtualServiceConfiguration.ProcessBufferedCommunicationsTraceTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (ICommunicationsTraceLoggedV1UnitOfWork internaluow = BuildCommunicationsTraceLoggedV1UnitOfWork())
                    {
                        await internaluow.CommunicationsTraceLoggedV1Service.ProcessBufferedItemsAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ProcessBufferedCommunicationsTrace);
        }

        public virtual void StartTaskForReloadPluginConfiguration(MdmCoreOperationsVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmCoreOperationsVirtualServiceConfiguration.ServiceName,
                        MdmCoreOperationsVirtualServiceConfiguration.ReloadPluginConfigurationTaskName, BuildUnitOfWork(),
                 (maxItemsPerIteration, maxIterations) =>
                 {
                     using (var uow = BuildUnitOfWork())
                     {
                         uow.Framework.ReloadMetricsSettingsIfNeeded(uow.Context.Settings.HostId);
                         uow.Framework.ReloadTracesSettingsIfNeeded(MdmConstants.AllHostsId);
                         uow.Framework.ReloadHealthSettingsIfNeeded(uow.Context.Settings.HostId);
                     }

                     return Task.CompletedTask;
                 },
                configuration.ReloadPluginConfiguration);
        }

        public virtual void StartTaskForSendMetaMetrics(MdmCoreOperationsVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmCoreOperationsVirtualServiceConfiguration.ServiceName,
                        MdmCoreOperationsVirtualServiceConfiguration.SendMetaMetricsTaskName, BuildUnitOfWork(),
                 (maxItemsPerIteration, maxIterations) =>
                 {
                     using (var uow = BuildUnitOfWork())
                     {
                         uow.Framework.UpdateMetaMetricsCounters();
                     }

                     return Task.CompletedTask;
                 },
                configuration.SendMetaMetrics);
        }

        public virtual void StartTaskForMetricsExporterRecreate(MdmCoreOperationsVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmCoreOperationsVirtualServiceConfiguration.ServiceName,
                        MdmCoreOperationsVirtualServiceConfiguration.MetricsExporterRecreateTaskName, BuildUnitOfWork(),
                 (maxItemsPerIteration, maxIterations) =>
                 {
                     using (var uow = BuildUnitOfWork())
                     {
                         uow.Framework.RecreateMetricsExporters();
                     }

                     return Task.CompletedTask;
                 },
                configuration.MetricsExporterRecreate);
        }

        public virtual void StartTaskForAddZeroToMetrics(MdmCoreOperationsVirtualServiceConfiguration configuration)
        {
            CreateTask(MdmCoreOperationsVirtualServiceConfiguration.ServiceName,
                        MdmCoreOperationsVirtualServiceConfiguration.AddZeroToMetricsTaskName, BuildUnitOfWork(),
                 (maxItemsPerIteration, maxIterations) =>
                 {
                     using (var uow = BuildUnitOfWork())
                     {
                         uow.Framework.AddZeroToMetricsCounters();
                     }

                     return Task.CompletedTask;
                 },
                configuration.AddZeroToMetrics);
        }
    }
}
