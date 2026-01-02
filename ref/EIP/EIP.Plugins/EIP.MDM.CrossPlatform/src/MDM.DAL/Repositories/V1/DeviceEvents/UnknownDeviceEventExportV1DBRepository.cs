using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public class UnknownDeviceEventExportV1DBRepository : MdmV1DbRepository<IMdmUnitOfWork>, IUnknownDeviceEventExportV1Repository
    {
        public int MarkForSendToMdm2(long marker, int maxItems)
        {
            try
            {
                int result = M_UEVETDB.MarkItems(MdmDeviceDataDestinationType.MDM2, DateTime.Now, marker, maxItems, UnitOfWork);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalUnknownDeviceEventExportedV1> GetMarkedItemsForMdm2(long marker)
        {
            try
            {
                List<InternalUnknownDeviceEventExportedV1> items = new List<InternalUnknownDeviceEventExportedV1>();

                List<M_UEVET> dbResult = M_UEVETDB.GetMarkedItems(marker, UnitOfWork);
                
                foreach (M_UEVET muevet in dbResult)
                    items.Add(UnknownDeviceEventExportedV1MappingHelper.MapInternalUnknownDeviceEventExportedV1(muevet, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeExportedItemsToMdm2(long marker, Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1> deviceEventsSentToMdm2)
        {
            try
            {
                var items = M_UEVETDB.GetMarkedItems(marker, UnitOfWork);

                var itemsMarkedCount = items.Count;

                items = items.Where(x => deviceEventsSentToMdm2.Keys.Contains(x.ID)).ToList();

                if (items.Count > 0)
                {
                    var uvethItems = items.Select(tt =>
                    {
                        var processingExportedDate = deviceEventsSentToMdm2[tt.ID].ProcessingExportedDate;
                        var uveth = UnknownDeviceEventExportedV1MappingHelper.MapUnknownDeviceEventExported(tt, processingExportedDate, UnitOfWork.Context);
                        return uveth;
                    }).ToList();

                    M_UEVETHDB.BulkCreate(uvethItems, UnitOfWork);

                    if (itemsMarkedCount != deviceEventsSentToMdm2.Count)
                    {
                        foreach (var item in items)
                        {
                            M_UEVETDB.DeleteItems(marker, item.ID, UnitOfWork);
                        }
                    }
                    else
                    {
                        M_UEVETDB.DeleteItems(marker, null, UnitOfWork);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnknownHistoricalDeviceEventsExportedCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_UEVETHDB.CleanUp(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}