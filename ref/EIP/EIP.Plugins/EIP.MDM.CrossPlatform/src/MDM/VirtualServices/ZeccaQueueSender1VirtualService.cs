using System.Collections.Generic;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.VirtualServices.Queues;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(ZeccaQueueVirtualServiceConstants.QueueSender1VSName, typeof(GlobalResources.VirtualServices))]
    public class ZeccaQueueSender1VirtualService : QueueVirtualService
    {
        public const string ZeccaOperatorDescription = "ZECCA";

        public override string VirtualServiceName { get => ZeccaQueueVirtualServiceConstants.QueueSender1VSName; }
        public override bool ConnectToPrimaryServer { get => true; }

        public override MdmCommunicationsTraceExternalSystem ExternalSystem { get => MdmCommunicationsTraceExternalSystem.ZeccaHes; }
        public override MdmHesPluginKind HesPluginKind { get => MdmHesPluginKind.Zecca; }
        public override string OperatorDescription { get => ZeccaOperatorDescription; }

        public ZeccaQueueSender1VirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(ZeccaQueueSender1VirtualService), provider, logger)
        {
        }

        protected override List<StandardHesIntegrationQueueInfo> GetManagedQueues()
        {
            var queueItems = new List<StandardHesIntegrationQueueInfo>();

            var senderQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();

            queueItems.AddRange(senderQueues);

            return queueItems;
        }
    }
}