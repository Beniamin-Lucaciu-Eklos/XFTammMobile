using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.VirtualServices.Queues;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    public abstract class ZeccaQueueDefaultReceiverServiceBase : QueueVirtualService
    {
        public const string ZeccaOperatorDescription = "ZECCA";

        public override MdmCommunicationsTraceExternalSystem ExternalSystem { get => MdmCommunicationsTraceExternalSystem.ZeccaHes; }
        public override MdmHesPluginKind HesPluginKind { get => MdmHesPluginKind.Zecca; }
        public override string OperatorDescription { get => ZeccaOperatorDescription; }

        public ZeccaQueueDefaultReceiverServiceBase(string serviceName, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(serviceName, provider, logger)
        {
        }

        protected override List<StandardHesIntegrationQueueInfo> GetManagedQueues()
        {
            var queueItems = new List<StandardHesIntegrationQueueInfo>();

            var defaultReceiverQueues = StandardHesIntegrationConstants.QueueInfos.Where(q => 
                q.QueueName == StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.SupplyPointResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.MeterResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.OperatorResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.OperationalUnitResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName ||
                q.QueueName == StandardHesIntegrationConstants.ReadingOrderResponseQueueName ||
                q.QueueName == StandardHesIntegrationConstants.UnplannedOrderRequestQueueName
                ).ToList();

            queueItems.AddRange(defaultReceiverQueues);

            return queueItems;
        }
    }
}