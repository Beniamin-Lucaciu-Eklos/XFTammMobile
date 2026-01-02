using System;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    public interface IDequeuedMessagesV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        string GetNormalizedQueuePath(string workingPath, QueueInfo queueInfo);
        int CountMessages(string queuePath);
        void StoreMessage(string queuePath, string content);
        int? ReadAndProcessMessageItems(QueueInfo queueInfo, Func<QueueInfo, string, int> processMessageItems);
    }
}
