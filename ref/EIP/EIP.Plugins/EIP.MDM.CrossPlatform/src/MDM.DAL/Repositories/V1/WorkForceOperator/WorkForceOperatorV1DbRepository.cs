using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.DAL.ORM.FORN;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FORNEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UP;
using Terranova.WebApi.Query.V1;
using System.Linq;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperator
{
    public class WorkForceOperatorV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWorkForceOperatorV1DbRepository
    {
        public List<WorkForceOperatorV1> Search(WorkForceOperatorV1Constraints constraints, WorkForceOperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<WorkForceOperatorV1> results = new List<WorkForceOperatorV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(constraints.CompanyId, UnitOfWork.Encryptor);

                List<FORN> items = FORNDB.Search(keySinfo, settings.MaxItems, UnitOfWork);
                List<W8UO> itemW8UOs = W8UODB.Search(keySinfo, settings.MaxItems, UnitOfWork);

                foreach (FORN item in items) {
                    var itemW8UOsFiltered = itemW8UOs.Where(tt => tt.KFO == item.KFO & tt.IDN == item.IDN)
                        .Select(tt => OperationalUnitV1MappingHelper.MapTo(tt, UnitOfWork.Context)).ToList();
                    results.Add(OperatorV1MappingHelper.MapTo(item, itemW8UOsFiltered, UnitOfWork.Context));
                }
                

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
            return M_FORNEXDB.CreateMissingRowsFromFORN(maxItems, enabledTriggersForCompanies, UnitOfWork);
        }

        public void UnmarkForCleanup(long marker)
        {
            try
            {
                M_FORNEXDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int updateThresholdInHours, IEnumerable<string> companyIdsWithEnabledTriggers)
        {
            try
            {
                List<M_FORNEX_FORN> fornexs = null;

                var markedItemsCount = M_FORNEXDB.MarkNewItems(marker, maxItems, updateThresholdInHours, companyIdsWithEnabledTriggers, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    fornexs = M_FORNEXDB.GetMarkedItems(marker, UnitOfWork);
                }

                List<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> itemsToBeProcessed = new();

                if (fornexs != null)
                {
                    foreach (var item in fornexs)
                    {
                        List<W8UOKEY> operationalUnits = null;
                        if (item.FORNIDN != null) 
                        {
                            if (item.FFO == MdmWorkforceSynchronizationEnums.ProviderKind.Operator.GetDbValue())
                            {
                                operationalUnits = W8UPDB.SearchByOperator(item.IDN, item.KFO, UnitOfWork);
                            }
                            else
                            {
                                operationalUnits = W8UODB.SearchByExternalOperator(item.IDN, item.KFO, UnitOfWork);
                            }
                        }
                        itemsToBeProcessed.Add(OperatorV1MappingHelper.MapForTammExtendedSynchronization(item, operationalUnits, UnitOfWork.Context));
                    }
                }

                MarkedData<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> markedData = new()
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

        public int UpdateForDataChange(List<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> items)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<M_FORNEX> itemsToUpdate = new();

                foreach (var item in items)
                {
                    M_FORNEXKEY key = TrnModelKey.FromId<M_FORNEXKEY>(item.Id, UnitOfWork.Encryptor);
                    var mmuex = new M_FORNEX();
                    mmuex.IDN = key.IDN;
                    mmuex.KFO = key.KFO;
                    mmuex.VCHECK = item.ActualFields.SerializeAsJson(UnitOfWork.Context);
                    itemsToUpdate.Add(mmuex);
                }

                var affectedItems = M_FORNEXDB.UpdateDataChange(itemsToUpdate, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(List<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> items, long marker)
        {
            try
            {
                if (items == null || items.Count == 0)
                {
                    return 0;
                }

                List<M_FORNEXKEY> itemsToDelete = new();

                foreach (var item in items)
                {
                    M_FORNEXKEY key = TrnModelKey.FromId<M_FORNEXKEY>(item.Id, UnitOfWork.Encryptor);
                    itemsToDelete.Add(key);
                }

                var affectedItems = M_FORNEXDB.Delete(itemsToDelete, marker, UnitOfWork);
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
                M_FORNEXDB.Unmark(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
