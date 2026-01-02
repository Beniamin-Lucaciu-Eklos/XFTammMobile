using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConditions
{
    public interface ISupplyPointConditionV1UnitOfWork : IReportV1UnitOfWork<SupplyPointConditionV1Constraints, SupplyPointConditionV1Filters>
    {
        ISupplyPointConditionV1Service SupplyPointConditionV1Service { get; }
    }
}
