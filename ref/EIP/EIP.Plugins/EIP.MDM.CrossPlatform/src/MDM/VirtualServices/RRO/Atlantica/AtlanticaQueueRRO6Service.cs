using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.RRO.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATRRO6", typeof(GlobalResources.VirtualServices))]
    public class AtlanticaQueueRRO6Service : AtlanticaQueueRROServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public AtlanticaQueueRRO6Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(AtlanticaQueueRRO6Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}