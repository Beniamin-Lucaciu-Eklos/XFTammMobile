using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm
{
    public partial class AlarmV1DbRepository
    {
        private const int MAX_COMM_TRESHOLD_DAYS = 60;

        public int CleanupCommunicationForAlarmProcessingHistory(uint thresholdDays, int maxItems)
        {
            int result = 0;
            try
            {
                result = M_ICOMDAHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return result;
        }

        public void UnmarkCommunicationForAlarmProcessingCleanup(long marker)
        {
            try
            {
                M_ICOMDADB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Items are marked and ONLY those referring to a recognized device are returned
        /// </summary>
        /// <param name="marker"></param>
        /// <param name="maxItems"></param>
        /// <returns></returns>
        public MarkedData<InternalCommunicationForAlarmProcessingV1> MarkCommunicationItems(long marker, int maxItems)
        {
            try
            {
                List<M_ICOMDA_KS> micomds = null;

                var markedItemsCount = M_ICOMDADB.MarkItems(marker, maxItems, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    micomds = M_ICOMDADB.GetMarkedItemsForProcessing(marker, UnitOfWork);
                }

                List<InternalCommunicationForAlarmProcessingV1> itemsToBeProcessed = new();

                if (micomds != null)
                {
                    foreach (var item in micomds)
                    {
                        if (IsRecognizedDevice(item))
                        {
                            var communicationForAlarm = DeviceCommunicationSessionStatisticsV1MappingHelper.MapForAlarmProcessing(item, UnitOfWork.Context);
                            if (communicationForAlarm != null)
                                itemsToBeProcessed.Add(communicationForAlarm);
                        }
                    }
                }

                MarkedData<InternalCommunicationForAlarmProcessingV1> markedData = new()
                {
                    NumericMarker = marker,
                    MarkedCount = itemsToBeProcessed.Count,
                    Items = itemsToBeProcessed,
                };

                return markedData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<AlarmInProgressV1> GetNeverCommunicatingSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems)
        {
            try
            {
                var neverCommProcessingAlarms = M_ICOMDADB.GetNeverCommunicatingSolvingProcessingAlarms(communicationItems, UnitOfWork);

                var result = neverCommProcessingAlarms.Select(item => AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context));

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<DailyProcessingAlarmDevice> MarkDailyAlarmItemsForCommunicationStability(MdmServiceKind service, DateTime processingDay, long marker, int maxItems, List<string> enabledIdns, Dictionary<string, uint> daysOfToleranceByIdn)
        {
            try
            {
                var malmdlys = M_ALMDLYDB.MarkForCommunicationStability(processingDay, marker, maxItems, service, enabledIdns, daysOfToleranceByIdn, UnitOfWork);

                IEnumerable<DailyProcessingAlarmDevice> items;
                if (!malmdlys.IsNullOrEmpty())
                {
                    items = malmdlys.Select(item => AlarmV1DbMappingHelper.MapDailyProcessingAlarm(item, service, UnitOfWork.Context));
                }
                else
                {
                    items = new List<DailyProcessingAlarmDevice>();
                }

                MarkedData<DailyProcessingAlarmDevice> markedData = new()
                {
                    NumericMarker = marker,
                    MarkedCount = malmdlys.Count(),
                    Items = items,
                };

                return markedData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<AlarmInProgressV1> GetCommunicationStabilitySolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems)
        {
            try
            {
                var commStabilityProcessingAlarms = M_ICOMDADB.GetCommunicationSolvingProcessingAlarms(communicationItems, MdmAlarmValue.DeviceCommunicationStability, UnitOfWork);

                var result = commStabilityProcessingAlarms.Select(item => AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context));

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<DailyProcessingAlarmDevice> MarkDailyAlarmItemsForMissingCommunications(MdmServiceKind service, DateTime processingDay, long marker, int maxItems, List<string> enabledIdns, Dictionary<string, uint> daysOfToleranceByIdn)
        {
            try
            {
                var malmdlys = M_ALMDLYDB.MarkForMissingCommunications(processingDay, marker, maxItems, service, enabledIdns, daysOfToleranceByIdn, UnitOfWork);

                IEnumerable<DailyProcessingAlarmDevice> items;
                if (!malmdlys.IsNullOrEmpty())
                {
                    items = malmdlys.Select(item => AlarmV1DbMappingHelper.MapDailyProcessingAlarm(item, service, UnitOfWork.Context));
                }
                else
                {
                    items = new List<DailyProcessingAlarmDevice>();
                }

                MarkedData<DailyProcessingAlarmDevice> markedData = new()
                {
                    NumericMarker = marker,
                    MarkedCount = malmdlys.Count(),
                    Items = items,
                };

                return markedData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<AlarmInProgressV1> GetMissingCommunicationsSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems)
        {
            try
            {
                var missingCommProcessingAlarms = M_ICOMDADB.GetCommunicationSolvingProcessingAlarms(communicationItems, MdmAlarmValue.MissingDeviceCommunications, UnitOfWork);

                var result = missingCommProcessingAlarms.Select(item => AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context));

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<ExpectedMissingCommunicationsDevice> GetLastMissingCommunications(DateTime processingDate, List<string> deviceIds, Dictionary<string, uint> thresholdDaysByIdn, bool onlySuccessfulComms)
        {
            try
            {
                var result = new List<ExpectedMissingCommunicationsDevice>();

                if (deviceIds.IsNullOrEmpty() || thresholdDaysByIdn.IsNullOrEmpty())
                    return result;

                foreach (var deviceId in deviceIds)
                {
                    var mseKey = MSEKEY.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);

                    if (!thresholdDaysByIdn.ContainsKey(mseKey.IDN))
                        continue;
                    var thresholdDays = thresholdDaysByIdn[mseKey.IDN];
                    if (thresholdDays > MAX_COMM_TRESHOLD_DAYS)
                        thresholdDays = MAX_COMM_TRESHOLD_DAYS;

                    var countFrom = processingDate.AddDays(-thresholdDays);

                    var alarmValue = onlySuccessfulComms ? MdmAlarmValue.DeviceCommunicationStability : MdmAlarmValue.MissingDeviceCommunications;
                    var lastMissingCount = M_XLYCOMDDB.CountLastMissingComms(countFrom, processingDate, mseKey, MdmAlarmType.NotDefined, alarmValue, onlySuccessfulComms, UnitOfWork);

                    if (lastMissingCount != null)
                    {
                        result.Add(DeviceCommunicationExpectedV1MappingHelper.MapExpectedMissing(lastMissingCount, thresholdDays, UnitOfWork.Context));
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void RemoveAndLogCommunications(long marker)
        {
            try
            {
                M_ICOMDADB.RemoveAndLog(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<AlarmInProgressV1> GetConsecutiveFailedCommunicationsSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems)
        {
            try
            {
                var consecutiveFailedProcessingAlarms = M_ICOMDADB.GetCommunicationSolvingProcessingAlarms(communicationItems, MdmAlarmValue.FailedDeviceCommunications, UnitOfWork);

                var result = consecutiveFailedProcessingAlarms.Select(item => AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context));

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool IsRecognizedDevice(M_ICOMDA item)
        {
            bool res = item.IDN != ORMConstants.IDNForUnmappedItems || item.KSE != ORMConstants.Key6DigitsForUnmappedItems;
            return res;
        }
    }
}
