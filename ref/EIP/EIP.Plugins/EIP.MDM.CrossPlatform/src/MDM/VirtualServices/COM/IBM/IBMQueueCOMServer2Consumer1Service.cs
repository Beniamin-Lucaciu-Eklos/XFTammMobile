using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueCOMServer2Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueCOMServer2Consumer1Service : IBMQueueCOMServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueCOMServer2Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public IBMQueueCOMServer2Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueCOMServer2Consumer1Service), provider, logger)
        {
        }
    }
}