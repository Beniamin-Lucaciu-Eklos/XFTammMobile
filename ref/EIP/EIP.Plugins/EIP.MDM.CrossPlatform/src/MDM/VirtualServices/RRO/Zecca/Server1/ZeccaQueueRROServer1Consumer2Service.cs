using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueRROServer1Consumer2VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueRROServer1Consumer2Service : ZeccaQueueRROServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueRROServer1Consumer2VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueRROServer1Consumer2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueRROServer1Consumer2Service), provider, logger)
        {
        }
    }
}