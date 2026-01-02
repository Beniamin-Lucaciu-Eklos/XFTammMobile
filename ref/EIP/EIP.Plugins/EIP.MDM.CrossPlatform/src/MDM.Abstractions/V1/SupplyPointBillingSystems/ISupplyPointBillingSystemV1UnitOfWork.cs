using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems
{
    public interface ISupplyPointBillingSystemV1UnitOfWork : IReportV1UnitOfWork<SupplyPointBillingSystemV1Constraints, SupplyPointBillingSystemV1Filters>
    {
        ISupplyPointBillingSystemV1Service SupplyPointBillingSystemV1Service { get; }
    }
}
