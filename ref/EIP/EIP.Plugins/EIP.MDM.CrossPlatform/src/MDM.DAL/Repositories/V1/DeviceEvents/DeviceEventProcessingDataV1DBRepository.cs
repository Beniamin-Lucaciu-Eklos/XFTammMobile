using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public class DeviceEventProcessingDataV1DBRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceEventProcessingDataV1Repository
    {
        public int ChangeStatus(long marker, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus)
        {
            try
            {
                return M_IEVEPDB.ChangeStatus(marker, currentStatus, newStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteProcessedAndLog(long marker, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus)
        {
            try
            {
                return M_IEVEPDB.DeleteAndLog(marker, currentStatus, newStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalDeviceEventProcessingDataV1 Create(InternalDeviceEventProcessingDataV1 item)
        {
            var orm = DeviceEventProcessingDataV1MappingHelper.MapToM_IEVEP(item, UnitOfWork);
            M_IEVEPDB.Insert(orm, UnitOfWork);
            return item;
        }

        public List<InternalDeviceEventProcessingDataV1> CreateForDataSet(List<InternalDeviceEventProcessingDataV1> items)
        {
            List<InternalDeviceEventProcessingDataV1> outcome = null;
            if (items == null || items.Count == 0) 
            { 
                return items; 
            }

            try
            {
                List<M_IEVEP> eveItems = new List<M_IEVEP>();
                items.ForEach(ele =>
                {
                    var eve = DeviceEventProcessingDataV1MappingHelper.MapToM_IEVEP(ele, UnitOfWork);
                    eveItems.Add(eve);
                });
                M_IEVEPDB.BulkInsert(eveItems, UnitOfWork);
                outcome = items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return outcome;
        }

        public void InsertIntoReportingTable(long marker)
        {
            try
            {
                M_IEVEPDB.InsertIntoReportingTable(marker, null, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkItems(long marker, int maxItems, MdmDeviceEventProcessingStatus status)
        {
            try
            {
                return M_IEVEPDB.MarkItems(marker, maxItems, status, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<InternalDeviceEventToIncludeInAlarmProcessingV1> MarkItemsForAlarmProcessing(long marker, int maxItems, MdmDeviceEventProcessingStatus status)
        {
            try
            {
                List<M_IEVEP_ALM> mievepalms = null;

                var markedItemsCount = M_IEVEPDB.MarkItems(marker, maxItems, status, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mievepalms = M_IEVEPDB.GetMarkedItemsForAlarmProcessing(marker, UnitOfWork);
                }

                List<InternalDeviceEventToIncludeInAlarmProcessingV1> itemsToBeProcessed = new();

                if (mievepalms != null)
                {
                    foreach (var item in mievepalms)
                    {
                        itemsToBeProcessed.Add(DeviceEventV1MappingHelper.MapForAlarmProcessing(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalDeviceEventToIncludeInAlarmProcessingV1> markedData = new()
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

        public void UnmarkForCleanup(long marker)
        {
            try
            {
                M_IEVEPDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void Unmark(long marker)
        {
            try
            {
                M_IEVEPDB.Unmark(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ImportEventsForAlarmProcessing(long marker, IEnumerable<InternalDeviceEventToIncludeInAlarmProcessingV1> eventsToImport)
        {
            try
            {
                if (eventsToImport.IsNullOrEmpty())
                    return 0;

                var eventIds = eventsToImport.Select(item => item.Id);
                int affectedItems = M_IEVEPDB.InsertIntoProcessingAlarmTable(marker, null, eventIds, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int HistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_IEVEPHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}