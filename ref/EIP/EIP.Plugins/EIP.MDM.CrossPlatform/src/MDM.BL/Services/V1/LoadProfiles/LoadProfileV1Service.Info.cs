using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public partial class LoadProfileV1Service : MdmV1Service<IMdmUnitOfWork>, ILoadProfileV1Service
    {
        public TrnDataOutcome<TrnDto> LoadForApi(LoadProfileInfoV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                LoadProfileInfoV1 item = Load(constraints, supplyPointCode);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(LoadProfileInfoV1Constraints constraints, LoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<LoadProfileInfoV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(LoadProfileInfoV1Constraints constraints, LoadProfileInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<LoadProfileInfoV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private LoadProfileInfoV1 Load(LoadProfileInfoV1Constraints constraints, string supplyPointCode)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                var items = _repoLoadProfile.Load(constraints, supplyPointCode);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<LoadProfileInfoV1> Search(LoadProfileInfoV1Constraints constraints, LoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repoLoadProfile.Search(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(LoadProfileInfoV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Granularity.ToKvp(constraints.Granularity));

            if (constraints.DayFrom > DateTime.DaysInMonth(constraints.YearFrom, constraints.MonthFrom))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DayFrom.ToKvp(constraints.DayFrom));

            if (constraints.DayTo > DateTime.DaysInMonth(constraints.YearTo, constraints.MonthTo))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DayFrom.ToKvp(constraints.DayTo));

            DateTime dateFrom = new DateTime(constraints.YearFrom, constraints.MonthFrom, constraints.DayFrom);
            DateTime dateTo = new DateTime(constraints.YearTo, constraints.MonthTo, constraints.DayTo);

            if (dateFrom > dateTo)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DateFrom.ToKvp(dateFrom));
        }

        public void ValidateSearchFilters(LoadProfileInfoV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Timestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
        }
    }
}
