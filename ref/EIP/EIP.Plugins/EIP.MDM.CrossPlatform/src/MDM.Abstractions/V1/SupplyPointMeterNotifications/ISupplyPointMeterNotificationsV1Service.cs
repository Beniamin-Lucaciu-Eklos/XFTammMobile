using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterNotifications
{
    public interface ISupplyPointMeterNotificationsV1Service : IMdmService<IMdmUnitOfWork>
    {
        Task ApplyCommissioningAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task Apply2GEnablingAlghorithmAndNotifyToErpAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
    }
}