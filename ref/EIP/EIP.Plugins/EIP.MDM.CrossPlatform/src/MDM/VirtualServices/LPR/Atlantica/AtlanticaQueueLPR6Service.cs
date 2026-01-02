using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.LPR.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATLPR6", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueLPR6Service : AtlanticaQueueLPRServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public AtlanticaQueueLPR6Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueLPR6Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}