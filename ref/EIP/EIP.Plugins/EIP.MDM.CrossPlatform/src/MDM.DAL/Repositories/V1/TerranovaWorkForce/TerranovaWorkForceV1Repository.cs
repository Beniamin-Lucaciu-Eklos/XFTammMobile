using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce
{
    public class TerranovaWorkForceV1Repository : MdmV1Repository<IMdmUnitOfWork>, ITerranovaWorkForceV1Repository
    {
        private readonly ITerranovaWorkForceV1WebApiClient _webApiClient;

        public TerranovaWorkForceV1Repository(ITerranovaWorkForceV1WebApiClient webApiClient)
        {
            _webApiClient = webApiClient;
        }

        public async Task<InternalErpRequestNotificationOutcomeV1> SendStandAloneCommandNotificationAsync(string pluginUrl,
                                                                                                            string eipMode,
                                                                                                            string token,
                                                                                                            InternalStandAloneCommandExtendedV1 iscmdEx,
                                                                                                            CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"Notify Stand alone command to MDMW: Id({ iscmdEx.CleanId }) RequestId ({iscmdEx.RequestId}) ExternalRef ({iscmdEx.ExternalId}) Message: {message}";
            };

            var iscmdNotificationOutcome = new InternalErpRequestNotificationOutcomeV1();

            if (pluginUrl.IsNullOrEmpty() || eipMode.IsNullOrEmpty() || token.IsNullOrEmpty())
            {
                string message = MdmRepositoryV1Helper.BuildMissingPluginParametersMessage(pluginUrl, eipMode, token);

                iscmdNotificationOutcome.Result = MdmErpRequestNotificationResult.UnableToExecute;
                iscmdNotificationOutcome.FailureInfo = new FailureInfoV1()
                {
                    Code = MdmErpCommunicationErrorCode.CommunicationError,
                    Message = message
                };

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage(message));

                return iscmdNotificationOutcome;
            }

            var standAloneReponse = TerranovaWorkForceV1MappingHelper.MapStandAloneResponse(iscmdEx, UnitOfWork.Context);

            string rawRequestForLog = standAloneReponse.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger);
            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"START Sending to plugin URL {pluginUrl} Json:{Environment.NewLine}{rawRequestForLog}"));

            TrnHttpClientOutcome<int> outcome = await _webApiClient.ExecutePostToStandAloneCommandRouteAsync(pluginUrl, eipMode, token, standAloneReponse, cancellationToken)
                                                                .ConfigureAwait(false);
            iscmdNotificationOutcome.SentDate = DateTime.Now;
            iscmdNotificationOutcome.SentRawContent = standAloneReponse.TrySerializeAsJson(UnitOfWork.Context);

            if (outcome.HasResponse && outcome.Response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    iscmdNotificationOutcome.ReceivedRawContent = outcome.Outcome.TrySerializeAsJson(UnitOfWork.Context);

                    var res = outcome.Outcome as TrnDataOutcome<int>;
                    int response = res.Data;

                    if (response == 1)
                    {
                        iscmdNotificationOutcome.Result = MdmErpRequestNotificationResult.Success;

                        UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Successfully sent"));
                    }
                    else
                    {
                        var message = $"Received HttStatusCode.OK but Outcome {response} from MDMW";

                        iscmdNotificationOutcome.Result = MdmErpRequestNotificationResult.Failed;
                        iscmdNotificationOutcome.FailureInfo = new FailureInfoV1()
                        {
                            Code = MdmErpCommunicationErrorCode.CommunicationError,
                            Message = $"Received HttStatusCode {outcome.Response.StatusCode} but Outcome {response}"
                        };

                        UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending command (reason: {iscmdNotificationOutcome.FailureInfo.Message}):{Environment.NewLine}{rawRequestForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                    }
                }
                catch (Exception ex)
                {
                    iscmdNotificationOutcome.ReceivedRawContent = outcome.Outcome.TrySerializeAsJson(UnitOfWork.Context);

                    var message = $"Exception while cast outcome: {ex.Message}";

                    iscmdNotificationOutcome.Result = MdmErpRequestNotificationResult.Failed;
                    iscmdNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                    {
                        Code = MdmErpCommunicationErrorCode.WrongFormat,
                        Message = message
                    };

                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Failure while sending command (reason: {message}):{Environment.NewLine}{rawRequestForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                }
            }
            else if (outcome.HasResponse && (outcome.Response.StatusCode == System.Net.HttpStatusCode.BadRequest || outcome.Response.StatusCode == System.Net.HttpStatusCode.InternalServerError))
            {
                var message = $"Received HttStatusCode.{outcome.Response.StatusCode} from MDMW";
                var iError = new InternalErpNotificationErrorV1
                {
                    HttpStatusCode = outcome.Response.StatusCode,
                    ErrorOutcome = outcome.ErrorOutcome,
                };

                iscmdNotificationOutcome.ReceivedRawContent = iError.TrySerializeAsJson(UnitOfWork.Context);
                iscmdNotificationOutcome.Result = MdmErpRequestNotificationResult.Failed;
                iscmdNotificationOutcome.FailureInfo = new FailureInfoV1()
                {
                    Code = MdmErpCommunicationErrorCode.CommunicationError,
                    Message = message
                };

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending command (reason: {iscmdNotificationOutcome.FailureInfo.Message}):{Environment.NewLine}{rawRequestForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
            }
            else
            {
                iscmdNotificationOutcome.ReceivedRawContent = outcome.Outcome.TrySerializeAsJson(UnitOfWork.Context);

                var message = $"Exception while sending command: {outcome.ErrorOutcome?.Data?.ErrorMessage}";

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending command (reason: {message}):{Environment.NewLine}{rawRequestForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

                iscmdNotificationOutcome.Result = MdmErpRequestNotificationResult.AttemptFailed;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Sending"));

            return iscmdNotificationOutcome;
        }

        public async Task<List<InternalErpNotificationCommunicationInfoV1>> SendCommissioningInfoAsync(string pluginUrl, string eipMode, string token, List<InternalDeviceRawDataToExportV1> items, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"Send commissioning data notifications to MDMW (block of {items?.Count() ?? 0} elements): {message}";
            };

            Func<InternalDeviceRawDataToExportV1, string, MdmErpNotificationCommunicationResult, string, InternalErpNotificationCommunicationInfoV1> buildOutcome = (deviceDataToExport, request, result, details) =>
            {
                var communicationInfo = new InternalErpNotificationCommunicationInfoV1()
                {
                    CommunicationOutcome = new InternalErpNotificationCommunicationOutcomeV1()
                    {
                        Id = deviceDataToExport.Id,
                        Result = result,
                        Details = details
                    },
                    RequestSent = request
                };

                return communicationInfo;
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

                items.ForEach(item =>
                {
                    var outcomeItem = buildOutcome(item, string.Empty, MdmErpNotificationCommunicationResult.AskForRetry, message);
                    sentItems.Add(outcomeItem);
                });

                return sentItems;
            }

            var additionalDataArgsItems = TerranovaWorkForceV1MappingHelper.MapCommissioningNotifications(items, UnitOfWork.Context);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"START Sending to plugin URL {pluginUrl}"));

            var outcome = await _webApiClient.ExecutePostToCommissioningInfoRouteAsync(pluginUrl, eipMode, token, additionalDataArgsItems, cancellationToken).ConfigureAwait(false);

            if (outcome.HasResponse && outcome.Response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    var res = outcome.Outcome as TrnDataOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>;

                    sentItems = new List<InternalErpNotificationCommunicationInfoV1>();

                    items.ForEach(item =>
                    {
                        var dataItemOutcome = res.Data.Where(y => y.Id == item.Id).FirstOrDefault();
                        if (dataItemOutcome != null)
                        {
                            string rawRequest = additionalDataArgsItems.Where(sentItem => sentItem.RequestID == item.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                            string receivedRawContent = dataItemOutcome.TrySerializeAsJson(UnitOfWork.Context);
                            MdmErpNotificationCommunicationResult result = dataItemOutcome.Status == TrnDataOutcomeStatus.Success ? MdmErpNotificationCommunicationResult.Success : MdmErpNotificationCommunicationResult.Failed;
                            var outcomeItem = buildOutcome(item, rawRequest, result, receivedRawContent);
                            sentItems.Add(outcomeItem);
                        }
                    });

                    if (sentItems.Count() != items.Count())
                        UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Something went wrong while sending commissioning notifications: only {sentItems.Count()} items matched with request.{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                }
                catch (Exception ex)
                {
                    var message = $"Exception while casting outcome: {ex.Message}";
                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Failure while sending commissioning notifications (reason: {message}):{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

                    string receivedRawContent = outcome.Outcome.TrySerializeAsJson(UnitOfWork.Context);

                    sentItems = new List<InternalErpNotificationCommunicationInfoV1>();

                    items.ForEach(item =>
                    {
                        string rawRequest = additionalDataArgsItems.Where(dataItem => dataItem.RequestID == item.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                        var outcomeItem = buildOutcome(item, rawRequest, MdmErpNotificationCommunicationResult.Success, receivedRawContent);
                        sentItems.Add(outcomeItem);
                    });
                }
            }
            else
            {
                var message = $"Received HttpStatusCode.{outcome?.Response?.StatusCode} from MDMW";
                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending commissioning notifications (reason: {message}):{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

                string receivedRawContent = outcome.Outcome?.TrySerializeAsJson(UnitOfWork.Context);
                string details = receivedRawContent.IfNullOrEmpty(() => message);

                sentItems = new List<InternalErpNotificationCommunicationInfoV1>();

                if (outcome.HasResponse && (outcome.Response.StatusCode == System.Net.HttpStatusCode.BadRequest || outcome.Response.StatusCode == System.Net.HttpStatusCode.InternalServerError))
                {
                    items.ForEach(item =>
                    {
                        string rawRequest = additionalDataArgsItems.Where(sentItem => sentItem.RequestID == item.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                        var outcomeItem = buildOutcome(item, rawRequest, MdmErpNotificationCommunicationResult.Failed, details);
                        sentItems.Add(outcomeItem);
                    });
                }
                else
                {
                    items.ForEach(item =>
                    {
                        string rawRequest = additionalDataArgsItems.Where(sentItem => sentItem.RequestID == item.Id).FirstOrDefault().TrySerializeAsJson(UnitOfWork.Context) ?? string.Empty;

                        var outcomeItem = buildOutcome(item, rawRequest, MdmErpNotificationCommunicationResult.AskForRetry, message);
                        sentItems.Add(outcomeItem);
                    });
                }
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Sending"));

            return sentItems;
        }
    }
}