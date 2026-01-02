using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueRROServer1Consumer1VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueRROServer1Consumer1Service : IBMQueueRROServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueRROServer1Consumer1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public IBMQueueRROServer1Consumer1Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueRROServer1Consumer1Service), provider, logger)
        {
        }
    }
}