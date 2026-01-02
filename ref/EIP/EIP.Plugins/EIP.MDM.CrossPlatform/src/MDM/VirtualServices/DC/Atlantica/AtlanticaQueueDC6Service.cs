using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.DC.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATDC6", typeof(GlobalResources.VirtualServices))]
    public class StandardHesIntegrationQueueDC6Service : AtlanticaQueueDCServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public StandardHesIntegrationQueueDC6Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(StandardHesIntegrationQueueDC6Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}