using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_W8UOEX
{
    public static class M_W8UOEXDB
    {
        public static int CreateMissingRowsFromW8UO(int maxItems, Dictionary<string, List<string>> enabledTriggersForCompanies, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (enabledTriggersForCompanies.IsNullOrEmpty())
                    return 0;

                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                // create rows for IDNs having the creation trigger enabled
                var companyIdsToProcess = enabledTriggersForCompanies.Keys.Where(companyId => !(enabledTriggersForCompanies[companyId].IsNullOrEmpty()) && enabledTriggersForCompanies[companyId].Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate));

                if (companyIdsToProcess.IsNullOrEmpty())
                    return 0;

                var idns = companyIdsToProcess.Select(companyId => SINFOKEY.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN);
                var enabledIdnFilter = $" and W8UO.IDN in ('{idns.SafeJoin("','")}')";

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
					BEGIN TRY
                        BEGIN TRANSACTION

                        update M_LOCK set MRK = '{DateTime.Now.ToString("yyyyMMddHHmmssfff")}' WHERE CODE = '{M_LOCK.M_LOCKConstants.W8UO_M_W8UOEX_Synchronization}';

                        insert into M_W8UOEX (KUO, IDN, VCHECK, UPD)
                        select {queryMaxItems} W8UO.KUO, W8UO.IDN, '{{}}' as VCHECK, 0 as UPD
                        from W8UO 
                        left join M_W8UOEX ex on W8UO.IDN = ex.IDN and W8UO.KUO = ex.KUO
                        where ex.IDN is null {enabledIdnFilter};

                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;
                ");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_W8UOEX>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int MarkNewItems(long marker, int maxItems, int updateThresholdInHours, IEnumerable<string> companyIdsWithEnabledTriggers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (companyIdsWithEnabledTriggers.IsNullOrEmpty())
                    return 0;

                var idns = companyIdsWithEnabledTriggers.Select(companyId => SINFOKEY.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN);
                var enabledIdnFilter = $" and M_W8UOEX.IDN in ('{idns.SafeJoin("','")}')";

                var upd = DateTime.Now.AddHours(-updateThresholdInHours).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_W8UOEX set PTAG = @PTAG
                    from M_W8UOEX
                    where M_W8UOEX.PTAG is null and M_W8UOEX.UPD < @UPD {enabledIdnFilter}");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_W8UOEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_W8UOEX_W8UO> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_W8UOEX.*, W8UO.RAG, W8UO.KFO, W8UO.IDN as W8IDN
                    from M_W8UOEX 
                    left join W8UO on M_W8UOEX.IDN = W8UO.IDN and M_W8UOEX.KUO = W8UO.KUO
                    where M_W8UOEX.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_W8UOEX_W8UO>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_W8UOEX_W8UO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int Delete(List<M_W8UOEXKEY> items, long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                qb.Append($@"
                   delete M_W8UOEX 
                   where M_W8UOEX.PTAG = @PTAG");
                qb.AddFilterClause(new TrnModelKeyArrayFilter<M_W8UOEXKEY>(items, uow.Encryptor), "M_W8UOEX");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_W8UOEX>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int UpdateDataChange(List<M_W8UOEX> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                Func<M_W8UOEX, string> buildSelect = item =>
                {
                    string querySelect = $"SELECT {item.IDN.GetParamValue()} as IDN," +
                    $"{item.KUO.GetParamValue()} as KUO, " +
                    $"{item.VCHECK.GetParamValue()} as VCHECK ";
                    return querySelect;
                };

                var w8uoexItems = items.Select(i => buildSelect(i));
                string itemsSelects = w8uoexItems.SafeJoin(" union all ");

                qb.Append($@"update M_W8UOEX_TO_UPDATE set M_W8UOEX_TO_UPDATE.VCHECK = M_W8UOEX_ITEMS.VCHECK
                    from M_W8UOEX as M_W8UOEX_TO_UPDATE");

                qb.Append($" inner join ({itemsSelects}) as M_W8UOEX_ITEMS");

                qb.Append(@" on M_W8UOEX_TO_UPDATE.IDN = M_W8UOEX_ITEMS.IDN and M_W8UOEX_TO_UPDATE.KUO = M_W8UOEX_ITEMS.KUO");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_W8UOEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_W8UOEX set PTAG = NULL where PTAG <= @PTAG; ");
                qb.AddParam("PTAG", long.Parse(cleanupTag.ToString()));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_W8UOEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int Unmark(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string upd = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_W8UOEX set PTAG = NULL, UPD = @UPD where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_W8UOEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}
