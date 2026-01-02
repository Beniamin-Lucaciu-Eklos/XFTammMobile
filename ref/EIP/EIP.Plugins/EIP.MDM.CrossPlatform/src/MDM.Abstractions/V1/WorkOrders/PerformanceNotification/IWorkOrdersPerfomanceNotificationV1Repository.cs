using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.PerformanceNotification
{
    public interface IWorkOrdersPerfomanceNotificationV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        Task<InternalErpNotificationCommunicationOutcomeV1> SendWorkOrderPerformanceAsync(string urlApi, string modeM, string token, WorkOrderPerformanceV1 workOrderPerformance, CancellationToken cancellationToken);

        List<InternalProcessedErpNotificationV1> ProcessForRetiEnergiaWorkOrdersPerformance(string marker);
    }
}