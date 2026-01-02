using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointConnectedEquipments
{
    public class SupplyPointConnectedEquipmentV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointConnectedEquipmentV1Service
    {
        private readonly ISupplyPointConnectedEquipmentV1Repository _repoSupplyPointConnectedEquipments;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public SupplyPointConnectedEquipmentV1Service(ISupplyPointConnectedEquipmentV1Repository repoSupplyPointConnectedEquipments, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoSupplyPointConnectedEquipments = repoSupplyPointConnectedEquipments;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSupplyPointConnectedEquipments.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointConnectedEquipmentV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SupplyPointConnectedEquipmentV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SupplyPointConnectedEquipmentV1 item = _repoSupplyPointConnectedEquipments.Load(service, id);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Context.Resources, MdmProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SupplyPointConnectedEquipmentV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SupplyPointConnectedEquipmentV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointConnectedEquipmentV1> Search(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<SupplyPointConnectedEquipmentV1> items = _repoSupplyPointConnectedEquipments.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointConnectedEquipmentV1> Create(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Create);

                SupplyPointConnectedEquipmentV1 dtoCreated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    AllowedToCreate(service, dto);

                    List<SupplyPointConnectedEquipmentV1> dtoBeforeEditItems = _repoSupplyPointConnectedEquipments.Search
                    (
                        new SupplyPointConnectedEquipmentV1Constraints() { Service = service },
                        new SupplyPointConnectedEquipmentV1Filters()
                        {
                            SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id),
                            ConnectedEquipmentKind = new TrnEnumArrayFilter<MdmConnectedEquipmentKind>(dto.ConnectedEquipment.ConnectedEquipmentKind.Value.Value)
                        },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Create);

                    dtoCreated = _repoSupplyPointConnectedEquipments.Create(service, dto);
                });

                var outcome = dtoCreated.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointConnectedEquipmentV1> Update(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Update);

                SupplyPointConnectedEquipmentV1 dtoUpdated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    AllowedToUpdate(service, dto);

                    List<SupplyPointConnectedEquipmentV1> dtoBeforeEditItems = _repoSupplyPointConnectedEquipments.Search
                    (
                        new SupplyPointConnectedEquipmentV1Constraints() { Service = service },
                        new SupplyPointConnectedEquipmentV1Filters()
                        {
                            SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id),
                            ConnectedEquipmentKind = new TrnEnumArrayFilter<MdmConnectedEquipmentKind>(dto.ConnectedEquipment.ConnectedEquipmentKind.Value.Value)
                        },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Update);

                    dtoUpdated = _repoSupplyPointConnectedEquipments.Update(service, dto);
                });

                if (dtoUpdated == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SupplyPointConnectedEquipment.ToKvp(dto.Id));

                var outcome = dtoUpdated.AsCompleted();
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
                    var dtoToDelete = Load(service, id);

                    List<SupplyPointConnectedEquipmentV1> dtoBeforeEditItems = _repoSupplyPointConnectedEquipments.Search
                    (
                        new SupplyPointConnectedEquipmentV1Constraints() { Service = service },
                        new SupplyPointConnectedEquipmentV1Filters() { SupplyPointId = new TrnStringFilter(dtoToDelete.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, new SupplyPointConnectedEquipmentV1() { Id = id }, TrnEditMode.Delete);

                    result = _repoSupplyPointConnectedEquipments.Delete(service, id);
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

        public void ValidateSearchConstraints(SupplyPointConnectedEquipmentV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(SupplyPointConnectedEquipmentV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ConnectedEquipmentId?.Validate(TrnFilterMode.Equal);
            filters.ConnectedEquipmentSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.InstallationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.RemovalDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.ConnectedEquipmentKind?.Validate(TrnFilterMode.Equal);
        }

        private void ValidateData(SupplyPointConnectedEquipmentV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointStatus);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!dto.InstallationDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.From);

            if (dto.ConnectedEquipment == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ConnectedEquipment);

            if (dto.ConnectedEquipment.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ConnectedEquipmentId);

            if (dto.SupplyPoint == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.SupplyPoint.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);
        }

        private void ValidateDataWithEdit(List<SupplyPointConnectedEquipmentV1> dtoBeforeEditItems, SupplyPointConnectedEquipmentV1 dtoEdit, TrnEditMode editMode)
        {
            var dtoAfterEditItems = new List<SupplyPointConnectedEquipmentV1>();

            if (dtoBeforeEditItems != null && dtoBeforeEditItems.Count > 0)
                dtoBeforeEditItems.ForEach(x => dtoAfterEditItems.Add(x));

            if (editMode == TrnEditMode.Create)
                dtoAfterEditItems.Add(dtoEdit);

            if (editMode == TrnEditMode.Delete)
                dtoAfterEditItems = dtoAfterEditItems.Where(x => x.Id != dtoEdit.Id).ToList();

            if (editMode == TrnEditMode.Update)
            {
                dtoAfterEditItems = dtoAfterEditItems.Where(x => x.Id != dtoEdit.Id).ToList();
                dtoAfterEditItems.Add(dtoEdit);
            }

            int idx = 0;
            int tot = dtoAfterEditItems.Count;

            dtoAfterEditItems = dtoAfterEditItems.OrderBy(x => x.InstallationDate).ToList();

            foreach (var elem in dtoAfterEditItems)
            {
                bool firstElem = idx == 0;
                bool lastElem = (idx + 1) == tot;

                if (!elem.InstallationDate.HasValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.InstallationDate.Value == DateTime.MinValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (!lastElem && !elem.RemovalDate.HasValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.RemovalDate.HasValue && elem.RemovalDate.Value == DateTime.MaxValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.RemovalDate.HasValue && elem.InstallationDate.Value.AddDays(1) > elem.RemovalDate.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (!lastElem && elem.RemovalDate.Value > dtoAfterEditItems[idx + 1].InstallationDate.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied"); ;

                if (!firstElem && elem.InstallationDate.Value < dtoAfterEditItems[idx - 1].RemovalDate.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                idx++;
            }
        }

        private void AllowedToCreate(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto)
        {
            var connectedEquipmentId = new TrnStringFilter();
            connectedEquipmentId.Value = dto.ConnectedEquipment.Id;

            var installationDate = new TrnDateTimeFilter();
            installationDate.Mode = TrnFilterMode.GreaterOrEqual;
            installationDate.Value = dto.InstallationDate;

            var removalDate = new TrnDateTimeFilter();
            removalDate.Mode = TrnFilterMode.LesserOrEqual;
            removalDate.Value = !dto.RemovalDate.HasValue ? DateTime.MaxValue : dto.RemovalDate.Value;

            List<SupplyPointConnectedEquipmentV1> items = _repoSupplyPointConnectedEquipments.Search
            (
                new SupplyPointConnectedEquipmentV1Constraints() { Service = service },
                new SupplyPointConnectedEquipmentV1Filters() { ConnectedEquipmentId = connectedEquipmentId, InstallationDate = installationDate, RemovalDate = removalDate },
                new TrnSearchSettingsV1()
            );

            if (items.Count > 0)
                throw new InvalidOperationException("Allowed To Create");
        }

        private void AllowedToUpdate(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto)
        {
            var connectedEquipmentId = new TrnStringFilter();
            connectedEquipmentId.Value = dto.ConnectedEquipment.Id;

            var installationDate = new TrnDateTimeFilter();
            installationDate.Mode = TrnFilterMode.GreaterOrEqual;
            installationDate.Value = dto.InstallationDate;

            var removalDate = new TrnDateTimeFilter();
            removalDate.Mode = TrnFilterMode.LesserOrEqual;
            removalDate.Value = !dto.RemovalDate.HasValue ? DateTime.MaxValue : dto.RemovalDate.Value;

            List<SupplyPointConnectedEquipmentV1> items = _repoSupplyPointConnectedEquipments.Search
            (
                new SupplyPointConnectedEquipmentV1Constraints() { Service = service },
                new SupplyPointConnectedEquipmentV1Filters() { ConnectedEquipmentId = connectedEquipmentId, InstallationDate = installationDate, RemovalDate = removalDate },
                new TrnSearchSettingsV1()
            );

            if (items.Count > 0)
            {
                List<string> coduteItems = items.Select(x => x.SupplyPoint.Code).Distinct().ToList();

                if (coduteItems.Count != 1)
                    throw new InvalidOperationException("Allowed To Update");

                if (coduteItems[0] != dto.SupplyPoint.Code)
                    throw new InvalidOperationException("Allowed To Update");
            }
        }
    }
}
