using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.RRO.EnelTwoBeat
{
    //TODO [CR][TWOBEAT AXE]
    public class EnelTwoBeatQueueRROServiceBase : EnelTwoBeatQueueVirtualService
    {
        private readonly bool _connectToPrimaryServer;

        public EnelTwoBeatQueueRROServiceBase(string tag, ConcurrentQueue<QueueCommandV1> queue, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger, bool connectToPrimaryServer)
            : base(tag, queue, provider, logger)
        {
            _connectToPrimaryServer = connectToPrimaryServer;
        }

        protected override void StartQueues()
        {
            var queueItems = new List<JMSEnelTwoBeatQueueInfo>();

            var publishRROQueue = JMSEnelTwoBeatContants.QueueInfos
                .Where(q => q.QueueName == JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName)
                .First();

            queueItems.Add(publishRROQueue);

            UnitOfWork.StartListening(_connectToPrimaryServer, queueItems);
        }
    }
}