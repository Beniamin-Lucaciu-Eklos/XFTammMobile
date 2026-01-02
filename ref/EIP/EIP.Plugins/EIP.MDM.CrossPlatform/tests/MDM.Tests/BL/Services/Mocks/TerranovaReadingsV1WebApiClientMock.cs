using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Terranova.EIP.Plugin.MDM.Tests.BL.Services.ErpNotificationServiceTest;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.CrossPlatform.Core.Web;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    internal class TerranovaReadingsV1WebApiClientMock : ITerranovaReadingsV1WebApiClient
    {
        private Func<List<DailyReadingData>, bool> Callback;
        public TerranovaReadingsV1WebApiClientMock()
        {

        }
        public TerranovaReadingsV1WebApiClientMock(Func<List<DailyReadingData>, bool> callback) {
            Callback = callback;
        }    
        public TerranovaReadingsV1WebApiClientMockExecutionResult ExecutionResult { get; set; }

        public Task<TrnHttpClientOutcome<OutcomeImportDailyReading>> ExecutePostToImportDailyReadingAsync(string pluginUrl, string eipMode, string token, List<DailyReadingData> items, CancellationToken cancellationToken, IMdmUnitOfWork uow)
        {
            var dataItem = new OutcomeImportDailyReading();
            TrnDataOutcome<OutcomeImportDailyReading> trnOutcome = new TrnDataOutcome<OutcomeImportDailyReading>(dataItem, 1, 0, true, TrnDataOutcomeStatus.Success);
            var result = new TrnHttpClientOutcome<OutcomeImportDailyReading>(pluginUrl, new System.Net.Http.HttpResponseMessage { StatusCode = System.Net.HttpStatusCode.OK }, trnOutcome);

            if (Callback != null && !Callback(items)) {
                throw new Exception();
            }
            // var result =  new TrnHttpClientOutcome<OutcomeImportDailyReading>();
            return Task.FromResult(result);
        }

        public Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>> ExecutePostToUpdateStateRagRouteAsync(string pluginUrl, string eipMode, string token, List<UpdateStateRag> items, CancellationToken cancellationToken)
        {
            TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>> result;

            switch (ExecutionResult)
            {
                case TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKo:
                    {
                        var dataItem = new List<TrnDataItemOutcome<UpdateStateRag>>();

                        items.ForEach(x =>
                        {
                            dataItem.Add(new TrnDataItemOutcome<UpdateStateRag>(x.RequestID, x, TrnDataOutcomeStatus.Error));
                        });

                        TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>> trnOutcome = new TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>(dataItem, dataItem.Count(), 0, true, TrnDataOutcomeStatus.Error);
                        result = new TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>(pluginUrl, new HttpResponseMessage { StatusCode = System.Net.HttpStatusCode.OK }, trnOutcome);

                        break;
                    }

                case TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise:
                    {
                        var dataItem = new List<TrnDataItemOutcome<UpdateStateRag>>();

                        int i = 0;
                        items.ForEach(x =>
                        {
                            dataItem.Add(new TrnDataItemOutcome<UpdateStateRag>(x.RequestID, x, i == 0 ? TrnDataOutcomeStatus.Error : TrnDataOutcomeStatus.Success));
                            i++;
                        });

                        TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>> trnOutcome = new TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>(dataItem, dataItem.Count(), 0, true, TrnDataOutcomeStatus.PartialSuccess);
                        result = new TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>(pluginUrl, new System.Net.Http.HttpResponseMessage { StatusCode = System.Net.HttpStatusCode.OK }, trnOutcome);

                        break;
                    }

                case TerranovaReadingsV1WebApiClientMockExecutionResult.UrlNotFound:
                    {
                        result = new TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>(pluginUrl, new System.Net.Http.HttpResponseMessage { StatusCode = System.Net.HttpStatusCode.NotFound }, (TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>)null);
                        break;
                    }

                case TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk:
                default:
                    {
                        var dataItem = new List<TrnDataItemOutcome<UpdateStateRag>>();

                        items.ForEach(x =>
                        {
                            dataItem.Add(new TrnDataItemOutcome<UpdateStateRag>(x.RequestID, x, TrnDataOutcomeStatus.Success));
                        });

                        TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>> trnOutcome = new TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>(dataItem, dataItem.Count(), 0, true, TrnDataOutcomeStatus.Success);
                        result = new TrnHttpClientOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>(pluginUrl, new System.Net.Http.HttpResponseMessage { StatusCode = System.Net.HttpStatusCode.OK }, trnOutcome);

                        break;
                    }
            }

            return Task.FromResult(result);
        }

        
    }
}
