using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm
{
    public partial class AlarmV1DbRepository
    {
        public int CleanupDeviceEventForAlarmProcessingHistory(uint thresholdDays, int maxItems)
        {
            int affectedRows = 0;
            try
            {
                affectedRows = M_IEVEAHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return affectedRows;
        }

        public void UnmarkDeviceEventsForAlarmProcessingCleanup(long marker)
        {
            try
            {
                M_IEVEADB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<InternalDeviceEventForAlarmProcessingV1> MarkDeviceEventsItems(long marker, int maxItems)
        {
            try
            {
                List<M_IEVEA_EXT> mieveas = null;

                var markedItemsCount = M_IEVEADB.MarkItems(marker, maxItems, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mieveas = M_IEVEADB.GetMarkedItemsForProcessing(marker, UnitOfWork);
                }

                List<InternalDeviceEventForAlarmProcessingV1> itemsToBeProcessed = new();

                if (mieveas != null)
                {
                    foreach (var item in mieveas)
                    {
                        itemsToBeProcessed.Add(DeviceEventV1MappingHelper.MapForAlarmProcessing(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalDeviceEventForAlarmProcessingV1> markedData = new()
                {
                    NumericMarker = marker,
                    MarkedCount = markedItemsCount,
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

        public void RemoveAndLogDeviceEvents(long marker)
        {
            try
            {
                M_IEVEADB.RemoveAndLog(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

    }
}
