using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeterCommissioning
{
    public class SupplyPointMeterCommissioningV1MdmMRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointMeterCommissioningV1Repository
    {
        private const string RoutePrefix = "api/MDMM/v1/Finalization";

        public async Task<InternalErpNotificationCommunicationOutcomeV1> SendCommissioningInfoAsync(string urlApi, string modeApi, string token, IEnumerable<ErpNotificationSupplyPointMeterCommissioningContentV1> commissioningInfos, CancellationToken cancellationToken)
        {
            string url = $"{RoutePrefix}/UpdateDateOfService";

            var mdmmCommissioningInfos = SupplyPointMeterCommissioningV1MappingHelper.MapCommissioningInfoForMdmm(commissioningInfos);

            using (var client = BuildWebApiClient(urlApi, modeApi, token))
            {
                UnitOfWork.Logger.WriteInfo($"Sending to {client.BaseAddress}{url}: [{Environment.NewLine}{mdmmCommissioningInfos.SerializeAsJson(TrnJsonSettings.ForLog)}{Environment.NewLine}]");

                //DISPOSING TO BE TESTED SendCommissioningInfoAsync
                var webApiOutcome = await client.PerformPostAsync<List<UpdateDateOfService>, OutcomeUpdateDateOfService>(url, mdmmCommissioningInfos, cancellationToken)
                                            .ConfigureAwait(false);

                if (!webApiOutcome.IsSuccess || !webApiOutcome.Response.IsSuccessStatusCode)
                {
                    throw new TrnCommunicationException(webApiOutcome?.ErrorOutcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger));
                }

                TrnDataOutcome<OutcomeUpdateDateOfService> outcome = webApiOutcome.Outcome;

                OutcomeUpdateDateOfService dataOutcome = outcome.Data;

                InternalErpNotificationCommunicationOutcomeV1 internalOutcome = new InternalErpNotificationCommunicationOutcomeV1()
                {
                    Result = dataOutcome.IsSuccess ? MdmErpNotificationCommunicationResult.Success : MdmErpNotificationCommunicationResult.Failed,
                    Details = outcome.TrySerializeAsJson(UnitOfWork.Context)
                };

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

        public List<InternalProcessedErpNotificationV1> ProcessForRetiEnergiaCommissioning(string marker)
        {
            try
            {
                List<InternalProcessedErpNotificationV1> items = new List<InternalProcessedErpNotificationV1>();

                List<M_NTFE_PROCESSED_INFO> mntfeProcessedItems = M_NTFEDB.ProcessRowsForRetiEnergiaCommissioningAlghorithm(marker, UnitOfWork);

                foreach (M_NTFE_PROCESSED_INFO mntfeProcessed in mntfeProcessedItems)
                {
                    if (!mntfeProcessed.VAL.IsNullOrWhiteSpace())
                    {
                        ErpNotificationSupplyPointMeterCommissioningContentV1 supplyPointMeterCommissioningItem = new ErpNotificationSupplyPointMeterCommissioningContentV1()
                        {
                            CommissioningDate = DateTime.ParseExact(mntfeProcessed.VAL, "yyyyMMdd", CultureInfo.InvariantCulture),
                            DeviceSerialNumber = mntfeProcessed.CODMSE,
                            SupplyPointCode = mntfeProcessed.CODUTE
                        };

                        mntfeProcessed.DATS = supplyPointMeterCommissioningItem.SerializeAsJson(UnitOfWork.Context);

                        InternalProcessedErpNotificationV1 processedErpNotification = SupplyPointMeterCommissioningV1MappingHelper.MapForProcessedErpNotification(mntfeProcessed, UnitOfWork.Context);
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
