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
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD
{
    public static partial class M_PROCDADDDB
    {
        public const int BulkUpdateForUndeliverableCommandMaxItems = 1000;

        public static M_PROCDADD Create(M_PROCDADD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.FSTD = NormalizeFSTDValue(item.FSTD);

                qb.Append(
                    @"insert into M_PROCDADD (IDN, KPROC, DKEY, DTR, DKEYL, KSE, FST, FSTD, HESTKT, HESTKTGRP, DTRS, DATRS, DTAR, DATAR, DTOR, DTEX, DATOR, DAT) 
            values (@IDN, @KPROC, @DKEY, @DTR, @DKEYL, @KSE, @FST, @FSTD, @HESTKT, @HESTKTGRP, @DTRS, @DATRS, @DTAR, @DATAR, @DTOR, @DTEX, @DATOR, @DAT)");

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

        private static string NormalizeFSTDValue(string fstd)
        {
            return ORMHelper.NormalizeValue(fstd, 255);
        }

        public static M_PROCDADD Update(M_PROCDADD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                var key = (M_PROCDADDKEY)item;

                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                item.FSTD = NormalizeFSTDValue(item.FSTD);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROCDADD set DKEYL = @DKEYL, KSE = @KSE, FST = @FST, FSTD = @FSTD, HESTKT = @HESTKT, HESTKTGRP = @HESTKTGRP, DTRS = @DTRS, DATRS = @DATRS, DTAR = @DTAR, DATAR = @DATAR, DTOR = @DTOR, DTEX = @DTEX, DATOR = @DATOR, DAT = @DAT, PTAG = @PTAG where 1 = 1 ");

                qb.AddFilterClause(key);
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

        public static int UpdateStatusInfo(M_PROCDADDKEY key, MdmCommandStatus fst, string fstd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                fstd = NormalizeFSTDValue(fstd);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROCDADD set FST = @FST, FSTD = @FSTD where 1 = 1 ");

                qb.AddFilterClause(key);
                qb.AddParam("FST", fst);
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

        public static M_PROCDADD Load(M_PROCDADDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_PROCDADD>();
                qb.AddFilterClause(key);

                var item = qb.Load<M_PROCDADD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        private static string QueryLoadSearchForExtended()
        {
            string query = $@"select M_PROCDADD.IDN, M_PROCDADD.KPROC, M_PROCDADD.DKEY, M_PROCDADD.DTR, M_PROCDADD.DKEYL, M_PROCDADD.KSE, M_PROCDADD.FST, M_PROCDADD.FSTD, M_PROCDADD.HESTKT, M_PROCDADD.HESTKTGRP
            , M_PROCDADD.DTRS, M_PROCDADD.DATRS, M_PROCDADD.DTAR, M_PROCDADD.DATAR, M_PROCDADD.DTOR, M_PROCDADD.DTEX, M_PROCDADD.DATOR, M_PROCDADD.DAT, M_PROCDADD.PTAG
            , M_PROC.REQID, M_PROC.ACTC, M_PROC.KS, M_PROC.DTS, M_PROC.DTE, M_PROC.CODMSE as M_PROC_CODMSE, M_PROC.KSE as M_PROC_KSE, M_PROC.CODUTE, M_PROC.CFLOW, M_PROC.KCAM as M_PROC_KCAM
            , MSE.CODMSE, MSE.IDTLT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL
            from M_PROCDADD
            inner join M_PROC on M_PROCDADD.IDN = M_PROC.IDN and M_PROCDADD.KPROC = M_PROC.KPROC
            left join MSE on MSE.IDN = M_PROCDADD.IDN and MSE.KSE = M_PROCDADD.KSE 
            left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
            where 1=1";

            return query;
        }

        public static M_PROCDADDEx LoadForInternalCommand(M_PROCKEY keyM_Proc, M_PROCDADDKEY keyM_ProcdAdd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!keyM_Proc.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_Proc);

                if (!keyM_ProcdAdd.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_ProcdAdd);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(keyM_ProcdAdd, "M_PROCDADD");

                var item = qb.Load<M_PROCDADDEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, keyM_ProcdAdd);
                throw;
            }
        }

        public static M_PROCDADDEx LoadForInternalCommandHes(M_PROCKEY keyM_Proc, M_PROCDADDKEY keyM_ProcdAdd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!keyM_Proc.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_Proc);

                if (!keyM_ProcdAdd.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyM_ProcdAdd);

                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(keyM_ProcdAdd, "M_PROCDADD");

                var item = qb.Load<M_PROCDADDEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, keyM_ProcdAdd);
                throw;
            }
        }

        public static List<M_PROCDADDEx> Search(TrnModelKeyArrayFilter<M_PROCDADDKEY> keyM_ProcdAdd, TrnModelKeyArrayFilter<M_PROCKEY> keyM_Proc, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmCommandStatus> fst, TrnDateTimeFilter dtrs, TrnDateTimeFilter dtar, TrnDateTimeFilter dtor, TrnStringFilter codute, TrnStringFilter codmse, TrnEnumFilter<MdmServiceKind> ks, TrnStringArrayFilter hesTkt, TrnStringFilter reqId, TrnStringFilter processingMarker, TrnBooleanFilter markedForProcessing, int maxItems, ITrnUnitOfWork uow, bool orderByDtr = false)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(keyM_ProcdAdd, "M_PROCDADD");

                qb.AddFilterClause(dkey, "M_PROCDADD.DKEY");
                qb.AddFilterClause(fst, "M_PROCDADD.FST");
                qb.AddFilterClause(dtrs, StringDateMode.yyyyMMddHHmmss, "M_PROCDADD.DTRS");
                qb.AddFilterClause(dtar, StringDateMode.yyyyMMddHHmmss, "M_PROCDADD.DTAR");
                qb.AddFilterClause(dtor, StringDateMode.yyyyMMddHHmmss, "M_PROCDADD.DTOR");
                qb.AddFilterClause(codute, "M_PROC.CODUTE");
                qb.AddFilterClause(codmse, "MSE.CODMSE");
                qb.AddFilterClause(ks, "M_PROC.KS");
                qb.AddFilterClause(hesTkt, "M_PROCDADD.HESTKT");
                qb.AddFilterClause(reqId, "M_PROC.REQID");

                if (markedForProcessing.IsApplicable() && !processingMarker.IsApplicable())
                {
                    if (markedForProcessing.Value.Value == true)
                    {
                        qb.Append(" and M_PROCDADD.PTAG is not null ");
                    }
                    else
                    {
                        qb.Append(" and M_PROCDADD.PTAG is null ");
                    }
                }

                qb.AddFilterClause(processingMarker, "M_PROCDADD.PTAG");

                if (orderByDtr)
                    qb.Append(" order by DTR asc ");

                qb.ApplyTopClause(maxItems);

                List<M_PROCDADDEx> items = qb.Search<M_PROCDADDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCDADDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PROCDADDEx> SearchForInternalCommandHes(TrnModelKeyArrayFilter<M_PROCKEY> keyM_Proc, TrnEnumFilter<MdmWorkOrderExecutionMode> mode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> workOrderExecutionStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnStringArrayFilter dkey, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended());

                qb.AddFilterClause(keyM_Proc, "M_PROC");
                qb.AddFilterClause(mode, "M_PROC.EXMD");
                qb.AddFilterClause(commandStatus, "M_PROCDADD.FST");
                qb.AddFilterClause(workOrderStatus, "M_PROC.FST");
                qb.AddFilterClause(workOrderExecutionStatus, "M_PROC.FSTP2");
                qb.AddFilterClause(dkey, "M_PROCDADD.DKEY");

                qb.ApplyTopClause(maxItems);

                List<M_PROCDADDEx> items = qb.Search<M_PROCDADDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCDADDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PROCDADDEx> Mark(string marker, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var items = new List<M_PROCDADDEx>();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            items = MarkForSql(marker, workOrderStatus, commandStatus, commandCode, executionMode, maxItems, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }


        public static List<M_PROCDADDEx> MarkToSend(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmCommandStatus> procdStatus, bool loadOnlyNotNullLinkedCommand, TrnModelKeyArrayFilter<M_CAMKEY> camkey, TrnBooleanFilter hasKcam, bool loadExtendedWorkOrderData, int maxItems, ITrnUnitOfWork uow, string companyInternalId = null)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var items = new List<M_PROCDADDEx>();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkToSendForSql(marker, plugin, dkey, procdStatus, loadOnlyNotNullLinkedCommand, camkey, hasKcam, maxItems, qb, companyInternalId);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkToSendForOracle(marker, plugin, dkey, procdStatus, loadOnlyNotNullLinkedCommand, camkey, hasKcam, maxItems, qb, companyInternalId);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                int affectedRows = qb.Execute();

                items = SearchMarkedToSend(marker, loadExtendedWorkOrderData, loadOnlyNotNullLinkedCommand, uow);

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        private static List<M_PROCDADDEx> SearchMarkedToSend(string marker, bool loadExtendedWorkOrderData, bool loadOnlyNotNullLinkedCommand, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string extendedWoDataQuery = loadExtendedWorkOrderData ? ", M_PROC.DAT as M_PROC_DAT" : string.Empty;

                string linkedProcdQuery = loadOnlyNotNullLinkedCommand ? "inner join M_PROCD on M_PROCDADD.IDN = M_PROCD.IDN and M_PROCDADD.KPROC = M_PROCD.KPROC and M_PROCDADD.DKEYL = M_PROCD.DKEY " : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"select M_PROCDADD.IDN, M_PROCDADD.KPROC, M_PROCDADD.DKEY, M_PROCDADD.DTR, M_PROCDADD.DKEYL, M_PROCDADD.KSE, M_PROCDADD.FST, M_PROCDADD.FSTD, M_PROCDADD.HESTKT, M_PROCDADD.HESTKTGRP
            , M_PROCDADD.DTRS, M_PROCDADD.DATRS, M_PROCDADD.DTAR, M_PROCDADD.DATAR, M_PROCDADD.DTOR, M_PROCDADD.DTEX, M_PROCDADD.DATOR, M_PROCDADD.DAT,  M_PROCDADD.PTAG
            , M_PROC.REQID, M_PROC.ACTC, M_PROC.KS, M_PROC.DTS, M_PROC.DTE, M_PROC.CODMSE as M_PROC_CODMSE, M_PROC.KSE as M_PROC_KSE, M_PROC.CODUTE, M_PROC.EXMD as M_PROC_EXMD, M_PROC.CFLOW 
            {extendedWoDataQuery} , M_PROC.KCAM as M_PROC_KCAM, MSE.CODMSE, MSE.IDTLT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL, COALESCE(PLG.KPL, PLGD.KPL) KPL                    
            from M_PROCDADD
            inner join M_PROC on M_PROCDADD.IDN = M_PROC.IDN and M_PROCDADD.KPROC = M_PROC.KPROC 
            {linkedProcdQuery} 
            left join MSE on MSE.IDN = M_PROCDADD.IDN and MSE.KSE = M_PROCDADD.KSE
            left join M_PLGMSE PLG on MSE.IDN = PLG.IDN  and MSE.KSE = PLG.KSE
            left join M_PLG PLGD on M_PROCDADD.IDN = PLGD.IDN and PLGD.FPY = 'X'
            left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
            where M_PROCDADD.PTAG = @PTAG");

                qb.AddParam("PTAG", marker);

                List<M_PROCDADDEx> items = qb.Search<M_PROCDADDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCDADDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int Unmark(List<string> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_PROCDADD set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");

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

                qb.Append($"update M_PROCDADD set PTAG = NULL where PTAG <= '{cleanupTag}' ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int BulkUpdateForProcessedItemsIfAllowed(List<M_PROCDADD_PROCESSED_INFO> m_procdadd_processed_info, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_procdadd_processed_info.Where(x => x.Key.IsValid());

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

        public static int UpdateStatusToFailedIfAllowed(M_PROCKEY keyMproc, string fstd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!keyMproc.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, keyMproc);

                qb = uow.CreateQueryBuilder();

                fstd = NormalizeFSTDValue(fstd);

                qb.Append($@"update M_PROCDADD set FST = 'K', FSTD = @FSTD where M_PROCDADD.FST in ('N','P')");

                qb.AddFilterClause(keyMproc, "M_PROCDADD");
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

        public static int UpdateOutcomeReceivedByTicket(string hestkt, DateTime dtor, string dator, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_PROCDADD set FST = @FST, DTOR = @DTOR, DATOR = @DATOR 
                        where M_PROCDADD.HESTKT = @HESTKT and M_PROCDADD.FST in ('N','P') ");

                qb.AddParam("FST", MdmCommandStatus.Received.GetDbValue());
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

        public static int BulkUpdateForUndeliverableItemsIfAllowed(List<M_PROCDADD_UNDELIVERABLE_INFO> m_proc_undeliverable_info, bool cleanMarker, ITrnUnitOfWork uow)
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

        public static int BulkUpdateForSentItemsIfAllowed(List<M_PROCDADD_SENT_INFO_WITHOUT_RESPONSE> m_proc_SentInfo, bool cleanMarker, ITrnUnitOfWork uow)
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
    }
}
