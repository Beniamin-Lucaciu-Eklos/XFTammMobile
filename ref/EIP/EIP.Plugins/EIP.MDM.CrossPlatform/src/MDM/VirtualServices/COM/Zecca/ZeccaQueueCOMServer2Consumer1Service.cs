using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueCOMServer2Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueCOMServer2Consumer1Service : ZeccaQueueCOMServiceBase
    {
        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueCOMServer2Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public ZeccaQueueCOMServer2Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueCOMServer2Consumer1Service), provider, logger)
        {
        }
    }
}