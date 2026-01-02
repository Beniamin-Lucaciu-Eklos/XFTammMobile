using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using ConfigurationVS = Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys.EnelTwoBeatRequestSenderVirtualServiceConfiguration;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService(ConfigurationVS.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatRequestSender1VirtualService : EnelTwoBeatQueueVirtualService
    {
        public EnelTwoBeatRequestSender1VirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(VirtualServiceLogTags.EnelTwoBeatRequestSender, new ConcurrentQueue<QueueCommandV1>(), provider, logger)
        {
        }

        protected override void StartQueues()
        {
            UnitOfWork.StartSending(true, true);
        }
    }
}