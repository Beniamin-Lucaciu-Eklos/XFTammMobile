using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings
{
    public class TerranovaReadingsV1WebApiClient : TerranovaWebApiClient, ITerranovaReadingsV1WebApiClient
    {
        private const string RoutePrefix = "api/MDMM/v1";

        public async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>> ExecutePostToUpdateStateRagRouteAsync(string pluginUrl, string eipMode, string token, List<UpdateStateRag> items, CancellationToken cancellationToken)
        {
            string routeMDMM = $"{RoutePrefix}/Finalization/UpdateStateRAG";

            TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>> outcome = null;

            using (var client = BuildWebApiClient(pluginUrl, eipMode, token))
            {
                outcome = await client.PerformPostAsync<List<UpdateStateRag>, List<TrnDataItemOutcome<UpdateStateRag>>>(routeMDMM, items, cancellationToken)
                            .ConfigureAwait(false);
            }

            return outcome;
        }

        public async Task<TrnHttpClientOutcome<OutcomeImportDailyReading>> ExecutePostToImportDailyReadingAsync(
            string pluginUrl, string eipMode, string token, List<DailyReadingData> items, CancellationToken cancellationToken, IMdmUnitOfWork uow)
        {
            
            string routeMDMM = $"{RoutePrefix}/Finalization/ImportDailyReading";

            TrnHttpClientOutcome<OutcomeImportDailyReading> outcome = null;

            using (var client = BuildWebApiClient(pluginUrl, eipMode, token))
            {
                try
                {
                    uow.Logger.WriteInfo($"Sending to {client.BaseAddress}{pluginUrl} a list of {items.Count} items: [{Environment.NewLine}{items.SerializeAsJson(TrnJsonSettings.ForLog)}{Environment.NewLine}]");
                }
                catch
                {
                    uow.Logger.WriteInfo($"Sending to {client.BaseAddress}{pluginUrl} a list of {items.Count} items");
                }

                outcome = await client.PerformPostAsync<List<DailyReadingData>, OutcomeImportDailyReading>(routeMDMM, items, cancellationToken)
                .ConfigureAwait(false);
                
            }
            return outcome;
        }
    }
}
