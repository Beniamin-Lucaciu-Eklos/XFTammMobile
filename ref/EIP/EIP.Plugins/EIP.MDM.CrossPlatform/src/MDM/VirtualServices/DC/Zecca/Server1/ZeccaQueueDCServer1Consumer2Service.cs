using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueDCServer1Consumer2VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueDCServer1Consumer2Service : ZeccaQueueDCServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueDCServer1Consumer2VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public ZeccaQueueDCServer1Consumer2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueDCServer1Consumer2Service), provider, logger)
        {
        }
    }
}