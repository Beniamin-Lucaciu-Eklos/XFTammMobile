using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings
{
    public interface ITerranovaReadingsV1WebApiClient
    {
        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>> ExecutePostToUpdateStateRagRouteAsync(string pluginUrl, string eipMode, string token, List<UpdateStateRag> items, CancellationToken cancellationToken);
        Task<TrnHttpClientOutcome<OutcomeImportDailyReading>> ExecutePostToImportDailyReadingAsync(string pluginUrl, string eipMode, string token, List<DailyReadingData> items, CancellationToken cancellationToken, IMdmUnitOfWork uow);
    }
}
