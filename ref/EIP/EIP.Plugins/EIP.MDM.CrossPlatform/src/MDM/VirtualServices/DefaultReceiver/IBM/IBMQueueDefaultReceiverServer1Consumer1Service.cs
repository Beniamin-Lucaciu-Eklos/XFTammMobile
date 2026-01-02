using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueDefaultReceiverServer1Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueDefaultReceiverServer1Consumer1Service : IBMQueueDefaultReceiverServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueDefaultReceiverServer1Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public IBMQueueDefaultReceiverServer1Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueDefaultReceiverServer1Consumer1Service), provider, logger)
        {
        }
    }
}