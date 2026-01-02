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
    [VirtualService("ATCOM2", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueCOM2Service : AtlanticaQueueVirtualService
    {
        public AtlanticaQueueCOM2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueCOM2Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger)
        {
        }

        protected override void StartQueues()
        {
            List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

            StandardHesIntegrationQueueInfo publishCOMQueue = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                                q.QueueName == StandardHesIntegrationConstants.PublishCommissioningQueueName).First();

            queueItems.Add(publishCOMQueue);

            UnitOfWork.StartListening(false, queueItems);
        }
    }
}