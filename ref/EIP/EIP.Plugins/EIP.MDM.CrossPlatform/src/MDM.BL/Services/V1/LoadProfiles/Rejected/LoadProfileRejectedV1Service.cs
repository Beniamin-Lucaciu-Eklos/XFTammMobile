using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.Rejected
{
    public class LoadProfileRejectedV1Service : MdmV1Service<IMdmUnitOfWork>, ILoadProfileRejectedV1Service
    {
        private readonly ILoadProfileRejectedV1Repository _repoLoadProfileRejected;

        public LoadProfileRejectedV1Service(ILoadProfileRejectedV1Repository repoLoadProfileRejected)
        {
            _repoLoadProfileRejected = repoLoadProfileRejected;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoLoadProfileRejected.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<LoadProfileRejectedV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<LoadProfileRejectedV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<LoadProfileRejectedV1> Search(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repoLoadProfileRejected.SearchForRejected(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(LoadProfileRejectedV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Granularity.ToKvp(constraints.Granularity));

            if (!(constraints.Year > 2000))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.YearTo.ToKvp(constraints.Year));

            if (!(constraints.Month >= 1 && constraints.Month <= 12))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.MonthTo.ToKvp(constraints.Month));
        }

        public void ValidateSearchFilters(LoadProfileRejectedV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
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
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.MeterSizeClass?.Validate(TrnFilterMode.Equal);
            filters.DeviceStatus?.Validate(TrnFilterMode.Equal);
        }
    }
}
