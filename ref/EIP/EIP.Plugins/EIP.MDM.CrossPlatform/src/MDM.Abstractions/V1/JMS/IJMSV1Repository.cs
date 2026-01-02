using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS
{
    public interface IJMSV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        void LogMessage(IQueueTextMessageV1 item);
    }
}
