using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueLPRServer1Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueLPRServer1Consumer1Service : IBMQueueLPRServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueLPRServer1Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public IBMQueueLPRServer1Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueLPRServer1Consumer1Service), provider, logger)
        {
        }
    }
}