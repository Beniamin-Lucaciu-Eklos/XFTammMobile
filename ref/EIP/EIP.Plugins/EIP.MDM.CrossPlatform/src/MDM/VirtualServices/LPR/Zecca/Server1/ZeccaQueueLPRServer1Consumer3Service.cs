using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueLPRServer1Consumer3VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueLPRServer1Consumer3Service : ZeccaQueueLPRServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueLPRServer1Consumer3VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueLPRServer1Consumer3Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueLPRServer1Consumer3Service), provider, logger)
        {
        }
    }
}