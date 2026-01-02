using System.Threading.Tasks;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    public interface IDeviceDataV1UnitOfWork : IReportV1UnitOfWork<DeviceDataV1Constraints, DeviceDataV1Filters>
    {
        IDeviceDataV1Service DeviceDataV1Service { get; }

        Task ProcessForAlarmGenerationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}
