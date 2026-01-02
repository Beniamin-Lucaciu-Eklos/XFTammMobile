using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseMeters
{
    public class WarehouseMeterV1Service : MdmV1Service<IMdmUnitOfWork>, IWarehouseMeterV1Service
    {
        private readonly IWarehouseMeterV1Repository _repoWarehouseMeters;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public WarehouseMeterV1Service(IWarehouseMeterV1Repository repoWarehouseMeters, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoWarehouseMeters = repoWarehouseMeters;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoWarehouseMeters.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                WarehouseMeterV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private WarehouseMeterV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                WarehouseMeterV1 item = _repoWarehouseMeters.Load(service, id);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WarehouseMeterV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WarehouseMeterV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseMeterV1> Search(WarehouseMeterV1Constraints constraints, WarehouseMeterV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<WarehouseMeterV1> items = _repoWarehouseMeters.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateMasterfilesManagement(MdmServiceKind service, string companyId)
        {
            var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
            var masterfilesConfiguration = UnitOfWork.Masterfiles.GetManagedMasterfileDeviceOfAllCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));
            var enabledServicesForMasterfilesManagement = masterfilesConfiguration.ContainsKey(companyId) ? masterfilesConfiguration[companyId] : null;
            bool isServiceEnabledForMasterfilesManagement = enabledServicesForMasterfilesManagement != null && enabledServicesForMasterfilesManagement.Contains(service);

            if (!isServiceEnabledForMasterfilesManagement)
                throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, "Operation not allowed by the configured services for masterfiles management");
        }

        public TrnDataOutcome<WarehouseMeterV1> Create(MdmServiceKind service, WarehouseMeterV1 dto)
        {
            try
            { 
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(service, dto, TrnEditMode.Create);

                string companyId = dto.Company.Id;
                var erpCode = UnitOfWork.Framework.LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForErpMode);

                if (erpCode != MdmErpCode.Tamm)
                    throw new TrnDataOperationException("Operation not allowed by the configured erp mode");

                ValidateMasterfilesManagement(service, companyId);

                dto.Status = MdmDeviceStatusKind.Available.Wrap(UnitOfWork.Context);

                dto = _repoWarehouseMeters.Create(service, dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WarehouseMeterV1> Update(MdmServiceKind service, WarehouseMeterV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(service, dto, TrnEditMode.Update);

                string companyId = dto.Company.Id;
                ValidateMasterfilesManagement(service, companyId);

                UnitOfWork.Transactional(inTransaction =>
                {
                    var erpCode = UnitOfWork.Framework.LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForErpMode);

                    if (erpCode == MdmErpCode.Tamm)
                    {
                        dto = _repoWarehouseMeters.Update(service, dto);
                    }
                    else
                    {
                        // UPDATE ONLY SincroClock and Plugin
                        dto = _repoWarehouseMeters.UpdateForErpReti(service, dto);
                    }
                });

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> Delete(MdmServiceKind service, string id)
        {
            try
            {
                var warehouse = Load(service, id);
                var erpCode = UnitOfWork.Framework.LoadCompanySwSetting(warehouse.Company.Id, MdmSwSettingConstants.ParamCodeForErpMode);

                if (erpCode != MdmErpCode.Tamm)
                {
                    throw new TrnDataOperationException();
                }
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                if (!_repoWarehouseMeters.AllowedToDelete(id))
                    throw new InvalidOperationException("Allowed To Delete"); //TODO: create a new TrnException?

                var result = 0;
                UnitOfWork.Transactional(inTransaction =>
                {
                    result = _repoWarehouseMeters.Delete(service, id);
                });

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> DeleteForDataSet(MdmServiceKind service, List<string> idItems)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (idItems == null || idItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                idItems.ForEach(id =>
                {
                    if (id.IsNullOrWhiteSpace())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                    if (!_repoWarehouseMeters.AllowedToDelete(id))
                        throw new InvalidOperationException("Allowed To Delete"); //TODO: create a new TrnException?
                });

                var result = 0;
                UnitOfWork.Transactional(inTransaction => result = _repoWarehouseMeters.DeleteForDataSet(service, idItems));

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(WarehouseMeterV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(WarehouseMeterV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Kind?.Validate(TrnFilterMode.Equal);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SizeClass?.Validate(TrnFilterMode.Equal);
            filters.Digits?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.DeviceHesProtocolCode?.Validate(TrnFilterMode.Equal);
            filters.CommunicationParametersFirmwareVersion?.Validate(TrnFilterMode.Like);
            filters.CommunicationParametersRemoteReadingId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SimVoiceNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SimBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
        }

        private void ValidateData(MdmServiceKind service, WarehouseMeterV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WarehouseMeter);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.SerialNumber.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SerialNumber);

            if (dto.Service == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceService);

            if (!dto.Service.Value.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceService);

            if (dto.Service.Value != service)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WarehouseMeter.ToKvp(dto.Service.Value));

            if (dto.Brand.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Brand);

            if (dto.Model.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Model);

            if (dto.HesProtocol == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HesProtocol);

            if (dto.HesProtocol.Code.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HesProtocolCode);

            if (dto.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (dto.Company.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (dto.Plugin == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Plugin);

            List<MeterMainInfoV1> metersSerialNumber = _repoWarehouseMeters.Search(dto.SerialNumber, null);

            if (editMode == TrnEditMode.Create && metersSerialNumber.Count > 0)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WarehouseMeter.ToKvp(dto.SerialNumber));

            if (editMode == TrnEditMode.Update && (metersSerialNumber.Count > 1 || (metersSerialNumber.Count == 1 && dto.Id != metersSerialNumber[0].Id)))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WarehouseMeter.ToKvp(dto.SerialNumber));

            if (!dto.RemoteReadingId.IsNullOrWhiteSpace())
            {
                List<MeterMainInfoV1> metersRemoteReadingId = _repoWarehouseMeters.Search(null, dto.RemoteReadingId);

                if (editMode == TrnEditMode.Create && metersRemoteReadingId.Count > 0)
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WarehouseMeter.ToKvp(dto.RemoteReadingId));

                if (editMode == TrnEditMode.Update && (metersRemoteReadingId.Count > 1 || (metersRemoteReadingId.Count == 1 && dto.Id != metersRemoteReadingId[0].Id)))
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WarehouseMeter.ToKvp(dto.RemoteReadingId));
            }
        }
    }
}
