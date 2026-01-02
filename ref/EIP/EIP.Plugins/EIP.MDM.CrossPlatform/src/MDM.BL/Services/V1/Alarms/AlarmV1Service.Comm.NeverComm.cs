using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {
        private void ProcessCommunicationForNeverCommunicatingAutoresolution(MarkedData<InternalCommunicationForAlarmProcessingV1> itemsToProcess)
        {
            if (itemsToProcess?.Items == null)
                return;

            // NOTE: The Failed status is for failed communication attempts that are not processed for alarms (not inserted in M_ICOMDA)
            //       Then this filter is just for double check.
            var solvingCommunications = itemsToProcess.Items.Where(item => item.CommunicationResult == MdmDeviceCommunicationResult.Success || item.CommunicationResult == MdmDeviceCommunicationResult.PartialSuccess);

            // for each device keep only the last communication
            var filteredCommunications = GetLastForEachDevice(solvingCommunications);

            var neverCommProcessingAlarms = _repoAlarms.GetNeverCommunicatingSolvingProcessingAlarms(filteredCommunications);

            foreach (var processingAlarm in neverCommProcessingAlarms)
            {
                try
                {
                    SolveAlarmByCommunication(processingAlarm);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError($"Error on never communication autoresolution on processing alarm Id {processingAlarm.Id}: {ex.Message}");

                    UnitOfWork.ThrowIfNotConnected();

                    // process next item
                }
            }
        }

        public async Task DeviceNeverCommunicatingProcessAsync(int maxItemsPerIteration, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token)
        {
            try
            {
                if (deviceAlarmSettings == null)
                    return;

                var currentConfig = deviceAlarmSettings.SerializeAsJson(UnitOfWork.Context);

                Func<string, string> GetCompleteLogMessage = (message) =>
                {
                    return $"{nameof(DeviceNeverCommunicatingProcessAsync)}: {message}";
                };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                Func<int, CancellationToken, Task<MarkedData<AlarmInProgressV1>>> getDataToBeProcessed = (maxItems, ct) =>
                {
                    var itemsToProcess = MarkNeverCommunicatingProcessingAlarmItems(maxItems, deviceAlarmSettings);

                    return Task.FromResult(itemsToProcess);
                };

                Func<MarkedData<AlarmInProgressV1>, CancellationToken, Task> onProcessData = (markedData, ct) =>
                {
                    ProcessNeverCommunicatingAlarms(markedData, currentConfig);

                    return Task.CompletedTask;
                };

                Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No Never Communicating processing alarm found to process. Exiting..."));
                    return Task.CompletedTask;
                };

                Func<List<long>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
                {
                    UnmarkNeverCommunicatingAlarms(markers, GetCompleteLogMessage);
                    return Task.CompletedTask;
                };

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

                try
                {
                    CleanupProcessingAlarmMarkedItems();
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, "Error on cleanup of processing alarm markers");
                    // continue to try processing the non-marked items
                }

                await ApplyCompletedProcessingStrategyWithNumericMarkerAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, token);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private MarkedData<AlarmInProgressV1> MarkNeverCommunicatingProcessingAlarmItems(int maxItems, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            long marker = GetNewNumericProcessingMarker();

            Dictionary<string, Dictionary<MdmServiceKind, uint>> thresholdsDaysForIDN = deviceAlarmSettings.GetDaysOfNeverCommunicatingToleranceForEnabledIDNs();

            var itemsToProcess = _repoAlarms.MarkNeverCommunicatingProcessingAlarmItems(marker, maxItems, thresholdsDaysForIDN);

            return itemsToProcess;
        }

        private void ProcessNeverCommunicatingAlarms(MarkedData<AlarmInProgressV1> markedData, string currentConfig)
        {
            if (markedData.MarkedCount == 0 || markedData.Items.IsNullOrEmpty())
                return;

            var alarmIds = new List<string>();
            foreach (var item in markedData.Items)
            {
                if (item.ReportingAlarmId.IsNullOrEmpty())
                {
                    // create the alarm
                    _repoAlarms.CreateAlarm(item, currentConfig);
                }
                else
                {
                    alarmIds.Add(item.ReportingAlarmId);
                }
            }
            _repoAlarms.UpdateLastOccurrenceAndDetectionDate(alarmIds);
        }

        private void UnmarkNeverCommunicatingAlarms(List<long> tags, Func<string, string> logMessage)
        {
            try
            {
                int unmarkedCommands = _repoAlarms.UnmarkProcessingAlarms(tags);
                UnitOfWork.Logger.WriteDebug(logMessage($"Removed processing markers \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\" for {unmarkedCommands} never communicating processing alarms"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(logMessage($"Failed Removed processing markers for never communicating processing alarms: \"{tags.SafeJoin(TrnSeparators.PropertiesSeparator)}\": {ex.Message} "));
            }
        }

        private DeviceAlarmBaseInfoV1 BuildNeverCommunicatingAlarmFromInstallationInfo(EventTriggerV1 item, Dictionary<MdmServiceKind, string> currentConfigByService, DeviceAlarmSettingsHelperV1 deviceAlarmSettingsV1)
        {
            DeviceAlarmBaseInfoV1 result;
            var alarmInfo = item.AdditionalInfo.TryDeserializeJson<InternalDeviceInstallationTriggerInfo>(UnitOfWork.Context);

            if (alarmInfo.IsNullOrWhiteSpace())
                throw new Exception($"Cannot extract {nameof(InternalDeviceInstallationTriggerInfo)} from trigger additional info");

            if (!alarmInfo.InstallationDate.HasValue)
            {
                throw new Exception($"Missing Installation Date in additional info");
            }

            if (alarmInfo.WarehouseDeviceId.IsNullOrEmpty())
            {
                throw new Exception($"Missing Warehouse Device Id in additional info");
            }

            if (!currentConfigByService.ContainsKey(alarmInfo.ServiceKind))
            {
                var currentConfig = deviceAlarmSettingsV1.SerializeSettingsForService(alarmInfo.ServiceKind, UnitOfWork.Context);
                currentConfigByService.Add(alarmInfo.ServiceKind, currentConfig);
            }

            var idn = EventTriggerV1MappingHelper.GetIdn(item, UnitOfWork.Context);

            MdmAlarmSeverity severity = deviceAlarmSettingsV1.GetNeverCommunicatingSeverity(idn, alarmInfo.ServiceKind);

            result = new DeviceAlarmBaseInfoV1()
            {
                DeviceId = alarmInfo.WarehouseDeviceId,
                AlarmSeverity = severity,
                AlarmType = MdmAlarmType.NotDefined,
                AlarmSource = MdmAlarmSource.Device,
                AlarmCategory = MdmAlarmCategory.Communications,
                AlarmValue = MdmAlarmValue.DeviceNeverCommunicating,
                CurrentConfig = currentConfigByService[alarmInfo.ServiceKind],
                StartDate = alarmInfo.InstallationDate.Value,
                AlarmCounter = 0,
                CounterDate = null
            };

            return result;
        }
    }
}
