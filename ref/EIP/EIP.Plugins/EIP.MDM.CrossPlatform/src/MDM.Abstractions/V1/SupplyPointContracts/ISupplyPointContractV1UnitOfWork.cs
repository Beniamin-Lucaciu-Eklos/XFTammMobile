using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts
{
    public interface ISupplyPointContractV1UnitOfWork : IReportV1UnitOfWork<SupplyPointContractV1Constraints, SupplyPointContractV1Filters>
    {
        ISupplyPointContractV1Service SupplyPointContractV1Service { get; }
    }
}
