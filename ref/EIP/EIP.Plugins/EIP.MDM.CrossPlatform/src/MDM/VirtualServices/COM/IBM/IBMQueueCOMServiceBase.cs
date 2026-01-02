using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.VirtualServices.Queues;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    public abstract class IBMQueueCOMServiceBase : QueueVirtualService
    {
        public const string IBMOperatorDescription = "IBM";

        public override MdmCommunicationsTraceExternalSystem ExternalSystem { get => MdmCommunicationsTraceExternalSystem.IBMHes; }
        public override MdmHesPluginKind HesPluginKind { get => MdmHesPluginKind.IBM; }
        public override string OperatorDescription { get => IBMOperatorDescription; }

        public IBMQueueCOMServiceBase(string serviceName, Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(serviceName, provider, logger)
        {
        }

        protected override List<StandardHesIntegrationQueueInfo> GetManagedQueues()
        {
            var queueItems = new List<StandardHesIntegrationQueueInfo>();

            var publishCommissioningQueue = StandardHesIntegrationConstants.QueueInfos
                .Where(q => q.QueueName == StandardHesIntegrationConstants.PublishCommissioningQueueName)
                .First();

            queueItems.Add(publishCommissioningQueue);

            return queueItems;
        }
    }
}