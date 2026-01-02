using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    public interface ISupplyPointDataV1UnitOfWork : IMdmUnitOfWork
    {
        ISupplyPointDataV1Service SupplyPointDataV1Service { get; }
    }
}
