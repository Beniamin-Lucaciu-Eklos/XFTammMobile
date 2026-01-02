using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour
{
    public partial class QuarterHourLoadProfileV1Service : MdmV1Service<IMdmUnitOfWork>, IQuarterHourLoadProfileV1Service
    {
        private readonly IQuarterHourLoadProfileV1Repository _repoQuarterHourLoadProfiles;
        private readonly IQuarterHourLoadProfileRawDataV1Repository _repoBufQuarterHourLoadProfiles;
        private readonly IQuarterHourLoadProfileExportV1Repository _repoExportQuarterHourLoadProfiles;
        private readonly IQuarterHourLoadProfileV1MdmMRepository _repoMdmMMeasures;
        private readonly ICompanySettingV1Repository _repoCompanySettings;

        private const int CompanyModesIntervalReloadMinutes = 3;
        private static readonly object _companyModesMappingLock = new object();
        private static string _defaultCompanyInternalId;
        private static string _defaultCompanyMode;
        private static DateTime _companyModesMappingLastUpdate = DateTime.MinValue;

        public QuarterHourLoadProfileV1Service(IQuarterHourLoadProfileV1Repository repoQuarterHourLoadProfiles, IQuarterHourLoadProfileRawDataV1Repository repoBufQuarterHourLoadProfiles, 
            IQuarterHourLoadProfileV1MdmMRepository repoMdmMMeasures, IQuarterHourLoadProfileExportV1Repository repoExportQuarterHourLoadProfiles, ICompanySettingV1Repository repoCompanySettings)
        {
            _repoQuarterHourLoadProfiles = repoQuarterHourLoadProfiles;
            _repoBufQuarterHourLoadProfiles = repoBufQuarterHourLoadProfiles;
            _repoMdmMMeasures = repoMdmMMeasures;
            _repoCompanySettings = repoCompanySettings;
            _repoExportQuarterHourLoadProfiles = repoExportQuarterHourLoadProfiles;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoQuarterHourLoadProfiles.UnitOfWork = UnitOfWork;
            _repoBufQuarterHourLoadProfiles.UnitOfWork = UnitOfWork;
            _repoMdmMMeasures.UnitOfWork = UnitOfWork;
            _repoCompanySettings.UnitOfWork = UnitOfWork;
            _repoExportQuarterHourLoadProfiles.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(QuarterHourlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                QuarterHourlyLoadProfileAggregatedV1 item = Load(constraints, supplyPointCode);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> LoadRateStatistics(QuarterHourlyLoadProfileV1Constraints constraints, string supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                constraints.DayFrom = 1;

                constraints.DayTo = DateTime.DaysInMonth(constraints.YearFrom, constraints.MonthFrom);
                ValidateSearchConstraints(constraints);

                DateTime dateFrom = new DateTime(constraints.YearFrom, constraints.MonthFrom, 1);
                DateTime dateTo = new DateTime(constraints.YearTo, constraints.MonthTo, DateTime.DaysInMonth(constraints.YearFrom, constraints.MonthFrom));
                //if (dateFrom != dateTo)
                //    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DateFrom.ToKvp(dateFrom));

                if (string.IsNullOrEmpty(supplyPointCode))
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                var items = _repoQuarterHourLoadProfiles.LoadRateStatistics(constraints.Service, constraints.Version, constraints.PhysicalQuantity, dateFrom, dateTo, supplyPointCode);


                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<QuarterHourlyLoadProfileAggregatedV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<QuarterHourlyIntervalLoadProfileAggregatedV1> items = SearchAdapterForReport(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<QuarterHourlyIntervalLoadProfileAggregatedV1> SearchAdapterForReport(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var itemsSearch = Search(constraints, filters, settings);

                var items = new List<QuarterHourlyIntervalLoadProfileAggregatedV1>();

                itemsSearch.ForEach(item =>
                {
                    List<QuarterHourlyIntervalLoadProfileAggregatedV1> adapter = item;
                    items.AddRange(adapter);
                });

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private QuarterHourlyLoadProfileAggregatedV1 Load(QuarterHourlyLoadProfileV1Constraints constraints, string supplyPointCode)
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

                var items = _repoQuarterHourLoadProfiles.LoadQuarterHourly(constraints.Service, constraints.Version, constraints.PhysicalQuantity, dateFrom, supplyPointCode);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<QuarterHourlyLoadProfileAggregatedV1> Search(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = new List<QuarterHourlyLoadProfileAggregatedV1>();

                if (constraints.Granularity == MdmLoadProfileGranularity.QuarterHourly)
                    items = _repoQuarterHourLoadProfiles.SearchQuarterHourly(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
     
        public void ValidateSearchConstraints(QuarterHourlyLoadProfileV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));

            if (!constraints.Granularity.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Granularity.ToKvp(constraints.Granularity));

            if (!constraints.PhysicalQuantity.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity.ToKvp(constraints.PhysicalQuantity));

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

        public void ValidateSearchFilters(QuarterHourlyLoadProfileV1Filters filters)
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

        public TrnDataOutcome<List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>>> CreateForDataSet(IEnumerable<QuarterHourLoadProfileRawDataV1> dtoItems, MdmExternalDataSource source, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (dtoItems.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.QuarterHourLoadProfile);

                List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>> dtoItemsOutcome = new();

                List<InternalQuarterHourLoadProfileRawDataV1> internalItems = new();

                var dtNow = DateTime.Now;

                Func<QuarterHourLoadProfileRawDataV1, string> buildExternalId = (item) =>
                {
                    var extId = !item.ExternalId.IsNullOrWhiteSpace() ? item.ExternalId : item.SerializeAsJson(UnitOfWork.Context);
                    return extId;
                };

                if (source == MdmExternalDataSource.Hes)
                    TryUpdateGMEAcquiredMetric(dtoItems.Count());

                foreach (var dtoItem in dtoItems)
                {
                    try
                    {
                        Validate(dtoItem);
                        // assume TAMM in Italy only
                        var internalItem = new InternalQuarterHourLoadProfileRawDataV1(dtoItem, source, dtNow, TrnTimeZone.WestEuropeStandardTime);
                        internalItems.Add(internalItem);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        dtoItemsOutcome.Add(ex.AsError<QuarterHourLoadProfileRawDataV1>(buildExternalId(dtoItem)));
                    }
                }

                try
                {
                    var bulkInsertOutcome = _repoBufQuarterHourLoadProfiles.CreateForDataSet(internalItems);
                    if (bulkInsertOutcome != null && bulkInsertOutcome.Count > 0)
                    {
                        dtoItemsOutcome.AddRange(bulkInsertOutcome.Select(tt => tt.AsSuccess<QuarterHourLoadProfileRawDataV1>(buildExternalId(tt))));
                    }
                }
                catch (Exception)
                {
                    foreach (var internalItem in internalItems)
                    {
                        TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1> itemOutcome = null;
                        try
                        {
                            var createdItem = _repoBufQuarterHourLoadProfiles.Create(internalItem);
                            itemOutcome = createdItem.AsSuccess<QuarterHourLoadProfileRawDataV1>(buildExternalId(internalItem));
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
                            itemOutcome = ex.AsError<QuarterHourLoadProfileRawDataV1>(buildExternalId(internalItem));
                        }

                        dtoItemsOutcome.Add(itemOutcome);
                    }
                }

                if (source == MdmExternalDataSource.Hes)
                {
                    var successDtos = dtoItemsOutcome.Where(i => i.Status == TrnDataOutcomeStatus.Success);
                    TryUpdateGMEInsertedMetric(successDtos.Count());
                }

                var outcome = BuildDataOutcome(dtoItemsOutcome, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void Validate(QuarterHourLoadProfileRawDataV1 item)
        {
            if (item == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.QuarterHourLoadProfile);

            if (item.DeviceSerialNumber.IsNullOrWhiteSpace() && item.RemoteReadingId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.DeviceSerialNumber, MdmProperty.RemoteReadingId });

            if (!item.Timestamp.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timestamp);

            if (!item.PhysicalQuantity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity);

            if (!item.PhysicalQuantity.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity.ToKvp(item.PhysicalQuantity));

            if (item.Values.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Values);

            if (item.Checks.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Checks);
        }
        /// <summary>
        /// retrive companyIds ONLY for companies having CON1 module enabled
        /// </summary>
        /// <returns></returns>
        private List<string> LoadCompanyIdItemsForRetiEnergiaMeasurements()
        {
            List<string> companyIdItems = new List<string>();

            List<CompanyMainInfoV1> companiesWithModuleEnabled = UnitOfWork.Framework.SearchForCompaniesWithModuleEnabled(MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface, new TrnSearchSettingsV1());

            if (companiesWithModuleEnabled != null && companiesWithModuleEnabled.Count > 0)
            {
                companyIdItems = companiesWithModuleEnabled.Select(x => x.Id).ToList();
            }

            return companyIdItems;
        }

        private (string internalId, string mode) LoadDefaultCompanyInternalIdAndMode()
        {
            string internalId = string.Empty;
            string mode = string.Empty;
            try
            {
                var metricSettings = UnitOfWork.Framework.LoadMetricsSettings();
                if (metricSettings != null && !metricSettings.MetricsDefaultIDN.IsNullOrEmpty())
                {
                    internalId = metricSettings.MetricsDefaultIDN;
                }

                var companyInternalIdEipModeMapping = new ConcurrentDictionary<string, string>();
                UnitOfWork.Framework.LoadCompanyModes(companyInternalIdEipModeMapping);
                if (!companyInternalIdEipModeMapping.TryGetValue(internalId, out mode))
                {
                    UnitOfWork.Logger.WriteError($"Cannot get company mode for internal Id: {internalId}");
                    mode = string.Empty;
                }

                return (internalId, mode);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot load default company internal Id and mode: {ex.Message}");
                throw;
            }
        }

        private static bool IsDefaultCompanyInternalIdAndModeUpToDate()
        {
            bool result;
            var now = DateTime.Now;

            lock (_companyModesMappingLock)
            {
                result = _companyModesMappingLastUpdate.AddMinutes(CompanyModesIntervalReloadMinutes) > now;
            }

            return result;
        }

        private static (string internalId, string mode) GetCurrentDefaultCompanyInternalIdAndMode()
        {
            string internalId;
            string mode;

            lock (_companyModesMappingLock)
            {
                internalId = _defaultCompanyInternalId;
                mode = _defaultCompanyMode;
            }

            return (internalId, mode);
        }

        private static void UpdateCurrentDefaultCompanyInternalIdAndMode(string internalId, string mode)
        {
            var now = DateTime.Now;

            lock (_companyModesMappingLock)
            {
                _defaultCompanyInternalId = internalId;
                _defaultCompanyMode = mode;
                _companyModesMappingLastUpdate = now;
            }
        }

        private (string internalId, string mode) GetDefaultCompanyInternalIdAndMode()
        {
            string internalId = string.Empty;
            string mode = string.Empty;

            try
            {
                if (IsDefaultCompanyInternalIdAndModeUpToDate())
                {
                    return GetCurrentDefaultCompanyInternalIdAndMode();
                }
                else
                {
                    (internalId, mode) = LoadDefaultCompanyInternalIdAndMode();

                    UpdateCurrentDefaultCompanyInternalIdAndMode(internalId, mode);
                
                    return (internalId, mode);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot get default company internal Id and mode: {ex.Message}");

                // If some error occurs loading configuration, avoid to raise too many exceptions. In the meantime,
                // return empty internal Id and mode and retry after the reload interval
                UpdateCurrentDefaultCompanyInternalIdAndMode(string.Empty, string.Empty);

                return (string.Empty , string.Empty);
            }
        }

        private void TryUpdateGMEAcquiredMetric(int nItems)
        {
            try
            {
                (string companyInternalId, string companyMode) = GetDefaultCompanyInternalIdAndMode();

                UnitOfWork.Metrics.LoadProfiles.GMEAcquiredMessages.Add(
                        nItems,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot update metric for GME acquired load profiles: {ex.Message}");
            }
        }

        private void TryUpdateGMEInsertedMetric(int nItems)
        {
            try
            {
                (string companyInternalId, string companyMode) = GetDefaultCompanyInternalIdAndMode();

                UnitOfWork.Metrics.LoadProfiles.GMEInsertedItems.Add(
                        nItems,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot update metric for GME inserted load profiles: {ex.Message}");
            }
        }
    }
}
