using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueDefaultReceiverServer1Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueDefaultReceiverServer1Consumer1Service : ZeccaQueueDefaultReceiverServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueDefaultReceiverServer1Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueDefaultReceiverServer1Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueDefaultReceiverServer1Consumer1Service), provider, logger)
        {
        }
    }
}