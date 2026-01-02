using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredConnectedEquipments
{
    public interface IRegisteredConnectedEquipmentV1UnitOfWork : IReportV1UnitOfWork<RegisteredConnectedEquipmentV1Constraints, RegisteredConnectedEquipmentV1Filters>
    {
        IRegisteredConnectedEquipmentV1Service RegisteredConnectedEquipmentV1Service { get; }
    }
}
