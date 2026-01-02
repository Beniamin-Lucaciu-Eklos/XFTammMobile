using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;

namespace Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce
{
    //TODO [CR]
    public class TerranovaWorkForceV1WebApiClient : TerranovaWebApiClient, ITerranovaWorkForceV1WebApiClient
    {
        private const string ObsoleteApiRoutePrefix = "api/MDMW/v1";
        private const string ApiRoutePrefix = "MDMW/api/v1";

        public async Task<TrnHttpClientOutcome<int>> ExecutePostToStandAloneCommandRouteAsync(string pluginUrl,
                                                                                        string eipMode,
                                                                                        string token,
                                                                                        StandAloneResponse standAloneReponse,
                                                                                        CancellationToken cancellationToken)
        {
            string routeMDMW = $"{ObsoleteApiRoutePrefix}/StandAlone/StandAloneResponse";

            TrnHttpClientOutcome<int> outcome = null;

            using (var client = BuildWebApiClient(pluginUrl, eipMode, token))
            {
                outcome = await client.PerformPostAsync<StandAloneResponse, int>(routeMDMW, standAloneReponse, cancellationToken)
                            .ConfigureAwait(false);
            }

            return outcome;
        }

        public async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>> ExecutePostToCommissioningInfoRouteAsync(string pluginUrl, string eipMode, string token, List<AdditionalDataArgs> items, CancellationToken cancellationToken)
        {
            string routeMDMW = $"{ApiRoutePrefix}/AdditionalPodData/UpdateAdditionalPODData";

            TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>> outcome = null;

            using (var client = BuildWebApiClient(pluginUrl, eipMode, token))
            {
                outcome = await client.PerformPostAsync<List<AdditionalDataArgs>, List<TrnDataItemOutcome<AdditionalDataArgs>>>(routeMDMW, items, cancellationToken)
                            .ConfigureAwait(false);
            }

            return outcome;
        }
    }
}
