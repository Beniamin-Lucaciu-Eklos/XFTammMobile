using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    public interface ISupplyPointV1UnitOfWork : IReportV1UnitOfWork<SupplyPointV1Constraints, SupplyPointV1Filters>
    {
        ISupplyPointV1Service SupplyPointV1Service { get; }
    }
}
