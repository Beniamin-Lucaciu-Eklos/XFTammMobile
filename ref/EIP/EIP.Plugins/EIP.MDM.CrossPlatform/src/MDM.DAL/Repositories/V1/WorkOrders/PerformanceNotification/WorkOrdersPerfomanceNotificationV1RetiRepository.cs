using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders.PerformanceNotification;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.PerformanceNotification;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.WebApi.Controllers;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.PerformanceNotification
{
    public class WorkOrdersPerfomanceNotificationV1RetiRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWorkOrdersPerfomanceNotificationV1Repository
    {
        private const string RoutePrefix = "api/reti/v1";

        public async Task<InternalErpNotificationCommunicationOutcomeV1> SendWorkOrderPerformanceAsync(string urlApi, string modeApi, string token, WorkOrderPerformanceV1 workOrderPerformance, CancellationToken cancellationToken)
        {
            string url = $"{RoutePrefix}/Performance/CMO";

            var retiPerformanceCmo = WorkOrdersPerfomanceNotificationV1MappingHelper.MapWorkOrderPerformanceForReti(workOrderPerformance);

            using (var client = BuildWebApiClient(urlApi, modeApi, token))
            {
                UnitOfWork.Logger.WriteInfo($"Sending to {client.BaseAddress}{url}: [{Environment.NewLine}{retiPerformanceCmo.SerializeAsJson(TrnJsonSettings.ForLog)}{Environment.NewLine}]");

                //DISPOSING TO BE TESTED SendWorkOrderPerformanceAsync
                var webApiOutcome = await client.PerformPostAsync<List<Performance>, int>(url, new List<Performance>() { retiPerformanceCmo }, cancellationToken)
                                            .ConfigureAwait(false);

                if (!webApiOutcome.IsSuccess || !webApiOutcome.Response.IsSuccessStatusCode)
                {
                    return new InternalErpNotificationCommunicationOutcomeV1()
                    {
                        Result = MdmErpNotificationCommunicationResult.Failed,
                        Details = webApiOutcome?.ErrorOutcome.TrySerializeAsJson(UnitOfWork.Context)
                    };
                }

                TrnDataOutcome<int> outcome = webApiOutcome.Outcome;

                int dataOutcome = outcome.Data;

                InternalErpNotificationCommunicationOutcomeV1 internalOutcome = new InternalErpNotificationCommunicationOutcomeV1();
                internalOutcome.Details = outcome.TrySerializeAsJson(UnitOfWork.Context);

                switch (dataOutcome)
                {
                    case 1:
                        internalOutcome.Result = MdmErpNotificationCommunicationResult.Success;
                        break;
                    case 0:
                        internalOutcome.Result = MdmErpNotificationCommunicationResult.Failed;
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

        public List<InternalProcessedErpNotificationV1> ProcessForRetiEnergiaWorkOrdersPerformance(string marker)
        {
            try
            {
                List<InternalProcessedErpNotificationV1> items = new List<InternalProcessedErpNotificationV1>();

                List<M_NTFE_PROCESSED_INFO> mntfeProcessedItems = M_NTFEDB.ProcessRowsForRetiEnergiaWorkOrdersPerformance(marker, UnitOfWork);

                foreach (M_NTFE_PROCESSED_INFO mntfeProcessed in mntfeProcessedItems)
                {
                    if (!mntfeProcessed.VAL.IsNullOrWhiteSpace())
                    {
                        WorkOrderPerformanceV1 workOrderPerformance = WorkOrdersPerfomanceNotificationV1MappingHelper.MapMntfeProcessedInfo(mntfeProcessed, UnitOfWork.Context);

                        mntfeProcessed.DATS = workOrderPerformance.SerializeAsJson(UnitOfWork.Context);

                        InternalProcessedErpNotificationV1 processedErpNotification = WorkOrdersPerfomanceNotificationV1MappingHelper.MapForProcessedErpNotification(mntfeProcessed, UnitOfWork.Context);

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
