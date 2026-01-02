using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TAMM.TranslationTier;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {
        private static uint MaxSearchDepthInReadingProcessingHistory = 90;
        private static uint MaxSearchDaysInReadingProcessingHistory = 60;
        private static int HoursPerDay = 24;

        public async Task ReadingAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ReadingAlarmsProcessAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupReadingMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    // Note: readings from unrecognized devices are rejected in the first steps of the workflow
                    var itemsToProcess = _repoAlarms.MarkReadingItems(marker, maxItems);

                    if (itemsToProcess == null || itemsToProcess.Items.IsNullOrEmpty())
                        return Task.FromResult(0);

                    try
                    {
                        ProcessReadingsForInvalidTotalizers(itemsToProcess, measurementAlarmSettings);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing invalid totalizer alarms: {ex.Message}");
                        // perform next processing
                    }

                    try
                    {
                        ProcessReadingForDaysWithoutConsumption(itemsToProcess, measurementAlarmSettings);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing days without consumption alarms: {ex.Message}");
                        // perform next processing
                    }

                    // All marked readings are unmarked and moved to the history
                    _repoAlarms.RemoveAndLogReadings(marker);

                    return Task.FromResult(itemsToProcess.MarkedCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, token).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task ReadingAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ReadingAlarmsCleanupAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    var itemsCount = _repoAlarms.CleanupReadingsForAlarmProcessingHistory(thresholdDays, maxItemsPerIteration);

                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, token).ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void CleanupReadingMarkedItems()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoAlarms.UnmarkReadingForAlarmProcessingCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed reading alarm markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removal of reading alarm markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        private void ProcessReadingsForInvalidTotalizers(MarkedData<InternalReadingForAlarmProcessingV1> markedItems, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings)
        {
            try
            {
                if (markedItems == null || markedItems.Items.IsNullOrEmpty())
                    return;

                var itemsByService = markedItems.Items.GroupBy(item => item.ServiceKind);
                foreach (var serviceItemsGroup in itemsByService)
                {
                    var serviceKind = serviceItemsGroup.Key;

                    Dictionary<string, Dictionary<MdmReadingMeasureType, InvalidSampleAlarmSettingsV1>> invalidTotalizerAlarmSettingsByIdn = measurementAlarmSettings.GetEnabledInvalidTotalizerAlarmsByIdn(serviceKind);

                    if (invalidTotalizerAlarmSettingsByIdn.IsNullOrEmpty())
                        continue;

                    // avoid to scan the enumerator many times
                    var serviceItemsGroupList = serviceItemsGroup.ToList();

                    foreach (var idn in invalidTotalizerAlarmSettingsByIdn.Keys)
                    {
                        var alarmSettings = invalidTotalizerAlarmSettingsByIdn[idn];
                        if (alarmSettings.IsNullOrEmpty())
                            continue;

                        var serviceItemsForIdn = serviceItemsGroupList.Where(
                                item => !item.DeviceId.IsNullOrEmpty() && TrnModelKey.FromId<MSEKEY>(item.DeviceId, UnitOfWork.Encryptor).IDN == idn).ToList();

                        var measureTypes = alarmSettings.Keys;
                        foreach (var measureType in measureTypes)
                        {
                            var itemsToProcess = serviceItemsForIdn.Where(
                                item => item.MeasureType == measureType).ToList();

                            try
                            {
                                var settings = alarmSettings[measureType];
                                if (settings == null || !settings.CounterThreshold.HasValue || !settings.ValidSamplesCounterThresholdForAutoResolution.HasValue)
                                {
                                    UnitOfWork.Logger.WriteWarning($"Thresholds not configured for Invalid Totalizers alarm. Idn: {idn}, Measure Type: {measureType}");
                                    continue;
                                }

                                // Avoid to serialize the configuration for each device
                                var currentConfig = alarmSettings.SerializeAsJson(UnitOfWork.Context);

                                ProcessInvalidTotalizers(idn, itemsToProcess, settings, measureType, currentConfig);
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(ex, $"Error processing invalid totalizers for service: {serviceKind} IDN: {idn} measure type: {measureType}");

                                UnitOfWork.ThrowIfNotConnected();

                                // process next items
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing readings for invalid totalizers: {ex.Message} ");
                throw;
            }
        }

        private void ProcessInvalidTotalizers(string idn, List<InternalReadingForAlarmProcessingV1> itemsToProcess, InvalidSampleAlarmSettingsV1 alarmSettings, MdmReadingMeasureType measureType, string currentConfig)
        {
            if (itemsToProcess.IsNullOrEmpty())
                return;

            try
            {
                var alarmType = GetAlarmType(measureType);

                var deviceIds = itemsToProcess.DistinctBy(item => item.DeviceId).Select(item => item.DeviceId);
                Dictionary<string, AlarmInProgressV1> processingAlarms = _repoAlarms.GetProcessingAlarms(idn, deviceIds, alarmType, MdmAlarmValue.InvalidTotalizers);

                var readingsByDevice = itemsToProcess.GroupBy(item => item.DeviceId);
                foreach (var deviceReadingsGroup in readingsByDevice)
                {
                    var deviceId = deviceReadingsGroup.Key;

                    var descOrderedReadings = deviceReadingsGroup.OrderByDescending(item => item.SamplingDate).ToList();

                    if (descOrderedReadings.IsNullOrEmpty())
                        continue;
                    var lastDeviceReading = descOrderedReadings.First();

                    AlarmInProgressV1 deviceAlarm = null;
                    if (processingAlarms.ContainsKey(deviceId))
                    {
                        deviceAlarm = processingAlarms[deviceId];
                    }

                    if (deviceAlarm != null)
                    {
                        if (deviceAlarm.StartDate.HasValue && lastDeviceReading.SamplingDate <= deviceAlarm.StartDate.Value)
                            continue;

                        if (deviceAlarm.StartDate.HasValue && lastDeviceReading.SamplingDate > deviceAlarm.StartDate.Value)
                        {
                            ProcessInvalidTotalizersWithAlarm(idn, deviceId, measureType, deviceAlarm, alarmSettings);
                        }
                    }
                    else
                    {
                        ProcessInvalidTotalizersWithoutAlarm(deviceId, measureType, descOrderedReadings, alarmSettings, currentConfig);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing invalid totalizers: {ex.Message} ");
                throw;
            }
        }

        private void ProcessInvalidTotalizersWithAlarm(string idn, string deviceId, MdmReadingMeasureType measureType, AlarmInProgressV1 deviceAlarm, InvalidSampleAlarmSettingsV1 alarmSettings)
        {
            try
            {
                if (!deviceAlarm.CounterDate.HasValue)
                {
                    UnitOfWork.Logger.WriteWarning($"Missing counter date in invalid totalizer alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}");
                    return;
                }

                List<InternalImportedReadingForAlarmV1> importedReadingsToCount = _repoAlarms.GetImportedReadingsFromDate(deviceId, measureType, deviceAlarm.CounterDate.Value, false, MaxSearchDepthInReadingProcessingHistory);

                var orderedImportedReadings = importedReadingsToCount.OrderBy(item => item.SamplingDate);
                uint nInvalidStartSequence = 0u;
                DateTime? lastConsecutiveInvalidDate = null;
                InternalImportedReadingForAlarmV1 previousItem = null;
                foreach (var item in orderedImportedReadings)
                {
                    if (item.Validity != null && item.Validity != MdmReadingValidity.Invalid)
                        break;

                    if (previousItem != null && previousItem.SamplingDate == item.SamplingDate)
                        continue;

                    lastConsecutiveInvalidDate = item.SamplingDate;
                    nInvalidStartSequence++;

                    previousItem = item;
                }

                if (nInvalidStartSequence > 0 && lastConsecutiveInvalidDate.HasValue)
                {
                    var occurrenceDate = lastConsecutiveInvalidDate.Value;
                    var totInvalidReadings = nInvalidStartSequence + (uint)deviceAlarm.AlarmCounter;
                    var furtherInfo = BuildInvalidTotalizerFurtherInfo(totInvalidReadings);
                    var alarmType = GetAlarmType(measureType);

                    _repoAlarms.UpdateLastOccurrenceIfNewer(deviceAlarm.Id, deviceAlarm.ReportingAlarmId, occurrenceDate, furtherInfo, totInvalidReadings);
                }

                var nOkReadings = 0u;
                previousItem = null;
                foreach (var item in orderedImportedReadings)
                {
                    if (previousItem != null && previousItem.SamplingDate == item.SamplingDate)
                        continue;

                    if (item.Validity != null && item.Validity == MdmReadingValidity.Ok)
                    {
                        nOkReadings++;
                        if (nOkReadings >= alarmSettings.ValidSamplesCounterThresholdForAutoResolution)
                        {
                            if (!_autosolveByValidReadingMessageByIdn.ContainsKey(idn))
                            {
                                var notesStringResource = nameof(Messages.AlarmStatusNoteAutoresolvedForValidReading);
                                var autosolveMessage = TryGetLocalizedMessage(idn, notesStringResource);
                                _autosolveByValidReadingMessageByIdn.Add(idn, autosolveMessage);
                            }
                            var notes = _autosolveByValidReadingMessageByIdn[idn];

                            _repoAlarms.SolveAlarmAndDeleteProcessing(deviceAlarm.ReportingAlarmId, item.SamplingDate, notes, deviceAlarm.Id);
                            break;
                        }
                    }

                    previousItem = item;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing invalid totalizers with existing alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message} ");

                UnitOfWork.ThrowIfNotConnected();
            }
        }

        private void ProcessInvalidTotalizersWithoutAlarm(string deviceId, MdmReadingMeasureType measureType, List<InternalReadingForAlarmProcessingV1> descOrderedReadings, InvalidSampleAlarmSettingsV1 alarmSettings, string currentConfig)
        {
            try
            {
                if (descOrderedReadings.IsNullOrEmpty())
                    return;
                if (!alarmSettings.CounterThreshold.HasValue || !alarmSettings.ValidSamplesCounterThresholdForAutoResolution.HasValue)
                    return;

                var lastInvalidReading = descOrderedReadings.FirstOrDefault(item => item.Validity == MdmReadingValidity.Invalid);

                if (lastInvalidReading == null)
                    return;

                // check if Ok readings after the last invalid one are enough to solve any raising alarm
                var lastOkReadings = descOrderedReadings.Count(item => item.SamplingDate > lastInvalidReading.SamplingDate && item.Validity == MdmReadingValidity.Ok);
                if (lastOkReadings >= alarmSettings.ValidSamplesCounterThresholdForAutoResolution)
                {
                    // in any case these successful readings would solve any previous alarm then avoid to check if the alarm must be created
                    return;
                }

                var nReadingsToCheck = alarmSettings.CounterThreshold.Value;
                if (nReadingsToCheck > MaxSearchDepthInReadingProcessingHistory)
                    nReadingsToCheck = MaxSearchDepthInReadingProcessingHistory;
                var toDate = lastInvalidReading.SamplingDate;

                var invalidCount = _repoAlarms.CountLastImportedReadings(deviceId, measureType, MdmReadingValidity.Invalid, (int)nReadingsToCheck, toDate);

                // In order to raise the alarm, all the last readings must be invalid
                if (invalidCount == nReadingsToCheck)
                {
                    CreateInvalidTotalizersAlarm(deviceId, invalidCount, lastInvalidReading, measureType, alarmSettings, currentConfig);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing invalid totalizers without existing alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message} ");

                UnitOfWork.ThrowIfNotConnected();
            }
        }

        private void CreateInvalidTotalizersAlarm(string deviceId, uint invalidCount, InternalReadingForAlarmProcessingV1 lastInvalidReading, MdmReadingMeasureType measureType, InvalidSampleAlarmSettingsV1 alarmSettings, string currentConfig)
        {
            try
            {
                var furtherInfo = BuildInvalidTotalizerFurtherInfo(invalidCount);

                var companyId = _repoAlarms.GetCompanyIdFromDeviceId(deviceId);
                var alarmSeverity = alarmSettings.Severity ?? MdmAlarmSeverity.Low;

                // Add a new alarm
                var alarmData = new InternalDataForAlarmProcessingBaseInfoV1()
                {
                    CompanyId = companyId,
                    WarehouseDeviceId = deviceId,
                    AlarmValue = MdmAlarmValue.InvalidTotalizers,
                    Timestamp = lastInvalidReading.SamplingDate
                };

                MdmAlarmType alarmType = GetAlarmType(measureType);

                var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                {
                    Category = MdmAlarmCategory.Consumption,
                    AlarmSource = MdmAlarmSource.Measurement,
                    AlarmType = alarmType,
                    Severity = alarmSeverity,
                    CurrentConfig = currentConfig
                };
                _ = _repoAlarms.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo, alarmCounter: (int)invalidCount, counterTimestamp: lastInvalidReading.SamplingDate);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error creating invalid totalizers alarm on DeviceDataId: {lastInvalidReading.DeviceId}: {ex.Message}");
                throw;
            }
        }

        private InternalInvalidTotalizerAlarmFurtherInfoV1 BuildInvalidTotalizerFurtherInfo(uint invalidCount)
        {
            var furtherInfo = new InternalInvalidTotalizerAlarmFurtherInfoV1()
            {
                InvalidReadingsCount = (int)invalidCount
            };

            return furtherInfo;
        }

        private InternalDaysWithoutConsumptionAlarmFurtherInfoV1 BuildDaysWithoutConsumptionFurtherInfo(uint daysCount)
        {
            var furtherInfo = new InternalDaysWithoutConsumptionAlarmFurtherInfoV1()
            {
                ZeroConsumptionReadingsDaysCount = (int)daysCount
            };

            return furtherInfo;
        }

        private void ProcessReadingForDaysWithoutConsumption(MarkedData<InternalReadingForAlarmProcessingV1> markedItems, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings)
        {
            try
            {
                if (markedItems == null || markedItems.Items.IsNullOrEmpty())
                    return;

                var measureType = MdmReadingMeasureType.Tot_EnActive_Wit;

                // Consider only readings of withdrawn active energy
                var withdrawReadings = markedItems.Items.Where(item => item.MeasureType == measureType);

                if (withdrawReadings.IsNullOrEmpty())
                    return;

                var itemsByService = withdrawReadings.GroupBy(item => item.ServiceKind);
                foreach (var serviceItemsGroup in itemsByService)
                {
                    var serviceKind = serviceItemsGroup.Key;

                    Dictionary<string, Dictionary<AlarmSizeClassKind, DaysWithoutConsumptionAlarmSettingsV1>> daysWithoutConsumptionAlarmSettingsByIdn = measurementAlarmSettings.GetEnabledDaysWithoutConsumptionAlarmsByIdn(serviceKind);

                    if (daysWithoutConsumptionAlarmSettingsByIdn.IsNullOrEmpty())
                        continue;

                    // avoid many scans
                    var serviceItemsGroupList = serviceItemsGroup.ToList();

                    foreach (var idn in daysWithoutConsumptionAlarmSettingsByIdn.Keys)
                    {
                        var alarmSettings = daysWithoutConsumptionAlarmSettingsByIdn[idn];
                        if (alarmSettings.IsNullOrEmpty())
                            continue;

                        var idnItems = serviceItemsGroupList.Where(
                                item => !item.DeviceId.IsNullOrEmpty() && TrnModelKey.FromId<MSEKEY>(item.DeviceId, UnitOfWork.Encryptor).IDN == idn).ToList();
                        
                        var idnDeviceIds = idnItems.Select(item => item.DeviceId).Distinct().ToList();

                        if (idnDeviceIds.IsNullOrEmpty())
                            continue;

                        // more than one result may be returned for devices having more than one Pod
                        var deviceClassAndCategories = _repoAlarms.GetDeviceClassAndCategory(idn, idnDeviceIds);

                        var sizeClasses = alarmSettings.Keys;
                        foreach (var sizeClass in sizeClasses)
                        {
                            var settings = alarmSettings[sizeClass];
                            if (settings == null || !settings.DaysThreshold.HasValue)
                            {
                                UnitOfWork.Logger.WriteWarning($"Thresholds not configured for Days Without Consumption alarm. Idn: {idn}, Size Class: {sizeClass}");
                                continue;
                            }

                            var deviceIdsToProcess = deviceClassAndCategories.Where(
                                item => item.AlarmSizeClass == sizeClass && 
                                item.PhysicalDeliveryPointsCategory.HasValue && 
                                item.PhysicalDeliveryPointsCategory == MdmPhysicalDeliveryPointsCategory.ElectricOutput)
                                .Select(item => item.DeviceId).DistinctBy(item => item);

                            if (deviceIdsToProcess.IsNullOrEmpty()) 
                                continue;

                            var itemsToProcess = idnItems.Where(
                                item => deviceIdsToProcess.Contains(item.DeviceId)).ToList();

                            if (itemsToProcess.IsNullOrEmpty())
                                continue;

                            try
                            {
                                // Avoid to serialize the configuration for each device
                                var currentConfig = alarmSettings.SerializeAsJson(UnitOfWork.Context);

                                ProcessDaysWithoutConsumption(idn, itemsToProcess, settings, sizeClass, measureType, currentConfig);
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(ex, $"Error processing days without consumption for service: {serviceKind} IDN: {idn} Size Class: {sizeClass}");

                                UnitOfWork.ThrowIfNotConnected();

                                // process next items
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing readings for days without consumption: {ex.Message} ");
                throw;
            }
        }

        private void ProcessDaysWithoutConsumption(string idn, List<InternalReadingForAlarmProcessingV1> itemsToProcess, DaysWithoutConsumptionAlarmSettingsV1 alarmSettings, AlarmSizeClassKind sizeClass, MdmReadingMeasureType measureType, string currentConfig)
        {
            if (itemsToProcess.IsNullOrEmpty())
                return;

            try
            {
                var deviceIds = itemsToProcess.DistinctBy(item => item.DeviceId).Select(item => item.DeviceId).ToList();

                var alarmType = GetAlarmType(sizeClass);
                List<AlarmInProgressV1> processingAlarms = _repoAlarms.GetDaysWithoutConsumptionProcessingAlarms(idn, deviceIds, alarmType);

                var readingsByDevice = itemsToProcess.GroupBy(item => item.DeviceId);
                foreach (var deviceReadingsGroup in readingsByDevice)
                {
                    var deviceId = deviceReadingsGroup.Key;

                    var descOrderedReadings = deviceReadingsGroup.OrderByDescending(item => item.SamplingDate).ToList();

                    if (descOrderedReadings.IsNullOrEmpty())
                        continue;
                    var lastDeviceReading = descOrderedReadings.First();

                    var deviceAlarm = processingAlarms.Where(
                        item => deviceId == _repoAlarms.GetDeviceIdFromProcessingAlarmId(item.Id)).FirstOrDefault();

                    if (deviceAlarm != null)
                    {
                        if (deviceAlarm.StartDate.HasValue && lastDeviceReading.SamplingDate <= deviceAlarm.StartDate.Value)
                            continue;

                        if (deviceAlarm.StartDate.HasValue && lastDeviceReading.SamplingDate > deviceAlarm.StartDate.Value)
                        {
                            ProcessDaysWithoutConsumptionWithAlarm(idn, deviceId, sizeClass, measureType, deviceAlarm);
                        }
                    }
                    else
                    {
                        ProcessDaysWithoutConsumptionWithoutAlarm(deviceId, sizeClass, measureType, descOrderedReadings, alarmSettings, currentConfig);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing days without consumption: {ex.Message} ");
                throw;
            }
        }

        private void ProcessDaysWithoutConsumptionWithAlarm(string idn, string deviceId, AlarmSizeClassKind sizeClass, MdmReadingMeasureType measureType, AlarmInProgressV1 deviceAlarm)
        {
            try
            {
                if (!deviceAlarm.CounterDate.HasValue)
                {
                    UnitOfWork.Logger.WriteWarning($"Missing counter date in days without consumption alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}");
                    return;
                }
                if (!deviceAlarm.StartDate.HasValue)
                {
                    UnitOfWork.Logger.WriteWarning($"Missing start date in days without consumption alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}");
                    return;
                }

                List<InternalImportedReadingForAlarmV1> importedReadingsToCount = _repoAlarms.GetImportedReadingsFromDate(deviceId, measureType, deviceAlarm.CounterDate.Value, true, MaxSearchDepthInReadingProcessingHistory);

                var orderedImportedReadings = importedReadingsToCount.OrderBy(item => item.SamplingDate);
                DateTime? lastConsecutiveZeroConsumptionDate = null;
                InternalImportedReadingForAlarmV1 previousItem = null;
                foreach (var item in orderedImportedReadings)
                {
                    if (previousItem == null)
                    {
                        previousItem = item;
                        continue;
                    }

                    if (item.SamplingDate == previousItem.SamplingDate)
                        continue;

                    if (previousItem.TotalConsumption == null || item.TotalConsumption == null)
                        break;

                    if (item.TotalConsumption - previousItem.TotalConsumption != 0)
                        break;

                    lastConsecutiveZeroConsumptionDate = item.SamplingDate;

                    previousItem = item;
                }

                if (lastConsecutiveZeroConsumptionDate.HasValue && lastConsecutiveZeroConsumptionDate > deviceAlarm.CounterDate.Value)
                {
                    var occurrenceDate = lastConsecutiveZeroConsumptionDate.Value;
                    var lastPeriod = lastConsecutiveZeroConsumptionDate.Value - deviceAlarm.CounterDate.Value;
                    var totDaysWithoutConsumption = (uint)((lastPeriod.TotalHours / HoursPerDay) + deviceAlarm.AlarmCounter);
                    var furtherInfo = BuildDaysWithoutConsumptionFurtherInfo(totDaysWithoutConsumption);
                    var alarmType = GetAlarmType(sizeClass);

                    _repoAlarms.UpdateLastOccurrenceIfNewer(deviceAlarm.Id, deviceAlarm.ReportingAlarmId, occurrenceDate, furtherInfo, totDaysWithoutConsumption);
                }

                previousItem = null;
                foreach (var item in orderedImportedReadings)
                {
                    if (previousItem == null || previousItem.TotalConsumption == null || item.TotalConsumption == null)
                    {
                        previousItem = item;
                        continue;
                    }

                    if (item.SamplingDate == previousItem.SamplingDate)
                        continue;

                    if (item.TotalConsumption - previousItem.TotalConsumption != 0)
                    {
                        if (!_autosolveByNonZeroConsumptionMessageByIdn.ContainsKey(idn))
                        {
                            var notesStringResource = nameof(Messages.AlarmStatusNoteAutoresolvedForNonZeroConsumption);
                            var autosolveMessage = TryGetLocalizedMessage(idn, notesStringResource);
                            _autosolveByNonZeroConsumptionMessageByIdn.Add(idn, autosolveMessage);
                        }
                        var notes = _autosolveByNonZeroConsumptionMessageByIdn[idn];

                        _repoAlarms.SolveAlarmAndDeleteProcessing(deviceAlarm.ReportingAlarmId, item.SamplingDate, notes, deviceAlarm.Id);
                        break;
                    }

                    previousItem = item;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing days without consumption with existing alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message} ");

                UnitOfWork.ThrowIfNotConnected();
            }
        }

        private void ProcessDaysWithoutConsumptionWithoutAlarm(string deviceId, AlarmSizeClassKind sizeClass, MdmReadingMeasureType measureType, List<InternalReadingForAlarmProcessingV1> descOrderedReadings, DaysWithoutConsumptionAlarmSettingsV1 alarmSettings, string currentConfig)
        {
            try
            {
                if (descOrderedReadings.IsNullOrEmpty())
                    return;
                if (!alarmSettings.DaysThreshold.HasValue)
                    return;

                var lastReading = descOrderedReadings.First();
                if (descOrderedReadings.Count >= 2)
                {
                    var previousReading = descOrderedReadings[1];

                    if (lastReading.TotalConsumption - previousReading.TotalConsumption != 0)
                    {
                        // in any case this consumption would solve any previous alarm then avoid to check if the alarm must be created
                        return;
                    }
                }

                var nDaysToCheck = alarmSettings.DaysThreshold.Value;
                var nDaysToRead = nDaysToCheck + 1;
                if (nDaysToCheck > MaxSearchDaysInReadingProcessingHistory)
                    nDaysToCheck = MaxSearchDaysInReadingProcessingHistory;
                var checkFromDate = lastReading.SamplingDate.AddDays(-nDaysToCheck);
                var toDate = lastReading.SamplingDate;

                var readingHistory = _repoAlarms.GetLastImportedReadings(deviceId, measureType, nDaysToRead, checkFromDate, toDate);
                if (readingHistory.IsNullOrEmpty())
                    return;

                var descOrderedHistory = readingHistory.OrderByDescending(item => item.SamplingDate).ToList();

                InternalImportedReadingForAlarmV1 nextReading = null;
                InternalImportedReadingForAlarmV1 lastReadingWithoutConsumption = null;
                InternalImportedReadingForAlarmV1 firstReadingWithoutConsumption = null;

                // NOTE here at least the last reading has zero consumption increment
                foreach (var reading in descOrderedHistory)
                {
                    if (nextReading == null)
                    {
                        nextReading = reading;
                        continue;
                    }

                    if (reading.SamplingDate == nextReading.SamplingDate)
                        continue;

                    if (nextReading.TotalConsumption == null || reading.TotalConsumption == null)
                        break;

                    if (nextReading.TotalConsumption - reading.TotalConsumption == 0)
                    {
                        if (lastReadingWithoutConsumption == null)
                        {
                            lastReadingWithoutConsumption = nextReading;
                        }
                        firstReadingWithoutConsumption = reading;
                    }
                    else
                    {
                        break;
                    }

                    nextReading = reading;
                }
                if (firstReadingWithoutConsumption == null || lastReadingWithoutConsumption == null)
                    return;

                var periodWithoutConsumption = lastReadingWithoutConsumption.SamplingDate - firstReadingWithoutConsumption.SamplingDate;
                if (periodWithoutConsumption.TotalDays >= nDaysToCheck)
                {
                    CreateDaysWithoutConsumptionAlarm(deviceId, (uint)periodWithoutConsumption.TotalDays, lastReadingWithoutConsumption.SamplingDate, sizeClass, alarmSettings, currentConfig);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing days without consumption without existing alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message} ");

                UnitOfWork.ThrowIfNotConnected();
            }
        }

        private void CreateDaysWithoutConsumptionAlarm(string deviceId, uint zeroConsumptionDaysCount, DateTime lastReadingWithoutConsumptionDate, AlarmSizeClassKind sizeClass, DaysWithoutConsumptionAlarmSettingsV1 alarmSettings, string currentConfig)
        {
            try
            {
                var furtherInfo = BuildDaysWithoutConsumptionFurtherInfo(zeroConsumptionDaysCount);

                var companyId = _repoAlarms.GetCompanyIdFromDeviceId(deviceId);
                var alarmSeverity = alarmSettings.Severity ?? MdmAlarmSeverity.Low;

                // Add a new alarm
                var alarmData = new InternalDataForAlarmProcessingBaseInfoV1()
                {
                    CompanyId = companyId,
                    WarehouseDeviceId = deviceId,
                    AlarmValue = MdmAlarmValue.DaysWithoutConsumption,
                    Timestamp = lastReadingWithoutConsumptionDate
                };

                MdmAlarmType alarmType = GetAlarmType(sizeClass);

                var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                {
                    Category = MdmAlarmCategory.Consumption,
                    AlarmSource = MdmAlarmSource.Measurement,
                    AlarmType = alarmType,
                    Severity = alarmSeverity,
                    CurrentConfig = currentConfig
                };
                _ = _repoAlarms.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo, alarmCounter: (int)zeroConsumptionDaysCount, counterTimestamp: lastReadingWithoutConsumptionDate);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error creating days without consumption alarm on DeviceDataId: {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message}");
                throw;
            }
        }

        private MdmAlarmType GetAlarmType(MdmReadingMeasureType measureType)
        {
            MdmAlarmType alarmType;

            //TODO[ALLARMI] for WATER and GAS services use the correct alarm type depending on communication technology
            switch (measureType)
            {
                case MdmReadingMeasureType.Tot_EnActive_Wit:
                    alarmType = MdmAlarmType.ActiveEnergyImport;
                    break;
                case MdmReadingMeasureType.Tot_EnActive_Exc:
                    alarmType = MdmAlarmType.ActiveEnergyExport;
                    break;
                default:
                    alarmType = MdmAlarmType.NotDefined;
                    break;
            }

            return alarmType;
        }

        private MdmAlarmType GetAlarmType(AlarmSizeClassKind sizeClass)
        {
            MdmAlarmType alarmType;

            //TODO[ALLARMI] for WATER and GAS services use the correct alarm type depending on communication technology
            switch (sizeClass)
            {
                case AlarmSizeClassKind.Gme:
                    alarmType = MdmAlarmType.GMEDevice;
                    break;
                case AlarmSizeClassKind.SinglePhase:
                    alarmType = MdmAlarmType.MonoPhaseDevice;
                    break;
                case AlarmSizeClassKind.ThreePhase:
                    alarmType = MdmAlarmType.ThreePhaseDevice;
                    break;
                case AlarmSizeClassKind.ThreePhaseSemiDirect:
                    alarmType = MdmAlarmType.SemiDirectDevice;
                    break;
                default:
                    alarmType = MdmAlarmType.NotDefined;
                    break;
            }

            return alarmType;
        }
    }
}
