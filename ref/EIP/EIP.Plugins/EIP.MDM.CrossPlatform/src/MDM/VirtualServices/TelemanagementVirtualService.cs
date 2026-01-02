using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.TelemanagementVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class TelemanagementVirtualService : MdmVirtualService<IMdmUnitOfWork, TelemanagementVirtualServiceConfiguration>
    {

        public TelemanagementVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.Telemanagement), provider, logger)
        {

        }

        protected override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return new MdmV1UnitOfWork(context);
        }

        public virtual IWorkOrderV1UnitOfWork BuildWorkOrderUnitOfWork()
        {
            return DependencyResolverV1.GetWorkOrdersV1UnitOfWork(BuildContext());
        }

        protected virtual IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            return context;
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForWorkOrdersValidateAndProcessIncomingRequests(configuration);
                StartTaskForWorkOrdersWorkflowManager(configuration);
                StartTaskForWorkOrdersProcessExpired(configuration);
                StartTaskForWorkOrdersApplyMassiveWorkOrdersUpdateProcedures(configuration);
                StartTaskForWorkOrdersImportCommandsRawData(configuration);
                StartTaskForCommandsProcessStandAloneCommands(configuration);
                StartTaskForProcessAutomaticMassiveWorkOrders(configuration);
                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected virtual Task ValidateAndProcessIncomingWorkOrdersAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.Telemanagement.WorkOrder.ValidateAndProcessIncomingRequestsAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task WorkOrdersWorkFlowManagerAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.Telemanagement.WorkOrder.WorkFlowManagerAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task ApplyStrategyForExpiredWorkOrdersAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.Telemanagement.WorkOrder.ApplyStrategyForExpiredWorkOrdersAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task ApplyMassiveWorkOrdersUpdateProceduresAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.Telemanagement.WorkOrder.ApplyMassiveWorkOrdersUpdateProceduresAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task WorkOrdersImportCommandsRawDataAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.Telemanagement.WorkOrder.ImportCommandsRawDataAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task ProcessStandAloneCommandsAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.Telemanagement.Command.ProcessStandAloneCommandsV1Async(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task ProcessAutomaticMassiveWorkOrders_CreationAsync(IWorkOrderV1UnitOfWork uow, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            return uow.WorkOrderV1Service.GenerateAutomaticMassiveWorkOrderAsync(maxItemsPerIteration, cancellationToken);
        }
        protected virtual Task ProcessAutomaticMassiveWorkOrders_ReiterationAsync(IWorkOrderV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.WorkOrderV1Service.ReiterationAutomaticMassiveWorkOrderAsync(maxItemsPerIteration, cancellationToken);
        }


        private void StartTaskForWorkOrdersValidateAndProcessIncomingRequests(TelemanagementVirtualServiceConfiguration configuration)
        {
            CreateTask(TelemanagementVirtualServiceConfiguration.ServiceName, TelemanagementVirtualServiceConfiguration.WorkOrdersValidateAndProcessIncomingRequestsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await ValidateAndProcessIncomingWorkOrdersAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkOrdersValidateAndProcessIncomingRequests);
        }

        private void StartTaskForWorkOrdersWorkflowManager(TelemanagementVirtualServiceConfiguration configuration)
        {
            CreateTask(TelemanagementVirtualServiceConfiguration.ServiceName, TelemanagementVirtualServiceConfiguration.WorkOrdersWorkFlowManagerTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await WorkOrdersWorkFlowManagerAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkOrdersWorkFlowManager);
        }

        private void StartTaskForWorkOrdersProcessExpired(TelemanagementVirtualServiceConfiguration configuration)
        {
            CreateTask(TelemanagementVirtualServiceConfiguration.ServiceName, TelemanagementVirtualServiceConfiguration.WorkOrdersProcessExpiredTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await ApplyStrategyForExpiredWorkOrdersAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkOrdersProcessExpired);
        }

        private void StartTaskForWorkOrdersApplyMassiveWorkOrdersUpdateProcedures(TelemanagementVirtualServiceConfiguration configuration)
        {
            CreateTask(TelemanagementVirtualServiceConfiguration.ServiceName, TelemanagementVirtualServiceConfiguration.WorkOrdersApplyMassiveWorkOrdersUpdateProceduresTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await ApplyMassiveWorkOrdersUpdateProceduresAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkOrdersApplyMassiveWorkOrdersUpdateProcedures);
        }

        private void StartTaskForWorkOrdersImportCommandsRawData(TelemanagementVirtualServiceConfiguration configuration)
        {
            CreateTask(TelemanagementVirtualServiceConfiguration.ServiceName, TelemanagementVirtualServiceConfiguration.WorkOrdersImportCommandsRawDataTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await WorkOrdersImportCommandsRawDataAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkOrdersImportCommandsRawData);
        }

        private void StartTaskForCommandsProcessStandAloneCommands(TelemanagementVirtualServiceConfiguration configuration)
        {
            CreateTask(TelemanagementVirtualServiceConfiguration.ServiceName, TelemanagementVirtualServiceConfiguration.CommandsProcessStandAloneCommandsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await ProcessStandAloneCommandsAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.CommandsProcessStandAloneCommands);
        }

        private void StartTaskForProcessAutomaticMassiveWorkOrders(TelemanagementVirtualServiceConfiguration configuration)
        {
            CreateTask(TelemanagementVirtualServiceConfiguration.ServiceName, TelemanagementVirtualServiceConfiguration.ProcessAutomaticMassiveWorkOrdersTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (var internaluow = BuildWorkOrderUnitOfWork())
                    {
                        await ProcessAutomaticMassiveWorkOrders_CreationAsync(internaluow, maxItemsPerIteration, CancellationTokenSource.Token).ConfigureAwait(false);
                        await ProcessAutomaticMassiveWorkOrders_ReiterationAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.ProcessAutomaticMassiveWorkOrders);
        }
    }
}
