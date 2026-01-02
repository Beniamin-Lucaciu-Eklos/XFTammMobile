using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TAMM.TranslationTier;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms
{
    public partial class AlarmV1Service
    {
        public async Task DeviceDataAlarmsProcessAsync(int maxItemsPerIteration, int maxIterations, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(DeviceDataAlarmsProcessAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                CleanupDeviceDataMarkedItems();

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    var deviceDataToProcess = _repoAlarms.MarkDeviceDataItems(marker, maxItems);

                    if (deviceDataToProcess == null || deviceDataToProcess.Items.IsNullOrEmpty())
                        return Task.FromResult(0);

                    try
                    {
                        var enabledIdnByService = deviceAlarmSettings.GetClockMisalignmentEnabledIdnByService();
                        ProcessDeviceDataForClockMisalignment(deviceDataToProcess, enabledIdnByService, deviceAlarmSettings);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Error processing clock misalignment alarms: {ex.Message}");
                        // continue and remove/log the marked data
                    }

                    // All marked device data is unmarked and moved to the history
                    _repoAlarms.RemoveAndLogDeviceData(marker);

                    return Task.FromResult(deviceDataToProcess.MarkedCount);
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

        private void ProcessDeviceDataForClockMisalignment(MarkedData<InternalDeviceDataForAlarmProcessingV1> deviceDataToProcess, Dictionary<MdmServiceKind, List<string>> enabledIdnByService, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            try
            {
                if (deviceDataToProcess == null || deviceDataToProcess.Items.IsNullOrEmpty())
                    return;

                if (enabledIdnByService.IsNullOrEmpty())
                    return;

                var detectedAlarmItemIds = new List<long>();
                var solvingAlarmItemIds = new List<long>();

                var clockItems = deviceDataToProcess.Items.Where(item => item.DataCode == MdmDeviceDataCode.ClockMisalignment);

                CheckAndCollectClockMisalignment(clockItems, detectedAlarmItemIds, solvingAlarmItemIds, enabledIdnByService, deviceAlarmSettings);

                // create or update alarms with items having misalignment above the threshold
                var clockMisalignmentExistingAlarms = _repoAlarms.GetClockMisalignmentProcessingAlarms(detectedAlarmItemIds);

                // get the alarms that are not manually resolved
                var activeAlarms = clockMisalignmentExistingAlarms.Where(
                    procAlarm => {
                        if (!procAlarm.StartDate.HasValue)
                            return false;

                        if (procAlarm.ManualResolutionDate.HasValue)
                            return false;

                        return true;
                    });

                // do not update the alarms whose start date is after the device data acquisition date
                var alarmsToUpdate = activeAlarms.Where(
                    procAlarm => {
                        var deviceDataIds = detectedAlarmItemIds.Where(
                            dataItemId => dataItemId == procAlarm.DeviceDataId);
                        if (deviceDataIds.IsNullOrEmpty())
                            return false; // it should never happen

                        var deviceDataId = deviceDataIds.First();
                        var deviceData = clockItems.Where(dataItem => dataItem.Id == deviceDataId).FirstOrDefault();

                        if (deviceData == null)
                            return false;
                        if (deviceData.AcquisitionDate <= procAlarm.StartDate) 
                            return false;

                        return true;
                    });
                UpdateClockMisalignmentAlarms(alarmsToUpdate, clockItems);

                var clockMisalignmentCreatingAlarmsItems = clockItems.Where(
                    deviceData => {
                        var isDetectedAlarm = detectedAlarmItemIds.Any(detectedDataId => detectedDataId == deviceData.Id);
                        var activeAlarmExists = activeAlarms.Any(activeAlarm => activeAlarm.DeviceDataId == deviceData.Id);

                        return isDetectedAlarm && !activeAlarmExists;
                        });
                var previousResolvedAlarmsToDelete = clockMisalignmentExistingAlarms.Where(
                    item => item.ManualResolutionDate.HasValue);

                CreateClockMisalignmentAlarms(clockMisalignmentCreatingAlarmsItems, previousResolvedAlarmsToDelete, deviceAlarmSettings);

                // solve the existing alarms with items having misalignement below the threshold
                var clockMisalignmentSolvingAlarms = _repoAlarms.GetClockMisalignmentProcessingAlarms(solvingAlarmItemIds);

                SolveClockMisalignmentAlarms(clockMisalignmentSolvingAlarms);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void SolveClockMisalignmentAlarms(IEnumerable<AlarmInProgressV1> clockMisalignmentProcessingAlarms)
        {
            foreach (var processingAlarm in clockMisalignmentProcessingAlarms)
            {
                try
                {
                    SolveAlarmByClockAlignment(processingAlarm);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError($"Error on clock misalignment autoresolution on processing alarm Id {processingAlarm.Id}: {ex.Message}");

                    UnitOfWork.ThrowIfNotConnected();
                }
            }
        }

        private void UpdateClockMisalignmentAlarms(IEnumerable<AlarmInProgressWithDeviceDataId> clockMisalignmentUpdatingAlarms, IEnumerable<InternalDeviceDataForAlarmProcessingV1> deviceDataItems)
        {
            foreach (var processingAlarm in clockMisalignmentUpdatingAlarms)
            {
                try
                {
                    if (processingAlarm == null)
                        continue; // it should not happen

                    var deviceData = deviceDataItems.Where(
                        item => item.Id == processingAlarm.DeviceDataId).FirstOrDefault();
                    if (deviceData == null)
                    {
                        throw new Exception($"Missing device data while processing alarm for clock misalignment. Device Data Id: {processingAlarm?.DeviceDataId}");
                    }

                    if (processingAlarm.ReportingAlarmId == null)
                    {
                        throw new Exception($"No reference found to reporting alarm for clock misalignment on device ID: {deviceData?.DeviceId}");
                    }

                    var furtherInfo = BuildClockMisalignmentFurtherInfo(deviceData);
                    if (furtherInfo == null) {
                        UnitOfWork.Logger.WriteWarning($"Cannot build clock misalignment alarm further info on DeviceDataId: {deviceData.Id} DeviceId: {deviceData.DeviceId}");
                        continue;
                    }
                    
                    _repoAlarms.UpdateLastOccurrenceIfNewer(processingAlarm.Id, processingAlarm.ReportingAlarmId, deviceData.AcquisitionDate, furtherInfo);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError($"Error on clock misalignment alarm update on processing alarm Id {processingAlarm.Id}: {ex.Message}");

                    UnitOfWork.ThrowIfNotConnected();
                }
            }
        }

        private void CreateClockMisalignmentAlarms(IEnumerable<InternalDeviceDataForAlarmProcessingV1> clockMisalignmentCreatingAlarmsItems, IEnumerable<AlarmInProgressWithDeviceDataId> previousResolvedAlarmsToDelete, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            if (clockMisalignmentCreatingAlarmsItems.IsNullOrEmpty())
                return;

            var currentConfig = deviceAlarmSettings.SerializeAsJson(UnitOfWork.Context);

            foreach (var deviceData in clockMisalignmentCreatingAlarmsItems)
            {
                try
                {
                    if (deviceData == null)
                        continue; // it should not happen

                    // A previous manually resolved processing alarm may exist. In that case remove it before creating a new one
                    var previousResolvedAlarmToDelete = previousResolvedAlarmsToDelete.Where(
                        processingAlarm => processingAlarm.DeviceDataId == deviceData.Id).FirstOrDefault();

                    var furtherInfo = BuildClockMisalignmentFurtherInfo(deviceData);
                    if (furtherInfo == null)
                    {
                        UnitOfWork.Logger.WriteWarning($"Cannot build further info for clock misalignment alarm on DeviceDataId: {deviceData.Id} DeviceId: {deviceData.DeviceId}");
                        continue;
                    }

                    var companyId = _repoAlarms.GetCompanyIdFromDeviceId(deviceData.DeviceId);
                    var alarmSeverity = deviceAlarmSettings.GetClockMisalignmentSeverity(companyId, deviceData.ServiceKind);

                    // Add a new alarm
                    var alarmData = new InternalDataForAlarmProcessingBaseInfoV1()
                    {
                        CompanyId = companyId,
                        WarehouseDeviceId = deviceData.DeviceId,
                        AlarmValue = MdmAlarmValue.ClockMisalignment,
                        Timestamp = deviceData.AcquisitionDate
                    };

                    //TODO[ALLARMI] for WATER and GAS services use the correct alarm type depending on communication technology
                    var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                    {
                        Category = MdmAlarmCategory.Clock,
                        AlarmSource = MdmAlarmSource.Device,
                        AlarmType = MdmAlarmType.NotDefined,
                        Severity = alarmSeverity,
                        CurrentConfig = currentConfig
                    };
                    // If it exists, delete the old manual resolved alarm before creating a new one
                    _ = _repoAlarms.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo, previousResolvedAlarmToDelete?.Id);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError($"Error on clock misalignment alarm creation on DeviceDataId: {deviceData?.Id}: {ex.Message}");

                    UnitOfWork.ThrowIfNotConnected();
                }
            }
        }

        private InternalClockMisalignmentAlarmFurtherInfoV1 BuildClockMisalignmentFurtherInfo(InternalDeviceDataForAlarmProcessingV1 deviceData)
        {
            int? misalignmentSec = deviceData?.RawValue?.TryParseAsInt();
            if (!misalignmentSec.HasValue)
                return null;

            var furtherInfo = new InternalClockMisalignmentAlarmFurtherInfoV1()
            {
                LastClockMisalignmentSec = misalignmentSec.Value
            };

            return furtherInfo;
        }

        private void CheckAndCollectClockMisalignment(IEnumerable<InternalDeviceDataForAlarmProcessingV1> clockItems, List<long> detectedAlarmItems, List<long> solvingAlarmItems, Dictionary<MdmServiceKind, List<string>> enabledIdnByService, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            // process each service at a time
            var itemsByService = clockItems.GroupBy(item => item.ServiceKind);

            foreach (var serviceGroup in itemsByService)
            {
                var serviceKind = serviceGroup.Key;
                if (enabledIdnByService.ContainsKey(serviceKind) && !enabledIdnByService[serviceKind].IsNullOrEmpty())
                {
                    // keep only devices of companies for which clock misalignment is enabled
                    var enabledIdnsForService = enabledIdnByService[serviceKind];
                    var serviceItemToProcess = serviceGroup.Where(item =>
                    {
                        var idn = _repoAlarms.GetInternalCompanyIdFromDeviceId(item.DeviceId);

                        return enabledIdnsForService.Contains(idn);
                    });

                    // keep only the last clock misalignment data for each device
                    var serviceItemsToProcessByDevice = serviceItemToProcess.GroupBy(item => item.DeviceId);
                    foreach (var deviceServiceItems in serviceItemsToProcessByDevice)
                    {
                        var lastDeviceMisalignment = deviceServiceItems.OrderByDescending(item => item.AcquisitionDate).FirstOrDefault();

                        if (lastDeviceMisalignment == null || lastDeviceMisalignment.RawValue.IsNullOrEmpty())
                            continue; // it should never happen

                        try
                        {
                            var isMisalignmentDetected = IsClockMisalignmentDetected(lastDeviceMisalignment, deviceAlarmSettings);

                            if (isMisalignmentDetected == null)
                                continue;
                            else if (isMisalignmentDetected.Value)
                                detectedAlarmItems.Add(lastDeviceMisalignment.Id);
                            else solvingAlarmItems.Add(lastDeviceMisalignment.Id);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, $"Error checking clock misalignment alarm for deviceId {lastDeviceMisalignment.DeviceId}: {ex.Message}");
                            // check next item
                        }
                    }
                }
            }
        }

        private bool? IsClockMisalignmentDetected(InternalDeviceDataForAlarmProcessingV1 lastDeviceMisalignment, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            bool alarmDetected;
            try
            {
                var companyId = _repoAlarms.GetCompanyIdFromDeviceId(lastDeviceMisalignment.DeviceId);

                int? misalignmentSec = lastDeviceMisalignment.RawValue.TryParseAsInt();
                if (!misalignmentSec.HasValue)
                    return null;

                //TODO[ALLARMI] use the correct threshold for WATER and GAS services depending on communication technology
                var thresholdSec = deviceAlarmSettings.GetClockMisalignmentThreshold(companyId, lastDeviceMisalignment.ServiceKind);
                if (!thresholdSec.HasValue || thresholdSec.Value < 1)
                    return null;

                if (Math.Abs(misalignmentSec.Value) >= thresholdSec.Value)
                    alarmDetected = true;
                else
                    alarmDetected = false;

                return alarmDetected;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task DeviceDataAlarmsCleanupAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(DeviceDataAlarmsCleanupAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    var itemsCount = _repoAlarms.CleanupDeviceDataForAlarmProcessingHistory(thresholdDays, maxItemsPerIteration);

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

        private void CleanupDeviceDataMarkedItems()
        {
            long cleanupMarker = GetCleanupNumericProcessingMarker();
            try
            {
                _repoAlarms.UnmarkDeviceDataForAlarmProcessingCleanup(cleanupMarker);
                UnitOfWork.Logger.WriteDebug($"Removed device data alarm markers older than \"{cleanupMarker}\"");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed removal of device data alarm markers older than \"{cleanupMarker}\": {ex.Message} ");
                throw;
            }
        }

        private void SolveAlarmByClockAlignment(AlarmInProgressReferenceV1 processingAlarm, DateTime? timestamp = null)
        {
            try
            {
                if (!processingAlarm.ReportingAlarmId.IsNullOrEmpty())
                {
                    var idn = _repoAlarms.GetInternalCompanyIdFromProcessingAlarmId(processingAlarm.Id, UnitOfWork.Encryptor);
                    if (!_autosolveByAlignedClockMessageByIdn.ContainsKey(idn))
                    {
                        var notesStringResource = nameof(Messages.AlarmStatusNoteAutoresolvedForClockAlignment);
                        var autosolveMessage = TryGetLocalizedMessage(idn, notesStringResource);
                        _autosolveByAlignedClockMessageByIdn.Add(idn, autosolveMessage);
                    }
                    var notes = _autosolveByAlignedClockMessageByIdn[idn];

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
                UnitOfWork.Logger.WriteError(ex, "Error on alarm autoresolution by clock alignment");
                throw;
            }
        }
    }
}
