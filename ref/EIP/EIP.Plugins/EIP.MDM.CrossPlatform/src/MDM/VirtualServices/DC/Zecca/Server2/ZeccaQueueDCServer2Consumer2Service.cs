using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueDCServer2Consumer2VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueDCServer2Consumer2Service : ZeccaQueueDCServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueDCServer2Consumer2VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public ZeccaQueueDCServer2Consumer2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueDCServer2Consumer2Service), provider, logger)
        {
        }
    }
}