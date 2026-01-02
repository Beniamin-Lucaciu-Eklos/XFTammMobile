using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.LPR.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATLPR2", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueLPR2Service : AtlanticaQueueLPRServiceBase
    {
        private static readonly bool _connectToPrimaryServer = true;

        public AtlanticaQueueLPR2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueLPR2Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}