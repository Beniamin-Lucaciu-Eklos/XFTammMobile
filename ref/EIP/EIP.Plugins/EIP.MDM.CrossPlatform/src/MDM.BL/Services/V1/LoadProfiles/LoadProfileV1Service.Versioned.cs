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
        public TrnDataOutcome<TrnDto> LoadForApi(VersionedLoadProfileInfoV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                VersionedLoadProfileInfoV1 item = Load(constraints, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<VersionedLoadProfileInfoV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchChartForApi(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileChartV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<VersionedLoadProfileChartV1> items = SearchForChart(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<VersionedLoadProfileInfoV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private VersionedLoadProfileInfoV1 Load(VersionedLoadProfileInfoV1Constraints constraints, string id)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                var items = _repoLoadProfile.Load(constraints, id);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<VersionedLoadProfileInfoV1> Search(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings)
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

        private List<VersionedLoadProfileChartV1> SearchForChart(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileChartV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);
                ValidateBusinessRules(filters);

                var items = _repoLoadProfile.SearchForChart(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(VersionedLoadProfileInfoV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (constraints.Version > 0)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Version.ToKvp(constraints.Version));
        }

        public void ValidateSearchFilters(VersionedLoadProfileInfoV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.StartsWith }, TrnFilterMode.Like);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceHesProtocolCode?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.StartsWith }, TrnFilterMode.Like);
            filters.CabinCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.PhysicalQuantityCode?.Validate(TrnFilterMode.Equal);
            filters.AvailablePower?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Equal, TrnFilterMode.Between }, TrnFilterMode.Equal);
            filters.ProgressPercentage?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Equal, TrnFilterMode.Between }, TrnFilterMode.Equal);
            filters.PrevalidationResult?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.PhysicalDeliveryPointsCategory?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.ReadingInterval?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.IsSupplyActive?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.Timestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.TAMMAcquisitionDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.DCAcquisitionDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Programming2GDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Commissioning2GDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
        }

        public void ValidateSearchFilters(VersionedLoadProfileChartV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.PhysicalQuantityCode?.Validate(TrnFilterMode.Equal);
            filters.Timestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
        }

        private void ValidateBusinessRules(VersionedLoadProfileChartV1Filters filters)
        {
            bool validateTimestampFilter = (filters.Timestamp.IsApplicable() &&
                filters.Timestamp.Mode == TrnFilterMode.Between &&
                filters.Timestamp.FromValue.HasValue &&
                filters.Timestamp.ToValue.HasValue &&
                filters.Timestamp.ToValue.Value >= filters.Timestamp.FromValue.Value &&
                (filters.Timestamp.ToValue.Value - filters.Timestamp.FromValue.Value).Days <= 7);

            if (!validateTimestampFilter)
            {
                string message = "Invalid Timestamp filter";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            bool validatePhysicalQuantityCodeFilter = (filters.PhysicalQuantityCode != null && filters.PhysicalQuantityCode.IsApplicable() &&
                filters.PhysicalQuantityCode.Mode == TrnFilterMode.Equal &&
                 filters.PhysicalQuantityCode.Value.Count == 1);

            if (!validatePhysicalQuantityCodeFilter)
            {
                string message = "Invalid PhysicalQuantityCode filter";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }
        }
    }
}
