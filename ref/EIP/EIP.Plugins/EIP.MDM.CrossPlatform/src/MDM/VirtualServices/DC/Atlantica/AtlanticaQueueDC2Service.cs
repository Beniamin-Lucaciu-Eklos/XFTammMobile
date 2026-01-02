using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.DC.Atlantica
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("ATDC2", typeof(GlobalResources.VirtualServices))]
    public class StandardHesIntegrationQueueDC2Service : AtlanticaQueueDCServiceBase
    {
        private static readonly bool _connectToPrimaryServer = true;

        public StandardHesIntegrationQueueDC2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(StandardHesIntegrationQueueDC2Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}