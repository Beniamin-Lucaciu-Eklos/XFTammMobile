using System;
using System.Collections.Generic;
using System.Linq;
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
        private void ProcessCommunicationForConsecutiveKOs(MarkedData<InternalCommunicationForAlarmProcessingV1> itemsToProcess, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            if (itemsToProcess?.Items == null || itemsToProcess.Items.IsNullOrEmpty())
                return;

            // perform full processing on communications of enabled services
            ProcessConsecutiveKOForEnabledServices(itemsToProcess, deviceAlarmSettings);

            // perform a processing limited to autoresolution on the disabled services
            // NOTE: to turn off also this kind of processing the virtual service task can be disabled
            ProcessConsecutiveKOForDisabledServices(itemsToProcess, deviceAlarmSettings);
        }

        private void ProcessConsecutiveKOForDisabledServices(MarkedData<InternalCommunicationForAlarmProcessingV1> itemsToProcess, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            var enabledServices = deviceAlarmSettings.GetFailedCommunicationsEnabledServices();
            var disabledServices = deviceAlarmSettings.GetAllAlarmManagedServices().Where(x => !enabledServices.Contains(x));

            // Use success communications to autosolve Consecutive KOs alarms
            foreach (var service in disabledServices)
            {
                var successServiceComms = itemsToProcess.Items.Where(comm => comm.ServiceKind == service && comm.CommunicationResult == MdmDeviceCommunicationResult.Success);

                // Keep the last success communication for each device
                var lastDeviceSuccessComms = GetLastForEachDevice(successServiceComms);

                var consecutiveKOsProcessingAlarms = _repoAlarms.GetConsecutiveFailedCommunicationsSolvingProcessingAlarms(lastDeviceSuccessComms);

                foreach (var processingAlarm in consecutiveKOsProcessingAlarms)
                {
                    try
                    {
                        var deviceId = _repoAlarms.GetDeviceIdFromProcessingAlarmId(processingAlarm.Id);
                        var deviceComm = lastDeviceSuccessComms.Where(x => x.DeviceId == deviceId).FirstOrDefault();
                        if (deviceComm != null)
                        {
                            SolveAlarmByCommunication(processingAlarm, deviceComm.CommunicationDate);
                        }
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError($"Error on consecutive KOs autoresolution on processing alarm Id {processingAlarm.Id}: {ex.Message}");

                        UnitOfWork.ThrowIfNotConnected();

                        // process next item
                    }
                }
            }
        }

        private void ProcessConsecutiveKOForEnabledServices(MarkedData<InternalCommunicationForAlarmProcessingV1> itemsToProcess, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            var enabledServices = deviceAlarmSettings.GetFailedCommunicationsEnabledServices();

            foreach (var service in enabledServices)
            {
                var serviceComms = itemsToProcess.Items.Where(comm => comm.ServiceKind == service);
                var groupedServiceCommsByCompanyId = serviceComms.GroupBy(comm => _repoAlarms.GetCompanyIdFromDeviceId(comm.DeviceId));

                foreach (var companyServiceComms in groupedServiceCommsByCompanyId)
                {
                    var companyId = companyServiceComms.Key;
                    var commThreshold = deviceAlarmSettings.GetFailedCommunicationThreshold(companyId, service);
                    var alarmSeverity = deviceAlarmSettings.GetFailedCommunicationSeverity(companyId, service);

                    var deviceIds = GetDevices(companyServiceComms, service);

                    foreach (string deviceId in deviceIds)
                    {
                        try
                        {
                            var deviceComms = companyServiceComms.Where(item => item.DeviceId == deviceId);
                            ProcessDeviceConsecutiveKOs(companyId, deviceId, deviceComms, commThreshold, alarmSeverity, deviceAlarmSettings);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex, $"Error processing alarm from communications of device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message}");
                            UnitOfWork.ThrowIfNotConnected();
                            // process communications of next device
                        }
                    }
                }
            }
        }

        private void ProcessDeviceConsecutiveKOs(string companyId, string deviceId, IEnumerable<InternalCommunicationForAlarmProcessingV1> deviceComms, uint commThreshold, MdmAlarmSeverity alarmSeverity, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            try
            {
                if (deviceComms.IsNullOrEmpty())
                    return;

                var lastProcessingAlarmTiming = _repoAlarms.LoadAlarmTimingInfo(deviceId, MdmAlarmValue.FailedDeviceCommunications, MdmAlarmType.NotDefined);

                // process only communications after last alarm occurrence update and after manual resolution, if present
                var filteredOrderedComms = GetOrderedCommunicationsAfterAlarmTiming(deviceComms, lastProcessingAlarmTiming);
                if (filteredOrderedComms.IsNullOrEmpty())
                    return;

                // process only communications after the last update of the alarm counter
                DateTime? lastAlarmCounterUpdate = lastProcessingAlarmTiming?.CounterDate;
                if (lastAlarmCounterUpdate.HasValue)
                {
                    filteredOrderedComms = GetOrderedCommunicationsAfterDate(filteredOrderedComms, lastAlarmCounterUpdate.Value);
                    if (filteredOrderedComms.IsNullOrEmpty())
                        return;
                }

                // In case there are some communication failures to process, keep only the ones after the device installation date
                // NOTE: in case of all success comms, there is no need to retrieve the installation date. In that case, if the device
                //       is not installed, the success sequence will have no effect (no alarm to be solved). 
                var nonSuccessComms = filteredOrderedComms.Where(x => x.CommunicationResult != MdmDeviceCommunicationResult.Success);
                if (!nonSuccessComms.IsNullOrEmpty())
                {
                    var installationDate = _repoAlarms.LoadInstallationDate(deviceId, nonSuccessComms.Last().CommunicationDate);
                    // if the installation date cannot be found, then discard the communication sequence of this device
                    if (!installationDate.HasValue)
                        return;

                    // NOTE: installation date does not include HHmmss, then add 1 day to go to the begin of next day
                    //       Otherwise communications sent before the actual installation but in the same day would be considered.
                    filteredOrderedComms = RemoveFailedCommunicationsUntilDate(filteredOrderedComms, installationDate.Value.AddDays(1));
                    if (filteredOrderedComms.IsNullOrEmpty())
                        return;
                }

                // manage sequences of consecutive success/failures
                bool isFirstSequence = true;
                var currentSequence = new List<InternalCommunicationForAlarmProcessingV1>();
                foreach (var deviceComm in filteredOrderedComms)
                {
                    var currentSequenceResult = currentSequence.FirstOrDefault()?.CommunicationResult;

                    if (currentSequenceResult == deviceComm.CommunicationResult)
                    {
                        // continuing the current sequence
                        currentSequence.Add(deviceComm);
                    }
                    else
                    {
                        // starting a new sequence
                        if (currentSequenceResult.HasValue)
                        {
                            var commSequenceInfo = new InternalCommunicationSequenceInfoV1()
                            {
                                DeviceId = deviceId,
                                CompanyId = companyId,
                                IsFirstSequence = isFirstSequence,
                                CurrentSequence = currentSequence,
                                CurrentSequenceResult = currentSequenceResult.Value,
                                LastProcessingAlarmTiming = lastProcessingAlarmTiming
                            };
                            lastProcessingAlarmTiming = ManageEndOfCommunicationSequence(commSequenceInfo, alarmSeverity, commThreshold, deviceAlarmSettings);

                            isFirstSequence = false;

                        } // else the first sequence is starting then just add the current item

                        currentSequence.Clear();
                        currentSequence.Add(deviceComm);
                    }
                }

                if (!currentSequence.IsNullOrEmpty())
                {
                    var currentSequenceResult = currentSequence.First().CommunicationResult;
                    var commSequenceInfo = new InternalCommunicationSequenceInfoV1()
                    {
                        DeviceId = deviceId,
                        CompanyId = companyId,
                        IsFirstSequence = isFirstSequence,
                        CurrentSequence = currentSequence,
                        CurrentSequenceResult = currentSequenceResult,
                        LastProcessingAlarmTiming = lastProcessingAlarmTiming
                    };
                    lastProcessingAlarmTiming = ManageEndOfCommunicationSequence(commSequenceInfo, alarmSeverity, commThreshold, deviceAlarmSettings);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while processing device communications for consecutive KO alarms: {ex.Message}");
                throw;
            }
        }

        private AlarmInProgressTimingInfoV1 ManageEndOfCommunicationSequence(InternalCommunicationSequenceInfoV1 commSequenceInfo,
            MdmAlarmSeverity alarmSeverity, uint commThreshold, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            var lastProcessingAlarmTiming = commSequenceInfo.LastProcessingAlarmTiming;

            if (commSequenceInfo.CurrentSequenceResult == MdmDeviceCommunicationResult.Success)
            {
                // sequence of success ended
                // solve the processing alarm if it exists and it is not already manually resolved
                if (lastProcessingAlarmTiming != null && !lastProcessingAlarmTiming.ManualResolution.HasValue)
                {
                    var lastSuccessDate = commSequenceInfo.CurrentSequence.Last().CommunicationDate;
                    SolveAlarmByCommunication(lastProcessingAlarmTiming, lastSuccessDate);

                    lastProcessingAlarmTiming = null;
                }
            }
            else
            {
                // sequence of failures ended
                if (commSequenceInfo.IsFirstSequence)
                {
                    // consider the current alarm counter if it exists
                    int consecutiveKOs = commSequenceInfo.CurrentSequence.Count + (lastProcessingAlarmTiming?.AlarmCounter ?? 0);
                    var occurrenceTimestamp = commSequenceInfo.CurrentSequence.Last().CommunicationDate;

                    if (consecutiveKOs < commThreshold)
                    {
                        if (lastProcessingAlarmTiming != null)
                        {
                            lastProcessingAlarmTiming = UpdateConsecutiveKOsAlarmCounter(lastProcessingAlarmTiming, consecutiveKOs, occurrenceTimestamp);
                        }
                        else 
                        {
                            lastProcessingAlarmTiming = CreateNotActiveConsecutiveKOsAlarmCounter(commSequenceInfo.CompanyId, commSequenceInfo.DeviceId, consecutiveKOs, occurrenceTimestamp, alarmSeverity, deviceAlarmSettings);
                        }
                    }
                    else
                    {
                        // threshold reached
                        lastProcessingAlarmTiming = CreateOrUpdateConsecutiveKOsAlarm(commSequenceInfo.CompanyId, commSequenceInfo.DeviceId, lastProcessingAlarmTiming, consecutiveKOs, occurrenceTimestamp, alarmSeverity, deviceAlarmSettings);
                    }
                }
                else
                {
                    var consecutiveKOs = commSequenceInfo.CurrentSequence.Count;
                    if (consecutiveKOs >= commThreshold)
                    {
                        // sequence of failures following at least a sequence of success: create a new alarm
                        lastProcessingAlarmTiming = CreateConsecutiveKOsAlarm(commSequenceInfo.CompanyId, commSequenceInfo.DeviceId, consecutiveKOs, commSequenceInfo.CurrentSequence.Last().CommunicationDate, alarmSeverity, deviceAlarmSettings, lastProcessingAlarmTiming?.Id);
                    }
                    else
                    {
                        var occurrenceTimestamp = commSequenceInfo.CurrentSequence.Last().CommunicationDate;

                        lastProcessingAlarmTiming = CreateNotActiveConsecutiveKOsAlarmCounter(commSequenceInfo.CompanyId, commSequenceInfo.DeviceId, consecutiveKOs, occurrenceTimestamp, alarmSeverity, deviceAlarmSettings);
                    }
                }
            }

            return lastProcessingAlarmTiming;
        }

        private AlarmInProgressTimingInfoV1 UpdateConsecutiveKOsAlarmCounter(AlarmInProgressTimingInfoV1 processingAlarmTiming, int consecutiveKOs, DateTime occurrenceTimestamp)
        {
            try
            {
                _repoAlarms.UpdateProcessingAlarmCounter(processingAlarmTiming.Id, consecutiveKOs, occurrenceTimestamp);

                processingAlarmTiming.CounterDate = occurrenceTimestamp;
                processingAlarmTiming.AlarmCounter = consecutiveKOs;

                return processingAlarmTiming;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while updating the processing alarm counter for consecutive KOs on ID {processingAlarmTiming?.Id}");
                throw;
            }
        }

        private AlarmInProgressTimingInfoV1 CreateNotActiveConsecutiveKOsAlarmCounter(string companyId, string deviceId, int consecutiveKOs, DateTime occurrenceTimestamp, MdmAlarmSeverity alarmSeverity, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            try
            {
                var currentConfig = deviceAlarmSettings.SerializeAsJson(UnitOfWork.Context);

                var deviceAlarmInfo = new DeviceAlarmBaseInfoV1()
                {
                    DeviceId = deviceId,
                    AlarmCategory = MdmAlarmCategory.Communications,
                    AlarmType = MdmAlarmType.NotDefined,
                    AlarmSource = MdmAlarmSource.Device,
                    AlarmSeverity = alarmSeverity,
                    AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                    CurrentConfig = currentConfig,
                    StartDate = occurrenceTimestamp,
                    AlarmCounter = consecutiveKOs,
                    CounterDate = occurrenceTimestamp
                };

                var createdItem = _repoAlarms.CreateProcessingAlarm(deviceAlarmInfo);

                var processingAlarmTiming = new AlarmInProgressTimingInfoV1()
                {
                    Id = createdItem.Id,
                    ReportingAlarmId = null,
                    ManualResolution = null,
                    LastOccurrence = null,
                    AlarmCounter = consecutiveKOs,
                    CounterDate = occurrenceTimestamp
                };

                return processingAlarmTiming;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while creating a not active processing alarm for consecutive KOs");
                throw;
            }
        }

        private AlarmInProgressTimingInfoV1 CreateOrUpdateConsecutiveKOsAlarm(string companyId, string deviceId, AlarmInProgressTimingInfoV1 alarmTimingInfo, int consecutiveKOs, DateTime occurrenceTimestamp, MdmAlarmSeverity alarmSeverity, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            try
            {
                // create or update the alarm
                if (alarmTimingInfo != null && !alarmTimingInfo.ManualResolution.HasValue && !alarmTimingInfo.ReportingAlarmId.IsNullOrEmpty())
                {
                    // update alarm
                    var furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1()
                    {
                        ConsecutiveKOs = (uint)consecutiveKOs
                    };
                    _repoAlarms.UpdateLastOccurrenceIfNewer(alarmTimingInfo.Id, alarmTimingInfo.ReportingAlarmId, occurrenceTimestamp, furtherInfo, furtherInfo.ConsecutiveKOs);

                    alarmTimingInfo.LastOccurrence = occurrenceTimestamp;
                    alarmTimingInfo.CounterDate = occurrenceTimestamp;
                    alarmTimingInfo.AlarmCounter = consecutiveKOs;
                }
                else
                {
                    // create alarm
                    alarmTimingInfo = CreateConsecutiveKOsAlarm(companyId, deviceId, consecutiveKOs, occurrenceTimestamp, alarmSeverity, deviceAlarmSettings, alarmTimingInfo?.Id);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error while creating/updating an alarm for consecutive KOs");
                throw;
            }

            return alarmTimingInfo;
        }

        private IOrderedEnumerable<InternalCommunicationForAlarmProcessingV1> GetOrderedCommunicationsAfterDate(IOrderedEnumerable<InternalCommunicationForAlarmProcessingV1> communications, DateTime referenceDate)
        {
            var result = communications.Where(item => item.CommunicationDate > referenceDate).OrderBy(comm => comm.CommunicationDate);

            return result;
        }

        private IOrderedEnumerable<InternalCommunicationForAlarmProcessingV1> RemoveFailedCommunicationsUntilDate(IOrderedEnumerable<InternalCommunicationForAlarmProcessingV1> communications, DateTime referenceDate)
        {
            var result = communications.Where(item => item.CommunicationResult == MdmDeviceCommunicationResult.Success || item.CommunicationDate > referenceDate).OrderBy(comm => comm.CommunicationDate);

            return result;
        }

        private IOrderedEnumerable<InternalCommunicationForAlarmProcessingV1> GetOrderedCommunicationsAfterAlarmTiming(IEnumerable<InternalCommunicationForAlarmProcessingV1> deviceComms, AlarmInProgressTimingInfoV1 alarmTimingInfo)
        {
            if (deviceComms.IsNullOrEmpty())
                return null;

            IOrderedEnumerable<InternalCommunicationForAlarmProcessingV1> filteredOrderedComms;
            IEnumerable<InternalCommunicationForAlarmProcessingV1> filteredComms = deviceComms;

            if (alarmTimingInfo != null)
            {
                if (alarmTimingInfo.LastOccurrence.HasValue)
                    filteredComms = filteredComms.Where(item => item.CommunicationDate > alarmTimingInfo.LastOccurrence.Value);

                if (alarmTimingInfo.ManualResolution.HasValue)
                    filteredComms = filteredComms.Where(item => item.CommunicationDate > alarmTimingInfo.ManualResolution.Value);
            }

            filteredOrderedComms = filteredComms.OrderBy(comm => comm.CommunicationDate);

            return filteredOrderedComms;
        }

        private AlarmInProgressTimingInfoV1 CreateConsecutiveKOsAlarm(string companyId, string deviceId, int consecutiveKOs, DateTime timestamp, MdmAlarmSeverity alarmSeverity, DeviceAlarmSettingsHelperV1 deviceAlarmSettings, string processingAlarmId)
        {
            try
            {
                var furtherInfo = new InternalConsecutiveKOAlarmFurtherInfoV1()
                {
                    ConsecutiveKOs = (uint)consecutiveKOs
                };

                var currentConfig = deviceAlarmSettings.SerializeAsJson(UnitOfWork.Context);
                var alarmData = new InternalDataForAlarmProcessingBaseInfoV1()
                {
                    CompanyId = companyId,
                    WarehouseDeviceId = deviceId,
                    AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                    Timestamp = timestamp
                };

                // If it exists, delete the old (manual resolved or not active) alarm before creating a new one
                var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                {
                    Category = MdmAlarmCategory.Communications,
                    AlarmSource = MdmAlarmSource.Device,
                    AlarmType = MdmAlarmType.NotDefined,
                    Severity = alarmSeverity, 
                    CurrentConfig = currentConfig
                };
                var alarmTimingInfo = _repoAlarms.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo, processingAlarmId, consecutiveKOs, timestamp);

                return alarmTimingInfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error creating Consecutive KO alarm for device {_repoAlarms.TryGetInternalDeviceIdForLog(deviceId)}: {ex.Message}");
                throw;
            }
        }
    }
}
