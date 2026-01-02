using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBSENDER1", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueuesSender1Service : EnelTwoBeatQueueVirtualService
    {
        private static readonly string SenderTag = nameof(EnelTwoBeatQueuesSender1Service);
        private static readonly ConcurrentQueue<QueueCommandV1> _sendQueue = new ConcurrentQueue<QueueCommandV1>();

        public EnelTwoBeatQueuesSender1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(SenderTag, _sendQueue, provider, logger)
        {
        }

        protected override void StartQueues()
        {
            UnitOfWork.StartSending(true);
        }

        [Obsolete]
        public static void EnqueueHesCommand(QueueCommandV1 hesCommand)
        {
            if (!_sendQueue.Any(x => x.Command?.Id == hesCommand.Command?.Id))
            {
                _sendQueue.Enqueue(hesCommand);
                TrnLogger.Instance.WriteDebug($"EnqueueHesCommand: enqueue new command ({_sendQueue.Count} enqueued items until now)", SenderTag);
            }
            else
            {
                TrnLogger.Instance.WriteDebug($"EnqueueHesCommand: {hesCommand.Command?.CleanId} already enqueued", SenderTag);
            }
        }
    }
}