using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.WebApi.Controllers;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public async Task NotifyOutcomeToTerranovaWorkForceAsync(string token, IEnumerable<InternalWorkOrderV1> workOrders, CancellationToken cancellationToken)
        {
            var companyIdModesMapping = new ConcurrentDictionary<string, string>();
            try
            {
                UnitOfWork.Framework.LoadCompanyModes(companyIdModesMapping);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error while loading company modes for TerranovaWorkForce notifications: {ex.Message}");
            }

            foreach (var workOrder in workOrders)
            {
                try
                {
                    var workOrderOutcome = await SendToTerranovaWorkForceAsync(workOrder, token, companyIdModesMapping, cancellationToken).ConfigureAwait(false);

                    UpdateWorkOrderIfNeeded(workOrder, workOrderOutcome);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Id({workOrder.CleanId}) ErpCode ({workOrder.ErpCode}) RequestId ({workOrder.RequestId}) => Error: {ex.Message}");
                }
            }
        }

        public ExecutedCmdV2 BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(InternalWorkOrderV1 iwo)
        {
            var readings = new List<InternalReadingRawDataV1>();
            var workForceOutcome = new WorkForceCommandOutcomeContentV1();
            DateTime? commandExecutionDate = null;
            FailureInfoV1 commandFailureInfo = null;
            string commandRequestId = null;

            bool isCmoForBillingReadings = IsCustomerManagementOrderForBillingReadings(iwo);

            List<InternalCommandV1> commands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, null, new TrnSearchSettingsV1(), true, true);

            if (commands != null && commands.Count > 0)
            {
                var command = commands.First();

                if(commands.Count > 1)
                {
                    try
                    {
                        command = GetPrimaryCommand(iwo, commands);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Id({iwo.CleanId}) Unable to compute Primary command code: {ex.Message}. Using first commands as primary command.");
                    }
                }
                commandExecutionDate = command.ExecutionDate;
                commandRequestId = command.HesTicket?.ToString();                

                readings = GetCommandOutcomeReadings(command, isCmoForBillingReadings);

                if (iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce)
                    workForceOutcome = GetWorkForceCommandOutcomeContent(command);

                if (command.Status == MdmCommandStatus.Failed || command.Status == MdmCommandStatus.Canceled)
                    commandFailureInfo = command.FailureInfo;
            }

            var executedCmdItem = TerranovaWorkForceV1MappingHelper.MapWorkOrderForExecutedCmdV2(iwo, commandRequestId, commandExecutionDate, commandFailureInfo, readings, workForceOutcome, isCmoForBillingReadings, UnitOfWork.Context);
            return executedCmdItem;
        }

        private Task<InternalWorkOrderNotificationOutcome> SendToTerranovaWorkForceAsync(InternalWorkOrderV1 iwo, string token, ConcurrentDictionary<string, string> companyIdModesMapping, CancellationToken cancellationToken)
        {
            if (iwo.ErpCode == MdmErpCode.TerranovaWorkForce)
                return SendStandardWorkOrderFlowOutcomeToTerranovaWorkForceAsync(iwo, token, companyIdModesMapping, cancellationToken);
            else
                return SendHesUnplannedWorkOrderOutcomeToTerranovaWorkForceAsync(iwo, token, cancellationToken);
        }

        private async Task<InternalWorkOrderNotificationOutcome> SendStandardWorkOrderFlowOutcomeToTerranovaWorkForceAsync(InternalWorkOrderV1 iwo, string token, ConcurrentDictionary<string, string> companyIdModesMapping, CancellationToken cancellationToken)
        {
            var iwoNotificationOutcome = new InternalWorkOrderNotificationOutcome();

            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SendStandardWorkOrderFlowOutcomeToTerranovaWorkForceAsync: Id({iwo.CleanId}) RequestId ({iwo.RequestId}) ExternalRef ({iwo.ExternalId})  {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Sending"));

            var dtoTerranovaWorkforce = BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(iwo);            

            if (dtoTerranovaWorkforce == null || dtoTerranovaWorkforce.RequestId.IsNullOrWhiteSpace())
            {
                iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.UnableToExecute;
                iwoNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmWorkOrderErrorCode.NotificationFailed,
                    Message = $"RequestId {iwo.RequestId} not found!"
                };

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"{iwo.FailureInfo.Message}"));

                return iwoNotificationOutcome;
            }

            string companyId = iwo.Company.Id;
            string erpCode = MdmErpCode.TerranovaWorkForce;

            var pluginParameters = LoadCommunicationParameters(companyId, erpCode);

            if (!pluginParameters.IsValid())
            {
                iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.UnableToExecute;
                iwoNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmWorkOrderErrorCode.NotificationFailed,
                    Message = $"Could not find API Url for Company Id {iwo.Company.Id}"
                };

                var message = $"Could not retrieve plugin settings for CompanyId: {companyId}, ErpCode: {erpCode}" +
                                                $"{Environment.NewLine}{pluginParameters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}";

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"{message}"));

                return iwoNotificationOutcome;
            }

            string urlW = $"api/MDMW/v1/Finalization/Finalize";

            string dtoTerranovaWorkforceSerializedForLog = dtoTerranovaWorkforce.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Sending to {pluginParameters.ApiUrl}{urlW} the Json:{Environment.NewLine}{dtoTerranovaWorkforceSerializedForLog}"));

            using (var client = new TrnJsonHttpClient(new Uri(pluginParameters.ApiUrl)))
            {
                client.DefaultRequestHeaders.Add(ControllersHelper.EIPModeHeaderName, pluginParameters.EIPMode);
                client.DefaultRequestHeaders.Add(ControllersHelper.TokenHeaderName, token);

                iwoNotificationOutcome.SentDate = DateTime.Now;
                iwoNotificationOutcome.SentRawContent = dtoTerranovaWorkforce.TrySerializeAsJson(UnitOfWork.Context);

                var outcome = await client.PerformPostAsync<ExecutedCmdV2, int>(urlW, dtoTerranovaWorkforce, cancellationToken)
                                    .ConfigureAwait(false);

                TryUpdateMetricsForSentItem(iwo.Id, companyIdModesMapping, urlW);

                iwoNotificationOutcome.OutcomeDate = DateTime.Now;
                iwoNotificationOutcome.OutcomeRawContent = outcome.Outcome.TrySerializeAsJson(UnitOfWork.Context);

                if (outcome.HasResponse && outcome.Response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    try
                    {
                        if (outcome.Outcome.Data == 1)
                        {
                            iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.Success;

                            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Successfully sent work order"));
                        }
                        else
                        {
                            var message = $"Received HttStatusCode.OK but Outcome {outcome.Outcome.Data} from TerranovaWorkForce";

                            iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.Failed;
                            iwoNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                            {
                                Code = MdmWorkOrderErrorCode.NotificationFailed,
                                Message = $"Received HttStatusCode {outcome.Response?.StatusCode} but Outcome {outcome.Outcome.Data}"
                            };

                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending work order (reason: {iwo.FailureInfo.Message}):{Environment.NewLine}{dtoTerranovaWorkforceSerializedForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                        }
                    }
                    catch (Exception ex)
                    {
                        iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.Failed;
                        iwoNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                        {
                            Code = MdmWorkOrderErrorCode.NotificationFailed,
                            Message = $"Exception while cast outcome: {ex.Message}"
                        };

                        var message = $"Exception while cast outcome from TerranovaWorkForce: {ex.Message}";

                        UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Failure while sending work order (reason: {message}):{Environment.NewLine}{dtoTerranovaWorkforceSerializedForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                    }
                }
                else
                {
                    var message = $"Exception while sending to TerranovaWorkForce: {outcome.ErrorOutcome.Data.ErrorMessage}";

                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending work order (reason: {message}):{Environment.NewLine}{dtoTerranovaWorkforceSerializedForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

                    iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.AttemptFailed;
                }

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Sending"));
            }

            return iwoNotificationOutcome;
        }

        public DWOContent BuildHesUnplannedWorkOrderOutcomeForTerranovaWorkForce(InternalWorkOrderV1 iwo)
        {
            var dwoContent = TerranovaWorkForceV1MappingHelper.MapWorkOrderForDWOContent(iwo, UnitOfWork.Context);
            return dwoContent;
        }

        private void TryUpdateMetricsForSentItem(string workOrderId, ConcurrentDictionary<string, string> companyIdModesMapping, string destinationUrl)
        {
            try
            {
                var companyInternalId = _repoWorkOrders.GetInternalCompanyIdOrDefault(workOrderId);
                string companyMode = string.Empty;

                if (companyIdModesMapping == null
                    || companyInternalId.IsNullOrEmpty()
                    || !companyIdModesMapping.TryGetValue(companyInternalId, out companyMode))
                {
                    companyMode = string.Empty;
                }

                UnitOfWork.Metrics.WorkOrders.MdmwCmoSentItems.Add
                (
                    1,
                    DateTimeOffset.Now,
                    UnitOfWork.Context.Settings.HostId,
                    companyInternalId,
                    companyMode
                );
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for sent items to {destinationUrl}");
            }
        }

        private async Task<InternalWorkOrderNotificationOutcome> SendHesUnplannedWorkOrderOutcomeToTerranovaWorkForceAsync(InternalWorkOrderV1 iwo, string token, CancellationToken cancellationToken)
        {
            var iwoNotificationOutcome = new InternalWorkOrderNotificationOutcome();

            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"SendHesUnplannedWorkOrderOutcomeToTerranovaWorkForceAsync: Id({iwo.CleanId}) RequestId ({iwo.RequestId}) ExternalRef ({iwo.ExternalId})  {message}";
            };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Sending"));

            DWOContent dtoTerranovaWorkforce = null;

            if (MdmWorkOrderCode.HesUnplannedWorkOrderCodes.Contains(iwo.Code))
            {
                dtoTerranovaWorkforce = BuildHesUnplannedWorkOrderOutcomeForTerranovaWorkForce(iwo);
            }
            else
            {
                return new InternalWorkOrderNotificationOutcome()
                {
                    Result = MdmWorkOrderNotificationResult.Failed,
                    WorkOrderResult = false,
                    FailureInfo = new WorkOrderFailureInfoV1()
                    {
                        Code = MdmWorkOrderErrorCode.NotificationFailed,
                        Message = "Work order not supported in unplanned order route",
                    }
                };
            }

            if (dtoTerranovaWorkforce == null || dtoTerranovaWorkforce.RequestId.IsNullOrWhiteSpace())
            {
                iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.UnableToExecute;
                iwoNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmWorkOrderErrorCode.NotificationFailed,
                    Message = $"RequestId {iwo.RequestId} not found!"
                };

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"{iwo.FailureInfo.Message}"));

                return iwoNotificationOutcome;
            }

            string companyId = iwo.Company.Id;
            string erpCode = MdmErpCode.TerranovaWorkForce;

            var pluginParameters = LoadCommunicationParameters(companyId, erpCode);

            if (!pluginParameters.IsValid())
            {
                iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.UnableToExecute;
                iwoNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmWorkOrderErrorCode.NotificationFailed,
                    Message = $"Could not find API Url for Company Id {iwo.Company.Id}"
                };

                var message = $"Could not retrieve plugin settings for CompanyId: {companyId}, ErpCode: {erpCode}" +
                                                $"{Environment.NewLine}{pluginParameters.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}";

                UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"{message}"));

                return iwoNotificationOutcome;
            }

            string urlW = $"mdmw/api/v1/Dwo";

            var dtoForTerranovaWorkForceRoute = new List<DWOContent> { dtoTerranovaWorkforce };
            string dtoTerranovaWorkForceRouteSerializedForLog = dtoForTerranovaWorkForceRoute.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Sending to {pluginParameters.ApiUrl}{urlW} the Json:{Environment.NewLine}{dtoTerranovaWorkForceRouteSerializedForLog}"));

            using (var client = new TrnJsonHttpClient(new Uri(pluginParameters.ApiUrl)))
            {
                client.DefaultRequestHeaders.Add(ControllersHelper.EIPModeHeaderName, pluginParameters.EIPMode);
                client.DefaultRequestHeaders.Add(ControllersHelper.TokenHeaderName, token);

                iwoNotificationOutcome.SentDate = DateTime.Now;
                iwoNotificationOutcome.SentRawContent = dtoForTerranovaWorkForceRoute.TrySerializeAsJson(UnitOfWork.Context);

                var outcome = await client.PerformPostAsync<IEnumerable<DWOContent>, int>(urlW, dtoForTerranovaWorkForceRoute, cancellationToken)
                                    .ConfigureAwait(false);

                iwoNotificationOutcome.OutcomeDate = DateTime.Now;
                iwoNotificationOutcome.OutcomeRawContent = outcome.Outcome.TrySerializeAsJson(UnitOfWork.Context);

                if (outcome.HasResponse && outcome.Response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    try
                    {
                        if (outcome.Outcome.Data == 1)
                        {
                            iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.Success;

                            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Successfully sent work order"));
                        }
                        else
                        {
                            var message = $"Received HttStatusCode.OK but Outcome.Data = {outcome.Outcome.Data} from TerranovaWorkForce";

                            iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.AttemptFailed;

                            UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending work order (reason: {iwo.FailureInfo.Message} - {message}):{Environment.NewLine}{dtoTerranovaWorkForceRouteSerializedForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                        }
                    }
                    catch (Exception ex)
                    {
                        iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.Failed;
                        iwoNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1()
                        {
                            Code = MdmWorkOrderErrorCode.NotificationFailed,
                            Message = $"Exception while cast outcome: {ex.Message}"
                        };

                        var message = $"Exception while cast outcome from TerranovaWorkForce: {ex.Message}";

                        UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage($"Failure while sending work order (reason: {message}):{Environment.NewLine}{dtoTerranovaWorkForceRouteSerializedForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));
                    }
                }
                else
                {
                    var message = $"Exception while sending to TerranovaWorkForce: {outcome.ErrorOutcome.Data.ErrorMessage}";

                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Failure while sending work order (reason: {message}):{Environment.NewLine}{dtoTerranovaWorkForceRouteSerializedForLog}{Environment.NewLine}Received outcome: {outcome.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}"));

                    iwoNotificationOutcome.Result = MdmWorkOrderNotificationResult.AttemptFailed;
                }

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Sending"));
            }

            return iwoNotificationOutcome;
        }

        private void UpdateWorkOrderIfNeeded(InternalWorkOrderV1 iwo, InternalWorkOrderNotificationOutcome iwoNotificationOutcome)
        {
            if (iwoNotificationOutcome.Result == MdmWorkOrderNotificationResult.Success || iwoNotificationOutcome.Result == MdmWorkOrderNotificationResult.Failed)
            {
                var dtNow = DateTime.Now;

                var workOrderLog = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.OutcomeSent, null, iwo.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, iwo.ErpCode, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);

                workOrderLog.EndDate = dtNow;

                if (iwoNotificationOutcome.Result == MdmWorkOrderNotificationResult.Success)
                {
                    iwo.SetCommunicationStatus(MdmWorkOrderMacroPhaseStatus.Completed);

                    workOrderLog.Outcome = true;
                }
                else
                {
                    iwo.SetCommunicationStatus(MdmWorkOrderMacroPhaseStatus.Failed);

                    workOrderLog.Outcome = false;
                    workOrderLog.FailureInfo = new WorkOrderFailureInfoV1()
                    {
                        Code = MdmWorkOrderErrorCode.NotificationFailed,
                        Message = iwoNotificationOutcome.FailureInfo?.Message,
                    };
                }

                if (iwo.Code == MdmWorkOrderCode.DataReading)
                {
                    var workOrderStatus = iwoNotificationOutcome.WorkOrderResult.HasValue && iwoNotificationOutcome.WorkOrderResult.Value
                                                ? MdmWorkOrderStatus.Completed
                                                : MdmWorkOrderStatus.Failed;

                    iwo.SetStatus(workOrderStatus);
                    iwo.EndDate = dtNow;
                }

                SafeCreateLogIfAllowed(workOrderLog, iwo);

                var notificationOutcome = new InternalSentWorkOrderNotificationOutcomeV1()
                {
                    Id = iwo.Id,
                    Result = iwoNotificationOutcome.Result == MdmWorkOrderNotificationResult.Success,
                    Status = iwo.Status,
                    CommunicationStatus = iwo.CommunicationStatus,
                    EndDate = iwo.EndDate ?? DateTime.Now,
                    FailureInfo = iwoNotificationOutcome.FailureInfo,
                    LastEditingDate = dtNow,
                    OutcomeDate = iwoNotificationOutcome.OutcomeDate ?? dtNow,
                    OutcomeRawContent = iwoNotificationOutcome.OutcomeRawContent,
                    SentDate = iwoNotificationOutcome.SentDate ?? dtNow,
                    SentRawContent = iwoNotificationOutcome.SentRawContent,
                };

                _repoWorkOrders.UpdateForNotificationOutcome(notificationOutcome);
            }
        }
    }
}
