using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public class MonthlyLoadProfileV1Service : MdmV1Service<IMdmUnitOfWork>, IMonthlyLoadProfileV1Service
    {
        private readonly IQuarterHourLoadProfileV1Repository _repoQuarterHourLoadProfiles;

        public MonthlyLoadProfileV1Service(IQuarterHourLoadProfileV1Repository repoQuarterHourLoadProfiles)
        {
            _repoQuarterHourLoadProfiles = repoQuarterHourLoadProfiles;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoQuarterHourLoadProfiles.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MonthlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                MonthlyLoadProfileAggregatedV1 item = Load(constraints, supplyPointCode);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<MonthlyLoadProfileAggregatedV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<MonthlyLoadProfileAggregatedV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private MonthlyLoadProfileAggregatedV1 Load(MonthlyLoadProfileV1Constraints constraints, string supplyPointCode)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                if (supplyPointCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                var items = _repoQuarterHourLoadProfiles.LoadMonthly(constraints, supplyPointCode);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<MonthlyLoadProfileAggregatedV1> Search(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = new List<MonthlyLoadProfileAggregatedV1>();

                if (constraints.Granularity == MdmLoadProfileGranularity.QuarterHourly)
                    items = _repoQuarterHourLoadProfiles.SearchMonthly(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(MonthlyLoadProfileV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (constraints.Version > 0)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Version.ToKvp(constraints.Version));

            if (constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Granularity.ToKvp(constraints.Granularity));

            if (!(constraints.YearFrom > 2000))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.YearFrom.ToKvp(constraints.YearFrom));

            if (!(constraints.YearTo > 2000))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.YearTo.ToKvp(constraints.YearTo));

            if (!(constraints.MonthFrom >= 1 && constraints.MonthFrom <= 12))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.MonthTo.ToKvp(constraints.MonthFrom));

            if (!(constraints.MonthTo >= 1 && constraints.MonthTo <= 12))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.MonthTo.ToKvp(constraints.MonthTo));

            if (constraints.YearFrom > constraints.YearTo)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.YearTo.ToKvp(constraints.YearTo));

            int months = ((constraints.YearTo - constraints.YearFrom) * 12) + constraints.MonthTo - constraints.MonthFrom + 1;
            if (months < 1 || months > 12)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.MonthTo.ToKvp(constraints.MonthTo));
        }

        public void ValidateSearchFilters(MonthlyLoadProfileV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.IsInstalledDevice?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceHesProtocolCode?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SupplyPointCustomer?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ContractConditionPhysicalQuantityRange?.Validate(TrnFilterMode.Equal);
        }
    }
}