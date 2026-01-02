using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.Tamm.Abstractions;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public partial class HourlyLoadProfileV1Service : MdmV1Service<IMdmUnitOfWork>, IHourlyLoadProfileV1Service
    {
        private static readonly RetiAmmProxySettingsV1 _defaultProxySettings = new()
        {
            IsTammMobileGasKeyRequestProxyEnabled = false,
            IsTammMobileWaterKeyRequestProxyEnabled = false,
            IsTammMobileGasDataProxyEnabled = false,
            IsTammMobileWaterDataProxyEnabled = false,
            Url = string.Empty
        };

        private readonly IQuarterHourLoadProfileV1Repository _repoQuarterHourLoadProfiles;
        private readonly IHourlyLoadProfileRawDataV1Repository _repoHourlyLoadProfileRawData;
        private readonly IUnknownHourlyLoadProfileExportV1Repository _repoUnknownExportHourlyLoadProfile;

        public HourlyLoadProfileV1Service(IQuarterHourLoadProfileV1Repository repoQuarterHourLoadProfiles, IHourlyLoadProfileRawDataV1Repository repoHourlyLoadProfileRawData, IUnknownHourlyLoadProfileExportV1Repository repoUnknownExportHourlyLoadProfile)
        {
            _repoQuarterHourLoadProfiles = repoQuarterHourLoadProfiles;
            _repoHourlyLoadProfileRawData = repoHourlyLoadProfileRawData;
            _repoUnknownExportHourlyLoadProfile = repoUnknownExportHourlyLoadProfile;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();
            
            _repoQuarterHourLoadProfiles.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(HourlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                HourlyLoadProfileAggregatedV1 item = Load(constraints, supplyPointCode);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<HourlyLoadProfileAggregatedV1> items = Search(constraints, filters, settings);

                TrnDtoCollection apiDtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<HourlyLoadProfileAggregatedV1> items = Search(constraints, filters, settings);

                TrnDtoCollection apiDtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private HourlyLoadProfileAggregatedV1 Load(HourlyLoadProfileV1Constraints constraints, string supplyPointCode)
        {
            try
            {
                ValidateSearchConstraints(constraints);

                DateTime dateFrom = new DateTime(constraints.YearFrom, constraints.MonthFrom, constraints.DayFrom);
                DateTime dateTo = new DateTime(constraints.YearTo, constraints.MonthTo, constraints.DayTo);

                if (dateFrom != dateTo)
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DateFrom.ToKvp(dateFrom));

                if (string.IsNullOrEmpty(supplyPointCode))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                var items = _repoQuarterHourLoadProfiles.LoadHourly(constraints.Service, constraints.Version, constraints.PhysicalQuantity, dateFrom, supplyPointCode);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<HourlyLoadProfileAggregatedV1> Search(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repoQuarterHourLoadProfiles.SearchHourly(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(HourlyLoadProfileV1Constraints constraints)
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

        public void ValidateSearchFilters(HourlyLoadProfileV1Filters filters)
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
            filters.Source?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<HourlyLoadProfileRawDataV1>>> CreateForTammMobileDataSet(IEnumerable<TammMobileHourlyLoadProfileRawDataV1> dtoItems, MdmExternalDataSource source, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count() == 0)
                {
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HourlyLoadProfile);
                }

                IEnumerable<string> companyIds = dtoItems
                    .Select(i => i.CompanyId).Where(x => !x.IsNullOrEmpty())
                    .Distinct();

                Dictionary<string, RetiAmmProxySettingsV1> proxySettings = new();
                foreach (string companyId in companyIds)
                {
                    proxySettings.Add(companyId, UnitOfWork.Framework.LoadRetiAmmProxySettings(companyId) ?? _defaultProxySettings);
                }

                List<TrnDataItemOutcome<HourlyLoadProfileRawDataV1>> dataItemOutcomes = new();
                List<InternalTammMobileHourlyLoadProfileRawDataV1> internalItems = new();

                DateTime dtNow = DateTime.Now;

                foreach (var dtoItem in dtoItems)
                {
                    try
                    {
                        dtoItem.ExternalId = dtoItem.ExternalId.IfNullOrWhiteSpace(() => dtoItem.SerializeAsJson(UnitOfWork.Context));
                        Validate(dtoItem);
                        dtoItem.NormalizeDeviceRawInfo();

                        if ((dtoItem.Service == MdmServiceKind.Gas && proxySettings.ContainsKey(dtoItem.CompanyId) && proxySettings[dtoItem.CompanyId].IsTammMobileGasDataProxyEnabled)
                            || (dtoItem.Service == MdmServiceKind.Water && proxySettings.ContainsKey(dtoItem.CompanyId) && proxySettings[dtoItem.CompanyId].IsTammMobileWaterDataProxyEnabled))
                        {
                            internalItems.Add(dtoItem.ToInternalTammMobileHourlyLoadProfileRawDataV1(source, dtNow));
                        }
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        dataItemOutcomes.Add(ex.AsError<HourlyLoadProfileRawDataV1>(dtoItem.ExternalId));
                    }
                }

                try
                {
                    var bulkInsertOutcome = _repoHourlyLoadProfileRawData.CreateForTammMobileDataSet(internalItems);
                    if (bulkInsertOutcome != null && bulkInsertOutcome.Count > 0)
                    {
                        dataItemOutcomes.AddRange(bulkInsertOutcome.Select(tt => tt.AsSuccess<HourlyLoadProfileRawDataV1>(tt.ExternalId)));
                    }
                }
                catch (Exception)
                {
                    foreach (var item in internalItems)
                    {
                        TrnDataItemOutcome<HourlyLoadProfileRawDataV1> itemOutcome = null;
                        try
                        {
                            var createdItem = _repoHourlyLoadProfileRawData.CreateTammMobile(item);
                            itemOutcome = (settings.DataItemIncluded ? createdItem : null).AsSuccess<HourlyLoadProfileRawDataV1>(item.ExternalId);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
                            var outcomeException = new TrnDataOperationException();
                            itemOutcome = outcomeException.AsError<HourlyLoadProfileRawDataV1>(item.ExternalId);
                        }

                        dataItemOutcomes.Add(itemOutcome);
                    }
                }

                var outcome = BuildDataOutcome(dataItemOutcomes, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void Validate(TammMobileHourlyLoadProfileRawDataV1 item)
        {
            if (item == null)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HourlyLoadProfile);
            }

            if (item.DeviceSerialNumber.IsNullOrWhiteSpace()
                && item.RemoteReadingId.IsNullOrWhiteSpace()
                && item.SupplyPointCode.IsNullOrWhiteSpace())
            {
                throw new TrnMissingParameterException(
                    UnitOfWork.Resources,
                    new string[]
                    {
                        MdmProperty.DeviceSerialNumber,
                        MdmProperty.RemoteReadingId,
                        MdmProperty.SupplyPointCode
                    }
                );
            }

            if (!item.Timestamp.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timestamp);
            }

            if (!item.PhysicalQuantity.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity);
            }

            if (!item.PhysicalQuantity.HasDefinedValue())
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity.ToKvp(item.PhysicalQuantity));
            }

            if (item.Values.IsNullOrEmpty())
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Values);
            }

            if (item.Checks.IsNullOrEmpty())
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Checks);
            }

            if (item.CompanyId.IsNullOrWhiteSpace())
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
            }

            if (!item.Service.HasDefinedValue())
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(item.Service));
            }

            if (item.Service != MdmServiceKind.Gas && item.Service != MdmServiceKind.Water)
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(item.Service));
            }
        }
    }
}