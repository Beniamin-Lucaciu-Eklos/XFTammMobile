using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters
{
    public partial class SupplyPointMeterV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointMeterV1Service
    {
        private readonly ISupplyPointMeterV1Repository _repoSupplyPointMeters;
        private readonly IFileStorageV1Repository _repoFileStorage;
        private readonly IEventTriggerRepository _repoEventTrigger;

        public SupplyPointMeterV1Service(ISupplyPointMeterV1Repository repoSupplyPointMeters, IFileStorageV1Repository repoFileStorage, IEventTriggerRepository repoEventTrigger)
        {
            _repoSupplyPointMeters = repoSupplyPointMeters;
            _repoFileStorage = repoFileStorage;
            _repoEventTrigger = repoEventTrigger;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSupplyPointMeters.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointMeterV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SupplyPointMeterV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SupplyPointMeterV1 item = _repoSupplyPointMeters.Load(service, id);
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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SupplyPointMeterV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SupplyPointMeterV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointMeterV1> Search(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<SupplyPointMeterV1> items = _repoSupplyPointMeters.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointMeterV1> Create(MdmServiceKind service, SupplyPointMeterV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Create);

                SupplyPointMeterV1 dtoCreated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    AllowedToCreate(service, dto);

                    List<SupplyPointMeterV1> dtoBeforeEditItems = _repoSupplyPointMeters.Search
                    (
                        new SupplyPointMeterV1Constraints() { Service = service },
                        new SupplyPointMeterV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Create);

                    dtoCreated = _repoSupplyPointMeters.Create(service, dto);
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

        public TrnDataOutcome<SupplyPointMeterV1> Update(MdmServiceKind service, SupplyPointMeterV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Update);

                SupplyPointMeterV1 dtoUpdated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    AllowedToUpdate(service, dto);

                    List<SupplyPointMeterV1> dtoBeforeEditItems = _repoSupplyPointMeters.Search
                    (
                        new SupplyPointMeterV1Constraints() { Service = service },
                        new SupplyPointMeterV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Update);

                    dtoUpdated = _repoSupplyPointMeters.Update(service, dto);
                });

                if (dtoUpdated == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SupplyPointMeter.ToKvp(dto.Id));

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

                    AllowedToDelete(dtoToDelete);

                    List<SupplyPointMeterV1> dtoBeforeEditItems = _repoSupplyPointMeters.Search
                    (
                        new SupplyPointMeterV1Constraints() { Service = service },
                        new SupplyPointMeterV1Filters() { SupplyPointId = new TrnStringFilter(dtoToDelete.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, new SupplyPointMeterV1() { Id = id }, TrnEditMode.Delete);

                    result = _repoSupplyPointMeters.Delete(service, id);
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

        public void ValidateSearchConstraints(SupplyPointMeterV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(SupplyPointMeterV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Kind?.Validate(TrnFilterMode.Equal);
            filters.InstallationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.RemovalDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.EnrollmentDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.ExistenceDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
        }

        private void ValidateData(SupplyPointMeterV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointStatus);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!dto.InstallationDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.InstallationDate);

            if (dto.SupplyPoint == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.SupplyPoint.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);

            if (dto.Meter == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Meter);

            if (dto.Meter.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.MeterId);
        }

        private void ValidateDataWithEdit(List<SupplyPointMeterV1> dtoBeforeEditItems, SupplyPointMeterV1 dtoEdit, TrnEditMode editMode)
        {
            var dtoAfterEditItems = new List<SupplyPointMeterV1>();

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

        private void AllowedToCreate(MdmServiceKind service, SupplyPointMeterV1 dto)
        {
            TrnDateTimeFilter existenceDate = new TrnDateTimeFilter();
            existenceDate.Mode = TrnFilterMode.Between;
            existenceDate.FromValue = dto.InstallationDate;
            existenceDate.ToValue = !dto.RemovalDate.HasValue ? DateTime.MaxValue : dto.RemovalDate.Value;

            List<SupplyPointMeterV1> items = _repoSupplyPointMeters.Search(service, dto.Meter, existenceDate);

            if (items.Count > 0)
                throw new InvalidOperationException("Allowed To Create");
        }

        private void AllowedToUpdate(MdmServiceKind service, SupplyPointMeterV1 dto)
        {
            TrnDateTimeFilter existenceDate = new TrnDateTimeFilter();
            existenceDate.Mode = TrnFilterMode.Between;
            existenceDate.FromValue = dto.InstallationDate;
            existenceDate.ToValue = !dto.RemovalDate.HasValue ? DateTime.MaxValue : dto.RemovalDate.Value;

            List<SupplyPointMeterV1> items = _repoSupplyPointMeters.Search(service, dto.Meter, existenceDate);

            if (items.Count > 0)
            {
                List<string> coduteItems = items.Select(x => x.SupplyPoint.Code).Distinct().ToList();

                if (coduteItems.Count != 1)
                    throw new InvalidOperationException("Allowed To Update");

                if (coduteItems[0] != dto.SupplyPoint.Code)
                    throw new InvalidOperationException("Allowed To Update");
            }
        }


        private void AllowedToDelete(SupplyPointMeterV1 dto)
        {
            //TODO
        }

        public InternalSupplyPointMeterV1 SearchForCurrentOrDefault(TrnStringFilter deviceId, TrnStringFilter supplyPointId, TrnStringFilter supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                InternalSupplyPointMeterV1 currentSupplyPointMeter = null;

                deviceId?.Validate(TrnFilterMode.Equal);
                supplyPointId?.Validate(TrnFilterMode.Equal);
                supplyPointCode?.Validate(TrnFilterMode.Equal);

                if (!deviceId.IsApplicable() || (!supplyPointId.IsApplicable() && !supplyPointCode.IsApplicable()))
                {
                    string message = "It's necessary to set Device id and at least one between Supply point id and Supply point code";
                    throw new TrnMissingParameterException(UnitOfWork.Resources, message, message, MdmProperty.DeviceId, MdmProperty.SupplyPointId, MdmProperty.SupplyPointCode);
                }

                var items = SearchForInternal(deviceId, supplyPointId, supplyPointCode, settings);

                if (!items.IsNullOrEmpty())
                {
                    if (items.Count == 1)
                        currentSupplyPointMeter = items.First();
                    else
                    {
                        var itemsWithoutRemovalDate = items.Where(x => !x.RemovalDate.HasValue).ToList();
                        if (!itemsWithoutRemovalDate.IsNullOrEmpty())
                            currentSupplyPointMeter = itemsWithoutRemovalDate.First();
                        else
                            currentSupplyPointMeter = items.First();
                    }
                }

                return currentSupplyPointMeter;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalSupplyPointMeterV1> SearchForInternal(TrnStringFilter deviceId, TrnStringFilter supplyPointId, TrnStringFilter supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                deviceId?.Validate(TrnFilterMode.Equal);
                supplyPointId?.Validate(TrnFilterMode.Equal);
                supplyPointCode?.Validate(TrnFilterMode.Equal);

                if (!deviceId.IsApplicable() && !supplyPointId.IsApplicable() && !supplyPointCode.IsApplicable())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceId, MdmProperty.SupplyPointId, MdmProperty.SupplyPointCode);

                List<InternalSupplyPointMeterV1> items = _repoSupplyPointMeters.SearchForInternal(deviceId, supplyPointId, supplyPointCode, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
