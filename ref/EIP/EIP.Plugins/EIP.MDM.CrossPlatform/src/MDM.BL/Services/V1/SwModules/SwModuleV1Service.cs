using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModules
{
    public class SwModuleV1Service : MdmV1Service<IMdmUnitOfWork>, ISwModuleV1Service
    {
        private readonly ISwModuleV1Repository _repoSwModules;
        private TrnEnumArrayFilter<TrnLanguage> _languageFilter;

        public SwModuleV1Service(ISwModuleV1Repository repoSwModules)
        {
            _repoSwModules = repoSwModules;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwModules.UnitOfWork = UnitOfWork;
            _languageFilter = new TrnEnumArrayFilter<TrnLanguage>(UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault());
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwModuleV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwModuleV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwModuleV1 item = _repoSwModules.Load(id);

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

        public TrnDtoCollection SearchForReport(SwModuleV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnReportSettingsV1 settings)
        {
            throw new NotImplementedException();
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwModuleV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwModuleV1> items = Search(filters, _languageFilter, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwModuleV1> Search(SwModuleV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<SwModuleV1> items = _repoSwModules.Search(filters, language, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwModuleV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Code?.Validate(TrnFilterMode.Equal);

            filters.InternalCode?.Validate(TrnFilterMode.Equal);

            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);

            filters.Application?.Validate(TrnFilterMode.Equal);
        }
    }
}