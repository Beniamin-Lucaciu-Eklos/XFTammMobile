using Microsoft.AspNet.SignalR;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;
using Terranova.WebApi;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOrders
{
    public class MassiveWorkForceDataReadingOrderV1Service : MdmV1Service<IMdmUnitOfWork>, IMassiveWorkForceDataReadingOrderV1Service
    {
        private readonly IMassiveWorkForceDataReadingOrderV1DbRepository _repo;
        private readonly IReadingRawDataV1Repository _repoReadingRawData;

        public MassiveWorkForceDataReadingOrderV1Service(IMassiveWorkForceDataReadingOrderV1DbRepository repo, IReadingRawDataV1Repository repoReadingRawData)
        {
            _repo = repo;
            _repoReadingRawData = repoReadingRawData;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
        }

        public WebMassiveWorkForceDataReadingOrderRequestV1 Enqueue(WebMassiveWorkForceDataReadingOrderRequestV1 request, string TAMMPluginCode, UploadedUserFileInfoV1 uploadFileInfo, string requestOperatorId)
        {
            try
            {
                ValidateRequest(request);

                if (UnitOfWork.Framework.SearchForEnabledModuleCodes(request.CompanyId,
                    MdmSwSettingConstants.ModuleCodeForMassiveWorkForceOrderDataReading,
                    MdmSwSettingConstants.ModuleCodeForMassiveWorkForceOrderDataReadingByOEM).Count == 0)
                {
                    UnitOfWork.Framework.ThrowForAbsenceOfModule("T-HMMP001, T-HMMP001O");
                }


                WebMassiveWorkForceDataReadingOrderRequestV1 dataReadingOrderRequest;

                bool createAsyncReport = true;

                if (request.Id.IsNullOrEmpty())
                {
                    dataReadingOrderRequest = _repo.Create(request);
                }
                else
                {
                    var loadedItem = _repo.Load(request.Id);

                    if (loadedItem != null && loadedItem.Status.Value == MdmMassiveWorkForceDataReadingOrderStatus.Assigned)
                    {
                        dataReadingOrderRequest = _repo.Update(request);
                        createAsyncReport = loadedItem.FileId != request.FileId;
                    }
                    else
                    {
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(request.Id));
                    }
                }

                if (createAsyncReport)
                {
                    UnitOfWork.Framework.EnqueueSoftwareMassiveOperation
                    (
                        TAMMPluginCode,
                        TrnOperationKind.Import,
                        TrnOperationTarget.NewData,
                        uploadFileInfo,
                        MdmOperationDataType.WorkForceDataReading,
                        request.Service,
                        UnitOfWork.Context.User.Id,
                        requestOperatorId,
                        new MassiveWorkForceDataReadingOrderEntities
                        {
                            MassiveWorkForceDataReadingId = dataReadingOrderRequest.Id
                        }
                    );
                }

                return dataReadingOrderRequest;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoV1 ChangeMassiveOperationState(InternalSwMassiveOperationInfoV1 massiveOperation)
        {
            try
            {
                var massiveWorkforceDataReading = _repo.Load(massiveOperation);

                if (massiveWorkforceDataReading?.Status?.Value == MdmMassiveWorkForceDataReadingOrderStatus.New)
                {
                    _repo.ChangeMassiveOperationState(massiveWorkforceDataReading, UnitOfWork.Context.User.OperatorDescription);
                }
                else
                {
                    throw new TrnDataOperationException("Massive work force data reading not in New status");
                }

                massiveOperation.Status = TrnOperationStatus.ProcessedWithSuccess;

                return massiveOperation;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoImportItemV1 ImportMassiveOperationItem(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            try
            {
                if (massiveOperation != null && !massiveOperation.Id.IsNullOrEmpty())
                {
                    var massiveWorkforceDataReading = _repo.Load(massiveOperation);
                    if (massiveWorkforceDataReading?.Status?.Value == MdmMassiveWorkForceDataReadingOrderStatus.New)
                    {
                        _repo.ElaborateMassiveOperationItem(massiveWorkforceDataReading, UnitOfWork.Context.User.OperatorDescription, massiveOperationItem);
                    }
                    else
                    {
                        throw new TrnDataOperationException($"Massive work force data reading not in {MdmMassiveWorkForceDataReadingOrderStatus.New.Wrap(UnitOfWork.Context).Description} status");
                    }
                }
                else
                {
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);
                }

                massiveOperationItem.Status = MdmMassiveOperationImportDataFileStatusKind.Completed;

                return massiveOperationItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebMassiveWorkForceDataReadingOrderExtendedV1 Load(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                var dto = _repo.Load(id);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                WebMassiveWorkForceDataReadingOrderExtendedV1 item = Load(id, settings);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWebApi(MassiveWorkForceDataReadingOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WebMassiveWorkForceDataReadingOrderV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WebMassiveWorkForceDataReadingOrderV1> Search(MassiveWorkForceDataReadingOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateWorkForceOrderSearchFilters(filters);

                List<WebMassiveWorkForceDataReadingOrderV1> dto = _repo.Search(filters, settings);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(TrnConstraints constraints, MassiveWorkForceDataReadingOrderV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WebMassiveWorkForceDataReadingOrderV1> items = Search(filters, settings);
                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForTemporaryRequestsForWebApi(string fileId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (string.IsNullOrEmpty(fileId))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.FileId);

                IEnumerable<WorkForceDataReadingOrderRequestV1> items = SearchForTemporaryRequests(fileId, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WorkForceDataReadingOrderRequestV1> SearchForTemporaryRequests(string fileId, TrnSearchSettingsV1 settings)
        {
            try
            {
                UserFileV1 file = UnitOfWork.Framework.LoadUserFile(fileId);

                var importedFileRows = SwMassiveOperationV1Helper.ImportedFileReader(file);

                var outcome = new List<WorkForceDataReadingOrderRequestV1>();

                foreach (var row in importedFileRows)
                {
                    outcome.Add(
                        new WorkForceDataReadingOrderRequestV1
                        {
                            DeviceSecurityKey = row.Value[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSecurityKey].Value.ToString(),
                            PositionAddress = row.Value[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionAddress].Value.ToString(),
                            DeviceSerialNumber = row.Value[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSerialNumber].Value.ToString(),
                            PositionMunicipality = row.Value[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionMunicipality].Value.ToString(),
                            SupplyPointCode = row.Value[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.SupplyPointCode].Value.ToString()
                        });
                }

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WebMassiveWorkForceDataReadingOrderV1> UpdateForWebApi(WebMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Id))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RequestId);

                var updatedItem = Update(request).AsCompleted();
                return updatedItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WebMassiveWorkForceDataReadingOrderV1 Update(WebMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            try
            {
                ValidateUpdate(request);

                var dto = _repo.Update(request);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchRequestsForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                IEnumerable<WorkForceDataReadingOrderRequestV1> items = SearchRequests(id, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<WorkForceDataReadingOrderRequestV1> SearchRequests(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WorkForceDataReadingOrderRequestV1> items = _repo.SearchRequests(id);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchOutcomesForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                IEnumerable<WorkForceDataReadingOrderOutcomeV1> items = SearchOutcomes(id, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<WorkForceDataReadingOrderOutcomeV1> SearchOutcomes(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WorkForceDataReadingOrderOutcomeV1> items = _repo.SearchOutcomes(id);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(TrnConstraints constraints)
        {
        }

        public void ValidateSearchFilters(MassiveWorkForceDataReadingOrderV1Filters filters)
        {
            try
            {
                ValidateWorkForceOrderSearchFilters(filters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateUpdate(WebMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (!request.Action.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Action);

            if (request.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!request.Status.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Status);
        }

        public void ValidateRequest(WebMassiveWorkForceDataReadingOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (request.CompanyId.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (!request.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (request.FileId.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.FileId);
        }

        public void ValidateWorkForceOrderSearchFilters(MassiveWorkForceDataReadingOrderV1Filters filters)
        {
            filters.ExternalId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ExternalCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Service?.Validate(TrnFilterMode.Equal);
            filters.CreationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.WorkForceOperatorId?.Validate(TrnFilterMode.Equal);
            filters.DueDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.WorkForceExecutionDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.WorkForceOperatorNote?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.RequestOperatorNote?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Id?.Validate(TrnFilterMode.Equal);
        }

        #region tammmobile

        public List<WfmMassiveWorkForceDataReadingOrderV1> SearchMassiveWorkForceDataReadingOrderAssigned(string operatorId, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = _repo.SearchMassiveWorkForceDataReadingOrderAssigned(operatorId, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchMassiveWorkForceDataReadingOrderAssignedForApi(string operatorId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (string.IsNullOrEmpty(operatorId))
                    throw new NotImplementedException();

                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WfmMassiveWorkForceDataReadingOrderV1> items = SearchMassiveWorkForceDataReadingOrderAssigned(operatorId, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> DownloadWorkForceDataReadingOrderForApi(string operatorId, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (string.IsNullOrEmpty(operatorId))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperatorId);

                if (string.IsNullOrEmpty(id))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WfmWorkForceDataReadingOrderV1> items = DownloadWorkForceDataReadingOrder(operatorId, id, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WfmWorkForceDataReadingOrderV1> DownloadWorkForceDataReadingOrder(string operatorId, string id, TrnSearchSettingsV1 settings)
        {
                var dto = _repo.Load(id);

                List<WfmWorkForceDataReadingOrderV1> outcome;
                if (dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.Assigned |
                      dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld)
                {
                    outcome = _repo.DownloadWorkForceDataReadingOrder(operatorId, id, settings);
                }
                else
                {
                    throw new TrnDataOperationException($@"Massive work force data reading not in status '{MdmMassiveWorkForceDataReadingOrderStatus.Assigned.ToString()}' or '{MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld.ToString()}': current status '{dto.Status.Value}'");
                }

                return outcome;
        }

        public TrnDataOutcome<WfmMassiveWorkForceDataReadingOrderV1> UpdateWorkForceDataReadingOrderForApi(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Id))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                WfmMassiveWorkForceDataReadingOrderV1 dto = UpdateWorkForceDataReadingOrder(request);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WfmMassiveWorkForceDataReadingOrderV1 UpdateWorkForceDataReadingOrder(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request)
        {
            try
            {
                var dto = _repo.LoadForceDataReadingOrder(request);

                ValidateUpdateWorkForceDataReadingOrder(request, dto);

                switch (request.Action)
                {
                    case MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus:
                        UpdateWorkForceDataReadingOrder_UpdateStatus(request, dto);
                        break;

                    case MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders:
                        UpdateWorkForceDataReadingOrder_UpdateDownloadedOrders(request, dto);
                        break;

                    case MdmMassiveWorkForceDataReadingOrderActionKind.Finalize:
                        UpdateWorkForceDataReadingOrder_OutcomeReceived(request, dto);
                        break;

                }

                dto = _repo.LoadForceDataReadingOrder(request);
                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void UpdateWorkForceDataReadingOrder_UpdateStatus(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            switch (request.Status.Value)
            {
                case MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld:

                    if (dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.Assigned |
                        dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld)
                    {
                        _repo.UpdateWorkForceDataReadingOrder_UpdateStatus(request, dto);
                    }
                    else
                    {
                        throw new TrnDataOperationException($@"Massive work force data reading not in status '{MdmMassiveWorkForceDataReadingOrderStatus.Assigned.ToString()}' or '{MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld.ToString()}': current status '{dto.Status.Value}'");
                    }
                    break;

                case MdmMassiveWorkForceDataReadingOrderRequestedStatus.Cancel:
                    UpdateWorkForceDataReadingOrder_UpdateStatus_Cancel(request, dto);
                    break;
            }
        }

        private void UpdateWorkForceDataReadingOrder_UpdateStatus_Cancel(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            switch (dto.Status.Value)
            {
                case MdmMassiveWorkForceDataReadingOrderStatus.New:
                case MdmMassiveWorkForceDataReadingOrderStatus.Assigned:
                case MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld:
                case MdmMassiveWorkForceDataReadingOrderStatus.DownloadedOnHandheld:
                case MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome:
                case MdmMassiveWorkForceDataReadingOrderStatus.OutcomeReceived:
                    _repo.UpdateWorkForceDataReadingOrder_UpdateStatus_Cancel(request, dto);
                    break;

                default:
                    throw new TrnDataOperationException($@"Massive work force data reading cannot cancel: current status '{dto.Status.Value}'");
            }
        }

        private int UpdateWorkForceDataReadingOrder_UpdateDownloadedOrders(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            int totalAffectedItems;

            switch (dto.Status.Value)
            {
                case MdmMassiveWorkForceDataReadingOrderStatus.Assigned:
                    _repo.UpdateWorkForceDataReadingOrder_UpdateDownloadedOrders(request, dto);
                    dto.Status = MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld.Wrap();
                    break;
                case MdmMassiveWorkForceDataReadingOrderStatus.DownloadingOnHandheld:

                    break;
                default:
                    throw new TrnDataOperationException($"Download on handheld not allowed. Massive work force order in '{dto.Status.Value.ToString()}' status");
            }
            totalAffectedItems = _repo.ChangeStatusWorkForceDataReadingOrder_UpdateToDownloaded(request, dto);

            return totalAffectedItems;
        }

        private int UpdateWorkForceDataReadingOrder_OutcomeReceived(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            int totalAffectedItems = 0;

            switch (dto.Status.Value)
            {
                case MdmMassiveWorkForceDataReadingOrderStatus.DownloadedOnHandheld:
                    _repo.UpdateWorkForceDataReadingOrder_DownloadedOnHandheld(request, dto);
                    dto.Status = MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome.Wrap();
                    break;
                case MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome:
                    break;
                default:
                    throw new TrnDataOperationException($"Massive work force data reading not in status '{MdmMassiveWorkForceDataReadingOrderStatus.DownloadedOnHandheld.ToString()}' or '{MdmMassiveWorkForceDataReadingOrderStatus.ReceivingOutcome.ToString()}. Massive work force order in '{dto.Status.Value.ToString()}' status ");
            }
            
            if (request.Finalize?.Outcomes != null || request.Finalize?.Outcomes?.Count > 0)
            {
                totalAffectedItems = _repo.ChangeStatusWorkForceDataReadingOrder_UpdateToOutcomeReceived(request, dto);
            }

            if (request.Finalize.IsLastDataBlock)
            {
                _repo.UpdateWorkForceDataReadingOrder_FinalizeLastDataBlock(request, dto);
            }

            return totalAffectedItems;
        }

        private void ValidateUpdateWorkForceDataReadingOrder(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto)
        {
            if (!request.Action.HasDefinedValue())
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Action.ToKvp(request.Action));
            }

            if (dto == null)
            {
                throw new TrnResourceNotFoundException();
            }
            if (!dto.Status.HasDefinedValue())
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Status.ToKvp(dto.Status));
            }
            if (dto == null || dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.Completed |
                 dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.Partial |
                 dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.Failed |
                 dto.Status == MdmMassiveWorkForceDataReadingOrderStatus.Canceled)
            {
                throw new TrnDataOperationException($"Operation non allowed. Massive work force order in '{dto.Status.Value.ToString()}' status ");
            }
        }

        #endregion tammmobile

        #region Virtual service

        //Elaborate M_WFDROP
        public async Task ElaborateOutcomeWorkForceDataReadingOrderAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"ElaborateOutcomeWorkForceDataReadingOrder(: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            CleanupMarkedItems(cancellationToken);

            await ProcessOutcomeWorkForceDataReadingOrderAsync(maxItemsPerIteration, maxIterations, cancellationToken)
                .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Task ProcessOutcomeWorkForceDataReadingOrderAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            List<CompanyV1> companies = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1());
            List<(string, MdmServiceKind)> companyProxySettings = new();


            foreach (CompanyV1 company in companies)
            {
                var proxySettings = UnitOfWork.Framework.LoadRetiAmmProxySettings(company.Id);
                if (proxySettings == null)
                {
                    continue;
                }


                if (proxySettings.IsTammMobileGasDataProxyEnabled)
                {
                    companyProxySettings.Add((company.ExternalId, MdmServiceKind.Gas));
                }

                if (proxySettings.IsTammMobileWaterDataProxyEnabled)
                {
                    companyProxySettings.Add((company.ExternalId, MdmServiceKind.Water));
                }
            }

            Func<int, CancellationToken, Task<int>> onProcessItem = (maxItems, ct) =>
            {
                var processingMarker = GetNewNumericProcessingMarker();

                int itemsCount = _repo.MarkForElaborateOutcomeWorkForceDataReadingOrder(processingMarker, maxItems);
                _repo.ElaborateOutcomeWorkForceDataReadingOrder(processingMarker);

                foreach (var (idn, serviceKind) in companyProxySettings)
                {
                    List<InternalTammMobileReadingRawDataV1> readings = _repo.GetMarkedOutcomeWorkForceDataReadingOrder(processingMarker, idn, serviceKind);
                    _repoReadingRawData.CreateForTammMobileDataSet(readings);
                }

                _repo.DeleteOutcomeWorkForceDataReadingOrder(processingMarker);

                return Task.FromResult(itemsCount);
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, onProcessItem, cancellationToken);
        }

        //Finalize Massive WFO M_WFDRCAM
        public async Task FinalizeMassiveWorkForceDataReadingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"FinalizeMassiveWorkForceDataReadingAsync(: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            CleanupMarkedItems(cancellationToken);
            //Update statistic for all campaign in DownloadedOnHandheld, ReceivingOutcome
            _repo.UpdateStatisticMassiveWorkForceDataReadingInProgress(maxItemsPerIteration);

            var campaigns = _repo.MassiveWorkForceDataReadingReadyToBeFinalize(maxItemsPerIteration);
            foreach (var campaign in campaigns)
            {
                await ProcessForInvalidateWorkForceDataReadingsAsync(campaign.Id, maxItemsPerIteration, maxIterations, cancellationToken).ConfigureAwait(false);

                switch (campaign.Status.Value)
                {
                    case MdmMassiveWorkForceDataReadingOrderStatus.OutcomeReceived:
                        _repo.FinalizeMassiveWorkForceDataReading(campaign);
                        break;

                    case MdmMassiveWorkForceDataReadingOrderStatus.CancelingRequested:
                        _repo.CancelMassiveWorkForceDataReading(campaign);
                        break;
                }
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Task ProcessForInvalidateWorkForceDataReadingsAsync(string massiveWorkForceDataReadingId, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<int, CancellationToken, Task<int>> onProcessItem = (maxItems, ct) =>
            {
                var processingMarker = GetNewNumericProcessingMarker();

                int itemsCount = _repo.MarkPointOfMeasurementeWithoutOutcomeOrToBeCancel(massiveWorkForceDataReadingId, processingMarker, maxItems);
                _repo.ElaborateForFailedWorkForceDataReadingOrder(processingMarker);
                return Task.FromResult(itemsCount);
            };

            return ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, onProcessItem, cancellationToken);
        }

        /// <summary>
        /// Removes tag for "locked" Work force data reading.
        /// </summary>
        private void CleanupMarkedItems(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var cleanupTag = GetCleanupNumericProcessingMarker();

            cancellationToken.ThrowIfCancellationRequested();

            int cleanedUpWorkOrders = _repo.UnmarkForCleanup(cleanupTag);
            UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpWorkOrders} Work Force Data Reading");
        }

        #endregion Virtual service
    }
}