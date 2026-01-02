using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.LPR.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    public class AtlanticaQueueLPRServiceBase : AtlanticaQueueVirtualService
    {
        private readonly bool _connectToPrimaryServer;

        public AtlanticaQueueLPRServiceBase(string tag, ConcurrentQueue<QueueCommandV1> queue, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger, bool connectToPrimaryServer)
            : base(tag, queue, provider, logger)
        {
            _connectToPrimaryServer = connectToPrimaryServer;
        }

        protected override void StartQueues()
        {
            var queueItems = new List<StandardHesIntegrationQueueInfo>();

            var publishLoadProfileQueue = StandardHesIntegrationConstants.QueueInfos
                .Where(q => q.QueueName == StandardHesIntegrationConstants.PublishLoadProfileQueueName)
                .First();

            queueItems.Add(publishLoadProfileQueue);

            UnitOfWork.StartListening(_connectToPrimaryServer, queueItems);
        }
    }
}