using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments
{
    public interface IWarehouseConnectedEquipmentV1UnitOfWork : IReportV1UnitOfWork<WarehouseConnectedEquipmentV1Constraints, WarehouseConnectedEquipmentV1Filters>
    {
        IWarehouseConnectedEquipmentV1Service WarehouseConnectedEquipmentV1Service { get; }
    }
}
