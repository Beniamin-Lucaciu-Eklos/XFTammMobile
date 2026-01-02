using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices
{
    public partial class WarehouseDeviceV1DbRepository
    {
        public int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies)
        {
            return M_MSEEXDB.CreateMissingRowsFromMSE(maxItems, managedMasterfilesOfAllCompanies, UnitOfWork);
        }

        public MarkedData<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies)
        {
            try
            {
                List<M_MSEEX_MMU> mseexs = null;

                var markedItemsCount = M_MSEEXDB.MarkNewItems(marker, maxItems, updateTresholdInHours, managedMasterfilesOfAllCompanies, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mseexs = M_MSEEXDB.GetMarkedItemsWithMMUInfo(marker, false, UnitOfWork);
                }

                List<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> itemsToBeProcessed = new();

                if (mseexs != null)
                {
                    foreach (var item in mseexs)
                    {
                        itemsToBeProcessed.Add(WarehouseDeviceV1MappingHelper.MapForTammExtendedSynchronization(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> markedData = new()
                {
                    NumericMarker= marker,
                    MarkedCount= markedItemsCount,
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

        public int UpdateForDataChange(List<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> items)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<M_MSEEX> itemsToUpdate = new();

                foreach (var item in items)
                {
                    MSEKEY key = TrnModelKey.FromId<MSEKEY>(item.Id, UnitOfWork.Encryptor);
                    var mseex = new M_MSEEX();
                    mseex.IDN = key.IDN;
                    mseex.KSE = key.KSE;
                    mseex.VCHECK = item.ActualFields.SerializeAsJson(UnitOfWork.Context);
                    mseex.PRT = item.ActualFields.HesProtocolCode;
                    itemsToUpdate.Add(mseex);
                }

                var affectedItems = M_MSEEXDB.UpdateDataChange(itemsToUpdate, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(List<InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>> items, long marker)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<MSEKEY> itemsToDelete = new();

                foreach (var item in items)
                {
                    MSEKEY key = TrnModelKey.FromId<MSEKEY>(item.Id, UnitOfWork.Encryptor);
                    itemsToDelete.Add(key);
                }

                var affectedItems = M_MSEEXDB.Delete(itemsToDelete, marker, UnitOfWork);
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
                M_MSEEXDB.Unmark(marker, UnitOfWork);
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
                M_MSEEXDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<InternalExpectedDeviceComunication> MarkForExpectedDailyDeviceCommunicationsCalculation(long marker, int maxItems, uint numberOfDaysToGenerate)
        {
            try
            {
                List<M_MSEEX_MMU> mseexs = null;

                var markedItemsCount = M_MSEEXDB.MarkNewItemsForExpectedDailyDeviceCommunications(marker, maxItems, numberOfDaysToGenerate, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    mseexs = M_MSEEXDB.GetMarkedItemsWithMMUInfo(marker, true, UnitOfWork);
                }

                List<InternalExpectedDeviceComunication> itemsToBeProcessed = new();

                if (mseexs != null)
                {
                    foreach (var item in mseexs)
                    {
                        itemsToBeProcessed.Add(WarehouseDeviceV1MappingHelper.MapForInternalExpectedDeviceComunication(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalExpectedDeviceComunication> markedData = new()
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

        public bool CheckIsInstalled(DateTime expectedDay, InternalExpectedDeviceComunication extectedCommunication)
        {
            try
            {
                if (expectedDay >= extectedCommunication.SupplyPointMeterInstallationDate && expectedDay <= extectedCommunication.SupplyPointMeterRemovalDate)
                {
                    //meter installed
                    return true;
                }
                else if (expectedDay.Date > DateTime.Now.Date)
                {
                    //future date: not necessary to search for supply point meter
                    return extectedCommunication.SupplyPointMeterRemovalDate > expectedDay.Date;
                }
                else
                {
                    var keyMse = TrnModelKey.FromId<MSEKEY>(extectedCommunication.Id, UnitOfWork.Encryptor);

                    var mmuItems = MMUDB.SearchByDate(keyMse, expectedDay, UnitOfWork);

                    if (mmuItems != null && mmuItems.Count > 0)
                    {
                        var mmu = mmuItems.OrderByDescending(tt => tt.DMOF).FirstOrDefault();
                        extectedCommunication.SupplyPointMeterRemovalDate = mmu.DMOF.Date;
                        extectedCommunication.SupplyPointMeterInstallationDate = mmu.DMON.Date;
                        return true;
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UnmarkAndUpdateCalculatedExpectedDailyDeviceCommunications(string deviceId, DateTime computationDay)
        {
            try
            {
                MSEKEY key = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                M_MSEEXDB.UpdateExpectedDailyDeviceCommunications(key, computationDay, true, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UpdateImportExpectedDailyDeviceCommunicationsItems(string deviceId, DateTime computationDay)
        {
            try
            {
                MSEKEY key = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                M_MSEEXDB.UpdateExpectedDailyDeviceCommunications(key, computationDay, false, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UpdateHesPluginDeviceComputationDay(string deviceId, DateTime computationDay)
        {
            try
            {
                MSEKEY key = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                M_MSEEXDB.UpdateHesPluginDeviceComputationDay(key, computationDay, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
