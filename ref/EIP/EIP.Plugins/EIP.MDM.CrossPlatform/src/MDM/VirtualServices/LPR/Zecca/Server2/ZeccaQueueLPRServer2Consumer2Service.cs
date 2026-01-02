using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueLPRServer2Consumer2VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueLPRServer2Consumer2Service : ZeccaQueueLPRServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueLPRServer2Consumer2VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public ZeccaQueueLPRServer2Consumer2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueLPRServer2Consumer2Service), provider, logger)
        {
        }
    }
}