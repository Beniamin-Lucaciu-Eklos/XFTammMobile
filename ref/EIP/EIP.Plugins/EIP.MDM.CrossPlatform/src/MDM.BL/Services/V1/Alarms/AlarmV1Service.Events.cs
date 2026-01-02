using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {

        public async Task DeviceEventAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(DeviceEventAlarmsProcessAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupDeviceEventMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    var itemsToProcess = _repoAlarms.MarkDeviceEventsItems(marker, maxItems);

                    if (itemsToProcess == null || itemsToProcess.Items.IsNullOrEmpty())
                        return Task.FromResult(0);

                    var currentConfigByService = new Dictionary<MdmServiceKind, string>();

                    foreach (var eventItem in itemsToProcess.Items)
                    {
                        try
                        {
                            if (!currentConfigByService.ContainsKey(eventItem.Service))
                            {
                                var configToAdd = deviceEventAlarmSettings.SerializeSettingsForService(eventItem.Service, UnitOfWork.Context);
                                currentConfigByService.Add(eventItem.Service, configToAdd);
                            }

                            var currentConfig = currentConfigByService[eventItem.Service];
                            ProcessAlarmForEvent(eventItem, deviceEventAlarmSettings, currentConfig);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, "Error processing event for alarm");
                            // process next event
                        }
                    };

                    _repoAlarms.RemoveAndLogDeviceEvents(marker);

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

        public async Task DeviceEventAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(DeviceEventAlarmsCleanupAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    var itemsCount = _repoAlarms.CleanupDeviceEventForAlarmProcessingHistory(thresholdDays, maxItemsPerIteration);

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

        private void CleanupDeviceEventMarkedItems()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoAlarms.UnmarkDeviceEventsForAlarmProcessingCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed device event alarm markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removal of device event alarm markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }
        private void ProcessAlarmForEvent(InternalDeviceEventForAlarmProcessingV1 eventItem, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, string currentConfig)
        {
            try
            {
                if (eventItem == null)
                    throw new Exception("Null event for alarm processing while processing alarm");

                // Additional check, not really necessary as events in M_IEVEA are already filtered
                if (deviceEventAlarmSettings?.ExistsEnabledRuleForAlarm(eventItem.Service, eventItem.CompanyId, eventItem.AlarmValue) ?? false)
                {
                    uint daysOfToleranceAfterInstallation = deviceEventAlarmSettings.GetDaysOfToleranceAfterInstallation(eventItem.CompanyId, eventItem.Service);

                    if (!_repoAlarms.IsInsideInstallationTolerance(eventItem.WarehouseDeviceId, eventItem.Timestamp, daysOfToleranceAfterInstallation))
                    {

                        var alarmInProgress = _repoAlarms.LoadAlarmInProgress(eventItem.WarehouseDeviceId, eventItem.AlarmValue, MdmAlarmType.NotDefined);
                        if (alarmInProgress != null)
                        {
                            // Add an alarm occurence
                            if (alarmInProgress.ReportingAlarmId == null)
                                throw new Exception($"No reference found to reporting alarm from M_IEVEA with ID: {eventItem.Id} for device ID: {eventItem.WarehouseDeviceId}");

                            var furtherInfo = new InternalDeviceEventAlarmFurtherInfoV1()
                            {
                                ManufacturerEventCode = eventItem.ManufacturerEventCode,
                                ManufacturerEventDescription = eventItem.ManufacturerEventDescription
                            };
                            _repoAlarms.CreateOccurrence(alarmInProgress, eventItem.Timestamp, furtherInfo);
                        }
                        else
                        {
                            // Add a new alarm
                            var alarmConfig = deviceEventAlarmSettings.GetCategoryAndSeverity(eventItem.CompanyId, eventItem.Service, eventItem.AlarmValue);
                            var category = alarmConfig.Category;
                            var severity = alarmConfig.Severity;
                            var furtherInfo = new InternalDeviceEventAlarmFurtherInfoV1()
                            {
                                ManufacturerEventCode = eventItem.ManufacturerEventCode,
                                ManufacturerEventDescription = eventItem.ManufacturerEventDescription
                            };
                            var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                            {
                                Category = category,
                                AlarmSource = MdmAlarmSource.Event,
                                AlarmType = MdmAlarmType.NotDefined,
                                Severity = severity,
                                CurrentConfig = currentConfig
                            };
                            _ = _repoAlarms.CreateAlarm(eventItem, furtherInfo, alarmBaseInfo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot process event alarm for M_IEVEA with ID: {eventItem.Id} for device ID: {eventItem.WarehouseDeviceId}");
                throw;
            }
        }
    }
}
