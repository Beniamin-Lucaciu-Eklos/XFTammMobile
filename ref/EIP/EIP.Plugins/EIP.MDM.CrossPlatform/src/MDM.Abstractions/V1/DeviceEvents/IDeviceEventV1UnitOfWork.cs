using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public interface IDeviceEventV1UnitOfWork: IMdmUnitOfWork
    {
        IDeviceEventV1Service DeviceEventV1Service { get; }

        Task DeviceEventsImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task DeviceEventsProcessingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}
