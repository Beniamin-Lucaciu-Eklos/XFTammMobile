using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueCOMServer1Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueCOMServer1Consumer1Service : ZeccaQueueCOMServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueCOMServer1Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueCOMServer1Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueCOMServer1Consumer1Service), provider, logger)
        {
        }
    }
}