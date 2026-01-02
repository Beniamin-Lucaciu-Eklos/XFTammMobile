using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.DC.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATDC4", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueDC4Service : AtlanticaQueueDCServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public AtlanticaQueueDC4Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueDC4Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}