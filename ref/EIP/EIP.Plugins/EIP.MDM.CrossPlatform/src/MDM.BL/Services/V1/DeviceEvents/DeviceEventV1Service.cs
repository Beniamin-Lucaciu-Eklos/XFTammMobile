using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents
{
    public partial class DeviceEventV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceEventV1Service
    {
        private readonly RetiAmmProxySettingsV1 _defaultProxySettings = new()
        {
            IsTammMobileGasKeyRequestProxyEnabled = false,
            IsTammMobileWaterKeyRequestProxyEnabled = false,
            IsTammMobileGasDataProxyEnabled = false,
            IsTammMobileWaterDataProxyEnabled = false,
            Url = string.Empty
        };

        private readonly IDeviceEventV1Repository _repo;
        private readonly IDeviceEventRawDataV1Repository _repoRawData;
        private readonly IDeviceEventProcessingDataV1Repository _repoProcessingData;
        private readonly IUnknownDeviceEventExportV1Repository _repoUnknownExportDeviceEvent;

        public DeviceEventV1Service(IDeviceEventV1Repository repo, IDeviceEventRawDataV1Repository repoRawData, IDeviceEventProcessingDataV1Repository repoProcessingData, IUnknownDeviceEventExportV1Repository repoUnknownExportDeviceEvent)
        {
            _repo = repo;
            _repoRawData = repoRawData;
            _repoProcessingData = repoProcessingData;
            _repoUnknownExportDeviceEvent = repoUnknownExportDeviceEvent;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoRawData.UnitOfWork = UnitOfWork;
            _repoProcessingData.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(DeviceEventV1Constraints constraints, DeviceEventV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<DeviceEventV1> items = Search(constraints, filters, null, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceEventV1> Search(DeviceEventV1Constraints constraints, DeviceEventV1Filters filters, TrnStringFilter operatorCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<DeviceEventV1> items = _repo.Search(constraints, filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<TrnDataItemOutcome<DeviceEventRawDataV1>> InternalCreateForDataSet(IEnumerable<DeviceEventRawDataV1> dtoItems, MdmExternalDataSource source, TrnDataItemOutcomeSettings settings)
        {
            List<TrnDataItemOutcome<DeviceEventRawDataV1>> dtoItemsOutcome = new();
            List<InternalDeviceEventRawDataV1> internalItems = new();

            var dtNow = DateTime.Now;

            foreach (var dtoItem in dtoItems)
            {
                try
                {
                    dtoItem.Id = dtoItem.Id.IfNullOrWhiteSpace(() => dtoItem.SerializeAsJson(UnitOfWork.Context));
                    Validate(dtoItem);
                    dtoItem.NormalizeDeviceRawInfo();
                    internalItems.Add(dtoItem.ToInternalDeviceEventRawDataV1(source, dtNow));
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    dtoItemsOutcome.Add(ex.AsError<DeviceEventRawDataV1>(dtoItem.Id));
                }
            }

            try
            {
                var bulkInsertOutcome = _repoRawData.CreateForDataSet(internalItems);
                if (bulkInsertOutcome != null && bulkInsertOutcome.Count > 0)
                {
                    dtoItemsOutcome.AddRange(bulkInsertOutcome.Select(tt => tt.AsSuccess<DeviceEventRawDataV1>(tt.Id)));
                }
            }
            catch (Exception)
            {
                foreach (var internalItem in internalItems)
                {
                    TrnDataItemOutcome<DeviceEventRawDataV1> itemOutcome = null;
                    try
                    {
                        var createdItem = _repoRawData.Create(internalItem);
                        itemOutcome = (settings.DataItemIncluded ? createdItem : null).AsSuccess<DeviceEventRawDataV1>(internalItem.Id);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<DeviceEventRawDataV1>(internalItem.Id);
                    }

                    dtoItemsOutcome.Add(itemOutcome);
                }
            }

            return dtoItemsOutcome;
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<DeviceEventRawDataV1>>> CreateForDataSet(IEnumerable<DeviceEventRawDataV1> dtoItems, MdmExternalDataSource source, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count() == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceEvent);

                List<TrnDataItemOutcome<DeviceEventRawDataV1>> dtoItemsOutcome = InternalCreateForDataSet(dtoItems, source, settings);
                
                var outcome = BuildDataOutcome(dtoItemsOutcome, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<DeviceEventRawDataV1>>> CreateForTammMobileDataSet(IEnumerable<TammMobileDeviceEventRawDataV1> dtoItems, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (dtoItems == null || dtoItems.Count() == 0)
                {
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceEvent);
                }

                IEnumerable<string> companyIds = dtoItems
                    .Select(i => i.CompanyId).Where(x => !x.IsNullOrEmpty())
                    .Distinct();

                Dictionary<string, RetiAmmProxySettingsV1> proxySettings = new();
                foreach(string companyId in companyIds)
                {
                    proxySettings.Add(companyId, UnitOfWork.Framework.LoadRetiAmmProxySettings(companyId) ?? _defaultProxySettings);
                }

                List<TrnDataItemOutcome<DeviceEventRawDataV1>> dtoItemsOutcome = new();
                List<InternalTammMobileDeviceEventRawDataV1> internalItems = new();
                List<TammMobileDeviceEventRawDataV1> otherItems = new();

                DateTime dtNow = DateTime.Now;

                foreach (var dtoItem in dtoItems)
                {
                    try
                    {
                        if (!dtoItem.CompanyId.IsNullOrWhiteSpace()
                            && ((dtoItem.Service == MdmServiceKind.Gas && proxySettings.ContainsKey(dtoItem.CompanyId) && proxySettings[dtoItem.CompanyId].IsTammMobileGasDataProxyEnabled)
                                || (dtoItem.Service == MdmServiceKind.Water && proxySettings.ContainsKey(dtoItem.CompanyId) && proxySettings[dtoItem.CompanyId].IsTammMobileWaterDataProxyEnabled)))
                        {
                            dtoItem.Id = dtoItem.Id.IfNullOrWhiteSpace(() => dtoItem.SerializeAsJson(UnitOfWork.Context));
                            ValidateTammMobile(dtoItem);
                            dtoItem.NormalizeDeviceRawInfo();

                            internalItems.Add(dtoItem.ToInternalTammMobileDeviceEventRawDataV1(MdmExternalDataSource.Mobile, dtNow));
                        }
                        else
                        {
                            otherItems.Add(dtoItem);
                        }
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        dtoItemsOutcome.Add(ex.AsError<DeviceEventRawDataV1>(dtoItem.Id));
                    }
                }

                try
                {
                    var bulkInsertOutcome = _repoRawData.CreateForTammMobileDataset(internalItems);
                    if (bulkInsertOutcome != null && bulkInsertOutcome.Count > 0)
                    {
                        dtoItemsOutcome.AddRange(bulkInsertOutcome.Select(tt => tt.AsSuccess<DeviceEventRawDataV1>(tt.Id)));
                    }
                }
                catch (Exception)
                {
                    foreach (var item in internalItems)
                    {
                        TrnDataItemOutcome<DeviceEventRawDataV1> itemOutcome = null;
                        try
                        {
                            var createdItem = _repoRawData.CreateTammMobile(item);
                            itemOutcome = (settings.DataItemIncluded ? createdItem : null).AsSuccess<DeviceEventRawDataV1>(item.Id);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
                            var outcomeException = new TrnDataOperationException();
                            itemOutcome = outcomeException.AsError<DeviceEventRawDataV1>(item.Id);
                        }

                        dtoItemsOutcome.Add(itemOutcome);
                    }
                }

                dtoItemsOutcome.AddRange(InternalCreateForDataSet(otherItems, MdmExternalDataSource.Mobile, settings));

                var outcome = BuildDataOutcome(dtoItemsOutcome, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void Validate(DeviceEventRawDataV1 item)
        {
            if (item == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceEvent);

            if (item.DeviceSerialNumber.IsNullOrWhiteSpace() && item.RemoteReadingId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.DeviceSerialNumber, MdmProperty.RemoteReadingId });

            if (!item.Timestamp.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timestamp);

            if (item.Info == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Info);

            if (!item.Info.Queue.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Queue);

            if (!item.Info.Queue.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Queue.ToKvp(item.Info.Queue.Value));

            if (!item.Info.Value.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Value);

            if (!item.Info.Value.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Value.ToKvp(item.Info.Value.Value));

            if (item.Info.RawCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RawCode);

            if (!item.Info.Timing.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timing);

            if (!item.Info.Timing.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Timing.ToKvp(item.Info.Timing.Value));

            if (item.Info.RawDescription.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RawDescription);
        }

        private void ValidateTammMobile(TammMobileDeviceEventRawDataV1 item)
        {

            if (item == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceEvent);

            if (item.DeviceSerialNumber.IsNullOrWhiteSpace()
                && item.RemoteReadingId.IsNullOrWhiteSpace()
                && item.SupplyPointCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(
                    UnitOfWork.Resources,
                    new string[]
                    {
                        MdmProperty.DeviceSerialNumber,
                        MdmProperty.RemoteReadingId,
                        MdmProperty.SupplyPointCode
                    }
                );

            if (!item.Timestamp.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timestamp);

            if (item.Info == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Info);

            if (!item.Info.Queue.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Queue);

            if (!item.Info.Queue.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Queue.ToKvp(item.Info.Queue.Value));

            if (!item.Info.Value.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Value);

            if (!item.Info.Value.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Value.ToKvp(item.Info.Value.Value));

            if (item.Info.RawCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RawCode);

            if (!item.Info.Timing.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Timing);

            if (!item.Info.Timing.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Timing.ToKvp(item.Info.Timing.Value));

            if (item.Info.RawDescription.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RawDescription);

            if (item.CompanyId.IsNullOrWhiteSpace())
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
            }

            if (!item.Service.HasDefinedValue())
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(item.Service));
            }
        }

        public void ValidateSearchConstraints(DeviceEventV1Constraints constraints)
        {
            if (!constraints.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(constraints.Service));
        }

        public void ValidateSearchFilters(DeviceEventV1Filters filters)
        {
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.HesProtocolCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Timestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Timing?.Validate(TrnFilterMode.Equal);
            filters.Value?.Validate(TrnFilterMode.Equal);
        }

        public async Task ImportItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ImportItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoRawData.MarkItems(marker, maxItems);
                    //_repoRawData.MapInternalKeys(marker);
                    //_repoRawData.InsertIntoProcessingTable(marker);
                    //_repoRawData.InsertIntoRejectedTable(marker);
                    _repoRawData.ProcessItems(marker);
                    _repoRawData.DeleteItems(marker);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task ProcessNewItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ProcessNewItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoProcessingData.MarkItems(marker, maxItems, MdmDeviceEventProcessingStatus.New);
                    _repoProcessingData.InsertIntoReportingTable(marker);
                    _repoProcessingData.Unmark(marker);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task ProcessForAlarmGenerationAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ProcessForAlarmGenerationAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    var eventsForProc = _repoProcessingData.MarkItemsForAlarmProcessing(marker, maxItems, MdmDeviceEventProcessingStatus.Imported);

                    if (eventsForProc == null || eventsForProc.Items.IsNullOrEmpty())
                        return Task.FromResult(0);

                    // group by service to check if the corresponding alarm configuration contains an enabled rule
                    var groupByService = from eventForProc in eventsForProc.Items
                                         group eventForProc by eventForProc.Service;
                    foreach (var eventGroup in groupByService)
                    {
                        var service = eventGroup.Key;
                        if (deviceEventAlarmSettings?.ExistsEnabledRuleForService(service) ?? false)
                        {
                            // Only keep events with an enabled rule and copy them to M_IEVEA
                            var eventsWithEnabledRule = eventGroup.Where(
                                item =>
                                {
                                    return deviceEventAlarmSettings?.ExistsEnabledRuleForAlarm(item.Service, item.CompanyId, (int)item.Event) ?? false;
                                });

                            _= _repoProcessingData.ImportEventsForAlarmProcessing(marker, eventsWithEnabledRule);
                        }
                    }

                    _repoProcessingData.DeleteProcessedAndLog(marker, MdmDeviceEventProcessingStatus.Imported, MdmDeviceEventProcessingStatus.Final);

                    return Task.FromResult(eventsForProc.MarkedCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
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
                _repoRawData.UnmarkForCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed device event markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed device event markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        public async Task DeviceEventsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(DeviceEventsCleanupAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoProcessingData.HistoryCleanup(thresholdDays, maxItems);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public async Task VerifyRejectedForImportAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(VerifyRejectedForImportAsync)} (Events): {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupMarkedItemsRejectedTable();

                try
                {
                    Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                    {
                        long marker = GetNewNumericProcessingMarker();

                        int itemsCount = _repoRawData.MarkForImportMobileRejectedEvents(marker, maxItems);

                        if (itemsCount > 0)
                        {
                            _repoRawData.TryImportMobileRejectedEvents(marker, maxItems);

                            _repoRawData.UpdateVerificationDateAndUnmark(marker);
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
                int affectedItems = _repoRawData.UnmarkRejectedForCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed {affectedItems} rejected events markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removing rejected events markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }
    }
}