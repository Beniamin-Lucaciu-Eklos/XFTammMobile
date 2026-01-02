using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private InternalWorkForceOrderV1 InitializeNewWorkForceOrder(WebWorkForceOrderRequestV1 request, string requestOperatorId, string linkedExternalId)
        {
            try
            {
                var requestedWorkForceOrder = new InternalWorkForceOrderV1()
                {
                    Code = request.Code,
                    Company = new CompanyMainInfoV1 { Id = request.CompanyId },
                    CreationDate = DateTime.Now,
                    DeviceSerialNumber = request.DeviceSerialNumber,
                    ExternalContent = new WorkForceOrderExternalContentV1() { Request = new WorkForceOrderRequestV1(request, requestOperatorId) },
                    LastEditingDate = DateTime.Now,
                    Service = request.Service.Value,
                    Status = request.WorkForceOperatorId.IsNullOrWhiteSpace() ? MdmWorkForceOrderStatus.Draft : MdmWorkForceOrderStatus.Assigned,
                    SupplyPointCode = request.SupplyPointCode,
                    LastEditingOperatorDescription = UnitOfWork.Context.User.Name,
                    OperatorAssignmentDate = !request.WorkForceOperatorId.IsNullOrWhiteSpace() ? DateTime.Now : (DateTime?)null,
                    RequestOperator = new OperatorMainInfoV1 { Id = requestOperatorId },
                    WorkForceOperator = new OperatorMainInfoV1 { Id = request.WorkForceOperatorId },
                    LinkedExternalId = linkedExternalId,
                    RequestOperatorNote = request.RequestOperatorNote,
                    DueDate = request.DueDate,
                    IsWorkForceRequest = false,
                };

                return requestedWorkForceOrder;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to initialize new work force order { request?.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger) }");
                throw;
            }
        }

        private InternalWorkForceOrderV1 InitializeNewWorkForceOrder(WfmWorkForceOrderRequestV1 request)
        {
            try
            {
                var finalize = new WorkForceOrderFinalizeActionContentV1()
                {
                    Note = request.Note,
                    WorkForceResult = request.WorkForceResult,
                };

                var wfo = request.WorkForceData.SafeDecode(UnitOfWork.Context);

                var wfoRequest = new WorkForceOrderRequestV1(request);
                wfoRequest.Content = request.BuildWorkOrderContent(UnitOfWork.Context);

                var requestedWorkForceOrder = new InternalWorkForceOrderV1()
                {
                    Code = request.Code,
                    Company = new CompanyMainInfoV1 { Id = request.CompanyId },
                    CreationDate = DateTime.Now,
                    DeviceSerialNumber = request.DeviceSerialNumber,
                    ExternalContent = new WorkForceOrderExternalContentV1() { Request = wfoRequest, WorkForceOrder = wfo, Finalize = finalize },
                    LastEditingDate = DateTime.Now,
                    Service = request.Service.Value,
                    Status = MdmWorkForceOrderStatus.OutcomeReceived,
                    WorkForceResult = MdmWorkForceOrderPhaseResult.Received,
                    SupplyPointCode = request.SupplyPointCode,
                    LastEditingOperatorDescription = UnitOfWork.Context.User.Name,
                    OperatorAssignmentDate = DateTime.Now,
                    RequestOperator = new OperatorMainInfoV1 { Id = request.WorkForceOperatorId },
                    WorkForceOperator = new OperatorMainInfoV1 { Id = request.WorkForceOperatorId },
                    LinkedExternalId = request.ExternalId,
                    WorkForceOperatorNote = request.Note,
                    WorkForceOutcomeDate = DateTime.Now,
                    IsWorkForceRequest = true,
                };

                return requestedWorkForceOrder;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to initialize new work force order { request?.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger) }");
                throw;
            }
        }

        private MdmCommandStatus ComputeWorkForceCommandStatus(MdmWorkForceOrderStatus workForceStatus, MdmWorkForceOrderPhaseResult? workForceResult, TammMobileActivityOutcomeV1 tammMobileOutcome)
        {
            if (workForceResult.HasValue)
            {
                switch (workForceResult.Value)
                {
                    case MdmWorkForceOrderPhaseResult.Completed:
                        return MdmCommandStatus.Completed;
                    case MdmWorkForceOrderPhaseResult.Failed:
                        return MdmCommandStatus.Failed;
                    case MdmWorkForceOrderPhaseResult.Received:
                        return MdmCommandStatus.Received;
                }
            }

            if (tammMobileOutcome != null)
            {
                switch (tammMobileOutcome.Result)
                {
                    case 1:
                        return MdmCommandStatus.Completed;

                    default:
                        return MdmCommandStatus.Failed;
                }
            }

            switch (workForceStatus)
            {
                case MdmWorkForceOrderStatus.Completed:
                case MdmWorkForceOrderStatus.HesCommandToBeSent:
                case MdmWorkForceOrderStatus.HesCommandSent:
                case MdmWorkForceOrderStatus.WaitingForLinkedOrderOutcome:
                    return MdmCommandStatus.Completed;

                case MdmWorkForceOrderStatus.Assigned:
                case MdmWorkForceOrderStatus.Draft:
                    return MdmCommandStatus.New;

                case MdmWorkForceOrderStatus.DownloadedOnHandheld:
                    return MdmCommandStatus.Pending;

                case MdmWorkForceOrderStatus.Canceled:
                    return MdmCommandStatus.Canceled;

                case MdmWorkForceOrderStatus.OutcomeReceived:
                    return MdmCommandStatus.Received;
            }

            return MdmCommandStatus.New;
        }

        public InternalWorkForceOrderV1 EnqueueWorkForceOrder(WebWorkForceOrderRequestV1 request, string requestOperatorId, string linkedExternalId, int? requestIndex = null)
        {
            const char ExternalIdSeparatorForLinkedWorkForceOrders = '-';

            Func<string, int?, string> BuildExternalId = (baseExternalId, index) =>
            {
                return index.HasValue ? $"{baseExternalId}{ExternalIdSeparatorForLinkedWorkForceOrders}{index.Value}" : baseExternalId;
            };

            Func<string, string> ExtractBaseExternalId = (externalId) =>
            {
                string baseExternalId = externalId;

                if (!externalId.IsNullOrWhiteSpace() && externalId.Contains(ExternalIdSeparatorForLinkedWorkForceOrders))
                {
                    baseExternalId = externalId.Split(ExternalIdSeparatorForLinkedWorkForceOrders)[0];
                }

                return baseExternalId;
            };

            try
            {
                InternalWorkForceOrderV1 createdWfo = null;
                InternalWorkForceOrderV1 existingiwfo = null;

                try
                {
                    if (!request.Id.IsNullOrWhiteSpace())
                    {
                        existingiwfo = _repoWorkForceOrders.LoadForExtended(request.Id);
                        linkedExternalId = linkedExternalId.IfNullOrWhiteSpace(() => existingiwfo?.LinkedExternalId);
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }

                bool createNewWorkForceOrder = existingiwfo == null || existingiwfo.Id.IsNullOrEmpty() || existingiwfo.ExternalId.IsNullOrEmpty();

                if (!createNewWorkForceOrder && existingiwfo.Status != MdmWorkForceOrderStatus.Draft && existingiwfo.Status != MdmWorkForceOrderStatus.Assigned)
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, $"Cannot modify a Work force order in {existingiwfo.Status.ToString()} status");

                InternalWorkForceOrderV1 iwfo = InitializeNewWorkForceOrder(request, requestOperatorId, linkedExternalId);

                var imobwo = BuildWorkForceOrder(iwfo.Id, iwfo.Company.Id, request);

                ValidateWorkForceOrderKeysRules(request, imobwo);

                bool? workForceDataHasKeys = imobwo?.HasKeys;

                UnitOfWork.Transactional(inTransaction =>
                {
                    if (createNewWorkForceOrder)
                    {
                        var iwfoMainInfo = _repoWorkForceOrders.BuildNewWorkForceOrderMainInfo(request.CompanyId);
                        iwfo.Acquire(iwfoMainInfo);

                        if (requestIndex.HasValue)
                        {
                            if (requestIndex.Value == 1)
                                iwfo.ExternalId = BuildExternalId(iwfo.ExternalId, requestIndex);
                            else
                            {
                                var baseExternalId = ExtractBaseExternalId(linkedExternalId);
                                iwfo.ExternalId = BuildExternalId(baseExternalId, requestIndex);
                            }
                        }
                    }
                    else
                    {
                        _repoWorkForceOrders.Delete(existingiwfo.Id);
                        iwfo.Acquire(existingiwfo);
                        iwfo.CreationDate = existingiwfo.CreationDate;
                    }

                    imobwo.WorkOrder.ExternalId = iwfo.ExternalId;
                    iwfo.SetExternalContent(imobwo?.WorkOrder, workForceDataHasKeys);

                    createdWfo = _repoWorkForceOrders.Create(iwfo);
                });

                return createdWfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkForceOrderV1 EnqueueWorkForceOrder(WfmWorkForceOrderRequestV1 request)
        {
            try
            {
                InternalWorkForceOrderV1 createdWfo = null;

                InternalWorkForceOrderV1 iwfo = InitializeNewWorkForceOrder(request);

                UnitOfWork.Transactional(inTransaction =>
                {
                    var iwfoMainInfo = _repoWorkForceOrders.BuildNewWorkForceOrderMainInfo(request.CompanyId);
                    iwfo.Id = iwfoMainInfo.Id;
                    iwfo.ExternalId = iwfoMainInfo.ExternalId;
                    iwfo.CleanId = iwfoMainInfo.CleanId;

                    createdWfo = _repoWorkForceOrders.Create(iwfo);
                });

                return createdWfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkForceOrderV1 Update(WorkForceOrderActionRequestV1 actionRequest, MdmWebApiInterface webApiInterface)
        {
            try
            {
                ValidateActionRequestBase(actionRequest);

                var iwfo = _repoWorkForceOrders.Load(actionRequest.Id);

                if (iwfo == null || iwfo.Id.IsNullOrWhiteSpace())
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(actionRequest.Id));

                ValidateActionRequestContent(iwfo, actionRequest, webApiInterface);

                switch (actionRequest.Action.Value)
                {
                    case MdmWorkForceOrderActionKind.Finalize:

                        iwfo = FinalizeWorkForceOrder(iwfo, actionRequest);

                        break;
                    case MdmWorkForceOrderActionKind.UpdateStatus:

                        iwfo = UpdateWorkForceOrderStatus(iwfo, actionRequest, webApiInterface);

                        break;
                    default:
                        throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Action.ToKvp(actionRequest.Action));
                }

                return iwfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void FillWorkForceOrderNoteForUpdateStatusAction(InternalWorkForceOrderV1 iwfo, WorkForceOrderUpdateStatusActionContentV1 content, MdmWebApiInterface webApiInterface)
        {
            switch (webApiInterface)
            {
                case MdmWebApiInterface.Wfm:
                    iwfo.WorkForceOperatorNote = content.Note;
                    break;

                case MdmWebApiInterface.Web:
                    iwfo.RequestOperatorNote = content.Note;
                    break;
            }
        }

        private void FillWorkForceOrderForSetCanceledStatus(InternalWorkForceOrderV1 iwfo, WorkForceOrderUpdateStatusActionContentV1 content, MdmWebApiInterface webApiInterface)
        {
            iwfo.SetFinalStatus(MdmWorkForceOrderStatus.Canceled);
            iwfo.FailureInfo = new WorkOrderFailureInfoV1()
            {
                Code = MdmWorkOrderErrorCode.Canceled,
            };

            if (webApiInterface == MdmWebApiInterface.Wfm)
                iwfo.WorkForceOutcomeDate = DateTime.Now;

            FillWorkForceOrderNoteForUpdateStatusAction(iwfo, content, webApiInterface);
        }

        private void FillWorkForceOrderForSetDownloadedOnHandheldStatus(InternalWorkForceOrderV1 iwfo, WorkForceOrderUpdateStatusActionContentV1 content, MdmWebApiInterface webApiInterface)
        {
            iwfo.SetStatus(MdmWorkForceOrderStatus.DownloadedOnHandheld);
            iwfo.HandheldDownloadDate = DateTime.Now;

            FillWorkForceOrderNoteForUpdateStatusAction(iwfo, content, webApiInterface);
        }

        private void FillWorkForceOrderForSetHesCommandToBeSentStatus(InternalWorkForceOrderV1 iwfo, WorkForceOrderUpdateStatusActionContentV1 content, MdmWebApiInterface webApiInterface)
        {
            iwfo.SetStatus(MdmWorkForceOrderStatus.HesCommandToBeSent);
            iwfo.FailureInfo = null;
            iwfo.HesCommunicationResult = null;
            iwfo.HesCommunicationOutcomeDate = null;
            iwfo.HesCommunicationRequestDate = null;
            iwfo.EndDate = null;

            FillWorkForceOrderNoteForUpdateStatusAction(iwfo, content, webApiInterface);
        }

        private void FillHesCommandForSetHesCommandToBeSentStatusToWorkForceOrder(InternalCommandV1 hesCommand)
        {
            hesCommand.ExecutionDate = null;
            hesCommand.FailureInfo = null;
            hesCommand.OutcomeContent = null;
            hesCommand.OutcomeDate = null;
            hesCommand.RequestAnswerContent = null;
            hesCommand.RequestAnswerDate = null;
            hesCommand.RequestContent = null;
            hesCommand.RequestSentDate = null;
            hesCommand.Status = MdmCommandStatus.New;
        }

        private InternalWorkForceOrderV1 UpdateWorkForceOrderStatus(InternalWorkForceOrderV1 iwfo, WorkForceOrderActionRequestV1 actionRequest, MdmWebApiInterface webApiInterface)
        {
            try
            {
                var content = actionRequest.Content.Raw.DeserializeJson<WorkForceOrderUpdateStatusActionContentV1>(UnitOfWork.Context);

                bool canUpdateStatus = false;

                switch (content.Status)
                {
                    case MdmWorkForceOrderRequestedStatus.Cancel:
                        {
                            if (webApiInterface == MdmWebApiInterface.Web)
                                canUpdateStatus = iwfo.Status == MdmWorkForceOrderStatus.Draft || iwfo.Status == MdmWorkForceOrderStatus.Assigned;
                            else if (webApiInterface == MdmWebApiInterface.Wfm)
                                canUpdateStatus = iwfo.Status == MdmWorkForceOrderStatus.Assigned || iwfo.Status == MdmWorkForceOrderStatus.DownloadedOnHandheld || iwfo.Status == MdmWorkForceOrderStatus.Canceled;

                            if (canUpdateStatus)
                            {
                                FillWorkForceOrderForSetCanceledStatus(iwfo, content, webApiInterface);
                            }
                        }
                        break;

                    case MdmWorkForceOrderRequestedStatus.DownloadedOnHandheld:
                        {
                            if (webApiInterface == MdmWebApiInterface.Web)
                                canUpdateStatus = false;
                            else if (webApiInterface == MdmWebApiInterface.Wfm)
                                canUpdateStatus = iwfo.Status == MdmWorkForceOrderStatus.Draft || iwfo.Status == MdmWorkForceOrderStatus.Assigned;

                            if (canUpdateStatus)
                            {
                                FillWorkForceOrderForSetDownloadedOnHandheldStatus(iwfo, content, webApiInterface);
                            }
                        }
                        break;

                    case MdmWorkForceOrderRequestedStatus.HesCommandToBeSent:
                        {
                            canUpdateStatus = iwfo.HesCommunicationResult.HasValue && iwfo.HesCommunicationResult.Value == MdmWorkForceOrderPhaseResult.Failed;

                            if (canUpdateStatus)
                            {
                                FillWorkForceOrderForSetHesCommandToBeSentStatus(iwfo, content, webApiInterface);
                            }
                        }
                        break;

                    default:
                        canUpdateStatus = false;
                        break;
                }

                if (!canUpdateStatus)
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, $"The status {content.Status}, requested from {webApiInterface} interface, cannot be applied to work force order {iwfo.CleanId} with main status {iwfo.Status}, work force status {iwfo.WorkForceResult} and Hes communication status {iwfo.HesCommunicationResult}");


                var statusInfo = new InternalWorkForceOrderStatusInfoV1
                {
                    Id = iwfo.Id,
                    Status = iwfo.Status,
                    FailureInfo = iwfo.FailureInfo,
                    WorkForceResult = iwfo.WorkForceResult,
                    HesCommunicationResult = iwfo.HesCommunicationResult,
                    HandheldDownloadDate = iwfo.HandheldDownloadDate,
                    EndDate = iwfo.EndDate,
                    WorkForceOperatorNote = content.Note,
                    OperatorDescription = MdmConstants.MdmOperatorDescription,
                    WorkForceOutcomeDate = iwfo.WorkForceOutcomeDate,
                    HesCommunicationOutcomeDate = iwfo.HesCommunicationOutcomeDate,
                    HesCommunicationRequestDate = iwfo.HesCommunicationRequestDate,
                };

                int affectedRows = 0;
                string notFoundPrefixMessage = $"The status {content.Status}, requested from {webApiInterface} interface, cannot be applied to work force order {iwfo.CleanId} .";
                Action<string> throwNewTrnNotFoundException = message => throw new TrnResourceNotFoundException(UnitOfWork.Resources, TrnErrorCode.ResourceNotFound, message, message, MdmProperty.Id.ToKvp(iwfo.Id));

                if (content.Status == MdmWorkForceOrderRequestedStatus.HesCommandToBeSent)
                {
                    var iwfoCommands = _repoCommands.SearchForWorkForceOrder(iwfo.Id, new TrnSearchSettingsV1());
                    var hesCommand = iwfoCommands?.FirstOrDefault();

                    if (hesCommand == null)
                    {
                        string message = $"{notFoundPrefixMessage} Hes command not found!";
                        throwNewTrnNotFoundException(message);
                    }

                    FillHesCommandForSetHesCommandToBeSentStatusToWorkForceOrder(hesCommand);

                    UnitOfWork.Transactional(inTransaction =>
                    {
                        var updatedHesCommand = _repoCommands.UpdateGenericCommand(hesCommand);
                        if (updatedHesCommand == null)
                        {
                            string message = $"{notFoundPrefixMessage} Hes command ({hesCommand.CleanId} not found!)";
                            throwNewTrnNotFoundException(message);
                        }

                        affectedRows = _repoWorkForceOrders.UpdateStatusInfo(statusInfo);
                    });
                }
                else
                {
                    affectedRows = _repoWorkForceOrders.UpdateStatusInfo(statusInfo);
                }

                if (affectedRows == 0)
                {
                    string message = $"{notFoundPrefixMessage} 0 rows affected by the update operation!";
                    throwNewTrnNotFoundException(message);
                }

                return iwfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalWorkForceOrderV1 FinalizeWorkForceOrder(InternalWorkForceOrderV1 iwfo, WorkForceOrderActionRequestV1 actionRequest)
        {
            try
            {
                string logPrefix = $"Finalize work force order (Clean Id: {iwfo.CleanId}): ";

                bool canFinalize = iwfo.Status == MdmWorkForceOrderStatus.Draft || iwfo.Status == MdmWorkForceOrderStatus.Assigned || iwfo.Status == MdmWorkForceOrderStatus.DownloadedOnHandheld;

                if (!canFinalize)
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, $"Cannot finalize a work force order (ExternalId: {iwfo.ExternalId}) in {iwfo.Status} status");

                var content = actionRequest.Content.Raw.DeserializeJson<WorkForceOrderFinalizeActionContentV1>(UnitOfWork.Context);

                if (content.WorkForceResult == null)
                    UnitOfWork.Logger.WriteError($"{logPrefix} no work force data received.");

                iwfo.SetExternalContent(content);
                iwfo.SetStatus(MdmWorkForceOrderStatus.OutcomeReceived);
                iwfo.SetWorkForceResult(MdmWorkForceOrderPhaseResult.Received);
                iwfo.WorkForceOutcomeDate = DateTime.Now;
                iwfo.WorkForceOperatorNote = content.Note;

                iwfo = _repoWorkForceOrders.Update(iwfo);

                return iwfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}