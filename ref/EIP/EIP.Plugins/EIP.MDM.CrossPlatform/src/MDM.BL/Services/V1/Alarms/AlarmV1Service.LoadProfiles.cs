using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TAMM.TranslationTier;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {
        public async Task LoadProfileAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(LoadProfileAlarmsProcessAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupLoadProfileMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    // Note: load profiles from unrecognized devices are rejected in the first steps of the workflow
                    var itemsToProcess = _repoAlarms.MarkLoadProfileItems(marker, maxItems);

                    if (itemsToProcess == null || itemsToProcess.Items.IsNullOrEmpty())
                        return Task.FromResult(0);

                    try
                    {
                        ProcessLoadProfilesAnomalousSamples(itemsToProcess, measurementAlarmSettings);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing anomalous load profile alarms: {ex.Message}");
                        // perform next processing
                    }

                    try
                    {
                        ProcessLoadProfilesInvalidSamples(itemsToProcess, measurementAlarmSettings);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing invalid load profile alarms: {ex.Message}");
                        // perform next processing
                    }

                    // All marked load profiles are unmarked and moved to the history
                    _repoAlarms.RemoveAndLogLoadProfiles(marker);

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

        public async Task LoadProfileAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(LoadProfileAlarmsCleanupAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    var itemsCount = _repoAlarms.CleanupLoadProfilesForAlarmProcessingHistory(thresholdDays, maxItemsPerIteration);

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

        private void ProcessLoadProfilesAnomalousSamples(MarkedData<InternalLoadProfileForAlarmProcessingV1> markedItems, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings)
        {
            try
            {
                if (markedItems == null || markedItems.Items.IsNullOrEmpty())
                    return;

                var alarmValue = MdmAlarmValue.AnomalousSamples;

                var itemsByService = markedItems.Items.GroupBy(item => item.ServiceKind);
                foreach (var serviceItemsGroup in itemsByService)
                {
                    var serviceKind = serviceItemsGroup.Key;

                    var anomalousTraceAlarmSettingsByIdn = measurementAlarmSettings.GetEnabledAnomalousTraceAlarmsByIdn(serviceKind);

                    if (anomalousTraceAlarmSettingsByIdn.IsNullOrEmpty())
                        continue;

                    // avoid many scans
                    var serviceItemsGroupList = serviceItemsGroup.ToList();

                    foreach (var idn in anomalousTraceAlarmSettingsByIdn.Keys)
                    {
                        var alarmSettings = anomalousTraceAlarmSettingsByIdn[idn];
                        if (alarmSettings.IsNullOrEmpty())
                            continue;

                        var serviceItemsGroupForIdn = serviceItemsGroupList.Where(
                                item => !item.DeviceId.IsNullOrEmpty() && TrnModelKey.FromId<MSEKEY>(item.DeviceId, UnitOfWork.Encryptor).IDN == idn).ToList();

                        var measureTypes = alarmSettings.Keys;
                        foreach (var measureType in measureTypes)
                        {
                            var itemsToProcess = serviceItemsGroupForIdn.Where(
                                item => item.MeasureType == measureType).ToList();

                            try
                            {
                                var settings = alarmSettings[measureType];
                                if (settings == null || !settings.CounterThreshold.HasValue || !settings.ValidSamplesCounterThresholdForAutoResolution.HasValue)
                                {
                                    UnitOfWork.Logger.WriteWarning($"Thresholds not configured for anomalous traces alarm. Idn: {idn}, Measure Type: {measureType}");
                                    continue;
                                }

                                // Avoid to serialize the configuration for each device
                                var currentConfig = alarmSettings.SerializeAsJson(UnitOfWork.Context);

                                ProcessTraces(alarmValue, idn, itemsToProcess, settings.CounterThreshold, settings.ValidSamplesCounterThresholdForAutoResolution, settings.Severity, measureType, currentConfig);
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(ex, $"Error processing anomalous traces for service: {serviceKind} IDN: {idn} measure type: {measureType}");

                                UnitOfWork.ThrowIfNotConnected();

                                // process next items
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing load profiles for anomalous samples: {ex.Message} ");
                throw;
            }
        }

        private void ProcessLoadProfilesInvalidSamples(MarkedData<InternalLoadProfileForAlarmProcessingV1> markedItems, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings)
        {
            try
            {
                if (markedItems == null || markedItems.Items.IsNullOrEmpty())
                    return;

                var alarmValue = MdmAlarmValue.InvalidSamples;

                var itemsByService = markedItems.Items.GroupBy(item => item.ServiceKind);
                foreach (var serviceItemsGroup in itemsByService)
                {
                    var serviceKind = serviceItemsGroup.Key;

                    var invalidTraceAlarmSettingsByIdn = measurementAlarmSettings.GetEnabledInvalidTraceAlarmsByIdn(serviceKind);

                    if (invalidTraceAlarmSettingsByIdn.IsNullOrEmpty())
                        continue;

                    // avoid many scans
                    var serviceItemsGroupList = serviceItemsGroup.ToList();

                    foreach (var idn in invalidTraceAlarmSettingsByIdn.Keys)
                    {
                        var alarmSettings = invalidTraceAlarmSettingsByIdn[idn];
                        if (alarmSettings.IsNullOrEmpty())
                            continue;

                        var serviceItemsGroupForIdn = serviceItemsGroupList.Where(
                                item => !item.DeviceId.IsNullOrEmpty() && TrnModelKey.FromId<MSEKEY>(item.DeviceId, UnitOfWork.Encryptor).IDN == idn).ToList();

                        var measureTypes = alarmSettings.Keys;
                        foreach (var measureType in measureTypes)
                        {
                            var itemsToProcess = serviceItemsGroupForIdn.Where(
                                item => item.MeasureType == measureType).ToList();

                            try
                            {
                                var settings = alarmSettings[measureType];
                                if (settings == null || !settings.CounterThreshold.HasValue || !settings.ValidSamplesCounterThresholdForAutoResolution.HasValue)
                                {
                                    UnitOfWork.Logger.WriteWarning($"Thresholds not configured for invalid traces alarm. Idn: {idn}, Measure Type: {measureType}");
                                    continue;
                                }

                                // Avoid to serialize the configuration for each device
                                var currentConfig = alarmSettings.SerializeAsJson(UnitOfWork.Context);

                                ProcessTraces(alarmValue, idn, itemsToProcess, settings.CounterThreshold, settings.ValidSamplesCounterThresholdForAutoResolution, settings.Severity, measureType, currentConfig);
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(ex, $"Error processing invalid traces for service: {serviceKind} IDN: {idn} measure type: {measureType}");

                                UnitOfWork.ThrowIfNotConnected();

                                // process next items
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing load profiles for invalid samples: {ex.Message} ");
                throw;
            }
        }

        private void ProcessTraces(int alarmValue, string idn, List<InternalLoadProfileForAlarmProcessingV1> itemsToProcess, uint? counterThreshold, uint? resolutionThreshold, MdmAlarmSeverity? alarmSeverity, MdmQuarterHourLoadProfileMeasureType measureType, string currentConfig)
        {
            if (itemsToProcess.IsNullOrEmpty())
                return;

            try
            {
                var alarmType = GetAlarmType(measureType);

                var deviceIds = itemsToProcess.DistinctBy(item => item.DeviceId).Select(item => item.DeviceId);
                Dictionary<string, AlarmInProgressV1> processingAlarms = _repoAlarms.GetProcessingAlarms(idn, deviceIds, alarmType, alarmValue);

                var loadProfilesByDevice = itemsToProcess.GroupBy(item => item.DeviceId);
                foreach (var loadProfilesGroup in loadProfilesByDevice)
                {
                    var deviceId = loadProfilesGroup.Key;

                    var loadProfilesToCheck = OrderAndFilterForAlarm(alarmValue, itemsToProcess, counterThreshold, resolutionThreshold);

                    if (loadProfilesToCheck.IsNullOrEmpty())
                        continue;

                    IAlarmInProgressStartInfo loadProfileAlarm = null;
                    if (processingAlarms.ContainsKey(deviceId))
                    {
                        var alarmInProgress = processingAlarms[deviceId];

                        if (!alarmInProgress.StartDate.HasValue)
                        {
                            UnitOfWork.Logger.WriteWarning($"Alarm [{alarmValue}] has no start date for device Id {deviceId}");
                            continue;
                        }

                        loadProfileAlarm = alarmInProgress;
                    }

                    foreach (var loadProfile in loadProfilesToCheck)
                    {
                        if (loadProfileAlarm?.StartDate != null)
                        {
                            if (loadProfile.SamplingDate <= loadProfileAlarm.StartDate)
                                continue;

                            loadProfileAlarm = ProcessTraceWithAlarm(alarmValue, idn, loadProfile, loadProfileAlarm, counterThreshold, resolutionThreshold);
                        }
                        else
                        {
                            loadProfileAlarm = ProcessTraceWithoutAlarm(alarmValue, deviceId, measureType, loadProfile, counterThreshold, alarmSeverity, currentConfig);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing traces for alarm [{alarmValue}]: {ex.Message} ");
                throw;
            }
        }

        private List<InternalLoadProfileForAlarmProcessingV1> OrderAndFilterForAlarm(int alarmValue, List<InternalLoadProfileForAlarmProcessingV1> itemsToProcess, uint? counterThreshold, uint? resolutionThreshold)
        {
            if (itemsToProcess.IsNullOrEmpty())
                return null;

            var result = new List<InternalLoadProfileForAlarmProcessingV1>();

            var descOrderedLoadProfiles = itemsToProcess.OrderByDescending(item => item.SamplingDate).ToList();

            switch (alarmValue)
            {
                case MdmAlarmValue.AnomalousSamples:
                    // add all the last load profiles that create or update an alarm so that all occurrences are saved
                    foreach (var loadProfile in descOrderedLoadProfiles)
                    {
                        if (IsAlarmLoadProfile(alarmValue, loadProfile, counterThreshold))
                        {
                            result.Add(loadProfile);
                        }
                        else if (IsResolvingLoadProfile(loadProfile, resolutionThreshold))
                        {
                            result.Add(loadProfile);

                            break;
                        }
                    }
                    
                    result = result.OrderBy(item => item.SamplingDate).ToList();

                    return result;

                case MdmAlarmValue.InvalidSamples:
                    // just take the last load profile to resolve, create or update the alarm (only 1 occurrence is saved)
                    if (descOrderedLoadProfiles.IsNullOrEmpty())
                        return null;

                    var loadProfileToProcess = descOrderedLoadProfiles.FirstOrDefault(item => IsResolvingLoadProfile(item, resolutionThreshold) || IsAlarmLoadProfile(alarmValue, item, counterThreshold));
                    if (loadProfileToProcess == null)
                        return null;

                    result.Add(loadProfileToProcess);

                    break;

                default:
                    throw new Exception($"Unexpected alarm value [{alarmValue}] for trace alarm");
            }

            return result;
        }

        private IAlarmInProgressStartInfo ProcessTraceWithAlarm(int alarmValue, string idn, InternalLoadProfileForAlarmProcessingV1 loadProfile, IAlarmInProgressStartInfo alarmInProgress, uint? counterThreshold, uint? resolutionThreshold)
        {
            IAlarmInProgressStartInfo result = alarmInProgress;

            try
            {
                if (!alarmInProgress.StartDate.HasValue)
                    return alarmInProgress;

                if (loadProfile.SamplingDate <= alarmInProgress.StartDate)
                    return alarmInProgress;

                ValidateAlarmValueForTraceAlarms(alarmValue);

                if (IsAlarmLoadProfile(alarmValue, loadProfile, counterThreshold))
                {
                    var occurrenceDate = loadProfile.SamplingDate;
                    var alarmCounter = GetTraceAlarmCounter(alarmValue, loadProfile);
                    var furtherInfo = BuildTraceFurtherInfo(alarmValue, alarmCounter.Value);

                    if (alarmValue == MdmAlarmValue.AnomalousSamples)
                    {
                        _repoAlarms.CreateOccurrence(alarmInProgress, occurrenceDate, furtherInfo);
                    }
                    else if (alarmValue == MdmAlarmValue.InvalidSamples)
                    {
                        _repoAlarms.UpdateLastOccurrenceIfNewer(alarmInProgress.Id, alarmInProgress.ReportingAlarmId, occurrenceDate, furtherInfo);
                    }
                    else
                        throw new Exception($"Unexpected alarm value [{alarmValue}] while updating trace alarm");
                }
                else if (IsResolvingLoadProfile(loadProfile, resolutionThreshold))
                {
                    if (!_autosolveByValidReadingMessageByIdn.ContainsKey(idn))
                    {
                        var notesStringResource = nameof(Messages.AlarmStatusNoteAutoresolvedForValidReading);
                        var autosolveMessage = TryGetLocalizedMessage(idn, notesStringResource);
                        _autosolveByValidReadingMessageByIdn.Add(idn, autosolveMessage);
                    }
                    var notes = _autosolveByValidReadingMessageByIdn[idn];

                    _repoAlarms.SolveAlarmAndDeleteProcessing(alarmInProgress.ReportingAlarmId, loadProfile.SamplingDate, notes, alarmInProgress.Id);

                    result = null;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing traces with existing alarm [{alarmValue}] for device {_repoAlarms.TryGetInternalDeviceIdForLog(loadProfile.DeviceId)}: {ex.Message} ");

                UnitOfWork.ThrowIfNotConnected();
            }

            return result;
        }

        private IAlarmInProgressStartInfo ProcessTraceWithoutAlarm(int alarmValue, string deviceId, MdmQuarterHourLoadProfileMeasureType measureType, InternalLoadProfileForAlarmProcessingV1 loadProfile, uint? counterThreshold, MdmAlarmSeverity? alarmSeverity, string currentConfig)
        {
            try
            {
                if (IsAlarmLoadProfile(alarmValue, loadProfile, counterThreshold))
                {
                    var alarmCount = GetTraceAlarmCounter(alarmValue, loadProfile) ?? 0;
                    var severity = alarmSeverity ?? MdmAlarmSeverity.Low;

                    return CreateTraceAlarm(alarmValue, deviceId, alarmCount, loadProfile, measureType, severity, currentConfig);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error processing trace without existing alarm [{alarmValue}] for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message} ");

                UnitOfWork.ThrowIfNotConnected();
            }

            return null;
        }

        private IAlarmInProgressStartInfo CreateTraceAlarm(int alarmValue, string deviceId, int alarmCount, InternalLoadProfileForAlarmProcessingV1 loadProfile, MdmQuarterHourLoadProfileMeasureType measureType, MdmAlarmSeverity alarmSeverity, string currentConfig)
        {
            try
            {
                InternalBaseAlarmFurtherInfoV1 furtherInfo;

                ValidateAlarmValueForTraceAlarms(alarmValue);

                furtherInfo = BuildTraceFurtherInfo(alarmValue, alarmCount);

                var companyId = _repoAlarms.GetCompanyIdFromDeviceId(deviceId);

                // Add a new alarm
                var alarmData = new InternalDataForAlarmProcessingBaseInfoV1()
                {
                    CompanyId = companyId,
                    WarehouseDeviceId = deviceId,
                    AlarmValue = alarmValue,
                    Timestamp = loadProfile.SamplingDate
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
                var createdAlarm = _repoAlarms.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo);

                var result = new AlarmInProgressStartInfo()
                {
                    Id = createdAlarm.Id,
                    ReportingAlarmId = createdAlarm.ReportingAlarmId,
                    StartDate = alarmData.Timestamp
                };

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error creating trace alarm [{alarmValue}] on DeviceDataId: {loadProfile.DeviceId}: {ex.Message}");
                throw;
            }
        }

        private void ValidateAlarmValueForTraceAlarms(int alarmValue)
        {
            switch (alarmValue)
            {
                case MdmAlarmValue.AnomalousSamples:
                case MdmAlarmValue.InvalidSamples:
                    return;
                default:
                    throw new Exception($"Unexpected alarm value [{alarmValue}] for trace alarm");
            }
        }

        private InternalBaseAlarmFurtherInfoV1 BuildTraceFurtherInfo(int alarmValue, int alarmCount)
        {
            InternalBaseAlarmFurtherInfoV1 furtherInfo;

            switch (alarmValue)
            {
                case MdmAlarmValue.AnomalousSamples:
                    furtherInfo = BuildAnomalousTraceFurtherInfo(alarmCount);
                    return furtherInfo;
                case MdmAlarmValue.InvalidSamples:
                    furtherInfo = BuildInvalidTraceFurtherInfo(alarmCount);
                    return furtherInfo;
                default:
                    return new InternalBaseAlarmFurtherInfoV1();
            }
        }

        private bool IsResolvingLoadProfile(InternalLoadProfileForAlarmProcessingV1 loadProfile, uint? resolutionThreshold)
        {
            bool result = loadProfile.NSamplesOK.HasValue && resolutionThreshold.HasValue && loadProfile.NSamplesOK >= resolutionThreshold;

            return result;
        }

        private bool IsAlarmLoadProfile(int alarmValue, InternalLoadProfileForAlarmProcessingV1 loadProfile, uint? counterThreshold)
        {
            bool hasAlarm;

            var loadProfileCounter = GetTraceAlarmCounter(alarmValue, loadProfile);
            hasAlarm = loadProfileCounter.HasValue && counterThreshold.HasValue && loadProfileCounter >= counterThreshold;

            return hasAlarm;
        }

        private int? GetTraceAlarmCounter(int alarmValue, InternalLoadProfileForAlarmProcessingV1 loadProfile)
        {
            switch (alarmValue)
            {
                case MdmAlarmValue.AnomalousSamples:
                    return loadProfile.NSamplesOutage;

                case MdmAlarmValue.InvalidSamples:
                    return loadProfile.NSamplesKO;

                default:
                    return null;
            }
        }

        private MdmAlarmType GetAlarmType(MdmQuarterHourLoadProfileMeasureType measureType)
        {
            MdmAlarmType alarmType;

            //TODO[ALLARMI] for WATER and GAS services use the correct alarm type depending on communication technology
            switch (measureType)
            {
                case MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import:
                    alarmType = MdmAlarmType.ActiveEnergyImport;
                    break;
                case MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export:
                    alarmType = MdmAlarmType.ActiveEnergyExport;
                    break;
                default:
                    alarmType = MdmAlarmType.NotDefined;
                    break;
            }

            return alarmType;
        }

        private void CleanupLoadProfileMarkedItems()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoAlarms.UnmarkLoadProfileForAlarmProcessingCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed load profile alarm markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removal of load profile alarm markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        private InternalAnomalousTraceAlarmFurtherInfoV1 BuildAnomalousTraceFurtherInfo(int anomalousCount)
        {
            var furtherInfo = new InternalAnomalousTraceAlarmFurtherInfoV1()
            {
                AnomalousTraceCount = anomalousCount
            };

            return furtherInfo;
        }

        private InternalInvalidTraceAlarmFurtherInfoV1 BuildInvalidTraceFurtherInfo(int invalidCount)
        {
            var furtherInfo = new InternalInvalidTraceAlarmFurtherInfoV1()
            {
                InvalidTraceCount = invalidCount
            };

            return furtherInfo;
        }
    }
}
