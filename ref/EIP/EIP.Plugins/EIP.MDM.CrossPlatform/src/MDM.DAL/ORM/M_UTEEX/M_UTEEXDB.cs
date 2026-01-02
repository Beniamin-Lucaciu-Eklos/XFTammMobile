using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_UTEEX
{
    public static class M_UTEEXDB
    {
        public static M_UTEEX Load(UTE.UTEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_UTEEX>();
                qb.AddFilterClause(key);

                M_UTEEX item = qb.Load<M_UTEEX>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static int CreateMissingRowsFromUTE(int maxItems, Dictionary<string, SupplyPointMasterfilesManagementSettingsV1> settingsByCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                var managedMasterFileForAllCompanies = new Dictionary<string, List<MdmServiceKind>>();
                foreach (var item in settingsByCompanies)
                {
                    managedMasterFileForAllCompanies.Add(item.Key, item.Value.GetEnabledServices());
                }
                string enabledServiceFilter = UTEDB.BuildEnabledMasterfileServiceFilter(managedMasterFileForAllCompanies, null, null, uow, false);

                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // there is no company enabled for masterfile management for any service
                    return 0;
                }

                string queryInsert = $@"
                    insert into M_UTEEX (IDN, KUT, VCHECK, UPD)
                    select {queryMaxItems} UTE.IDN, UTE.KUT, '{{}}' as VCHECK, 0 as UPD
                    from UTE
                    left join M_UTEEX ex on UTE.IDN = ex.IDN and UTE.KUT = ex.KUT
                    where ex.IDN is null and {enabledServiceFilter} ;
                    ";

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
					BEGIN TRY
                        BEGIN TRANSACTION

                            update M_LOCK set MRK = '{DateTime.Now.ToString("yyyyMMddHHmmssfff")}' WHERE CODE = '{M_LOCK.M_LOCKConstants.UTE_M_UTEEX_Synchronization}';

                            {queryInsert}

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
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MarkNewItems(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string enabledServiceFilter = UTEDB.BuildEnabledMasterfileServiceFilter(managedMasterfilesOfAllCompanies, null, null, uow, false);
                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // there is no company enabled for masterfile management for any service
                    return 0;
                }

                var upd = DateTime.Now.AddHours(-updateTresholdInHours).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_UTEEX set PTAG = @PTAG
                    from M_UTEEX left join UTE on UTE.IDN = M_UTEEX.IDN and UTE.KUT = M_UTEEX.KUT
                    where M_UTEEX.PTAG is null and M_UTEEX.UPD < @UPD and ( UTE.IDN is null or ( {enabledServiceFilter} )) ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Undefined, qb);
            throw;
            }
        }

        public static List<M_UTEEX_UTE> GetMarkedItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                   qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_UTEEX.*, case when UTE.IDN is NULL then 'X' else NULL end IsDeleted, UTE.CODUTE, UTE.KS, STE.DST, UTE.NCN, UTE.NCA, CSE.DCOM, 
                       CASE WHEN UTE.KS = 'E' THEN PPR.FCAT ELSE NULL END as PPR_FCAT, 
                       CASE WHEN UTE.KS = 'G' THEN UTE.RUT ELSE NULL END as RUTG, 
                       CASE WHEN UTE.KS = 'H' THEN UTE.RUT ELSE NULL END as RUTH,
                       UTPAR.VAS UTPAR_VAS, NTOBJ.CODOBJ as NTOBJ_CODOBJ
                    from M_UTEEX 
                    left join UTE on UTE.IDN = M_UTEEX.IDN and UTE.KUT = M_UTEEX.KUT
                    left join STE  on UTE.IDN = STE.IDN and UTE.KST = STE.KST
                    left join CSE  on UTE.IDN = CSE.IDN and UTE.KCOM = CSE.KCOM
                    left join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                    left join UTPAR ON UTPAR.KUT = UTE.KUT and UTPAR.IDN = UTE.IDN and UTPAR.PAR = 'GRP' and 
					   UTPAR.DTIN = (select top 1 DTIN FROM UTPAR UTPARI where UTPARI.KUT = UTE.KUT and UTPARI.IDN = UTE.IDN and UTPARI.PAR = 'GRP'
						and @DATE8 between UTPARI.DTIN and UTPARI.DTEN and UTPARI.DTEN = '99999999' order by UTPARI.DTIN desc)
                    left join NTUTE ON NTUTE.IDN = UTE.IDN AND NTUTE.KUT = UTE.KUT AND NTUTE.DTIN = (
                        SELECT TOP 1 NTUT.DTIN FROM NTUTE NTUT
                        WHERE NTUT.IDN = UTE.IDN AND NTUT.KUT = UTE.KUT
                        AND @DATE8 BETWEEN NTUT.DTIN AND NTUT.DTEN
                        ORDER BY NTUT.DTIN DESC
                        )
                    left join NTOBJ ON NTOBJ.IDN = UTE.IDN AND NTOBJ.KOB = NTUTE.KOB
                    where M_UTEEX.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);
                DateTime dtDefaultSearchValue = DateTime.Now;                
                qb.AddParam("DATE8", dtDefaultSearchValue, StringDateMode.yyyyMMdd);

                var items = qb.Search<M_UTEEX_UTE>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX_UTE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int MarkItemsForNewMMU(long marker, int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string enabledServiceFilter = UTEDB.BuildEnabledMasterfileServiceFilter(managedMasterfilesOfAllCompanies, null, null, uow, false);
                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // there is no company enabled for masterfile management for any service
                    return 0;
                }

                var queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    with KUTWithNewMMU (IDN, KUT) as (
	                    select distinct {queryMaxItems} MMU.IDN, MMU.KUT 
	                    from M_MMUEX
	                    inner join MMU on M_MMUEX.IDN = MMU.IDN and M_MMUEX.KMU = MMU.KMU
	                    inner join UTE on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT
	                    where M_MMUEX.UPD = 0 and ( {enabledServiceFilter} )
                    )
                    update M_UTEEX 
                    set M_UTEEX.MMUPTAG = @MMUPTAG
                    from M_UTEEX 
                    inner join KUTWithNewMMU on M_UTEEX.IDN = KUTWithNewMMU.IDN and M_UTEEX.KUT = KUTWithNewMMU.KUT
                    where M_UTEEX.MMUPTAG is null
                ");
                qb.AddParam("MMUPTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int MarkItemsForChangedMMU(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string enabledServiceFilter = UTEDB.BuildEnabledMasterfileServiceFilter(managedMasterfilesOfAllCompanies, null, null, uow, false);
                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // there is no company enabled for masterfile management for any service
                    return 0;
                }

                var upd = DateTime.Now.AddHours(-updateTresholdInHours).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

                var queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_UTEEX set MMUPTAG = @MMUPTAG
                    from M_UTEEX inner join UTE on UTE.IDN = M_UTEEX.IDN and UTE.KUT = M_UTEEX.KUT
                    where M_UTEEX.MMUPTAG is null and M_UTEEX.MMUUPD < @UPD and ( {enabledServiceFilter} ) ");
                qb.AddParam("MMUPTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateDataChange(List<M_UTEEX> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                Func<M_UTEEX, string> buildSelect = item =>
                {
                    string querySelect = $"SELECT {item.IDN.GetParamValue()} as IDN," +
                    $"{item.KUT.GetParamValue()} as KUT, " +
                    $"{item.VCHECK.GetParamValue()} as VCHECK "

                    ;
                    return querySelect;
                };

                var uteexItems = items.Select(i => buildSelect(i));
                string itemsSelects = uteexItems.SafeJoin(" union all ");

                qb.Append($@"update M_UTEEX_TO_UPDATE set M_UTEEX_TO_UPDATE.VCHECK = M_UTEEX_ITEMS.VCHECK
                    from M_UTEEX as M_UTEEX_TO_UPDATE");

                qb.Append($" inner join ({itemsSelects}) as M_UTEEX_ITEMS");

                qb.Append(@" on M_UTEEX_TO_UPDATE.IDN = M_UTEEX_ITEMS.IDN and M_UTEEX_TO_UPDATE.KUT = M_UTEEX_ITEMS.KUT");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int Delete(List<UTEKEY> items, long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                qb.Append($@"
                   delete M_UTEEX 
                   where M_UTEEX.PTAG = @PTAG");
                qb.AddFilterClause(new TrnModelKeyArrayFilter<UTEKEY>(items, uow.Encryptor), "M_UTEEX");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Delete, qb);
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

                qb.Append($"update M_UTEEX set PTAG = NULL, UPD = @UPD where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkForMMU(long marker, string updateDate, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_UTEEX set MMUPTAG = NULL, MMUUPD = @MMUUPD where MMUPTAG = @MMUPTAG ");
                qb.AddParam("MMUPTAG", marker);
                qb.AddParam("MMUUPD", long.Parse(updateDate));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_UTEEX set PTAG = NULL where PTAG <= @PTAG; ");
                qb.AddParam("PTAG", long.Parse(cleanupTag.ToString()));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkForCleanupForMMU(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_UTEEX set MMUPTAG = NULL where MMUPTAG <= @MMUPTAG; ");
                qb.AddParam("MMUPTAG", long.Parse(cleanupTag.ToString()));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UTEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}