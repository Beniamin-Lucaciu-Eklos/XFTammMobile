using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;


namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator
{
    public interface IWorkForceOperatorV1UnitOfWork : IMdmUnitOfWork
    {
        IWorkForceOperatorV1Service WorkForceOperatorV1Service { get; }
    }
}
