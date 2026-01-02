using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.VirtualServices.Queues;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    public abstract class ZeccaQueueRROServiceBase : QueueVirtualService
    {
        public const string ZeccaOperatorDescription = "ZECCA";

        public override MdmCommunicationsTraceExternalSystem ExternalSystem { get => MdmCommunicationsTraceExternalSystem.ZeccaHes; }
        public override MdmHesPluginKind HesPluginKind { get => MdmHesPluginKind.Zecca; }
        public override string OperatorDescription { get => ZeccaOperatorDescription; }

        public ZeccaQueueRROServiceBase(string serviceName, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(serviceName, provider, logger)
        {
        }

        protected override List<StandardHesIntegrationQueueInfo> GetManagedQueues()
        {
            var queueItems = new List<StandardHesIntegrationQueueInfo>();

            var publishRROQueue = StandardHesIntegrationConstants.QueueInfos
                .Where(q => q.QueueName == StandardHesIntegrationConstants.ReadingOrderPublishQueueName)
                .First();

            queueItems.Add(publishRROQueue);

            return queueItems;
        }
    }
}