using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_UTEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints
{
    public partial class SupplyPointV1DbRepository 
    {
        public int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItems, Dictionary<string, SupplyPointMasterfilesManagementSettingsV1> settingsByCompanies)
        {
            return M_UTEEXDB.CreateMissingRowsFromUTE(maxItems, settingsByCompanies, UnitOfWork);
        }

        public MarkedData<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int updateTresholdInHours)
        {
            try
            {
                List<M_UTEEX_UTE> uteexs = null;

                var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
                var managedMasterFileForAllCompanies = UnitOfWork.Masterfiles.GetManagedMasterfileSupplyPointOfAllCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));

                var markedItemsCount = M_UTEEXDB.MarkNewItems(marker, maxItems, updateTresholdInHours, managedMasterFileForAllCompanies, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    uteexs = M_UTEEXDB.GetMarkedItems(marker, UnitOfWork);
                }

                List<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> itemsToBeProcessed = new();

                if (uteexs != null)
                {
                    foreach (var item in uteexs)
                    {
                        itemsToBeProcessed.Add(SupplyPointV1MappingHelper.MapForTammExtendedSynchronization(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> markedData = new()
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

        public int UpdateForDataChange(List<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> items)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<M_UTEEX> itemsToUpdate = new();

                foreach (var item in items)
                {
                    UTEKEY key = TrnModelKey.FromId<UTEKEY>(item.Id, UnitOfWork.Encryptor);
                    var mmuex = new M_UTEEX();
                    mmuex.IDN = key.IDN;
                    mmuex.KUT = key.KUT;
                    mmuex.VCHECK = item.ActualFields.SerializeAsJson(UnitOfWork.Context);
                    itemsToUpdate.Add(mmuex);
                }

                var affectedItems = M_UTEEXDB.UpdateDataChange(itemsToUpdate, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public int Delete(List<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> items, long marker)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<UTEKEY> itemsToDelete = new();

                foreach (var item in items)
                {
                    UTEKEY key = TrnModelKey.FromId<UTEKEY>(item.Id, UnitOfWork.Encryptor);
                    itemsToDelete.Add(key);
                }

                var affectedItems = M_UTEEXDB.Delete(itemsToDelete, marker, UnitOfWork);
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
                M_UTEEXDB.Unmark(marker, UnitOfWork);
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
                M_UTEEXDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

    }
}