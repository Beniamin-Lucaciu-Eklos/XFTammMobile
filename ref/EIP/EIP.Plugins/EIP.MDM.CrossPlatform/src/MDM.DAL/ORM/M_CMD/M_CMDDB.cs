using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD
{
    public static partial class M_CMDDB
    {
        public const int BulkUpdateForSentCommandMaxItems = 500;
        public const int BulkUpdateForUndeliveredCommandMaxItems = 500;
        public const int BulkUpdateForUndeliverableCommandMaxItems = 1000;
        public const int BulkUpdateForRejectedCommandMaxItems = 1000;

        public static M_CMD Load(M_CMDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_CMD>();
                qb.AddFilterClause(key);

                M_CMD item = qb.Load<M_CMD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_CMDEx> SearchForWorkOrder(string idn, string kcmd, MdmCommandSource tsrc, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (idn.IsNullOrWhiteSpace() || kcmd.IsNullOrWhiteSpace())
                    throw new TrnDataInvalidKeyException(uow.Resources, idn, kcmd);

                qb = uow.CreateQueryBuilder();

                string query = $"{QueryLoadSearchForExtended(tsrc)} and M_CMD.IDN = {idn.GetParamValue()} and M_CMD.KCMD = {kcmd.GetParamValue()} and M_CMD.TSRC = {tsrc.GetDbValue().GetParamValue()} ";

                qb.Append(query);

                qb.ApplyTopClause(maxItems);

                List<M_CMDEx> items = qb.Search<M_CMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_CMDEx> Search(MdmCommandSource tsrc, TrnModelKeyArrayFilter<M_CMDKEY> keyM_Cmd, TrnModelKeyArrayFilter<M_PROCKEY> keyM_Proc, TrnModelKeyArrayFilter<M_WFOKEY> keyM_Wfo, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmCommandStatus> fst, TrnDateTimeFilter dtrs, TrnDateTimeFilter dtar, TrnDateTimeFilter dtor, TrnStringFilter codute, TrnStringFilter codmse, TrnEnumFilter<MdmServiceKind> ks, TrnStringArrayFilter hesTkt, TrnStringFilter reqId, TrnStringFilter processingMarker, TrnBooleanFilter markedForProcessing, int maxItems, ITrnUnitOfWork uow, bool orderByDtr = false)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtended(tsrc));

                qb.AddFilterClause(keyM_Cmd, "M_CMD");
                qb.AddFilterClause(dkey, "M_CMD.DKEY");
                qb.AddFilterClause(fst, "M_CMD.FST");
                qb.AddFilterClause(dtrs, StringDateMode.yyyyMMddHHmmss, "M_CMD.DTRS");
                qb.AddFilterClause(dtar, StringDateMode.yyyyMMddHHmmss, "M_CMD.DTAR");
                qb.AddFilterClause(dtor, StringDateMode.yyyyMMddHHmmss, "M_CMD.DTOR");

                switch (tsrc)
                {
                    case MdmCommandSource.WorkForceOrder:
                        {
                            qb.AddFilterClause(codute, "M_WFO.CODUTE");
                            qb.AddFilterClause(codmse, "M_WFO.CODMSE");
                            qb.AddFilterClause(ks, "M_WFO.KS");
                            qb.AddFilterClause(keyM_Wfo, "M_WFO");
                        }
                        break;

                    case MdmCommandSource.WorkOrder:
                        {
                            qb.AddFilterClause(codute, "M_PROC.CODUTE");
                            qb.AddFilterClause(codmse, "M_PROC.CODMSE");
                            qb.AddFilterClause(ks, "M_PROC.KS");
                            qb.AddFilterClause(reqId, "M_PROC.REQID");
                            qb.AddFilterClause(keyM_Proc, "M_PROC");
                        }
                        break;
                }

                qb.AddFilterClause(hesTkt, "M_CMD.HESTKT");

                if (markedForProcessing.IsApplicable())
                {
                    if (markedForProcessing.Value.Value == true)
                    {
                        qb.Append(" and M_CMD.PTAG is not null ");
                    }
                    else
                    {
                        qb.Append(" and M_CMD.PTAG is null ");
                    }
                }

                if (orderByDtr)
                    qb.Append(" order by DTR asc ");

                qb.ApplyTopClause(maxItems);

                List<M_CMDEx> items = qb.Search<M_CMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_CMDEx> SearchForInternalCommandHesFromWorkForce(TrnModelKeyArrayFilter<M_WFOKEY> keyM_Wfo, TrnEnumArrayFilter<MdmWorkForceOrderStatus> workForceOrderstatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtendedForM_WFO());

                qb.AddFilterClause(keyM_Wfo, "M_WFO");
                qb.AddFilterClause(workForceOrderstatus, "M_WFO.FST");
                qb.AddFilterClause(commandStatus, "M_CMD.FST");
                qb.AddFilterClause(commandCode, "M_CMD.DKEY");

                if (commandToSent.IsApplicable())
                {
                    if (commandToSent.Value.Value)
                        qb.Append(" and M_CMD.DTRS is null");
                    else
                        qb.Append(" and M_CMD.DTRS is not null");
                }

                qb.Append($@" {M_WFODB.OrderByConditionForProcessing}");

                qb.ApplyTopClause(maxItems);

                List<M_CMDEx> items = qb.Search<M_CMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static List<M_CMDEx> SearchMarkedWorkForceOrderCommandsToSend(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtendedForM_WFO());

                qb.Append("and M_CMD.PTAG = @PTAG ");

                qb.AddParam("PTAG", marker);

                List<M_CMDEx> items = qb.Search<M_CMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_CMDEx> MarkWorkForceOrderCommandToSend(string marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_CMDEx> items = new List<M_CMDEx>();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkWorkForceOrderCommandToSendForSql(marker, maxItems, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkWorkForceOrderCommandToSendForOracle(marker, maxItems, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }               

                int affectedRows = qb.Execute();

                items = SearchMarkedWorkForceOrderCommandsToSend(marker, uow);

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }     

        public static List<M_CMDEx> MarkToSend(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, int maxItems, ITrnUnitOfWork uow, string companyInternalId = null)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_CMDEx> items = new List<M_CMDEx>();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkToSendForSql(marker, plugin, dkey, maxItems, qb, companyInternalId);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkToSendForOracle(marker, plugin, dkey, maxItems, qb, companyInternalId);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }              

                int affectedRows = qb.Execute();

                items = SearchMarkedStandAloneCommandsToSend(marker, uow);

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }       

        private static List<M_CMDEx> SearchMarkedStandAloneCommandsToSend(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                string query = QueryLoadSearchForExtended(MdmCommandSource.Standalone);

                qb.Append(query);

                qb.Append($@" and M_CMD.PTAG = @PTAG");

                qb.AddParam("PTAG", marker);

                List<M_CMDEx> items = qb.Search<M_CMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string QueryLoadSearchForExtended(MdmCommandSource tsrc)
        {
            switch (tsrc)
            {
                case MdmCommandSource.WorkForceOrder:
                    return QueryLoadSearchForExtendedForM_WFO();

                case MdmCommandSource.Standalone:
                    return QueryLoadSearchForExtendedForM_SCMD();

                default:
                    return null;
            }
        }

        private static string QueryLoadSearchForExtendedForM_WFO()
        {
            string query = $@"select M_CMD.IDN, M_CMD.KCMD, M_CMD.DKEY, M_CMD.TSRC, M_CMD.KSE, M_CMD.FST, M_CMD.FSTD, M_CMD.HESTKT, M_CMD.HESTKTGRP
                    , M_CMD.DTRS, M_CMD.DATRS, M_CMD.DTAR, M_CMD.DATAR, M_CMD.DTOR, M_CMD.DTEX, M_CMD.DATOR, M_CMD.DAT, M_CMD.DTR, M_CMD.PTAG, M_CMD.FPY
                    , M_WFO.EXTID as EXTID, M_WFO.ACTC as ACTC, M_WFO.KS as KS, M_WFO.DTC as DTS, M_WFO.DTE as DTE, M_WFO.CODMSE as CODMSE, M_WFO.CODUTE as CODUTE 
                    from M_CMD
                    inner join M_WFO on M_WFO.IDN = M_CMD.IDN and M_CMD.KCMD = M_WFO.KWFO and M_CMD.TSRC = {MdmCommandSource.WorkForceOrder.GetDbValue().GetParamValue()}
                    where 1=1";

            return query;
        }

        private static string QueryLoadSearchForExtendedForM_SCMD()
        {
            string query = $@"select M_CMD.IDN, M_CMD.KCMD, M_CMD.DKEY, M_CMD.TSRC, M_CMD.KSE, M_CMD.FST, M_CMD.FSTD, M_CMD.HESTKT, M_CMD.HESTKTGRP
                    , M_CMD.DTRS, M_CMD.DATRS, M_CMD.DTAR, M_CMD.DATAR, M_CMD.DTOR, M_CMD.DTEX, M_CMD.DATOR, M_CMD.DAT, M_CMD.DTR, M_CMD.PTAG, M_CMD.FPY
                    , M_SCMD.REQID as REQID, M_SCMD.KS as KS, M_SCMD.DTS as DTS, M_SCMD.DTE as DTE, M_SCMD.TID as TID, M_SCMD.TKEY as TKEY, M_SCMD.CODUTE as CODUTE, MSE.CODMSE,
                    MSE.IDTLT, COALESCE(XLUT.DL, MSE.PRT) as PROTOCOL, COALESCE(PLG.KPL, PLGD.KPL) KPL  
                    from M_CMD
                    inner join M_SCMD on M_CMD.IDN = M_SCMD.IDN and M_CMD.KCMD = M_SCMD.KSCMD and M_CMD.TSRC = {MdmCommandSource.Standalone.GetDbValue().GetParamValue()} 
                    left join MSE on MSE.IDN = M_CMD.IDN and MSE.KSE = M_CMD.KSE 
                    left join M_PLGMSE PLG on MSE.IDN = PLG.IDN  and MSE.KSE = PLG.KSE 
                    left join M_PLG PLGD on M_CMD.IDN = PLGD.IDN and PLGD.FPY = 'X' 
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    where 1=1";

            return query;
        }

        private static void Normalize(M_CMD item, ITrnQueryBuilder qb)
        {
            switch (item.TSRC)
            {
                case MdmCommandSource.Standalone:
                    if (item.KCMD.IsNullOrWhiteSpace())
                        item.KCMD = qb.NewId(x => x.Idn(item.IDN).Sequence("M_CMD").Size(6));
                    break;
                default:
                    break;
            }

            if (!item.DTR.HasValue)
                item.DTR = DateTime.Now;

            if (!item.FSTD.IsNullOrWhiteSpace() && item.FSTD.Length > 255)
                item.FSTD = item.FSTD.Substring(0, 252) + "...";
        }

        public static M_CMD Create(M_CMD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                Normalize(item, qb);

                qb.Append(
                    @"insert into M_CMD (IDN, KCMD, DKEY, TSRC, KSE, FST, FSTD, HESTKT, HESTKTGRP, DTRS, DATRS, DTAR, DATAR, DTOR, DTEX, DATOR, DTR, DAT, FPY) 
                    values (@IDN, @KCMD, @DKEY, @TSRC, @KSE, @FST, @FSTD, @HESTKT, @HESTKTGRP, @DTRS, @DATRS, @DTAR, @DATAR, @DTOR, @DTEX, @DATOR, @DTR, @DAT, @FPY)");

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

        public static int BulkCreate(List<M_CMD> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkInsertForSql(items, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkInsertForOracle(items, qb);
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

        public static M_CMD Update(M_CMD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item, qb);

                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" update M_CMD set KSE = @KSE, FST = @FST, FSTD = @FSTD, HESTKT = @HESTKT, HESTKTGRP = @HESTKTGRP, DTRS = @DTRS, DATRS = @DATRS, DTAR = @DTAR, DATAR = @DATAR, DTOR = @DTOR, DTEX = @DTEX, DATOR = @DATOR, DAT = @DAT, DTR = @DTR, PTAG = @PTAG, FPY = @FPY where IDN = {item.IDN.GetParamValue()} and KCMD = {item.KCMD.GetParamValue()} and DKEY = {item.DKEY.GetParamValue()} and TSRC = {item.TSRC.GetDbValue().GetParamValue()} ");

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

        public static int Delete(M_CMDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_CMD where IDN = @IDN and KCMD = @KCMD and DKEY = @DKEY and TSRC = @TSRC");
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

        public static List<M_CMD> MarkForProcessing(string marker, TrnEnumArrayFilter<MdmCommandStatus> fst, TrnEnumArrayFilter<MdmCommandSource> tsrc, TrnStringArrayFilter dkey, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_CMD> items = new List<M_CMD>();
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkForProcessingForSql(marker, qb, maxItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkForProcessingForOracle(marker, qb, maxItems);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }              

                qb.AddFilterClause(fst, "FST");
                qb.AddFilterClause(dkey, "DKEY");
                qb.AddFilterClause(tsrc, "TSRC");

                items = qb.ExecuteWithOutput<M_CMD>();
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

                qb.Append($"update M_CMD set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");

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

                qb.Append($"update M_CMD set PTAG = NULL where PTAG <= '{cleanupTag}' ");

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

                qb.Append("update M_CMD set FST = @FST ");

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

                qb.Append(" where M_CMD.HESTKT = @HESTKT ");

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

        public static int UpdateOutcomeReceivedByTicket(string hestkt, DateTime dtor, string dator, ITrnUnitOfWork uow, TrnStringArrayFilter commandCode = null)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_CMD set FST = 'R', DTOR = @DTOR, DATOR = @DATOR 
                                where M_CMD.HESTKT = @HESTKT and M_CMD.FST in ('N','P') ");

                qb.AddParam("HESTKT", hestkt);
                qb.AddParam("DTOR", dtor.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                qb.AddParam("DATOR", dator);
                qb.AddFilterClause(commandCode, "M_CMD.DKEY");

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateOutcomeReceivedIfAllowed(M_CMDKEY key, DateTime dtor, string dator, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_CMD set FST = 'R', FSTD = null, DTOR = @DTOR, DATOR = @DATOR 
                                where IDN = {key.IDN.GetParamValue()} and KCMD = {key.KCMD.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()} and TSRC = {key.TSRC.GetDbValue().GetParamValue()} and M_CMD.FST in ('N','P') ");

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

        public static int ForceUpdateOutcomeReceived(M_CMDKEY key, DateTime dtor, string dator, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_CMD set FST = 'R', FSTD = null, DTOR = @DTOR, DATOR = @DATOR 
                                where IDN = {key.IDN.GetParamValue()} and KCMD = {key.KCMD.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()} and TSRC = {key.TSRC.GetDbValue().GetParamValue()} ");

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

        public static int BulkUpdateForProcessedItemsIfAllowed(List<M_CMD_PROCESSED_INFO> m_procd_processed_info, ITrnUnitOfWork uow)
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

        public static int BulkUpdateForSentItemsIfAllowed(List<M_CMD_SENT_INFO_WITHOUT_RESPONSE> m_cmd_SentInfo, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_cmd_SentInfo.Where(x => x.Key.IsValid());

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

                qb.Append("update M_CMD set FST = 'K' ");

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

                qb.Append(" where M_CMD.FST in ('N','P') ");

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

        public static int BulkUpdateForRejectedItemsIfAllowed(List<M_CMD_REJECTED_INFO> m_proc_RejectedInfo, bool cleanMarker, ITrnUnitOfWork uow)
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
                        {
                            BuildBulkUpdateForRejectedItemsIfAllowedForSql(cleanMarker, qb, validItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkUpdateForRejectedItemsIfAllowedForOracle(cleanMarker, qb, validItems);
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

        public static int BulkUpdateForAcceptedItemsIfAllowed(List<M_CMD_ACCEPTED_INFO> m_proc_AcceptedInfo, ITrnUnitOfWork uow)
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
                        {
                            BuildBulkUpdateForAcceptedItemsIfAllowedForSql(qb, validItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkUpdateForAcceptedItemsIfAllowedForOracle(qb, validItems);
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

        public static int UpdateDeviceInfo(M_CMDKEY key, string kse, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_CMD set KSE = @KSE 
                                where IDN = {key.IDN.GetParamValue()} and KCMD = {key.KCMD.GetParamValue()} and DKEY = {key.DKEY.GetParamValue()} and TSRC = {key.TSRC.GetDbValue().GetParamValue()} ");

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

        public static List<M_CMDEx> SearchForInternalCommandHesFromStandAlone(TrnEnumArrayFilter<MdmStandAloneCommandStatus> standAloneCommandStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(QueryLoadSearchForExtendedForM_SCMD());

                qb.AddFilterClause(standAloneCommandStatus, "M_SCMD.FST");
                qb.AddFilterClause(commandStatus, "M_CMD.FST");
                qb.AddFilterClause(commandCode, "M_CMD.DKEY");

                if (commandToSent.IsApplicable())
                {
                    if (commandToSent.Value.Value)
                        qb.Append(" and M_CMD.DTRS is null");
                    else
                        qb.Append(" and M_CMD.DTRS is not null");
                }

                qb.ApplyTopClause(maxItems);

                List<M_CMDEx> items = qb.Search<M_CMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string NormalizeFSTDValue(string fstd)
        {
            return ORMHelper.NormalizeValue(fstd, 255);
        }

        public static int BulkUpdateForSentItemsIfAllowed(List<M_CMD_SENT_INFO> m_cmd_sent_info, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_cmd_sent_info.Where(x => x.Key.IsValid()).ToList();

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

        public static int BulkUpdateForUndeliveredItemsIfAllowed(List<M_CMD_UNDELIVERED_INFO> m_cmd_undelivered_info, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_cmd_undelivered_info.Where(x => x.Key.IsValid()).ToList();

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkUpdateForUndeliveredItemsIfAllowedForSql(cleanMarker, qb, validItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkUpdateForUndeliveredItemsIfAllowedForOracle(cleanMarker, qb, validItems);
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

        public static int BulkUpdateForUndeliverableItemsIfAllowed(List<M_CMD_UNDELIVERABLE_INFO> m_cmd_undeliverable_info, bool cleanMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_cmd_undeliverable_info.Where(x => x.Key.IsValid()).ToList();

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkUpdateForUndeliverableItemsIfAllowedForSql(cleanMarker, qb, validItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkUpdateForUndeliverableItemsIfAllowedForOracle(cleanMarker, qb, validItems);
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