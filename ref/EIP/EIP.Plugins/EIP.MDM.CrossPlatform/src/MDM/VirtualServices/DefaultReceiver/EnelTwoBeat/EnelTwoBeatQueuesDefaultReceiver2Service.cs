using System.Collections.Concurrent;
using System.Collections.Generic;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBDEFREC2", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueuesDefaultReceiver2Service : EnelTwoBeatQueueVirtualService
    {
        public EnelTwoBeatQueuesDefaultReceiver2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueuesDefaultReceiver2Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger)
        {
        }

        protected override void StartQueues()
        {
            List<JMSEnelTwoBeatQueueInfo> queueItems = new List<JMSEnelTwoBeatQueueInfo>();

            foreach (JMSEnelTwoBeatQueueInfo queueItem in JMSEnelTwoBeatContants.QueueInfos)
            {
                if (queueItem.QueueName.Contains(JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName)
                    || queueItem.QueueName.Contains(JMSEnelTwoBeatContants.PublishLpEventQueueName)
                    || queueItem.QueueName.Contains(JMSEnelTwoBeatContants.PublishDCEventQueueName))
                    continue;

                queueItems.Add(queueItem);
            }

            UnitOfWork.StartListening(false, queueItems);
        }
    }
}