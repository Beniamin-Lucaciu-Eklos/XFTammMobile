using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings
{
    public class UnknownReadingExportV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IUnknownReadingExportV1Repository
    {
        public int MarkForSendToMdm2(long marker, int maxItems)
        {
            try
            {
                int result = M_UREATDB.MarkItems(MdmDeviceDataDestinationType.MDM2, DateTime.Now, marker, maxItems, UnitOfWork);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalUnknownReadingExportedV1> GetMarkedItemsForMdm2(long marker)
        {
            try
            {
                List<InternalUnknownReadingExportedV1> items = new List<InternalUnknownReadingExportedV1>();

                List<M_UREAT> dbResult = M_UREATDB.GetMarkedItems(marker, UnitOfWork);

                foreach (M_UREAT mureat in dbResult)
                    items.Add(UnknownReadingExportedV1MappingHelper.MapInternalUnknownReadingExportedV1(mureat, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeExportedItemsToMdm2(long marker, Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1> readingsSentToMdm2)
        {
            try
            {
                var items = M_UREATDB.GetMarkedItems(marker, UnitOfWork);

                if (items.IsNullOrEmpty())
                    return;

                var itemsMarkedCount = items.Count; 

                items = items.Where(x => readingsSentToMdm2.Keys.Contains(x.ID)).ToList();

                if (items.Count > 0)
                {
                    var ureathItems = items.Select(tt =>
                    {
                        var processingExportedDate = readingsSentToMdm2[tt.ID].ProcessingExportedDate;
                        var ureath = UnknownReadingExportedV1MappingHelper.MapUnknownHistoricalReadingExported(tt, processingExportedDate, UnitOfWork.Context);
                        return ureath;
                    }).ToList();

                    M_UREATHDB.BulkCreate(ureathItems, UnitOfWork);

                    if (itemsMarkedCount != readingsSentToMdm2.Count)
                    {
                        foreach (var item in items)
                        {
                            M_UREATDB.DeleteItems(marker, item.ID, UnitOfWork);
                        }
                    }
                    else
                    {
                        M_UREATDB.DeleteItems(marker, null, UnitOfWork);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnknownHistoricalReadingsExported(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_UREATHDB.CleanUp(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}