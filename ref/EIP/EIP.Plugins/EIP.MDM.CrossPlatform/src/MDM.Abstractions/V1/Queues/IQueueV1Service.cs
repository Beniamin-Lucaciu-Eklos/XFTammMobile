using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues
{
    public interface IQueueV1Service : IMdmService<IQueueV1UnitOfWork>
    {
        MdmHesPluginKind HesPluginKind { get; }

        EnabledQueuesInfo<QueueInfo> SearchEnabledQueuesForAddress(bool primaryServer, string companyId, List<StandardHesIntegrationQueueInfo> managedQueues);

        Task ProcessQueueAsync(string companyInternalId, QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, uint maxThresholdForMessagesDequeue, uint delayWithoutMessagesToDisconnectMSec, CancellationToken cancellationToken);

        Task ProcessMessagesAsync(QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        bool IsListenerQueue(string queueName);
    }
}
