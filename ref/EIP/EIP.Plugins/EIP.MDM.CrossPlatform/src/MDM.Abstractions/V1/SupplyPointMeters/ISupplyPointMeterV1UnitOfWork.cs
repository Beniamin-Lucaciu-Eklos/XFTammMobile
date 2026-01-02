using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    public interface ISupplyPointMeterV1UnitOfWork : IReportV1UnitOfWork<SupplyPointMeterV1Constraints, SupplyPointMeterV1Filters>
    {
        ISupplyPointMeterV1Service SupplyPointMeterV1Service { get; }
    }
}
