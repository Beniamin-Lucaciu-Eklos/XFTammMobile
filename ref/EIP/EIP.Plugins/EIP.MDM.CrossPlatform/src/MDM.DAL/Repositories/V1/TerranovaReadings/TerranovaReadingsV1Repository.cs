using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings
{
    public class TerranovaReadingsV1Repository : MdmV1Repository<IMdmUnitOfWork>, ITerranovaReadingsV1Repository
    {
        private readonly ITerranovaReadingsV1WebApiClient _webApiClient;

        public TerranovaReadingsV1Repository(ITerranovaReadingsV1WebApiClient webApiClient)
        {
            _webApiClient = webApiClient;
        }

        public async Task<List<InternalErpNotificationCommunicationInfoV1>> SendReachabilityStatusInfoAsync(string pluginUrl, string eipMode, string token, List<InternalDeviceRawDataToExportV1> items, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"Send reachability status notifications to MDMM (block of {items?.Count() ?? 0} elements): {message}";
            };

            Func<InternalDeviceRawDataToExportV1, string, MdmErpNotificationCommunicationResult, string, InternalErpNotificationCommunicationInfoV1> buildOutcome = (deviceDataToExport, request, result, details) =>
            {
                return new InternalErpNotificationCommunicationInfoV1()
                {
                    CommunicationOutcome = new InternalErpNotificationCommunicationOutcomeV1()
                    {
                        Id = deviceDataToExport.Id,
                        Result = result,
                        Details = details
                    },
                    RequestSent = request
                };
            };

            if (items.IsNullOrEmpty())
            {
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage("No elements to send!"));
                return new List<InternalErpNotificationCommunicationInfoV1>();
            }

            var sentItems = new List<InternalErpNotificationCommunicationInfoV1>();

            if (pluginUrl.IsNullOrEmpty() || eipMode.IsNullOrEmpty() || token.IsNullOrEmpty())
            {
                string message = MdmRepositoryV1Helper.BuildMissingPluginParametersMessage(pluginUrl, eipMode, token);

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                items.ForEach(x =>
                {
                    var outcomeItem = buildOutcome(x, string.Empty, MdmErpNotificationCommunicationResult.AskForRetry, message);
                    sentItems.Add(outcomeItem);
                });

                return sentItems;
            }

            var updateStateRagItems = TerranovaReadingsV1MappingHelper.MapReachabilityStatusNotifications(items, UnitOfWork.Context);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"START Sending to plugin URL {pluginUrl}"));

            var outcome = await _webApiClient.ExecutePostToUpdateStateRagRouteAsync(pluginUrl, eipMode, token, updateStateRagItems, cancellationToken).ConfigureAwait(false);

            if (outcome.HasResponse && outcome.Response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    var res = outcome.Outcome as TrnDataOutcome<List<TrnDataItemOutcome<UpdateStateRag>>>;

                    sentItems = new List<InternalErpNotificationCommunicationInfoV1>();

                    items.ForEach(x =>
                    {
                        var dataItemOutcome = res.Data.Where(y => y.Id == x.Id).FirstOrDefault();
                        if (dataItemOutcome != null)
                        {
                            string rawRequest = updateStateRagItems.Where(sentItem => sentItem.RequestID == x.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                            string receivedRawContent = dataItemOutcome.TrySerializeAsJson(UnitOfWork.Context);
                            MdmErpNotificationCommunicationResult result = dataItemOutcome.Status == TrnDataOutcomeStatus.Success ? MdmErpNotificationCommunicationResult.Success : MdmErpNotificationCommunicationResult.Failed;
                            var outcomeItem = buildOutcome(x, rawRequest, result, receivedRawContent);
                            sentItems.Add(outcomeItem);
                        }
                    });

                    if (sentItems.Count() != items.Count())
                        UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Something went wrong while sending notifications: only {sentItems.Count()} items matched with request.{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                }
                catch (Exception ex)
                {
                    var message = $"Exception while cast outcome: {ex.Message}";
                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Failure while sending notifications (reason: {message}):{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

                    string receivedRawContent = outcome.Outcome.TrySerializeAsJson(UnitOfWork.Context);

                    sentItems = new List<InternalErpNotificationCommunicationInfoV1>();

                    items.ForEach(x =>
                    {
                        string rawRequest = updateStateRagItems.Where(dataItem => dataItem.RequestID == x.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                        var outcomeItem = buildOutcome(x, rawRequest, MdmErpNotificationCommunicationResult.Success, receivedRawContent);
                        sentItems.Add(outcomeItem);
                    });
                }
            }
            else
            {
                var message = $"Received HttStatusCode.{outcome?.Response?.StatusCode} from MDMM";
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending notifications (reason: {message}):{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

                string receivedRawContent = outcome.Outcome?.TrySerializeAsJson(UnitOfWork.Context);
                string details = receivedRawContent.IfNullOrEmpty(() => message);

                sentItems = new List<InternalErpNotificationCommunicationInfoV1>();

                if (outcome.HasResponse && (outcome.Response.StatusCode == System.Net.HttpStatusCode.BadRequest || outcome.Response.StatusCode == System.Net.HttpStatusCode.InternalServerError))
                {
                    items.ForEach(x =>
                    {
                        string rawRequest = updateStateRagItems.Where(dataItem => dataItem.RequestID == x.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                        var outcomeItem = buildOutcome(x, rawRequest, MdmErpNotificationCommunicationResult.Failed, details);
                        sentItems.Add(outcomeItem);
                    });
                }
                else
                {
                    items.ForEach(x =>
                    {
                        string rawRequest = updateStateRagItems.Where(dataItem => dataItem.RequestID == x.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                        var outcomeItem = buildOutcome(x, rawRequest, MdmErpNotificationCommunicationResult.AskForRetry, message);
                        sentItems.Add(outcomeItem);
                    });
                }
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Sending"));

            return sentItems;
        }
    }
}