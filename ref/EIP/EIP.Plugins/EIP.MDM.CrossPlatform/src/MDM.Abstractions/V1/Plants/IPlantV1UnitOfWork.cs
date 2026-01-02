using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants
{
    public interface IPlantV1UnitOfWork : IReportV1UnitOfWork<PlantV1Constraints, PlantV1Filters>
    {
        IPlantV1Service PlantV1Service { get; }
    }
}
