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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointCustomers
{
    public class SupplyPointCustomerV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointCustomerV1Service
    {
        private readonly ISupplyPointCustomerV1Repository _repoSupplyPointCustomers;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public SupplyPointCustomerV1Service(ISupplyPointCustomerV1Repository repoSupplyPointCustomers, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoSupplyPointCustomers = repoSupplyPointCustomers;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSupplyPointCustomers.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointCustomerV1 item = Load(service, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SupplyPointCustomerV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SupplyPointCustomerV1 item = _repoSupplyPointCustomers.Load(service, id);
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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SupplyPointCustomerV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SupplyPointCustomerV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointCustomerV1> Search(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<SupplyPointCustomerV1> items = _repoSupplyPointCustomers.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointCustomerV1> Create(MdmServiceKind service, SupplyPointCustomerV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Create);

                SupplyPointCustomerV1 dtoCreated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    List<SupplyPointCustomerV1> dtoBeforeEditItems = _repoSupplyPointCustomers.Search
                    (
                        new SupplyPointCustomerV1Constraints() { Service = service },
                        new SupplyPointCustomerV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Create);

                    dtoCreated = _repoSupplyPointCustomers.Create(service, dto);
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

        public TrnDataOutcome<SupplyPointCustomerV1> Update(MdmServiceKind service, SupplyPointCustomerV1 dto)
        {
            try
            {
                if (!service.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(service));

                ValidateData(dto, TrnEditMode.Update);

                SupplyPointCustomerV1 dtoUpdated = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    List<SupplyPointCustomerV1> dtoBeforeEditItems = _repoSupplyPointCustomers.Search
                    (
                        new SupplyPointCustomerV1Constraints() { Service = service },
                        new SupplyPointCustomerV1Filters() { SupplyPointId = new TrnStringFilter(dto.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, dto, TrnEditMode.Update);

                    dtoUpdated = _repoSupplyPointCustomers.Update(service, dto);
                });

                if (dtoUpdated == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SupplyPointCustomer.ToKvp(dto.Id));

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

                    List<SupplyPointCustomerV1> dtoBeforeEditItems = _repoSupplyPointCustomers.Search
                    (
                        new SupplyPointCustomerV1Constraints() { Service = service },
                        new SupplyPointCustomerV1Filters() { SupplyPointId = new TrnStringFilter(dtoToDelete.SupplyPoint.Id) },
                        new TrnSearchSettingsV1()
                    );

                    ValidateDataWithEdit(dtoBeforeEditItems, new SupplyPointCustomerV1() { Id = id }, TrnEditMode.Delete);

                    result = _repoSupplyPointCustomers.Delete(service, id);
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

        public void ValidateSearchConstraints(SupplyPointCustomerV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(SupplyPointCustomerV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ExistenceDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.CustomerId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
        }

        private void ValidateData(SupplyPointCustomerV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointStatus);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!dto.From.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.From);

            if (dto.SupplyPoint == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.SupplyPoint.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);

            if (dto.Customer == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Customer);

            if (dto.Customer.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Customer);
        }

        private void ValidateDataWithEdit(List<SupplyPointCustomerV1> dtoBeforeEditItems, SupplyPointCustomerV1 dtoEdit, TrnEditMode editMode)
        {
            var dtoAfterEditItems = new List<SupplyPointCustomerV1>();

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
