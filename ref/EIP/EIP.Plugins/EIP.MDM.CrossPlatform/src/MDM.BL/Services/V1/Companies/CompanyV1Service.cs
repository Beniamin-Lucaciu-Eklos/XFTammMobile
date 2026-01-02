using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies
{
    public class CompanyV1Service : MdmV1Service<IMdmUnitOfWork>, ICompanyV1Service
    {
        private readonly ICompanyV1Repository _repoCompanies;

        public CompanyV1Service(ICompanyV1Repository repoCompanies)
        {
            _repoCompanies = repoCompanies;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoCompanies.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                CompanyV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CompanyV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                CompanyV1 item = _repoCompanies.Load(id);

                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                CompanyV1DefaultValuesHelper.SetDefaultValues(item, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(CompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<CompanyV1> items = Search(true, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(CompanyV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<CompanyV1> items = Search(true, filters, settings);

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
                IEnumerable<CompanyV1> items = SearchWfm(wfmId);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(0);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyV1> Search(bool applyLoggedUserRules, CompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (applyLoggedUserRules)
                    ApplyLoggedUserRulesToSearchFilters(filters);

                ValidateSearchFilters(filters);

                List<CompanyV1> items = _repoCompanies.Search(filters, settings);

                items.ForEach(x => CompanyV1DefaultValuesHelper.SetDefaultValues(x, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<CompanyV1> SearchWfm(string wfmId)
        {
            try
            {
                if (wfmId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                List<CompanyV1> items = _repoCompanies.SearchForWfm(wfmId);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ApplyLoggedUserRulesToSearchFilters(CompanyV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public void ValidateSearchFilters(CompanyV1Filters filters)
        {
            filters.ExternalId?.Validate(TrnFilterMode.Equal);

            filters.Code?.Validate(TrnFilterMode.Equal);

            filters.CompanyProfileId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual, TrnFilterMode.Null, TrnFilterMode.NotNull }, TrnFilterMode.Equal);

            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.CompanyId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
        }

        public TrnDataOutcome<CompanyV1> Create(CompanyV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

                if (dto.InternalId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.InternalId);

                if (dto.Description.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Description);

                CompanyV1DefaultValuesHelper.SetDefaultValues(dto, UnitOfWork.Context);

                dto = _repoCompanies.Create(dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<CompanyV1> Update(CompanyV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                if (dto.Description.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Description);

                CompanyV1DefaultValuesHelper.SetDefaultValues(dto, UnitOfWork.Context);

                dto = _repoCompanies.Update(dto);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Company.ToKvp(dto?.Id));

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchAvailableCompaniesForLoggedUserApi(CompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<CompanyV1> items = SearchAvailableCompaniesForLoggedUser(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyV1> SearchAvailableCompaniesForLoggedUser(CompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                string masterCompanyProfileId = UnitOfWork.Framework.BuildMasterCompanyProfileIdForLoggedUser();

                filters = filters ?? new CompanyV1Filters();
                filters.CompanyProfileId = new TrnStringFilter(masterCompanyProfileId);

                var items = Search(false, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string GetCleanId(string companyId)
        {
            return _repoCompanies.GetCleanId(companyId);
        }

        public string GetIdFromInternalId(string companyInternalId)
        {
            return _repoCompanies.GetIdFromInternalId(companyInternalId);
        }

        public string GetInternalIdFromId(string id)
        {
            return _repoCompanies.GetInternalIdFromId(id);
        }

        public string GetIdFromExternalId(string companyExternalId)
        {
            try
            {
                return _repoCompanies.GetIdFromExternalId(companyExternalId);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}