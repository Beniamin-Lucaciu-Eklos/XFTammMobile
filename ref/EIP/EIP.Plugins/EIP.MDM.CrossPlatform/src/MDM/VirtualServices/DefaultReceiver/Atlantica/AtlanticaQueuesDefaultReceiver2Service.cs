using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATDEFREC2", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueuesDefaultReceiver2Service : AtlanticaQueueVirtualService
    {
        public AtlanticaQueuesDefaultReceiver2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueuesDefaultReceiver2Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger)
        {
        }

        protected override void StartQueues()
        {
            List<StandardHesIntegrationQueueInfo> queueItems = StandardHesIntegrationConstants.QueueInfos.Where(x =>
                x.QueueName.Contains(StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.SupplyPointResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.MeterResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.OperatorResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.OperationalUnitResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.ReadingOrderResponseQueueName) ||
                x.QueueName.Contains(StandardHesIntegrationConstants.UnplannedOrderRequestQueueName)
                ).ToList();

            UnitOfWork.StartListening(false, queueItems);
        }
    }
}