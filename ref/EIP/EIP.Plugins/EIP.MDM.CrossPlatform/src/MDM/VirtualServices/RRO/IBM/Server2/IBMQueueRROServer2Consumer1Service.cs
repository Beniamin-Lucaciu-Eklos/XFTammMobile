using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueRROServer2Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueRROServer2Consumer1Service : IBMQueueRROServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueRROServer2Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public IBMQueueRROServer2Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueRROServer2Consumer1Service), provider, logger)
        {
        }
    }
}