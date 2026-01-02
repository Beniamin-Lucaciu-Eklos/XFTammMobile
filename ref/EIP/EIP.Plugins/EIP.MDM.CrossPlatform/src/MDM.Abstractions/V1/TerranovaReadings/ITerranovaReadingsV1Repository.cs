using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings
{
    public interface ITerranovaReadingsV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        Task<List<InternalErpNotificationCommunicationInfoV1>> SendReachabilityStatusInfoAsync(string pluginUrl, string eipMode, string token, List<InternalDeviceRawDataToExportV1> items, CancellationToken cancellationToken);
    }
}
