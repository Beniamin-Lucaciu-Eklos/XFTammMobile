using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueDefaultReceiverServer2Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueDefaultReceiverServer2Consumer1Service : IBMQueueDefaultReceiverServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueDefaultReceiverServer2Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public IBMQueueDefaultReceiverServer2Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueDefaultReceiverServer2Consumer1Service), provider, logger)
        {
        }
    }
}