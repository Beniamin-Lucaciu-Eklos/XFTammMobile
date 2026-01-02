using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.LPR.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATLPR1", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueLPR1Service : AtlanticaQueueLPRServiceBase
    {
        private static readonly bool _connectToPrimaryServer = true;

        public AtlanticaQueueLPR1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueLPR1Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}