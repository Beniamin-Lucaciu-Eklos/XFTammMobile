using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC
{
    public static partial class M_PROCDB
    {
        private static void BuildMassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcomeForSql(int maxItems,
            ITrnQueryBuilder qb)
        {
            string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@" update {queryMaxItems} M_PROC set 
                    FSTP2 = (case when M_PROCD.FST = 'O' then 'O' else 'K' end), 
                    FSTD = (case when M_PROCD.FST = 'O' then M_PROC.FSTD else (case when M_PROCD.FSTD is null or len(M_PROCD.FSTD) < 3 then 'P|' else  'P|' + substring(M_PROCD.FSTD, 3, (len(M_PROCD.FSTD) - 2)) end) end),
                    UPD = {dtNow},
                    UPS = 'MDM' 
	                from M_PROC 
	                inner join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC and M_PROCD.FST in ('O', 'K')
	                where 
                    M_PROC.FST IN ('N','P') and 
                    M_PROC.FSTP1 = 'O' and 
                    M_PROC.FSTP2 in ('N', 'P') and 
                    M_PROC.FSTP3 = '{MdmWorkOrderMacroPhaseStatus.Disabled.GetDbValue()}' and 
                    M_PROC.SRC IN ('{MdmErpCode.Tamm}','{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and 
                    M_PROC.ACTC = 'DRE' and 
                    M_PROC.KCAM is not null");
        }

        private static void BuildSearchForExtendedForSql(TrnModelKeyArrayFilter<M_PROCKEY> key, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter deviceSerialNumber, TrnStringArrayFilter deviceBrand, TrnStringArrayFilter deviceModel, TrnStringArrayFilter deviceHesProtocol, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmWorkOrderStatus> status, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> requestMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> executionMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> communicationMacroPhaseStatus, TrnStringArrayFilter requestId, TrnStringFilter externalId, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringFilter processingMarker, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter kCam, int maxItems, ITrnQueryBuilder qb, bool joinMse, bool joinXlut)
        {
            qb.Append(@" select M_PROC.*, SINFO.DNE1, SINFO.IDNEX
                            , M_PROCLOG.PHS as LOG_PHS, M_PROCLOG.DKEY as LOG_DKEY, M_PROCLOG.DTS as LOG_DTS, M_PROCLOG.DTR as LOG_DTR, M_PROCLOG.SRC as LOG_SRC
                            , M_PROCLOG.TRG as LOG_TRG, M_PROCLOG.FST as LOG_FST, M_PROCLOG.FSTD as LOG_FSTD, M_PROCLOG.UCS as LOG_UCS, M_PROCD.DTEX as M_PROCD_DTEX 
                            from (
	                            select M_PROCDTS.IDN, M_PROCDTS.KPROC, M_PROCDTS.DTS, max(M_PROCLOG.PHS) as PHS 
	                            from (
		                            select M_PROC.IDN, M_PROC.KPROC, max(M_PROCLOG.DTS) as DTS
		                            from M_PROC
		                            inner join SINFO on SINFO.IDN = M_PROC.IDN
                                    left join M_PROCLOG on M_PROCLOG.IDN = M_PROC.IDN and M_PROCLOG.KPROC = M_PROC.KPROC ");
            if (joinXlut)
            {
                qb.Append(@"
                                    left join MSE on MSE.IDN = M_PROC.IDN and MSE.KSE = M_PROC.KSE
                                    left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }
            else if (joinMse)
            {
                qb.Append(@"
                                    left join MSE on MSE.IDN = M_PROC.IDN and MSE.KSE = M_PROC.KSE ");
            }

            qb.Append(@"
		                            where 1=1 ");

            qb.AddFilterClause(key, "M_PROC");
            qb.AddFilterClause(supplyPointCode, "M_PROC.CODUTE");
            qb.AddFilterClause(deviceSerialNumber, "M_PROC.CODMSE");
            qb.AddFilterClause(deviceBrand, "MSE.MAM");
            qb.AddFilterClause(deviceModel, "MSE.MOM");
            qb.AddFilterClause(deviceHesProtocol, "XLUT.DL");
            qb.AddFilterClause(service, "M_PROC.KS");
            qb.AddFilterClause(status, "M_PROC.FST");
            qb.AddFilterClause(requestId, "M_PROC.REQID");
            qb.AddFilterClause(kCam, "M_PROC.KCAM");
            qb.AddFilterClause(externalId, "M_PROC.EXTREF", DbType.String);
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
                qb.AddFilterClause(keySinfo, "M_PROC");


            qb.Append(@" 
                    		    group by M_PROC.IDN, M_PROC.KPROC
	                        ) M_PROCDTS
	                        left join M_PROCLOG on M_PROCLOG.IDN = M_PROCDTS.IDN and M_PROCLOG.KPROC = M_PROCDTS.KPROC and M_PROCLOG.DTS = M_PROCDTS.DTS
	                        group by M_PROCDTS.IDN, M_PROCDTS.KPROC, M_PROCDTS.DTS
                        ) M_PROCFILTER
                        inner join M_PROC on M_PROC.IDN = M_PROCFILTER.IDN and M_PROC.KPROC = M_PROCFILTER.KPROC
                        inner join SINFO on SINFO.IDN = M_PROCFILTER.IDN
                        left join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC and M_PROCD.DKEY = (select top 1 I.DKEY from M_PROCD I where I.IDN = M_PROCD.IDN and I.KPROC = M_PROCD.KPROC and I.FPY = 'X')
                        left join M_PROCLOG on M_PROCLOG.IDN = M_PROCFILTER.IDN and M_PROCLOG.KPROC = M_PROCFILTER.KPROC and M_PROCLOG.DTS = M_PROCFILTER.DTS and M_PROCLOG.PHS = M_PROCFILTER.PHS and M_PROCLOG.DKEY=(select top 1 L.DKEY from M_PROCLOG L where L.IDN = M_PROCFILTER.IDN and L.KPROC = M_PROCFILTER.KPROC and L.DTS = M_PROCFILTER.DTS and L.PHS = M_PROCFILTER.PHS)  
                        order by M_PROC.DTS desc");

            qb.ApplyTopClause(maxItems);
        }

        private static void BuildMarkKutKseForNewMDMMWorkOrdersForSql(string marker, int maxItems, ITrnQueryBuilder qb)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@" update {queryMaxItems} M_PROC set M_PROC.PTAG = '{marker}'
	                    from M_PROC 
	                    where M_PROC.SRC = 'D' and M_PROC.FST = 'N' and M_PROC.FSTP1 = 'N'  
	                    and (M_PROC.KUT is null and M_PROC.KSE is null) ");
        }

        private static List<M_PROCEx> MarkForProcessingForSql(TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code,
            TrnStringArrayFilter erpCode, 
            TrnEnumArrayFilter<MdmWorkOrderStatus> status, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> requestStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> executionStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> communicationPhaseStatus, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnStringFilter kcam, string marker, IEnumerable<string> flowValues, int maxItems, ITrnQueryBuilder qb)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@"update {queryMaxItems} M_PROC set PTAG = '{marker}' output inserted.* where PTAG is null ");

            if (!flowValues.IsNullOrEmpty())
            {
                qb.Append($@" and (");

                int index = 0;
                string operatorDb = "=";
                string sepDb = "or";
                string dbColumn = "CFLOW";
                flowValues.Each(x =>
                {
                    if (index > 0)
                        qb.Append($@" {sepDb} ");

                    if (x.IsNullOrEmpty())
                        qb.Append($@"{dbColumn} is null");
                    else
                    {
                        string paramName = $"{dbColumn}{index}";
                        qb.Append($@"{dbColumn}{operatorDb}@{paramName}");
                        qb.AddParam(paramName, x);
                    }

                    index += 1;
                });

                qb.Append($@")");
            }

            qb.AddFilterClause(status, "M_PROC.FST");
            qb.AddFilterClause(requestStatus, "M_PROC.FSTP1");
            qb.AddFilterClause(executionStatus, "M_PROC.FSTP2");
            qb.AddFilterClause(communicationPhaseStatus, "M_PROC.FSTP3");
            qb.AddFilterClause(erpCode, "M_PROC.SRC");
            qb.AddFilterClause(dueDate, StringDateMode.yyyyMMddHHmmss, "M_PROC.DTE");
            qb.AddFilterClause(startDate, StringDateMode.yyyyMMddHHmmss, "M_PROC.DTS");
            qb.AddFilterClause(executionMode, "M_PROC.EXMD");
            qb.AddFilterClause(code, "M_PROC.ACTC");
            qb.AddFilterClause(kcam, "M_PROC.KCAM");

            var items = qb.ExecuteWithOutput<M_PROCEx>();
            return items;
        }

        private static List<M_PROCEx> MarkWorkOrdersInProgressHaveAllCommandsCompletedForSql(string marker, int maxItems, ITrnQueryBuilder qb)
        {
            string topClause = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@"update M_PROC set PTAG = '{marker}' output inserted.*
                    from M_PROC
                    inner join (
	                    select {topClause} IDN, KPROC
	                    from (
		                    select M_PROC.IDN, M_PROC.KPROC, count(M_PROCD.idn) as CMD_CNT, sum (case when M_PROCD.FST = 'O' then 1 else 0 end) as CMD_OK
		                    from (
			                    select M_PROC.IDN, M_PROC.KPROC
			                    from M_PROC
			                    inner join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC and M_PROCD.FST in ('O')
			                    where M_PROC.FST = 'P' and M_PROC.FSTP1 ='O' and M_PROC.FSTP2 in ('N', 'P') and M_PROC.PTAG is null
			                    group by M_PROC.IDN, M_PROC.KPROC 
		                    ) M_PROC
		                    inner join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC 
		                    group by M_PROC.IDN, M_PROC.KPROC
	                    ) M_PROC_CMD
	                    where M_PROC_CMD.CMD_CNT = M_PROC_CMD.CMD_OK 
                    ) M_PROC_FILTER on M_PROC_FILTER.IDN = M_PROC.IDN and M_PROC_FILTER.KPROC = M_PROC.KPROC ");

            var items = qb.ExecuteWithOutput<M_PROCEx>();
            return items;
        }

        private static List<M_PROCEx> MarkWorkOrdersWithoutProcdForSql(string marker, int maxItems, ITrnQueryBuilder qb)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@" update {queryMaxItems} M_PROC set PTAG = '{marker}' output inserted.*
                    where M_PROC.FST = 'P' and FSTP1 = 'O' and FSTP2 in ('N','P') 
                    and not exists (select * from M_PROCD where M_PROC.IDN = M_PROCD.IDN and M_PROC.KPROC = M_PROCD.KPROC) 
            ");

            var items = qb.ExecuteWithOutput<M_PROCEx>();
            return items;
        }

        private static void BuildMassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrderForSql(int maxItems, ITrnQueryBuilder qb)
        {
            DateTime th = DateTime.Now.AddHours(-MdmConstants.DefaultHoursThresholdForExpiredDataReadingRemoteWorkOrder);
            string dtTh = th.GetDbValue(StringDateMode.yyyyMMddHHmmss);

            string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            string tammCondition = $"(SRC ='{MdmErpCode.Tamm}' and CFLOW is null)";

            qb.Append($@" update {queryMaxItems} M_PROC set 
                    FSTP2 = (case when FSTP2 in ('N', 'P') then 'K' else FSTP2 end), 
                    FSTP3 = (case when {tammCondition} then FSTP3 else 'N' end),
                    FST = (case when {tammCondition} then FSTP2 else FST end),
                    UPD = (case when {tammCondition} then {dtNow} else UPD end),
                    DTF = (case when {tammCondition} then {dtNow} else DTF end),
                    UPS = (case when {tammCondition} then 'MDM' else UPS end),
                    FSTD = (case when FSTD is null or len(FSTD) < 3 then 'E|' else 'E|' + substring(FSTD, 3, (len(FSTD) - 2)) end) 
                    from M_PROC 
	                where 
                    FST in ('N', 'P') and 
                    FSTP1 = 'O' and 
                    FSTP3 = 'C' and 
                    SRC in ('{MdmErpCode.Tamm}','{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and                     
                    DTE <= '{dtTh}' and 
                    EXMD = 'R' and 
                    ACTC = 'DRE' and 
                    KCAM is not null");
        }

        private static void BuildMassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatusForSql(int maxItems, ITrnQueryBuilder qb)
        {
            string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            string tammCondition = $"(M_PROC.SRC ='{MdmErpCode.Tamm}' and M_PROC.CFLOW is null)";

            qb.Append($@" update {queryMaxItems} M_PROC set 
                    M_PROC.FSTP3 = (case when {tammCondition} then M_PROC.FSTP3 else 'N' end),
                    M_PROC.FST = (case when {tammCondition} then M_PROC.FSTP2 else M_PROC.FST end),
                    M_PROC.UPD = (case when {tammCondition} then {dtNow} else M_PROC.UPD end),
                    M_PROC.DTF = (case when {tammCondition} then {dtNow} else M_PROC.DTF end),
                    M_PROC.UPS = (case when {tammCondition} then 'MDM' else M_PROC.UPS end),
                    M_PROC.FSTD = (case when M_PROC.FSTP2 = 'K' and M_PROC.FSTD is null then 'P|' else M_PROC.FSTD end) 
from M_PROC
                left join M_PROCD on M_PROC.IDN = M_PROCD.IDN and M_PROC.KPROC = M_PROCD.KPROC
	                where 
                    M_PROC.FST = 'P' and 
                    M_PROC.FSTP1 = 'O' and 
                    M_PROC.FSTP2 in ('O', 'K') and 
                    M_PROC.FSTP3 = 'C' and 
                    M_PROC.SRC in ('{MdmErpCode.Tamm}','{MdmErpCode.TerranovaReadings}','{MdmErpCode.TerranovaWorkForce}') and 
                    (M_PROC.EXMD = 'R' or (M_PROC.EXMD = 'W' and M_PROC.CFLOW = 'H')) and  
                    M_PROC.ACTC = 'DRE' and 
                    M_PROC.KCAM is not null and
                    not exists (select ID 
                                from M_IREAP with (index(M_IREAP_KSE))
	                            where M_PROCD.HESTKT = M_IREAP.REQID and 
                                      M_PROC.IDN = M_IREAP.IDN and 
                                      M_PROC.KSE = M_IREAP.KSE and 
                                      M_IREAP.FST in ('N', 'V'))");
        }

        private static void BuildMassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatusForSql(int maxItems, ITrnQueryBuilder qb)
        {
            string dtNow = DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss);

            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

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
                    M_PROC.ACTC = 'DRE' and 
                    M_PROC.KCAM is not null");
        }

        private static void BuildBulkUpdateForSentItemsIfAllowedForSql(ITrnQueryBuilder qb, IEnumerable<M_PROC_SENT_NOTIFICATION_OUTCOME> validItems)
        {
            Func<M_PROC_SENT_NOTIFICATION_OUTCOME, string> buildSelect = mproc =>
            {
                string querySelect = $"SELECT {mproc.Key.IDN.GetParamValue()} as IDN," +
                $"{mproc.Key.KPROC.GetParamValue()} as KPROC, " +
                $"{mproc.Fst.GetDbValue().GetParamValue()} as FST, " +
                $"{mproc.Fstp3.GetDbValue().GetParamValue()} as FSTP3," +
                $"{mproc.Dtcrs.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTCRS, " +
                $"{mproc.Datcrs.GetParamValue()} as DATCRS," +
                $"{mproc.Dtcrrr.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTCRRR, " +
                $"{mproc.Datcrr.GetParamValue()} as DATCRR," +
                $"{(mproc.Dtf ?? DateTime.Now).GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTF, " +
                $"'MDM' as UPS, " +
                $"{(mproc.Upd ?? DateTime.Now).GetParamValue(StringDateMode.yyyyMMddHHmmss)} as UPD"
                ;
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin($" union all ");

            qb.Append(@"update M_PROC_TO_UPDATE set
                    M_PROC_TO_UPDATE.FST = M_PROC_ITEMS.FST,
                    M_PROC_TO_UPDATE.FSTP3 = M_PROC_ITEMS.FSTP3,
                    M_PROC_TO_UPDATE.DTCRS = M_PROC_ITEMS.DTCRS,
                    M_PROC_TO_UPDATE.DATCRS = M_PROC_ITEMS.DATCRS,
                    M_PROC_TO_UPDATE.DTCRRR = M_PROC_ITEMS.DTCRRR,
                    M_PROC_TO_UPDATE.DATCRR = M_PROC_ITEMS.DATCRR,
                    M_PROC_TO_UPDATE.DTF = M_PROC_ITEMS.DTF,
                    M_PROC_TO_UPDATE.UPS = M_PROC_ITEMS.UPS,
                    M_PROC_TO_UPDATE.UPD = M_PROC_ITEMS.UPD
                    from M_PROC as M_PROC_TO_UPDATE");

            qb.Append($" inner join ({itemsSelects}) as M_PROC_ITEMS ");

            qb.Append(@" on M_PROC_TO_UPDATE.IDN = M_PROC_ITEMS.IDN
                    and M_PROC_TO_UPDATE.KPROC = M_PROC_ITEMS.KPROC ");
        }

        private static void BuildSearchForWebForSql(TrnModelKeyArrayFilter<M_PROCKEY> key, TrnStringArrayFilter supplyPointCode, TrnStringArrayFilter deviceSerialNumber, TrnStringArrayFilter deviceBrand, TrnStringArrayFilter deviceModel, TrnStringArrayFilter deviceHesProtocolCode, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmWorkOrderStatus> status, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> requestMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> executionMacroPhaseStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> communicationMacroPhaseStatus, TrnStringArrayFilter requestId, TrnStringFilter externalId, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnStringArrayFilter erpCode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringFilter processingMarker, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter kCam, ITrnQueryBuilder qb, bool joinMse, bool joinXlut)
        {
            qb.Append(@" select M_PROC.IDN,M_PROC.KPROC,M_PROC.REQID,M_PROC.REQIDL,M_PROC.KCAM,M_PROC.EXTREF,M_PROC.EXTCODE,
                                M_PROC.EXMD,M_PROC.SRC,M_PROC.ACTC,M_PROC.CODUTE,M_PROC.KUT,M_PROC.CODMSE,M_PROC.KSE,
                                M_PROC.KS,M_PROC.DTS,M_PROC.DTE,M_PROC.DTF,M_PROC.PRTY,M_PROC.FST,M_PROC.FSTD,M_PROC.ODDS,
                                M_PROC.FSTP1,M_PROC.FSTP2,M_PROC.FSTP3,M_PROC.PTAG,M_PROC.UCD,M_PROC.UPS,M_PROC.UPD,M_PROC.CFLOW,SINFO.DNE1, SINFO.IDNEX
                            , M_PROCLOG.PHS as LOG_PHS, M_PROCLOG.DKEY as LOG_DKEY, M_PROCLOG.DTS as LOG_DTS, M_PROCLOG.DTR as LOG_DTR, M_PROCLOG.SRC as LOG_SRC
                            , M_PROCLOG.TRG as LOG_TRG, M_PROCLOG.FST as LOG_FST, M_PROCLOG.FSTD as LOG_FSTD, M_PROCLOG.UCS as LOG_UCS, M_PROCD.DTEX as M_PROCD_DTEX 
                            from (
	                            select M_PROCDTS.IDN, M_PROCDTS.KPROC, M_PROCDTS.DTS, max(M_PROCLOG.PHS) as PHS 
	                            from (
		                            select M_PROC.IDN, M_PROC.KPROC, max(M_PROCLOG.DTS) as DTS
		                            from M_PROC
		                            inner join SINFO on SINFO.IDN = M_PROC.IDN
                                    left join M_PROCLOG on M_PROCLOG.IDN = M_PROC.IDN and M_PROCLOG.KPROC = M_PROC.KPROC ");
            if (joinXlut)
            {
                qb.Append(@"
                                    left join MSE on MSE.IDN = M_PROC.IDN and MSE.KSE = M_PROC.KSE
                                    left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }
            else if (joinMse)
            {
                qb.Append(@"
                                    left join MSE on MSE.IDN = M_PROC.IDN and MSE.KSE = M_PROC.KSE ");
            }

            qb.Append(@"
		                            where 1=1 ");

            qb.AddFilterClause(key, "M_PROC");
            qb.AddFilterClause(supplyPointCode, "M_PROC.CODUTE");
            qb.AddFilterClause(deviceSerialNumber, "M_PROC.CODMSE");
            qb.AddFilterClause(deviceBrand, "MSE.MAM");
            qb.AddFilterClause(deviceModel, "MSE.MOM");
            qb.AddFilterClause(deviceHesProtocolCode, "XLUT.DL");
            qb.AddFilterClause(service, "M_PROC.KS");
            qb.AddFilterClause(status, "M_PROC.FST");
            qb.AddFilterClause(requestId, "M_PROC.REQID");
            qb.AddFilterClause(kCam, "M_PROC.KCAM");
            qb.AddFilterClause(externalId, "M_PROC.EXTREF", DbType.String);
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
                qb.AddFilterClause(keySinfo, "M_PROC");


            qb.Append(@" 
                    		    group by M_PROC.IDN, M_PROC.KPROC
	                        ) M_PROCDTS
	                        left join M_PROCLOG on M_PROCLOG.IDN = M_PROCDTS.IDN and M_PROCLOG.KPROC = M_PROCDTS.KPROC and M_PROCLOG.DTS = M_PROCDTS.DTS
	                        group by M_PROCDTS.IDN, M_PROCDTS.KPROC, M_PROCDTS.DTS
                        ) M_PROCFILTER
                        inner join M_PROC on M_PROC.IDN = M_PROCFILTER.IDN and M_PROC.KPROC = M_PROCFILTER.KPROC
                        inner join SINFO on SINFO.IDN = M_PROCFILTER.IDN
                        left join M_PROCD on M_PROCD.IDN = M_PROC.IDN and M_PROCD.KPROC = M_PROC.KPROC and M_PROCD.DKEY = (select top 1 I.DKEY from M_PROCD I where I.IDN = M_PROCD.IDN and I.KPROC = M_PROCD.KPROC and I.FPY = 'X')
                        left join M_PROCLOG on M_PROCLOG.IDN = M_PROCFILTER.IDN and M_PROCLOG.KPROC = M_PROCFILTER.KPROC and M_PROCLOG.DTS = M_PROCFILTER.DTS and M_PROCLOG.PHS = M_PROCFILTER.PHS and M_PROCLOG.DKEY=(select top 1 L.DKEY from M_PROCLOG L where L.IDN = M_PROCFILTER.IDN and L.KPROC = M_PROCFILTER.KPROC and L.DTS = M_PROCFILTER.DTS and L.PHS = M_PROCFILTER.PHS)  
                        order by M_PROC.DTS desc");
        }

        private static void MassiveUpdateKutKseForNewMDMMWorkOrdersForSql(string marker, ITrnQueryBuilder qb)
        {
            qb.Append($@" update M_PROC set M_PROC.KUT = UTE.KUT, M_PROC.KSE = MMU.KSE
                        from M_PROC
                        left join UTE on UTE.IDN = M_PROC.IDN and M_PROC.KS = UTE.KS and UTE.CODUTE = M_PROC.CODUTE 
                        left join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT AND MMU.DMOF = '99999999' AND MMU.CODMSE = M_PROC.CODMSE
                        where M_PROC.PTAG = '{marker}' ");
        }

        private static void MassiveMarkedMDMMWorkOrdersValidationForSql(string maker, ITrnQueryBuilder qb, string dtNow)
        {
            string validConditions = "M_PROC.KUT is not null and M_PROC.KSE is not null";

            qb.Append($@" update M_PROC set FST = (case when ({validConditions}) then 'N' else 'K' end)
                    , UPD = '{dtNow}'
                    , FSTD = (case when ({validConditions}) then FSTD else 'V|Missing supply point or device' end)
                    , DTF = (case when ({validConditions}) then DTF else '{dtNow}' end)
                    , FSTP1 = (case when ({validConditions}) then 'O' else 'K' end)
                    , FSTP3 = (case when ({validConditions}) then 'C' else 'N' end)
                    from M_PROC
                    where SRC = 'D' and FST ='N' and FSTP1 = 'N' and PTAG = '{maker}'");
        }
    }
}