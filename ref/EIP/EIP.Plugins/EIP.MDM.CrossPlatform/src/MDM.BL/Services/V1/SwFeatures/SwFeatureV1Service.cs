using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwFeatures
{
    public class SwFeatureV1Service : MdmV1Service<IMdmUnitOfWork>, ISwFeatureV1Service
    {
        private readonly ISwFeatureV1Repository _repoSwFeature;
        private readonly ISwProfileV1Repository _repoSwProfiles;

        public SwFeatureV1Service(ISwFeatureV1Repository repoSwFeature, ISwProfileV1Repository repoSwProfiles)
        {
            _repoSwFeature = repoSwFeature;
            _repoSwProfiles = repoSwProfiles;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwFeature.UnitOfWork = UnitOfWork;
            _repoSwProfiles.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwFeatureV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchBySwProfileForApi(string swProfileId, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                List<SwFeatureV1> items = SearchBySwProfile(swProfileId, settings);

                TrnDtoCollection apiDtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwFeatureV1> SearchBySwProfile(string swProfileId, TrnSearchSettingsV1 settings)
        {
            try
            {
                return _repoSwProfiles.SearchForSwProfileFeatures(swProfileId, settings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SwFeatureV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                List<SwFeatureV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwFeatureV1> Search(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                if (filters.CompanyId.IsApplicable())
                    return UnitOfWork.Framework.SearchForCompanyAllowedFeatures(filters, settings);
                else
                    return _repoSwFeature.Search(filters, settings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwFeatureV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.Kind?.Validate(TrnFilterMode.Equal);

            filters.Application?.Validate(TrnFilterMode.Equal);

            filters.CompanyId?.Validate(TrnFilterMode.Equal);
        }
    }
}