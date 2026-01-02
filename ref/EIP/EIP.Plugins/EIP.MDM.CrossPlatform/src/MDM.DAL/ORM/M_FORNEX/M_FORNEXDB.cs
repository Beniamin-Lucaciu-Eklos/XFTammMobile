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
using static Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator.MdmWorkforceSynchronizationEnums;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_FORNEX
{
    public static class M_FORNEXDB
    {
        public static int CreateMissingRowsFromFORN(int maxItems, Dictionary<string, List<string>> enabledTriggersForCompanies, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (enabledTriggersForCompanies.IsNullOrEmpty())
                    return 0;

                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                // create rows for IDNs having the creation trigger enabled
                var companyIdsToProcess = enabledTriggersForCompanies.Keys.Where(companyId => !(enabledTriggersForCompanies[companyId].IsNullOrEmpty()) && enabledTriggersForCompanies[companyId].Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate));

                if (companyIdsToProcess.IsNullOrEmpty())
                    return 0;

                var idns = companyIdsToProcess.Select(companyId => SINFOKEY.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN);
                var enabledIdnFilter = $" and FORN.IDN in ('{idns.SafeJoin("','")}') ";

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
					BEGIN TRY
                        BEGIN TRANSACTION

                        update M_LOCK set MRK = '{DateTime.Now.ToString("yyyyMMddHHmmssfff")}' WHERE CODE = '{M_LOCK.M_LOCKConstants.FORN_M_FORNEX_Synchronization}';

                        insert into M_FORNEX (KFO, IDN, VCHECK, UPD)
                        select {queryMaxItems} FORN.KFO, FORN.IDN, '{{}}' as VCHECK, 0 as UPD
                        from FORN 
                        left join M_FORNEX ex on FORN.IDN = ex.IDN and FORN.KFO = ex.KFO
                        where ex.IDN is null and FORN.FFO in (@OPERATOR, @EXTERNAL) {enabledIdnFilter};

                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;
                ");
                qb.AddParam("OPERATOR", ProviderKind.Operator);
                qb.AddParam("EXTERNAL", ProviderKind.ExternalServiceProvider);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FORNEX>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_FORNEX set PTAG = NULL where PTAG <= @PTAG; ");
                qb.AddParam("PTAG", long.Parse(cleanupTag.ToString()));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FORNEX>(ex, TrnDataOperation.Update, qb);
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
                var enabledIdnFilter = $" and M_FORNEX.IDN in ('{idns.SafeJoin("','")}')";

                var upd = DateTime.Now.AddHours(-updateThresholdInHours).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_FORNEX set PTAG = @PTAG
                    from M_FORNEX
                    where M_FORNEX.PTAG is null and M_FORNEX.UPD < @UPD {enabledIdnFilter}");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FORNEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_FORNEX_FORN> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_FORNEX.*, FORN.RAG, FORN.EMC, FORN.IDN as FORNIDN, FORN.FFO
                    from M_FORNEX 
                    left join FORN on M_FORNEX.IDN = FORN.IDN and M_FORNEX.KFO = FORN.KFO
                    where M_FORNEX.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_FORNEX_FORN>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FORNEX_FORN>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int UpdateDataChange(List<M_FORNEX> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                Func<M_FORNEX, string> buildSelect = item =>
                {
                    string querySelect = $"SELECT {item.IDN.GetParamValue()} as IDN," +
                    $"{item.KFO.GetParamValue()} as KFO, " +
                    $"{item.VCHECK.GetParamValue()} as VCHECK ";
                    return querySelect;
                };

                var w8uoexItems = items.Select(i => buildSelect(i));
                string itemsSelects = w8uoexItems.SafeJoin(" union all ");

                qb.Append($@"update M_FORNEX_TO_UPDATE set M_FORNEX_TO_UPDATE.VCHECK = M_FORNEX_ITEMS.VCHECK
                    from M_FORNEX as M_FORNEX_TO_UPDATE");

                qb.Append($" inner join ({itemsSelects}) as M_FORNEX_ITEMS");

                qb.Append(@" on M_FORNEX_TO_UPDATE.IDN = M_FORNEX_ITEMS.IDN and M_FORNEX_TO_UPDATE.KFO = M_FORNEX_ITEMS.KFO");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FORNEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int Delete(List<M_FORNEXKEY> items, long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                qb.Append($@"
                   delete M_FORNEX 
                   where M_FORNEX.PTAG = @PTAG");
                qb.AddFilterClause(new TrnModelKeyArrayFilter<M_FORNEXKEY>(items, uow.Encryptor), "M_FORNEX");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FORNEX>(ex, TrnDataOperation.Delete, qb);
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

                qb.Append($"update M_FORNEX set PTAG = NULL, UPD = @UPD where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_FORNEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}
