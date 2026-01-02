using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesProtocols;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware
{
    public partial class DeviceFirmwareV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceFirmwareV1Service
    {
        private readonly IDeviceFirmwareV1Repository _repoFirmware;
        private readonly IHesProtocolV1Repository _repoHesProtocol;
        private readonly IHesPluginV1Repository _repoPlugins;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public DeviceFirmwareV1Service(IDeviceFirmwareV1Repository repoFirmware, IHesProtocolV1Repository repoHesProtocol, IHesPluginV1Repository repoPlugins, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoFirmware = repoFirmware;
            _repoHesProtocol = repoHesProtocol;
            _repoPlugins = repoPlugins;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoFirmware.UnitOfWork = UnitOfWork;
            _repoHesProtocol.UnitOfWork = UnitOfWork;
            _repoPlugins.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                DeviceFirmwareInfoV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceFirmwareInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceFirmwareInfoV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(DeviceFirmwareInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<DeviceFirmwareInfoV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<DeviceFirmwareInfoV1> Create(DeviceFirmwareV1 item)
        {
            try
            {
                ValidateIncomingData(item);

                var filters = new InternalHesPluginV1Filters() { Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.Terranova), CompanyId = new TrnStringArrayFilter(item.Company.Id) };
                var terranovaHesPlugins = _repoPlugins.Search(filters);

                var firmwareFile = LoadFirmwareFile(item.UploadedFileId);
                string originalFileName = _repoFileStorage.ExtractOriginalFileNameFromTemporaryResource(item.UploadedFileId);

                ValidateBusinessRules(item, terranovaHesPlugins, originalFileName);

                DeviceFirmwareInfoV1 createdItem = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    var fileName = originalFileName;
                    var content = firmwareFile.Content as byte[];
                    createdItem = _repoFirmware.Create(item, fileName, content, terranovaHesPlugins);
                });

                var outcome = createdItem.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<DeviceFirmwareInfoV1> Update(DeviceFirmwareEditV1 item)
        {
            try
            {
                ValidateIcomingData(item);

                ValidateBusinessRules(item);

                DeviceFirmwareInfoV1 updatedItem = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    updatedItem = _repoFirmware.UpdateFirmwareInfo(item);
                });

                var outcome = updatedItem.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> Delete(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                // Note: the firmware is never removed from the DB, but we update the status of it
                DeviceFirmwareInfoV1 item = _repoFirmware.UpdateStatus(id, MdmDeviceFirmwareStatus.Disabled);

                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                var outcome = 1.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceFirmwareInfoV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                DeviceFirmwareInfoV1 item = _repoFirmware.LoadforExtended(id);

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

        private List<DeviceFirmwareInfoV1> Search(DeviceFirmwareInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repoFirmware.SearchforExtended(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(DeviceFirmwareInfoV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.FileName?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.AdditionalInfo?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ContentId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.HesProtocolCode?.Validate(TrnFilterMode.Equal);
            filters.Service?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
        }

        private void ValidateIncomingData(DeviceFirmwareV1 dto)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceFirmware);

            if (dto.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (dto.Company.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (dto.UploadedFileId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.UploadedFileId);

            if (dto.Description.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Description);

            if (dto.HesProtocolCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HesProtocolCode);
        }

        private void ValidateBusinessRules(DeviceFirmwareV1 item, List<InternalHesPluginV1> hesPlugins, string originalFileName)
        {
            var iHesProtocol = _repoHesProtocol.LoadByHesProtocolCode(item.HesProtocolCode);

            if (iHesProtocol == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.HesProtocolCode.ToKvp(item.HesProtocolCode));

            if (hesPlugins == null || hesPlugins.Count == 0)
                throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmErrorCode.InvalidConfiguration, $"Could not retrieve target plugin settings for Company Id {item.Company.Id}", null);

            var fwfilters = new DeviceFirmwareInfoV1Filters()
            {
                FileName = new TrnStringFilter(originalFileName) { Mode = TrnFilterMode.Equal },
                CompanyId = new TrnStringArrayFilter(item.Company.Id) { Mode = TrnFilterMode.Equal }
            };
            var firmwareSearched = _repoFirmware.SearchforExtended(fwfilters, new TrnSearchSettingsV1());
            if (firmwareSearched.Count > 0)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.UploadedFileId.ToKvp(item.UploadedFileId));
        }

        private void ValidateIcomingData(DeviceFirmwareEditV1 dto)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceFirmwareEdit);

            if (dto.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.Description.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Description);

            if (dto.HesProtocolCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HesProtocolCode);

            var existHesProtocol = _repoHesProtocol.LoadByHesProtocolCode(dto.HesProtocolCode);

            if (existHesProtocol == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.HesProtocolCode.ToKvp(dto.HesProtocolCode));
        }

        private void ValidateBusinessRules(DeviceFirmwareEditV1 item)
        {
            var firmware = _repoFirmware.LoadforExtended(item.Id);

            if (firmware == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(item.Id));
        }

        private UserFileV1 LoadFirmwareFile(string uploadedFileId)
        {
            UserFileV1 firmwareAttachment = _repoFileStorage.Load(uploadedFileId);

            return firmwareAttachment;
        }
    }
}