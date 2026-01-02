using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD
{
    public static partial class M_PROCDDB
    {
        public const int BulkUpdateForSentCommandMaxItems = 500;
        public const int BulkUpdateForUndeliveredCommandMaxItems = 500;
        public const int BulkUpdateForUndeliverableCommandMaxItems = 1000;
        public const int BulkUpdateForRejectedCommandMaxItems = 1000;

        public static M_PROCD Load(M_PROCDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_PROCD>();
                qb.AddFilterClause(key);

                M_PROCD item = qb.Load<M_PROCD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_PROCDEx LoadForInternalCommand(M_PROCKEY keyM_Proc, M_PROCDKEY keyM_Procd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!keyM_Proc.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_Proc);

                if (!keyM_Procd.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_Procd);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(keyM_Procd, "M_PROCD");

                M_PROCDEx item = qb.Load<M_PROCDEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, keyM_Procd);
                throw;
            }
        }

        public static M_PROCDEx LoadForInternalCommandHes(M_PROCKEY keyM_Proc, M_PROCDKEY keyM_Procd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!keyM_Proc.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_Proc);

                if (!keyM_Procd.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_Procd);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(keyM_Procd, "M_PROCD");

                M_PROCDEx item = qb.Load<M_PROCDEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, keyM_Procd);
                throw;
            }
        }

        public static List<M_PROCDEx> SearchForWorkOrder(M_PROCKEY keyM_Proc, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!keyM_Proc.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_Proc);

                qb = uow.CreateQueryBuilder();

                string query = $"{QueryLoadSearchForExtended()} and M_PROCD.IDN = {keyM_Proc.IDN.GetParamValue()} and M_PROCD.KPROC = {keyM_Proc.KPROC.GetParamValue()}";

                qb.Append(query);

                qb.ApplyTopClause(maxItems);

                List<M_PROCDEx> items = qb.Search<M_PROCDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PROCDEx> Search(TrnModelKeyArrayFilter<M_PROCDKEY> keyM_Procd, TrnModelKeyArrayFilter<M_PROCKEY> keyM_Proc, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmCommandStatus> fst, TrnDateTimeFilter dtrs, TrnDateTimeFilter dtar, TrnDateTimeFilter dtor, TrnStringFilter codute, TrnStringFilter codmse, TrnEnumFilter<MdmServiceKind> ks, TrnStringArrayFilter hesTkt, TrnStringFilter reqId, TrnStringFilter processingMarker, TrnBooleanFilter markedForProcessing, int maxItems, ITrnUnitOfWork uow, bool orderByDtr = false)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(keyM_Procd, "M_PROCD");

                qb.AddFilterClause(dkey, "M_PROCD.DKEY");
                qb.AddFilterClause(fst, "M_PROCD.FST");
                qb.AddFilterClause(dtrs, StringDateMode.yyyyMMddHHmmss, "M_PROCD.DTRS");
                qb.AddFilterClause(dtar, StringDateMode.yyyyMMddHHmmss, "M_PROCD.DTAR");
                qb.AddFilterClause(dtor, StringDateMode.yyyyMMddHHmmss, "M_PROCD.DTOR");
                qb.AddFilterClause(codute, "M_PROC.CODUTE");
                qb.AddFilterClause(codmse, "MSE.CODMSE");
                qb.AddFilterClause(ks, "M_PROC.KS");
                qb.AddFilterClause(hesTkt, "M_PROCD.HESTKT");
                qb.AddFilterClause(reqId, "M_PROC.REQID");

                if (markedForProcessing.IsApplicable())
                {
                    if (markedForProcessing.Value.Value == true)
                    {
                        qb.Append(" and M_PROCD.PTAG is not null ");
                    }
                    else
                    {
                        qb.Append(" and M_PROCD.PTAG is null ");
                    }
                }

                if (orderByDtr)
                    qb.Append(" order by DTR asc ");

                qb.ApplyTopClause(maxItems);

                List<M_PROCDEx> items = qb.Search<M_PROCDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PROCDEx> SearchForInternalCommandHes(TrnModelKeyArrayFilter<M_PROCKEY> keyM_Proc, TrnEnumFilter<MdmWorkOrderExecutionMode> mode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> workOrderExecutionStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter dkey, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(mode, "M_PROC.EXMD");
                qb.AddFilterClause(commandStatus, "M_PROCD.FST");
                qb.AddFilterClause(workOrderStatus, "M_PROC.FST");
                qb.AddFilterClause(workOrderExecutionStatus, "M_PROC.FSTP2");
                qb.AddFilterClause(dkey, "M_PROCD.DKEY");

                if (commandToSent.IsApplicable())
                {
                    if (commandToSent.Value.Value)
                        qb.Append(" and M_PROCD.DTRS is null");
                    else
                        qb.Append(" and M_PROCD.DTRS is not null");
                }

                qb.ApplyTopClause(maxItems);

                List<M_PROCDEx> items = qb.Search<M_PROCDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearchForExtended()
        {
            string query = $@"select M_PROCD.IDN, M_PROCD.KPROC, M_PROCD.DKEY, M_PROCD.KSE, M_PROCD.ADDKSE, M_PROCD.FST, M_PROCD.FSTD, M_PROCD.HESTKT, M_PROCD.HESTKTGRP
                    , M_PROCD.DTRS, M_PROCD.DATRS, M_PROCD.DTAR, M_PROCD.DATAR, M_PROCD.DTOR, M_PROCD.DTEX, M_PROCD.DATOR, M_PROCD.DAT, M_PROCD.DTR, M_PROCD.PTAG, M_PROCD.FPY, M_PROCD.FRMT
                    , M_PROC.REQID, M_PROC.ACTC, M_PROC.KS, M_PROC.DTS, M_PROC.DTE, M_PROC.CODMSE as M_PROC_CODMSE, M_PROC.KSE as M_PROC_KSE, M_PROC.CODUTE, M_PROC.CFLOW, M_PROC.KCAM as M_PROC_KCAM, M_PROC.EXTREF as M_PROC_EXTREF,
                    ADDMSE.CODMSE as MSE_ADDCODMSE,
                    MSE.CODMSE, MSE.IDTLT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL
                    from M_PROCD
                    inner join M_PROC on M_PROC.IDN = M_PROCD.IDN and M_PROCD.KPROC = M_PROC.KPROC
                    left join MSE on MSE.IDN = M_PROCD.IDN and MSE.KSE = M_PROCD.KSE 
                    left join MSE ADDMSE on ADDMSE.IDN = M_PROCD.IDN and ADDMSE.KSE = M_PROCD.ADDKSE 
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    where 1=1";

            return query;
        }

        public static List<M_PROCDEx> MarkToSend(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmInternalWorkOrderCode> actc, TrnModelKeyArrayFilter<M_CAMKEY> camkey, TrnBooleanFilter hasKcam, bool loadExtendedWorkOrderData, int maxItems, ITrnUnitOfWork uow, string companyInternalId = null)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_PROCDEx> items = new List<M_PROCDEx>();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkToSendForSql(marker, plugin, dkey, actc, camkey, hasKcam, maxItems, qb, companyInternalId);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkToSendForOracle(marker, plugin, dkey, actc, camkey, hasKcam, maxItems, qb, companyInternalId);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                int affectedRows = qb.Execute();

                items = SearchMarkedToSend(marker, loadExtendedWorkOrderData, uow);

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        private static List<M_PROCDEx> SearchMarkedToSend(string marker, bool loadExtendedWorkOrderData, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string extendedWoDataQuery = loadExtendedWorkOrderData ? ", M_PROC.DAT as M_PROC_DAT" : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"select M_PROCD.IDN, M_PROCD.KPROC, M_PROCD.DKEY, M_PROCD.KSE, M_PROCD.FST, M_PROCD.FSTD, M_PROCD.HESTKT, M_PROCD.HESTKTGRP
                    , M_PROCD.DTRS, M_PROCD.DATRS, M_PROCD.DTAR, M_PROCD.DATAR, M_PROCD.DTOR, M_PROCD.DTEX, M_PROCD.DATOR, M_PROCD.DAT, M_PROCD.DTR, M_PROCD.PTAG, M_PROCD.FPY, M_PROCD.FRMT
                    , M_PROC.REQID, M_PROC.ACTC, M_PROC.KS, M_PROC.DTS, M_PROC.DTE, M_PROC.CODMSE as M_PROC_CODMSE, M_PROC.KSE as M_PROC_KSE, M_PROC.CODUTE, M_PROC.EXMD as M_PROC_EXMD, M_PROC.CFLOW 
                    {extendedWoDataQuery} , M_PROC.KCAM as M_PROC_KCAM, M_PROC.EXTREF AS M_PROC_EXTREF, MSE.CODMSE, MSE.IDTLT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL, COALESCE(PLG.KPL, PLGD.KPL) KPL 
                    from M_PROCD
                    inner join M_PROC on M_PROC.IDN = M_PROCD.IDN and M_PROCD.KPROC = M_PROC.KPROC
                    left join MSE on MSE.IDN = M_PROCD.IDN and MSE.KSE = M_PROCD.KSE
                    left join M_PLGMSE PLG on MSE.IDN = PLG.IDN  and MSE.KSE = PLG.KSE
                    left join M_PLG PLGD on M_PROCD.IDN = PLGD.IDN and PLGD.FPY = 'X'
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    where M_PROCD.PTAG = @PTAG");

                qb.AddParam("PTAG", marker);

                List<M_PROCDEx> items = qb.Search<M_PROCDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static void Normalize(M_PROCD item)
        {
            if (!item.DTR.HasValue)
                item.DTR = DateTime.Now;
        }

        public static M_PROCD Create(M_PROCD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_PROCD (IDN, KPROC, DKEY, KSE, ADDKSE, FST, FSTD, HESTKT, HESTKTGRP, DTRS, DATRS, DTAR, DATAR, DTOR, DTEX, DATOR, DTR, DAT, FPY, FRMT) 
                    values (@IDN, @KPROC, @DKEY, @KSE, @ADDKSE, @FST, @FSTD, @HESTKT, @HESTKTGRP, @DTRS, @DATRS, @DTAR, @DATAR, @DTOR, @DTEX, @DATOR, @DTR, @DAT, @FPY, @FRMT)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return item;
                else
                    throw;
            }
        }

        public static int BulkCreate(List<M_PROCD> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkCreateForSql(items, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkCreateForOracle(items, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                var affectedItems = qb.Execute();
                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }


        public static M_PROCD Update(M_PROCD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                // check in order to avoid exceeding DB column length
                item.FSTD = NormalizeFSTDValue(item.FSTD);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROCD set KSE = @KSE, ADDKSE = @ADDKSE, FST = @FST, FSTD = @FSTD, HESTKT = @HESTKT, HESTKTGRP = @HESTKTGRP, DTRS = @DTRS, DATRS = @DATRS, DTAR = @DTAR, DATAR = @DATAR, DTOR = @DTOR, DTEX = @DTEX, DATOR = @DATOR, DAT = @DAT, DTR = @DTR, PTAG = @PTAG, FPY = @FPY, FRMT = @FRMT where IDN = {item.IDN.GetParamValue()} and KPROC = {item.KPROC.GetParamValue()} and DKEY = {item.DKEY.GetParamValue()}");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static int Delete(M_PROCDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_PROCD where IDN = @IDN and KPROC = @KPROC and DKEY = @DKEY");
                qb.AddParams(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int UpdateStatusToFailedIfAllowed(M_PROCKEY keyMproc, string fstd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROCD set FST = 'K', FSTD = @FSTD where IDN = {keyMproc.IDN.GetParamValue()} and KPROC = {keyMproc.KPROC.GetParamValue()} and FST in ('N','P')");

                qb.AddParam("FSTD", fstd);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_PROCD> Mark(string marker, MdmCommandStatus commandStatus, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        return MarkForSql(marker, maxItems, commandStatus, qb);

                    case TrnDatabaseKind.Oracle:
                        return MarkForOracle(marker, maxItems, commandStatus, qb);

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_PROCDEx> Mark(string marker, TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnStringArrayFilter src, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_PROCDEx> items = new List<M_PROCDEx>();

                string topClause = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update {topClause} M_PROCD set PTAG = '{marker}' output inserted.*,MSE.CODMSE, ADDMSE.CODMSE as MSE_ADDCODMSE, M_PROC.CODUTE, M_PROC.CODMSE as M_PROC_CODMSE, M_PROC.KSE as M_PROC_KSE,M_PROC.KS,M_PROC.ACTC,M_PROC.CFLOW    
                    from M_PROCD inner join M_PROC on M_PROCD.IDN=M_PROC.IDN and M_PROCD.KPROC=M_PROC.KPROC 
                    left join MSE on MSE.IDN = M_PROCD.IDN and MSE.KSE = M_PROCD.KSE 
                    left join MSE ADDMSE on ADDMSE.IDN = M_PROCD.IDN and ADDMSE.KSE = M_PROCD.ADDKSE 
                    where M_PROCD.FST ='{commandStatus.GetDbValue()}' and M_PROCD.PTAG is null ");

                qb.AddFilterClause(workOrderCode, "M_PROC.ACTC");
                qb.AddFilterClause(workOrderStatus, "M_PROC.FST");
                qb.AddFilterClause(commandCode, "M_PROCD.DKEY");
                qb.AddFilterClause(src, "M_PROC.SRC");
                qb.AddFilterClause(executionMode, "M_PROC.EXMD");

                items = qb.ExecuteWithOutput<M_PROCDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Unmark(List<string> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_PROCD set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(string cleanupTag, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_PROCD set PTAG = NULL where PTAG <= '{cleanupTag}' ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateAnswerReceivedByTicket(string hestkt, MdmCommandStatus fst, DateTime? dtar, string datar, DateTime? dtrs, string datrs, string fstd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update M_PROCD set FST = @FST ");

                if (dtar.HasValue)
                {
                    qb.Append(" , DTAR = @DTAR");
                    qb.AddParam("DTAR", dtar.Value, StringDateMode.yyyyMMddHHmmss);
                }

                if (!datar.IsNullOrWhiteSpace())
                {
                    qb.Append(" , DATAR = @DATAR");
                    qb.AddParam("DATAR", datar);
                }

                if (dtrs.HasValue)
                {
                    qb.Append(" , DTRS = @DTRS");
                    qb.AddParam("DTRS", dtrs.Value, StringDateMode.yyyyMMddHHmmss);
                }

                if (!datrs.IsNullOrWhiteSpace())
                {
                    qb.Append(" , DATRS = @DATRS");
                    qb.AddParam("DATRS", datrs);
                }

                if (!fstd.IsNullOrWhiteSpace())
                {
                    if (fstd.Length > 255)
                        fstd = fstd.Substring(0, 252) + "...";

                    qb.Append(" , FSTD = @FSTD");
                    qb.AddParam("FSTD", fstd);
                }

                qb.Append(" where M_PROCD.HESTKT = @HESTKT ");

                qb.AddParam("FST", fst.GetDbValue());
                qb.AddParam("HESTKT", hestkt);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateOutcomeReceivedByTicket(string hestkt, DateTime dtor, string dator, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_PROCD set FST = 'R', DTOR = @DTOR, DATOR = @DATOR 
                                where M_PROCD.HESTKT = @HESTKT and M_PROCD.FST in ('N','P') ");

                qb.AddParam("HESTKT", hestkt);
                qb.AddParam("DTOR", dtor.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                qb.AddParam("DATOR", dator);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateOutcomeReceivedIfAllowed(M_PROCDKEY key, DateTime dtor, string dator, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROCD set FST = 'R', FSTD = null, DTOR = @DTOR, DATOR = @DATOR 
                                where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()} and M_PROCD.FST in ('N','P') ");

                qb.AddParam("DTOR", dtor.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                qb.AddParam("DATOR", dator);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int ForceUpdateOutcomeReceived(M_PROCDKEY key, DateTime dtor, string dator, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROCD set FST = 'R', FSTD = null, DTOR = @DTOR, DATOR = @DATOR 
                                where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()}");

                qb.AddParam("DTOR", dtor.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                qb.AddParam("DATOR", dator);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForProcessedItemsIfAllowed(List<M_PROCD_PROCESSED_INFO> m_procd_processed_info, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_procd_processed_info.Where(x => x.Key.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkUpdateForProcessedItemsIfAllowedForSql(qb, validItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkUpdateForProcessedItemsIfAllowedForOracle(qb, validItems);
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
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForSentItemsIfAllowed(List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE> m_proc_SentInfo, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_proc_SentInfo.Where(x => x.Key.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkUpdateForSentItemsIfAllowedForSql(cleanMarker, qb, validItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkUpdateForSentItemsIfAllowedForOracle(cleanMarker, qb, validItems);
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
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateForNotAcceptedItemsIfAllowed(string hestkt, string hestktgrp, string fstd, DateTime? dtar, string datar, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (hestkt.IsNullOrWhiteSpace() && hestktgrp.IsNullOrWhiteSpace())
                    return 0;

                qb = uow.CreateQueryBuilder();

                qb.Append("update M_PROCD set FST = 'K' ");

                if (!fstd.IsNullOrWhiteSpace())
                {
                    if (fstd.Length > 255)
                        fstd = fstd.Substring(0, 252) + "...";

                    qb.Append(" , FSTD = @FSTD");
                    qb.AddParam("FSTD", fstd);
                }

                if (dtar.HasValue)
                {
                    qb.Append(" , DTAR = @DTAR");
                    qb.AddParam("DTAR", dtar.Value, StringDateMode.yyyyMMddHHmmss);
                }

                if (!datar.IsNullOrWhiteSpace())
                {
                    qb.Append(" , DATAR = @DATAR");
                    qb.AddParam("DATAR", datar);
                }

                qb.Append(" where M_PROCD.FST in ('N','P') ");

                if (!hestkt.IsNullOrWhiteSpace())
                {
                    qb.Append(" and HESTKT = @HESTKT");
                    qb.AddParam("HESTKT", hestkt);
                }

                if (!hestktgrp.IsNullOrWhiteSpace())
                {
                    qb.Append(" and HESTKTGRP = @HESTKTGRP");
                    qb.AddParam("HESTKTGRP", hestktgrp);
                }

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForRejectedItemsIfAllowed(List<M_PROCD_REJECTED_INFO> m_proc_RejectedInfo, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_proc_RejectedInfo.Where(x => !x.Hestkt.IsNullOrWhiteSpace());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        BuildBulkUpdateForRejectedItemsIfAllowedForSql(cleanMarker, qb, validItems);
                        break;
                    case TrnDatabaseKind.Oracle:
                        BuildBulkUpdateForRejectedItemsIfAllowedForOracle(cleanMarker, qb, validItems);
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForAcceptedItemsIfAllowed(List<M_PROCD_ACCEPTED_INFO> m_proc_AcceptedInfo, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                var validItems = m_proc_AcceptedInfo.Where(x => !x.Hestkt.IsNullOrWhiteSpace());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        BuildBulkUpdateForAcceptedItemsIfAllowedForSql(qb, validItems);
                        break;
                    case TrnDatabaseKind.Oracle:

                        BuildBulkUpdateForAcceptedItemsIfAllowedForOracle(qb, validItems);
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateDeviceInfo(M_PROCDKEY key, string kse, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_PROCD set KSE = @KSE 
                                where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()} ");

                qb.AddParam("KSE", kse);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateAdditionalDeviceInfo(M_PROCDKEY key, string addkse, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_PROCD set ADDKSE = @ADDKSE 
                        where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()} ");

                qb.AddParam("ADDKSE", addkse);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        private static string NormalizeFSTDValue(string fstd)
        {
            return ORMHelper.NormalizeValue(fstd, 255);
        }

        public static int BulkUpdateForSentItemsIfAllowed(List<M_PROCD_SENT_INFO> m_proc_sent_info, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_proc_sent_info.Where(x => x.Key.IsValid()).ToList();

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                string cleanPtagQuery = cleanMarker ? ",M_PROCD_TO_UPDATE.PTAG = NULL" : string.Empty;

                qb.Append(@"update M_PROCD_TO_UPDATE set " +
                    "M_PROCD_TO_UPDATE.FST = M_PROCD_ITEMS.FST," +
                    "M_PROCD_TO_UPDATE.HESTKT = COALESCE(M_PROCD_ITEMS.HESTKT,M_PROCD_TO_UPDATE.HESTKT)," +
                    "M_PROCD_TO_UPDATE.HESTKTGRP = COALESCE(M_PROCD_ITEMS.HESTKTGRP,M_PROCD_TO_UPDATE.HESTKTGRP)," +
                    "M_PROCD_TO_UPDATE.FSTD = M_PROCD_ITEMS.FSTD," +
                    "M_PROCD_TO_UPDATE.DTRS = M_PROCD_ITEMS.DTRS," +
                    "M_PROCD_TO_UPDATE.DATRS = M_PROCD_ITEMS.DATRS," +
                    "M_PROCD_TO_UPDATE.DTAR = M_PROCD_ITEMS.DTAR," +
                    "M_PROCD_TO_UPDATE.DATAR = M_PROCD_ITEMS.DATAR," +
                    "M_PROCD_TO_UPDATE.DTOR = M_PROCD_ITEMS.DTOR," +
                    "M_PROCD_TO_UPDATE.DATOR = M_PROCD_ITEMS.DATOR" +
                    cleanPtagQuery +
                    " from M_PROCD as M_PROCD_TO_UPDATE" +
                    $" inner join (");

                for (int i = 0; i < validItems.Count(); i++)
                {
                    var item = validItems.ElementAt(i);

                    string querySelect = $"SELECT " +
                        $"{item.Key.IDN.GetParamValue()} as IDN," +
                        $"{item.Key.KPROC.GetParamValue()} as KPROC," +
                        $"{item.Key.DKEY.GetParamValue()} as DKEY," +
                        $"{item.Fst.GetDbValue().GetParamValue()} as FST," +
                        $"{item.Hestkt.GetParamValue()} as HESTKT," +
                        $"{item.Hestktgrp.GetParamValue()} as HESTKTGRP," +
                        $"@FSTD{i} as FSTD," +
                        $"{item.Dtrs.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                        $"@DATRS{i} as DATRS, " +
                        $"{item.Dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                        $"@DATAR{i} as DATAR, " +
                        $"{item.Dtor.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTOR," +
                        $"@DATOR{i} as DATOR";

                    qb.Append(querySelect);

                    qb.AddParam($"FSTD{i}", NormalizeFSTDValue(item.Fstd));
                    qb.AddParam($"DATRS{i}", item.Datrs);
                    qb.AddParam($"DATAR{i}", item.Datar);
                    qb.AddParam($"DATOR{i}", item.Dator);

                    if (i < validItems.Count() - 1)
                        qb.Append(" union all ");
                }

                qb.Append(@") as M_PROCD_ITEMS on M_PROCD_TO_UPDATE.IDN = M_PROCD_ITEMS.IDN
                             and M_PROCD_TO_UPDATE.KPROC = M_PROCD_ITEMS.KPROC
                             and M_PROCD_TO_UPDATE.DKEY = M_PROCD_ITEMS.DKEY
                             where M_PROCD_TO_UPDATE.FST in ('N','P')");

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForUndeliveredItemsIfAllowed(List<M_PROCD_UNDELIVERED_INFO> m_proc_undelivered_info, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_proc_undelivered_info.Where(x => x.Key.IsValid()).ToList();

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                string cleanPtagQuery = cleanMarker ? ",M_PROCD_TO_UPDATE.PTAG = NULL" : string.Empty;

                qb.Append(@"update M_PROCD_TO_UPDATE set " +
                    "M_PROCD_TO_UPDATE.FSTD = M_PROCD_ITEMS.FSTD," +
                    "M_PROCD_TO_UPDATE.DTRS = M_PROCD_ITEMS.DTRS," +
                    "M_PROCD_TO_UPDATE.DATRS = M_PROCD_ITEMS.DATRS," +
                    "M_PROCD_TO_UPDATE.DTAR = M_PROCD_ITEMS.DTAR," +
                    "M_PROCD_TO_UPDATE.DATAR = M_PROCD_ITEMS.DATAR" +
                    cleanPtagQuery +
                    " from M_PROCD as M_PROCD_TO_UPDATE" +
                    $" inner join (");

                for (int i = 0; i < validItems.Count(); i++)
                {
                    var item = validItems.ElementAt(i);

                    string querySelect = $"SELECT " +
                        $"{item.Key.IDN.GetParamValue()} as IDN," +
                        $"{item.Key.KPROC.GetParamValue()} as KPROC," +
                        $"{item.Key.DKEY.GetParamValue()} as DKEY," +
                        $"@FSTD{i} as FSTD," +
                        $"{item.Dtrs.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                        $"@DATRS{i} as DATRS, " +
                        $"{item.Dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                        $"@DATAR{i} as DATAR";

                    qb.Append(querySelect);

                    qb.AddParam($"FSTD{i}", NormalizeFSTDValue(item.Fstd));
                    qb.AddParam($"DATRS{i}", item.Datrs);
                    qb.AddParam($"DATAR{i}", item.Datar);

                    if (i < validItems.Count() - 1)
                        qb.Append(" union all ");
                }

                qb.Append(@") as M_PROCD_ITEMS on M_PROCD_TO_UPDATE.IDN = M_PROCD_ITEMS.IDN
                     and M_PROCD_TO_UPDATE.KPROC = M_PROCD_ITEMS.KPROC
                     and M_PROCD_TO_UPDATE.DKEY = M_PROCD_ITEMS.DKEY
                     where M_PROCD_TO_UPDATE.FST in ('N')");

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForUndeliverableItemsIfAllowed(List<M_PROCD_UNDELIVERABLE_INFO> m_proc_undeliverable_info, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_proc_undeliverable_info.Where(x => x.Key.IsValid()).ToList();

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        BuildBulkUpdateForUndeliverableItemsIfAllowedForSql(cleanMarker, qb, validItems);
                        break;
                    case TrnDatabaseKind.Oracle:
                        BuildBulkUpdateForUndeliverableItemsIfAllowedForOracle(cleanMarker, qb, validItems);
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateAnswerSentInfoToHes(M_PROCDKEY key, DateTime? dtar, string datar, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("update M_PROCD set DATAR = @DATAR");
                qb.AddParam("DATAR", datar);

                if (dtar.HasValue)
                {
                    qb.Append(", DTAR = @DTAR");
                    qb.AddParam("DTAR", dtar.Value, StringDateMode.yyyyMMddHHmmss);
                }

                qb.Append(" where 1 = 1 ");
                qb.AddFilterClause(key);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int CancelAllWorkOrderCommandsNotInFinalStatus(M_PROCKEY procKey, string fstd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!procKey.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, procKey);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_PROCD set FST = @FST, FSTD = @FSTD where IDN = @IDN and KPROC = @KPROC and FST not in ('{MdmCommandStatus.Completed.GetDbValue()}','{MdmCommandStatus.Failed.GetDbValue()}','{MdmCommandStatus.Canceled.GetDbValue()}')");

                qb.AddParam("FST", MdmCommandStatus.Canceled.GetDbValue());
                qb.AddParam("FSTD", NormalizeFSTDValue(fstd));
                qb.AddParam("IDN", procKey.IDN);
                qb.AddParam("KPROC", procKey.KPROC);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }


        public static int CancelIfNotInFinalStatus(M_PROCDKEY key, string fstd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_PROCD set FST = @FST, FSTD = @FSTD where FST not in ('{MdmCommandStatus.Completed.GetDbValue()}','{MdmCommandStatus.Failed.GetDbValue()}','{MdmCommandStatus.Canceled.GetDbValue()}')");
                qb.AddFilterClause(key);
                qb.AddParam("FST", MdmCommandStatus.Canceled.GetDbValue());
                qb.AddParam("FSTD", NormalizeFSTDValue(fstd));

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int CancelIfNotSended(M_PROCDKEY key, string fstd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_PROCD set FST = @NEWFST, FSTD = @FSTD where FST = @FST");
                qb.AddFilterClause(key);
                qb.AddParam("NEWFST", MdmCommandStatus.Canceled.GetDbValue());
                qb.AddParam("FSTD", NormalizeFSTDValue(fstd));
                qb.AddParam("FST", MdmCommandStatus.New.GetDbValue());

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateFailedStatusToNew(M_PROCDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROCD set FST = @STATUSNEW 
                             where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()} and M_PROCD.FST = @FAILED ");

                qb.AddParam("STATUSNEW", MdmCommandStatus.New.GetDbValue());
                qb.AddParam("FAILED", MdmCommandStatus.Failed.GetDbValue());

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}