using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization
{
    public interface IWorkForceSynchronizationV1UnitOfWork : IMdmUnitOfWork
    {
        IWorkForceOperationalUnitV1Service WorkforceOperationalUnitV1Service { get; }

       IWorkForceOperatorV1Service WorkforceOperatorV1Service { get; }
    }
}
