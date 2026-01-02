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
    [VirtualService("ATCOM1", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueCOM1Service : AtlanticaQueueVirtualService
    {
        public AtlanticaQueueCOM1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueCOM1Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger)
        {
        }

        protected override void StartQueues()
        {
            List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

            StandardHesIntegrationQueueInfo publishCOMQueue = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                                q.QueueName == StandardHesIntegrationConstants.PublishCommissioningQueueName).First();

            queueItems.Add(publishCOMQueue);

            UnitOfWork.StartListening(true, queueItems);
        }
    }
}