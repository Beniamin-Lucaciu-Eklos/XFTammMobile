using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations
{
    public class SwModuleActivationInfoV1Service : MdmV1Service<IMdmUnitOfWork>, ISwModuleActivationInfoV1Service
    {
        private readonly ISwModuleActivationInfoV1Repository _repoSwModulesActivationInfo;

        public SwModuleActivationInfoV1Service(ISwModuleActivationInfoV1Repository repoSwModulesActivationInfo)
        {
            _repoSwModulesActivationInfo = repoSwModulesActivationInfo;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwModulesActivationInfo.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwModuleActivationInfoV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwModuleActivationInfoV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwModuleActivationInfoV1 item = _repoSwModulesActivationInfo.Load(id);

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

        public TrnDtoCollection SearchForReport(SwModuleActivationInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SwModuleActivationInfoV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwModuleActivationInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwModuleActivationInfoV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(string wfmId)
        {
            try
            {
                IEnumerable<SwModuleActivationInfoV1> items = SearchForWfm(wfmId);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(0);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwModuleActivationInfoV1> Search(SwModuleActivationInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                TrnEnumArrayFilter<TrnLanguage> userLanguage = new TrnEnumArrayFilter<TrnLanguage>(new TrnLanguage[] { UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault() });

                List<SwModuleActivationInfoV1> items = _repoSwModulesActivationInfo.Search(filters, userLanguage, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyMainInfoV1> SearchForCompaniesWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (moduleCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

                List<CompanyMainInfoV1> items = _repoSwModulesActivationInfo.SearchForCompaniesWithModuleEnabled(moduleCode, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<string> SearchForCompanyIdsWithModulesEnabled(string[] moduleCodes, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (moduleCodes.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

                List<string> items = _repoSwModulesActivationInfo.SearchForCompanyIdsWithModulesEnabled(moduleCodes, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwModuleActivationInfoV1> SearchForWfm(string wfmId)
        {
            try
            {
                if (wfmId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WfmId);

                List<SwModuleActivationInfoV1> items = _repoSwModulesActivationInfo.SearchForWfm(wfmId);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwModuleActivationInfoV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.SwModuleCode?.Validate(TrnFilterMode.Equal);

            filters.SwModuleName?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.SwModuleDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.SwModuleApplication?.Validate(TrnFilterMode.Equal);

            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);

            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.isActive?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<SwModuleActivationInfoV1> Update(SwModuleActivationInfoV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

                if (dto.Id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                if (!dto.IsActive.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ActivationStatus);

                UnitOfWork.Transactional(inTransaction => dto = _repoSwModulesActivationInfo.Update(dto));

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwModuleActivationInfo.ToKvp(dto?.Id));

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<SwModuleActivationInfoV1>> UpdateForDataSetApi(List<SwModuleActivationInfoV1> dtoItems)
        {
            try
            {
                var items = UpdateForDataSet(dtoItems);

                var outcome = items.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwModuleActivationInfoV1> UpdateForDataSet(List<SwModuleActivationInfoV1> dtoItems)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwModuleActivationInfo);

                List<SwModuleActivationInfoV1> items = new List<SwModuleActivationInfoV1>();

                UnitOfWork.Transactional(inTransaction =>
                {
                    foreach (SwModuleActivationInfoV1 dto in dtoItems)
                    {
                        items.Add(_repoSwModulesActivationInfo.Update(dto));
                    }
                });

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool IsModuleCodeEnabled(string companyId, string code)
        {
            try
            {
                if (companyId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (code.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

                bool isEnabled = _repoSwModulesActivationInfo.IsModuleCodeEnabled(companyId, code);
                return isEnabled;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<string> SearchForEnabledModuleCodes(string companyId, params string[] codes)
        {
            try
            {
                if (companyId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (codes.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Codes);

                var enabledCodes = _repoSwModulesActivationInfo.SearchForEnabledModuleCodes(companyId, codes);
                return enabledCodes;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}