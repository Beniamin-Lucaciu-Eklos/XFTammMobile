using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.RRO.EnelTwoBeat
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBRROS1C10", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueueRROServer1Consumer10Service : EnelTwoBeatQueueRROServiceBase
    {
        private static readonly bool _connectToPrimaryServer = true;

        public EnelTwoBeatQueueRROServer1Consumer10Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueueRROServer1Consumer10Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}