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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointBillingSystems
{
    public class SupplyPointBillingSystemV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointBillingSystemV1Service
    {
        private readonly ISupplyPointBillingSystemV1Repository _repoSupplyPointBillingSystem;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public SupplyPointBillingSystemV1Service(ISupplyPointBillingSystemV1Repository repoSupplyPointBillingSystem, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoSupplyPointBillingSystem = repoSupplyPointBillingSystem;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSupplyPointBillingSystem.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointBillingSystemV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SupplyPointBillingSystemV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SupplyPointBillingSystemV1 item = _repoSupplyPointBillingSystem.Load(service, id);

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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SupplyPointBillingSystemV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SupplyPointBillingSystemV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointBillingSystemV1> Search(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<SupplyPointBillingSystemV1> items = _repoSupplyPointBillingSystem.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointBillingSystemV1> Create(MdmServiceKind service, SupplyPointBillingSystemV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Create);

                SupplyPointBillingSystemV1 dtoCreated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    List<SupplyPointBillingSystemV1> dtoBeforeEditItems = _repoSupplyPointBillingSystem.Search
                    (
                        new SupplyPointBillingSystemV1Constraints() { Service = service },
                        new SupplyPointBillingSystemV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Create);

                    dtoCreated = _repoSupplyPointBillingSystem.Create(service, dto);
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

        public TrnDataOutcome<SupplyPointBillingSystemV1> Update(MdmServiceKind service, SupplyPointBillingSystemV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Update);

                SupplyPointBillingSystemV1 dtoUpdated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    List<SupplyPointBillingSystemV1> dtoBeforeEditItems = _repoSupplyPointBillingSystem.Search
                    (
                        new SupplyPointBillingSystemV1Constraints() { Service = service },
                        new SupplyPointBillingSystemV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Update);

                    dtoUpdated = _repoSupplyPointBillingSystem.Update(service, dto);
                });

                if (dtoUpdated == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.BillingSystem.ToKvp(dto.Id));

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

                    List<SupplyPointBillingSystemV1> dtoBeforeEditItems = _repoSupplyPointBillingSystem.Search
                    (
                        new SupplyPointBillingSystemV1Constraints() { Service = service },
                        new SupplyPointBillingSystemV1Filters() { SupplyPointId = new TrnStringFilter(dtoToDelete.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, new SupplyPointBillingSystemV1() { Id = id }, TrnEditMode.Delete);

                    result = _repoSupplyPointBillingSystem.Delete(service, id);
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

        public void ValidateSearchConstraints(SupplyPointBillingSystemV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(SupplyPointBillingSystemV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.BillingSystem?.Validate(TrnFilterMode.Equal);
            filters.ExistenceDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
        }

        private void ValidateData(SupplyPointBillingSystemV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointBillingSystem);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!dto.ActivationDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ActivationDate);

            if (!dto.BillingSystem.HasValue())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingSystem);

            if (dto.SupplyPoint == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.SupplyPoint.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);
        }

        private void ValidateDataWithEdit(List<SupplyPointBillingSystemV1> dtoBeforeEditItems, SupplyPointBillingSystemV1 dtoEdit, TrnEditMode editMode)
        {
            var dtoAfterEditItems = new List<SupplyPointBillingSystemV1>();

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

            dtoAfterEditItems = dtoAfterEditItems.OrderBy(x => x.ActivationDate).ToList();

            foreach (var elem in dtoAfterEditItems)
            {
                bool firstElem = idx == 0;
                bool lastElem = (idx + 1) == tot;

                if (!elem.ActivationDate.HasValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.ActivationDate.Value == DateTime.MinValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (!lastElem && !elem.ClosureDate.HasValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.ClosureDate.HasValue && elem.ClosureDate.Value == DateTime.MaxValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.ClosureDate.HasValue && elem.ActivationDate.Value.AddDays(1) > elem.ClosureDate.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (!lastElem && elem.ClosureDate.Value > dtoAfterEditItems[idx + 1].ActivationDate.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (!firstElem && elem.ActivationDate.Value < dtoAfterEditItems[idx - 1].ClosureDate.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                idx++;
            }
        }
    }
}
