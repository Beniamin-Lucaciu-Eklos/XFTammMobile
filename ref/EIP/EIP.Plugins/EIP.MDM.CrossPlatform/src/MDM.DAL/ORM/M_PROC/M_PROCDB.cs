using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC
{
    public static partial class M_PROCDB
    {
        public static M_PROCEx Load(M_PROCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                List<M_PROCEx> procExItems = Search(new TrnModelKeyArrayFilter<M_PROCKEY>(key, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                if (procExItems == null || procExItems.Count == 0)
                    return null;

                return procExItems.First();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_PROCEx LoadForExtended(M_PROCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                List<M_PROCEx> procExItems = SearchForExtended(new TrnModelKeyArrayFilter<M_PROCKEY>(key, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                if (procExItems == null || procExItems.Count == 0)
                    return null;

                return procExItems.First();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_PROCEx> Search(TrnModelKeyArrayFilter<M_PROCKEY> key, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter deviceSerialNumber, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmWorkOrderStatus> status, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> requestMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> executionMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> communicationMacroPhaseStatus, TrnStringArrayFilter requestId, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringFilter processingMarker, TrnModelKeyArrayFilter<SINFOKEY> idn, TrnStringFilter kCam, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select M_PROC.*, SINFO.DNE1, SINFO.IDNEX
                        from M_PROC
                        inner join SINFO on SINFO.IDN = M_PROC.IDN
		                where 1=1");

                qb.AddFilterClause(key, "M_PROC");
                qb.AddFilterClause(supplyPointCode, "M_PROC.CODUTE");
                qb.AddFilterClause(deviceSerialNumber, "M_PROC.CODMSE");
                qb.AddFilterClause(service, "M_PROC.KS");
                qb.AddFilterClause(status, "M_PROC.FST");
                qb.AddFilterClause(requestId, "M_PROC.REQID");
                qb.AddFilterClause(kCam, "M_PROC.KCAM");
                qb.AddFilterClause(dueDate, StringDateMode.yyyyMMddHHmmss, "M_PROC.DTE");
                qb.AddFilterClause(startDate, StringDateMode.yyyyMMddHHmmss, "M_PROC.DTS");
                qb.AddFilterClause(executionMode, "M_PROC.EXMD");
                qb.AddFilterClause(erpCode, "M_PROC.SRC");
                qb.AddFilterClause(requestMacroPhaseStatus, "M_PROC.FSTP1");
                qb.AddFilterClause(executionMacroPhaseStatus, "M_PROC.FSTP2");
                qb.AddFilterClause(communicationMacroPhaseStatus, "M_PROC.FSTP3");
                qb.AddFilterClause(code, "M_PROC.ACTC");
                qb.AddFilterClause(processingMarker, "M_PROC.PTAG");

                if (!key.IsApplicable())
                    qb.AddFilterClause(idn, "M_PROC");

                qb.ApplyTopClause(maxItems);

                List<M_PROCEx> items = qb.Search<M_PROCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PROCEx> SearchForExtended(TrnModelKeyArrayFilter<M_PROCKEY> key, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter deviceSerialNumber, TrnStringArrayFilter deviceBrand, TrnStringArrayFilter deviceModel, TrnStringArrayFilter deviceHesProtocol, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmWorkOrderStatus> status, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> requestMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> executionMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> communicationMacroPhaseStatus, TrnStringArrayFilter requestId, TrnStringFilter externalId, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringFilter processingMarker, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter kCam, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                bool joinMse = deviceBrand.IsApplicable() || deviceModel.IsApplicable();
                bool joinXlut = deviceHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildSearchForExtendedForSql(key, supplyPointCode, deviceSerialNumber, deviceBrand, deviceModel, deviceHesProtocol, service, status, requestMacroPhaseStatus, executionMacroPhaseStatus, communicationMacroPhaseStatus, requestId, externalId, startDate, dueDate, executionMode, erpCode, code, processingMarker, keySinfo, kCam, maxItems, qb, joinMse, joinXlut);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildSearchForExtendedForOracle(key, supplyPointCode, deviceSerialNumber, deviceBrand, deviceModel, deviceHesProtocol, service, status, requestMacroPhaseStatus, executionMacroPhaseStatus, communicationMacroPhaseStatus, requestId, externalId, startDate, dueDate, executionMode, erpCode, code, processingMarker, keySinfo, kCam, maxItems, qb, joinMse, joinXlut);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                List<M_PROCEx> items = qb.Search<M_PROCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PROCEx> SearchForWeb(TrnModelKeyArrayFilter<M_PROCKEY> key, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter deviceSerialNumber, TrnStringArrayFilter deviceBrand, TrnStringArrayFilter deviceModel, TrnStringArrayFilter deviceHesProtocolCode, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmWorkOrderStatus> status, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> requestMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> executionMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> communicationMacroPhaseStatus, TrnStringArrayFilter requestId, TrnStringFilter externalId, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringFilter processingMarker, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter kCam, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                bool joinMse = deviceBrand.IsApplicable() || deviceModel.IsApplicable();
                bool joinXlut = deviceHesProtocolCode.IsApplicable();

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildSearchForWebForSql(key, supplyPointCode, deviceSerialNumber, deviceBrand, deviceModel, deviceHesProtocolCode, service, status, requestMacroPhaseStatus, executionMacroPhaseStatus, communicationMacroPhaseStatus, requestId, externalId, startDate, dueDate, executionMode, erpCode, code, processingMarker, keySinfo, kCam, qb, joinMse, joinXlut);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildSearchForWebForOracle(key, supplyPointCode, deviceSerialNumber, deviceBrand, deviceModel, deviceHesProtocolCode, service, status, requestMacroPhaseStatus, executionMacroPhaseStatus, communicationMacroPhaseStatus, requestId, externalId, startDate, dueDate, executionMode, erpCode, code, processingMarker, keySinfo, kCam, qb, joinMse, joinXlut);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.ApplyTopClause(maxItems);

                List<M_PROCEx> items = qb.Search<M_PROCEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PROCEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string NormalizeFSTDValue(string fstd)
        {
            return ORMHelper.NormalizeValue(fstd, 255);
        }

        private static string NormalizeUPSValue(string ups)
        {
            return ORMHelper.NormalizeValue(ups, 16);
        }

        private static void Normalize(M_PROC item)
        {
            item.FSTD = NormalizeFSTDValue(item.FSTD);

            if (item.UPS.IsNullOrWhiteSpace())
                item.UPS = MdmConstants.MdmOperatorDescription;

            item.UPS = NormalizeUPSValue(item.UPS);

            if (item.UPD == null)
                item.UPD = DateTime.Now;
        }

        public static M_PROC Create(M_PROC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                item.KPROC = qb.NewId(x => x.Idn(item.IDN).Sequence("M_PROC").Size(6));

                qb.Append(
                    @"insert into M_PROC (IDN, KPROC, REQID, REQIDL, KCAM, EXTREF, EXTCODE, EXMD, SRC, ACTC, CODUTE, KUT, CODMSE, KSE, KS, DTS, DTE, DTF, PRTY, FST, FSTD, ODDS, FSTP1, FSTP2, FSTP3, DAT, UCD, UPS, UPD, CFLOW) 
                    values (@IDN, @KPROC, @REQID, @REQIDL, @KCAM, @EXTREF, @EXTCODE, @EXMD, @SRC, @ACTC, @CODUTE, @KUT, @CODMSE, @KSE, @KS, @DTS, @DTE, @DTF, @PRTY, @FST, @FSTD, @ODDS, @FSTP1, @FSTP2, @FSTP3, @DAT, @UCD, @UPS, @UPD, @CFLOW)");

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

        public static M_PROC Update(M_PROC item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROC set REQID = @REQID, REQIDL = @REQIDL, KCAM = @KCAM, EXTREF = @EXTREF, EXTCODE = @EXTCODE, EXMD = @EXMD, SRC = @SRC, ACTC = @ACTC, CODUTE = @CODUTE, KUT = @KUT, CODMSE = @CODMSE, KSE = @KSE, KS = @KS, DTS = @DTS, DTE = @DTE, DTF = @DTF, PRTY = @PRTY, FST = @FST, FSTD = @FSTD, FSTP1 = @FSTP1, FSTP2 = @FSTP2, FSTP3 = @FSTP3, DAT = @DAT, ODDS = @ODDS, UCD = @UCD, UPS = @UPS, UPD = @UPD, PTAG = @PTAG, CFLOW = @CFLOW where IDN = {item.IDN.GetParamValue()} and KPROC = {item.KPROC.GetParamValue()}");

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

        public static int UpdateDat(M_PROCKEY key, string dat, DateTime upd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROC set DAT = @DAT, UPD = @UPD where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()}");

                qb.AddParam("DAT", dat);
                qb.AddParam("UPD", upd.GetDbValue(StringDateMode.yyyyMMddHHmmss));

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateForDueDateWorkForceOrderRecalculationStrategy(M_PROCKEY key, MdmWorkOrderStatus fst, MdmWorkOrderMacroPhaseStatus fstp2, MdmWorkOrderMacroPhaseStatus fstp3, DateTime dte, string dat, DateTime upd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROC set DTF = null, FSTD = null, FST = @FST, FSTP2 = @FSTP2, FSTP3 = @FSTP3, DTE = @DTE, DAT = @DAT, UPD = @UPD where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()}");

                qb.AddParam("FST", fst);
                qb.AddParam("FSTP2", fstp2);
                qb.AddParam("FSTP3", fstp3);
                qb.AddParam("DAT", dat);
                qb.AddParam("DTE", dte.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                qb.AddParam("UPD", upd.GetDbValue(StringDateMode.yyyyMMddHHmmss));

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateStatusInfo(M_PROCKEY key, MdmWorkOrderStatus fst, MdmWorkOrderMacroPhaseStatus fstp1, MdmWorkOrderMacroPhaseStatus fstp2, MdmWorkOrderMacroPhaseStatus fstp3, DateTime upd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_PROC set FST = @FST, FSTP1 = @FSTP1, FSTP2 = @FSTP2, FSTP3 = @FSTP3, UPD = @UPD where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()}");

                qb.AddParam("FST", fst);
                qb.AddParam("FSTP1", fstp1);
                qb.AddParam("FSTP2", fstp2);
                qb.AddParam("FSTP3", fstp3);
                qb.AddParam("UPD", upd.GetDbValue(StringDateMode.yyyyMMddHHmmss));

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int BulkUpdateForSentItemsIfAllowed(List<M_PROC_SENT_NOTIFICATION_OUTCOME> m_procd_sent_notification_outcome, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_procd_sent_notification_outcome.Where(x => x.Key.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkUpdateForSentItemsIfAllowedForSql(qb, validItems);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkUpdateForSentItemsIfAllowedForOracle(qb, validItems);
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

        //
        public static int BulkUpdateForStatusInfo(List<M_PROC_STATUS_INFO> m_proc_status_info, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_proc_status_info.Where(x => x.Key.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                string queryHeader = "update M_PROC_TO_UPDATE set M_PROC_TO_UPDATE.FST = M_PROC_ITEMS.FST, " +
                    "M_PROC_TO_UPDATE.FSTP1 = M_PROC_ITEMS.FSTP1," +
                    "M_PROC_TO_UPDATE.FSTP2 = M_PROC_ITEMS.FSTP2," +
                    "M_PROC_TO_UPDATE.FSTP3 = M_PROC_ITEMS.FSTP3," +
                    "M_PROC_TO_UPDATE.FSTD = M_PROC_ITEMS.FSTD," +
                    "M_PROC_TO_UPDATE.DTF = M_PROC_ITEMS.DTF," +
                    "M_PROC_TO_UPDATE.UPS = M_PROC_ITEMS.UPS," +
                    "M_PROC_TO_UPDATE.UPD = M_PROC_ITEMS.UPD" +
                    " from M_PROC as M_PROC_TO_UPDATE" +
                    $" inner join (";

                qb.Append(queryHeader);

                for (int i = 0; i < validItems.Count(); i++)
                {
                    var item = validItems.ElementAt(i);

                    string fstd = item.FSTD ?? string.Empty;
                    if (!fstd.IsNullOrWhiteSpace() && fstd.Length > 255)
                        fstd = fstd.Substring(0, 252) + "...";

                    string querySelect = $"SELECT {item.Key.IDN.GetParamValue()} as IDN," +
                    $"{item.Key.KPROC.GetParamValue()} as KPROC," +
                    $"{item.FST.GetDbValue().GetParamValue()} as FST," +
                    $"{item.FSTP1.GetDbValue().GetParamValue()} as FSTP1," +
                    $"{item.FSTP2.GetDbValue().GetParamValue()} as FSTP2," +
                    $"{item.FSTP3.GetDbValue().GetParamValue()} as FSTP3," +
                    $"{item.DTF.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTF," +
                    $"{item.UPD.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as UPD," +
                    $"{item.UPS.GetParamValue()} as UPS," +
                    $"@FSTD{i} as FSTD";

                    qb.Append(querySelect);
                    qb.AddParam($"FSTD{i}", fstd);

                    if (i < validItems.Count() - 1)
                        qb.Append(" union all ");
                }

                string queryFooter = ") as M_PROC_ITEMS" +
                    " on M_PROC_TO_UPDATE.IDN = M_PROC_ITEMS.IDN and M_PROC_TO_UPDATE.KPROC = M_PROC_ITEMS.KPROC";

                qb.Append(queryFooter);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_PROCEx> MarkForProcessing(string marker, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmWorkOrderStatus> status, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> requestStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> executionStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> communicationPhaseStatus, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnStringFilter kcam, IEnumerable<string> flowValues, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        return MarkForProcessingForSql(executionMode, code, erpCode, status, requestStatus, executionStatus, communicationPhaseStatus, startDate, dueDate, kcam, marker, flowValues, maxItems, qb);

                    case TrnDatabaseKind.Oracle:
                        return BuildMarkForProcessingForOracle(executionMode, code, erpCode, status, requestStatus, executionStatus, communicationPhaseStatus, startDate, dueDate, kcam, marker, flowValues, maxItems, qb);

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

        public static List<M_PROCEx> MarkWorkOrdersInProgressHaveAllCommandsCompleted(string marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        return MarkWorkOrdersInProgressHaveAllCommandsCompletedForSql(marker, maxItems, qb);

                    case TrnDatabaseKind.Oracle:
                        return MarkWorkOrdersInProgressHaveAllCommandsCompletedForOracle(marker, maxItems, qb);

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

        public static List<M_PROCEx> MarkWorkOrdersWithoutProcd(string marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        return MarkWorkOrdersWithoutProcdForSql(marker, maxItems, qb);

                    case TrnDatabaseKind.Oracle:
                        return MarkWorkOrdersWithoutProcdForOracle(marker, maxItems, qb);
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

        public static int MarkKutKseForNewMDMMWorkOrders(string marker, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMarkKutKseForNewMDMMWorkOrdersForSql(marker, maxItems, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMarkKutKseForNewMDMMWorkOrdersForOracle(marker, maxItems, qb);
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

        public static int Unmark(List<string> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($"update M_PROC set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");
                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(string cleanupMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_PROC set PTAG = NULL where PTAG <= '{cleanupMarker}' ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveMarkedMDMMWorkOrdersValidation(string maker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb = uow.CreateQueryBuilder();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            MassiveMarkedMDMMWorkOrdersValidationForSql(maker, qb, dtNow);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            MassiveMarkedMDMMWorkOrdersValidationForOracle(maker, qb, dtNow);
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

        public static int MassiveUpdateKutKseForNewMDMMWorkOrders(string marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            MassiveUpdateKutKseForNewMDMMWorkOrdersForSql(marker, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            MassiveUpdateKutKseForNewMDMMWorkOrdersForOracle(marker, qb);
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

        [Obsolete]
        public static int TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnModelKeyArrayFilter<M_CAMKEY> keyMCam, ITrnUnitOfWork uow)
        {
            return TerranovaMassiveWorkOrdersSupplyPointMeterValidation(true, code, keyMCam, uow);
        }

        [Obsolete]
        public static int TerranovaMassiveWorkOrdersSupplyPointValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnModelKeyArrayFilter<M_CAMKEY> keyMCam, ITrnUnitOfWork uow)
        {
            return TerranovaMassiveWorkOrdersSupplyPointMeterValidation(false, code, keyMCam, uow);
        }

        [Obsolete]
        private static int TerranovaMassiveWorkOrdersSupplyPointMeterValidation(bool applyKSEValidation, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnModelKeyArrayFilter<M_CAMKEY> keyMCam, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb = uow.CreateQueryBuilder();

                string validConditions = "UTE.KUT is not null";
                string whereConditions = "M_PROC.KUT is null";
                string dmofCondition = string.Empty;

                if (applyKSEValidation)
                {
                    validConditions += " and MMU.KSE is not null";
                    whereConditions += " and M_PROC.KSE is null";
                    dmofCondition = "and MMU.DMOF = '99999999'";
                }

                qb.Append($@" update M_PROC_TO_UPDATE set M_PROC_TO_UPDATE.KUT = UTE.KUT, M_PROC_TO_UPDATE.KSE = MMU.KSE, M_PROC_TO_UPDATE.FST = (case when ({validConditions}) then 'N' else 'K' end)
            , M_PROC_TO_UPDATE.UPD = '{dtNow}'
            , M_PROC_TO_UPDATE.FSTD = (case when ({validConditions}) then M_PROC_TO_UPDATE.FSTD else 'V|Missing supply point or device' end)
            , M_PROC_TO_UPDATE.DTF = (case when ({validConditions}) then M_PROC_TO_UPDATE.DTF else '{dtNow}' end)
            , M_PROC_TO_UPDATE.FSTP1 = (case when ({validConditions}) then 'O' else 'K' end)
            , M_PROC_TO_UPDATE.FSTP3 = (case when ({validConditions}) then 'C' else (case when (M_PROC_TO_UPDATE.SRC <> '{MdmErpCode.Tamm}') then 'N' else 'C' end) end)
            from M_PROC
                inner join M_PROC M_PROC_TO_UPDATE on M_PROC_TO_UPDATE.IDN = M_PROC.IDN and M_PROC_TO_UPDATE.KPROC = M_PROC.KPROC 
                left join UTE on UTE.IDN = M_PROC.IDN and M_PROC.KS = UTE.KS and UTE.CODUTE = M_PROC.CODUTE 
                left join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT {dmofCondition} AND MMU.CODMSE = M_PROC.CODMSE 
            where M_PROC.FST = 'N' and  M_PROC.FSTP1 = 'N' and M_PROC.SRC in ('{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}','{MdmErpCode.Tamm}') and {whereConditions} ");

                if (keyMCam.IsApplicable())
                    qb.AddFilterClause(keyMCam, "M_PROC");
                else
                    qb.Append(" and M_PROC.KCAM is not null");

                qb.AddFilterClause(code, "M_PROC.ACTC");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, TrnModelKeyArrayFilter<M_CAMKEY> keyMcam, int maxItems, ITrnUnitOfWork uow)
        {
            return TerranovaMassiveWorkOrdersSupplyPointMeterValidation(workOrderCode, keyMcam, true, maxItems, uow);
        }

        public static int TerranovaMassiveWorkOrdersSupplyPointValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, TrnModelKeyArrayFilter<M_CAMKEY> keyMcam, int maxItems, ITrnUnitOfWork uow)
        {
            return TerranovaMassiveWorkOrdersSupplyPointMeterValidation(workOrderCode, keyMcam, false, maxItems, uow);
        }

        private static int TerranovaMassiveWorkOrdersSupplyPointMeterValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, TrnModelKeyArrayFilter<M_CAMKEY> keyMcam, bool applyKSEValidation, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb = uow.CreateQueryBuilder();

                string validConditions = "UTE.KUT is not null";
                string dmofCondition = string.Empty;
                string secondLevelValidationConditions = "(case when (M_PROC_TO_UPDATE.ACTC = 'DRE' and M_PROC_TO_UPDATE.EXMD = 'R' and M_PROC_TO_UPDATE.KCAM is not null) then 'P' else 'O' end)";

                if (applyKSEValidation)
                {
                    validConditions += " and MMU.KSE is not null";
                    dmofCondition = "and MMU.DMOF = '99999999'";
                }

                qb.Append($@" update {queryMaxItems} M_PROC_TO_UPDATE 
                    set M_PROC_TO_UPDATE.KUT = UTE.KUT, M_PROC_TO_UPDATE.KSE = MMU.KSE, M_PROC_TO_UPDATE.FST = (case when ({validConditions}) then 'N' else 'K' end)
                    , M_PROC_TO_UPDATE.UPD = '{dtNow}'
                    , M_PROC_TO_UPDATE.FSTD = (case when ({validConditions}) then M_PROC_TO_UPDATE.FSTD else 'V|Missing supply point or device' end)
                    , M_PROC_TO_UPDATE.DTF = (case when ({validConditions}) then M_PROC_TO_UPDATE.DTF else '{dtNow}' end)
                    , M_PROC_TO_UPDATE.FSTP1 = (case when ({validConditions}) then {secondLevelValidationConditions} else 'K' end)
                    , M_PROC_TO_UPDATE.FSTP3 = (case when ({validConditions}) then 'C' else (case when (M_PROC_TO_UPDATE.SRC <> '{MdmErpCode.Tamm}' OR (M_PROC_TO_UPDATE.SRC = '{MdmErpCode.Tamm}' and M_PROC_TO_UPDATE.CFLOW = '{M_PROCConstants.CFLOW_Reti}')) then 'N' else 'C' end) end)  
                    from M_PROC
                        inner join M_PROC M_PROC_TO_UPDATE on M_PROC_TO_UPDATE.IDN = M_PROC.IDN and M_PROC_TO_UPDATE.KPROC = M_PROC.KPROC 
                        left join UTE on UTE.IDN = M_PROC.IDN and M_PROC.KS = UTE.KS and UTE.CODUTE = M_PROC.CODUTE 
                        left join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT {dmofCondition} AND MMU.CODMSE = M_PROC.CODMSE 
                    where M_PROC.FST = @FST and M_PROC.FSTP1 = @FSTP1 ");

                qb.AddParam("FST", MdmWorkOrderStatus.New.GetDbValue());
                qb.AddParam("FSTP1", MdmWorkOrderMacroPhaseStatus.New.GetDbValue());

                if (keyMcam.IsApplicable())
                    qb.AddFilterClause(keyMcam, "M_PROC");
                else
                    qb.Append(" and M_PROC.KCAM is not null");

                qb.AddFilterClause(workOrderCode, "M_PROC.ACTC");
                qb.AddFilterClause(new TrnStringArrayFilter(MdmErpCode.TerranovaReadings, MdmErpCode.TerranovaWorkForce, MdmErpCode.Tamm), "M_PROC.SRC");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatus(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatusForSql(maxItems, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatusForOracle(maxItems, qb);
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

        public static int MassiveUpdateOfStandardMassiveWorkOrderExecutionStatusByCommandsStatus(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_PROC set FSTP2 = 'P',
                    UPD = {dtNow},
                    UPS = 'MDM' 
	                from M_PROC
	                inner join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC and M_PROCD.FST in ('P', 'R')
	                where 
                    M_PROC.FST = 'P' and 
                    M_PROC.FSTP1 = 'O' and 
                    M_PROC.FSTP2 = 'N' and 
                    M_PROC.SRC in ('{MdmErpCode.Tamm}','{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and 
                    M_PROC.ACTC <> 'DRE' and 
                    M_PROC.KCAM is not null");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrder(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrderForSql(maxItems, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrderForOracle(maxItems, qb);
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

        public static int MassiveUpdateOfExpiredStandardMassiveWorkOrder(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtThreshould = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_PROC set 
                    FSTP2 = (case when FSTP2 in ('N', 'P') then 'K' else FSTP2 end), 
                    FSTP3 = (case when ((SRC = '{MdmErpCode.Tamm}' and CFLOW is null) or (SRC <> '{MdmErpCode.Tamm}' and CFLOW is null and EXMD = 'W')) then FSTP3 else 'N' end),
                    FST = (case when FSTP2 in ('N', 'P') then 'K' else FSTP2 end),
                    UPD = {dtNow},
                    UPS = 'MDM',
                    DTF = (case when (SRC = '{MdmErpCode.Tamm}' or (SRC <> '{MdmErpCode.Tamm}' and EXMD = 'W')) then {dtNow} else DTF end),
                    FSTD = (case when FSTD is null or len(FSTD) < 3 then 'E|' else 'E|' + substring(FSTD, 3, (len(FSTD) - 2)) end) 
                    from M_PROC 
	                where 
                    FST in ('N', 'P') and 
                    FSTP1 = 'O' and 
                    FSTP3 = 'C' and 
                    SRC in ('{MdmErpCode.Tamm}','{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and                     
                    DTE <= '{dtThreshould}' and 
                    EXMD in ('R','W') and 
                    ACTC <> 'DRE' and 
                    KCAM is not null");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateOfExpiredDataReadingWorkForceMassiveWorkOrder(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                DateTime th = DateTime.Now.AddHours(-MdmConstants.DefaultHoursThresholdForExpiredDataReadingWorkForceWorkOrder);
                string dtTh = th.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_PROC set 
                    FSTP2 = (case when FSTP2 in ('N', 'P') then 'K' else FSTP2 end), 
                    FSTP3 = (case when CFLOW is null then FSTP3 else 'N' end),
                    FST = 'K', 
                    UPD='{dtNow}',
                    DTF='{dtNow}',
                    UPS='MDM',
                    FSTD = (case when FSTD is null or len(FSTD) < 3 then 'E|' else 'E|' + substring(FSTD, 3, (len(FSTD) - 2)) end) 
                    from M_PROC 
	                where 
                    FST in ('N', 'P') and 
                    FSTP1 = 'O' and 
                    FSTP3 = 'C' and 
                    SRC in ('{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and   
                    DTE <= '{dtTh}' and 
                    EXMD='W' and 
                    ACTC = 'DRE' and 
                    KCAM is not null");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatusForSql(maxItems, qb);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatusForOracle(maxItems, qb);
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

        public static int MassiveUpdateOfDataReadingWorkForceMassiveWorkOrderWithStandardFlowStatusByExecutionStatus(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb = uow.CreateQueryBuilder();

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb.Append($@" update {queryMaxItems} M_PROC set FST = FSTP2,
                    UPD='{dtNow}',DTF='{dtNow}',UPS='MDM',FSTD=(case when FSTP2 ='K' and FSTD is null then 'P|' else FSTD end) 
	                where 
                    FST in ('N', 'P') and 
                    FSTP1 = 'O' and 
                    FSTP2 in ('O', 'K') and 
                    FSTP3 = 'C' and 
                    SRC in ('{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and 
                    EXMD = 'W' and 
                    ACTC = 'DRE' and 
                    KCAM is not null and 
                    CFLOW is null");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildMassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcomeForSql(maxItems, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildMassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcomeForOracle(maxItems, qb);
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

        public static int MassiveUpdateOfStandardRemoteMassiveWorkOrderByCommandOutcome(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string tammCondition = $"(M_PROC.SRC = '{MdmErpCode.Tamm}' and CFLOW is null)";

                qb.Append($@"update {queryMaxItems} M_PROC set FSTP2 = (case when M_PROCD.FST = 'O' then 'O' else 'K' end), 
                        FST = (case when M_PROCD.FST = 'O' then 'O' else 'K' end), 
                        FSTD = (case when M_PROCD.FST = 'O' then M_PROC.FSTD else (case when M_PROCD.FSTD is null or len(M_PROCD.FSTD) < 3 then 'P|' else  'P|' + substring(M_PROCD.FSTD, 3, (len(M_PROCD.FSTD) - 2)) end) end),
                        DTF = '{dtNow}',  
                        FSTP3 = (case when {tammCondition} then 'C' else 'N' end),
                        UPS='MDM',
                        UPD='{dtNow}'  
	                from M_PROC
	                inner join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC AND M_PROCD.FST in ('O','K') 
	                where 
                    M_PROC.FST = 'P' and 
                    M_PROC.FSTP1 = 'O' and 
                    M_PROC.FSTP2 IN ('N', 'P') and 
                    M_PROC.SRC IN ('{MdmErpCode.Tamm}','{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and 
                    M_PROC.EXMD = 'R' and  
                    M_PROC.ACTC <> 'DRE' and 
                    M_PROC.KCAM is not null");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateOfWorkOrderStatusByExecutionStatusAndCommandCreation(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb.Append($@"
                 update {queryMaxItems} M_PROC set FST = @MPROCNEWFST,
                 UPS=@UPS,
                 UPD=@UPD   
                 from M_PROC
                 inner join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC  
                 where 
                 M_PROC.FST = @MPROCFST and 
                 M_PROC.FSTP1 = @MPROCFSTP1 and 
                 M_PROC.FSTP2 <> @MPROCFSTP2");

                qb.AddParam("MPROCNEWFST", MdmWorkOrderStatus.InProgress.GetDbValue());
                qb.AddParam("UPS", MdmConstants.DefaultOperatorDescriptionForScheduler);
                qb.AddParam("UPD", dtNow);
                qb.AddParam("MPROCFST", MdmWorkOrderStatus.New.GetDbValue());
                qb.AddParam("MPROCFSTP1", MdmWorkOrderMacroPhaseStatus.Completed.GetDbValue());
                qb.AddParam("MPROCFSTP2", MdmWorkOrderMacroPhaseStatus.Disabled.GetDbValue());

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Delete(M_PROCKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_PROC where IDN = @IDN and KPROC = @KPROC");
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

        public static int UpdateDeviceInfo(M_PROCKEY key, string kse, string codmse, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_PROC set KSE = @KSE, CODMSE = @CODMSE 
                                where IDN = {key.IDN.GetParamValue()} and KPROC = {key.KPROC.GetParamValue()}");

                qb.AddParam("KSE", kse);
                qb.AddParam("CODMSE", codmse);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateOfRemoteDataReadingWorkOrderByReadingsInStorage(string marker, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmReadingMeasureType> type, TrnDateTimeFilter timestamp, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                int typlCount = type.IsApplicable() ? type.Value.Count() : 0;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
					BEGIN TRY
                          BEGIN TRANSACTION 

                                select M_PROC.IDN as IDN, M_PROC.KPROC as KPROC, count(M_IREA.TYPL) as TYPL into #M_PROC_TO_UPDATE 
                                from M_PROC inner join M_IREA on M_PROC.IDN=M_IREA.IDN and M_PROC.KSE = M_IREA.KSE
                                where M_PROC.PTAG={marker.GetParamValue()}");

                qb.AddFilterClause(service, "M_PROC.KS");
                qb.AddFilterClause(timestamp, StringDateMode.yyyyMMddHHmm, "M_IREA.DTCL");
                qb.AddFilterClause(type, "M_IREA.TYPL");

                qb.Append($@" group by M_PROC.IDN, M_PROC.KPROC, M_IREA.TLE 
                                having count(TYPL) >= {typlCount.GetParamValue()} ;");

                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb.Append($@"update M_PROC 
                                set FST=(case when SRC <> '{MdmErpCode.Tamm}' then 'P' else 'O' end), FSTP3 = (case when SRC <> '{MdmErpCode.Tamm}' then 'N' else 'C' end), UPS='MDM', UPD='{dtNow}' 
                                from M_PROC P  inner join #M_PROC_TO_UPDATE U on P.IDN=U.IDN and P.KPROC=U.KPROC ; ");



                qb.Append($@" drop table #M_PROC_TO_UPDATE ;

                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;");

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveSecondLevelValidationOfRemoteMassiveDataReadingWorkOrders(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"

                select IDN,KPROC,CODUTE, 'N' as FDUP into #M_RRO_TOVAL from M_PROC where M_PROC.FST='N' and FSTP1 = 'P' and M_PROC.ACTC = 'DRE' and M_PROC.EXMD = 'R' and M_PROC.KCAM is not null;
                
                select IDN,KPROC,CODUTE into #M_RRO_INPROG from M_PROC where M_PROC.FST in ('N','P') and FSTP1 in ('O', 'K') and M_PROC.ACTC = 'DRE' and M_PROC.EXMD = 'R' and M_PROC.KCAM is not null;
                
                update RROTOUPD set RROTOUPD.FDUP = (case when RROGROUP.MINKPROC = RROTOUPD.KPROC then 'N' else 'Y' end) from #M_RRO_TOVAL RROTOUPD inner join (select IDN,CODUTE,MIN(KPROC) as MINKPROC from #M_RRO_TOVAL group by IDN,CODUTE) RROGROUP on RROTOUPD.IDN=RROGROUP.IDN and RROTOUPD.CODUTE=RROGROUP.CODUTE;
                
                update RROTOUPD set RROTOUPD.FDUP = (case when RROGROUP.MINKPROC is null then 'N' else 'Y' end) from #M_RRO_TOVAL RROTOUPD left join (select IDN,CODUTE,MIN(KPROC) as MINKPROC from #M_RRO_INPROG group by IDN,CODUTE) RROGROUP on RROTOUPD.IDN=RROGROUP.IDN and RROTOUPD.CODUTE=RROGROUP.CODUTE where RROTOUPD.FDUP = 'N';
                
                update M_PROC_TO_UPDATE set 
                    M_PROC_TO_UPDATE.FST = (case when T.FDUP = 'N' then M_PROC_TO_UPDATE.FST else 'K' end)
                    , M_PROC_TO_UPDATE.UPD = @UPD
                    , M_PROC_TO_UPDATE.FSTD = (case when T.FDUP = 'N' then M_PROC_TO_UPDATE.FSTD else 'Q|Duplicate work order' end)
                    , M_PROC_TO_UPDATE.DTF = (case when T.FDUP = 'N' then M_PROC_TO_UPDATE.DTF else @DTF end)
                    , M_PROC_TO_UPDATE.FSTP1 = (case when T.FDUP = 'N' then 'O' else 'K' end)
                    , M_PROC_TO_UPDATE.FSTP3 = (case when T.FDUP = 'N' then M_PROC_TO_UPDATE.FSTP3 else (case when (M_PROC_TO_UPDATE.SRC <> '{MdmErpCode.Tamm}' OR (M_PROC_TO_UPDATE.SRC = '{MdmErpCode.Tamm}' and M_PROC_TO_UPDATE.CFLOW = '{M_PROCConstants.CFLOW_Reti}')) then 'N' else M_PROC_TO_UPDATE.FSTP3 end) end)  
                    from #M_RRO_TOVAL T inner join M_PROC M_PROC_TO_UPDATE on T.IDN=M_PROC_TO_UPDATE.IDN and T.KPROC=M_PROC_TO_UPDATE.KPROC
                    where M_PROC_TO_UPDATE.FST = 'N' and M_PROC_TO_UPDATE.FSTP1 = 'P';
                
                drop table #M_RRO_INPROG;
                drop table #M_RRO_TOVAL;
                
                ");

                qb.AddParam("UPD", dtNow);
                qb.AddParam("DTF", dtNow);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int CancelIfNotInFinalStatus(M_PROCKEY key, bool applyCancelStatusImmediately, string fstd, DateTime? dtf, MdmWorkOrderMacroPhaseStatus? fstp1, MdmWorkOrderMacroPhaseStatus? fstp2, MdmWorkOrderMacroPhaseStatus? fstp3, DateTime? dtcanc, string upscanc, string ntecanc, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                string updateFstdQuery = !fstd.IsNullOrEmpty() ? ", FSTD = @FSTD" : null;
                string updateFstp1Query = fstp1.HasValue ? ", FSTP1 = @FSTP1" : null;
                string updateFstp2Query = fstp2.HasValue ? ", FSTP2 = @FSTP2" : null;
                string updateFstp3Query = fstp3.HasValue ? ", FSTP3 = @FSTP3" : null;
                string updateDtfQuery = dtf.HasValue ? ", DTF = @DTF" : null;
                string updateDtcancQuery = dtcanc.HasValue ? ", DTCANC = @DTCANC" : null;
                string updateUpscancQuery = !upscanc.IsNullOrEmpty() ? ", UPSCANC = @UPSCANC" : null;
                string updateNtecancQuery = !ntecanc.IsNullOrEmpty() ? ", NTECANC = @NTECANC" : null;

                qb = uow.CreateQueryBuilder();
                qb.Append($@"update M_PROC set FST = @FST {updateFstdQuery} {updateFstp1Query} {updateFstp2Query} {updateFstp3Query} {updateDtfQuery} {updateDtcancQuery} {updateUpscancQuery} {updateNtecancQuery} where FST not in ('{MdmWorkOrderStatus.Completed.GetDbValue()}','{MdmWorkOrderStatus.Failed.GetDbValue()}','{MdmWorkOrderStatus.Canceled.GetDbValue()}')");
                qb.AddFilterClause(key);

                MdmWorkOrderStatus fst = applyCancelStatusImmediately ? MdmWorkOrderStatus.Canceled : MdmWorkOrderStatus.InCancellation;
                qb.AddParam("FST", fst.GetDbValue());

                if (!updateFstdQuery.IsNullOrEmpty())
                    qb.AddParam("FSTD", NormalizeFSTDValue(fstd));
                if (!updateFstp1Query.IsNullOrEmpty())
                    qb.AddParam("FSTP1", fstp1.Value.GetDbValue());
                if (!updateFstp2Query.IsNullOrEmpty())
                    qb.AddParam("FSTP2", fstp2.Value.GetDbValue());
                if (!updateFstp3Query.IsNullOrEmpty())
                    qb.AddParam("FSTP3", fstp3.Value.GetDbValue());
                if (!updateDtfQuery.IsNullOrEmpty())
                    qb.AddParam("DTF", dtf.Value.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                if (!updateDtcancQuery.IsNullOrEmpty())
                    qb.AddParam("DTCANC", dtcanc.Value.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                if (!updateUpscancQuery.IsNullOrEmpty())
                    qb.AddParam("UPSCANC", ORMHelper.NormalizeValue(upscanc, 16));
                if (!updateNtecancQuery.IsNullOrEmpty())
                    qb.AddParam("NTECANC", ORMHelper.NormalizeValue(ntecanc, 255));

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