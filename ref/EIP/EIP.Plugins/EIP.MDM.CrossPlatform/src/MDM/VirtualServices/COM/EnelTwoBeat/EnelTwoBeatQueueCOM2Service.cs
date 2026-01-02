using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBCOM2", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueueCOM2Service : EnelTwoBeatQueueVirtualService
    {
        public EnelTwoBeatQueueCOM2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueueCOM2Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger)
        {
        }

        protected override void StartQueues()
        {
            List<JMSEnelTwoBeatQueueInfo> queueItems = new List<JMSEnelTwoBeatQueueInfo>();

            JMSEnelTwoBeatQueueInfo publishCOMQueue = JMSEnelTwoBeatContants.QueueInfos.Where(q =>
                                q.QueueName == JMSEnelTwoBeatContants.PublishCommissioningEventQueueName).First();

            queueItems.Add(publishCOMQueue);

            UnitOfWork.StartListening(false, queueItems);
        }
    }
}