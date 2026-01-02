using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseConnectedEquipments
{
    public class WarehouseConnectedEquipmentV1Service : MdmV1Service<IMdmUnitOfWork>, IWarehouseConnectedEquipmentV1Service
    {
        private readonly IWarehouseConnectedEquipmentV1Repository _repoWarehouseConnectedEquipments;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public WarehouseConnectedEquipmentV1Service(IWarehouseConnectedEquipmentV1Repository repoWarehouseConnectedEquipments, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoWarehouseConnectedEquipments = repoWarehouseConnectedEquipments;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoWarehouseConnectedEquipments.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                WarehouseConnectedEquipmentV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private WarehouseConnectedEquipmentV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                WarehouseConnectedEquipmentV1 item = _repoWarehouseConnectedEquipments.Load(service, id);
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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WarehouseConnectedEquipmentV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WarehouseConnectedEquipmentV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseConnectedEquipmentV1> Search(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<WarehouseConnectedEquipmentV1> items = _repoWarehouseConnectedEquipments.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WarehouseConnectedEquipmentV1> Create(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(service, dto, TrnEditMode.Create);

                dto.Status = MdmDeviceStatusKind.Available.Wrap(UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    AllowedToCreate(dto);

                    dto = _repoWarehouseConnectedEquipments.CreateSim(service, dto);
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

        public TrnDataOutcome<WarehouseConnectedEquipmentV1> Update(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(service, dto, TrnEditMode.Update);

                UnitOfWork.Transactional(inTransaction =>
                {
                    AllowedToUpdate(dto);

                    dto = _repoWarehouseConnectedEquipments.UpdateSim(service, dto);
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
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var result = 0;
                UnitOfWork.Transactional(inTransaction =>
                {
                    WarehouseConnectedEquipmentV1 dto = Load(service, id);

                    AllowedToDelete(dto);

                    result = _repoWarehouseConnectedEquipments.Delete(service, id);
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

                    WarehouseConnectedEquipmentV1 dto = Load(service, id);

                    AllowedToDelete(dto);
                });

                var result = 0;
                UnitOfWork.Transactional(inTransaction => result = _repoWarehouseConnectedEquipments.DeleteForDataSet(service, idItems));

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(WarehouseConnectedEquipmentV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(WarehouseConnectedEquipmentV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Kind?.Validate(TrnFilterMode.Equal);
            filters.PhoneNumber?.Validate(TrnFilterMode.Equal);
        }

        private void ValidateData(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RegisteredMeter);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.SerialNumber.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SerialNumber);

            if (dto.Service == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceService);

            if (!dto.Service.Value.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceService);

            if (dto.Service.Value != service)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.RegisteredMeter.ToKvp(dto.Service.Value));

            if (dto.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (dto.Company.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (!dto.Kind.Value.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Kind);

            if (!dto.ConnectedEquipmentKind.Value.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ConnectedEquipmentKind);

            if (dto.Kind.Value.ToString().ToLower() != dto.ConnectedEquipmentKind.Value.ToString().ToLower())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ConnectedEquipmentKind);

            if (dto.ConnectedEquipmentKind.Value == MdmConnectedEquipmentKind.Sim)
                ValidateDataSim(service, dto, editMode);
        }

        private void ValidateDataSim(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto, TrnEditMode editMode)
        {
            if (dto.Brand.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Brand);

            if (dto.Detail1.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Detail1);

            if (dto.Detail2.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Detail2);

            if (dto.Detail3.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Detail3);

            TrnStringFilter phoneNumber = new TrnStringFilter();
            phoneNumber.Mode = TrnFilterMode.Equal;
            phoneNumber.Value = dto.Detail1;

            List<WarehouseConnectedEquipmentV1> connectedEquipmentsPhoneNumber = _repoWarehouseConnectedEquipments.Search
            (
                new WarehouseConnectedEquipmentV1Constraints() { Service = service },
                new WarehouseConnectedEquipmentV1Filters() { PhoneNumber = phoneNumber },
                new TrnSearchSettingsV1()
            );

            if (editMode == TrnEditMode.Create && connectedEquipmentsPhoneNumber.Count > 0)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WarehouseConnectedEquipment.ToKvp(dto.Detail1));

            if (editMode == TrnEditMode.Update && (connectedEquipmentsPhoneNumber.Count > 1 || (connectedEquipmentsPhoneNumber.Count == 1 && dto.Id != connectedEquipmentsPhoneNumber[0].Id)))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WarehouseConnectedEquipment.ToKvp(dto.Detail1));
        }

        private void AllowedToCreate(WarehouseConnectedEquipmentV1 dto)
        {
            if (dto.ConnectedEquipmentKind != MdmConnectedEquipmentKind.Sim)
                throw new InvalidOperationException("Allowed To Create");
        }

        private void AllowedToUpdate(WarehouseConnectedEquipmentV1 dto)
        {
            if (dto.ConnectedEquipmentKind != MdmConnectedEquipmentKind.Sim)
                throw new InvalidOperationException("Allowed To Update");
        }

        private void AllowedToDelete(WarehouseConnectedEquipmentV1 dto)
        {
            if (dto.ConnectedEquipmentKind != MdmConnectedEquipmentKind.Sim)
                throw new InvalidOperationException("Allowed To Delete"); //TODO: create a new TrnException?

            if (!_repoWarehouseConnectedEquipments.AllowedToDelete(dto.Id))
                throw new InvalidOperationException("Allowed To Delete"); //TODO: create a new TrnException?
        }
    }
}
