using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    public interface IEventTriggerV1UnitOfWork : IMdmUnitOfWork
    {
        IEventTriggerV1Service EventTriggerV1Service { get; }
    }
}
