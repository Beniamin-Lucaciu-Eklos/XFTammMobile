using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public class DeviceEventRawDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceEventRawDataV1Repository
    {
        public InternalDeviceEventRawDataV1 Create(InternalDeviceEventRawDataV1 item)
        {
            var orm = DeviceEventRawDataV1MappingHelper.MapToM_EEVE(item);
            M_EEVEDB.Insert(orm, UnitOfWork);
            return item;
        }

        public InternalTammMobileDeviceEventRawDataV1 CreateTammMobile(InternalTammMobileDeviceEventRawDataV1 item)
        {
            var orm = TammMobileDeviceEventRawDataV1MappingHelper.MapToM_UEVET(item, UnitOfWork);
            M_UEVETDB.Create(orm, UnitOfWork);
            return item;
        }

        public List<InternalDeviceEventRawDataV1> CreateForDataSet(List<InternalDeviceEventRawDataV1> items)
        {
            List<InternalDeviceEventRawDataV1> outcome = null;
            if (items == null || items.Count == 0) 
            { 
                return items; 
            }

            try
            {
                List<M_EEVE> eveItems = new List<M_EEVE>();
                items.ForEach(ele =>
                {
                    var eve = DeviceEventRawDataV1MappingHelper.MapToM_EEVE(ele);
                    eveItems.Add(eve);
                });
                M_EEVEDB.BulkInsert(eveItems, UnitOfWork);
                outcome = items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return outcome;
        }

        public List<InternalTammMobileDeviceEventRawDataV1> CreateForTammMobileDataset(List<InternalTammMobileDeviceEventRawDataV1> items)
        {
            if (items == null || items.Count == 0)
            {
                return items;
            }

            try
            {
                List<M_UEVET> eveItems = new();
                items.ForEach(ele =>
                {
                    var eve = TammMobileDeviceEventRawDataV1MappingHelper.MapToM_UEVET(ele, UnitOfWork);
                    eveItems.Add(eve);
                });
                M_UEVETDB.BulkInsert(eveItems, UnitOfWork);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ProcessItems(long marker)
        {
            try
            {
                M_EEVEDB.ProcessItems(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkItems(long marker, int maxItems)
        {
            try
            {
                return M_EEVEDB.MarkItems(marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void DeleteItems(long marker)
        {
            try
            {
                M_EEVEDB.DeleteItems(marker, UnitOfWork);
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
                M_EEVEDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkRejectedForCleanup(long cleanupMarker)
        {
            try
            {
                int affectedItems = M_EEVERDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForImportMobileRejectedEvents(long marker, int maxItems)
        {
            try
            {
                int affectedItems = M_EEVERDB.MarkMobileItemsToVerify(marker, maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int TryImportMobileRejectedEvents(long marker, int maxItems)
        {
            try
            {
                List<M_EEVE_IMPORT_REJECTED> items = M_EEVERDB.GetRecognizedItemsForProcessing(marker, UnitOfWork);
                var procItems = new List<M_IEVEP>();

                if (!items.IsNullOrEmpty())
                {

                    foreach (var item in items)
                    {
                        procItems.Add(DeviceEventV1MappingHelper.MapDeviceEventsForProcessingV1(item, UnitOfWork.Context));
                    }

                    M_IEVEPDB.BulkInsert(procItems, UnitOfWork);

                    M_EEVERDB.DeleteVerifiedImported(items.Select(rejItem => rejItem.ID), marker, UnitOfWork);
                }

                return procItems.Count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateVerificationDateAndUnmark(long marker)
        {
            try
            {
                int affectedItems = M_EEVERDB.UpdateVerificationDateAndUnmark(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}