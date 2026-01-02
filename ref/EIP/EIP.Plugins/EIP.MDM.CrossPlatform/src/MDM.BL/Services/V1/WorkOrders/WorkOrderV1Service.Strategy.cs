using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.WebApi.Query.V1;
using static Mono.Security.X509.X520;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private class WorkOrderValidationOutcome
        {
            public WorkOrderValidationOutcome()
            {
                FailureInfo = new WorkOrderFailureInfoV1();
            }

            public static WorkOrderValidationOutcome BuildForFailed(string message, string errorCodeExtra = null)
            {
                WorkOrderValidationOutcome outcome = new WorkOrderValidationOutcome();
                outcome.Result = false;
                outcome.FailureInfo.Code = MdmWorkOrderErrorCode.MasterfilesValidationFailed;

                if (!errorCodeExtra.IsNullOrEmpty())
                    message = $"({errorCodeExtra}) {message}";

                outcome.FailureInfo.Message = message;

                return outcome;
            }

            public static WorkOrderValidationOutcome BuildForSuccess()
            {
                WorkOrderValidationOutcome outcome = new WorkOrderValidationOutcome();
                outcome.Result = true;

                return outcome;
            }

            public bool Result { get; set; }

            public WorkOrderFailureInfoV1 FailureInfo { get; set; }
        }

        private CompanyV1 SearchCompany(WorkOrderRequestV1 request)
        {
            CompanyV1 company = SearchFirstCompanyOrDefault(request.ErpCode, request.ExternalCompanyCode, null);
            return company;
        }

        private CompanyV1 SearchCompany(WebWorkOrderRequestV1 request)
        {
            CompanyV1 company = SearchFirstCompanyOrDefault(request.ErpCode, request.ExternalCompanyCode, request.CompanyId);
            return company;
        }

        private CompanyV1 SearchCompany(WebMassiveWorkOrderRequestV1 request)
        {
            CompanyV1 company = SearchFirstCompanyOrDefault(request.ErpCode, request.ExternalCompanyCode, request.CompanyId);
            return company;
        }

        private CompanyV1 SearchCompany(MassiveWorkOrderRequestV1 request)
        {
            CompanyV1 company = SearchFirstCompanyOrDefault(request.ErpCode, request.ExternalCompanyCode, null);
            return company;
        }


        private CompanyV1 SearchFirstCompanyOrDefault(string erpCode, string externalCompanyCode, string companyIdFromRequest)
        {
            CompanyV1 company = null;

            try
            {
                //Per il momento TAMM invia erratamente il companyId cifrato nel campo relativo all'IDNEX
                string companyId = !companyIdFromRequest.IsNullOrWhiteSpace() ? companyIdFromRequest : (erpCode == MdmErpCode.Tamm ? externalCompanyCode : null);


                if (!companyId.IsNullOrEmpty())
                {
                    company = _repoCompanies.Load(companyId);
                }
                else
                {
                    CompanyV1Filters companyFilters = new CompanyV1Filters()
                    {
                        ExternalId = new TrnStringArrayFilter(externalCompanyCode)
                    };
                    TrnSearchSettingsV1 searchSettings = new TrnSearchSettingsV1()
                    {
                        MaxItems = 1,
                    };
                    company = _repoCompanies.Search(companyFilters, searchSettings).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to search company for Erp code {erpCode} and External company code from request {externalCompanyCode} and Company Id {companyIdFromRequest}");
            }

            return company;
        }

        private InternalWorkOrderV1 InitializeNewWorkOrder(CompanyV1 company, WorkOrderRequestV1 request, string massiveWorkOrderId, string supplyPointId, string deviceId, MdmWorkOrderFlow flow)
        {
            try
            {
                var requestedWorkOrder = new InternalWorkOrderV1()
                {
                    Code = request.Code,
                    Company = company,
                    ExternalCompanyCode = company.ExternalId,
                    CreationDate = DateTime.Now,
                    DeviceId = deviceId,
                    ExternalId = request.ExternalId,
                    DeviceSerialNumber = request.DeviceSerialNumber,
                    DueDate = request.DueDate,
                    ErpCode = request.ErpCode,
                    ExecutionMode = request.ExecutionMode.Value,
                    ExternalActivityCode = request.ExternalActivityCode,
                    ExternalContent = new WorkOrderExternalContentV1() { Request = request },
                    LastEditingDate = DateTime.Now,
                    LinkedId = request.LinkedId,
                    MassiveWorkOrderId = massiveWorkOrderId,
                    OperatorDescription = request.OperatorDescription,
                    RequestedStartDate = request.StartDate,
                    RequestId = request.RequestId,
                    Service = request.Service.Value,
                    Status = MdmWorkOrderStatus.New,
                    StartDate = ComputeStartDateByRequest(request.StartDate),
                    SupplyPointCode = request.SupplyPointCode,
                    SupplyPointId = supplyPointId,
                    RequestStatus = MdmWorkOrderMacroPhaseStatus.New,
                    ExecutionStatus = MdmWorkOrderMacroPhaseStatus.Disabled,
                    CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Disabled,
                    Flow = flow
                };

                FillWithDefaultDataIfNeeded(requestedWorkOrder);

                return requestedWorkOrder;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to initialize new work order {request?.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                throw;
            }
        }

        private static DateTime ComputeStartDateByRequest(DateTime? requestedStartDate)
        {
            DateTime workOrderStartDate = requestedStartDate.HasValue && requestedStartDate.Value >= DateTime.Now ? requestedStartDate.Value : DateTime.Now;
            return workOrderStartDate;
        }

        private InternalWorkOrderV1 ProcessWorkOrderInRequestMacroPhase(InternalWorkOrderV1 wo)
        {
            wo = ApplyValidationToWorkOrderInRequestMacroPhase(wo);

            try
            {
                _repoWorkOrders.Update(wo);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to update processed work order ({wo.CleanId}) in request macrophase.");
                throw;
            }

            var logItem = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestValidated, null, wo.Id, DateTime.Now, null, wo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed, wo.FailureInfo, wo.OperatorDescription);
            SafeCreateLogIfAllowed(logItem, wo);

            return wo;
        }

        private InternalWorkOrderV1 ApplyValidationToWorkOrderInRequestMacroPhase(InternalWorkOrderV1 wo)
        {
            WorkOrderValidationOutcome validationOutcome = null;

            try
            {
                FillWithSupplyAndDeviceIdIfNeeded(wo);
                FillWithExtendedContentIfNeeded(wo);

                validationOutcome = Validate(wo);
            }
            catch (Exception ex)
            {
                validationOutcome = WorkOrderValidationOutcome.BuildForFailed(ex.Message);
            }

            if (validationOutcome.Result)
            {
                wo.SetRequestStatus(MdmWorkOrderMacroPhaseStatus.Completed);

                UnitOfWork.Logger.WriteDebug($"Successfully validated new work order ({wo.CleanId})");
            }
            else
            {
                wo.SetRequestStatus(MdmWorkOrderMacroPhaseStatus.Failed);
                wo.SetFinalStatus(MdmWorkOrderStatus.Failed);
                wo.FailureInfo = validationOutcome.FailureInfo;
                wo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);

                UnitOfWork.Logger.WriteInfo($"Work order ({wo.CleanId}) validation failed: {validationOutcome.FailureInfo?.Message}");
            }

            return wo;
        }

        private void FillWithDefaultDataIfNeeded(InternalWorkOrderV1 wo)
        {
            try
            {
                if (!wo.StartDate.HasValue)
                {
                    if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote && wo.Code == MdmWorkOrderCode.DataReading)
                    {
                        WorkOrderRequestV1 request = wo.ExternalContent.Request;
                        WorkOrderDataReadingContentV1 content = request.Content.Raw.DeserializeJson<WorkOrderDataReadingContentV1>(UnitOfWork.Context);

                        if (content.Criteria == MdmDataReadingFilterMode.First)
                            wo.StartDate = content.FromPeriod;
                        else if (content.Criteria == MdmDataReadingFilterMode.Last)
                            wo.StartDate = content.ToPeriod ?? content.FromPeriod;
                    }


                    if (!wo.StartDate.HasValue)
                    {
                        wo.StartDate = DateTime.Now;
                    }
                }

                if (wo.RequestId.IsNullOrEmpty())
                    wo.RequestId = Guid.NewGuid().ToString("N");

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);

                wo.StartDate = DateTime.Now;
            }
        }

        private void FillWithExtendedContentIfNeeded(InternalWorkOrderV1 wo)
        {
            try
            {
                switch (wo.Code)
                {
                    case MdmWorkOrderCode.DeviceReprogramming:
                        {
                            object woContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                            if (woContent is WorkOrderDeviceReprogrammingGasContentExtendedV1)
                            {
                                var commands = ((WorkOrderDeviceReprogrammingGasContentExtendedV1)woContent).Commands;

                                var updateFirmwareCommand = commands.Where(x => x.Code == MdmCommandCode.FirmwareUpdate)?.FirstOrDefault();

                                if (updateFirmwareCommand != null)
                                {
                                    FirmwareUpdateGasCommandContentExtendedV1 commandContent = updateFirmwareCommand.Raw.DeserializeJson<FirmwareUpdateGasCommandContentExtendedV1>(UnitOfWork.Context);

                                    var firmware = _repoDeviceFirmware.Search(new TrnStringFilter(commandContent.DeviceFirmwareFileName), new TrnStringArrayFilter(wo.Company.Id), new TrnSearchSettingsV1() { MaxItems = 1 })?.FirstOrDefault();

                                    commandContent.ContentId = firmware?.ContentId;
                                    commandContent.Status = firmware?.Status;

                                    var otherCommands = commands.Where(x => x.Code != MdmCommandCode.FirmwareUpdate);
                                    List<CommandContentV1> extendedCommands = new List<CommandContentV1>();
                                    if (otherCommands?.Count() > 0)
                                        extendedCommands.AddRange(otherCommands);

                                    extendedCommands.Add(new CommandContentV1() { Code = MdmCommandCode.FirmwareUpdate, Raw = commandContent.SerializeAsJson(UnitOfWork.Context) });

                                    WorkOrderDeviceReprogrammingGasContentExtendedV1 content = (WorkOrderDeviceReprogrammingGasContentExtendedV1)woContent;
                                    content.Commands = extendedCommands;

                                    wo.ExternalContent.Request.Content.Raw = content.SerializeAsJson(UnitOfWork.Context);
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }
        }


        private void FillWithSupplyAndDeviceIdIfNeeded(InternalWorkOrderV1 wo)
        {
            try
            {
                if (wo.SupplyPointId.IsNullOrWhiteSpace() || (wo.DeviceId.IsNullOrWhiteSpace() && wo.Code != MdmWorkOrderCode.Installation && wo.Code != MdmWorkOrderCode.EmergencyInstallation))
                {
                    switch (wo.Code)
                    {
                        case MdmWorkOrderCode.Installation:
                        case MdmWorkOrderCode.EmergencyInstallation:
                            {
                                if (wo.SupplyPointId.IsNullOrWhiteSpace())
                                {
                                    FillWithSupplyId(wo);
                                }
                            }
                            break;
                        case MdmWorkOrderCode.EmergencySubstitution:
                        case MdmWorkOrderCode.UnplannedSubstitution:
                            {
                                if (wo.DeviceId.IsNullOrWhiteSpace())
                                    FillWithDeviceId(wo);
                                if (wo.SupplyPointId.IsNullOrWhiteSpace())
                                    FillWithSupplyId(wo);
                            }
                            break;
                        case MdmWorkOrderCode.HesUpdate:
                            {
                                object woContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                                if (woContent is WorkOrderHesUpdateElectricContentExtendedV1)
                                {
                                    var commandCode = ((WorkOrderHesUpdateElectricContentExtendedV1)woContent).Command?.Code;
                                    if (commandCode != MdmCommandCode.RemoveDeviceFromHes)
                                    {
                                        FillWithSupplyAndDeviceId(wo);
                                    }
                                    else
                                    {
                                        if (wo.SupplyPointId.IsNullOrWhiteSpace())
                                        {
                                            FillWithSupplyId(wo);
                                        }
                                    }
                                }
                            }
                            break;
                        default:
                            {
                                FillWithSupplyAndDeviceId(wo);
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }
        }

        private void FillWithSupplyAndDeviceId(InternalWorkOrderV1 wo)
        {
            var supplyPointMeter = _repoSupplyPointMeters.LoadForInternal(wo.Service, wo.Company.Id, wo.SupplyPointCode, wo.DeviceSerialNumber);

            if (supplyPointMeter != null)
            {
                wo.SupplyPointId = supplyPointMeter.SupplyPointId;
                wo.DeviceId = supplyPointMeter.MeterId;
            }

            if (wo.SupplyPointId.IsNullOrEmpty() && wo.DeviceId.IsNullOrEmpty())
            {
                string validationErrorCode = UnableToRetrieveSupplyPointMeterInfoValidationErrorCode;
                UnitOfWork.Logger.WriteError($"{validationErrorCode} - Unable to retrieve supply point meter info for code {wo.SupplyPointCode} and serial number {wo.DeviceSerialNumber} of work order ({wo.CleanId}).");
                wo.TemporaryMasterfilesIdValidationErrorCode = validationErrorCode;
            }
            else
            {
                if (wo.SupplyPointId.IsNullOrEmpty())
                {
                    string validationErrorCode = UnableToRetrieveSupplyPointFromSupplyPointMeterInfoValidationErrorCode;
                    UnitOfWork.Logger.WriteError($"{validationErrorCode} - Unable to retrieve supply point for code {wo.SupplyPointCode} with installed meter serial number {wo.DeviceSerialNumber} of work order ({wo.CleanId}).");
                    wo.TemporaryMasterfilesIdValidationErrorCode = validationErrorCode;
                }

                if (wo.DeviceId.IsNullOrEmpty())
                {
                    string validationErrorCode = UnableToRetrieveMeterFromSupplyPointMeterInfoValidationErrorCode;
                    UnitOfWork.Logger.WriteError($"{validationErrorCode} - Unable to retrieve installed meter serial number {wo.DeviceSerialNumber} on supply point code {wo.SupplyPointCode} of work order ({wo.CleanId}).");
                    wo.TemporaryMasterfilesIdValidationErrorCode = validationErrorCode;
                }
            }
        }

        private void FillWithSupplyId(InternalWorkOrderV1 wo)
        {
            SupplyPointMainInfoV1 supplyPoint = _repoSupplyPoints.LoadByCode(wo.SupplyPointCode);

            if (supplyPoint != null)
            {
                wo.SupplyPointId = supplyPoint.Id;
            }

            if (wo.SupplyPointId.IsNullOrEmpty())
            {
                string validationErrorCode = UnableToRetrieveSupplyPointValidationErrorCode;
                UnitOfWork.Logger.WriteError($"{validationErrorCode} - Unable to retrieve supply point for code {wo.SupplyPointCode} of work order ({wo.CleanId}).");
                wo.TemporaryMasterfilesIdValidationErrorCode = validationErrorCode;
            }
        }

        private void FillWithDeviceId(InternalWorkOrderV1 wo)
        {
            var serialNumberFilter = new TrnStringFilter(wo.DeviceSerialNumber);
            var meters = UnitOfWork.Masterfiles.SearchByExternalIdentifier(wo.Service, wo.Company.Id, serialNumberFilter, null, new TrnSearchSettingsV1() { MaxItems = 2 }) ?? new List<WarehouseDeviceV1>();

            if (meters.Count() == 1)
                wo.DeviceId = meters.First().Id;
            else
            {
                if (meters.Count() == 0)
                {
                    string validationErrorCode = UnableToRetrieveWarehouseMeterValidationErrorCode;
                    UnitOfWork.Logger.WriteError($"{validationErrorCode} - Unable to retrieve warehouse meter info for serial number {wo.DeviceSerialNumber} of work order ({wo.CleanId}).");
                    wo.TemporaryMasterfilesIdValidationErrorCode = validationErrorCode;
                }
                else
                {
                    string validationErrorCode = UnableToRetrieveUniquelyWarehouseMeterValidationErrorCode;
                    UnitOfWork.Logger.WriteError($"{validationErrorCode} - Unable to retrieve uniquely warehouse meter info for serial number {wo.DeviceSerialNumber} of work order ({wo.CleanId}).");
                    wo.TemporaryMasterfilesIdValidationErrorCode = validationErrorCode;
                }
            }
        }

        private InternalWorkOrderV1 EnqueueWorkForceWorkOrder(CompanyV1 company, WorkOrderRequestV1 request, string massiveWorkOrderId, string supplyPointId, string deviceId, MdmWorkOrderFlow flow)
        {
            try
            {
                InternalWorkOrderV1 iwo = InitializeNewWorkOrder(company, request, massiveWorkOrderId, supplyPointId, deviceId, flow);

                InternalWorkOrderV1 createdWo = null;

                if (flow == MdmWorkOrderFlow.Standard)
                {
                    iwo = ApplyValidationToWorkOrderInRequestMacroPhase(iwo);

                    if (iwo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed)
                    {
                        throw new TrnWrongParameterException(UnitOfWork.Resources, iwo.FailureInfo?.Message, iwo.FailureInfo?.Message, MdmProperty.Request.ToKvp());
                    }

                    bool? workForceDataHasKeys = null;
                    DeviceSecurityKeysSearchOutcomeV1 KeysSearchOutcome = null;

                    if (!request.WorkForceDataRequired.HasValue || (request.WorkForceDataRequired.HasValue && request.WorkForceDataRequired.Value))
                    {
                        var internalWorkForceOrder = BuildWorkForceOrder(iwo?.Id, iwo?.Company?.Id, request);
                        workForceDataHasKeys = internalWorkForceOrder?.HasKeys;
                        iwo.SetExternalContent(internalWorkForceOrder?.WorkOrder, workForceDataHasKeys);

                        if (workForceDataHasKeys.HasValue)
                            KeysSearchOutcome = internalWorkForceOrder.KeysSearchOutcome;
                    }

                    FillWorkOrderHavingDefaultCommands(iwo);

                    createdWo = _repoWorkOrders.Create(iwo);

                    try
                    {
                        CreateDefaultWorkOrderCommands(createdWo);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Unable to create default commands for Work order ({createdWo.CleanId})");
                    };

                    var logRequestReceived = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestReceived, null, createdWo.Id, DateTime.Now, null, createdWo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, true, null, createdWo.GetOperatorDescriptionOrDefault());
                    SafeCreateLogIfAllowed(logRequestReceived, createdWo);

                    var logRequestValidated = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestValidated, null, createdWo.Id, DateTime.Now, null, createdWo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, true, null, null);
                    SafeCreateLogIfAllowed(logRequestValidated, createdWo);

                    if (KeysSearchOutcome != null)
                    {
                        bool result = workForceDataHasKeys.HasValue ? workForceDataHasKeys.Value : KeysSearchOutcome.Result;
                        WorkOrderFailureInfoV1 failureInfo = null;
                        if (!result)
                        {
                            failureInfo = new WorkOrderFailureInfoV1()
                            {
                                Code = MdmWorkOrderErrorCode.NoDataRetrieved,
                                Message = KeysSearchOutcome.FailureInfo?.Message,
                            };
                        }
                        var logDeviceSecurityKeysSearch = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.SecurityKeysGeneration, createdWo.Id, DateTime.Now, MdmWorkOrderSoftwareCode.Tamm, null, workForceDataHasKeys.HasValue ? workForceDataHasKeys.Value : false, failureInfo, null);
                        SafeCreateLogIfAllowed(logDeviceSecurityKeysSearch, createdWo);
                    }
                }
                else
                {
                    createdWo = _repoWorkOrders.Create(iwo);

                    var logRequestReceived = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestReceived, null, createdWo.Id, DateTime.Now, null, createdWo.ErpCode, MdmWorkOrderSoftwareCode.Tamm, true, null, createdWo.GetOperatorDescriptionOrDefault());
                    SafeCreateLogIfAllowed(logRequestReceived, createdWo);
                }

                return createdWo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        private InternalWorkOrderV1 EnqueueRemoteWorkOrder(CompanyV1 company, WorkOrderRequestV1 request, string massiveWorkOrderId, string supplyPointId, string deviceId, bool mustImmediatelyProcess, MdmWorkOrderFlow flow)
        {
            try
            {
                InternalWorkOrderV1 wo = InitializeNewWorkOrder(company, request, massiveWorkOrderId, supplyPointId, deviceId, flow);

                var createdWo = _repoWorkOrders.Create(wo);

                var logItem = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestReceived, null, createdWo.Id, DateTime.Now, null, request.ErpCode, MdmWorkOrderSoftwareCode.Tamm, true, null, createdWo.GetOperatorDescriptionOrDefault());
                SafeCreateLogIfAllowed(logItem, createdWo);

                if (mustImmediatelyProcess)
                {
                    createdWo = ProcessWorkOrderInRequestMacroPhase(createdWo);

                    if (createdWo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed)
                    {
                        throw new TrnWrongParameterException(UnitOfWork.Resources, createdWo.FailureInfo?.Message, createdWo.FailureInfo?.Message, MdmProperty.Request.ToKvp());
                    }
                }

                return createdWo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private byte[] CreateWorkForceData(WfmWorkOrderRequestV1 request)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromWfmWorkOrder(request);

                Validate(request, company.Id);

                byte[] workForceData = BuildWorkForceData(null, company.Id, request);

                return workForceData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private CompanyV1 SafeCompanySearchFromExternalId(string externalCompanyCode)
        {
            CompanyV1 company = null;

            try
            {
                CompanyV1Filters filters = new CompanyV1Filters() { ExternalId = new TrnStringArrayFilter(externalCompanyCode) { Mode = TrnFilterMode.Equal } };
                TrnSearchSettingsV1 settings = new TrnSearchSettingsV1() { MaxItems = 1 };
                company = _repoCompanies.Search(filters, settings).FirstOrDefault();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to search Company from External code {externalCompanyCode}");
            }

            return company;
        }

        private InternalWorkOrderV1 UpdateWorkOrderStatus(InternalWorkOrderV1 iwo, WorkOrderActionRequestV1 actionRequest)
        {
            try
            {
                var content = actionRequest.Content.Raw.DeserializeJson<WorkOrderUpdateStatusActionContentV1>(UnitOfWork.Context);

                switch (content.Status)
                {
                    case MdmWorkOrderRequestedStatus.Cancel:
                    case MdmWorkOrderRequestedStatus.Canceled:
                        {
                            iwo = CancelWorkOrderOrThrow(iwo, content);
                        }
                        break;
                    default:
                        //Nothing to do yet
                        break;
                }

                return iwo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Work order ExternalId {iwo.ExternalId} - RequestId {iwo.RequestId}: {ex.Message}", WorkOrderLogTags.Cancellation, iwo.CleanId);
                throw;
            }
        }

        private InternalWorkOrderV1 FinalizeWorkOrder(InternalWorkOrderV1 iwo, WorkOrderActionRequestV1 actionRequest)
        {
            try
            {
                string logPrefix = $"Finalize work force order (Clean Id: {iwo.CleanId}): ";

                bool canFinalize = iwo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce && iwo.Flow == MdmWorkOrderFlow.Standard && iwo.Status != MdmWorkOrderStatus.Completed;

                if (!canFinalize)
                    throw new TrnInvalidOperationException($"Cannot finalize a completed work order (Id: {iwo.Id}, ExternalId: {iwo.ExternalId}, RequestId: {iwo.RequestId}, Flow: {iwo.Flow})");

                if (iwo.ExternalContent?.Finalize != null && iwo.ExternalContent?.Finalize?.Outcome != null)
                {
                    //E' un Odl già consuntivato, per prevenire bug a cascata e loop del client restituisco esito positivo senza fare niente
                    UnitOfWork.Logger.WriteInfo($"{logPrefix} already finalized, nothing to do!");
                    return iwo;
                }

                bool applyDueDateRecalculationStrategy = iwo.Status != MdmWorkOrderStatus.New && iwo.Status != MdmWorkOrderStatus.InProgress;

                var content = actionRequest.Content.Raw.DeserializeJson<WorkOrderFinalizeActionContentV1>(UnitOfWork.Context);

                if (content.WorkForceResult == null)
                    UnitOfWork.Logger.WriteError($"{logPrefix} no work force data received.");

                var remoteCommands = GetAllRemoteCommandCodesForWorkForceWorkOrder();

                var receivedOutcomeInfo = new List<InternalReceivedOutcomeCommandInfoV1>();

                var commands = _repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1() { });

                if (commands?.Count() == 0)
                {
                    //Recovery dei comandi e dello stato del processo
                    CreateDefaultWorkOrderCommands(iwo);

                    FillDataForInProgressWorkOrder(iwo);

                    _repoWorkOrders.UpdateStatusInfo(iwo.Id, iwo.Status, iwo.RequestStatus, iwo.ExecutionStatus, iwo.CommunicationStatus);

                    commands = _repoCommands.SearchForWorkOrder(iwo.Id, new TrnSearchSettingsV1() { });
                }

                commands = commands ?? new List<InternalCommandV1>();

                foreach (var command in commands)
                {
                    try
                    {
                        if (remoteCommands.Contains(command.Code))
                            continue;

                        string deviceSerialNumber = null;

                        DateTime? deviceInstallationDate = null;
                        DateTime? deviceRemovalDate = null;
                        string removedSerialNumber = null;

                        switch (command.Code)
                        {
                            case MdmCommandCode.Installation:
                                {
                                    deviceSerialNumber = content.InstalledDeviceSerialNumber;
                                    deviceInstallationDate = content.DeviceInstallationDate;
                                }
                                break;
                            case MdmCommandCode.Removal:
                                {
                                    deviceSerialNumber = content.RemovedDeviceSerialNumber.IfNullOrWhiteSpace(() => iwo.DeviceSerialNumber);
                                    removedSerialNumber = deviceSerialNumber;
                                    deviceRemovalDate = content.DeviceRemovalDate;
                                }
                                break;
                            default:
                                {
                                    deviceSerialNumber = iwo.DeviceSerialNumber;
                                }
                                break;
                        }

                        var tammMobileOutcome = content.GetTammMobileActivityOutcomeOrDefault(command.Code, UnitOfWork.Context);
                        var readings = ExtractCommandReadingsFromWorkOrderFinalizeActionContent(content, iwo.Service, deviceSerialNumber, command.Code, UnitOfWork.Context);

                        var workForceResult = new WorkForceCommandOutcomeContentV1()
                        {
                            TammMobileOutcome = tammMobileOutcome,
                            Readings = readings,
                            Result = content.Outcome.Value,
                            SerialNumber = deviceSerialNumber,
                            Note = content.Note,
                            ExecutionDate = content.FinalizeDate,
                            DeviceInstallationDate = deviceInstallationDate,
                            DeviceRemovalDate = deviceRemovalDate,
                            RemovedSerialNumber = deviceSerialNumber,
                        };

                        var outcomeInfo = new InternalReceivedOutcomeCommandInfoV1()
                        {
                            Id = command.Id,
                            Content = new CommandOutcomeContentV1()
                            {
                                Raw = workForceResult.SerializeAsJson(UnitOfWork.Context),
                                Source = MdmCommandOutcomeSource.WorkForceFinalize,
                            },
                            Date = DateTime.Now,
                        };

                        receivedOutcomeInfo.Add(outcomeInfo);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError($"{logPrefix} unable to create work force command outcome for content ({content.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}).  Error: {ex.Message}");
                    }
                }

                iwo.SetExternalContent(content, DateTime.Now);

                if (applyDueDateRecalculationStrategy)
                {
                    FillDataForDueDateRecalculationStrategy(iwo);

                    UnitOfWork.Logger.WriteDebug($"{logPrefix} apply due date recalculation strategy (new date: {iwo.DueDate})");
                }

                UnitOfWork.Transactional(inTransaction =>
                {
                    if (!applyDueDateRecalculationStrategy)
                        _repoWorkOrders.UpdateExternalContent(iwo.Id, iwo.ExternalContent);
                    else
                    {
                        _repoWorkOrders.UpdateForDueDateWorkForceOrderRecalculationStrategy(iwo.Id, iwo.Status, iwo.ExecutionStatus, iwo.CommunicationStatus, iwo.DueDate.Value, iwo.ExternalContent);
                    }

                    foreach (var outcomeInfo in receivedOutcomeInfo)
                        _repoCommands.ForceUpdateOutcomeReceivedInfo(outcomeInfo.Id, outcomeInfo.Date, outcomeInfo.Content);
                });

                if (applyDueDateRecalculationStrategy)
                {
                    //Non è essenziale, liberiamo più velocemente la transazione
                    var dueDateRecalculationLog = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.WorkOrderDueDateUpdate, iwo.Id, DateTime.Now, iwo.ErpCode, null, true, null, MdmConstants.MdmOperatorDescription);
                    SafeCreateLogIfAllowed(dueDateRecalculationLog, iwo);
                }

                return iwo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void FillDataForDueDateRecalculationStrategy(InternalWorkOrderV1 iwo)
        {
            iwo.SetStatus(MdmWorkOrderStatus.InProgress);
            iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.InProgress);
            iwo.SetCommunicationStatus(MdmWorkOrderMacroPhaseStatus.Disabled);
            iwo.DueDate = DateTime.Now.AddDays(MdmConstants.TotalDaysForWorkForceOrderDueDateRecalculation);
            iwo.EndDate = null;
            iwo.FailureInfo = null;
        }

        private void FillWorkOrderHavingDefaultCommands(InternalWorkOrderV1 iwo)
        {
            iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.New);
            iwo.SetStatus(MdmWorkOrderStatus.InProgress);
        }

        private void FillDataReadingWorkOrderHavingReadingsInStorage(InternalWorkOrderV1 iwo)
        {
            iwo.SetExecutionStatus(MdmWorkOrderMacroPhaseStatus.Disabled);
            iwo.SetStatus(MdmWorkOrderStatus.InProgress);
            iwo.SetCommunicationStatusIfApplicable(MdmWorkOrderMacroPhaseStatus.New);
        }

        private void CreateDefaultWorkOrderCommands(InternalWorkOrderV1 iwo)
        {
            var defaultWoSettings = _repoSwSettings.SearchForCompanyDefaultWorkOrderCommandSettings(iwo.Company.Id);
            var hesPlugin = GetHesPluginForWorkOrder(iwo.Code, iwo.Company?.Id, iwo.DeviceSerialNumber);

            List<InternalCommandV1> commands = BuildDefaultWorkOrderCommands(iwo, defaultWoSettings, hesPlugin);
            if (commands?.Count > 0)
            {
                foreach (var command in commands)
                {
                    ApplyDefaultStatusToBuiltCommandIfAllowed(command, iwo.ExecutionMode, iwo.Flow);

                    try
                    {
                        var createdCommand = _repoCommands.Create(command);

                        UnitOfWork.Logger.WriteDebug($"Create new command ({createdCommand?.CleanId ?? command?.CleanId}) in ({createdCommand?.Status ?? command?.Status}) status");
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error while create defaul command for work order {iwo.CleanId}");

                        ThrowIfNotFoundWorkOrderCommand(iwo, command?.Code);
                    }
                }
            }
            else
                throw new TrnResourceNotFoundException(UnitOfWork.Resources, "Work order without default commands");
        }

        private void ThrowIfNotFoundWorkOrderCommand(InternalWorkOrderV1 iwo, string commandCode)
        {
            var cmdFilters = new InternalCommandV1Filters()
            {
                Code = new TrnStringArrayFilter(commandCode),
                WorkOrderId = new TrnStringFilter(iwo.Id),
            };
            var items = _repoCommands.Search(cmdFilters, new TrnSearchSettingsV1() { MaxItems = 1 });
            if (items.IsNullOrEmpty())
                throw new TrnResourceNotFoundException(UnitOfWork.Resources, $"Not found command code {commandCode} for work order id {iwo.CleanId}");
        }

        private void ApplyDefaultStatusToBuiltCommandIfAllowed(InternalCommandV1 command, MdmWorkOrderExecutionMode executionMode, MdmWorkOrderFlow flow)
        {
            if (command.Status != MdmCommandStatus.Failed)
            {
                if (executionMode == MdmWorkOrderExecutionMode.Remote)
                    command.Status = MdmCommandStatus.New;
                else
                {
                    if (flow == MdmWorkOrderFlow.ExternalHes)
                        command.Status = MdmCommandStatus.New;
                    else
                        command.Status = MdmCommandStatus.Pending;
                }
            }
        }

        private bool HasAppliedSpecialStrategyForDataReadingWorkOrderHavingReadingsInStorage(InternalWorkOrderV1 iwo)
        {
            bool hasAppliedStrategy = false;

            if (iwo.Code == MdmWorkOrderCode.DataReading && iwo.ExecutionMode == MdmWorkOrderExecutionMode.Remote)
            {
                string executionStrategyCode = ExtractExecutionStrategyCode(iwo);

                if (executionStrategyCode == MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault)
                {
                    var readingFilters = BuildReadingFiltersForDataReadingWorkOrder(iwo);

                    bool hasReadingsInStorage = HasReadingsInStorageForDataReadingWorkOrder(iwo, readingFilters);

                    if (hasReadingsInStorage)
                    {
                        UnitOfWork.Logger.WriteDebug($"Found readings in storage for work order ({iwo.CleanId}): skip to communication macrophase if allowed");

                        FillDataReadingWorkOrderHavingReadingsInStorage(iwo);

                        hasAppliedStrategy = true;
                    }
                }
            }

            return hasAppliedStrategy;
        }

        private MdmWorkOrderFlow GetFlow(string companyId, MdmWorkOrderExecutionMode executionMode, string source)
        {
            if (companyId.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            switch (source)
            {
                case MdmWorkOrderSoftwareCode.HesGeneric:
                    {
                        bool isRetiErpMode = UnitOfWork.Framework.IsRetiErpMode(companyId);
                        var flow = isRetiErpMode ? MdmWorkOrderFlow.Reti : MdmWorkOrderFlow.Standard;
                        return flow;
                    }

                default:
                    {
                        if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
                        {
                            var externalWfmHesEnabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, WfmByExternalHesModuleCodes);
                            var flow = externalWfmHesEnabledModules.IsNullOrEmpty() ? MdmWorkOrderFlow.Standard : MdmWorkOrderFlow.ExternalHes;
                            return flow;
                        }
                        else
                        {
                            var flow = MdmWorkOrderFlow.Standard;
                            return flow;
                        }
                    }
            }
        }

        private MdmHesPluginKind? GetHesPluginForWorkOrder(string code, string companyId, string deviceSerialNumber)
        {
            MdmHesPluginKind? hesPlugin = null;

            var supportedPlugins = code.GetSupportedHesPluginsForWorkOrder();

            if (supportedPlugins != null && supportedPlugins.Count() == 1)
                hesPlugin = supportedPlugins.First();
            else
            {
                if (!supportedPlugins.IsNullOrEmpty() && !supportedPlugins.Contains(MdmHesPluginKind.Terranova))
                {
                    var plugins = _repoPlugins.Search(new InternalHesPluginV1Filters() { CompanyId = new TrnStringArrayFilter(companyId), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(supportedPlugins.ToArray()) });
                    if (plugins != null && plugins.Count() == 1)
                        hesPlugin = plugins.First().Kind;
                }

                if (!hesPlugin.HasValue)
                {
                    var plugin = LoadPluginByDeviceSerialNumberOrSupplyPointCodeOrCompanyDefault(deviceSerialNumber, null, companyId);
                    if (plugin != null)
                        hesPlugin = plugin.Kind;
                }
            }

            return hesPlugin;
        }

        private MdmHesPluginKind? GetHesPluginByDefaultRulesOrEnabledModuleCodes(string code, string companyId)
        {
            MdmHesPluginKind? hesPlugin = null;

            if (!code.IsNullOrWhiteSpace() && !companyId.IsNullOrWhiteSpace())
            {
                var supportedPlugins = code.GetSupportedHesPluginsForWorkOrder();

                if (supportedPlugins != null && supportedPlugins.Count() == 1)
                    hesPlugin = supportedPlugins.First();
                else
                {
                    var toVerifyModules = new List<string>();

                    if (supportedPlugins.Contains(MdmHesPluginKind.EnelTwoBeat))
                        toVerifyModules.AddRange(EnelTwoBeatWorkOrdersManagementModuleCodes);

                    if (supportedPlugins.Contains(MdmHesPluginKind.Atlantica))
                        toVerifyModules.AddRange(AtlanticaWorkOrdersManagementModuleCodes);

                    if (supportedPlugins.Contains(MdmHesPluginKind.Zecca))
                        toVerifyModules.AddRange(ZeccaWorkOrdersManagementModuleCodes);

                    if (supportedPlugins.Contains(MdmHesPluginKind.IBM))
                        toVerifyModules.AddRange(IBMWorkOrdersManagementModuleCodes);

                    var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, toVerifyModules.ToArray());

                    var enabledPluginsByModules = new List<MdmHesPluginKind>();

                    if (enabledModules.Any(x => EnelTwoBeatWorkOrdersManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.EnelTwoBeat);

                    if (enabledModules.Any(x => AtlanticaWorkOrdersManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.Atlantica);

                    if (enabledModules.Any(x => ZeccaWorkOrdersManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.Zecca);

                    if (enabledModules.Any(x => IBMWorkOrdersManagementModuleCodes.Contains(x)))
                        enabledPluginsByModules.Add(MdmHesPluginKind.IBM);

                    if (enabledPluginsByModules.Count == 1)
                        hesPlugin = enabledPluginsByModules.First();
                }
            }

            return hesPlugin;
        }
    }
}
