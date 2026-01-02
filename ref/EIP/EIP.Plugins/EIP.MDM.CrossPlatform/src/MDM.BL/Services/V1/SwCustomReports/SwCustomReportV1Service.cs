using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwCustomReports;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwCustomReports
{
    public class SwCustomReportV1Service : MdmV1Service<IMdmUnitOfWork>, ISwCustomReportV1Service
    {
        private readonly ISwCustomReportV1Repository _repoSwCustomReports;

        public SwCustomReportV1Service(ISwCustomReportV1Repository repoSwCustomReports)
        {
            _repoSwCustomReports = repoSwCustomReports;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwCustomReports.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwCustomReportV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private SwCustomReportV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                SwCustomReportV1 item = _repoSwCustomReports.Load(id);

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

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwCustomReportV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwCustomReportV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwCustomReportV1> Search(SwCustomReportV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<SwCustomReportV1> items = _repoSwCustomReports.Search(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SwCustomReportV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<SwCustomReportV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForCustomReport(SwCustomReportV1ExecutionFilters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<dynamic> items = _repoSwCustomReports.SearchForCustomReport(filters, settings);
                TrnDtoCollection dtoItems = items.GetAllProperties(UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwCustomReportV1Filters filters)
        {
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public void ValidateSearchFiltersForExecution(SwCustomReportV1ExecutionFilters filters)
        {
            if (filters.Id.IsNullOrEmpty() && filters.RawQuery.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id, MdmProperty.RawQuery);

            filters.Interval?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between, TrnFilterMode.Equal }, TrnFilterMode.Between);
        }
    }
}