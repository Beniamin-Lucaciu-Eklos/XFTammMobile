using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments
{
    public interface ISupplyPointConnectedEquipmentV1UnitOfWork : IReportV1UnitOfWork<SupplyPointConnectedEquipmentV1Constraints, SupplyPointConnectedEquipmentV1Filters>
    {
        ISupplyPointConnectedEquipmentV1Service SupplyPointConnectedEquipmentV1Service { get; }
    }
}
