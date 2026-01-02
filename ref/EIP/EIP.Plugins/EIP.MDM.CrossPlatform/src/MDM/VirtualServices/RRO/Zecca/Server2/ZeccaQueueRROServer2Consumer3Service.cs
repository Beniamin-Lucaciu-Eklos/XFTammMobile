using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueRROServer2Consumer3VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueRROServer2Consumer3Service : ZeccaQueueRROServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueRROServer2Consumer3VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public ZeccaQueueRROServer2Consumer3Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueRROServer2Consumer3Service), provider, logger)
        {
        }
    }
}