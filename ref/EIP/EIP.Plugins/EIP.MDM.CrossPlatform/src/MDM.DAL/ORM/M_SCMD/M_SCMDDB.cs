using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD
{
    public static class M_SCMDDB
    {

        private static string BuildQueryLoadSearchForExtended(bool applySearchForWebStrategy)
        {
            string cmdFields = applySearchForWebStrategy ? string.Empty : ", M_CMD.FST as M_CMD_FST, M_CMD.FSTD as M_CMD_FSTD, M_CMD.DTRS as M_CMD_DTRS, " +
                "M_CMD.DATRS as M_CMD_DATRS, M_CMD.DTAR as M_CMD_DTAR, M_CMD.DATAR as M_CMD_DATAR, " +
                "M_CMD.HESTKT as M_CMD_HESTKT, M_CMD.HESTKTGRP as M_CMD_HESTKTGRP , M_CMD.DTOR as M_CMD_DTOR, " +
                "M_CMD.DATOR as M_CMD_DATOR, M_CMD.DAT as M_CMD_DAT, M_CMD.DTR as M_CMD_DTR," +
                " M_CMD.FPY as M_CMD_FPY ";
            string query = $@"select M_SCMD.*,  M_CMD.DTEX as M_CMD_DTEX { cmdFields }, SINFO.DNE1 as SINFO_DNE1, SINFO.IDNEX as SINFO_IDNEX from M_SCMD inner join SINFO on M_SCMD.IDN = SINFO.IDN 
                left join M_CMD on M_SCMD.IDN = M_CMD.IDN and M_SCMD.KSCMD = M_CMD.KCMD and M_SCMD.DKEY = M_CMD.DKEY and M_CMD.TSRC='{MdmCommandSource.Standalone.GetDbValue()}' where 1=1";

            return query;
        }

        public static M_SCMD Load(M_SCMDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_SCMD>();
                qb.AddFilterClause(key);

                var item = qb.Load<M_SCMD>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_SCMDEx LoadForExtended(M_SCMDKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append(BuildQueryLoadSearchForExtended(false));

                qb.AddFilterClause(key, "M_SCMD");

                var item = qb.Load<M_SCMDEx>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_SCMD> Search(TrnModelKeyArrayFilter<M_SCMDKEY> key, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumArrayFilter<MdmStandAloneCommandStatus> fst, TrnStringArrayFilter dkey, TrnStringFilter ptag, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select * from M_SCMD where 1=1");

                qb.AddFilterClause(key, "M_SCMD");
                qb.AddFilterClause(keySinfo, "M_SCMD");
                qb.AddFilterClause(fst, "FST");
                qb.AddFilterClause(dkey, "DKEY");
                qb.AddFilterClause(ptag, "PTAG");

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_SCMD>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_SCMD>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_SCMDEx> SearchForExtended(bool applySearchForWebStrategy, TrnModelKeyArrayFilter<M_SCMDKEY> key, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumArrayFilter<MdmStandAloneCommandStatus> fst,
            TrnStringArrayFilter dkey, TrnStringFilter reqid, TrnStringFilter extref, TrnEnumArrayFilter<MdmServiceKind> ks, TrnStringArrayFilter tid, TrnStringArrayFilter codute, TrnDateTimeFilter dts, TrnStringArrayFilter src, TrnStringFilter ptag, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(BuildQueryLoadSearchForExtended(applySearchForWebStrategy));

                qb.AddFilterClause(key, "M_SCMD");
                qb.AddFilterClause(keySinfo, "M_SCMD");
                qb.AddFilterClause(fst, "M_SCMD.FST");
                qb.AddFilterClause(dkey, "M_SCMD.DKEY");
                qb.AddFilterClause(reqid, "M_SCMD.REQID");
                qb.AddFilterClause(extref, "M_SCMD.EXTREF");
                qb.AddFilterClause(ks, "M_SCMD.KS");
                qb.AddFilterClause(codute, "M_SCMD.CODUTE");
                qb.AddFilterClause(tid, "M_SCMD.TID");
                qb.AddFilterClause(ptag, "M_SCMD.PTAG");
                qb.AddFilterClause(src, "M_SCMD.SRC");
                qb.AddFilterClause(dts, StringDateMode.yyyyMMddHHmmss, "M_SCMD.DTS");

                if (applySearchForWebStrategy)
                    qb.Append(" order by M_SCMD.DTS desc");

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_SCMDEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_SCMDEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }

        }

        private static string NormalizeFSTDValue(string fstd)
        {
            return ORMHelper.NormalizeValue(fstd, 255);
        }

        private static string NormalizeFSTCDValue(string fstdc)
        {
            return ORMHelper.NormalizeValue(fstdc, 255);
        }

        private static string NormalizeUCSValue(string ucs)
        {
            if (ucs.IsNullOrWhiteSpace())
                ucs = MdmConstants.MdmOperatorDescription;

            return ORMHelper.NormalizeValue(ucs, 16);
        }

        private static string NormalizeUPSValue(string ups)
        {
            if (ups.IsNullOrWhiteSpace())
                ups = MdmConstants.MdmOperatorDescription;

            return ORMHelper.NormalizeValue(ups, 16);
        }

        private static void NormalizeForCreate(M_SCMD item)
        {
            if (item.REQID.IsNullOrWhiteSpace())
                item.REQID = Guid.NewGuid().ToString();

            item.FSTD = NormalizeFSTDValue(item.FSTD);

            item.FSTCD = NormalizeFSTCDValue(item.FSTCD);

            if (item.UCD == DateTime.MinValue || item.UCD == DateTime.MaxValue)
                item.UCD = DateTime.Now;

            item.UCS = NormalizeUCSValue(item.UCS);
        }

        private static void NormalizeForUpdate(M_SCMD item)
        {
            item.FSTD = NormalizeFSTDValue(item.FSTD);

            item.FSTCD = NormalizeFSTCDValue(item.FSTCD);

            if (item.UPD == null)
                item.UPD = DateTime.Now;

            item.UPS = NormalizeUPSValue(item.UPS);
        }

        public static M_SCMD Create(M_SCMD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                NormalizeForCreate(item);

                qb = uow.CreateQueryBuilder();

                item.KSCMD = qb.NewId(x => x.Idn(item.IDN).Sequence("M_SCMD").Size(6));

                qb.Append(
                    @"insert into M_SCMD (IDN, KSCMD, KPREP, DKEY, REQID, EXTREF, SRC, TID, TKEY, TTYP, CODUTE, KUT, KS, DTS, DTE, DTF, FST, FSTD, DAT, FSTC, FSTCD, DATCS, DTCS, DATCOR, UCD, UCS, UPS, UPD) 
                    values (@IDN, @KSCMD, @KPREP, @DKEY, @REQID, @EXTREF, @SRC, @TID, @TKEY, @TTYP, @CODUTE, @KUT, @KS, @DTS, @DTE, @DTF, @FST, @FSTD, @DAT, @FSTC, @FSTCD, @DATCS, @DTCS, @DATCOR, @UCD, @UCS, @UPS, @UPD)");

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

        public static M_SCMD Update(M_SCMD item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                NormalizeForUpdate(item);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_SCMD set KPREP = @KPREP, DKEY = @DKEY, REQID = @REQID, EXTREF = @EXTREF, SRC = @SRC, TID = @TID, TKEY = @TKEY, TTYP = @TTYP,  CODUTE = @CODUTE, KUT = @KUT, KS = @KS, DTS = @DTS, DTE = @DTE, DTF = @DTF, FST = @FST, FSTD = @FSTD, DAT = @DAT, FSTC = @FSTC, FSTCD = @FSTCD, DATCS = @DATCS, DTCS = @DTCS, DATCOR = @DATCOR, UCD = @UCD, UCS = @UCS, UPS = @UPS, UPD = @UPD, PTAG = @PTAG where IDN = {item.IDN.GetParamValue()} and KSCMD = {item.KSCMD.GetParamValue()}");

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

        public static int UpdateStatusInfo(M_SCMDKEY key, MdmStandAloneCommandStatus fst, string fstd, string ups, DateTime upd, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                fstd = NormalizeFSTDValue(fstd);
                ups = NormalizeUPSValue(ups);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_SCMD set FST = @FST, FSTD = @FSTD, UPS = @UPS, UPD = @UPD where IDN = {key.IDN.GetParamValue()} and KSCMD = {key.KSCMD.GetParamValue()}");

                qb.AddParam("FST", fst);
                qb.AddParam("FSTD", fstd);
                qb.AddParam("UPS", ups);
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

        public static int UpdateErpCommunicationInfo(M_SCMD_SENT_NOTIFICATION_OUTCOME item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.Key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item.Key);

                string fstcd = NormalizeFSTCDValue(item.FSTCD);
                string ups = NormalizeUPSValue(item.UPS);
                DateTime upd = item.UPD ?? DateTime.Now;
                DateTime dtcs = item.DTCS ?? DateTime.Now;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_SCMD set FSTC = @FSTC, FSTCD = @FSTCD, DATCS = @DATCS, DTCS = @DTCS, DATCOR = @DATCOR, UPS = @UPS, UPD = @UPD where IDN = {item.Key.IDN.GetParamValue()} and KSCMD = {item.Key.KSCMD.GetParamValue()}");

                qb.AddParam("FSTC", item.FSTC);
                qb.AddParam("FSTCD", fstcd);
                qb.AddParam("DATCS", item.DATCS);
                qb.AddParam("DTCS", item.DTCS.HasValue ? dtcs.GetDbValue(StringDateMode.yyyyMMddHHmmss) : null);
                qb.AddParam("DATCOR", item.DATCOR);
                qb.AddParam("UPS", ups);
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

        public static int BulkUpdateForSentItemsIfAllowed(List<M_SCMD_SENT_NOTIFICATION_OUTCOME> m_scmd_sent_notification_outcome, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                var validItems = m_scmd_sent_notification_outcome.Where(x => x.Key.IsValid());

                if (validItems.Count() == 0)
                    return 0;

                qb = uow.CreateQueryBuilder();

                Func<M_SCMD_SENT_NOTIFICATION_OUTCOME, string> buildSelect = scmd =>
                {
                    string querySelect = $"SELECT {scmd.Key.IDN.GetParamValue()} as IDN," +
                    $"{scmd.Key.KSCMD.GetParamValue()} as KSCMD, " +
                    $"{scmd.FSTC.GetDbValue().GetParamValue()} as FSTC, " +
                    $"{NormalizeFSTCDValue(scmd.FSTCD).GetParamValue()} as FSTCD," +
                    $"{scmd.DATCS.GetParamValue()} as DATCS," +
                    $"{scmd.DTCS.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTCS, " +
                    $"{scmd.DATCOR.GetParamValue()} as DATCOR," +
                    $"{NormalizeUPSValue(scmd.UPS).GetParamValue()} as UPS," +
                    $"{(scmd.UPD ?? DateTime.Now).GetParamValue(StringDateMode.yyyyMMddHHmmss)} as UPD"
                    ;
                    return querySelect;
                };

                var procdItems = validItems.Select(x => buildSelect(x));
                string itemsSelects = procdItems.SafeJoin($" union all ");

                qb.Append(@"update M_SCMD_TO_UPDATE set
                    M_SCMD_TO_UPDATE.FSTC = M_PROC_ITEMS.FSTC,
                    M_SCMD_TO_UPDATE.FSTCD = M_PROC_ITEMS.FSTCD,
                    M_SCMD_TO_UPDATE.DATCS = M_PROC_ITEMS.DATCS,
                    M_SCMD_TO_UPDATE.DTCS = M_PROC_ITEMS.DTCS,
                    M_SCMD_TO_UPDATE.DATCOR = M_PROC_ITEMS.DATCOR,
                    M_SCMD_TO_UPDATE.UPS = M_PROC_ITEMS.UPS,
                    M_SCMD_TO_UPDATE.UPD = M_PROC_ITEMS.UPD 
                    from M_SCMD as M_SCMD_TO_UPDATE");

                qb.Append($" inner join ({itemsSelects}) as M_SCMD_ITEMS ");

                qb.Append(@" on M_SCMD_TO_UPDATE.IDN = M_SCMD_ITEMS.IDN
                    and M_SCMD_TO_UPDATE.KSCMD = M_SCMD_ITEMS.KSCMD ");

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int Mark(string marker, TrnEnumArrayFilter<MdmStandAloneCommandStatus> status, TrnStringArrayFilter code, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmCommandErpCommunicationStatus> erpCommunicationStatus, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update {queryMaxItems} M_SCMD set PTAG = '{marker}' where PTAG is null ");

                qb.AddFilterClause(status, "FST");
                qb.AddFilterClause(code, "DKEY");
                qb.AddFilterClause(erpCode, "SRC");
                qb.AddFilterClause(erpCommunicationStatus, "FSTC");

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_SCMD> MarkForProcessing(string marker, TrnEnumArrayFilter<MdmStandAloneCommandStatus> status, TrnStringArrayFilter code, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmCommandErpCommunicationStatus> erpCommunicationStatus, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update {queryMaxItems} M_SCMD set PTAG = '{marker}' output inserted.* where PTAG is null ");

                qb.AddFilterClause(status, "FST");
                qb.AddFilterClause(code, "DKEY");
                qb.AddFilterClause(erpCode, "SRC");
                qb.AddFilterClause(erpCommunicationStatus, "FSTC");

                var items = qb.ExecuteWithOutput<M_SCMD>();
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

                qb.Append($"update M_SCMD set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");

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

                qb.Append($"update M_SCMD set PTAG = NULL where PTAG <= '{cleanupMarker}' ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateForPendingItems(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_SCMD set FST = '{MdmStandAloneCommandStatus.Pending.GetDbValue()}',
                    UPD = {dtNow},
                    UPS = '{MdmConstants.DefaultOperatorDescriptionForScheduler}' 
	                from M_SCMD
	                inner join M_CMD on M_SCMD.IDN = M_CMD.IDN and M_SCMD.KSCMD = M_CMD.KCMD and M_SCMD.DKEY = M_CMD.DKEY and M_CMD.TSRC='{MdmCommandSource.Standalone.GetDbValue()}' and M_CMD.FST in ('{MdmCommandStatus.Pending.GetDbValue()}', '{MdmCommandStatus.Received.GetDbValue()}')
	                where 
                    M_SCMD.FST = '{MdmStandAloneCommandStatus.Created.GetDbValue()}'");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateForEndedItems(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_SCMD set FST = (case when M_CMD.FST = '{MdmCommandStatus.Completed.GetDbValue()}' then '{MdmStandAloneCommandStatus.Completed.GetDbValue()}' else '{MdmStandAloneCommandStatus.Failed.GetDbValue()}' end),
                    FSTD = (case when M_CMD.FST = '{MdmCommandStatus.Failed.GetDbValue()}' then M_CMD.FSTD else M_SCMD.FSTD end),
                    DTF = '{dtNow}',  
                    FSTC = (case when M_SCMD.SRC <> '{MdmErpCode.Tamm}' then '{MdmCommandErpCommunicationStatus.New.GetDbValue()}' else '{MdmCommandErpCommunicationStatus.Disabled.GetDbValue()}' end),
                    UPD = {dtNow},
                    UPS = '{MdmConstants.DefaultOperatorDescriptionForScheduler}' 
	                from M_SCMD
	                inner join M_CMD on M_SCMD.IDN = M_CMD.IDN and M_SCMD.KSCMD = M_CMD.KCMD and M_SCMD.DKEY = M_CMD.DKEY and M_CMD.TSRC='{MdmCommandSource.Standalone.GetDbValue()}' and M_CMD.FST in ('{MdmCommandStatus.Completed.GetDbValue()}', '{MdmCommandStatus.Failed.GetDbValue()}')
	                where 
                    M_SCMD.FST in ('{MdmStandAloneCommandStatus.Created.GetDbValue()}','{MdmStandAloneCommandStatus.Pending.GetDbValue()}')");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveUpdateForExpiredItems(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_SCMD set FST = '{MdmStandAloneCommandStatus.Failed.GetDbValue()}',
                    FSTD = 'E|',
                    DTF = '{dtNow}',  
                    FSTC = (case when M_SCMD.SRC <> '{MdmErpCode.Tamm}' then '{MdmCommandErpCommunicationStatus.New.GetDbValue()}' else '{MdmCommandErpCommunicationStatus.Disabled.GetDbValue()}' end),
                    UPD = {dtNow},
                    UPS = '{MdmConstants.DefaultOperatorDescriptionForScheduler}' 
	                where 
                    M_SCMD.FST not in ('{MdmStandAloneCommandStatus.Canceled.GetDbValue()}','{MdmStandAloneCommandStatus.Completed.GetDbValue()}','{MdmStandAloneCommandStatus.Failed.GetDbValue()}') and 
                    DTE <= '{dtNow}'");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveValidationForNewItems(string marker, MdmStandAloneCommandStatus expectedNextStatus, bool applyDeviceSearch, bool failIfNotValidDevice, bool applySupplyPointSearch, bool failIfNotValidSupplyPoint, TrnStringArrayFilter dkey, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb = uow.CreateQueryBuilder();

                string kseCondition = $"coalesce(MSE_IDTLT.KSE, MSE_CODMSE.KSE)";
                string kutCondition = $"UTE.KUT";

                string successfullyCondition = string.Empty;
                string mseJoin = string.Empty;
                string uteJoin = string.Empty;

                if (applyDeviceSearch)
                {
                    successfullyCondition = $"{kseCondition} is not null";
                    mseJoin = "left join MSE MSE_CODMSE on M_SCMD.TID = MSE_CODMSE.CODMSE and M_SCMD.IDN = MSE_CODMSE.IDN and M_SCMD.KS = MSE_CODMSE.KS " +
                        "left join MSE MSE_IDTLT on M_SCMD.TID = MSE_IDTLT.IDTLT and M_SCMD.IDN = MSE_IDTLT.IDN and M_SCMD.KS = MSE_IDTLT.KS ";
                }

                if (applySupplyPointSearch)
                {
                    uteJoin = "left join UTE on M_SCMD.IDN = UTE.IDN and M_SCMD.KS = UTE.KS and M_SCMD.CODUTE = UTE.CODUTE";

                    if (applyDeviceSearch)
                        successfullyCondition += " and ";

                    successfullyCondition += $"{kutCondition} is not null";
                }

                bool failIfNotValidValue = (applyDeviceSearch && failIfNotValidDevice) || (applySupplyPointSearch && failIfNotValidSupplyPoint);

                string fstValue = failIfNotValidValue ? $"(case when {successfullyCondition} then '{expectedNextStatus.GetDbValue()}' else '{ MdmStandAloneCommandStatus.Failed.GetDbValue()}' end)" : $"'{expectedNextStatus.GetDbValue()}'";
                string fstcValue = failIfNotValidValue ? $"(case when {successfullyCondition} then '{MdmCommandErpCommunicationStatus.Disabled.GetDbValue()}' else (case when M_SCMD.SRC <> '{MdmErpCode.Tamm}' then '{MdmCommandErpCommunicationStatus.New.GetDbValue()}' else '{MdmCommandErpCommunicationStatus.Disabled.GetDbValue()}' end ) end)" : $"'{MdmCommandErpCommunicationStatus.Disabled.GetDbValue()}'";
                string tkeyUpdate = applyDeviceSearch ? $"TKEY = {kseCondition} ," : string.Empty;
                string kutUpdate = applySupplyPointSearch ? $"KUT = {kutCondition} ," : string.Empty;
                string fstdValue = failIfNotValidValue ? $"(case when {successfullyCondition} then null else 'V|' end)" : $"null";
                string dtfValue = failIfNotValidValue ? $"(case when {successfullyCondition} then null else {dtNow} end)" : $"null";



                qb.Append($@" update M_SCMD set FST = {fstValue},{tkeyUpdate}{kutUpdate}
                    FSTD = {fstdValue},
                    DTF = {dtfValue}, 
                    FSTC = {fstcValue},
                    UPD = {dtNow},
                    UPS = '{MdmConstants.DefaultOperatorDescriptionForScheduler}' 
	                from M_SCMD 
	                {mseJoin} 
                    {uteJoin}
	                where 
                    M_SCMD.PTAG = '{marker}' and M_SCMD.FST = '{MdmStandAloneCommandStatus.New.GetDbValue()}' ");

                qb.AddFilterClause(dkey, "M_SCMD.DKEY");

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int MassiveSecondLevelValidationForClockSynchronizationCommand(string marker, MdmStandAloneCommandStatus expectedNextStatus, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

                qb = uow.CreateQueryBuilder();

                string successfullyCondition = "M_MSEEX.NCLK is null";

                string fstValue = $"(case when {successfullyCondition} then '{expectedNextStatus.GetDbValue()}' else '{ MdmStandAloneCommandStatus.Failed.GetDbValue()}' end)";
                string fstcValue = $"(case when {successfullyCondition} then '{MdmCommandErpCommunicationStatus.Disabled.GetDbValue()}' else (case when M_SCMD.SRC <> '{MdmErpCode.Tamm}' then '{MdmCommandErpCommunicationStatus.New.GetDbValue()}' else '{MdmCommandErpCommunicationStatus.Disabled.GetDbValue()}' end ) end)";
                string fstdValue = $"(case when {successfullyCondition} then null else 'V|The command cannot be performed on this meter' end)";
                string dtfValue = $"(case when {successfullyCondition} then null else {dtNow} end)";

                qb.Append($@" update M_SCMD set FST = {fstValue},
            FSTD = {fstdValue},
            DTF = {dtfValue}, 
            FSTC = {fstcValue},
            UPD = {dtNow},
            UPS = '{MdmConstants.DefaultOperatorDescriptionForScheduler}' 
         from M_SCMD 
         left join M_MSEEX on M_SCMD.TKEY = M_MSEEX.KSE and M_SCMD.IDN = M_MSEEX.IDN
         where 
            M_SCMD.PTAG = @PTAG and M_SCMD.FST = @FST and M_SCMD.DKEY = @DKEY");

                qb.AddParam("PTAG", marker);
                qb.AddParam("FST", MdmStandAloneCommandStatus.ValidationInProgress.GetDbValue());
                qb.AddParam("DKEY", "CLOCKSYNCH");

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