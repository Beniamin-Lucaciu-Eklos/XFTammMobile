using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues
{
    public interface IQueueV1UnitOfWork : IMdmUnitOfWork
    {
        void SetDefaultOperatorDescription(string defaultOperatorDescription);
        void SetHesPluginKind(MdmHesPluginKind hesPluginKind);
        void SetExternalSystem(MdmCommunicationsTraceExternalSystem externalSystem);

        EnabledQueuesInfo<QueueInfo> SearchEnabledQueuesForAddress(bool primaryServer, string companyId, List<StandardHesIntegrationQueueInfo> managedQueues);

        Task ProcessQueueAsync(string companyInternalId, QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, uint maxThresholdForMessagesDequeue, uint delayWithoutMessagesToDisconnectMSec, CancellationToken cancellationToken);

        Task ProcessMessagesAsync(QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem);

        bool IsListenerQueue(string queueName);
    }
}
