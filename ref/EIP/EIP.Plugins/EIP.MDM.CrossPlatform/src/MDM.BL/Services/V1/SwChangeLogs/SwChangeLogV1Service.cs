using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwChangeLogs
{
    public class SwChangeLogV1Service : MdmV1Service<IMdmUnitOfWork>, ISwChangeLogV1Service
    {
        private readonly ISwChangeLogV1Repository _repoSwChangeLogs;
        private TrnEnumArrayFilter<TrnLanguage> _languageFilter;

        public SwChangeLogV1Service(ISwChangeLogV1Repository repoSwChangeLogs)
        {
            _repoSwChangeLogs = repoSwChangeLogs;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwChangeLogs.UnitOfWork = UnitOfWork;
            _languageFilter = new TrnEnumArrayFilter<TrnLanguage>(UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault());
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwChangeLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwChangeLogV1> items = Search(filters, _languageFilter, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SwChangeLogV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SwChangeLogV1> items = Search(filters, _languageFilter, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwChangeLogV1> Search(SwChangeLogV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<SwChangeLogV1> items = _repoSwChangeLogs.Search(filters, language, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwChangeLogV1Filters filters)
        {
            filters.Application?.Validate(TrnFilterMode.Equal);

            filters.Date?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.DeploymentDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
        }
    }
}