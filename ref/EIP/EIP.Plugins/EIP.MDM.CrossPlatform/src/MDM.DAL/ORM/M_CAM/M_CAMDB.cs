using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM
{
    public static class M_CAMDB
    {
        public static M_CAM Load(M_CAMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_CAM>();
                qb.AddFilterClause(key);

                M_CAM item = qb.Load<M_CAM>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_CAMEx LoadForExtended(M_CAMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                List<M_CAMEx> items = SearchForExtended(new TrnModelKeyArrayFilter<M_CAMKEY>(key, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                if (items == null || items.Count == 0)
                    return null;

                if (items.Count > 1)
                    throw new TrnDataInvalidKeyException(uow.Resources, null, "the Load query returned more than one record");

                M_CAMEx item = items.First();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_CAM> Search(TrnModelKeyArrayFilter<M_CAMKEY> key, TrnStringArrayFilter camId, TrnStringArrayFilter camIdLinked, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnStringArrayFilter erpCode, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumFilter<MdmMassiveWorkOrderStatus> fst, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" select M_CAM.* from M_CAM where 1=1");

                qb.AddFilterClause(key, "M_CAM");
                qb.AddFilterClause(camId, "M_CAM.CAMID");
                qb.AddFilterClause(camIdLinked, "M_CAM.CAMIDL");
                qb.AddFilterClause(service, "M_CAM.KS");
                qb.AddFilterClause(executionMode, "M_CAM.EXMD");
                qb.AddFilterClause(code, "M_CAM.ACTC");
                qb.AddFilterClause(erpCode, "M_CAM.SRC");
                qb.AddFilterClause(startDate, StringDateMode.yyyyMMddHHmmss, "M_CAM.DTS");
                qb.AddFilterClause(dueDate, StringDateMode.yyyyMMddHHmmss, "M_CAM.DTE");
                qb.AddFilterClause(fst, "M_CAM.FST");

                if (!key.IsApplicable())
                    qb.AddFilterClause(keySinfo, "M_CAM");

                qb.ApplyTopClause(maxItems);

                List<M_CAM> items = qb.Search<M_CAM>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CAMEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_CAMEx> SearchForExtended(TrnModelKeyArrayFilter<M_CAMKEY> key, TrnStringArrayFilter camId, TrnStringArrayFilter camIdLinked, TrnEnumFilter<MdmServiceKind> service, TrnEnumArrayFilter<MdmWorkOrderExecutionMode> executionMode, TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, TrnDateTimeFilter startDate, TrnDateTimeFilter dueDate, TrnStringFilter operatorDescription, TrnIntFilter pctCompletedProcess, TrnIntFilter pctOkProcess, TrnIntFilter pctFailedProcess, TrnStringArrayFilter woDeviceSerialNumber, TrnStringArrayFilter woSupplyPointCode, TrnStringFilter woRequestId, TrnStringFilter woExternalId, TrnStringFilter woExternalActivityCode, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnEnumFilter<MdmMassiveWorkOrderStatus> fst, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                bool joinM_PROCTable = woDeviceSerialNumber.IsApplicable() || woSupplyPointCode.IsApplicable() || woRequestId.IsApplicable() || woExternalId.IsApplicable() || woExternalActivityCode.IsApplicable();

                bool useSubquery = pctCompletedProcess.IsApplicable() || pctOkProcess.IsApplicable() || pctFailedProcess.IsApplicable();

                if (useSubquery)
                {
                    qb.Append("select * from (");
                }

                qb.Append($@" select M_CAM.*
                    , (NFSTO + NFSTK + NFSTA) as NENDED
                    , (round((((cast((NFSTO + NFSTK + NFSTA) AS FLOAT)) * 100) / NPDMCALC), 1) ) as PCTENDED
                    , (round((((cast(NFSTO as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTO
                    , (round((((cast(NFSTK as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTK
                    , (round((((cast(NFSTA as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTA
                    , (round((((cast(NFSTP1O as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP1O
                    , (round((((cast(NFSTP1K as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP1K
                    , (round((((cast(NFSTP2O as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP2O
                    , (round((((cast(NFSTP2P as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP2P
                    , (round((((cast(NFSTP2K as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP2K
                    , (round((((cast(NFSTP3O as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP3O
                    , (round((((cast(NFSTP3K as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP3K
                    from ( ");

                qb.Append($@"
                    select M_CAM.IDN, SINFO.IDNEX as SINFO_IDNEX, SINFO.DNE1 as SINFO_DNE1, M_CAM.KCAM, M_CAM.CAMID, M_CAM.CAMIDL, M_CAM.EXMD, M_CAM.SRC, M_CAM.ACTC
	                , M_CAM.KS, M_CAM.DTS, M_CAM.DTE, M_CAM.DTF, M_CAM.FST, M_CAM.DAT, M_CAM.UCD, M_CAM.UCS, M_CAM.UPS, M_CAM.UPD
	                , coalesce(M_CAM.NPDM, 0) as NPDM, coalesce(M_CAM.NPDM, 1) as NPDMCALC
                    , coalesce(M_CAM.NFSTO, 0) as NFSTO, coalesce(M_CAM.NFSTK, 0) as NFSTK, coalesce(M_CAM.NFSTA, 0) as NFSTA
	                , coalesce(M_CAM.NFSTP1O, 0) as NFSTP1O, coalesce(M_CAM.NFSTP1K, 0) as NFSTP1K
	                , coalesce(M_CAM.NFSTP2O, 0) as NFSTP2O, coalesce(M_CAM.NFSTP2P, 0) as NFSTP2P, coalesce(M_CAM.NFSTP2K, 0) as NFSTP2K
	                , coalesce(M_CAM.NFSTP3O, 0) as NFSTP3O, coalesce(M_CAM.NFSTP3K, 0) as NFSTP3K
                    from M_CAM
                    inner join SINFO on SINFO.IDN = M_CAM.IDN ");

                if (joinM_PROCTable)
                    qb.Append($@"
                    inner join M_PROC on M_PROC.IDN = M_CAM.IDN and M_PROC.KCAM = M_CAM.KCAM ");

                qb.Append($@"
                    where 1=1");

                qb.AddFilterClause(key, "M_CAM");
                qb.AddFilterClause(camId, "M_CAM.CAMID");
                qb.AddFilterClause(camIdLinked, "M_CAM.CAMIDL");
                qb.AddFilterClause(service, "M_CAM.KS");
                qb.AddFilterClause(executionMode, "M_CAM.EXMD");
                qb.AddFilterClause(code, "M_CAM.ACTC");
                qb.AddFilterClause(fst, "M_CAM.FST");
                qb.AddFilterClause(startDate, StringDateMode.yyyyMMddHHmmss, "M_CAM.DTS");
                qb.AddFilterClause(dueDate, StringDateMode.yyyyMMddHHmmss, "M_CAM.DTE");
                qb.AddFilterClause(operatorDescription, "M_CAM.UCS");
                qb.AddFilterClause(woDeviceSerialNumber, "M_PROC.CODMSE");
                qb.AddFilterClause(woSupplyPointCode, "M_PROC.CODUTE");
                qb.AddFilterClause(woRequestId, "M_PROC.REQID");
                qb.AddFilterClause(woExternalId, "M_PROC.EXTREF");
                qb.AddFilterClause(woExternalActivityCode, "M_PROC.EXTCODE");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);

                if (joinM_PROCTable)
                    qb.Append($@"
                    group by M_CAM.IDN, SINFO.IDNEX, SINFO.DNE1, M_CAM.KCAM, M_CAM.CAMID, M_CAM.CAMIDL, M_CAM.EXMD, M_CAM.SRC, M_CAM.ACTC, M_CAM.KS, M_CAM.DTS, M_CAM.DTE, M_CAM.DTF, M_CAM.FST, M_CAM.DAT, M_CAM.UCD, M_CAM.UCS, M_CAM.UPS, M_CAM.UPD, NPDM, NFSTO, NFSTK, NFSTA, NFSTP1O, NFSTP1K, NFSTP2O, NFSTP2P, NFSTP2K, NFSTP3O, NFSTP3K ");

                qb.Append($@"
                    ) M_CAM ");

                if (useSubquery)
                {
                    qb.Append(") M_CAMEX where 1=1");
                    qb.AddFilterClause(pctCompletedProcess, "M_CAMEX.PCTENDED");
                    qb.AddFilterClause(pctOkProcess, "M_CAMEX.PCTFSTO");
                    qb.AddFilterClause(pctFailedProcess, "M_CAMEX.PCTFSTK");
                }

                qb.ApplyTopClause(maxItems);

                List<M_CAMEx> items = qb.Search<M_CAMEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CAMEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_CAMEx> SearchForAutomaticMassiveWorkOrder(string idn, string camIdMarker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" select M_CAM.*
                    , (NFSTO + NFSTK + NFSTA) as NENDED
                    , (round((((cast((NFSTO + NFSTK + NFSTA) AS FLOAT)) * 100) / NPDMCALC), 1) ) as PCTENDED
                    , (round((((cast(NFSTO as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTO
                    , (round((((cast(NFSTK as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTK
                    , (round((((cast(NFSTA as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTA
                    , (round((((cast(NFSTP1O as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP1O
                    , (round((((cast(NFSTP1K as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP1K
                    , (round((((cast(NFSTP2O as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP2O
                    , (round((((cast(NFSTP2P as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP2P
                    , (round((((cast(NFSTP2K as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP2K
                    , (round((((cast(NFSTP3O as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP3O
                    , (round((((cast(NFSTP3K as FLOAT)) * 100) / NPDMCALC), 1) ) as PCTFSTP3K
                    from ( ");

                qb.Append($@"
                    select M_CAM.IDN, SINFO.IDNEX as SINFO_IDNEX, SINFO.DNE1 as SINFO_DNE1, M_CAM.KCAM, M_CAM.CAMID, M_CAM.CAMIDL, M_CAM.EXMD, M_CAM.SRC, M_CAM.ACTC
	                , M_CAM.KS, M_CAM.DTS, M_CAM.DTE, M_CAM.DTF, M_CAM.FST, M_CAM.DAT, M_CAM.UCD, M_CAM.UCS, M_CAM.UPS, M_CAM.UPD
	                , coalesce(M_CAM.NPDM, 0) as NPDM, coalesce(M_CAM.NPDM, 1) as NPDMCALC
                    , coalesce(M_CAM.NFSTO, 0) as NFSTO, coalesce(M_CAM.NFSTK, 0) as NFSTK, coalesce(M_CAM.NFSTA, 0) as NFSTA
	                , coalesce(M_CAM.NFSTP1O, 0) as NFSTP1O, coalesce(M_CAM.NFSTP1K, 0) as NFSTP1K
	                , coalesce(M_CAM.NFSTP2O, 0) as NFSTP2O, coalesce(M_CAM.NFSTP2P, 0) as NFSTP2P, coalesce(M_CAM.NFSTP2K, 0) as NFSTP2K
	                , coalesce(M_CAM.NFSTP3O, 0) as NFSTP3O, coalesce(M_CAM.NFSTP3K, 0) as NFSTP3K
                    from M_CAM
                    inner join SINFO on SINFO.IDN = M_CAM.IDN ");

                qb.Append($@"
                    where M_CAM.IDN = @IDN and M_CAM.FAU = 'X' and M_CAM.CAMID like @CAMID + '%' ");
                qb.Append($@") M_CAM ");
                qb.AddParam("CAMID", camIdMarker);
                qb.AddParam("IDN", idn);

                List<M_CAMEx> items = qb.Search<M_CAMEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CAMEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_CAM_GraphStatistic> GetGraphStatisticForAutomaticMassiveWorkOrder(string idn, List<string> kcams, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                if (kcams == null || kcams.Count == 0)
                {
                    throw new TrnDataInvalidKeyException();
                }

                qb.Append($@"select 
                    coalesce(SUM(Processes), 0) Processes,
                    coalesce(SUM(case when CSTATUS = 0 then 1 else 0 end), 0) Failed,
                    coalesce(SUM(case when CSTATUS = 1 then 1 else 0 end), 0) Working,
                    coalesce(SUM(case when CSTATUS = 99 then 1 else 0 end), 0) Completed
                
                    from (select
		                    MAX(case M_PROC.FST when 'K' then 0
							                    when 'O' then 99
							                    else 1
							                    end) CSTATUS,
		                    COUNT(M_PROC.KPROC) Processes
	                        from ( {string.Join(" union all ", kcams.Select((e, i) =>
                                    {
                                        qb.AddParam($"@KCAM{i}", e);
                                        return $" select @KCAM{i} KCAM, @IDN IDN ";
                            }))} ) CAMS

	                inner join M_PROC  on M_PROC.IDN = CAMS.IDN and M_PROC.KCAM = CAMS.KCAM
	                group by M_PROC.CODUTE, M_PROC.CODMSE) tb");

                qb.ApplyTopClause(maxItems);

                qb.AddParam("IDN", idn);

                List<M_CAM_GraphStatistic> items = qb.Search<M_CAM_GraphStatistic>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CAMEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_CAM_StatisticForAutomatic> GetStatisticWorkOrdersForAutomaticMassiveWorkOrder(string idn, List<string> kcams, DateTime refDate, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                if (kcams == null || kcams.Count == 0)
                {
                    throw new TrnDataInvalidKeyException();
                }

                qb.Append($@"select
		        SUM(case when M_PROC.FST = 'K' and M_PROC.UCD < @REFDATE then 0 else 1 end) Working,
		        SUM(case when M_PROC.FST = 'K' and M_PROC.UCD < @REFDATE then 1 else 0 end) Failed,
		        COUNT(*) Total,  M_PROC.CODMSE, M_PROC.CODUTE, max(M_PROC.KPROC) KPROC, M_PROC.IDN
                into #tmpCAMS
                from
		        ( {string.Join(" union all ", kcams.Select((e, i) =>
                    {
                        qb.AddParam($"@KCAM{i}", e);
                        return $" select @KCAM{i} KCAM, @IDN IDN ";
                    }))} ) CAMS
		        inner join M_PROC  on M_PROC.IDN = CAMS.IDN and M_PROC.KCAM = CAMS.KCAM
                group by M_PROC.IDN, M_PROC.CODMSE, M_PROC.CODUTE
                having (SUM(case when M_PROC.FST = 'K'  and M_PROC.UCD < @REFDATE then 1 else 0 end) = COUNT(*) ); 
                
                select t.Working, t.Failed, t.Total, t.CODMSE, t.CODUTE, M_PROC.DAT DAT
                from M_PROC inner join #tmpCAMS t on M_PROC.IDN = t.IDN and M_PROC.KPROC = t.KPROC

                drop table #tmpCAMS ");

                qb.ApplyTopClause(maxItems);

                qb.AddParam("IDN", idn);
                qb.AddParam("REFDATE", refDate.PackDateTimeLen(14));

                List<M_CAM_StatisticForAutomatic> items = qb.Search<M_CAM_StatisticForAutomatic>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_CAMEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_CAM Create(M_CAM item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                item.KCAM = qb.NewId(x => x.Idn(item.IDN).Sequence("M_CAM").Size(6));

                qb.Append(
                    @"insert into M_CAM (IDN, KCAM, CAMID, CAMIDL, EXMD, SRC, ACTC, KS, DTS, DTE, DTF, FST, DAT, NPDM, NFSTO, NFSTK, NFSTA, NFSTP1O, NFSTP1K, NFSTP2O, NFSTP2P, NFSTP2K, NFSTP3O, NFSTP3K, FAU, CCFG, UCS, UCD, UPS, UPD) values (@IDN, @KCAM, @CAMID, @CAMIDL, @EXMD, @SRC, @ACTC, @KS, @DTS, @DTE, @DTF, @FST, @DAT, @NPDM, @NFSTO, @NFSTK, @NFSTA, @NFSTP1O, @NFSTP1K, @NFSTP2O, @NFSTP2P, @NFSTP2K, @NFSTP3O, @NFSTP3K, @FAU, @CCFG, @UCS, @UCD, @UPS, @UPD) ");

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

        public static M_CAM UpdateStatistics(M_CAM item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                Normalize(item);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_CAM set UPS = @UPS, UPD = @UPD, NPDM = @NPDM, NFSTO = @NFSTO, NFSTK = @NFSTK, NFSTA = @NFSTA, NFSTP1O = @NFSTP1O, NFSTP1K = @NFSTP1K, NFSTP2O = @NFSTP2O, NFSTP2P = @NFSTP2P, NFSTP2K = @NFSTP2K, NFSTP3O = @NFSTP3O, NFSTP3K = @NFSTP3K where IDN = {item.IDN.GetParamValue()} and KCAM = {item.KCAM.GetParamValue()}");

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

        private static void Normalize(M_CAM item)
        {
            if (item.UCS.IsNullOrWhiteSpace())
                item.UCS = MdmConstants.MdmOperatorDescription;

            item.UCS = ORMHelper.NormalizeValue(item.UCS, 16);

            if (item.UPS.IsNullOrWhiteSpace())
                item.UPS = MdmConstants.MdmOperatorDescription;

            item.UPS = ORMHelper.NormalizeValue(item.UPS, 16);

            if (item.UPD == null)
                item.UPD = DateTime.Now;
        }

        public static int ComputeAndUpdateStatistics(M_CAMKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@"update M_CAM set FST = M_CAM_STAT.FST, DTF = M_CAM_STAT.DTF, NPDM = M_CAM_STAT.NPDM
                    , NFSTO = M_CAM_STAT.NFSTO, NFSTK = M_CAM_STAT.NFSTK, NFSTA = M_CAM_STAT.NFSTA
                    , NFSTP1O = M_CAM_STAT.NFSTP1O, NFSTP1K = M_CAM_STAT.NFSTP1K
                    , NFSTP2O = M_CAM_STAT.NFSTP2O, NFSTP2P = M_CAM_STAT.NFSTP2P, NFSTP2K = M_CAM_STAT.NFSTP2K
                    , NFSTP3O = M_CAM_STAT.NFSTP3O, NFSTP3K = M_CAM_STAT.NFSTP3K
                    , UPS = 'ND', UPD = '{DateTime.Now.GetDbValue(StringDateMode.yyyyMMddHHmmss)}'
                    from M_CAM
                    inner join (
	                    select *, (case when (NPDM = NENDED and (NFSTP3O + NFSTP3K + NFSTP3C) = NENDED) then 'F' else 'P' end) as FST
	                    from (
		                    select M_CAM.IDN, M_CAM.KCAM
		                    , max(M_PROC.DTF) as DTF
		                    , count(M_PROC.IDN) as NPDM
		                    , sum(case when M_PROC.FST in ('O', 'K', 'A') then 1 else 0 end) as NENDED
		                    , sum(case when M_PROC.FST = 'O' then 1 else 0 end) as NFSTO
		                    , sum(case when M_PROC.FST = 'K' then 1 else 0 end) as NFSTK
		                    , sum(case when M_PROC.FST = 'A' then 1 else 0 end) as NFSTA
		                    , sum(case when M_PROC.FSTP1 = 'O' then 1 else 0 end) as NFSTP1O
		                    , sum(case when M_PROC.FSTP1 = 'K' then 1 else 0 end) as NFSTP1K
		                    , sum(case when M_PROC.FSTP2 = 'O' then 1 else 0 end) as NFSTP2O
		                    , sum(case when M_PROC.FSTP2 = 'P' then 1 else 0 end) as NFSTP2P
		                    , sum(case when M_PROC.FSTP2 = 'K' then 1 else 0 end) as NFSTP2K
		                    , sum(case when M_PROC.FSTP3 = 'O' then 1 else 0 end) as NFSTP3O
		                    , sum(case when M_PROC.FSTP3 = 'K' then 1 else 0 end) as NFSTP3K
                            , sum(case when M_PROC.FSTP3 = 'C' then 1 else 0 end) as NFSTP3C
		                    from M_PROC
		                    inner join M_CAM on M_CAM.IDN = M_PROC.IDN and M_CAM.KCAM = M_PROC.KCAM and M_CAM.IDN = @IDN and M_CAM.KCAM = @KCAM
		                    group by M_CAM.IDN, M_CAM.KCAM
	                    ) M_CAM
                    ) M_CAM_STAT on M_CAM_STAT.IDN = M_CAM.IDN and M_CAM_STAT.KCAM = M_CAM.KCAM ");

                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KCAM", key.KCAM);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        //TODO: query usable only for SQL DB
        public static List<M_CAM> MarkInProgressItemsForProcessing(string marker, DateTime creationThreshold, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                List<M_CAM> items = new List<M_CAM>();

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update {queryMaxItems} M_CAM set PTAG = '{marker}' output inserted.*
                    from M_CAM
                    inner join (
	                    select M_CAM.IDN, M_CAM.KCAM
	                    from (
		                    select M_CAM.IDN, M_CAM.KCAM, coalesce(max(M_PROC.UCD),max(M_CAM.UCD)) as LASTUCD
		                    from M_CAM
		                    left join M_PROC on M_CAM.IDN = M_PROC.IDN and M_CAM.KCAM = M_PROC.KCAM
		                    where M_CAM.FST = '{MdmMassiveWorkOrderStatus.InProgress.GetDbValue()}' and M_CAM.PTAG is null
		                    group by M_CAM.IDN, M_CAM.KCAM
	                    ) M_CAM
	                    where LASTUCD < '{creationThreshold.GetDbValue(StringDateMode.yyyyMMddHHmmss)}'
                    ) M_CAM_FILTER on M_CAM_FILTER.IDN = M_CAM.IDN and M_CAM_FILTER.KCAM = M_CAM.KCAM ");

                items = qb.ExecuteWithOutput<M_CAM>();
                return items;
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

                qb.Append($"update M_CAM set PTAG = NULL where PTAG <= '{cleanupMarker}' ");

                int affectedRowsCount = qb.Execute();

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

                qb.Append($"update M_CAM set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");

                int affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UpdateStatusInfo(M_CAMKEY key, MdmMassiveWorkOrderStatus fst, DateTime? dtf, DateTime upd, string ups, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"update M_CAM set FST = @FST, DTF = @DTF, UPS = @UPS, UPD = @UPD where IDN = {key.IDN.GetParamValue()} and KCAM = {key.KCAM.GetParamValue()}");

                qb.AddParam("FST", fst);
                qb.AddParam("DTF", dtf.HasValue ? dtf.Value.GetDbValue(StringDateMode.yyyyMMddHHmmss) : null);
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
    }
}