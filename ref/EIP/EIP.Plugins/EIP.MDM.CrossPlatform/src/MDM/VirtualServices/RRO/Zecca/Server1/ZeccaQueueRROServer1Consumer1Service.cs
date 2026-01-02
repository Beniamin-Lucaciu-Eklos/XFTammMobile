using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueRROServer1Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueRROServer1Consumer1Service : ZeccaQueueRROServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueRROServer1Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueRROServer1Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueRROServer1Consumer1Service), provider, logger)
        {
        }
    }
}