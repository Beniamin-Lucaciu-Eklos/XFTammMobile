using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce
{
    public interface ITerranovaWorkForceV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        Task<InternalErpRequestNotificationOutcomeV1> SendStandAloneCommandNotificationAsync(string pluginUrl, string eipMode, string token, InternalStandAloneCommandExtendedV1 iscmdEx, CancellationToken cancellationToken);

        Task<List<InternalErpNotificationCommunicationInfoV1>> SendCommissioningInfoAsync(string pluginUrl, string eipMode, string token, List<InternalDeviceRawDataToExportV1> items, CancellationToken cancellationToken);
    }
}
