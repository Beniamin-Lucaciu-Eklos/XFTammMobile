using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.RRO.EnelTwoBeat
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBRROS2C5", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueueRROServer2Consumer5Service : EnelTwoBeatQueueRROServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public EnelTwoBeatQueueRROServer2Consumer5Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueueRROServer2Consumer5Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}