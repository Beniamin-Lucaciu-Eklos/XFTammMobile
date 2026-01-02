using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices
{
    public interface IWarehouseDeviceV1UnitOfWork : IReportV1UnitOfWork<WarehouseDeviceV1Constraints, WarehouseDeviceV1Filters>
    {
        IWarehouseDeviceV1Service WarehouseDeviceV1Service { get; }
    }
}
