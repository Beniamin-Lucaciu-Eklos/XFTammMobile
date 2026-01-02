using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueLPRServer1Consumer2VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueLPRServer1Consumer2Service : ZeccaQueueLPRServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueLPRServer1Consumer2VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueLPRServer1Consumer2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueLPRServer1Consumer2Service), provider, logger)
        {
        }
    }
}