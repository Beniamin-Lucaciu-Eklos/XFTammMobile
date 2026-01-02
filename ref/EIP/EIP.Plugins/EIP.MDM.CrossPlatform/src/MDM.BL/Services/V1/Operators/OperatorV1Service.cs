using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Operators
{
    public class OperatorV1Service : MdmV1Service<IMdmUnitOfWork>, IOperatorV1Service
    {
        private readonly IOperatorV1Repository _repoOperators;
        private readonly ISwProfileV1Repository _repoSwProfiles;

        public OperatorV1Service(IOperatorV1Repository repoOperators, ISwProfileV1Repository repoSwProfiles)
        {
            _repoOperators = repoOperators;
            _repoSwProfiles = repoSwProfiles;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoOperators.UnitOfWork = UnitOfWork;
            _repoSwProfiles.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                OperatorV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public OperatorV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                OperatorV1 item = _repoOperators.Load(id);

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

        public string LoadCompanyIdFromOperatorId(string operatorId)
        {
            try
            {
                if (operatorId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperatorId);

                string companyId = _repoOperators.ExtractCompanyId(operatorId);
                return companyId;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(OperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<OperatorV1> items = Search(true, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchAvailableOperatorsForLoggedUserApi(OperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<OperatorV1> items = SearchAvailableOperatorsForLoggedUser(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(OperatorV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<OperatorV1> items = Search(true, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWfm(string wfmId)
        {
            try
            {
                IEnumerable<OperatorV1> items = SearchWfm(wfmId);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(0);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<OperatorV1> Search(bool applyLoggedUserRules, OperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (applyLoggedUserRules)
                    ApplyLoggedUserRulesToSearchFilters(filters);

                ValidateSearchFilters(filters);

                List<OperatorV1> items = _repoOperators.Search(filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<OperatorV1> SearchWfm(string wfmId)
        {
            try
            {
                if (wfmId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                List<OperatorV1> items = _repoOperators.SearchForWfm(wfmId);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForUnlinkedForApi(string companyProfileId, string userId, UnlinkedOperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<OperatorV1> items = SearchForUnlinked(companyProfileId, userId, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<OperatorV1> SearchForUnlinked(string companyProfileId, string userId, UnlinkedOperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyProfileId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyProfileId);

                ValidateSearchFilters(filters);

                List<OperatorV1> items = new List<OperatorV1>();

                if (!userId.IsNullOrWhiteSpace())
                {
                    var user = UnitOfWork.Framework.SearchUsers(false, new UserV1Filters { Id = new TrnStringArrayFilter(userId) }, new TrnSearchSettingsV1()).FirstOrDefault();
                    var linkedOperators = user?.Operators ?? new List<OperatorV1>();
                    var linkedCompanies = linkedOperators.Select(x => x.Company.Id).ToList();

                    List<CompanyV1> allowedCompanies;

                    if (user != null)
                    {
                        allowedCompanies = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters { CompanyProfileId = new TrnStringFilter(user.CompanyProfile.Id) }, new TrnSearchSettingsV1());
                    }
                    else
                    {
                        allowedCompanies = new List<CompanyV1>();
                    }

                    var unlinkedCompanies = allowedCompanies.Where(x => !linkedCompanies.Contains(x.Id)).Select(x => x.Id).ToList();
                    if (!unlinkedCompanies.IsNullOrEmpty())
                        items = _repoOperators.Search(new OperatorV1Filters() { Description = filters.Description, CompanyId = new TrnStringArrayFilter(unlinkedCompanies.ToArray()) }, settings);
                }
                else
                {
                    var allowedCompanies = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters { CompanyProfileId = new TrnStringFilter(companyProfileId) }, new TrnSearchSettingsV1());
                    if (!allowedCompanies.IsNullOrEmpty())
                        items = _repoOperators.Search(new OperatorV1Filters() { Description = filters.Description, CompanyId = new TrnStringArrayFilter(allowedCompanies.Select(x => x.Id).ToArray()) }, settings);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ApplyLoggedUserRulesToSearchFilters(OperatorV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public void ValidateSearchFilters(OperatorV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.CompanyId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);

            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.CompanyProfileId?.Validate(TrnFilterMode.Equal);

            filters.SwProfileId?.Validate(TrnFilterMode.Equal);

            filters.SmartMeteringEnabledServices?.Validate(TrnFilterMode.Equal);

            filters.SmartGridEnabledServices?.Validate(TrnFilterMode.Equal);

            filters.SmartThingsEnabledServices?.Validate(TrnFilterMode.Equal);

            filters.SmartLightingEnabledServices?.Validate(TrnFilterMode.Equal);

            filters.SmartNetworkEnabledServices?.Validate(TrnFilterMode.Equal);
        }

        public void ValidateSearchFilters(UnlinkedOperatorV1Filters filters)
        {
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
        }

        public TrnDataOutcome<OperatorV1> Create(OperatorV1 dto)
        {
            try
            {
                ValidateData(dto, TrnEditMode.Create);

                ValidateBusinessRules(TrnEditMode.Create, dto.Company.Id, dto.Id, dto.SwProfile.Id, null);

                OperatorV1DefaultValuesHelper.SetDefaultValues(dto, UnitOfWork.Context);

                dto = _repoOperators.Create(dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<OperatorV1> Update(OperatorV1 dto)
        {
            try
            {
                ValidateData(dto, TrnEditMode.Update);

                OperatorV1 existingOperator = _repoOperators.Load(dto.Id);

                ValidateBusinessRules(TrnEditMode.Update, dto.Company.Id, dto.Id, dto.SwProfile.Id, existingOperator);

                OperatorV1DefaultValuesHelper.SetDefaultValues(dto, UnitOfWork.Context);

                dto = _repoOperators.Update(dto);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Operator.ToKvp(dto?.Id));

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<OperatorV1> UpdateForApi(OperatorEditV1 dto)
        {
            try
            {
                ValidateIcomingData(dto);

                OperatorV1 existingOperator = _repoOperators.Load(dto.Id);

                ValidateBusinessRules(TrnEditMode.Update, existingOperator.Company.Id, dto.Id, dto.SwProfileId, existingOperator);

                OperatorV1 updatedItem = _repoOperators.Update(dto.Id, dto.Description, dto.SwProfileId, dto.SmartMeteringEnabledServices, dto.SmartGridEnabledServices, dto.SmartThingsEnabledServices, dto.SmartLightingEnabledServices, dto.SmartNetworkEnabledServices);

                if (updatedItem == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Operator.ToKvp(dto.Id));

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

                OperatorV1 existingOperator = _repoOperators.Load(id);

                ValidateBusinessRules(TrnEditMode.Delete, existingOperator.Company.Id, id, existingOperator.SwProfile.Id, existingOperator);

                var result = 0;
                UnitOfWork.Transactional(inTransaction => result = _repoOperators.Delete(id));

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateData(OperatorV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (dto.Company.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.Description.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Description);

            if (dto.SwProfile == null || dto.SwProfile.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwProfileId);

            if (dto.SmartMeteringEnabledServices == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SmartMeteringEnabledServices);

            TrnStringArrayFilter companyId = new TrnStringArrayFilter();
            companyId.Mode = TrnFilterMode.Equal;
            companyId.Value = new List<string>() { dto.Company.Id };

            TrnStringFilter description = new TrnStringFilter();
            description.Mode = TrnFilterMode.Equal;
            description.Value = dto.Description;

            List<OperatorV1> items = _repoOperators.Search(new OperatorV1Filters() { CompanyId = companyId, Description = description }, new TrnSearchSettingsV1());

            if (editMode == TrnEditMode.Create && items != null && items.Count > 0)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Operator.ToKvp(dto.Description));

            if (editMode == TrnEditMode.Update && items != null && items.Count > 1)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Operator.ToKvp(dto.Description));

            if (editMode == TrnEditMode.Update && items != null && items.Count == 1 && items[0].Id != dto.Id)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Operator.ToKvp(dto.Description));
        }

        private void ValidateIcomingData(OperatorEditV1 item)
        {
            if (item == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperatorEdit);

            if (item.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (item.Description.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Description);

            if (item.SwProfileId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwProfile);
        }

        private void ValidateBusinessRules(TrnEditMode editMode, string requestedCompanyId, string requestedOperatorId, string requestedSwProfileId, OperatorV1 existingOperator)
        {
            if ((editMode == TrnEditMode.Update || editMode == TrnEditMode.Delete) && existingOperator == null)
                throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Operator.ToKvp(requestedOperatorId));

            if ((editMode == TrnEditMode.Update || editMode == TrnEditMode.Create))
            {
                var profiles = _repoSwProfiles.SearchForReduced(new SwProfileV1Filters { Id = new TrnStringArrayFilter(requestedSwProfileId) }, new TrnSearchSettingsV1());
                var requestedSwProfile = profiles?.Count() == 1 ? profiles.First() : null;

                if (requestedSwProfile == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwProfileId.ToKvp(requestedSwProfileId));

                if (requestedCompanyId != requestedSwProfile.Company.Id)
                {
                    var errorMessage = UnitOfWork.Resources.GetResource("SwProfileNotAccessible", UnitOfWork.Context.User.GetCultureInfo());
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, errorMessage);
                }

                bool hasAdminPermission = _repoSwProfiles.HasAdminPermission(requestedSwProfile.Id);

                if (hasAdminPermission)
                {
                    var errorMessage = UnitOfWork.Resources.GetResource("SwProfileNotAccessible", UnitOfWork.Context.User.GetCultureInfo());
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, errorMessage);
                }
            }

            if (editMode == TrnEditMode.Update && requestedSwProfileId != existingOperator.SwProfile.Id)
            {
                bool hasAdminPermission = _repoSwProfiles.HasAdminPermission(existingOperator.SwProfile.Id);

                if (hasAdminPermission)
                {
                    var erroMessage = string.Format(UnitOfWork.Resources.GetResource("OperationFailedEditProfileNotAllowedMask", UnitOfWork.Context.User.GetCultureInfo()), existingOperator.SwProfile.Description);
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, erroMessage);
                }
            }
        }

        public List<OperatorV1> SearchAvailableOperatorsForLoggedUser(OperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var availableCompanies = UnitOfWork.Framework.SearchForLoggedUserAvailableCompanies(new CompanyV1Filters(), new TrnSearchSettingsV1())?.Select(x => x.Id).ToArray() ?? new string[] { };

                filters = filters ?? new OperatorV1Filters();

                if (filters.CompanyId.IsApplicable())
                {
                    var allowedValues = RemoveNotAllowedCompanies(filters.CompanyId.Value, availableCompanies);
                    filters.CompanyId = new TrnStringArrayFilter(allowedValues?.ToArray());
                }

                if (!filters.CompanyId.IsApplicable())
                    filters.CompanyId = new TrnStringArrayFilter(availableCompanies);

                var items = Search(false, filters, settings);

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