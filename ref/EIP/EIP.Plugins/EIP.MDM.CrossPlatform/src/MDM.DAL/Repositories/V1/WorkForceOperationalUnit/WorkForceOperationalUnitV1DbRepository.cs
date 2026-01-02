using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_W8UOEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperationalUnit
{
    public class WorkForceOperationalUnitV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWorkForceOperationalUnitV1DbRepository
    {

        public List<WorkForceOperationalUnitV1> Search(WorkForceOperationalUnitV1Constraints constraints, WorkForceOperationalUnitV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<WorkForceOperationalUnitV1> results = new List<WorkForceOperationalUnitV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(constraints.CompanyId, UnitOfWork.Encryptor);

                List<W8UO> items = W8UODB.Search(keySinfo, settings.MaxItems, UnitOfWork);

                foreach (W8UO item in items)
                    results.Add(OperationalUnitV1MappingHelper.MapTo(item, UnitOfWork.Context));
                return results;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItems, Dictionary<string, List<string>> enabledTriggersForCompanies)
        {
            return M_W8UOEXDB.CreateMissingRowsFromW8UO(maxItems, enabledTriggersForCompanies, UnitOfWork);
        }

        public MarkedData<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int updateThresholdInHours, IEnumerable<string> companyIdsWithEnabledTriggers)
        {
            try
            {
                List<M_W8UOEX_W8UO> w8uoexs = null;

                var markedItemsCount = M_W8UOEXDB.MarkNewItems(marker, maxItems, updateThresholdInHours, companyIdsWithEnabledTriggers, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    w8uoexs = M_W8UOEXDB.GetMarkedItems(marker, UnitOfWork);
                }

                List<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> itemsToBeProcessed = new();

                if (w8uoexs != null)
                {
                    foreach (var item in w8uoexs)
                    {
                        itemsToBeProcessed.Add(OperationalUnitV1MappingHelper.MapForTammExtendedSynchronization(item, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> markedData = new()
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

        public int UpdateForDataChange(List<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> items)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<M_W8UOEX> itemsToUpdate = new();

                foreach (var item in items)
                {
                    M_W8UOEXKEY key = TrnModelKey.FromId<M_W8UOEXKEY>(item.Id, UnitOfWork.Encryptor);
                    var mmuex = new M_W8UOEX();
                    mmuex.IDN = key.IDN;
                    mmuex.KUO = key.KUO;
                    mmuex.VCHECK = item.ActualFields.SerializeAsJson(UnitOfWork.Context);
                    itemsToUpdate.Add(mmuex);
                }

                var affectedItems = M_W8UOEXDB.UpdateDataChange(itemsToUpdate, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(List<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> items, long marker)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<M_W8UOEXKEY> itemsToDelete = new();

                foreach (var item in items)
                {
                    M_W8UOEXKEY key = TrnModelKey.FromId<M_W8UOEXKEY>(item.Id, UnitOfWork.Encryptor);
                    itemsToDelete.Add(key);
                }

                var affectedItems = M_W8UOEXDB.Delete(itemsToDelete, marker, UnitOfWork);
                return affectedItems;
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
                M_W8UOEXDB.UnmarkForCleanup(marker, UnitOfWork);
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
                M_W8UOEXDB.Unmark(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
