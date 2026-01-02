using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants
{
    public interface ISupplyPointPlantV1UnitOfWork : IReportV1UnitOfWork<SupplyPointPlantV1Constraints, SupplyPointPlantV1Filters>
    {
        ISupplyPointPlantV1Service SupplyPointPlantV1Service { get; }
    }
}
