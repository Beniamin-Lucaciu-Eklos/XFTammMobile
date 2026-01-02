using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData
{
    public class CurrentDeviceDataV1Service : MdmV1Service<IMdmUnitOfWork>, ICurrentDeviceDataV1Service
    {
        private readonly IDeviceDataV1Repository _repo;

        public CurrentDeviceDataV1Service(IDeviceDataV1Repository repo)
        {
            _repo = repo;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedApi(CurrentDeviceDataV1Constraints constraints, string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                DeviceDataExtendedV1 item = LoadForExtended(constraints, id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForExtendedApi(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceDataExtendedV1> items = SearchForExtended(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceDataExtendedV1 LoadForExtended(CurrentDeviceDataV1Constraints constraints, string id)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                var items = _repo.LoadForCurrentDeviceDataExtended(constraints.Service, id);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceDataExtendedV1> SearchForExtended(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repo.SearchForCurrentDeviceDataExtended(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(CurrentDeviceDataV1Constraints constraints, CurrentDeviceDataV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<DeviceDataExtendedV1> items = SearchForExtended(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(CurrentDeviceDataV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(CurrentDeviceDataV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.DeviceId?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceSizeClass?.Validate(TrnFilterMode.Equal);
            filters.DeviceStatus?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.CustomerId?.Validate(TrnFilterMode.Equal);
            filters.CustomerDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.CustomerCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Code?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.Period?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.Category?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
        }
    }
}