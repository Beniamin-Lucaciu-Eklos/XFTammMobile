using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HourlyLoadProfiles
{
    public class UnknownHourlyLoadProfileExportV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IUnknownHourlyLoadProfileExportV1Repository
    {
        public int MarkForSendToMdm2(long marker, int maxItems)
        {
            try
            {
                int result = M_ULPOTDB.MarkItems(MdmDeviceDataDestinationType.MDM2, DateTime.Now, marker, maxItems, UnitOfWork);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalUnknownHourlyLoadProfileExportedV1> GetMarkedItemsForMdm2(long marker)
        {
            try
            {
                List<InternalUnknownHourlyLoadProfileExportedV1> items = new List<InternalUnknownHourlyLoadProfileExportedV1>();

                List<M_ULPOT> dbResult = M_ULPOTDB.GetMarkedItems(marker, UnitOfWork);
                
                foreach (M_ULPOT mulpot in dbResult)
                    items.Add(UnknownHourlyLoadProfilesExportedV1MappingHelper.MapInternalUnknownHourlyLoadProfilesExportedV1(mulpot, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeExportedItemsToMdm2(long marker, Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1> hourlyLoadProfilesSentToMdm2)
        {
            try
            {
                var items = M_ULPOTDB.GetMarkedItems(marker, UnitOfWork);

                var itemsMarkedCount = items.Count;

                items = items.Where(x => hourlyLoadProfilesSentToMdm2.Keys.Contains(x.ID)).ToList();

                if (items.Count > 0)
                {
                    var ulpothItems = items.Select(tt =>
                    {
                        var processingExportedDate = hourlyLoadProfilesSentToMdm2[tt.ID].ProcessingExportedDate;
                        var ulpoth = UnknownHourlyLoadProfilesExportedV1MappingHelper.MapUnknownHourlyLoadProfilesExportedV1(tt, processingExportedDate, UnitOfWork.Context);
                        return ulpoth;
                    }).ToList();

                    M_ULPOTHDB.BulkCreate(ulpothItems, UnitOfWork);

                    if (itemsMarkedCount != hourlyLoadProfilesSentToMdm2.Count)
                    {
                        foreach (var item in items)
                        {
                            M_ULPOTDB.DeleteItems(marker, item.ID, UnitOfWork);
                        }
                    }
                    else
                    {
                        M_ULPOTDB.DeleteItems(marker, null, UnitOfWork);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnknownHistoricalHourlyLoadProfilesExportedCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_ULPOTHDB.CleanUp(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
