using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeter2GEnabling
{
    public class SupplyPointMeter2GEnablingV1MdmWRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointMeter2GEnablingV1Repository
    {
        private const string RoutePrefix = "api/mdmw/v1";

        public async Task<InternalErpNotificationCommunicationOutcomeV1> Send2GEnablingInfoAsync(string urlApi, string modeApi, string token, ErpNotificationSupplyPointMeter2GEnablingContentV1 enablingInfo, CancellationToken cancellationToken)
        {
            string url = $"{RoutePrefix}/PMS2/AggiornaDataMessaInServizio";

            var mdmw2GEnablingInfo = SupplyPointMeter2GEnablingV1MappingHelper.Map2GEnablingInfoForMdmw(enablingInfo);

            using (var client = BuildWebApiClient(urlApi, modeApi, token))
            {
                UnitOfWork.Logger.WriteInfo($"Sending to {client.BaseAddress}{url}: [{Environment.NewLine}{mdmw2GEnablingInfo.SerializeAsJson(TrnJsonSettings.ForLog)}{Environment.NewLine}]");

                //DISPOSING TO BE TESTED Send2GEnablingInfoAsync
                var webApiOutcome = await client.PerformPostAsync<MessaInServizio2G, EsitoMessaInServizio2G>(url, mdmw2GEnablingInfo, cancellationToken)
                                            .ConfigureAwait(false);

                if (!webApiOutcome.IsSuccess || !webApiOutcome.Response.IsSuccessStatusCode)
                {
                    return new InternalErpNotificationCommunicationOutcomeV1()
                    {
                        Result = MdmErpNotificationCommunicationResult.Failed,
                        Details = webApiOutcome?.ErrorOutcome.TrySerializeAsJson(UnitOfWork.Context)
                    };
                }

                TrnDataOutcome<EsitoMessaInServizio2G> outcome = webApiOutcome.Outcome;

                EsitoMessaInServizio2G dataOutcome = outcome.Data;

                InternalErpNotificationCommunicationOutcomeV1 internalOutcome = new InternalErpNotificationCommunicationOutcomeV1();
                internalOutcome.Details = outcome.TrySerializeAsJson(UnitOfWork.Context);

                switch (dataOutcome.Esito)
                {
                    case 0:
                        internalOutcome.Result = MdmErpNotificationCommunicationResult.Success;
                        break;
                    case 1:
                        internalOutcome.Result = MdmErpNotificationCommunicationResult.Failed;
                        break;
                    case 2:
                        internalOutcome.Result = MdmErpNotificationCommunicationResult.AskForRetry;
                        break;
                }

                return internalOutcome;
            }
        }

        private TrnJsonHttpClient BuildWebApiClient(string urlApi, string modeApi, string token)
        {
            var client = new TrnJsonHttpClient(new Uri(urlApi));
            client.DefaultRequestHeaders.Add(ControllersHelper.EIPModeHeaderName, modeApi);
            client.DefaultRequestHeaders.Add(ControllersHelper.TokenHeaderName, token);

            return client;
        }

        public List<InternalProcessedErpNotificationV1> ProcessForRetiEnergia2GEnabling(string marker)
        {
            try
            {
                List<InternalProcessedErpNotificationV1> items = new List<InternalProcessedErpNotificationV1>();

                List<M_NTFE_PROCESSED_INFO_ForRetiEnergia2GEnablingInfoAlghorithm> mntfeProcessedItems = M_NTFEDB.ProcessRowsForRetiEnergia2GEnablingInfoAlghorithm(marker, UnitOfWork);

                foreach (var mntfeProcessed in mntfeProcessedItems)
                {
                    if (!mntfeProcessed.VAL.IsNullOrWhiteSpace())
                    {
                        ErpNotificationSupplyPointMeter2GEnablingContentV1 supplyPointMeter2GEnabling = SupplyPointMeter2GEnablingV1MappingHelper.MapMntfeProcessedInfo(mntfeProcessed, UnitOfWork.Context);

                        mntfeProcessed.DATS = supplyPointMeter2GEnabling.SerializeAsJson(UnitOfWork.Context);

                        InternalProcessedErpNotificationV1 processedErpNotification = SupplyPointMeter2GEnablingV1MappingHelper.MapForProcessedErpNotification(mntfeProcessed, UnitOfWork.Context);

                        items.Add(processedErpNotification);
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
