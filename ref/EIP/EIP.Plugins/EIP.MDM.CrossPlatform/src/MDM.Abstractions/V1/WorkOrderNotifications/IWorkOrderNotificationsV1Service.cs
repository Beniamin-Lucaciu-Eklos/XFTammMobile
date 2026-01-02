using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderNotifications
{
    public interface IWorkOrderNotificationsV1Service : IMdmService<IMdmUnitOfWork>
    {
        Task ComputePerformanceAndNotifyForRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}