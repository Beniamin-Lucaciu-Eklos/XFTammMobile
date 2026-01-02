using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueDCServer1Consumer3VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueDCServer1Consumer3Service : IBMQueueDCServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueDCServer1Consumer3VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public IBMQueueDCServer1Consumer3Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueDCServer1Consumer3Service), provider, logger)
        {
        }
    }
}