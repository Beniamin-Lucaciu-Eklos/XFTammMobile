using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwProfiles
{
    public class SwProfileV1Service : MdmV1Service<IMdmUnitOfWork>, ISwProfileV1Service
    {
        private readonly ISwProfileV1Repository _repoSwProfiles;

        public SwProfileV1Service(ISwProfileV1Repository repoSwProfiles)
        {
            _repoSwProfiles = repoSwProfiles;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwProfiles.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwProfileV1 item = Load(id, true);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForWfmApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwProfileV1 item = Load(id, false);

                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(item.Company.Id);

                TammMobileProfileV1 tammMobileProfile = item;

                TrnDto dto = tammMobileProfile.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwProfileV1 Load(string id, bool includeMenuItems)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwProfileV1 item = _repoSwProfiles.Load(id, includeMenuItems);

                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                item.SwModules = SearchForCompanyEnabledModuleCodes(item.Company.Id);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwModuleBaseInfoV1> SearchForCompanyEnabledModuleCodes(string companyId)
        {
            var items = new List<SwModuleBaseInfoV1>();

            if (!companyId.IsNullOrWhiteSpace())
            {
                var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, MdmSwSettingConstants.ModuleCodes.ToArray());
                if (!enabledModules.IsNullOrEmpty())
                    enabledModules.ForEach(x => items.Add(new SwModuleBaseInfoV1 { InternalCode = x }));
            }

            return items;
        }

        public TrnDtoCollection SearchForReport(SwProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SwProfileReducedV1> items = SearchForReduced(true, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwProfileReducedV1> items = SearchForReduced(true, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchAvailableSwProfilesForLoggedUserApi(SwProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwProfileReducedV1> items = SearchAvailableSwProfilesForLoggedUser(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwProfileReducedV1> SearchAvailableSwProfilesForLoggedUser(SwProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var availableCompanies = UnitOfWork.Framework.SearchForLoggedUserAvailableCompanies(new CompanyV1Filters(), new TrnSearchSettingsV1())?.Select(x => x.Id).ToArray() ?? new string[] { };

                filters = filters ?? new SwProfileV1Filters();

                if (filters.CompanyId.IsApplicable())
                {
                    var allowedValues = RemoveNotAllowedCompanies(filters.CompanyId.Value, availableCompanies);
                    filters.CompanyId = new TrnStringArrayFilter(allowedValues?.ToArray());
                }

                if (!filters.CompanyId.IsApplicable())
                    filters.CompanyId = new TrnStringArrayFilter(availableCompanies);

                var items = SearchForReduced(false, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwProfileReducedV1> SearchForReduced(bool applyLoggedUserRules, SwProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (applyLoggedUserRules)
                    ApplyLoggedUserRulesToSearchFilters(filters);

                ValidateSearchFilters(filters);

                List<SwProfileReducedV1> items = _repoSwProfiles.SearchForReduced(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ApplyLoggedUserRulesToSearchFilters(SwProfileV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public void ValidateSearchFilters(SwProfileV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.Application?.Validate(TrnFilterMode.Equal);

            filters.CompanyId?.Validate(TrnFilterMode.Equal);

            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.CompanyProfileId?.Validate(TrnFilterMode.Equal);

            filters.CompanyProfileDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
        }

        public TrnDataOutcome<SwProfileV1> Create(SwProfileV1 dto)
        {
            try
            {
                ValidateData(dto, TrnEditMode.Create);

                UnitOfWork.Transactional(inTransaction => dto = _repoSwProfiles.Create(dto));

                dto.SwModules = SearchForCompanyEnabledModuleCodes(dto.Company?.Id);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SwProfileV1> Update(SwProfileV1 dto)
        {
            try
            {
                ValidateData(dto, TrnEditMode.Update);
                ValidateBusinessRules(dto, TrnEditMode.Update);

                dto = _repoSwProfiles.Update(dto);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwProfile.ToKvp(dto?.Id));

                dto.SwModules = SearchForCompanyEnabledModuleCodes(dto.Company?.Id);

                var outcome = dto.AsCompleted();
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

                var swProfile = _repoSwProfiles.LoadForReduced(id);

                if (swProfile == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwProfile.ToKvp(id));

                ValidateBusinessRules(swProfile, TrnEditMode.Delete);

                var result = _repoSwProfiles.Delete(id);

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> DeleteForDataSet(List<string> idItems)
        {
            try
            {
                if (idItems == null || idItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                idItems.ForEach(id =>
                {
                    if (id.IsNullOrWhiteSpace())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                    var swProfile = _repoSwProfiles.LoadForReduced(id);

                    if (swProfile == null)
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.SwProfile.ToKvp(id));

                    ValidateBusinessRules(swProfile, TrnEditMode.Delete);
                });

                var result = _repoSwProfiles.DeleteForDataSet(idItems);

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateData(SwProfileV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPoint);

            if (dto.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (dto.Company.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!dto.Application.HasValue())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Application);

            if (!dto.Kind.HasValue())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Kind);

            if (dto.Company == null || dto.Company.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            if (dto.SwMenuItems == null || dto.SwMenuItems.Count == 0)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwMenuItems);
        }

        private void ValidateBusinessRules(SwProfileReducedV1 dto, TrnEditMode editMode)
        {
            if (editMode == TrnEditMode.Update || editMode == TrnEditMode.Delete)
            {
                bool hasAdminPermission = _repoSwProfiles.HasAdminPermission(dto.Id);

                if (hasAdminPermission)
                {
                    var erroMessage = string.Format(UnitOfWork.Resources.GetResource("OperationFailedEditProfileNotAllowedMask", UnitOfWork.Context.User.GetCultureInfo()), dto.Description);
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, erroMessage);
                }
            }

            if (editMode == TrnEditMode.Delete && _repoSwProfiles.isProfileConnected(dto.Id))
            {
                var erroMessage = string.Format(UnitOfWork.Resources.GetResource("OperationFailedDeleteProfileNotAllowedMask", UnitOfWork.Context.User.GetCultureInfo()), dto.Description);
                throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, erroMessage);
            }
        }

        public List<SwMenuItemV1> SearchForLoggedUserEnabledSwMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwMenuItemV1> items = _repoSwProfiles.SearchForUserEnabledSwMenus(UnitOfWork.Context.User.Id, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwMenuItemV1> SearchForSwProfileMenus(string profileId, SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwMenuItemV1> items = _repoSwProfiles.SearchForSwProfileMenus(profileId, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwMenuItemV1> SearchForCompanyAllowedMenus(SwMenuItemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwMenuItemV1> items = _repoSwProfiles.SearchForCompanyAllowedMenus(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwFeatureV1> SearchForCompanyAllowedFeatures(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwFeatureV1> items = _repoSwProfiles.SearchForCompanyAllowedFeatures(filters, settings);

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