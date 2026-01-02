using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    public interface ICurrentDeviceDataV1UnitOfWork : IReportV1UnitOfWork<CurrentDeviceDataV1Constraints, CurrentDeviceDataV1Filters>
    {
        ICurrentDeviceDataV1Service CurrentDeviceDataV1Service { get; }
    }
}
