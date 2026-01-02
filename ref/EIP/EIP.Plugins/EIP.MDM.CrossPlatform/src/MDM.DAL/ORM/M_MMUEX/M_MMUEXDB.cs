using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX
{
    public static partial class M_MMUEXDB
    {
        public static M_MMUEX Load(MMU.MMUKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_MMUEX>();
                qb.AddFilterClause(key);

                M_MMUEX item = qb.Load<M_MMUEX>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static int CreateMissingRowsFromMMU(int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string enabledServiceFilter = UTEDB.BuildEnabledMasterfileServiceFilter(managedMasterfilesOfAllCompanies, null, null, uow);

                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // there is no company enabled for masterfile management for any service
                    return 0;
                }

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildCreateMissingRowsFromMMUForSql(qb, maxItems, enabledServiceFilter);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildCreateMissingRowsFromMMUForOracle(qb, maxItems, enabledServiceFilter);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount - 1;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MMUEX>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MarkNewItems(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string enabledServiceFilter = UTEDB.BuildEnabledMasterfileServiceFilter(managedMasterfilesOfAllCompanies, null, null, uow);
                if (enabledServiceFilter.IsNullOrEmpty())
                {
                    // there is no company enabled for masterfile management for any service
                    return 0;
                }

                var upd = DateTime.Now.AddHours(-updateTresholdInHours).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);


                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkNewItemsForSql(maxItems, qb, enabledServiceFilter);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkNewItemsForOracle(maxItems, qb, enabledServiceFilter);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MMUEX>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_MMUEX_MMU> GetMarkedItems(long marker, ITrnUnitOfWork uow, bool ptagOfSupplyPoint = false)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string ptagFilter = string.Empty;
                string uteExFilter = string.Empty;
                if (ptagOfSupplyPoint)
                {
                    ptagFilter = "M_UTEEX.MMUPTAG = @PTAG";
                    uteExFilter = "inner join M_UTEEX on M_UTEEX.IDN = MMU.IDN and M_UTEEX.KUT = MMU.KUT and M_UTEEX.MMUPTAG = @PTAG";
                }
                else
                {
                    ptagFilter = "M_MMUEX.PTAG = @PTAG";
                }

                qb.Append(@$"
                    select M_MMUEX.*, XLUT.DL, MMU.DMON, MMU.DMOF, MMU.IPA, MMU.IPP, MMU.FCM, coalesce(MMU.TEL,MMCN.TEL) TEL, coalesce(MMU.TELD,MMCN.TELD) TELD, MSE.IDTLT, MSE.CODMSE, MSE.FMS, MMU.KSE, MMU.INDFIS, UTE.KS,
                       CASE WHEN UTE.KS = 'E' THEN PPR.FCAT ELSE NULL END as PPR_FCAT, 
                       CASE WHEN UTE.KS = 'G' THEN UTE.RUT ELSE NULL END as RUTG, 
                       CASE WHEN UTE.KS = 'H' THEN UTE.RUT ELSE NULL END as RUTH, UTE.CODUTE, UTE.KUT,
                       M_MSEEX.NCLK
                    from M_MMUEX 
                    inner join MMU on M_MMUEX.IDN = MMU.IDN and M_MMUEX.KMU = MMU.KMU
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                    left join M_MSEEX on M_MSEEX.IDN = MMU.IDN and M_MSEEX.KSE = MMU.KSE
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    {uteExFilter}
                    left join XLUT on XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT
                    left join MMC MMCN on MMCN.IDN = MMU.IDN and MMCN.KUT = MMU.KUT and @TODAY12 between MMCN.DCON and MMCN.DCOF and MMCN.TYC = 'N'
                    left join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                    where {ptagFilter} ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("TODAY12", DateTime.Today, StringDateMode.yyyyMMddHHmm);

                var items = qb.Search<M_MMUEX_MMU>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MMUEX>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_MMUEX_MMU> GetMarkedItemsBySupplyPoint(long marker, ITrnUnitOfWork uow)
        {
            return GetMarkedItems(marker, uow, true);
        }

        public static int UpdateDataChange(List<M_MMUEX> items, string updateDate, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                if (items == null || items.Count == 0)
                    return 0;

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildUpdateDataChangeForSql(items, updateDate, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildUpdateDataChangeForOracle(items, updateDate, qb);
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
                uow.Logger.WriteDbError<M_MMUEX>(ex, TrnDataOperation.Update, qb);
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

                qb.Append($"update M_MMUEX set PTAG = NULL, UPD = @UPD where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("UPD", long.Parse(upd));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MMUEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_MMUEX set PTAG = NULL where PTAG <= @PTAG; ");
                qb.AddParam("PTAG", long.Parse(cleanupTag.ToString()));

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_MMUEX>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}