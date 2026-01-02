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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {
        public async Task CommunicationAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(CommunicationAlarmsProcessAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupCommunicationMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    // Only communications from recognized devices are processed
                    var itemsToProcess = _repoAlarms.MarkCommunicationItems(marker, maxItems);

                    if (itemsToProcess == null || itemsToProcess.Items.IsNullOrEmpty())
                        return Task.FromResult(0);

                    try
                    {
                        ProcessCommunicationForNeverCommunicatingAutoresolution(itemsToProcess);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing never communication autoresolution: {ex.Message}");
                        // perform next processing
                    }

                    try
                    {
                        ProcessCommunicationForCommunicationStabilityAutoresolution(itemsToProcess);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing communication stability autoresolution: {ex.Message}");
                        // perform next processing
                    }

                    try
                    {
                        ProcessCommunicationForMissingCommunicationsAutoresolution(itemsToProcess);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing missing communications autoresolution: {ex.Message}");
                        // perform next processing
                    }

                    try
                    {
                        ProcessCommunicationForConsecutiveKOs(itemsToProcess, deviceAlarmSettings);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing consecutive KO communications for alarms: {ex.Message}");
                        // perform next processing
                    }

                    // All marked communications are unmarked and moved to the history
                    _repoAlarms.RemoveAndLogCommunications(marker);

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

        public async Task CommunicationAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(CommunicationAlarmsCleanupAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    var itemsCount = _repoAlarms.CleanupCommunicationForAlarmProcessingHistory(thresholdDays, maxItemsPerIteration);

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

        private void CleanupCommunicationMarkedItems()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoAlarms.UnmarkCommunicationForAlarmProcessingCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed communication alarm markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removal of communication alarm markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        private void CreateOrUpdateCommunicationAlarm(DateTime processingDate, MissingCommunicationsDevice missingCommunications, InternalBaseAlarmFurtherInfoV1 furtherInfo, int alarmValue, MdmAlarmSeverity alarmSeverity, Dictionary<string, uint> thresholdDaysByIdn, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, int alarmCounter, DateTime counterTimestamp)
        {
            try
            {
                var alarmInProgress = _repoAlarms.LoadAlarmInProgress(missingCommunications.DeviceId, alarmValue, MdmAlarmType.NotDefined);

                if (alarmInProgress != null && alarmInProgress.ManualResolutionDate == null)
                {
                    // Update the alarm occurence
                    if (alarmInProgress.ReportingAlarmId == null)
                        throw new Exception($"No reference found to reporting alarm for communication on device ID: {missingCommunications.DeviceId}");

                    _repoAlarms.UpdateLastOccurrenceIfNewer(alarmInProgress.Id, alarmInProgress.ReportingAlarmId, processingDate, furtherInfo, (uint)alarmCounter);
                }
                else
                {
                    bool recentManualResolution = false;
                    var companyId = missingCommunications.CompanyId;
                    if (alarmInProgress != null && alarmInProgress.ManualResolutionDate.HasValue)
                    {
                        // In case of recent manual resolution do not create another alarm yet
                        recentManualResolution = _repoAlarms.IsManualResolutionRecent(companyId, thresholdDaysByIdn, alarmInProgress.ManualResolutionDate.Value);
                    }

                    if (!recentManualResolution)
                    {
                        // Add a new alarm
                        var currentConfig = deviceAlarmSettings.SerializeAsJson(UnitOfWork.Context);
                        var alarmData = new InternalDataForAlarmProcessingBaseInfoV1()
                        {
                            CompanyId = companyId,
                            WarehouseDeviceId = missingCommunications.DeviceId,
                            AlarmValue = alarmValue,
                            Timestamp = processingDate
                        };

                        // If it exists, delete the old manual resolved alarm before creating a new one
                        var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                        {
                            Category = MdmAlarmCategory.Communications,
                            AlarmSource = MdmAlarmSource.Device,
                            AlarmType = MdmAlarmType.NotDefined,
                            Severity = alarmSeverity,
                            CurrentConfig = currentConfig
                        };
                        _ = _repoAlarms.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo, alarmInProgress?.Id, alarmCounter, counterTimestamp);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error creating/updating a communication alarm: {ex.Message}");
                throw ex;
            }
        }

        private void SolveAlarmByCommunication(AlarmInProgressReferenceV1 processingAlarm, DateTime? timestamp = null)
        {
            try
            {
                if (!processingAlarm.ReportingAlarmId.IsNullOrEmpty())
                {
                    var idn = _repoAlarms.GetInternalCompanyIdFromProcessingAlarmId(processingAlarm.Id, UnitOfWork.Encryptor);

                    if (!_autosolveByCommunicationMessageByIdn.ContainsKey(idn))
                    {
                        var notesStringResource = nameof(Messages.AlarmStatusNoteAutoresolvedForDeviceCommunication);
                        var autosolveMessage = TryGetLocalizedMessage(idn, notesStringResource);
                        _autosolveByCommunicationMessageByIdn.Add(idn, autosolveMessage);
                    }
                    var notes = _autosolveByCommunicationMessageByIdn[idn];

                    if (!timestamp.HasValue)
                        timestamp = DateTime.Now;

                    _repoAlarms.SolveAlarmAndDeleteProcessing(processingAlarm.ReportingAlarmId, timestamp.Value, notes, processingAlarm.Id);
                }
                else
                {
                    _repoAlarms.DeleteProcessingAlarm(processingAlarm.Id);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on alarm autoresolution by communication");
                throw;
            }
        }

        private IEnumerable<InternalCommunicationForAlarmProcessingV1> GetLastForEachDevice(IEnumerable<InternalCommunicationForAlarmProcessingV1> communications)
        {
            var filteredCommunications = communications.GroupBy(comm => comm.DeviceId, (deviceId, group) => group.OrderByDescending(item => item.CommunicationDate).First());

            return filteredCommunications;
        }

        private IEnumerable<string> GetDevices(IEnumerable<InternalCommunicationForAlarmProcessingV1> communications, MdmServiceKind service)
        {
            var deviceIds = communications.Where(comm => comm.ServiceKind == service).DistinctBy(item => item.DeviceId).Select(x => x.DeviceId);

            return deviceIds;
        }
    }
}
