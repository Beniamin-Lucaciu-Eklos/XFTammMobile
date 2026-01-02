using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private InternalWorkOrderV1 CancelWorkOrderOrThrow(InternalWorkOrderV1 iwo, WorkOrderUpdateStatusActionContentV1 content)
        {
            try
            {
                if (iwo.IsFinalStatus)
                    throw new TrnInvalidOperationException($"Cancellation not allowed for work order in final status");

                if (iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote)
                    return CancelRemoteWorkOrderOrThrow(iwo, content);
                else
                    return CancelWorkForceOrderOrThrow(iwo, content);
            }
            catch (Exception ex)
            {
                _ = ex;

                var logFailureInfo = new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.CancellationFailed };
                string operatorDescription = GetOperatorDescriptionForWorkOrderCancellation(iwo, content);
                var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.CancellationRequestReceived, iwo.Id, DateTime.Now, iwo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, false, logFailureInfo, operatorDescription);
                SafeCreateLogIfAllowed(log, iwo);

                throw;
            }
        }

        private InternalWorkOrderV1 CancelWorkForceOrderOrThrow(InternalWorkOrderV1 iwo, WorkOrderUpdateStatusActionContentV1 content)
        {
            switch (iwo.Flow)
            {
                case MdmWorkOrderFlow.ExternalHes:
                    {
                        iwo = CancelWorkForceOrderWithExternalHesFlowOrThrow(iwo, content);
                    }
                    break;

                case MdmWorkOrderFlow.Standard:
                    {
                        iwo = CancelWorkForceOrderWithStandardFlowOrThrow(iwo, content);
                    }
                    break;

                default:
                    throw new TrnInvalidOperationException($"Cancellation not allowed for work order with flow {iwo.Flow}");

            }

            return iwo;
        }

        private InternalWorkOrderV1 CancelRemoteWorkOrderOrThrow(InternalWorkOrderV1 iwo, WorkOrderUpdateStatusActionContentV1 content)
        {
            iwo = CancelWorkOrderExecutedInHesSystemOrThrow(iwo, content);

            return iwo;
        }

        private InternalWorkOrderV1 CancelWorkForceOrderWithExternalHesFlowOrThrow(InternalWorkOrderV1 iwo, WorkOrderUpdateStatusActionContentV1 content)
        {
            iwo = CancelWorkOrderExecutedInHesSystemOrThrow(iwo, content);

            return iwo;
        }

        private InternalWorkOrderV1 CancelWorkOrderExecutedInHesSystemOrThrow(InternalWorkOrderV1 iwo, WorkOrderUpdateStatusActionContentV1 content)
        {
            bool result = false;

            string operatorDescription = GetOperatorDescriptionForWorkOrderCancellation(iwo, content);

            if (iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled)
            {
                var canceledInfo = GetParametersForCanceledWorkOrder();

                int canceledcommandsCount = 0;

                var requestStatus = iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New ? MdmWorkOrderMacroPhaseStatus.Disabled : (iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.InProgress ? MdmWorkOrderMacroPhaseStatus.Failed : iwo.RequestStatus);
                MdmWorkOrderMacroPhaseStatus? communicationStatus = iwo.IsCommunicationMacroPhaseApplicable() ? MdmWorkOrderMacroPhaseStatus.New : null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    result = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, true, canceledInfo.WoFailureInfo, canceledInfo.EndDate, requestStatus, iwo.ExecutionStatus, communicationStatus, canceledInfo.CancellationRequest, operatorDescription, content.Note) > 0;
                    if (result)
                    {
                        canceledcommandsCount = _repoCommands.CancelAllWorkOrderCommandsNotInFinalStatus(iwo.Id, canceledInfo.CmdFailureInfo);
                        CreateCancellationRequestReceivedLog(iwo, operatorDescription);

                        CreateCanceledLog(iwo, canceledInfo.WoFailureInfo, operatorDescription);
                    }
                });

                if (result)
                {
                    iwo.RequestStatus = requestStatus;
                    FillForCanceledWorkOrder(iwo, canceledInfo.WoFailureInfo, iwo.ExecutionStatus, canceledInfo.EndDate);
                    if (communicationStatus.HasValue)
                        iwo.CommunicationStatus = communicationStatus.Value;

                    UnitOfWork.Logger.WriteInfo($"Work order ExternalId {iwo.ExternalId} - RequestId {iwo.RequestId}: updated to {iwo.Status} status, canceled {canceledcommandsCount} commands", WorkOrderLogTags.Cancellation, iwo.CleanId);
                }
            }
            else if (iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New || iwo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress)
            {
                List<InternalCommandV1> woCommands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, null, new TrnSearchSettingsV1());

                if (woCommands.Count == 0 || woCommands.All(x => x.Status == MdmCommandStatus.New))
                {
                    var canceledInfo = GetParametersForCanceledWorkOrder();

                    int canceledcommandsCount = 0;

                    MdmWorkOrderMacroPhaseStatus? communicationStatus = iwo.IsCommunicationMacroPhaseApplicable() ? MdmWorkOrderMacroPhaseStatus.New : null;

                    UnitOfWork.Transactional(inTransaction =>
                    {
                        result = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, true, canceledInfo.WoFailureInfo, canceledInfo.EndDate, null, canceledInfo.NewExecutionStatus, communicationStatus, canceledInfo.CancellationRequest, operatorDescription, content.Note) > 0;
                        if (result)
                        {
                            canceledcommandsCount = _repoCommands.CancelAllWorkOrderCommandsNotInFinalStatus(iwo.Id, canceledInfo.CmdFailureInfo);
                            CreateCancellationRequestReceivedLog(iwo, operatorDescription);

                            CreateCanceledLog(iwo, canceledInfo.WoFailureInfo, operatorDescription);
                        }
                    });

                    if (result)
                    {
                        FillForCanceledWorkOrder(iwo, canceledInfo.WoFailureInfo, canceledInfo.NewExecutionStatus, canceledInfo.EndDate);
                        if (communicationStatus.HasValue)
                            iwo.CommunicationStatus = communicationStatus.Value;

                        UnitOfWork.Logger.WriteInfo($"Work order ExternalId {iwo.ExternalId} - RequestId {iwo.RequestId}: updated to {iwo.Status} status, canceled {canceledcommandsCount} commands", WorkOrderLogTags.Cancellation, iwo.CleanId);
                    }
                }
                else
                {
                    if (woCommands.Count == 1)
                    {
                        var primaryCommand = woCommands.First();

                        switch (primaryCommand.Status)
                        {
                            case MdmCommandStatus.Pending:
                                {
                                    var defaultWoSettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(iwo.Company.Id);
                                    var cancellationCommand = BuildCancellationCommand(iwo, primaryCommand, defaultWoSettings);
                                    var newExecutionStatus = MdmWorkOrderMacroPhaseStatus.InProgress;

                                    UnitOfWork.Transactional(inTransaction =>
                                    {
                                        result = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, false, null, null, null, newExecutionStatus, null, DateTime.Now, operatorDescription, content.Note) > 0;

                                        if (result)
                                        {
                                            cancellationCommand = _repoCommands.CreateAdditionalCommand(cancellationCommand);
                                        }

                                        if (result)
                                        {
                                            CreateCancellationRequestReceivedLog(iwo, operatorDescription);
                                        }
                                    });

                                    if (result)
                                    {
                                        FillForCancellingWorkOrder(iwo);
                                        iwo.ExecutionStatus = newExecutionStatus;

                                        UnitOfWork.Logger.WriteInfo($"Work order ExternalId {iwo.ExternalId} - RequestId {iwo.RequestId}: updated to {iwo.Status} status, created cancellation command {cancellationCommand.CleanId}", WorkOrderLogTags.Cancellation, iwo.CleanId);
                                    }
                                }
                                break;

                            default:
                                result = false;
                                break;
                        }
                    }
                }
            }

            if (!result)
            {
                throw new TrnInvalidOperationException($"Work order cancellation not allowed");
            }

            return iwo;
        }

        private void FillForCancellingWorkOrder(InternalWorkOrderV1 iwo)
        {
            iwo.Status = MdmWorkOrderStatus.InCancellation;
        }

        private void FillForCanceledWorkOrder(InternalWorkOrderV1 iwo, WorkOrderFailureInfoV1 woFailureInfo, MdmWorkOrderMacroPhaseStatus newExecutionStatus = MdmWorkOrderMacroPhaseStatus.Failed, DateTime? endDate = null)
        {
            iwo.Status = MdmWorkOrderStatus.Canceled;
            iwo.ExecutionStatus = newExecutionStatus;
            iwo.EndDate = endDate.HasValue ? endDate.Value : DateTime.Now;
            iwo.FailureInfo = woFailureInfo;
        }

        private void CreateCancellationRequestReceivedLog(InternalWorkOrderV1 iwo, string operatorDescription)
        {
            var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.CancellationRequestReceived, iwo.Id, DateTime.Now, iwo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, true, null, operatorDescription);
            SafeCreateLogIfAllowed(log, iwo);
        }

        private void CreateCanceledLog(InternalWorkOrderV1 iwo, WorkOrderFailureInfoV1 woFailureInfo, string operatorDescription)
        {
            var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.WorkOrderOutcomeComputed, iwo.Id, DateTime.Now, iwo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, false, woFailureInfo, operatorDescription);
            SafeCreateLogIfAllowed(log, iwo);
        }

        private void CreateCancellationFailedLog(InternalWorkOrderV1 iwo)
        {
            var logFailureInfo = new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.CancellationFailed };
            var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.WorkOrderCancellation, iwo.Id, DateTime.Now, iwo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, false, logFailureInfo, MdmConstants.MdmOperatorDescription);
            SafeCreateLogIfAllowed(log, iwo);
        }

        private class InternalParametersForCanceledWorkOrder
        {
            public WorkOrderFailureInfoV1 WoFailureInfo { get; set; }
            public CommandFailureInfoV1 CmdFailureInfo { get; set; }
            public MdmWorkOrderMacroPhaseStatus NewExecutionStatus { get; set; }
            public DateTime EndDate { get; set; }
            public DateTime CancellationRequest { get; set; }
        }

        private InternalParametersForCanceledWorkOrder GetParametersForCanceledWorkOrder()
        {
            var parameters = new InternalParametersForCanceledWorkOrder()
            {
                WoFailureInfo = new WorkOrderFailureInfoV1() { Code = MdmWorkOrderErrorCode.Canceled },
                CmdFailureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.Canceled },
                NewExecutionStatus = MdmWorkOrderMacroPhaseStatus.Failed,
                EndDate = DateTime.Now,
                CancellationRequest = DateTime.Now,
            };

            return parameters;
        }

        private InternalWorkOrderV1 CancelWorkForceOrderWithStandardFlowOrThrow(InternalWorkOrderV1 iwo, WorkOrderUpdateStatusActionContentV1 content)
        {
            var defaultWoSettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(iwo.Company.Id);
            var hesPlugin = GetHesPluginForWorkOrder(iwo.Code, iwo.Company?.Id, iwo.DeviceSerialNumber);

            List<InternalCommandV1> defaultCommands = BuildDefaultWorkOrderCommands(iwo, defaultWoSettings, hesPlugin);
            List<InternalCommandV1> woCommands = _repoCommands.SearchForCommandInfo(new CommandV1Constraints() { WorkOrderId = iwo.Id }, null, new TrnSearchSettingsV1());

            string operatorDescription = GetOperatorDescriptionForWorkOrderCancellation(iwo, content);

            bool result = false;

            if (woCommands?.Count() <= defaultCommands?.Count())
            {
                if (woCommands.Any(x => x.Status == MdmCommandStatus.Received))
                {
                    UnitOfWork.Transactional(inTransaction =>
                    {
                        result = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, false, null, null, null, null, null, DateTime.Now, operatorDescription, content.Note) > 0;

                        if (result)
                        {
                            CreateCancellationRequestReceivedLog(iwo, operatorDescription);
                        }
                    });

                    if (result)
                    {
                        FillForCancellingWorkOrder(iwo);

                        UnitOfWork.Logger.WriteInfo($"Work order ExternalId {iwo.ExternalId} - RequestId {iwo.RequestId}: updated to {iwo.Status} status", WorkOrderLogTags.Cancellation, iwo.CleanId);
                    }
                }
                else
                {
                    var canceledInfo = GetParametersForCanceledWorkOrder();
                    int canceledcommandsCount = 0;

                    UnitOfWork.Transactional(inTransaction =>
                    {
                        result = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, true, canceledInfo.WoFailureInfo, canceledInfo.EndDate, null, canceledInfo.NewExecutionStatus, null, canceledInfo.CancellationRequest, operatorDescription, content.Note) > 0;

                        if (result)
                        {
                            canceledcommandsCount = _repoCommands.CancelAllWorkOrderCommandsNotInFinalStatus(iwo.Id, canceledInfo.CmdFailureInfo);

                            CreateCancellationRequestReceivedLog(iwo, operatorDescription);

                            CreateCanceledLog(iwo, canceledInfo.WoFailureInfo, operatorDescription);
                        }
                    });

                    if (result)
                    {
                        FillForCanceledWorkOrder(iwo, canceledInfo.WoFailureInfo, canceledInfo.NewExecutionStatus, canceledInfo.EndDate);

                        UnitOfWork.Logger.WriteInfo($"Work order ExternalId {iwo.ExternalId} - RequestId {iwo.RequestId}: updated to {iwo.Status} status, canceled {canceledcommandsCount} commands", WorkOrderLogTags.Cancellation, iwo.CleanId);
                    }
                }
            }
            else
            {
                var defaultCommandCodes = defaultCommands.Select(x => x.Code).ToList();
                var remoteCommands = woCommands.Where(x => !defaultCommandCodes.Contains(x.Code)).ToList();

                if (remoteCommands.All(x => x.Status == MdmCommandStatus.New))
                {
                    var canceledInfo = GetParametersForCanceledWorkOrder();

                    int canceledcommandsCount = 0;

                    UnitOfWork.Transactional(inTransaction =>
                    {
                        result = _repoCommands.CancelAllWorkOrderCommandsNotInFinalStatus(iwo.Id, canceledInfo.CmdFailureInfo) > 0;

                        if (result)
                        {
                            canceledcommandsCount = _repoWorkOrders.CancelIfNotInFinalStatus(iwo.Id, true, canceledInfo.WoFailureInfo, canceledInfo.EndDate, null, canceledInfo.NewExecutionStatus, null, canceledInfo.CancellationRequest, operatorDescription, content.Note);
                            result = canceledcommandsCount > 0;

                            if (!result)
                            {
                                inTransaction.Cancel = true;
                                return;
                            }

                            CreateCancellationRequestReceivedLog(iwo, operatorDescription);

                            CreateCanceledLog(iwo, canceledInfo.WoFailureInfo, operatorDescription);
                        }
                    });

                    if (result)
                    {
                        FillForCanceledWorkOrder(iwo, canceledInfo.WoFailureInfo, canceledInfo.NewExecutionStatus, canceledInfo.EndDate);

                        UnitOfWork.Logger.WriteInfo($"Work order ExternalId {iwo.ExternalId} - RequestId {iwo.RequestId}: updated to {iwo.Status} status, canceled {canceledcommandsCount} commands", WorkOrderLogTags.Cancellation, iwo.CleanId);
                    }
                }
                else
                {
                    result = false;
                }
            }

            if (!result)
            {
                throw new TrnInvalidOperationException($"Work order cancellation not allowed");
            }

            return iwo;
        }

        private string GetOperatorDescriptionForWorkOrderCancellation(InternalWorkOrderV1 iwo, WorkOrderUpdateStatusActionContentV1 content)
        {
            string operatorDescriptionFromRequest = content.OperatorDescription.IfNullOrWhiteSpace(() => UnitOfWork.Context.User?.OperatorDescription);
            string operatorDescriptionFoCancellation = operatorDescriptionFromRequest.IfNullOrWhiteSpace(() => iwo.GetOperatorDescriptionOrDefault());
            return operatorDescriptionFoCancellation;
        }
    }
}
