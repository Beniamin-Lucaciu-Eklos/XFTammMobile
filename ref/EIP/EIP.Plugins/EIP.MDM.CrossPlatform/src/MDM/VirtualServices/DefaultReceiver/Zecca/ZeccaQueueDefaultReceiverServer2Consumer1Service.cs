using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueDefaultReceiverServer2Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueDefaultReceiverServer2Consumer1Service : ZeccaQueueDefaultReceiverServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueDefaultReceiverServer2Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public ZeccaQueueDefaultReceiverServer2Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueDefaultReceiverServer2Consumer1Service), provider, logger)
        {
        }
    }
}