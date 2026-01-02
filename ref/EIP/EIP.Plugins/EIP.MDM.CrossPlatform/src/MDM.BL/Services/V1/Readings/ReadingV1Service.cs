using NPOI.OpenXmlFormats.Spreadsheet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.WebApi.Query;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings
{
    public partial class ReadingV1Service : MdmV1Service<IMdmUnitOfWork>, IReadingV1Service
    {
        private static readonly RetiAmmProxySettingsV1 _defaultProxySettings = new()
        {
            IsTammMobileGasKeyRequestProxyEnabled = false,
            IsTammMobileWaterKeyRequestProxyEnabled = false,
            IsTammMobileGasDataProxyEnabled = false,
            IsTammMobileWaterDataProxyEnabled = false,
            Url = string.Empty
        };

        private readonly IReadingV1Repository _repoReadings;
        private readonly IReadingRawDataV1Repository _repoReadingsRawData;
        private readonly IReadingExportV1Repository _repoExportReadings;
        private readonly IUnknownReadingExportV1Repository _repoUnknownExportReadings;

        private const int CompanyModesIntervalReloadMinutes = 3;
        private static readonly object _companyModesMappingLock = new object();
        private static string _defaultCompanyInternalId;
        private static string _defaultCompanyMode;
        private static DateTime _companyModesMappingLastUpdate = DateTime.MinValue;

        public ReadingV1Service(IReadingV1Repository repoReadings, IReadingRawDataV1Repository repoBufReadings, IReadingExportV1Repository repoExportReadings, IUnknownReadingExportV1Repository repoUnknownExportReadings)
        {
            _repoReadings = repoReadings;
            _repoReadingsRawData = repoBufReadings;
            _repoExportReadings = repoExportReadings;
            _repoUnknownExportReadings = repoUnknownExportReadings;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoReadings.UnitOfWork = UnitOfWork;
            _repoReadingsRawData.UnitOfWork = UnitOfWork;
            _repoExportReadings.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<ReadingV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<ReadingV1> Search(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var items = _repoReadings.Search(constraints, filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(ReadingV1Constraints constraints, ReadingV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<ReadingV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(ReadingV1Constraints constraints)
        {
        }

        public void ValidateSearchFilters(ReadingV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.SupplyPointCustomer?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.DeviceBrand?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceModel?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.DeviceHesProtocolCode?.Validate(TrnFilterMode.Equal);
            filters.Timestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.PhysicalQuantity?.Validate(TrnFilterMode.Equal);
            filters.ReadingType?.Validate(TrnFilterMode.Equal);
            filters.Source?.Validate(TrnFilterMode.Equal);
            filters.ValidationStatus?.Validate(TrnFilterMode.Equal);
            filters.Origin?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<ReadingV1> Create(ReadingV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Reading);

                dto = _repoReadings.Create(dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnUploadDataSettings ValidateUploadDataSettings(TrnUploadDataSettings settings)
        {
            Guid requestId;
            if (!settings.StartIndexBlock.HasValue) settings.StartIndexBlock = 0;

            switch (settings.TypeRequestUpload)
            {
                case TrnTypeUploadEnums.SendingChunk:
                case TrnTypeUploadEnums.SendingChunkAndCompleteUpload:
                    if (settings.RequestId.HasValue)
                    {
                        if (settings.RequestId.Value == Guid.Empty)
                        {
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.RequestId.ToKvp(settings.RequestId));
                        }
                        else
                        {
                            requestId = settings.RequestId.Value;
                        }
                    }
                    else
                    {
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RequestId);
                    }
                    break;

                case TrnTypeUploadEnums.SingleUpload:
                    requestId = Guid.NewGuid();
                    break;

                default:
                    if (settings.RequestId.HasValue)
                    {
                        throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.RequestId.ToKvp(settings.RequestId));
                    }
                    else
                    {
                        requestId = Guid.Empty;
                    }
                    break;
            }

            settings.RequestId = requestId;
            return settings;
        }

        private List<TrnDataItemOutcome<ReadingRawDataV1>> InternalCreateForDataSet(IEnumerable<ReadingRawDataV1> dtoItems, MdmExternalDataSource source, TrnUploadDataSettings settings)
        {
            var dtoItemsOutcome = new List<TrnDataItemOutcome<ReadingRawDataV1>>();

            var internalItems = new List<InternalReadingRawDataV1>();

            var order = settings.StartIndexBlock ?? 0;

            foreach (var dtoItem in dtoItems)
            {
                ++order;
                try
                {
                    dtoItem.Id = dtoItem.Id.IfNullOrWhiteSpace(() => dtoItem.SerializeAsJson(UnitOfWork.Context));

                    var internalItem = new InternalReadingRawDataV1(dtoItem, source, settings.RequestId, order);
                    Validate(internalItem);

                    InternalReadingRawDataV1DefaultValuesHelper.SetDefaultValues(internalItem, UnitOfWork.Context);

                    internalItems.Add(internalItem);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    dtoItemsOutcome.Add(ex.AsError<ReadingRawDataV1>(dtoItem.Id));
                }
            }

            try
            {
                var bulkInsertOutcome = _repoReadingsRawData.CreateForDataSet(internalItems);
                if (bulkInsertOutcome != null && bulkInsertOutcome.Count > 0)
                {
                    dtoItemsOutcome.AddRange(bulkInsertOutcome.Select(tt => tt.AsSuccess<ReadingRawDataV1>(tt.Id)));
                }
            }
            catch (Exception)
            {
                foreach (var internalItem in internalItems)
                {
                    TrnDataItemOutcome<ReadingRawDataV1> itemOutcome = null;
                    try
                    {
                        var createdItem = _repoReadingsRawData.Create(internalItem);
                        itemOutcome = (settings.DataItemIncluded ? createdItem : null).AsSuccess<ReadingRawDataV1>(internalItem.Id);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<ReadingRawDataV1>(internalItem.Id);
                    }

                    dtoItemsOutcome.Add(itemOutcome);
                }
            }

            return dtoItemsOutcome;
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<ReadingRawDataV1>>> CreateForDataSet(IEnumerable<ReadingRawDataV1> dtoItems, MdmExternalDataSource source, TrnUploadDataSettings settings)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count() == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Reading);

                if (source == MdmExternalDataSource.Hes)
                    TryUpdateGMEAcquiredMetric(dtoItems.Count());

                List<TrnDataItemOutcome<ReadingRawDataV1>> dtoItemsOutcome = InternalCreateForDataSet(dtoItems, source, settings);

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

        public TrnDataOutcome<List<TrnDataItemOutcome<ReadingRawDataV1>>> CreateForTammMobileDataSet(IEnumerable<TammMobileReadingRawDataV1> dtoItems, TrnUploadDataSettings settings)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count() == 0)
                {
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Reading);
                }

                IEnumerable<string> companyIds = dtoItems
                    .Select(i => i.CompanyId).Where(x => !x.IsNullOrEmpty())
                    .Distinct();

                Dictionary<string, RetiAmmProxySettingsV1> proxySettings = new();
                foreach (string companyId in companyIds)
                {
                    proxySettings.Add(companyId, UnitOfWork.Framework.LoadRetiAmmProxySettings(companyId) ?? _defaultProxySettings);
                }

                List<TrnDataItemOutcome<ReadingRawDataV1>> dtoItemsOutcome = new();

                List<InternalTammMobileReadingRawDataV1> internalItems = new();
                List<TammMobileReadingRawDataV1> otherItems = new();

                int order = settings.StartIndexBlock ?? 0;
                DateTime dtNow = DateTime.Now;

                foreach (var dtoItem in dtoItems)
                {
                    order += 1;
                    try
                    {
                        if (!dtoItem.CompanyId.IsNullOrWhiteSpace()
                            && ((dtoItem.Service == MdmServiceKind.Gas && proxySettings.ContainsKey(dtoItem.CompanyId) && proxySettings[dtoItem.CompanyId].IsTammMobileGasDataProxyEnabled)
                                || (dtoItem.Service == MdmServiceKind.Water && proxySettings.ContainsKey(dtoItem.CompanyId) && proxySettings[dtoItem.CompanyId].IsTammMobileWaterDataProxyEnabled)))
                        {
                            dtoItem.Id = dtoItem.Id.IfNullOrWhiteSpace(() => dtoItem.SerializeAsJson(UnitOfWork.Context));
                            ValidateTammMobile(dtoItem);
                            var internalItem = new InternalTammMobileReadingRawDataV1(dtoItem, dtNow, MdmExternalDataSource.Mobile, settings.RequestId, order);

                            InternalReadingRawDataV1DefaultValuesHelper.SetDefaultValues(internalItem, UnitOfWork.Context);
                            internalItems.Add(internalItem);
                        }
                        else
                        {
                            otherItems.Add(dtoItem);
                            order -= 1;
                        }
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        dtoItemsOutcome.Add(ex.AsError<ReadingRawDataV1>(dtoItem.Id));
                    }
                }

                try
                {
                    var bulkInsertOutcome = _repoReadingsRawData.CreateForTammMobileDataSet(internalItems);
                    if (bulkInsertOutcome != null && bulkInsertOutcome.Count > 0)
                    {
                        dtoItemsOutcome.AddRange(bulkInsertOutcome.Select(tt => tt.AsSuccess<ReadingRawDataV1>(tt.Id)));
                    }
                }
                catch (Exception)
                {
                    foreach (var internalItem in internalItems)
                    {
                        TrnDataItemOutcome<ReadingRawDataV1> itemOutcome = null;
                        try
                        {
                            var createdItem = _repoReadingsRawData.CreateTammMobile(internalItem);
                            itemOutcome = (settings.DataItemIncluded ? createdItem : null).AsSuccess<ReadingRawDataV1>(internalItem.Id);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
                            var outcomeException = new TrnDataOperationException();
                            itemOutcome = outcomeException.AsError<ReadingRawDataV1>(internalItem.Id);
                        }
                        dtoItemsOutcome.Add(itemOutcome);
                    }
                }

                if (otherItems.Count > 0)
                {
                    dtoItemsOutcome.AddRange(InternalCreateForDataSet(otherItems, MdmExternalDataSource.Mobile, settings));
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


        private void Validate(InternalReadingRawDataV1 reading)
        {
            if (reading == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Reading);

            if (!reading.PhysicalQuantity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity);

            if (!reading.PhysicalQuantity.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity.ToKvp(reading.PhysicalQuantity.Value));

            if (!reading.ReadingType.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReadingType);

            if (!reading.ReadingType.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ReadingType.ToKvp(reading.ReadingType.Value));

            if (!reading.Source.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Source);

            if (!reading.Source.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Source.ToKvp(reading.Source.Value));

            if (!reading.Timestamp.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timestamp);

            if (!reading.ValidationStatus.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ValidationStatus);

            if (!reading.ValidationStatus.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ValidationStatus.ToKvp(reading.ValidationStatus.Value));

            if (reading.DeviceSerialNumber.IsNullOrWhiteSpace() && reading.RemoteReadingId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.DeviceSerialNumber, MdmProperty.RemoteReadingId });
        }

        private void ValidateTammMobile(TammMobileReadingRawDataV1 reading)
        {
            if (reading == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Reading);

            if (!reading.PhysicalQuantity.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity);

            if (!reading.PhysicalQuantity.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.PhysicalQuantity.ToKvp(reading.PhysicalQuantity.Value));

            if (!reading.ReadingType.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReadingType);

            if (!reading.ReadingType.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ReadingType.ToKvp(reading.ReadingType.Value));

            if (!reading.Timestamp.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timestamp);

            if (!reading.ValidationStatus.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ValidationStatus);

            if (!reading.ValidationStatus.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ValidationStatus.ToKvp(reading.ValidationStatus.Value));

            if (reading.DeviceSerialNumber.IsNullOrWhiteSpace()
                && reading.RemoteReadingId.IsNullOrWhiteSpace()
                && reading.SupplyPointCode.IsNullOrWhiteSpace())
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

            if (reading.CompanyId.IsNullOrWhiteSpace())
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
            }

            if (!reading.Service.HasDefinedValue())
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(reading.Service));
            }
        }

        public async Task ImportNewItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"Process readings: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoReadingsRawData.MarkNewItems(marker, maxItems);

                    _repoReadingsRawData.ProcessItems(marker);                    
                    _repoReadingsRawData.DeleteProcessedItems(marker);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void CleanupMarkedItems()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoReadingsRawData.UnmarkForCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed buffered reading markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed buffered reading markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        public async Task VerifyRejectedForImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(VerifyRejectedForImportAsync)} (Readings): {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItemsRejectedTable();

                try
                {
                    Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                    {
                        long marker = GetNewNumericProcessingMarker();

                        int itemsCount = _repoReadingsRawData.MarkForImportMobileRejectedData(marker, maxItems);

                        if (itemsCount > 0)
                        {
                            _repoReadingsRawData.TryImportMobileRejectedData(marker, maxItems);

                            _repoReadingsRawData.UpdateVerificationDateAndUnmark(marker);
                        }

                        return Task.FromResult(itemsCount);
                    };

                    await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
                }

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void CleanupMarkedItemsRejectedTable()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                int affectedItems = _repoReadingsRawData.UnmarkRejectedForCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed {affectedItems} rejected readings markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removing rejected readings markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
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

                return (string.Empty, string.Empty);
            }
        }

        private void TryUpdateGMEAcquiredMetric(int nItems)
        {
            try
            {
                (string companyInternalId, string companyMode) = GetDefaultCompanyInternalIdAndMode();

                UnitOfWork.Metrics.Readings.GMEAcquiredMessages.Add(
                        nItems,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot update metric for GME acquired readings: {ex.Message}");
            }
        }

        private void TryUpdateGMEInsertedMetric(int nItems)
        {
            try
            {
                (string companyInternalId, string companyMode) = GetDefaultCompanyInternalIdAndMode();

                UnitOfWork.Metrics.Readings.GMEInsertedItems.Add(
                        nItems,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot update metric for GME inserted readings: {ex.Message}");
            }
        }
    }
}