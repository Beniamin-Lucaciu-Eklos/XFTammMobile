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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {
        public async Task MissingCommunicationsProcessAsync(int maxItemsPerIteration, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token)
        {
            try
            {
                if (deviceAlarmSettings == null)
                    return;

                var processingDay = DateTime.Now.Date.AddDays(-1);

                Func<string, string> GetCompleteLogMessage = (message) =>
                {
                    return $"{nameof(MissingCommunicationsProcessAsync)}: {message}";
                };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                var missingCommEnabledIdnByService = deviceAlarmSettings.GetMissingCommunicationsEnabledIdnByService();
                var daysOfToleranceByIdn = deviceAlarmSettings.GetDaysOfToleranceForMissingCommunicationsEnabledIdns();

                Func<int, CancellationToken, Task<MarkedData<DailyProcessingAlarmDevice>>> getDataToBeProcessed = (maxItems, ct) =>
                {
                    // Delete old daily alarm data including any alarm value
                    _ = _repoAlarms.DeleteDailyProcessedAlarmDevicesBefore(processingDay);

                    var itemsToProcess = MarkMissingCommunicationsDailyAlarmItems(processingDay, maxItems, missingCommEnabledIdnByService, daysOfToleranceByIdn);

                    return Task.FromResult(itemsToProcess);
                };

                Func<MarkedData<DailyProcessingAlarmDevice>, CancellationToken, Task> onProcessData = (markedData, ct) =>
                {
                    if (markedData.MarkedCount == 0 || markedData.Items.IsNullOrEmpty())
                        return Task.CompletedTask;

                    // manage a service at a time
                    foreach (var serviceKind in missingCommEnabledIdnByService.Keys)
                    {
                        var serviceMarkedData = markedData.Items.Where(item => item.ServiceKind == serviceKind);
                        if (!serviceMarkedData.IsNullOrEmpty())
                        {
                            ProcessMissingCommunicationsAlarms(serviceKind, processingDay, serviceMarkedData, deviceAlarmSettings);
                        }
                    }

                    return Task.CompletedTask;
                };

                Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No Missing Communications processing alarm found to process. Exiting..."));
                    return Task.CompletedTask;
                };

                Func<List<long>, CancellationToken, Task> onFinishProcessing = (markers, ct) =>
                {
                    // Do not unmark items, they will be removed the next day
                    return Task.CompletedTask;
                };

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

                // No cleanup of old markers because every day old rows are removed from M_ALMDLY

                await ApplyCompletedProcessingStrategyWithNumericMarkerAsync(maxItemsPerIteration, getDataToBeProcessed, onProcessData, onFinishWithoutDataToBeProcessed, onFinishProcessing, token);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ProcessCommunicationForMissingCommunicationsAutoresolution(MarkedData<InternalCommunicationForAlarmProcessingV1> itemsToProcess)
        {
            if (itemsToProcess?.Items == null)
                return;

            // NOTE: The Failed status is for failed communication attempts that are not processed for alarms (not inserted in M_ICOMDA)
            //       Then this filter is just for double check.
            var solvingCommunications = itemsToProcess.Items.Where(item => item.CommunicationResult == MdmDeviceCommunicationResult.Success || item.CommunicationResult == MdmDeviceCommunicationResult.PartialSuccess);

            // for each device keep only the last communication
            var filteredCommunications = GetLastForEachDevice(solvingCommunications);

            var missingCommProcessingAlarms = _repoAlarms.GetMissingCommunicationsSolvingProcessingAlarms(filteredCommunications);

            foreach (var processingAlarm in missingCommProcessingAlarms)
            {
                try
                {
                    SolveAlarmByCommunication(processingAlarm);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError($"Error on missing communications autoresolution on processing alarm Id {processingAlarm.Id}: {ex.Message}");

                    UnitOfWork.ThrowIfNotConnected();

                    // process next item
                }
            }
        }

        private void ProcessMissingCommunicationsAlarms(MdmServiceKind serviceKind, DateTime processingDate, IEnumerable<DailyProcessingAlarmDevice> markedItems, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            try
            {
                var thresholdDaysByIdn = deviceAlarmSettings?.GetMissingCommThresholdDaysByEnabledIdn(serviceKind);
                var deviceIds = markedItems.Select(x => x.DeviceId).ToList();

                var missingCommunicationsDevices = _repoAlarms.GetLastMissingCommunications(processingDate, deviceIds, thresholdDaysByIdn, false);

                foreach (var missingCommunications in missingCommunicationsDevices)
                {
                    if ((missingCommunications?.ExpectedMissingCommunications ?? 0) <= 0)
                        continue;

                    var alarmCounter = missingCommunications.ExpectedMissingCommunications;
                    if (missingCommunications.CommunicationsAfterCurrentAlarm == 0)
                    {
                        alarmCounter += missingCommunications.CurrentAlarmCounter;
                    }

                    if (alarmCounter < missingCommunications.AlarmThresholdDays)
                        continue;

                    var furtherInfo = new InternalMissingCommunicationsAlarmFurtherInfoV1()
                    {
                        DaysWithoutCommunications = alarmCounter
                    };

                    try
                    {
                        var companyId = missingCommunications.CompanyId;
                        var severity = deviceAlarmSettings.GetMissingCommunicationsSeverity(companyId, serviceKind);

                        CreateOrUpdateCommunicationAlarm(processingDate, missingCommunications, furtherInfo, MdmAlarmValue.MissingDeviceCommunications, severity, thresholdDaysByIdn, deviceAlarmSettings, alarmCounter, processingDate);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing missing communications alarm for deviceId {missingCommunications.DeviceId}: {ex.Message}");
                        // process next alarm
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error processing missing communications alarms: {ex.Message}");
                throw ex;
            }
        }

        private MarkedData<DailyProcessingAlarmDevice> MarkMissingCommunicationsDailyAlarmItems(DateTime processingDay, int maxItems, Dictionary<MdmServiceKind, List<string>> missingCommEnabledIdnByService, Dictionary<string, uint> daysOfToleranceByIdn)
        {
            try
            {
                long marker = GetNewNumericProcessingMarker();
                MarkedData<DailyProcessingAlarmDevice> markedData = new()
                {
                    NumericMarker = marker,
                    MarkedCount = 0,
                    Items = new List<DailyProcessingAlarmDevice>(),
                };

                if (missingCommEnabledIdnByService.IsNullOrEmpty() || daysOfToleranceByIdn.IsNullOrEmpty())
                {
                    return markedData;
                }

                // mark each service at a time and join the results
                foreach (MdmServiceKind service in missingCommEnabledIdnByService.Keys)
                {
                    if (!missingCommEnabledIdnByService[service].IsNullOrEmpty())
                    {
                        var remainingMaxItems = maxItems - markedData.MarkedCount;

                        if (remainingMaxItems > 0)
                        {
                            MarkedData<DailyProcessingAlarmDevice> serviceItemsToProcess = _repoAlarms.MarkDailyAlarmItemsForMissingCommunications(service, processingDay, marker, remainingMaxItems, missingCommEnabledIdnByService[service], daysOfToleranceByIdn);

                            // Add the marked items to the result
                            if (serviceItemsToProcess != null && serviceItemsToProcess.MarkedCount > 0 && !serviceItemsToProcess.Items.IsNullOrEmpty())
                            {
                                markedData.MarkedCount += serviceItemsToProcess.MarkedCount;
                                markedData.Items = markedData.Items.Concat(serviceItemsToProcess.Items);
                            }
                        }
                    }
                }

                return markedData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed marking daily alarm items for missing communications: {ex.Message} ");
                throw;
            }
        }
    }
}
