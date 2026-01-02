using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus
{
    public interface ISupplyPointStatusV1UnitOfWork : IReportV1UnitOfWork<SupplyPointStatusV1Constraints, SupplyPointStatusV1Filters>
    {
        ISupplyPointStatusV1Service SupplyPointStatusV1Service { get; }
    }
}
