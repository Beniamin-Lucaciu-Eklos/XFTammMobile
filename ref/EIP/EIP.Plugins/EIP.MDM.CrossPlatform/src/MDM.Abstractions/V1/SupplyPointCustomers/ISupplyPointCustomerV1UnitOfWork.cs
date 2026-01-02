using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers
{
    public interface ISupplyPointCustomerV1UnitOfWork : IReportV1UnitOfWork<SupplyPointCustomerV1Constraints, SupplyPointCustomerV1Filters>
    {
        ISupplyPointCustomerV1Service SupplyPointCustomerV1Service { get; }
    }
}
