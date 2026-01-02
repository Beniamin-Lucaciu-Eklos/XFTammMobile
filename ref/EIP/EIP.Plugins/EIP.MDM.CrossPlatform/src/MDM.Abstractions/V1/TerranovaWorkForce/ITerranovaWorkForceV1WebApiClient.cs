using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce
{
    public interface ITerranovaWorkForceV1WebApiClient
    {
        Task<TrnHttpClientOutcome<int>> ExecutePostToStandAloneCommandRouteAsync(string pluginUrl, string eipMode, string token, StandAloneResponse standAloneReponse, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>> ExecutePostToCommissioningInfoRouteAsync(string pluginUrl, string eipMode, string token, List<AdditionalDataArgs> items, CancellationToken cancellationToken);
    }
}
