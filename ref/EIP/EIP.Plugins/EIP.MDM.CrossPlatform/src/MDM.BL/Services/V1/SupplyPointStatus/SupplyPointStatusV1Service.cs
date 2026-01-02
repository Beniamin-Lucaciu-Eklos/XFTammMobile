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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointStatus
{
    public class SupplyPointStatusV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointStatusV1Service
    {
        private readonly ISupplyPointStatusV1Repository _repoSupplyPointStatus;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public SupplyPointStatusV1Service(ISupplyPointStatusV1Repository repoSupplyPointStatus, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoSupplyPointStatus = repoSupplyPointStatus;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSupplyPointStatus.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointStatusV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SupplyPointStatusV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SupplyPointStatusV1 item = _repoSupplyPointStatus.Load(service, id);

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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SupplyPointStatusV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SupplyPointStatusV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointStatusV1> Search(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<SupplyPointStatusV1> items = _repoSupplyPointStatus.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointStatusV1> Create(MdmServiceKind service, SupplyPointStatusV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Create);

                SupplyPointStatusV1 dtoCreated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    List<SupplyPointStatusV1> dtoBeforeEditItems = _repoSupplyPointStatus.Search
                    (
                        new SupplyPointStatusV1Constraints() { Service = service },
                        new SupplyPointStatusV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Create);

                    dtoCreated = _repoSupplyPointStatus.Create(service, dto);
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

        public TrnDataOutcome<SupplyPointStatusV1> Update(MdmServiceKind service, SupplyPointStatusV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Update);

                SupplyPointStatusV1 dtoUpdated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    List<SupplyPointStatusV1> dtoBeforeEditItems = _repoSupplyPointStatus.Search
                    (
                        new SupplyPointStatusV1Constraints() { Service = service },
                        new SupplyPointStatusV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Update);

                    dtoUpdated = _repoSupplyPointStatus.Update(service, dto);
                });

                if (dtoUpdated == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SupplyPointStatus.ToKvp(dto.Id));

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

                    List<SupplyPointStatusV1> dtoBeforeEditItems = _repoSupplyPointStatus.Search
                    (
                        new SupplyPointStatusV1Constraints() { Service = service },
                        new SupplyPointStatusV1Filters() { SupplyPointId = new TrnStringFilter(dtoToDelete.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, new SupplyPointStatusV1() { Id = id }, TrnEditMode.Delete);

                    result = _repoSupplyPointStatus.Delete(service, id);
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

        public void ValidateSearchConstraints(SupplyPointStatusV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(SupplyPointStatusV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ExistenceDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.Note?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
        }

        private void ValidateData(SupplyPointStatusV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointStatus);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!dto.From.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.From);

            if (!dto.Status.HasValue())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Status);

            if (dto.SupplyPoint == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.SupplyPoint.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);
        }

        private void ValidateDataWithEdit(List<SupplyPointStatusV1> dtoBeforeEditItems, SupplyPointStatusV1 dtoEdit, TrnEditMode editMode)
        {
            var dtoAfterEditItems = new List<SupplyPointStatusV1>();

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

            dtoAfterEditItems = dtoAfterEditItems.OrderBy(x => x.From).ToList();

            foreach (var elem in dtoAfterEditItems)
            {
                bool firstElem = idx == 0;
                bool lastElem = (idx + 1) == tot;

                if (!elem.From.HasValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.From.Value == DateTime.MinValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (!lastElem && !elem.To.HasValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.To.HasValue && elem.To.Value == DateTime.MaxValue)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (elem.To.HasValue && elem.From.Value.AddDays(1) > elem.To.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                if (!lastElem && elem.To.Value > dtoAfterEditItems[idx + 1].From.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied"); ;

                if (!firstElem && elem.From.Value < dtoAfterEditItems[idx - 1].To.Value)
                    throw new Exception($"Operation:{editMode.ToString()} is denied");

                idx++;
            }
        }
    }
}
