using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.LPR.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATLPR4", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueLPR4Service : AtlanticaQueueLPRServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public AtlanticaQueueLPR4Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueLPR4Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}