using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueRROServer1Consumer3VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueRROServer1Consumer3Service : ZeccaQueueRROServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueRROServer1Consumer3VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueRROServer1Consumer3Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueRROServer1Consumer3Service), provider, logger)
        {
        }
    }
}