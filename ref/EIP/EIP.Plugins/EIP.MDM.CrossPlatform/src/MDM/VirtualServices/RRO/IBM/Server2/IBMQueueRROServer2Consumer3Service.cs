using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueRROServer2Consumer3VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueRROServer2Consumer3Service : IBMQueueRROServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueRROServer2Consumer3VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public IBMQueueRROServer2Consumer3Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueRROServer2Consumer3Service), provider, logger)
        {
        }
    }
}