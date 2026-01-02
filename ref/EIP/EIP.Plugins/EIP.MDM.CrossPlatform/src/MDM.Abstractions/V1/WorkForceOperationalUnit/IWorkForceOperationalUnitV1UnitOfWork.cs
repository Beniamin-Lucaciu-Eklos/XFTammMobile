using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit
{
    public interface IWorkForceOperationalUnitV1UnitOfWork : IMdmUnitOfWork
    {
        IWorkForceOperationalUnitV1Service WorkForceOperationalUnitV1Service { get; }
    }
}
