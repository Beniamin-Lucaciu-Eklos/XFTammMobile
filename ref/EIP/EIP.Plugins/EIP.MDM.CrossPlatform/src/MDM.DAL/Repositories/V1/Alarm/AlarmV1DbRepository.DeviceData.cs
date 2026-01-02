using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm
{
    public partial class AlarmV1DbRepository
    {

        public int CleanupDeviceDataForAlarmProcessingHistory(uint thresholdDays, int maxItems)
        {
            int result = 0;
            try
            {
                result = M_IDEDAHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return result;
        }

        public void UnmarkDeviceDataForAlarmProcessingCleanup(long marker)
        {
            try
            {
                M_IDEDADB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<InternalDeviceDataForAlarmProcessingV1> MarkDeviceDataItems(long marker, int maxItems)
        {
            try
            {
                List<M_IDEDA_KS> midedas = null;

                var markedItemsCount = M_IDEDADB.MarkItems(marker, maxItems, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    midedas = M_IDEDADB.GetMarkedItemsForProcessing(marker, UnitOfWork);
                }

                List<InternalDeviceDataForAlarmProcessingV1> itemsToBeProcessed = new();

                if (midedas != null)
                {
                    itemsToBeProcessed = midedas.Select(item => DeviceDataV1MappingHelper.MapForAlarmProcessing(item, UnitOfWork.Context)).Where(mapped => mapped != null).ToList();
                }

                MarkedData<InternalDeviceDataForAlarmProcessingV1> markedData = new()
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

        public void RemoveAndLogDeviceData(long marker)
        {
            try
            {
                M_IDEDADB.RemoveAndLog(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<AlarmInProgressWithDeviceDataId> GetClockMisalignmentProcessingAlarms(IEnumerable<long> clockMisalignmentItemIds)
        {
            try
            {
                if (clockMisalignmentItemIds.IsNullOrEmpty())
                    return new List<AlarmInProgressWithDeviceDataId>();

                var clockMisalignmentProcessingAlarms = M_IDEDADB.GetClockMisalignmentProcessingAlarms(clockMisalignmentItemIds, UnitOfWork);

                var result = clockMisalignmentProcessingAlarms.Select(item => AlarmV1DbMappingHelper.MapAlarmInProgressV1(item, UnitOfWork.Context));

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
