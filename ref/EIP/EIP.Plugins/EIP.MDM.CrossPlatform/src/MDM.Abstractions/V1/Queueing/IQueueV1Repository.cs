using System;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    public interface IQueueV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        void Connect(QueueInfo queueInfo);
        void Subscribe(string queueName, Action<string> messageProcessor);
        void Unsubscribe();
        void Send(string message);
        void Disconnect();
    }
}
