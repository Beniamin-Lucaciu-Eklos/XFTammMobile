using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters
{
    public interface IWarehouseMeterV1UnitOfWork : IReportV1UnitOfWork<WarehouseMeterV1Constraints, WarehouseMeterV1Filters>
    {
        IWarehouseMeterV1Service WarehouseMeterV1Service { get; }
    }
}
