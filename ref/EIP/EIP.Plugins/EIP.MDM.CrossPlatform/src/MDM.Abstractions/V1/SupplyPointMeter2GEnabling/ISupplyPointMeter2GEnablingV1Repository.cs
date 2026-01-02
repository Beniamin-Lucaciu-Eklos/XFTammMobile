using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeter2GEnabling
{
    public interface ISupplyPointMeter2GEnablingV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        Task<InternalErpNotificationCommunicationOutcomeV1> Send2GEnablingInfoAsync(string urlApi, string modeM, string token, ErpNotificationSupplyPointMeter2GEnablingContentV1 enablingInfoItems, CancellationToken cancellationToken);

        List<InternalProcessedErpNotificationV1> ProcessForRetiEnergia2GEnabling(string marker);
    }
}