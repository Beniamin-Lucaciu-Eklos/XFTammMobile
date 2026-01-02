using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.RRO.EnelTwoBeat
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBRROS2C1", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueueRROServer2Consumer1Service : EnelTwoBeatQueueRROServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public EnelTwoBeatQueueRROServer2Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueueRROServer2Consumer1Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}