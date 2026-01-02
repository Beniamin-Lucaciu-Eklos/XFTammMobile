using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_UTEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters
{
    public partial class SupplyPointMeterV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointMeterV1Repository
    {
        public int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies)
        {
            return M_MMUEXDB.CreateMissingRowsFromMMU(maxItems, managedMasterfilesOfAllCompanies, UnitOfWork);
        }

        public MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies)
        {
            try
            {
                List<M_MMUEX_MMU> mmuexs = null;

                var markedItemsCount = M_MMUEXDB.MarkNewItems(marker, maxItems, updateTresholdInHours, managedMasterfilesOfAllCompanies, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mmuexs = M_MMUEXDB.GetMarkedItems(marker, UnitOfWork);
                }

                List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> itemsToBeProcessed = new();

                if (mmuexs != null)
                {
                    foreach (var item in mmuexs)
                    {
                        itemsToBeProcessed.Add(SupplyPointMeterV1MappingHelper.MapForTammExtendedSynchronization(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> markedData = new()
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

        public MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> MarkNewItemsBySupplyPoint(long marker, int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies)
        {
            try
            {
                List<M_MMUEX_MMU> mmuexs = null;

                var markedItemsCount = M_UTEEXDB.MarkItemsForNewMMU(marker, maxItems, managedMasterfilesOfAllCompanies, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mmuexs = M_MMUEXDB.GetMarkedItemsBySupplyPoint(marker, UnitOfWork);
                }

                List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> itemsToBeProcessed = new();

                if (mmuexs != null)
                {
                    foreach (var item in mmuexs)
                    {
                        itemsToBeProcessed.Add(SupplyPointMeterV1MappingHelper.MapForTammExtendedSynchronization(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> markedData = new()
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

        public MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> MarkChangedItemsBySupplyPoint(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies)
        {
            try
            {
                List<M_MMUEX_MMU> mmuexs = null;

                var markedItemsCount = M_UTEEXDB.MarkItemsForChangedMMU(marker, maxItems, updateTresholdInHours, managedMasterfilesOfAllCompanies, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mmuexs = M_MMUEXDB.GetMarkedItemsBySupplyPoint(marker, UnitOfWork);
                }

                List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> itemsToBeProcessed = new();

                if (mmuexs != null)
                {
                    foreach (var item in mmuexs)
                    {
                        itemsToBeProcessed.Add(SupplyPointMeterV1MappingHelper.MapForTammExtendedSynchronization(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> markedData = new()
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

        public int UpdateForDataChange(List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> items, string updateDate)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<M_MMUEX> itemsToUpdate = new();

                foreach (var item in items)
                {
                    MMUKEY key = TrnModelKey.FromId<MMUKEY>(item.Id, UnitOfWork.Encryptor);
                    var mmuex = new M_MMUEX();
                    mmuex.IDN = key.IDN;
                    mmuex.KMU = key.KMU;
                    mmuex.VCHECK = item.ActualFields.SerializeAsJson(UnitOfWork.Context);
                    itemsToUpdate.Add(mmuex);
                }

                var affectedItems = M_MMUEXDB.UpdateDataChange(itemsToUpdate, updateDate, UnitOfWork);
                return affectedItems;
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
                M_MMUEXDB.Unmark(marker, UnitOfWork);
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
                M_MMUEXDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void UnmarkSupplyPointForMMU(long marker, string updateDate)
        {
            try
            {
                M_UTEEXDB.UnmarkForMMU(marker, updateDate, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UnmarkForCleanupForMMU(long marker)
        {
            try
            {
                M_UTEEXDB.UnmarkForCleanupForMMU(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

    }
}
