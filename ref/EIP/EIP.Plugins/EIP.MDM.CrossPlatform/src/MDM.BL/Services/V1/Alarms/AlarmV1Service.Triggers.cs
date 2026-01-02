using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TAMM.TranslationTier;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {
        public async Task ElaborateDeviceInstallationAlarmTriggersAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsV1, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"AlarmV1Service::{nameof(ElaborateDeviceInstallationAlarmTriggersAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var markedItems = _repoEventTrigger.MarkNewAlarmItemsWithProcessingInfo(marker, MdmEventTriggerAction.AlarmDeviceInstallation, MdmAlarmValue.DeviceNeverCommunicating, MdmAlarmType.NotDefined, maxItemsPerIteration);

                if (markedItems.Count > 0)
                {
                    try
                    {
                        var deviceAlarmBaseInfo = new List<DeviceAlarmBaseInfoV1>();

                        var currentConfigByService = new Dictionary<MdmServiceKind, string>();
                        markedItems.Each(item =>
                        {
                            if (item.ProcessingAlarmId.IsNullOrEmpty())
                            {
                                var alarmInfo = BuildNeverCommunicatingAlarmFromInstallationInfo(item, currentConfigByService, deviceAlarmSettingsV1);

                                deviceAlarmBaseInfo.Add(alarmInfo);
                            }
                        });

                        _repoAlarms.CreateProcessingAlarms(deviceAlarmBaseInfo);

                        _repoEventTrigger.ChangeStatusByMarker(marker, MdmEventTriggerStatus.Completed, null);

                        currentConfigByService.Clear();
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Cannot perform bulk insert of processing alarms for installation triggers: {ex.Message}. Trying one insert at a time.");

                        ScanAndCreateProcessingAlarms(markedItems, MdmAlarmValue.DeviceNeverCommunicating, MdmAlarmType.NotDefined, MdmAlarmSource.Device, MdmAlarmCategory.Communications, deviceAlarmSettingsV1);
                    }

                    _repoEventTrigger.Archiviate(marker);
                }

                return Task.FromResult(markedItems.Count);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public async Task ElaborateDeviceRemovalAlarmTriggersAsync(int maxItemsPerIteration, int maxIterations, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"AlarmV1Service::{nameof(ElaborateDeviceRemovalAlarmTriggersAsync)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var markedItems = _repoEventTrigger.MarkNewAlarmItems(marker, MdmEventTriggerAction.AlarmDeviceRemoval, maxItemsPerIteration);

                if (markedItems.Count > 0)
                {
                    // One device removal trigger may solve many alarms: process each group entirely before changing the trigger status
                    var alarmsToSolveGroups = markedItems.GroupBy(trig => trig.Id);

                    foreach (var alarmsToSolveForTrigger in alarmsToSolveGroups)
                    {
                        var triggerId = alarmsToSolveForTrigger.Key;
                        try
                        {
                            SolveAlarmsForTrigger(alarmsToSolveForTrigger, deviceEventAlarmSettings, deviceAlarmSettings, measurementAlarmSettings);

                            _repoEventTrigger.ChangeStatus(triggerId, MdmEventTriggerStatus.Completed, null);
                        }
                        catch (Exception ex)
                        {
                            TryChangeTriggerStatusToError(triggerId, ex.Message);
                        }
                    }

                    _repoEventTrigger.Archiviate(marker);
                }

                return Task.FromResult(markedItems.Count);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        private void ScanAndCreateProcessingAlarms(List<EventTriggerForAlarmProcessingIdV1> alarmTriggers, int alarmValue, MdmAlarmType alarmType, MdmAlarmSource alarmSource, MdmAlarmCategory alarmCategory, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsV1)
        {
            var currentConfigByService = new Dictionary<MdmServiceKind, string>();
            foreach (var item in alarmTriggers)
            {
                try
                {
                    if (item.ProcessingAlarmId.IsNullOrEmpty())
                    {
                        var deviceAlarmBaseInfo = BuildNeverCommunicatingAlarmFromInstallationInfo(item, currentConfigByService, deviceAlarmSettingsV1);

                        _repoAlarms.CreateProcessingAlarm(deviceAlarmBaseInfo);
                    }

                    _repoEventTrigger.ChangeStatus(item.Id, MdmEventTriggerStatus.Completed, null);
                }
                catch (Exception ex)
                {
                    TryChangeTriggerStatusToError(item.Id, ex.Message);
                }
            }

            currentConfigByService.Clear();
        }

        private void TryChangeTriggerStatusToError(string itemId, string message)
        {
            try
            {
                _repoEventTrigger.ChangeStatus(itemId, MdmEventTriggerStatus.Error, message);
                UnitOfWork.Logger.WriteError($"Changed status to trigger {itemId} on error: {message}");
            }
            catch (Exception exCh)
            {
                UnitOfWork.Logger.WriteError($"Error changing status to trigger {itemId} on error {message}: {exCh.Message}");
            }
        }

        private void SolveAlarmsForTrigger(IGrouping<string, EventTriggerForAlarmProcessingV1> alarmsToSolveForTriggerId, DeviceEventAlarmSettingsHelperV1 deviceEventAlarmSettings, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, MeasurementAlarmSettingsHelperV1 measurementAlarmSettings)
        {
            foreach (var item in alarmsToSolveForTriggerId)
            {
                if (!item.ProcessingAlarmId.IsNullOrEmpty() && !item.AlarmSource.IsNullOrWhiteSpace())
                {
                    var alarmInfo = item.AdditionalInfo.TryDeserializeJson<InternalDeviceRemovalTriggerInfo>(UnitOfWork.Context);

                    if (alarmInfo.IsNullOrWhiteSpace())
                        throw new Exception($"Cannot extract {nameof(InternalDeviceRemovalTriggerInfo)} from trigger additional info");

                    if (!alarmInfo.RemovalDate.HasValue)
                        throw new Exception("Missing Removal Date in additional info");

                    if (item.AlarmStartDate.HasValue && item.AlarmStartDate.Value < alarmInfo.RemovalDate.Value)
                    {
                        var idn = EventTriggerV1MappingHelper.GetIdn(item, UnitOfWork.Context);

                        if (!item.AlarmId.IsNullOrEmpty() && IsAutoresolutionEnabledForAlarm(idn, item.AlarmSource, alarmInfo.ServiceKind, deviceEventAlarmSettings, deviceAlarmSettings, measurementAlarmSettings))
                        {
                            if (!_autosolveByRemovalMessageByIdn.ContainsKey(idn))
                            {
                                var notesStringResource = nameof(Messages.AlarmStatusNoteAutoresolvedForDeviceRemoval);
                                var autosolveMessage = TryGetLocalizedMessage(idn, notesStringResource);
                                _autosolveByRemovalMessageByIdn.Add(idn, autosolveMessage);
                            }
                            var notes = _autosolveByRemovalMessageByIdn[idn];

                            _repoAlarms.SolveAlarmAndDeleteProcessing(item.AlarmId, alarmInfo.RemovalDate.Value, notes, item.ProcessingAlarmId);
                        }
                        else
                        {
                            _repoAlarms.DeleteProcessingAlarm(item.ProcessingAlarmId);
                        }
                    }
                }
            }
        }
    }
}
