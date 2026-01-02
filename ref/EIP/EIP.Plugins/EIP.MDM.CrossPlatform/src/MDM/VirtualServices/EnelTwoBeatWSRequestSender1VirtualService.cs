using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using ConfigurationVS = Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys.EnelTwoBeatWSRequestSenderVirtualServiceConfiguration;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService(ConfigurationVS.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatWSRequestSender1VirtualService : EnelTwoBeatWSVirtualService
    {
        public EnelTwoBeatWSRequestSender1VirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(VirtualServiceLogTags.EnelTwoBeatWSRequestSender, new ConcurrentQueue<QueueCommandV1>(), provider, logger)
        {
        }

        protected override void StartQueues()
        {
            UnitOfWork.StartSending(true, true);
        }
    }
}