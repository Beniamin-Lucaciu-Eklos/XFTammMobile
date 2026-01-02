using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Queues;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders.Queues;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues
{
    public abstract class QueueV1UnitOfWorkBase : MdmV1UnitOfWork
    {
        public IQueueV1Service QueueService => _svcQueue.Value;
        public IQueueWorkOrderV1Service WorkOrderService => _svcWorkOrder.Value;

        public string DefaultOperatorDescription { get; protected set; }
        public MdmHesPluginKind HesPluginKind { get; protected set; }
        public MdmCommunicationsTraceExternalSystem ExternalSystem { get; protected set; }

        protected Lazy<IQueueV1Service> _svcQueue;
        private Lazy<QueueWorkOrderV1Service> _svcWorkOrder;

        protected readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        public QueueV1UnitOfWorkBase(IMdmContext context)
            : base(context)
        {
            InitializeQueueUow();
        }

        public QueueV1UnitOfWorkBase(IMdmUnitOfWork parent)
            : base(parent)
        {
            InitializeQueueUow();
        }

        private void InitializeQueueUow()
        {
            _svcWorkOrder = new Lazy<QueueWorkOrderV1Service>(() =>
            {
                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };
                var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = this };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = this };

                var service = new QueueWorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands)
                { UnitOfWork = this };

                return service;
            });

            DefaultOperatorDescription = string.Empty;
        }

        public void SetDefaultOperatorDescription(string defaultOperatorDescription)
        {
            DefaultOperatorDescription = defaultOperatorDescription;
        }

        public void SetHesPluginKind(MdmHesPluginKind hesPluginKind)
        {
            HesPluginKind = hesPluginKind;
        }

        public void SetExternalSystem(MdmCommunicationsTraceExternalSystem externalSystem)
        {
            ExternalSystem = externalSystem;
        }

        public EnabledQueuesInfo<QueueInfo> SearchEnabledQueuesForAddress(bool primaryServer, string companyId, List<StandardHesIntegrationQueueInfo> managedQueues)
        {
            return QueueService.SearchEnabledQueuesForAddress(primaryServer, companyId, managedQueues);
        }

        public async Task ProcessQueueAsync(string companyInternalId, QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, uint maxThresholdForMessagesDequeue, uint delayWithoutMessagesToDisconnectMSec, CancellationToken cancellationToken)
        {
            await QueueService.ProcessQueueAsync(companyInternalId, queueInfo, maxItemsPerIteration, maxIterations, maxThresholdForMessagesDequeue, delayWithoutMessagesToDisconnectMSec, cancellationToken);
        }

        public async Task ProcessMessagesAsync(QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await QueueService.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);
        }

        public InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem)
        {
            return WorkOrderService.SafeCreateLog(logItem);
        }

        public bool IsListenerQueue(string queueName)
        {
            return QueueService.IsListenerQueue(queueName);
        }
    }
}
