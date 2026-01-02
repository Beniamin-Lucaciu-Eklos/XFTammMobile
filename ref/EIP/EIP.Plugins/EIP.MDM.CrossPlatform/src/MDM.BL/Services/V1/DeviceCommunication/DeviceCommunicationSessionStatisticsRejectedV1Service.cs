using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication
{

    public partial class DeviceCommunicationSessionStatisticsRejectedV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceCommunicationSessionStatisticsRejectedV1Service
    {
        private readonly IDeviceCommunicationSessionStatisticsRejectedV1Repository _repo;

        public DeviceCommunicationSessionStatisticsRejectedV1Service(IDeviceCommunicationSessionStatisticsRejectedV1Repository repo)
        {
            _repo = repo;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchExtendedForApi(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceCommunicationSessionStatisticsRejectedExtendedV1> items = SearchForExtended(constraints, filters, settings);

                TrnDtoCollection apiDtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<DeviceCommunicationSessionStatisticsRejectedV1> items = SearchForExtended(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<DeviceCommunicationSessionStatisticsRejectedExtendedV1> SearchForExtended(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repo.SearchForExtended(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints)
        {
            if (!constraints.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service.Value));
        }

        public void ValidateSearchFilters(DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.DeviceId?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.DeviceService?.Validate(TrnFilterMode.Equal);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceSizeClass?.Validate(TrnFilterMode.Equal);
            filters.DeviceStatus?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointId?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.CustomerId?.Validate(TrnFilterMode.Equal);
            filters.CustomerDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.CustomerCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Source?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
            filters.Date?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Result?.Validate(TrnFilterMode.Equal);
            filters.FailReason?.Validate(TrnFilterMode.Equal);
            filters.Mode?.Validate(TrnFilterMode.Equal);
            filters.LastHesStrategyStep?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CompanyDescription?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like, TrnFilterMode.NotEqual }, TrnFilterMode.Like);
        }
    }
}