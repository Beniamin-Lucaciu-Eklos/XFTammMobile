using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm
{
    public partial class AlarmV1DbRepository
    {
        public int CleanupReadingsForAlarmProcessingHistory(uint thresholdDays, int maxItems)
        {
            int result = 0;
            try
            {
                result = M_IREAAHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return result;
        }

        public void UnmarkReadingForAlarmProcessingCleanup(long marker)
        {
            try
            {
                M_IREAADB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<InternalReadingForAlarmProcessingV1> MarkReadingItems(long marker, int maxItems)
        {
            try
            {
                List<M_IREAA_AlarmInfo> mireaas = null;

                var markedItemsCount = M_IREAADB.MarkItems(marker, maxItems, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mireaas = M_IREAADB.GetMarkedItemsForProcessing(marker, UnitOfWork);
                }
                List<InternalReadingForAlarmProcessingV1> itemsToBeProcessed = new();

                if (mireaas != null)
                {
                    foreach (var item in mireaas)
                    {
                        var readingForAlarm = ReadingV1MappingHelper.MapForAlarmProcessing(item, UnitOfWork.Context);
                        if (readingForAlarm != null)
                            itemsToBeProcessed.Add(readingForAlarm);
                    }
                }

                MarkedData<InternalReadingForAlarmProcessingV1> markedData = new()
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

        public void RemoveAndLogReadings(long marker)
        {
            try
            {
                M_IREAADB.RemoveAndLog(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public uint CountLastImportedReadings(string deviceId, MdmReadingMeasureType measureType, MdmReadingValidity validity, int nReadingsToCheck, DateTime toDate)
        {
            try
            {
                var mseKey = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                var result = M_IREAPHDB.CountLastImportedReadings(mseKey, measureType, validity, nReadingsToCheck, toDate, UnitOfWork);

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<AlarmInProgressV1> GetDaysWithoutConsumptionProcessingAlarms(string idn, List<string> deviceIds, MdmAlarmType alarmType)
        {
            try
            {
                var kseList = deviceIds.Select(item => TrnModelKey.FromId<MSEKEY>(item, UnitOfWork.Encryptor).KSE);
                var alarms = M_ALMPDB.GetProcessingAlarms(idn, kseList, alarmType, MdmAlarmValue.DaysWithoutConsumption, UnitOfWork);

                var result = alarms.Select(item => AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context)).ToList();

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalImportedReadingForAlarmV1> GetImportedReadingsFromDate(string deviceId, MdmReadingMeasureType measureType, DateTime startDate, bool includeStartDate, uint maxSearchDepth)
        {
            try
            {
                var mseKey = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                var readings = M_IREAPHDB.GetImportedReadingsFromDate(mseKey, measureType, startDate, includeStartDate, maxSearchDepth, UnitOfWork);

                var result = readings.Select(item => AlarmV1DbMappingHelper.MapImportedReadingV1(item, UnitOfWork.Context)).ToList();

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalImportedReadingForAlarmV1> GetLastImportedReadings(string deviceId, MdmReadingMeasureType measureType, uint nReadingsToCheck, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var mseKey = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                var readings = M_IREAPHDB.GetLastImportedReadings(mseKey, measureType, nReadingsToCheck, fromDate, toDate, UnitOfWork);

                var result = readings.Select(item => AlarmV1DbMappingHelper.MapImportedReadingV1(item, UnitOfWork.Context)).ToList();

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
