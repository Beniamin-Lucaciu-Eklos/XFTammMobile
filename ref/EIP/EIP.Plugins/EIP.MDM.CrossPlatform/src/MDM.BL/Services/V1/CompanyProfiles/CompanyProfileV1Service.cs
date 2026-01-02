using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles
{
    public class CompanyProfileV1Service : MdmV1Service<IMdmUnitOfWork>, ICompanyProfileV1Service
    {
        private readonly ICompanyProfileV1Repository _repoCompanyProfiles;
        private readonly ICompanyV1Repository _repoCompanies;

        public CompanyProfileV1Service(ICompanyProfileV1Repository repoCompanyProfiles, ICompanyV1Repository repoCompanies)
        {
            _repoCompanyProfiles = repoCompanyProfiles;
            _repoCompanies = repoCompanies;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoCompanyProfiles.UnitOfWork = UnitOfWork;
            _repoCompanies.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                CompanyProfileV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CompanyProfileV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                CompanyProfileV1 item = _repoCompanyProfiles.Load(id);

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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<CompanyProfileV1> items = Search(true, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(CompanyProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<CompanyProfileV1> items = Search(true, filters, settings);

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
                IEnumerable<CompanyProfileV1> items = SearchWfm(wfmId);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(0);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyProfileV1> Search(bool applyLoggedUserRules, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                string masterCompanyProfileId = null;

                if (applyLoggedUserRules)
                {
                    masterCompanyProfileId = BuildMasterCompanyProfileIdForLoggedUser();
                    ApplyLoggedUserRulesToSearchFilters(filters);
                }

                ValidateSearchFilters(filters);

                var items = Search(masterCompanyProfileId, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyProfileV1> Search(string masterCompanyProfileId, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<CompanyProfileV1> items = _repoCompanyProfiles.Search(masterCompanyProfileId, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<CompanyProfileV1> SearchWfm(string wfmId)
        {
            try
            {
                if (wfmId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                List<CompanyProfileV1> items = _repoCompanyProfiles.SearchForWfm(wfmId);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string BuildMasterCompanyProfileIdForLoggedUser()
        {
            string masterCompanyProfileId = UnitOfWork.Context.User.IsLoggedIn && UnitOfWork.Context.User.CompanyProfileKind != MdmCompanyProfileKind.Owner ? UnitOfWork.Context.User.CompanyProfileId : null;
            return masterCompanyProfileId;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForUnlinkedForApi(string companyProfileId, UnlinkedCompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<CompanyV1> items = SearchForUnlinked(companyProfileId, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<CompanyV1> SearchForUnlinked(string companyProfileId, UnlinkedCompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyProfileId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyProfileId);

                CompanyProfileV1 companyProfile = Load(companyProfileId);

                if (companyProfile == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.CompanyProfileId.ToKvp(companyProfileId));

                CompanyV1Filters companyFilters = new CompanyV1Filters()
                {
                    Description = filters.Description
                };

                List<CompanyV1> companies = _repoCompanies.Search(companyFilters, settings);

                List<CompanyV1> items = companies
                    .Where(x => !companyProfile.LinkedCompanies.Any(y => y.Id == x.Id))
                    .ToList();

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ApplyLoggedUserRulesToSearchFilters(CompanyProfileV1Filters filters)
        {
            //Nothing to do yet
        }

        public void ValidateSearchFilters(CompanyProfileV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.Kind?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);

            filters.LinkedCompaniesSize?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.CompanyId?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<CompanyProfileV1> Create(CompanyProfileV1 dto)
        {
            try
            {
                ValidateRequest(TrnEditMode.Create, dto);

                if (dto.Kind == MdmCompanyProfileKind.Owner)
                {
                    CompanyV1Filters filters = new CompanyV1Filters();
                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    dto.LinkedCompanies = _repoCompanies.Search(filters, settings);
                }

                dto = _repoCompanyProfiles.Create(dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<CompanyProfileV1> Update(CompanyProfileV1 dto)
        {
            try
            {
                ValidateRequest(TrnEditMode.Update, dto);

                if (dto.Kind == MdmCompanyProfileKind.Owner)
                {
                    CompanyV1Filters filters = new CompanyV1Filters();
                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    dto.LinkedCompanies = _repoCompanies.Search(filters, settings);
                }

                ValidateBusinessRules(TrnEditMode.Update, dto);

                UnitOfWork.Transactional(inTransaction =>
                {
                    dto = _repoCompanyProfiles.Update(dto);
                });

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.CompanyProfile.ToKvp(dto?.Id));

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateRequest(TrnEditMode editMode, CompanyProfileV1 dto)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyProfile);

            if (dto.Description.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Description);

            if (!dto.Kind.HasValue())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Kind);

            if (editMode == TrnEditMode.Update)
            {
                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);
            }
        }

        private void ValidateBusinessRules(TrnEditMode editMode, CompanyProfileV1 dto)
        {
            if (editMode == TrnEditMode.Update)
            {
                CompanyProfileV1 existing = Load(dto.Id);

                List<CompanyV1> removedCompanies = new List<CompanyV1>();

                if (!existing.LinkedCompanies.IsNullOrEmpty())
                {
                    foreach (CompanyV1 company in existing.LinkedCompanies)
                    {
                        CompanyV1 item = dto.LinkedCompanies?.Where(x => x.Id == company.Id).FirstOrDefault();
                        if (item == null || item.Id.IsNullOrWhiteSpace())
                        {
                            removedCompanies.Add(company);
                        }
                    }
                }

                if (removedCompanies.Count > 0)
                {
                    foreach (CompanyV1 removedCompany in removedCompanies)
                    {
                        List<OperatorV1> linkedOperators = UnitOfWork.Framework.SearchForLinkedOperators(dto.Id, removedCompany.Id);

                        if (!linkedOperators.IsNullOrEmpty())
                        {
                            throw new TrnDataOperationException(UnitOfWork.Resources, TrnDataOperation.Update,
                                $"Could not delete Company \"{removedCompany.Description}\" from \"{dto.Description}\" ! There {(linkedOperators.Count == 1 ? "is an " : "are " + linkedOperators.Count)} Operator{(linkedOperators.Count > 1 ? "s" : "")} linked", null, null);
                        }
                    }
                }
            }
        }
    }
}
