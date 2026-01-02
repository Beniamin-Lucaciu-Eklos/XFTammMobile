using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public async Task WorkForceOrdersWorkFlowManagerAsync(int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WorkForceOrdersWorkFlowManager(: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            CleanupMarkedWorkForceOrderItems(cancellationToken);

            await ProcessInProgressWorkForceOrdersAsync(maxItemsPerIteration, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Task ProcessInProgressWorkForceOrdersAsync(int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            Func<InternalWorkForceOrderV1, string, string> GetCompleteLogMessage = (iwfo, message) =>
            {
                var iwfoDetails = iwfo != null ? $"( { iwfo.CleanId} )" : "";
                return $"ProcessInProgressWorkForceOrders:{iwfoDetails} Message: {message}";
            };

            Func<string, string> GetLogMessage = (message) =>
            {
                return GetCompleteLogMessage(null, message);
            };

            Func<int, CancellationToken, Task<MarkedData<InternalWorkForceOrderV1>>> getDataToBeProcessed = (maxItems, ct) =>
            {
                var searchSettings = new TrnSearchSettingsV1() { MaxItems = maxItems };
                var status = new TrnEnumArrayFilter<MdmWorkForceOrderStatus>(MdmWorkForceOrderStatus.OutcomeReceived, MdmWorkForceOrderStatus.WaitingForLinkedOrderOutcome, MdmWorkForceOrderStatus.HesCommandToBeSent, MdmWorkForceOrderStatus.HesCommandSent);

                var markedWorkForceOrders = MarkWorkForceOrders(status, searchSettings);
                return Task.FromResult(markedWorkForceOrders);
            };

            Func<InternalWorkForceOrderV1, CancellationToken, Task> onProcessItem = (iwfo, ct) =>
            {
                ApplyStandardProcessingStrategyForInProgressWorkForceOrder(iwfo, GetCompleteLogMessage);
                return Task.CompletedTask;
            };

            Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
            {
                UnitOfWork.Logger.WriteDebug(GetLogMessage("No work force orders in progress found! Exiting..."));
                return Task.CompletedTask;
            };

            Func<List<string>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
            {
                UnmarkWorkForceOrders(markers, GetLogMessage);
                return Task.CompletedTask;
            };

            return ApplyCompletedProcessingStrategyAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessItem, onFinishWithoutDataToBeProcessed, onFinishProcessing, cancellationToken);
        }

        private bool CanAccessImmediatelyHesCommandToBeSentStatusInsteadOfWaiting(InternalWorkForceOrderV1 iwfo)
        {
            bool canAccess = true;

            if (!iwfo.LinkedExternalId.IsNullOrEmpty())
            {
                var linkedWfo = _repoWorkForceOrders.Search(new WorkForceOrderV1Filters { CompanyId = new TrnStringArrayFilter(iwfo.Company.Id), ExternalId = new TrnStringFilter(iwfo.LinkedExternalId) }, new TrnSearchSettingsV1() { MaxItems = 1 }).FirstOrDefault();
                canAccess = linkedWfo == null || (linkedWfo.HesCommunicationResult.HasValue || (linkedWfo.Status == MdmWorkForceOrderStatus.Canceled || linkedWfo.Status == MdmWorkForceOrderStatus.Completed || linkedWfo.Status == MdmWorkForceOrderStatus.Failed));
            }

            return canAccess;
        }

        private InternalCommandV1 BuilHesCommand(InternalWorkForceOrderV1 iwfo, TammMobileActivityOutcomeV1 tammMobileOutcome, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            InternalCommandV1 hesCommandToCreate = null;

            if (IsInstallationActivity(iwfo))
            {
                hesCommandToCreate = InternalCommandV1.Create(MdmCommandSource.WorkForceOrder, iwfo.Id, MdmCommandCode.AddDeviceToHes, null, null, false);
                var commandContent = TryBuildAddDeviceToHesCommandContent(iwfo, tammMobileOutcome, iwfo.DeviceSerialNumber, iwfo.WorkForceOutcomeDate, defaultWoSettings);
                FillWithCommandContentOrFailedInfo(hesCommandToCreate, commandContent);
            }
            else
            {
                hesCommandToCreate = InternalCommandV1.Create(MdmCommandSource.WorkForceOrder, iwfo.Id, MdmCommandCode.RemoveDeviceFromHes, null, null, false);
                var commandContent = TryBuildRemoveDeviceFromHesCommandContent(tammMobileOutcome, iwfo.DeviceSerialNumber, iwfo.WorkForceOutcomeDate, defaultWoSettings);
                FillWithCommandContentOrFailedInfo(hesCommandToCreate, commandContent);
            }

            return hesCommandToCreate;
        }

        private (string Code, TammMobileActivityOutcomeV1 Outcome) ExtractTammMobileActivityInfo(InternalWorkForceOrderV1 iwfo)
        {
            string activityCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(iwfo.Service, iwfo.Code, iwfo.ExternalContent.Request.Content, UnitOfWork.Context);
            var tammMobileOutcome = iwfo.ExternalContent.Finalize.GetTammMobileActivityOutcomeOrDefault(activityCode, UnitOfWork.Context);

            return (activityCode, tammMobileOutcome);
        }

        private (bool UpdateStatus, InternalCommandV1 HesCommandToCreate) ApplyStrategyForWorkForceOrderInOutcomeReceivedStatus(InternalWorkForceOrderV1 iwfo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            InternalCommandV1 hesCommandToCreate = null;
            MdmWorkForceOrderStatus nextStatus = iwfo.Status;

            var tammMobileActivityInfo = ExtractTammMobileActivityInfo(iwfo);
            string tammMobileActivityCode = tammMobileActivityInfo.Code;
            var tammMobileOutcome = tammMobileActivityInfo.Outcome;

            if (tammMobileOutcome != null)
            {
                if (IsInstallationActivity(iwfo))
                {
                    iwfo.DeviceSerialNumber = GetInstalledDeviceSerialNumber(tammMobileOutcome);
                }

                iwfo.WorkForceExecutionDate = tammMobileOutcome.ExecutionTimestamp;
                MdmWorkForceOrderPhaseResult? workForcePhaseResult = null;

                switch (tammMobileOutcome.Result)
                {
                    case (int)TammMobileActivityResult.Failed:
                        workForcePhaseResult = MdmWorkForceOrderPhaseResult.Failed;
                        break;

                    case (int)TammMobileActivityResult.Success:
                    case (int)TammMobileActivityResult.PartialSuccess:
                        workForcePhaseResult = MdmWorkForceOrderPhaseResult.Completed;
                        break;
                }

                iwfo.SetWorkForceResult(workForcePhaseResult);

                if (workForcePhaseResult == null)
                {
                    nextStatus = MdmWorkForceOrderStatus.Canceled;

                    iwfo.FailureInfo = new WorkOrderFailureInfoV1
                    {
                        Code = MdmWorkOrderErrorCode.Canceled,
                    };

                    iwfo.WorkForceFailureInfo = new WorkOrderFailureInfoV1
                    {
                        Code = MdmWorkOrderErrorCode.Canceled,
                        Message = $"Activity not performed. Tamm Mobile result is {tammMobileOutcome.Result}",
                    };
                }
                else
                {
                    if (workForcePhaseResult.Value == MdmWorkForceOrderPhaseResult.Completed)
                    {
                        nextStatus = MdmWorkForceOrderStatus.Completed;

                        if (HasHesCommunication(iwfo))
                        {
                            var defaultPlugin = UnitOfWork.Masterfiles.LoadDefaultCompanyHesPlugin(iwfo.Company.Id);
                            if (defaultPlugin != null && defaultPlugin.Kind == MdmHesPluginKind.EnelTwoBeat)
                            {
                                nextStatus = CanAccessImmediatelyHesCommandToBeSentStatusInsteadOfWaiting(iwfo) ? MdmWorkForceOrderStatus.HesCommandToBeSent : MdmWorkForceOrderStatus.WaitingForLinkedOrderOutcome;

                                if (nextStatus == MdmWorkForceOrderStatus.HesCommandToBeSent)
                                {
                                    hesCommandToCreate = BuilHesCommand(iwfo, tammMobileOutcome, defaultWoSettings);
                                }
                            }
                        }
                    }
                    else
                    {
                        nextStatus = MdmWorkForceOrderStatus.Failed;

                        var failureInfo = new WorkOrderFailureInfoV1
                        {
                            Code = MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed,
                        };

                        iwfo.FailureInfo = iwfo.WorkForceFailureInfo = failureInfo;
                    }
                }
            }
            else
            {
                nextStatus = MdmWorkForceOrderStatus.Failed;
                iwfo.WorkForceResult = MdmWorkForceOrderPhaseResult.Failed;

                iwfo.FailureInfo = new WorkOrderFailureInfoV1
                {
                    Code = MdmWorkOrderErrorCode.NoDataRetrieved,
                    Message = "Absent or malformed Tamm Mobile outcome",
                };

                iwfo.WorkForceFailureInfo = new WorkOrderFailureInfoV1
                {
                    Code = MdmWorkOrderErrorCode.NoDataRetrieved,
                    Message = $"Activity code {tammMobileActivityCode} not found",
                };
            }

            if (nextStatus == MdmWorkForceOrderStatus.Canceled || nextStatus == MdmWorkForceOrderStatus.Completed || nextStatus == MdmWorkForceOrderStatus.Failed)
                iwfo.SetFinalStatus(nextStatus);
            else
                iwfo.SetStatus(nextStatus);

            return (true, hesCommandToCreate);
        }

        private (bool UpdateStatus, InternalCommandV1 HesCommandToCreate) ApplyStrategyForWorkForceOrderInWaitingForLinkedOrderOutcomeStatus(InternalWorkForceOrderV1 iwfo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            InternalCommandV1 hesCommandToCreate = null;
            bool createHesCommand = CanAccessImmediatelyHesCommandToBeSentStatusInsteadOfWaiting(iwfo);

            if (createHesCommand)
            {
                var tammMobileActivityInfo = ExtractTammMobileActivityInfo(iwfo);
                hesCommandToCreate = BuilHesCommand(iwfo, tammMobileActivityInfo.Outcome, defaultWoSettings);

                iwfo.SetStatus(MdmWorkForceOrderStatus.HesCommandToBeSent);
            }

            return (createHesCommand, hesCommandToCreate);
        }

        private bool ApplyStrategyForWorkForceOrderInHesCommandToBeSentOrHesCommandSentStatus(InternalWorkForceOrderV1 iwfo)
        {
            bool updateStatus = false;

            Action<InternalWorkForceOrderV1, InternalCommandV1> setFinalStatusInfoByHesCommand = (workForceOrder, hesCommand) =>
            {
                switch (hesCommand.Status)
                {
                    case MdmCommandStatus.Completed:
                        {
                            workForceOrder.SetHesCommunicationResult(MdmWorkForceOrderPhaseResult.Completed, hesCommand.RequestSentDate, hesCommand.OutcomeDate);
                            workForceOrder.SetFinalStatus(MdmWorkForceOrderStatus.Completed);
                        }
                        break;

                    case MdmCommandStatus.Canceled:
                        {
                            workForceOrder.SetHesCommunicationResult(MdmWorkForceOrderPhaseResult.Failed, hesCommand.RequestSentDate, hesCommand.OutcomeDate);
                            workForceOrder.SetFinalStatus(MdmWorkForceOrderStatus.Failed);
                        }
                        break;

                    case MdmCommandStatus.Failed:
                        {
                            workForceOrder.SetHesCommunicationResult(MdmWorkForceOrderPhaseResult.Failed, hesCommand.RequestSentDate, hesCommand.OutcomeDate);
                            workForceOrder.SetFinalStatus(MdmWorkForceOrderStatus.Failed);
                        }
                        break;
                }

            };

            var iwfoCommands = _repoCommands.SearchForWorkForceOrder(iwfo.Id, new TrnSearchSettingsV1());
            if (iwfoCommands != null && iwfoCommands.Count > 0)
            {
                var hesCommand = iwfoCommands.First();

                switch (hesCommand.Status)
                {
                    case MdmCommandStatus.Pending:
                        {
                            if (iwfo.Status != MdmWorkForceOrderStatus.HesCommandSent)
                            {
                                iwfo.SetStatus(MdmWorkForceOrderStatus.HesCommandSent);
                                iwfo.HesCommunicationRequestDate = hesCommand.RequestSentDate;

                                updateStatus = true;
                            }
                        }
                        break;

                    case MdmCommandStatus.Received:
                        {
                            var outcomeInfo = GetCommandOutcomeInfo(hesCommand, false);

                            hesCommand.Status = outcomeInfo.Status;
                            hesCommand.ExecutionDate = outcomeInfo.ExecutionDate;
                            hesCommand.FailureInfo = outcomeInfo.FailureInfo;

                            var processedCommandInfo = new InternalProcessedCommandInfoV1()
                            {
                                Id = hesCommand.Id,
                                ExecutionDate = outcomeInfo.ExecutionDate,
                                FailureInfo = outcomeInfo.FailureInfo,
                                Status = outcomeInfo.Status,
                            };

                            _repoCommands.UpdateForProcessedCommandIfAllowed(processedCommandInfo);

                            setFinalStatusInfoByHesCommand(iwfo, hesCommand);

                            updateStatus = true;
                        }
                        break;

                    case MdmCommandStatus.Completed:
                    case MdmCommandStatus.Canceled:
                    case MdmCommandStatus.Failed:
                        {
                            setFinalStatusInfoByHesCommand(iwfo, hesCommand);

                            updateStatus = true;
                        }
                        break;
                }
            }

            return updateStatus;
        }

        private bool IsInstallationActivity(InternalWorkForceOrderV1 wfo)
        {
            return wfo.Code == MdmWorkOrderCode.Installation || wfo.Code == MdmWorkOrderCode.EmergencyInstallation || wfo.Code == MdmWorkOrderCode.EmergencySubstitution;
        }

        private bool HasHesCommunication(InternalWorkForceOrderV1 wfo)
        {
            return wfo.Service == MdmServiceKind.Electric && (IsInstallationActivity(wfo) || wfo.Code == MdmWorkOrderCode.Removal);
        }

        private void ApplyStandardProcessingStrategyForInProgressWorkForceOrder(InternalWorkForceOrderV1 iwfo, Func<InternalWorkForceOrderV1, string, string> getCompleteLogMessage)
        {
            var defaultWoSettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(iwfo.Company.Id);

            bool updateStatus = false;
            InternalCommandV1 hesCommandToCreate = null;

            switch (iwfo.Status)
            {
                case MdmWorkForceOrderStatus.OutcomeReceived:
                    {
                        var processingOutcome = ApplyStrategyForWorkForceOrderInOutcomeReceivedStatus(iwfo, defaultWoSettings);
                        updateStatus = processingOutcome.UpdateStatus;
                        hesCommandToCreate = processingOutcome.HesCommandToCreate;
                    }
                    break;

                case MdmWorkForceOrderStatus.WaitingForLinkedOrderOutcome:
                    {
                        var processingOutcome = ApplyStrategyForWorkForceOrderInWaitingForLinkedOrderOutcomeStatus(iwfo, defaultWoSettings);
                        updateStatus = processingOutcome.UpdateStatus;
                        hesCommandToCreate = processingOutcome.HesCommandToCreate;
                    }
                    break;

                case MdmWorkForceOrderStatus.HesCommandToBeSent:
                case MdmWorkForceOrderStatus.HesCommandSent:
                    {
                        updateStatus = ApplyStrategyForWorkForceOrderInHesCommandToBeSentOrHesCommandSentStatus(iwfo);
                    }
                    break;
            }

            if (updateStatus)
            {
                if (hesCommandToCreate != null)
                {
                    UnitOfWork.Transactional(inTransaction =>
                    {
                        _repoCommands.Create(hesCommandToCreate, MdmCommandSource.WorkForceOrder);
                        _repoWorkForceOrders.Update(iwfo);
                    });
                }
                else
                {
                    _repoWorkForceOrders.Update(iwfo);
                }
            }
        }


        private MarkedData<InternalWorkForceOrderV1> MarkWorkForceOrders(TrnEnumArrayFilter<MdmWorkForceOrderStatus> status, TrnSearchSettingsV1 settings)
        {
            string processingMarker = GetNewProcessingMarker();

            var markedWorkForceOrders = new MarkedData<InternalWorkForceOrderV1>() { Marker = processingMarker };
            markedWorkForceOrders.Items = _repoWorkForceOrders.Mark(processingMarker, status, settings);
            UnitOfWork.Logger.WriteDebug($"Marked for processing with tag \"{processingMarker}\" {markedWorkForceOrders.Items?.Count()} work force items");

            return markedWorkForceOrders;
        }

        /// <summary>
        /// Removes tag for "locked" Work force orders and Generic commands. It is consider "locked" with tag older than 2 hours.
        /// </summary>
        private void CleanupMarkedWorkForceOrderItems(CancellationToken cancellationToken)
        {
            CleanupMarkedWorkForceOrders(cancellationToken);
            CleanupMarkedGenericCommands(cancellationToken);
        }

        private void CleanupMarkedWorkForceOrders(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string cleanupTag = GetCleanupProcessingMarker();

            cancellationToken.ThrowIfCancellationRequested();

            int cleanedUpWorkOrders = _repoWorkForceOrders.UnmarkForCleanup(cleanupTag);
            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpWorkOrders} Work Force Orders");
        }

        private void CleanupMarkedGenericCommands(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string cleanupTag = GetCleanupProcessingMarker();

            cancellationToken.ThrowIfCancellationRequested();

            int cleanedUpCommands = _repoCommands.UnmarkGenericCommandsForCleanup(cleanupTag);

            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpCommands} Generic Commands");
        }

        private void UnmarkGenericCommands(List<string> tags, Func<string, string> logMessage)
        {
            int unmarkedCommands = _repoCommands.UnmarkGenericCommands(tags.ToList());
            UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedCommands} Generic Commands"));
        }

        private void UnmarkWorkForceOrders(List<string> tags, Func<string, string> logMessage)
        {
            int unmarkedWorkOrders = _repoWorkForceOrders.Unmark(tags);
            UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedWorkOrders} Work Force Orders"));
        }

        public void AppendMassiveOperationPreProcessData(InternalSwMassiveOperationInfoV1 massiveOperation, List<InternalSwMassiveOperationInfoImportItemV1> items, SwMassiveOperationsPreProcessData preProcessData)
        {
            try
            {
                const string OperatorsByMailKey = "OperatorsByMail";

                Dictionary<string, Lazy<string>> operatorsByMail;

                operatorsByMail = preProcessData.TryGetValue<Dictionary<string, Lazy<string>>>(OperatorsByMailKey);

                if (operatorsByMail == null)
                {
                    operatorsByMail = new Dictionary<string, Lazy<string>>();
                    preProcessData.Add(OperatorsByMailKey, operatorsByMail);
                }

                List<string> newEmail = items.Select(g => g.File[(int)MdmWorkForceOrderImportDataFileProperty.WorkForceOperatorEmail].Value).Where(g => !operatorsByMail.ContainsKey(g)).Distinct().ToList();

                for (int i = 0; i < newEmail.Count; i++)

                {
                    string operationEmail = newEmail[i];

                    operatorsByMail.Add(newEmail[i], new Lazy<string>(() =>
                    {
                        try
                        {
                            List<UserV1> users = UnitOfWork.Framework.SearchUsers(false, new UserV1Filters { Email = new TrnStringFilter(operationEmail) }, null);
                            var massiveOperationOpe = users[0].Operators.Where(a => a.Company.Id == massiveOperation.CompanyId).FirstOrDefault();
                            return massiveOperationOpe.Id;
                        }
                        catch (Exception)
                        {
                            //throw new TrnNotFoundException(UnitOfWork.Resources, null, null, $"Work Force Operator not found for Email {operationEmail} ", null);
                            throw new Exception($"Work Force Operator not found for Email {operationEmail} ");

                        }

                    }));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteDebug(ex);
                //throw new TrnNotFoundException(UnitOfWork.Resources, null, null, "Work Force Operator Email header not found or email does not exist", null);
                throw new Exception($"Work Force Operator Email header not found or email does not exist ");
            }
        }

        public InternalSwMassiveOperationInfoImportItemV1 ElaborateMassiveOperation(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            ValidateDataRow(massiveOperation, massiveOperationItem);
            const string OperatorsByMailKey = "OperatorsByMail";

            var operatorsByMail = preProcessData.TryGetValue<Dictionary<string, Lazy<string>>>(OperatorsByMailKey);
            string WorkForceOperatorId = operatorsByMail[massiveOperationItem.File[(int)MdmWorkForceOrderImportDataFileProperty.WorkForceOperatorEmail].Value].Value;

            var workorders = ImportMassiveWorkForceOrderMapper.ImportMassiveWorkForceOrderV1(massiveOperation, massiveOperationItem.File, WorkForceOperatorId, UnitOfWork.Context);

            TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>> workordersOutcome = EnqueueForDataSetWorkForceOrderWebApi(workorders, massiveOperation.OperatorId, new TrnDataItemOutcomeSettings() { });
            MdmMassiveOperationImportDataFileStatusKind outcomeMassiveItem = MdmMassiveOperationImportDataFileStatusKind.Completed;

            string message = null;

            if (workordersOutcome.Info.Status != TrnDataOutcomeStatus.Success)
            {
                outcomeMassiveItem = MdmMassiveOperationImportDataFileStatusKind.Error;

                foreach (var item in workordersOutcome.Data)
                {
                    if (item.Status != TrnDataOutcomeStatus.Success)
                    {
                        message = item.Error.ErrorMessage;
                    }
                }

            }
            massiveOperationItem.ErrorMessage = message;
            massiveOperationItem.Status = outcomeMassiveItem;
            return massiveOperationItem;
        }
    }
}
