using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IRetiEnergiaServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        Task NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task NotifyWorkOrdersOutcomeToRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ApplyCommissioningAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task Apply2GEnablingAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task SendQuarterHourLoadProfileToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ComputeWorkOrderPerformanceAndNotifyForRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task SendDeviceDataToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}
