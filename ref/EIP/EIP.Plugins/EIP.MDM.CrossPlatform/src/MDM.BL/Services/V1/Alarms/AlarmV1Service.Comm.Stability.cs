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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {

        private void ProcessCommunicationStabilityAlarms(MdmServiceKind serviceKind, DateTime processingDate, IEnumerable<DailyProcessingAlarmDevice> markedItems, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            try
            {
                var thresholdDaysByIdn = deviceAlarmSettings?.GetStabilityThresholdDaysByEnabledIdn(serviceKind);
                var deviceIds = markedItems.Select(x => x.DeviceId).ToList();

                var missingCommunicationsInfoByDevice = _repoAlarms.GetLastMissingCommunications(processingDate, deviceIds, thresholdDaysByIdn, true);

                foreach (var missingCommunications in missingCommunicationsInfoByDevice)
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

                    var furtherInfo = new InternalCommunicationStabilityAlarmFurtherInfoV1()
                    {
                        DaysWithoutSuccessCommunications = alarmCounter
                    };

                    try
                    {
                        var companyId = missingCommunications.CompanyId;
                        var severity = deviceAlarmSettings.GetCommunicationStabilitySeverity(companyId, serviceKind);

                        CreateOrUpdateCommunicationAlarm(processingDate, missingCommunications, furtherInfo, MdmAlarmValue.DeviceCommunicationStability, severity, thresholdDaysByIdn, deviceAlarmSettings, alarmCounter, processingDate);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing communication stability alarm for deviceId {missingCommunications.DeviceId}: {ex.Message}");
                        // process next alarm
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error processing communication stability alarms: {ex.Message}");
                throw ex;
            }
        }

        private void ProcessCommunicationForCommunicationStabilityAutoresolution(MarkedData<InternalCommunicationForAlarmProcessingV1> itemsToProcess)
        {
            if (itemsToProcess?.Items == null)
                return;

            var successCommunications = itemsToProcess.Items.Where(item => item.CommunicationResult == MdmDeviceCommunicationResult.Success);

            // for each device keep only the last successful communication
            var filteredCommunications = GetLastForEachDevice(successCommunications);

            var commStabilityProcessingAlarms = _repoAlarms.GetCommunicationStabilitySolvingProcessingAlarms(filteredCommunications);

            foreach (var processingAlarm in commStabilityProcessingAlarms)
            {
                try
                {
                    SolveAlarmByCommunication(processingAlarm);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError($"Error on communication stability autoresolution on processing alarm Id {processingAlarm.Id}: {ex.Message}");

                    UnitOfWork.ThrowIfNotConnected();

                    // process next item
                }
            }
        }

        public async Task CommunicationStabilityProcessAsync(int maxItemsPerIteration, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token)
        {
            try
            {
                if (deviceAlarmSettings == null)
                    return;

                var processingDay = DateTime.Now.Date.AddDays(-1);

                Func<string, string> GetCompleteLogMessage = (message) =>
                {
                    return $"{nameof(CommunicationStabilityProcessAsync)}: {message}";
                };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                var stabilityEnabledIdnByService = deviceAlarmSettings.GetCommunicationStabilityEnabledIdnByService();
                var daysOfToleranceByIdn = deviceAlarmSettings.GetDaysOfToleranceForCommunicationStabilityEnabledIdns();

                Func<int, CancellationToken, Task<MarkedData<DailyProcessingAlarmDevice>>> getDataToBeProcessed = (maxItems, ct) =>
                {
                    // Delete old daily alarm data including any alarm value
                    _ = _repoAlarms.DeleteDailyProcessedAlarmDevicesBefore(processingDay);

                    // mark items of any enabled service
                    var itemsToProcess = MarkCommunicationStabilityDailyAlarmItems(processingDay, maxItems, stabilityEnabledIdnByService, daysOfToleranceByIdn);

                    return Task.FromResult(itemsToProcess);
                };

                Func<MarkedData<DailyProcessingAlarmDevice>, CancellationToken, Task> onProcessData = (markedData, ct) =>
                {
                    if (markedData.MarkedCount == 0 || markedData.Items.IsNullOrEmpty())
                        return Task.CompletedTask;

                    // manage a service at a time
                    foreach (var serviceKind in stabilityEnabledIdnByService.Keys)
                    {
                        var serviceMarkedData = markedData.Items.Where(item => item.ServiceKind == serviceKind);
                        if (!serviceMarkedData.IsNullOrEmpty())
                        {
                            ProcessCommunicationStabilityAlarms(serviceKind, processingDay, serviceMarkedData, deviceAlarmSettings);
                        }
                    }

                    return Task.CompletedTask;
                };

                Func<CancellationToken, Task> onFinishWithoutDataToBeProcessed = ct =>
                {
                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("No Communicating Stability processing alarm found to process. Exiting..."));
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

        private MarkedData<DailyProcessingAlarmDevice> MarkCommunicationStabilityDailyAlarmItems(DateTime processingDay, int maxItems, Dictionary<MdmServiceKind, List<string>> stabilityEnabledIdnByService, Dictionary<string, uint> daysOfToleranceByIdn)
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

                if (stabilityEnabledIdnByService.IsNullOrEmpty() || daysOfToleranceByIdn.IsNullOrEmpty())
                    return markedData;

                // mark each service at a time and join the results
                foreach (MdmServiceKind service in stabilityEnabledIdnByService.Keys)
                {
                    if (!stabilityEnabledIdnByService[service].IsNullOrEmpty())
                    {
                        var remainingMaxItems = maxItems - markedData.MarkedCount;

                        if (remainingMaxItems > 0)
                        {
                            MarkedData<DailyProcessingAlarmDevice> serviceItemsToProcess = _repoAlarms.MarkDailyAlarmItemsForCommunicationStability(service, processingDay, marker, remainingMaxItems, stabilityEnabledIdnByService[service], daysOfToleranceByIdn);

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
                UnitOfWork.Logger.WriteError($"Failed marking daily alarm items for communication stability: {ex.Message} ");
                throw;
            }
        }
    }
}
