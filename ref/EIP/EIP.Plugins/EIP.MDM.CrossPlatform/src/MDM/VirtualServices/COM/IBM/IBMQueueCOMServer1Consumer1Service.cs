using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueCOMServer1Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueCOMServer1Consumer1Service : IBMQueueCOMServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueCOMServer1Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public IBMQueueCOMServer1Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueCOMServer1Consumer1Service), provider, logger)
        {
        }
    }
}