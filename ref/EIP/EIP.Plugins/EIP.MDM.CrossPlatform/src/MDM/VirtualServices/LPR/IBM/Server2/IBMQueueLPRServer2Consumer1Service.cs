using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueLPRServer2Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueLPRServer2Consumer1Service : IBMQueueLPRServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueLPRServer2Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public IBMQueueLPRServer2Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueLPRServer2Consumer1Service), provider, logger)
        {
        }
    }
}