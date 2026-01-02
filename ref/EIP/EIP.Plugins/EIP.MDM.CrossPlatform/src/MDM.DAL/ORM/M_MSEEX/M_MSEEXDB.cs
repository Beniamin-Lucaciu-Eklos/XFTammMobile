using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX
{
    public static partial class M_MSEEXDB
    {
        public static M_MSEEX Load(MSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_MSEEX>();
                qb.AddFilterClause(key);

                M_MSEEX item = qb.Load<M_MSEEX>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }
        public static int CreateMissingRowsFromMSE(int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string enabledServiceFilter = MSEDB.BuildEnabledMasterfileServiceFilter(managedMasterfilesOfAllCompanies, uow);
                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // There is not any company with masterfile management enabled for some service
                    return 0;
                }

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildCreateMissingRowsFromMSEForSql(maxItems, enabledServiceFilter, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildCreateMissingRowsFromMSEForOracle(maxItems, enabledServiceFilter, qb);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                //set date with -1 day because generation of expected communcations (M_XLYCOMD) starts from next day
                qb.AddParam("DTXLYCOMD", DateTime.Now.AddDays(-1).ToString("yyyyMMdd"));

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int CreateMissingRowsFromMSE(MSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                    insert into M_MSEEX (IDN, KSE, VCHECK, PRT, UPD, DTXLYCOMD)
                    select MSE.IDN, MSE.KSE, '{{}}' as VCHECK, XLUT.DL as PRT, 0 as UPD, @DTXLYCOMD as DTXLYCOMD
                    from MSE 
                    inner join XLUT on XLUT.LUT='PRT' and XLUT.LKS=MSE.KS and XLUT.KLU=MSE.PRT
                    left join M_MSEEX ex on MSE.IDN = ex.IDN and MSE.KSE = ex.KSE
                    where ex.IDN is null and MSE.IDN = @IDN and MSE.KSE = @KSE;
                ");

                //set date with -1 day because generation of expected communcations (M_XLYCOMD) starts from next day
                qb.AddParam("DTXLYCOMD", DateTime.Now.AddDays(-1).ToString("yyyyMMdd"));
                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KSE", key.KSE);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Delete(MSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_MSEEX where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int Delete(List<MSEKEY> items, long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                qb.Append($@"
                   delete M_MSEEX 
                   where M_MSEEX.PTAG = @PTAG");
                qb.AddFilterClause(new TrnModelKeyArrayFilter<MSEKEY>(items, uow.Encryptor), "M_MSEEX");
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int MarkNewItems(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string enabledServiceFilter = MSEDB.BuildEnabledMasterfileServiceFilter(managedMasterfilesOfAllCompanies, uow);
                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // There is not any company with masterfile management enabled for some service
                    return 0;
                }

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkNewItemsForSql(marker, enabledServiceFilter, maxItems, updateTresholdInHours, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkNewItemsForOracle(marker, enabledServiceFilter, maxItems, updateTresholdInHours, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_MSEEX_MMU> GetMarkedItemsWithMMUInfo(long marker, bool checkExpectedDailyCommunication, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                var dtxlycomdQueryFilter = checkExpectedDailyCommunication ? "and M_MSEEX.DTXLYCOMD >= mmuI.DMON" : "";

                qb.Append(@$"
                    select M_MSEEX.*, XLUT.DL as PRT_VCHECK, MSE.IDN as MSEIDN, MSE.IDTLT, MSE.KS, MSE.CODMSE, MSE.FMS, MMU.KMU, MMU.DMON, MMU.DMOF, MMU.FCM, UTE.CODUTE
                    from M_MSEEX
                    left join MSE on M_MSEEX.IDN = MSE.IDN and M_MSEEX.KSE = MSE.KSE
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.LKS = MSE.KS and XLUT.KLU = MSE.PRT
                    left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MMU.KSE 
                        and MMU.KMU =
                            (
                            select top 1 KMU 
                            from MMU mmuI
                            where mmuI.IDN = MSE.IDN and mmuI.KSE = MSE.KSE {dtxlycomdQueryFilter}
                            order by mmuI.DMOF desc, mmuI.DMON desc
                            )
                    left join UTE ON UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    where M_MSEEX.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_MSEEX_MMU>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int UpdateDataChange(List<M_MSEEX> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                Func<M_MSEEX, string> buildSelect = item =>
                {
                    string querySelect = $"SELECT {item.IDN.GetParamValue()} as IDN," +
                    $"{item.KSE.GetParamValue()} as KSE, " +
                    $"{item.VCHECK.GetParamValue()} as VCHECK, " +
                    $"{item.PRT.GetParamValue()} as PRT"
                    ;
                    return querySelect;
                };

                var mseexItems = items.Select(i => buildSelect(i));
                string itemsSelects = mseexItems.SafeJoin(" union all ");

                qb.Append($@"update M_MSEEX_TO_UPDATE set M_MSEEX_TO_UPDATE.VCHECK = M_MSEEX_ITEMS.VCHECK, M_MSEEX_TO_UPDATE.PRT = M_MSEEX_ITEMS.PRT
                    from M_MSEEX as M_MSEEX_TO_UPDATE");

                qb.Append($" inner join ({itemsSelects}) as M_MSEEX_ITEMS");

                qb.Append(@" on M_MSEEX_TO_UPDATE.IDN = M_MSEEX_ITEMS.IDN and M_MSEEX_TO_UPDATE.KSE = M_MSEEX_ITEMS.KSE");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateHesPluginDeviceComputationDay(MSEKEY keyM_MSEEX, DateTime referenceDate, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_MSEEX set DTMPLG = @DTMPLG where IDN = @IDN and KSE = @KSE ");
                qb.AddParam("IDN", keyM_MSEEX.IDN);
                qb.AddParam("KSE", keyM_MSEEX.KSE);
                qb.AddParam("DTMPLG", referenceDate.ToString("yyyyMMdd"));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Update, qb);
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

                qb.Append($"update M_MSEEX  set PTAG = NULL, UPD = @UPD where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_MSEEX set PTAG = NULL where PTAG <= @PTAG; ");
                qb.AddParam("PTAG", long.Parse(cleanupTag.ToString()));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static M_MSEEX Create(M_MSEEX item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_MSEEX (IDN, KSE, DTXLYCOMD, DTMPLG, VCHECK, PRT, UPD, NCLK)
            values (@IDN, @KSE, @DTXLYCOMD, @DTMPLG, @VCHECK, @PRT, @UPD, @NCLK)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static int UpdateSincroClock(MSEKEY keyM_MSEEX, bool disableClockSynchronization, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            string upd = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_MSEEX set NCLK = @NCLK, UPD = @UPD where IDN = @IDN and KSE = @KSE ");
                qb.AddParam("IDN", keyM_MSEEX.IDN);
                qb.AddParam("KSE", keyM_MSEEX.KSE);
                qb.AddParam("NCLK", new StringBool(disableClockSynchronization));
                qb.AddParam("UPD", long.Parse(upd));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_MSEEX_CLS_CAT> SearchCurrentDeviceClassAndCategories(string idn, List<string> mseKses, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (mseKses.IsNullOrEmpty() || idn.IsNullOrEmpty())
                    return new List<M_MSEEX_CLS_CAT>();

                qb = uow.CreateQueryBuilder();
                DateTime dtSearch = DateTime.Now;

                qb.Append(@$"
                    select MSE.IDN, MSE.KSE,
                           (case when MSE.KS = 'E' 
                              then 
                              (case when KMTE.KTE is null 
	                                then MTM.TTM 
	                                else KMTE.CODMTE end) 
	                          else cast((coalesce(MSE.CLM, MMU.CLM) * 10) as VARCHAR) end) as SIZE_CLASS,
                           case when UTE.KS = 'E' then PPR.FCAT else NULL END as PPR_FCAT, 
                           case when UTE.KS = 'G' then UTE.RUT else NULL END as RUTG, 
                           case when UTE.KS = 'H' then UTE.RUT else NULL END as RUTH
                    from MSE
                    left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and @DATE8 between MMU.DMON and MMU.DMOF
                    left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
                    left join KMTE on KMTE.KTE = MTM.KTE 
                    where MSE.IDN = @IDN and MSE.KSE in ('{mseKses.SafeJoin("','")}')");
                qb.AddParam("IDN", idn);
                qb.AddParam("DATE8", dtSearch, StringDateMode.yyyyMMdd);

                var items = qb.Search<M_MSEEX_CLS_CAT>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MSEEX_CLS_CAT>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}