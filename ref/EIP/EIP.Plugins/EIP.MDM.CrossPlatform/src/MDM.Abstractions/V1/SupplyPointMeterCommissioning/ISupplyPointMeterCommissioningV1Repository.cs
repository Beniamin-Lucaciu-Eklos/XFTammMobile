using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterCommissioning
{
    public interface ISupplyPointMeterCommissioningV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        Task<InternalErpNotificationCommunicationOutcomeV1> SendCommissioningInfoAsync(string urlApi, string modeM, string token, IEnumerable<ErpNotificationSupplyPointMeterCommissioningContentV1> commissioningItems, CancellationToken cancellationToken);

        List<InternalProcessedErpNotificationV1> ProcessForRetiEnergiaCommissioning(string marker);
    }
}
