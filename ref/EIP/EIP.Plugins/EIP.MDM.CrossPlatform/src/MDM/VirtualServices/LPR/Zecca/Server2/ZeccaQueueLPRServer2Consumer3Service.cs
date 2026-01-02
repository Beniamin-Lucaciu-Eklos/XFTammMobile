using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueLPRServer2Consumer3VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueLPRServer2Consumer3Service : ZeccaQueueLPRServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueLPRServer2Consumer3VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public ZeccaQueueLPRServer2Consumer3Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueLPRServer2Consumer3Service), provider, logger)
        {
        }
    }
}