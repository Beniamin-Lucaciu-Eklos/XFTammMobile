using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    public class TestRabbitMQUnitOfWorkBase : QueueV1UnitOfWorkBase, IQueueV1UnitOfWork
    {
        public IDequeuedMessagesV1Repository DequeuedMsg { get => _repoFileStorage; }

        protected IDequeuedMessagesV1Repository _repoFileStorage;

        public TestRabbitMQUnitOfWorkBase(IMdmContext context)
            : base(context)
        {
        }

        public TestRabbitMQUnitOfWorkBase(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public string GetNormalizedQueuePath(string fullPath, QueueInfo queueInfo)
        {
            return _repoFileStorage.GetNormalizedQueuePath(Context.Settings.StorageInfo.PersistentPath.FullPath, queueInfo);
        }
    }
}
