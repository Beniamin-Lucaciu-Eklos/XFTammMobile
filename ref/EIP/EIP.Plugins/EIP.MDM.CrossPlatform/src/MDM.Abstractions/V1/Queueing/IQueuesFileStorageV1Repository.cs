using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing
{
    public interface IQueuesFileStorageV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        string GetNormalizedQueuePath(string workingPath, string queueName);

        string CreateMessageFile(string queuePath, string content);

        void ConsumeMessageFiles(string queuePath, string queueName, ConsumeTextMessageV1 consumeMessage, CancellationToken cancellationToken);

        void DeleteQueueFileStorage(string queuePath);
    }
}
