using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.DC.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    public class AtlanticaQueueDCServiceBase : AtlanticaQueueVirtualService
    {
        private readonly bool _connectToPrimaryServer;

        public AtlanticaQueueDCServiceBase(string tag, ConcurrentQueue<QueueCommandV1> queue, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger, bool connectToPrimaryServer)
            : base(tag, queue, provider, logger)
        {
            _connectToPrimaryServer = connectToPrimaryServer;
        }

        protected override void StartQueues()
        {
            var queueItems = new List<StandardHesIntegrationQueueInfo>();

            var publishReadingQueue = StandardHesIntegrationConstants.QueueInfos
                .Where(q => q.QueueName == StandardHesIntegrationConstants.PublishReadingsQueueName)
                .First();

            queueItems.Add(publishReadingQueue);

            UnitOfWork.StartListening(_connectToPrimaryServer, queueItems);
        }
    }
}