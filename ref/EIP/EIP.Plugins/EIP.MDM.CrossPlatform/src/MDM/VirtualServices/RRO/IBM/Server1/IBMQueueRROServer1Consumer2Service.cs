using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueRROServer1Consumer2VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueRROServer1Consumer2Service : IBMQueueRROServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueRROServer1Consumer2VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public IBMQueueRROServer1Consumer2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueRROServer1Consumer2Service), provider, logger)
        {
        }
    }
}