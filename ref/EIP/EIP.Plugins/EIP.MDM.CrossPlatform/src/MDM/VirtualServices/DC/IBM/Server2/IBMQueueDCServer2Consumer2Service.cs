using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(IBMQueueVirtualServiceConstants.QueueDCServer2Consumer2VSName, typeof(GlobalResources.VirtualServices))]
    public class IBMQueueDCServer2Consumer2Service : IBMQueueDCServiceBase
    {
        public override string VirtualServiceName { get => IBMQueueVirtualServiceConstants.QueueDCServer2Consumer2VSName; }
        public override bool ConnectToPrimaryServer { get => false; }

        public IBMQueueDCServer2Consumer2Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(IBMQueueDCServer2Consumer2Service), provider, logger)
        {
        }
    }
}