using DBEnum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public partial class M_ILPQDB
    {
        private static void QueryBuilderLoadSearchForSql(ITrnQueryBuilder qb, MdmServiceKind service, List<MdmQuarterHourLoadProfileMeasureType> typqItems, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnDateTimeFilter timestamp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter sinfoDne1, TrnStringArrayFilter uteCodute, TrnDateTimeFilter uteDtpms, TrnBooleanFilter utcFsv, TrnStringArrayFilter mseCodmse, TrnStringArrayFilter xlutPrtDl, TrnDateTimeFilter mmuDtpl2G, TrnStringArrayFilter ntobjCodobj, MdmOrmPhysicalDeliveryPointCategory pprFcat, TrnEnumArrayFilter<MdmReadingInterval> utparTrtVas, TrnIntFilter utvPwf, TrnEnumArrayFilter<MdmLoadProfilePrevalidationResult> ilpqFstpv, TrnDateTimeFilter milpqDte, TrnIntFilter milpqPCT, TrnDateTimeFilter mireaDte, TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> meterCategory)
        {
            bool useSubquery = utparTrtVas.IsApplicable() || utvPwf.IsApplicable() || milpqPCT.IsApplicable() || utcFsv.IsApplicable();

            if (useSubquery)
            {
                qb.Append("select * from (");
            }

            qb.Append($@"select UTE.IDN, UTE.KUT, UTE.CODUTE, UTE.DTPMS, PPR.FCAT as PPR_FCAT, CAL.DTG as CAL_DTG
                    , NTOBJ.CODOBJ as NTOBJ_CODOBJ
                    , (case when UTPAR.VAS = 'Orario' then 'ORARIO' else ((case when UTPAR.VAS = 'Fasce' then 'FASCE' else null end)) end) as UTPAR_TRT_VAS 
                    , (case when UTC.IDN is not null and UTC.FSV is null then 'X' else null end) as ISACTIVE
                    , coalesce(UTV.PWR, UTE.PWM, 1) as UTV_PWR, coalesce(UTV.PWF, UTE.PWM, 1) as UTV_PWF
                    , SIZES.TYPQ as M_ILPQ_TYPQ
                    , MSE.CODMSE as MSE_CODMSE, coalesce(XLUT.DL,'') as XLUT_DL, MMU.DTPL2G as MMU_DTPL2G
                    , (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KAPI,1)<>0 then ISNULL(MMU.KAPI,1) else 1 end) else 1 end) as MMU_KAPI
                    , (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KASI,1)<>0 then ISNULL(MMU.KASI,1) else 1 end) else 1 end) as MMU_KASI
                    , (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVPI,1)<>0 then ISNULL(MMU.KVPI,1) else 1 end) else 1 end) as MMU_KVPI
                    , (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVSI,1)<>0 then ISNULL(MMU.KVSI,1) else 1 end) else 1 end) as MMU_KVSI
                    , M_ILPQ.FSTPV as M_ILPQ_FSTPV, M_ILPQ.NCO as M_ILPQ_NCO, M_ILPQ.NCG as M_ILPQ_NCG, M_ILPQ.NCK as M_ILPQ_NCK, M_ILPQ.NCE as M_ILPQ_NCE, M_ILPQ.AVOL as M_ILPQ_AVOL, M_ILPQ.DTE as M_ILPQ_DTE
	                , (case when M_ILPQ.IDN is null then 0 else 
	                    (((coalesce(M_ILPQ.NCO, 0) + coalesce(M_ILPQ.NCG, 0) + coalesce(M_ILPQ.NCK, 0)) * 100) / (coalesce(M_ILPQ.NCO, 0) + coalesce(M_ILPQ.NCG, 0) + coalesce(M_ILPQ.NCK, 0) + coalesce(M_ILPQ.NCE, 0))) 
                      end) as M_ILPQ_PCT
                    , M_IREA.DTE as M_IREA_DTE
                    , SINFO.DNE1 as SINFO_DNE1
                    , SINFO.TMZ as SINFO_TMZ
                    from UTE 
                    inner join SINFO on SINFO.IDN = UTE.IDN
                    inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                    inner join (
	                    select IDN, DTG 
	                    from CAL
	                    where 1=1 ");
            qb.AddFilterClause(keySinfo, "CAL");
            qb.AddFilterClause(timestamp, StringDateMode.yyyyMMdd, "CAL.DTG");

            qb.Append($@"
                    ) CAL on CAL.IDN = UTE.IDN
                    left join NTUTE on NTUTE.IDN = UTE.IDN and NTUTE.KUT = UTE.KUT and NTUTE.DTIN = (
		                select top 1 DTIN from NTUTE where NTUTE.IDN = UTE.IDN and NTUTE.KUT = UTE.KUT and CAL.DTG between NTUTE.DTIN and NTUTE.DTEN order by DTIN desc)
                    left join NTSTO STO1 ON STO1.IDN = NTUTE.IDN AND STO1.KOB = NTUTE.KOB AND CAL.DTG BETWEEN STO1.DTIN AND STO1.DTEN
                    left join NTSTO STO2 ON STO2.IDN = NTUTE.IDN AND STO2.KOB = STO1.KOBP AND CAL.DTG BETWEEN STO2.DTIN AND STO2.DTEN
                    left join NTOBJ ON NTOBJ.IDN = NTUTE.IDN AND NTOBJ.KOB = ISNULL(STO1.KCAB, STO2.KCAB)
                    left join UTPAR ON UTPAR.IDN = UTE.IDN and UTPAR.KUT = UTE.KUT and UTPAR.PAR = 'TRT' and CAL.DTG between UTPAR.DTIN and UTPAR.DTEN
                    left join UTC on UTC.IDN = UTE.IDN and UTC.KUC = (
                        select top 1 KUC from UTC 
                        where UTC.IDN = UTE.IDN and UTC.KUT = UTE.KUT and CAL.DTG between UTC.DCON and UTC.DCOF order by UTC.DCON desc)
                    left join UTV on UTV.IDN = UTE.IDN and UTV.KUC = UTC.KUC and UTV.KUV = (
                        select top 1 KUV from UTV 
                        where UTV.IDN = UTE.IDN and UTV.KUC = UTC.KUC and CAL.DTG between UTV.DVON and UTV.DVOF order by UTV.DVON desc)
                    cross join ( 
	                     {M_ILPQHelper.MapM_ILPQSizesForSql(typqItems)}
                    ) SIZES 
                    inner join MMU on MMU.IDN = UTE.IDN and MMU.KMU = (
                        select top 1 KMU from MMU 
	                    where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and CAL.DTG between MMU.DMON and MMU.DMOF order by DMON desc )
	                left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
	                left join KMTE on KMTE.KTE = MTM.KTE
                    inner join MSE on MSE.IDN = UTE.IDN and MSE.KSE = MMU.KSE
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.LKS = UTE.KS and XLUT.KLU = MSE.PRT
                    left join M_ILPQ on M_ILPQ.IDN = UTE.IDN and M_ILPQ.KSE = MMU.KSE and M_ILPQ.DTQ between CAL.DTG + '0000' and  CAL.DTG + '2359' and M_ILPQ.TYPQ = SIZES.TYPQ
                    left join M_IREA on M_IREA.IDN = MSE.IDN and M_IREA.KSE = MSE.KSE and left(M_IREA.DTCL,8) = CAL.DTG and M_IREA.TLE = 'G' and M_IREA.TYPL = SIZES.TYPL
                    where UTE.KS = '{service.GetDbValue()}' and PPR.FCAT not in ('{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}') ");

            qb.AddFilterClause(keyUte, "UTE");
            qb.AddFilterClause(keySinfo, "SINFO");
            qb.AddFilterClause(sinfoDne1, "SINFO.DNE1", DbType.String);
            qb.AddFilterClause(uteCodute, "UTE.CODUTE");
            qb.AddFilterClause(uteDtpms, StringDateMode.yyyyMMdd, "UTE.DTPMS");
            qb.AddFilterClause(mseCodmse, "MSE.CODMSE");
            qb.AddFilterClause(xlutPrtDl, "XLUT.DL");
            qb.AddFilterClause(mmuDtpl2G, StringDateMode.yyyyMMdd, "MMU.DTPL2G");
            qb.AddFilterClause(ntobjCodobj, "NTOBJ.CODOBJ");
            pprFcat.ComposeWhereConditionString(qb);
            qb.AddFilterClause(ilpqFstpv, "M_ILPQ.FSTPV");
            qb.AddFilterClause(milpqDte, StringDateMode.yyyyMMddHHmm, "M_ILPQ.DTE");
            qb.AddFilterClause(mireaDte, StringDateMode.yyyyMMddHHmm, "M_IREA.DTE");


            bool isGme = false;
            if (meterCategory != null && meterCategory.Value != null)
            {
                List<bool> kmte = new List<bool>();
                List<string> partialConditionMetercategory = new List<string>();
                for (int i = 0; i < meterCategory.Value.Count(); i++)
                {
                    switch (meterCategory.Value[i])
                    {
                        case MdmMeterCategoryForElectricServiceKind.Enel2G:
                            kmte.Add(true);
                            break;
                        case MdmMeterCategoryForElectricServiceKind.Enel1G:
                            kmte.Add(false);
                            break;
                        case MdmMeterCategoryForElectricServiceKind.GME:
                            isGme = true;
                            break;
                    }
                }
                if (kmte.Count > 0)
                {
                    if (kmte.Count == 1)
                    {
                        partialConditionMetercategory.Add($" ( KMTE.X2G { (kmte[0] ? " = 'X'" : " is null and KMTE.KTE is not null ") } )");
                    }
                    else
                    {
                        partialConditionMetercategory.Add($" KMTE.KTE is not null ");

                    }
                }
                if (isGme)
                {
                    partialConditionMetercategory.Add(" MTM.TTM = 'C' ");

                }
                qb.AddLine("and (" + string.Join(" Or ", partialConditionMetercategory) + ")");
            }

            if (useSubquery)
            {
                qb.Append(") UTEEX where 1=1");
                qb.AddFilterClause(utparTrtVas, "UTEEX.UTPAR_TRT_VAS");
                qb.AddFilterClause(utvPwf, "UTEEX.UTV_PWF");
                qb.AddFilterClause(milpqPCT, "UTEEX.M_ILPQ_PCT");

                if (utcFsv.IsApplicable() && utcFsv.Value.Value)
                    qb.AddLine("and UTEEX.ISACTIVE = 'X'");

                if (utcFsv.IsApplicable() && !utcFsv.Value.Value)
                    qb.AddLine("and UTEEX.ISACTIVE is null");
            }
        }

        private static void SearchMonthlyForSql(MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus, int maxItems, ITrnQueryBuilder qb, DateTime firstMonth, string ks, string yyyyMMddFrom, string yyyyMMddTo, bool innerJoinMmuMse, bool filterOnXlutTable)
        {
            // end: UTE_FILTER
            qb.Append($@" select UTE.IDN, UTE.CODUTE, UTE.DUT, SINFO.DNE1, SINFO.TMZ, coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, 'Q' GRAN, DTMAX, MSE.FMS as MSE_FMS
                    {M_ILPQHelper.BuildTab5(", (case when {0} > 0 then {1} else null end) as {2}", new string[] { "NCO", "TOT", "MONTHLY" }, 1, 12)} 
                    {M_ILPQHelper.BuildTab5(", {0}", new string[] { "NCO" }, 1, 12)}
                    {M_ILPQHelper.BuildTab5(", {0}", new string[] { "NCK" }, 1, 12)} 
                    {M_ILPQHelper.BuildTab5(", {0}", new string[] { "NCG" }, 1, 12)} 
                    {M_ILPQHelper.BuildTab5(", {0}", new string[] { "NCE" }, 1, 12)} 
                    , SIZE_CLASS ");

            // end: UTE_TOT_MO
            qb.Append($@"
                    from (
	                    select IDN, KUT, max(DTMAX) as DTMAX, max(SIZE_CLASS) SIZE_CLASS
                        , sum((case when YYYYMM = '{firstMonth.GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT01, sum((case when YYYYMM = '{firstMonth.AddMonths(1).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT02
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(2).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT03, sum((case when YYYYMM = '{firstMonth.AddMonths(3).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT04
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(4).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT05, sum((case when YYYYMM = '{firstMonth.AddMonths(5).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT06
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(6).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT07, sum((case when YYYYMM = '{firstMonth.AddMonths(7).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT08
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(8).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT09, sum((case when YYYYMM = '{firstMonth.AddMonths(9).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT10
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(10).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT11, sum((case when YYYYMM = '{firstMonth.AddMonths(11).GetDbValue(StringDateMode.yyyyMM)}' then TOT else 0 end)) as TOT12
	                    , sum((case when YYYYMM = '{firstMonth.GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO01, sum((case when YYYYMM = '{firstMonth.AddMonths(1).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO02
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(2).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO03, sum((case when YYYYMM = '{firstMonth.AddMonths(3).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO04
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(4).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO05, sum((case when YYYYMM = '{firstMonth.AddMonths(5).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO06
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(6).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO07, sum((case when YYYYMM = '{firstMonth.AddMonths(7).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO08
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(8).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO09, sum((case when YYYYMM = '{firstMonth.AddMonths(9).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO10
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(10).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO11, sum((case when YYYYMM = '{firstMonth.AddMonths(11).GetDbValue(StringDateMode.yyyyMM)}' then NCO else 0 end)) as NCO12
                        , sum((case when YYYYMM = '{firstMonth.GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK01, sum((case when YYYYMM = '{firstMonth.AddMonths(1).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK02
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(2).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK03, sum((case when YYYYMM = '{firstMonth.AddMonths(3).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK04
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(4).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK05, sum((case when YYYYMM = '{firstMonth.AddMonths(5).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK06
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(6).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK07, sum((case when YYYYMM = '{firstMonth.AddMonths(7).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK08
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(8).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK09, sum((case when YYYYMM = '{firstMonth.AddMonths(9).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK10
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(10).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK11, sum((case when YYYYMM = '{firstMonth.AddMonths(11).GetDbValue(StringDateMode.yyyyMM)}' then NCK else 0 end)) as NCK12
                        , sum((case when YYYYMM = '{firstMonth.GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG01, sum((case when YYYYMM = '{firstMonth.AddMonths(1).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG02
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(2).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG03, sum((case when YYYYMM = '{firstMonth.AddMonths(3).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG04
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(4).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG05, sum((case when YYYYMM = '{firstMonth.AddMonths(5).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG06
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(6).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG07, sum((case when YYYYMM = '{firstMonth.AddMonths(7).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG08
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(8).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG09, sum((case when YYYYMM = '{firstMonth.AddMonths(9).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG10
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(10).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG11, sum((case when YYYYMM = '{firstMonth.AddMonths(11).GetDbValue(StringDateMode.yyyyMM)}' then NCG else 0 end)) as NCG12
                        , sum((case when YYYYMM = '{firstMonth.GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE01, sum((case when YYYYMM = '{firstMonth.AddMonths(1).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE02
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(2).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE03, sum((case when YYYYMM = '{firstMonth.AddMonths(3).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE04
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(4).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE05, sum((case when YYYYMM = '{firstMonth.AddMonths(5).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE06
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(6).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE07, sum((case when YYYYMM = '{firstMonth.AddMonths(7).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE08
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(8).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE09, sum((case when YYYYMM = '{firstMonth.AddMonths(9).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE10
                        , sum((case when YYYYMM = '{firstMonth.AddMonths(10).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE11, sum((case when YYYYMM = '{firstMonth.AddMonths(11).GetDbValue(StringDateMode.yyyyMM)}' then NCE else 0 end)) as NCE12 ");

            // end: UTEMSE
            qb.Append($@"


	                    from (
							select  UTEMSE.IDN, UTEMSE.KUT, LEFT(CAL.DTG, 6) as YYYYMM, max(M_ILPQ.DTE) as DTMAX
									, sum((case when M_ILPQ.NCO is null then 0 else M_ILPQ.NCO end)) as NCO
									, sum((case when M_ILPQ.NCK is null then 0 else M_ILPQ.NCK end)) as NCK
									, sum((case when M_ILPQ.NCG is null then 0 else M_ILPQ.NCG end)) as NCG
									, sum((case when M_ILPQ.NCE is null then 96 else M_ILPQ.NCE end)) as NCE
									, sum((ROUND(
										(
											M_ILPQ.AVOL 
											* RATIO
										), 2))) as TOT 
                             , MAX(SIZE_CLASS) SIZE_CLASS                           
							from (
							select distinct top {maxItems} UTE.IDN, UTE.KUT, MSE.KSE, {MSEHelper.GetSelectMseMmuMtmKmte_SIZE_CLASSForSql()} ,
								((case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') 
																then (case when ISNULL(MMU.KAPI,1)<>0 then ISNULL(MMU.KAPI,1) else 1 end) 
																else 1 end) 
																/ (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') 
																then (case when ISNULL(MMU.KASI,1)<>0 then ISNULL(MMU.KASI,1) else 1 end) 
																else 1 end))
															* ((case when (MTM.TTM = 'C') 
																then (case when ISNULL(MMU.KVPI,1)<>0 then ISNULL(MMU.KVPI,1) else 1 end) 
																else 1 end) 
																/ (case when (MTM.TTM = 'C') 
																then (case when ISNULL(MMU.KVSI,1)<>0 then ISNULL(MMU.KVSI,1) else 1 end) 
																else 1 end)) RATIO, MMU.DMON, MMU.DMOF
							from UTE                     

                            {M_ILPQHelper.JoinSubQueryUTETableWithoutM_ILPQForSql("UTE", yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable)} 
                            where UTE.KS ='{ks}' and PPR.FCAT not in ('{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}')


                     ");

            qb.AddFilterClause(keySinfo, "SINFO");
            qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
            qb.AddFilterClause(codute, "UTE.CODUTE");
            qb.AddFilterClause(dut, "UTE.DUT");
            qb.AddFilterClause(codmse, "MSE.CODMSE");
            qb.AddFilterClause(meterBrand, "MSE.MAM");
            qb.AddFilterClause(meterModel, "MSE.MOM");
            qb.AddFilterClause(meterHesProtocol, "XLUT.DL");
            qb.AddFilterClause(noGasPhysicalQuantityRange, "UTE.XMB");
            qb.AddFilterClause(deviceStatus, "MSE.FMS");
            if (meterSizeClass.IsApplicable())
            {
               var lstClass = meterSizeClass.Value.Select((t, i) => {
                    qb.AddParam("SIZE_CLASS_" + i, t);
                    return "@SIZE_CLASS_" + i;
                });
                qb.Append($@" and {MSEHelper.GetSelectMseMmuMtmKmte_SIZE_CLASSWithoutAliasSql()} in ( {string.Join(",", lstClass)}) ");                                
            }
            if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Low)
                qb.Append(" and UTE.XMB is null ");
            else if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Medium)
                qb.Append(" and UTE.XMB = 'X' ");
            qb.Append($@" 
                                
	                        ) UTEMSE ");
            // end: UTEMSE

            qb.Append($@"
			        inner join CAL on CAL.IDN = UTEMSE.IDN and CAL.DTG between '{yyyyMMddFrom}' and '{yyyyMMddTo}'  
                            { (innerJoinMmuMse ? " and CAL.DTG >= UTEMSE.DMON and CAL.DTG <= UTEMSE.DMOF " : "") }
							left join M_ILPQ on M_ILPQ.IDN = UTEMSE.IDN and M_ILPQ.KSE = UTEMSE.KSE  and M_ILPQ.DTQ between CAL.DTG + '0000' and CAL.DTG + '5959'
							and M_ILPQ.DTQ between '{yyyyMMddFrom + "0000"}' and '{yyyyMMddTo + "5959"}'  
							and M_ILPQ.TYPQ = '{measureType.GetDbValue()}'

					");

            //if (source != null && source.IsApplicable())
            //    qb.Append($@" and M_ILPQ.RSRC in ({string.Join(",", source.Value.Select(x => ($"'{x.GetDbValue()}'")).ToArray())})");
            qb.Append($@"		
                    group by UTEMSE.IDN, UTEMSE.KUT, LEFT(CAL.DTG, 6)
		                ) UTE_TOT_MO 
                    ");
            // end: UTE_TOT_MO

            qb.Append($@"
		                group by IDN, KUT        
                    ) UTE_FILTER ");
            // end: UTE_FILTER

            qb.Append($@"
                    {M_ILPQHelper.JoinQueryUTETableForSql("UTE_FILTER", yyyyMMddFrom, yyyyMMddTo)}");



            //qb.ApplyTopClause(maxItems);
        }

        private static void SearchDailyForSql(MdmServiceKind service, DateTime date, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmExternalDataSource> source, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus, int maxItems, ITrnQueryBuilder qb, string yyyyMM, string yyyyMMddFrom, string yyyyMMddTo, bool innerJoinMmuMse, bool filterOnXlutTable)
        {
            M_ILPQHelper.DailySearchQbForSql(qb, service, date, innerJoinMmuMse,
                                       filterOnXlutTable,
                                       yyyyMMddFrom, yyyyMMddTo, yyyyMM, measureType, source);

            qb.AddFilterClause(keySinfo, "SINFO");
            qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
            qb.AddFilterClause(codute, "UTE.CODUTE");
            qb.AddFilterClause(dut, "UTE.DUT");
            qb.AddFilterClause(codmse, "MSE.CODMSE");
            qb.AddFilterClause(meterBrand, "MSE.MAM");
            qb.AddFilterClause(meterModel, "MSE.MOM");
            qb.AddFilterClause(meterHesProtocol, "XLUT.DL");
            qb.AddFilterClause(noGasPhysicalQuantityRange, "UTE.XMB");
            qb.AddFilterClause(deviceStatus, "MSE.FMS");

            M_ILPQHelper.DailySearchQbLogicsForSql(qb, gasPhysicalQuantityRange, source);

            qb.Append($@"{M_ILPQHelper.JoinQueryUTETableForSql("UTE_FILTER", yyyyMMddFrom, yyyyMMddTo)}");

            if (meterSizeClass.IsApplicable())
            {
                qb.Append($@" where 1=1  ");
                qb.AddFilterClause(meterSizeClass, "SIZE_CLASS");
            }

            qb.ApplyTopClause(maxItems);
        }

        private static void SearchHourlyForSql(MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmExternalDataSource> source, int maxItems, ITrnQueryBuilder qb, string ks, string correctionFactor, string yyyyMMddFrom, string yyyyMMddTo, bool innerJoinMmuMse, bool filterOnXlutTable)
        {
            qb.Append($@"select UTE.IDN, UTE.CODUTE, UTE.DUT, SINFO.DNE1, SINFO.TMZ, coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, 'Q' GRAN, UTE_FILTER.DTG, UTE_FILTER.RSRC, UTE_FILTER.DTE, M_IUTD.VAL tariffValue, WEEKT
                    {M_ILPQHelper.BuildTab5(", (case when {0} = 1 then null else {1} end) as {2}", new string[] { "VAL", "TOT", "HOURLY" })}
                    {M_ILPQHelper.BuildTab5(", {0} as {1}", new string[] { "VAL", "VALIDITY" })} ");

            // start: UTE_FILTER
            qb.Append($@"
                    from (	      
		                select A.IDN, A.KUT, A.DTG, A.RSRC, A.DTE, max(WEEKT) WEEKT
                        {M_ILPQHelper.BuildTab6(", ROUND((sum({0}15 + {0}30 + {0}45 + {1}00))" + correctionFactor + ", 2) as {2}", new string[] { "-1H", "H", "TOT" })}  
          			    {M_ILPQHelper.BuildTab6(@", (case when {0}00VAL + {0}00AS = 'OY' then 2 when {0}00VAL + {0}00AS = 'ON' then 4 when {0}00VAL + {0}00AS = 'KY' then 3 when {0}00VAL + {0}00AS = 'KN' then 5 when {0}00VAL + {0}00AS = 'IY' then 6 when {0}00VAL + {0}00AS = 'IN' then 7 else 1 end ) as {1}", new string[] { "C", "VAL" })} ");

            // start: A
            qb.Append($@"
                        from (
				            select B.IDN, B.KUT, B.DTG, B.RSRC, B.DTE, B.KAPI, B.KASI, B.KVPI, B.KVSI, B.WEEKT	
                            {M_ILPQHelper.BuildTab7(", {0}15, {0}30, {0}45, {1}00", new string[] { "-1H", "H" })} 
                            {M_ILPQHelper.BuildTab7(@", (case when {0}15 = '2' and {0}30 = '2' and {0}45 = '2' and {1}00 = '2' then 'N' when {0}15 in ('1', '3') or {0}30 in ('1', '3') or {0}45 in ('1', '3') or {1}00 in ('1', '3') then 'K' when {0}15 in ('4', '5') or {0}30 in ('4', '5') or {0}45 in ('4', '5') or {1}00 in ('4', '5') then 'I' else 'O' end) as {1}00VAL", new string[] { "-1C", "C" })}
                            {M_ILPQHelper.BuildTab7(",	(case when {0}15 != '2' and {0}30 != '2' and {0}45 != '2' and {1}00 != '2' then 'Y' else 'N' end) as {1}00AS", new string[] { "-1C", "C" })} ");

            // start: B
            qb.Append($@"
                            from (
			                    select UTE.IDN, UTE.KUT, CAL.DTG, M_ILPQ.RSRC, M_ILPQ.DTE
							    , (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KAPI,1)<>0 then ISNULL(MMU.KAPI,1) else 1 end) else 1 end) as KAPI
							    , (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KASI,1)<>0 then ISNULL(MMU.KASI,1) else 1 end) else 1 end) as KASI
							    , (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVPI,1)<>0 then ISNULL(MMU.KVPI,1) else 1 end) else 1 end) as KVPI
							    , (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVSI,1)<>0 then ISNULL(MMU.KVSI,1) else 1 end) else 1 end) as KVSI
                                , case CAL.WKD 
                                    when 7 then '7'
                                    when 6 then case when CAL.FTG = 'F' then 'F' else '6' end
                                    else case when CAL.FTG = 'L' then cast(CAL.WKD as char(1)) else CAL.FTG end
                                    end WEEKT
                                {M_ILPQHelper.BuildTab8(", coalesce({0}15, 0) as {0}15, coalesce({0}30, 0) as {0}30, coalesce({0}45, 0) as {0}45, coalesce({1}00, 0) as {1}00", new string[] { "-1H", "H" })} 
                                {M_ILPQHelper.BuildTab8(", coalesce({0}15, 2) as {0}15, coalesce({0}30, 2) as {0}30, coalesce({0}45, 2) as {0}45, coalesce({1}00, 2) as {1}00", new string[] { "-1C", "C" })}     
                                from UTE                     
                                {M_ILPQHelper.JoinSubQueryUTETableForSql("UTE", measureType, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable, source)} 
                                where UTE.KS ='{ks}' and PPR.FCAT not in ('{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}') ");

            qb.AddFilterClause(keySinfo, "SINFO");
            qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
            qb.AddFilterClause(codute, "UTE.CODUTE");
            qb.AddFilterClause(dut, "UTE.DUT");
            qb.AddFilterClause(codmse, "MSE.CODMSE");
            qb.AddFilterClause(meterBrand, "MSE.MAM");
            qb.AddFilterClause(meterModel, "MSE.MOM");
            qb.AddFilterClause(meterHesProtocol, "XLUT.DL");
            qb.AddFilterClause(noGasPhysicalQuantityRange, "UTE.XMB");

            if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Low)
                qb.Append(" and UTE.XMB is null ");
            else if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Medium)
                qb.Append(" and UTE.XMB = 'X' ");

            qb.Append($@"
                            ) B
                        ) A ");
            // end: B & A
            qb.Append($@"
		                group by A.IDN, A.KUT, A.DTG, A.RSRC, A.DTE, A.KAPI, A.KASI, A.KVPI, A.KVSI{M_ILPQHelper.BuildNoFormat(", A.{0}00VAL, A.{0}00AS", new string[] { "C" })}        
                    ) UTE_FILTER ");
            // end: UTE_FILTER

            qb.Append($@"
                    {M_ILPQHelper.JoinQueryUTETableForSql("UTE_FILTER", yyyyMMddFrom, yyyyMMddTo)}
                left join M_IUTD on UTE_FILTER.idn = M_IUTD.IDN and UTE_FILTER.KUT = M_IUTD.KUT and M_IUTD.DTA = (select max(iutdI.DTA) DTA from M_IUTD iutdI where UTE_FILTER.idn = iutdI.IDN and UTE_FILTER.KUT = iutdI.KUT and iutdI.DTA <= UTE_FILTER.DTG + '000000'  ) ");

            qb.ApplyTopClause(maxItems);
        }

        private static void SearchQuarterHourlyForSql(MdmServiceKind service, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmExternalDataSource> source, int maxItems, ITrnQueryBuilder qb, string ks, string yyyyMMddFrom, string yyyyMMddTo, bool innerJoinMmuMse, bool filterOnXlutTable)
        {
            qb.Append($@"select UTE.IDN, UTE.CODUTE, UTE.DUT, SINFO.DNE1, SINFO.TMZ, coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, 'Q' GRAN, UTE_FILTER.DTG, UTE_FILTER.RSRC, UTE_FILTER.DTE, M_IUTD.VAL TariffValue, UTE_FILTER.WEEKT, CFGNEG.VALPARAM DefaultTariff, 
                  CASE UTE.KS WHEN 'G' THEN SINFO.OFG WHEN 'E' THEN SINFO.OFE WHEN 'H' THEN SINFO.OFH ELSE 1 END EndHourDay ");
            if (service == MdmServiceKind.Electric)
                qb.Append($@" 
                    {M_ILPQHelper.BuildTab5(", ROUND({0}15 * (1.0 * CALC_KAPI / CALC_KASI) * (1.0 * CALC_KVPI / CALC_KVSI), 2) as {1}15, ROUND({0}30 * (1.0 * CALC_KAPI / CALC_KASI) * (1.0 * CALC_KVPI / CALC_KVSI), 2) as {1}30, ROUND({0}45 * (1.0 * CALC_KAPI / CALC_KASI) * (1.0 * CALC_KVPI / CALC_KVSI), 2) as {1}45, ROUND({2}00 * (1.0 * CALC_KAPI / CALC_KASI) * (1.0 * CALC_KVPI / CALC_KVSI), 2) as {3}00", new string[] { "-1H", "-1QHOURLY", "H", "QHOURLY" })} ");
            else
                qb.Append($@"
                    {M_ILPQHelper.BuildTab5(", {0}15 as {1}15, {0}30 as {1}30, {0}45 as {1}45, {2}00 as {3}00", new string[] { "-1H", "-1QHOURLY", "H", "QHOURLY" })}");

            qb.Append($@"                  
                    {M_ILPQHelper.BuildTab5(", {0}15 as {1}15, {0}30 as {1}30, {0}45 as {1}45, {2}00 as {3}00", new string[] { "-1C", "-1VALIDITY", "C", "VALIDITY" })} 
                    ");
            qb.Append($@"
                    from (
		                select UTE.IDN, UTE.KUT, CAL.DTG, M_ILPQ.RSRC, M_ILPQ.DTE
						, (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KAPI,1)<>0 then ISNULL(MMU.KAPI,1) else 1 end) else 1 end) as CALC_KAPI
						, (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KASI,1)<>0 then ISNULL(MMU.KASI,1) else 1 end) else 1 end) as CALC_KASI
						, (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVPI,1)<>0 then ISNULL(MMU.KVPI,1) else 1 end) else 1 end) as CALC_KVPI
						, (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVSI,1)<>0 then ISNULL(MMU.KVSI,1) else 1 end) else 1 end) as CALC_KVSI
                        , case CAL.WKD 
                                when 7 then '7'
                                when 6 then case when CAL.FTG = 'F' then 'F' else '6' end
                                else case when CAL.FTG = 'L' then cast(CAL.WKD as char(1)) else CAL.FTG end

                                end WEEKT
                        {M_ILPQHelper.BuildTab6(", {0}15, {0}30, {0}45, {1}00", new string[] { "-1H", "H" })} 
                        {M_ILPQHelper.BuildTab6(", coalesce({0}15, '2') as {0}15, coalesce({0}30, '2') as {0}30, coalesce({0}45, '2') as {0}45, coalesce({1}00, '2') as {1}00", new string[] { "-1C", "C" })} 
                        from UTE                     
                        {M_ILPQHelper.JoinSubQueryUTETableForSql("UTE", measureType, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable, source)} 
                        where UTE.KS ='{ks}' and PPR.FCAT not in ('{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}') ");

            qb.AddFilterClause(keySinfo, "SINFO");
            qb.AddFilterClause(companyDescription, "SINFO.DNE1", DbType.String);
            qb.AddFilterClause(codute, "UTE.CODUTE");
            qb.AddFilterClause(dut, "UTE.DUT");
            qb.AddFilterClause(codmse, "MSE.CODMSE");
            qb.AddFilterClause(meterBrand, "MSE.MAM");
            qb.AddFilterClause(meterModel, "MSE.MOM");
            qb.AddFilterClause(meterHesProtocol, "XLUT.DL");
            qb.AddFilterClause(noGasPhysicalQuantityRange, "UTE.XMB");

            if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Low)
                qb.Append(" and UTE.XMB is null ");
            else if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Medium)
                qb.Append(" and UTE.XMB = 'X' ");

            qb.Append($@"
                    ) UTE_FILTER ");
            // end: UTE_FILTER

            qb.Append($@"
                    {M_ILPQHelper.JoinQueryUTETableForSql("UTE_FILTER", yyyyMMddFrom, yyyyMMddTo)}
                    left join M_IUTD on UTE_FILTER.idn = M_IUTD.IDN and UTE_FILTER.KUT = M_IUTD.KUT and M_IUTD.DTA = (select max(iutdI.DTA) DTA from M_IUTD iutdI where UTE_FILTER.idn = iutdI.IDN and UTE_FILTER.KUT = iutdI.KUT and iutdI.DTA <= UTE_FILTER.DTG + '000000'  ) 
                    left join CFGNEG on UTE_FILTER.idn = CFGNEG.IDN and 'WOT' + UTE_FILTER.WEEKT = CFGNEG.PARAM
                    ");

            qb.ApplyTopClause(maxItems);
        }

        private static List<M_ILPQChartEx> SearchforM_ILPQChartExForSql(MdmServiceKind service, List<MdmQuarterHourLoadProfileMeasureType> typqItems, TrnDateTimeFilter timestamp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, ITrnQueryBuilder qb, string[] typls)
        {
            qb.Append(@$"
                    select M_ILPQ.IDN, KSE, DTQ, DTG as DTQD, TYPQ
                    , (case when ((coalesce(M_ILPQ.NCO, 0) + coalesce(M_ILPQ.NCG, 0) + coalesce(M_ILPQ.NCK, 0)) * 100) / (coalesce(M_ILPQ.NCO, 0) + coalesce(M_ILPQ.NCG, 0) + coalesce(M_ILPQ.NCK, 0) + coalesce(M_ILPQ.NCE, 0)) = 100 then 'A' else 'M' end) as PCT 
                    into #tmpM_ILPQ 
                    from M_ILPQ
	                inner join CAL on CAL.IDN = M_ILPQ.IDN and CAL.DTG = substring(DTQ,1,8)
                    where DTQ between @DtgFrom + '0000' and @DtgTo + '9999' 
                    ");

            qb.AddFilterClause(keySinfo, "M_ILPQ");

            qb.Append(@$"
                    and TYPQ in ('{string.Join("','", typqItems.Select(tt => tt.GetDbValue()))}');

                    alter table #tmpM_ILPQ add constraint tmpM_ILPQ_pk_ primary key clustered (IDN, KSE, TYPQ, DTQD, PCT);
                                    
                    select M_IREA.IDN, KSE, DTCL, DTG as DTCLD, TYPL
                    into #tmpM_IREA 
                    from M_IREA 
	                inner join CAL on CAL.IDN = M_IREA.IDN and CAL.DTG = substring(DTCL,1,8)
                    where M_IREA.DTCL between @DtgFrom + '0000' and @DtgTo + '9999' 
					and M_IREA.TLE = 'G' 
                     ");

            qb.AddFilterClause(keySinfo, "M_IREA");

            qb.Append(@$"
                    and M_IREA.TYPL in ('{string.Join("', '", typls)}');

                    alter table #tmpM_IREA add constraint tmpM_IREA_pk_ primary key clustered (IDN, KSE, DTCLD, TYPL);

                    select SERIES_ROW.IDN, SERIES_ROW.CAL_DTG as DTG, SERIES_ROW.TYPQ as M_ILPQ_TYPQ
                    , sum(SERIES_ROW.ALL_OK) as SERIES1, sum(SERIES_ROW.ALL_NO) as SERIES2
                    , sum(SERIES_ROW.NOTALL_OK) as SERIES3, sum(SERIES_ROW.NOTALL_NO) as SERIES4
                    , sum(SERIES_ROW.NO_OK) as SERIES5, sum(SERIES_ROW.NO_NO) as SERIES6
                    , max(SERIES_ROW.SINFO_DNE1) SINFO_DNE1
                    from (
                        select DATA_ROW.IDN, DATA_ROW.SINFO_DNE1, DATA_ROW.CAL_DTG, DATA_ROW.TYPQ
	                    , (case when ((DATA_ROW.M_ILPQ_PCT = 'A') and (DATA_ROW.M_IREA_EXISTS = 'Y')) then 1 else 0 end) as ALL_OK
	                    , (case when ((DATA_ROW.M_ILPQ_PCT = 'A') and (DATA_ROW.M_IREA_EXISTS = 'N')) then 1 else 0 end) as ALL_NO
	                    , (case when ((DATA_ROW.M_ILPQ_PCT = 'M') and (DATA_ROW.M_IREA_EXISTS = 'Y')) then 1 else 0 end) as NOTALL_OK
	                    , (case when ((DATA_ROW.M_ILPQ_PCT = 'M') and (DATA_ROW.M_IREA_EXISTS = 'N')) then 1 else 0 end) as NOTALL_NO
	                    , (case when ((DATA_ROW.M_ILPQ_PCT = 'Z') and (DATA_ROW.M_IREA_EXISTS = 'Y')) then 1 else 0 end) as NO_OK
	                    , (case when ((DATA_ROW.M_ILPQ_PCT = 'Z') and (DATA_ROW.M_IREA_EXISTS = 'N')) then 1 else 0 end) as NO_NO
	                    from ( 
			                select  CAL.IDN,
			                CAL.DTG as CAL_DTG,
			                SINFO.DNE1 as SINFO_DNE1,
			                MSE.KSE, SIZES.TYPQ, SIZES.TYPL
			                , coalesce(M_ILPQ.PCT, 'Z') M_ILPQ_PCT
			                , (case when M_IREA.IDN is not null then 'Y' else 'N' end) as M_IREA_EXISTS
						    from UTE 
						    inner join SINFO on SINFO.IDN = UTE.IDN
						    inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
							inner join (
                                select IDN, DTG
                                from CAL
                                where 1=1 ");

            qb.AddFilterClause(keySinfo, "CAL");
            qb.AddFilterClause(timestamp, StringDateMode.yyyyMMdd, "CAL.DTG");

            qb.Append(@$"
                            ) CAL on CAL.IDN = UTE.IDN								
							cross join ( 
									{M_ILPQHelper.MapM_ILPQSizesForSql(typqItems)}
							) SIZES ");
            // inner join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and CAL.DTG between MMU.DMON and MMU.DMOF
            qb.Append(@$"
							inner join MMU on MMU.IDN = UTE.IDN and MMU.KMU = (
								select top 1 KMU from MMU 
								where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and CAL.DTG between MMU.DMON and MMU.DMOF order by DMON desc 
                            )
							inner join MSE on MSE.IDN = UTE.IDN and MSE.KSE = MMU.KSE
			                left join #tmpM_ILPQ M_ILPQ on M_ILPQ.IDN = MSE.IDN and M_ILPQ.KSE = MSE.KSE and M_ILPQ.DTQD = CAL.DTG and M_ILPQ.TYPQ = SIZES.TYPQ
			                left join #tmpM_IREA M_IREA on M_IREA.IDN = MSE.IDN and M_IREA.KSE = MSE.KSE and M_IREA.DTCLD = CAL.DTG and M_IREA.TYPL = SIZES.TYPL			
							where UTE.KS = '{service.GetDbValue()}' and PPR.FCAT not in ('C') 
                ");

            qb.AddFilterClause(keySinfo, "UTE");

            qb.Append(@$"
						) DATA_ROW
                    ) SERIES_ROW
                    group by SERIES_ROW.IDN, SERIES_ROW.CAL_DTG, SERIES_ROW.TYPQ
                    order by CAL_DTG 
					option (force order);

                    drop table #tmpM_ILPQ;
                    drop table #tmpM_IREA;   
                ");

            if (timestamp.Mode == TrnFilterMode.Between)
            {
                qb.AddParam("@DtgFrom", timestamp.FromValue.Value.ToString("yyyyMMdd"));
                qb.AddParam("@DtgTo", timestamp.ToValue.Value.ToString("yyyyMMdd"));
            }
            else
            {
                qb.AddParam("@DtgFrom", timestamp.Value.Value.ToString("yyyyMMdd"));
                qb.AddParam("@DtgTo", timestamp.Value.Value.ToString("yyyyMMdd"));
            }

            List<M_ILPQChartEx> items = qb.Search<M_ILPQChartEx>();
            return items;
        }

        private static void BuildSearchforUTELoadProfileInfoForSql(MdmServiceKind service, List<MdmQuarterHourLoadProfileMeasureType> typqListFilter, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnDateTimeFilter timestamp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter sinfoDne1, TrnStringArrayFilter uteCodute, ITrnQueryBuilder qb)
        {
            qb.Append($@"select UTE_MMU.IDN, UTE_MMU.KUT, UTE_MMU.CODUTE, UTE_MMU.DTG as CAL_DTG
                    , SIZES.TYPQ as M_ILPQ_TYPQ
                    , (case when M_ILPQ.IDN is not null then 'X' else null end) as ERAW, M_ILPDE.VER as M_ILPDE_VER
                    , SINFO.DNE1 as SINFO_DNE1
                    , SINFO.TMZ as SINFO_TMZ
                    from (
	                    select UTE.IDN, UTE.KUT, UTE.CODUTE, MMU.KSE, MMU.KMU, CAL.DTG
	                    from UTE
	                    inner join SINFO on SINFO.IDN = UTE.IDN
	                    inner join (
			                select IDN, DTG 
			                from CAL
	                        where 1=1 ");
            qb.AddFilterClause(keySinfo, "CAL");
            qb.AddFilterClause(timestamp, StringDateMode.yyyyMMdd, "CAL.DTG");

            qb.Append($@"
                        ) CAL on CAL.IDN = UTE.IDN
	                    inner join MMU on MMU.IDN = UTE.IDN and MMU.KMU = (
			                select top 1 KMU from MMU 
			                where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and CAL.DTG between MMU.DMON and MMU.DMOF order by DMON desc )
	                    where UTE.KS = '{service.GetDbValue()}' ");

            qb.AddFilterClause(keyUte, "UTE");
            qb.AddFilterClause(keySinfo, "SINFO");
            qb.AddFilterClause(sinfoDne1, "SINFO.DNE1", DbType.String);
            qb.AddFilterClause(uteCodute, "UTE.CODUTE");

            qb.Append($@"
                    ) UTE_MMU
                    inner join SINFO on SINFO.IDN = UTE_MMU.IDN
                    cross join ( 
	                     {M_ILPQHelper.MapM_ILPQSizesForSql(typqListFilter)}
                    ) SIZES 
                    left join M_ILPQ on M_ILPQ.IDN = UTE_MMU.IDN and M_ILPQ.KSE = UTE_MMU.KSE and LEFT(M_ILPQ.DTQ,8) = UTE_MMU.DTG and M_ILPQ.TYPQ = SIZES.TYPQ
                    left join M_ILPDE on M_ILPDE.IDN = UTE_MMU.IDN and M_ILPDE.KMU = UTE_MMU.KMU and M_ILPDE.DTQ = UTE_MMU.DTG and M_ILPDE.TYPQ = SIZES.TYPQ");
        }
    }
}
