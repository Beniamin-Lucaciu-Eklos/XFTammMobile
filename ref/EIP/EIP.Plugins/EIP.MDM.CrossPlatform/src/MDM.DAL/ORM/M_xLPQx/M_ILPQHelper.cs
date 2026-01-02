using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public enum DailySearchMode
    {
        DailyLoadProfile,
        DailyRejectedLoadProfile
    }

    internal static class M_ILPQHelper
    {
        public static List<MdmQuarterHourLoadProfileMeasureType> MeasureTypesForMdmm = new List<MdmQuarterHourLoadProfileMeasureType>()
            {
                            MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                            MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                            MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export,
                            MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export
            };

        public static string[] loadProfileValues = new string[] { "H0015", "H0030", "H0045", "H0100", "H0115", "H0130", "H0145", "H0200", "H0215", "H0230", "H0245", "H0300", "H0315", "H0330", "H0345", "H0400", "H0415", "H0430", "H0445", "H0500", "H0515", "H0530", "H0545", "H0600", "H0615", "H0630", "H0645", "H0700", "H0715", "H0730", "H0745", "H0800", "H0815", "H0830", "H0845", "H0900", "H0915", "H0930", "H0945", "H1000", "H1015", "H1030", "H1045", "H1100", "H1115", "H1130", "H1145", "H1200", "H1215", "H1230", "H1245", "H1300", "H1315", "H1330", "H1345", "H1400", "H1415", "H1430", "H1445", "H1500", "H1515", "H1530", "H1545", "H1600", "H1615", "H1630", "H1645", "H1700", "H1715", "H1730", "H1745", "H1800", "H1815", "H1830", "H1845", "H1900", "H1915", "H1930", "H1945", "H2000", "H2015", "H2030", "H2045", "H2100", "H2115", "H2130", "H2145", "H2200", "H2215", "H2230", "H2245", "H2300", "H2315", "H2330", "H2345", "H2400", "H2415", "H2430", "H2445", "H2500", "C0015", "C0030", "C0045", "C0100", "C0115", "C0130", "C0145", "C0200", "C0215", "C0230", "C0245", "C0300", "C0315", "C0330", "C0345", "C0400", "C0415", "C0430", "C0445", "C0500", "C0515", "C0530", "C0545", "C0600", "C0615", "C0630", "C0645", "C0700", "C0715", "C0730", "C0745", "C0800", "C0815", "C0830", "C0845", "C0900", "C0915", "C0930", "C0945", "C1000", "C1015", "C1030", "C1045", "C1100", "C1115", "C1130", "C1145", "C1200", "C1215", "C1230", "C1245", "C1300", "C1315", "C1330", "C1345", "C1400", "C1415", "C1430", "C1445", "C1500", "C1515", "C1530", "C1545", "C1600", "C1615", "C1630", "C1645", "C1700", "C1715", "C1730", "C1745", "C1800", "C1815", "C1830", "C1845", "C1900", "C1915", "C1930", "C1945", "C2000", "C2015", "C2030", "C2045", "C2100", "C2115", "C2130", "C2145", "C2200", "C2215", "C2230", "C2245", "C2300", "C2315", "C2330", "C2345", "C2400", "C2415", "C2430", "C2445", "C2500" };

        internal static void DailySearchQbForSql(
            ITrnQueryBuilder qb, 
            MdmServiceKind service,
            DateTime date, 
            bool innerJoinMmuMse, 
            bool filterOnXlutTable, 
            string yyyyMMddFrom, 
            string yyyyMMddTo, 
            string yyyyMM, 
            MdmQuarterHourLoadProfileMeasureType measureType, 
            TrnEnumArrayFilter<MdmExternalDataSource> source = null)
        {
            string ks = service.GetDbValue();

            string rsrcImported = MdmExternalDataSource.Import.GetDbValue();
            string rsrcHes = MdmExternalDataSource.Hes.GetDbValue();
            string rsrcMobile = MdmExternalDataSource.Mobile.GetDbValue();

            qb.Append($@" select UTE.IDN, UTE.CODUTE, UTE.DUT, SINFO.DNE1, SINFO.TMZ, coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, 'Q' GRAN, DTMAX
                    , (case when N_IMPORTED > 0 then 'X' else null end) as ISIMPORTED, MSE.FMS as MSE_FMS
				    , (case when N_HES > 0 then 'X' else null end) as ISHES
				    , (case when N_MOBILE > 0 then 'X' else null end) as ISMOBILE
                    , SIZE_CLASS
                    {BuildTab5(", (case when {0} + {1} + {2} > 0 then {3} else null end) as {4}", new string[] { "NCO", "NCK", "NCG", "TOT", "DAILY" }, 1, 31)} 
                    {BuildTab5(", {0}", new string[] { "NCO" }, 1, 31)}
                    {BuildTab5(", {0}", new string[] { "NCK" }, 1, 31)}
                    {BuildTab5(", {0}", new string[] { "NCG" }, 1, 31)} 
                    {BuildTab5(", {0}", new string[] { "NCE" }, 1, 31)} ");

            // start: UTE_FILTER
            qb.Append($@" 
                    from ( ");

            // start: UTE_SOURCE
            if (source.IsApplicable())
                qb.Append($@"
                        select * from ( ");

            // start: UTE_FILTER
            qb.Append($@" 
	                    select IDN, KUT, max(DTMAX) as DTMAX
                        , sum((case when RSRC = '{rsrcImported}' then 1 else 0 end)) as N_IMPORTED
						, sum((case when RSRC = '{rsrcHes}' then 1 else 0 end)) as N_HES 
						, sum((case when RSRC = '{rsrcMobile}' then 1 else 0 end)) as N_MOBILE
                        , max(SIZE_CLASS) SIZE_CLASS
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then TOT else 0 end)) as {1}", new string[] { yyyyMM, "TOT" }, 1, 31)} 
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCO else 0 end)) as {1}", new string[] { yyyyMM, "NCO" }, 1, 31)}
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCK else 0 end)) as {1}", new string[] { yyyyMM, "NCK" }, 1, 31)}
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCG else 0 end)) as {1}", new string[] { yyyyMM, "NCG" }, 1, 31)}
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCE else 0 end)) as {1}", new string[] { yyyyMM, "NCE" }, 1, 31)} ");

            // start: UTE_TOT_GG
            qb.Append($@" 
	                    from (
		                    select UTE.IDN, UTE.KUT, CAL.DTG as YYYYMMDD, max(M_ILPQ.DTE) as DTMAX, max(RSRC) as RSRC
			                , (case when M_ILPQ.NCO is null then 0 else M_ILPQ.NCO end) as NCO
							, (case when M_ILPQ.NCK is null then 0 else M_ILPQ.NCK end) as NCK
							, (case when M_ILPQ.NCG is null then 0 else M_ILPQ.NCG end) as NCG
                            , (case when M_ILPQ.NCE is null then 96 else M_ILPQ.NCE end) as NCE  
                            , (ROUND(
                                  (
                                    (
                                      M_ILPQ.AVOL * (
                                        (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KAPI,1)<>0 then ISNULL(MMU.KAPI,1) else 1 end) 
                                        else 1 end)
                                        / 
                                        (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KASI,1)<>0 then ISNULL(MMU.KASI,1) else 1 end) 
                                        else 1 end)
                                      ) * (
                                        (case when (MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KVPI,1)<>0 then ISNULL(MMU.KVPI,1) else 1 end) 
                                        else 1 end)
                                        / 
                                        (case when (MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KVSI,1)<>0 then ISNULL(MMU.KVSI,1) else 1 end) 
                                        else 1 end)
                                      )
                                    )
                                  ) , 2)) as TOT   
                               , {MSEHelper.GetSelectMseMmuMtmKmte_SIZE_CLASSForSql()} 
		                    from UTE                     
                                {JoinSubQueryUTETableForSql("UTE", measureType, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable, source)} 
                                where UTE.KS ='{ks}' and PPR.FCAT not in ('{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}') ");
        }

        internal static void DailySearchQbForOracle(
            ITrnQueryBuilder qb,
            MdmServiceKind service,
            DateTime date,
            bool innerJoinMmuMse,
            bool filterOnXlutTable,
            string yyyyMMddFrom,
            string yyyyMMddTo,
            string yyyyMM,
            MdmQuarterHourLoadProfileMeasureType measureType,
            TrnEnumArrayFilter<MdmExternalDataSource> source = null)
        {
            string ks = service.GetDbValue();

            string rsrcImported = MdmExternalDataSource.Import.GetDbValue();
            string rsrcHes = MdmExternalDataSource.Hes.GetDbValue();
            string rsrcMobile = MdmExternalDataSource.Mobile.GetDbValue();

            qb.Append($@" select UTE.IDN, UTE.CODUTE, UTE.DUT, SINFO.DNE1, SINFO.TMZ, coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, 'Q' GRAN, DTMAX
                    , (case when N_IMPORTED > 0 then 'X' else null end) as ISIMPORTED, MSE.FMS as MSE_FMS
				    , (case when N_HES > 0 then 'X' else null end) as ISHES
				    , (case when N_MOBILE > 0 then 'X' else null end) as ISMOBILE
                    , SIZE_CLASS
                    {BuildTab5(", (case when {0} + {1} + {2} > 0 then {3} else null end) as {4}", new string[] { "NCO", "NCK", "NCG", "TOT", "DAILY" }, 1, 31)} 
                    {BuildTab5(", {0}", new string[] { "NCO" }, 1, 31)}
                    {BuildTab5(", {0}", new string[] { "NCK" }, 1, 31)}
                    {BuildTab5(", {0}", new string[] { "NCG" }, 1, 31)} 
                    {BuildTab5(", {0}", new string[] { "NCE" }, 1, 31)} ");

            // start: UTE_FILTER
            qb.Append($@" 
                    from ( ");

            // start: UTE_SOURCE
            if (source.IsApplicable())
                qb.Append($@"
                        select * from ( ");

            // start: UTE_FILTER
            qb.Append($@" 
	                    select IDN, KUT, max(DTMAX) as DTMAX
                        , sum((case when RSRC = '{rsrcImported}' then 1 else 0 end)) as N_IMPORTED
						, sum((case when RSRC = '{rsrcHes}' then 1 else 0 end)) as N_HES 
						, sum((case when RSRC = '{rsrcMobile}' then 1 else 0 end)) as N_MOBILE
                        , max(SIZE_CLASS) SIZE_CLASS
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then TOT else 0 end)) as {1}", new string[] { yyyyMM, "TOT" }, 1, 31)} 
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCO else 0 end)) as {1}", new string[] { yyyyMM, "NCO" }, 1, 31)}
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCK else 0 end)) as {1}", new string[] { yyyyMM, "NCK" }, 1, 31)}
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCG else 0 end)) as {1}", new string[] { yyyyMM, "NCG" }, 1, 31)}
                        {BuildTab6(", sum((case when YYYYMMDD = '{0}' then NCE else 0 end)) as {1}", new string[] { yyyyMM, "NCE" }, 1, 31)} ");

            // start: UTE_TOT_GG
            qb.Append($@" 
	                    from (
		                    select UTE.IDN, UTE.KUT, CAL.DTG as YYYYMMDD, max(M_ILPQ.DTE) as DTMAX, max(RSRC) as RSRC
			                , (case when M_ILPQ.NCO is null then 0 else M_ILPQ.NCO end) as NCO
							, (case when M_ILPQ.NCK is null then 0 else M_ILPQ.NCK end) as NCK
							, (case when M_ILPQ.NCG is null then 0 else M_ILPQ.NCG end) as NCG
                            , (case when M_ILPQ.NCE is null then 96 else M_ILPQ.NCE end) as NCE  
			                , (ROUND(
                                  (
                                    (
                                      M_ILPQ.AVOL * (
                                        (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KAPI,1)<>0 then cast(ISNULL(MMU.KAPI,1) AS NUMBER(28,0)) else 1 end) 
                                        else 1 end)
                                        / 
                                        (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KASI,1)<>0 then cast(ISNULL(MMU.KASI,1) AS NUMBER(28,0)) else 1 end) 
                                        else 1 end)
                                      ) * (
                                        (case when (MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KVPI,1)<>0 then cast(ISNULL(MMU.KVPI,1) AS NUMBER(28,0)) else 1 end) 
                                        else 1 end)
                                        / 
                                        (case when (MTM.TTM = 'C') then 
                                          (case when ISNULL(MMU.KVSI,1)<>0 then cast(ISNULL(MMU.KVSI,1) AS NUMBER(28,0)) else 1 end) 
                                        else 1 end)
                                      )
                                    )
                                  ) , 2)) as TOT  
                               , {MSEHelper.GetSelectMseMmuMtmKmte_SIZE_CLASSForOracle()} 
		                    from UTE                     
                                {JoinSubQueryUTETableForOracle("UTE", measureType, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable, source)} 
                                where UTE.KS ='{ks}' and PPR.FCAT not in ('{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}') ");
        }

        internal static void DailySearchQbLogicsForSql(ITrnQueryBuilder qb, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange,
                                                 TrnEnumArrayFilter<MdmExternalDataSource> source)
        {
            if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Low)
            {
                qb.Append(" and UTE.XMB is null ");
            }


            else if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Medium) 
            {
                qb.Append(" and UTE.XMB = 'X' ");
            }

            qb.Append($@" group by UTE.IDN, UTE.KUT, CAL.DTG, MMU.KAPI, MMU.KASI, MMU.KVPI, MMU.KVSI, M_ILPQ.NCO, M_ILPQ.NCK, M_ILPQ.NCG, M_ILPQ.NCE, M_ILPQ.AVOL, KMTE.CODMTE, MTM.TTM, MSE.KS,MSE.CLM, MMU.CLM, KMTE.KTE
	                    ) UTE_TOT_GG ");

            if (source.IsApplicable())
            {
                var filterSource = new List<string>();
                if (source.Value.Contains(MdmExternalDataSource.Import))
                    filterSource.Add("N_IMPORTED > 0");

                if (source.Value.Contains(MdmExternalDataSource.Hes))
                    filterSource.Add("N_HES > 0");

                if (source.Value.Contains(MdmExternalDataSource.Mobile))
                    filterSource.Add("N_MOBILE > 0");

                qb.Append($@"
                        group by IDN, KUT) UTE_SOURCE
					    where 1=1
					    and ({string.Join("or", filterSource.Select(x => ($" {x} ")).ToArray())})) UTE_FILTER ");
            }
            else
            {
                qb.Append($@"group by IDN, KUT) UTE_FILTER ");
            }
        }

        internal static void DailySearchQbLogicsForOracle(ITrnQueryBuilder qb, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange,
                                                 TrnEnumArrayFilter<MdmExternalDataSource> source)
        {
            if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Low)
            {
                qb.Append(" and UTE.XMB is null ");
            }


            else if (gasPhysicalQuantityRange.IsApplicable() && gasPhysicalQuantityRange.Value == MdmPhysicalQuantityRangeKind.Medium)
            {
                qb.Append(" and UTE.XMB = 'X' ");
            }

            qb.Append($@" group by UTE.IDN, UTE.KUT, CAL.DTG, MMU.KAPI, MMU.KASI, MMU.KVPI, MMU.KVSI, M_ILPQ.NCO, M_ILPQ.NCK, M_ILPQ.NCG, M_ILPQ.NCE, M_ILPQ.AVOL, KMTE.CODMTE, MTM.TTM, MSE.KS,MSE.CLM, MMU.CLM, KMTE.KTE
	                    ) UTE_TOT_GG ");

            if (source.IsApplicable())
            {
                var filterSource = new List<string>();
                if (source.Value.Contains(MdmExternalDataSource.Import))
                    filterSource.Add("N_IMPORTED > 0");

                if (source.Value.Contains(MdmExternalDataSource.Hes))
                    filterSource.Add("N_HES > 0");

                if (source.Value.Contains(MdmExternalDataSource.Mobile))
                    filterSource.Add("N_MOBILE > 0");

                qb.Append($@"
                        group by IDN, KUT) UTE_SOURCE
					    where 1=1
					    and ({string.Join("or", filterSource.Select(x => ($" {x} ")).ToArray())})) UTE_FILTER ");
            }
            else
            {
                qb.Append($@"group by IDN, KUT) UTE_FILTER ");
            }
        }

        internal static string Build(string funct, string[] functVar, int indexStart, int indexEnd, bool format, int numTab)
        {
            int maxFieldLine = 1;

            if (funct.Length < 10) maxFieldLine = 20;
           
            else if (funct.Length < 20) maxFieldLine = 10;
           
            else if (funct.Length < 40) maxFieldLine = 5;
            
            else if (funct.Length < 80) maxFieldLine = 2;

            StringBuilder text = new StringBuilder();

            int numFieldLine = 1;

            for (int i = indexStart; i <= indexEnd; i++)
            {
                var tempVar = new List<string>();

                foreach (var fVar in functVar)
                {
                    if (fVar.StartsWith("-1"))
                    {
                        tempVar.Add($"{fVar.Substring(2, fVar.Length - 2)}{(i - 1 < 10 ? $"0{i - 1}" : $"{i - 1}")}");
                    }
                    else 
                        tempVar.Add($"{fVar}{(i < 10 ? $"0{i}" : $"{i}")}");
                }

                if (format && numFieldLine == 1 && i > indexStart)
                    for (int tab = 0; tab < numTab; tab++)
                        text.Append("\t");

                text.AppendFormat(funct, tempVar.ToArray());

                if (format && numFieldLine == maxFieldLine && i < indexEnd)
                {
                    text.AppendLine();
                    numFieldLine = 0;
                }

                numFieldLine++;
            }

            return text.ToString();
        }

        internal static string BuildNoFormat(string funct, string[] functVar, int indexStart = 1, int indexEnd = 25)
        {
            return Build(funct, functVar, indexStart, indexEnd, false, 0);
        }

        internal static string BuildTab5(string funct, string[] functVar, int indexStart = 1, int indexEnd = 25)
        {
            return Build(funct, functVar, indexStart, indexEnd, true, 5);
        }

        internal static string BuildTab6(string funct, string[] functVar, int indexStart = 1, int indexEnd = 25)
        {
            return Build(funct, functVar, indexStart, indexEnd, true, 6);
        }

        internal static string BuildTab7(string funct, string[] functVar, int indexStart = 1, int indexEnd = 25)
        {
            return Build(funct, functVar, indexStart, indexEnd, true, 7);
        }

        internal static string BuildTab8(string funct, string[] functVar, int indexStart = 1, int indexEnd = 25)
        {
            return Build(funct, functVar, indexStart, indexEnd, true, 8);
        }

        internal static string JoinQueryUTETableForSql(string joinTable, string yyyyMMddFrom, string yyyyMMddTo)
        {
            StringBuilder text = new StringBuilder();

            text.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                    inner join UTE on UTE.IDN = {joinTable}.IDN and UTE.KUT = {joinTable}.KUT
                    left join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.KMU =
                    (select top(1) KMU from MMU where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.DMON <= '{yyyyMMddTo}' and MMU.DMOF >= '{yyyyMMddFrom}' order by KMU desc )
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE");

            return text.ToString();
        }

        internal static string JoinQueryUTETableForOracle(string joinTable, string yyyyMMddFrom, string yyyyMMddTo)
        {
            StringBuilder text = new StringBuilder();

            text.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                    inner join UTE on UTE.IDN = {joinTable}.IDN and UTE.KUT = {joinTable}.KUT
                    left join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.KMU =
                    (select KMU from ( select KMU from MMU where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.DMON <= '{yyyyMMddTo}' and MMU.DMOF >= '{yyyyMMddFrom}' and rowNum<=1  order by KMU desc ))
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE");

            return text.ToString();
        }

        internal static string JoinSubQueryUTETableForSql(string joinTable, MdmQuarterHourLoadProfileMeasureType measureType, string yyyyMMddFrom, string yyyyMMddTo, bool innerJoinMmuMse, bool joinXlut, TrnEnumArrayFilter<MdmExternalDataSource> source = null)
        {
            StringBuilder qb = new StringBuilder();

            qb.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                            inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                            inner join CAL on CAL.IDN = {joinTable}.IDN and CAL.DTG between '{yyyyMMddFrom}' and '{yyyyMMddTo}'
		                    {(innerJoinMmuMse ? "inner" : "left")} join MMU on MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and KMU =
		                    (
			                    select top (1) KMU from MMU
			                    where MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and CAL.DTG >= MMU.DMON and CAL.DTG <= MMU.DMOF
			                    order by KMU desc
		                    )
                            left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
		                    left join KMTE on KMTE.KTE = MTM.KTE");

            qb.Append($@"
                            left join M_ILPQ on M_ILPQ.IDN = MMU.IDN and M_ILPQ.KSE = MMU.KSE
							and M_ILPQ.DTQ between CAL.DTG + '0000' and CAL.DTG + '5959'
							and M_ILPQ.TYPQ = '{measureType.GetDbValue()}' ");

            if (source != null && source.IsApplicable())
                qb.Append($@" and M_ILPQ.RSRC in ({string.Join(",", source.Value.Select(x => ($"'{x.GetDbValue()}'")).ToArray())})");

            
            qb.Append($@"
                        {(innerJoinMmuMse ? "inner" : "left")} join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE ");

            if (joinXlut)
            {
                qb.Append($@"
                        left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }

            return qb.ToString();
        }

        internal static string JoinSubQueryUTETableWithoutM_ILPQForSql(string joinTable, string yyyyMMddFrom, string yyyyMMddTo, bool innerJoinMmuMse, bool joinXlut, TrnEnumArrayFilter<MdmExternalDataSource> source = null)
        {
            StringBuilder qb = new StringBuilder();

            qb.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                            inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP                            
		                    {(innerJoinMmuMse ? "inner" : "left")} join MMU on MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT 
                            and MMU.DMON <= '{yyyyMMddTo}' and MMU.DMOF >= '{yyyyMMddFrom}'
                            left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
		                    left join KMTE on KMTE.KTE = MTM.KTE");


            qb.Append($@"
                        {(innerJoinMmuMse ? "inner" : "left")} join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE ");

            if (joinXlut)
            {
                qb.Append($@"
                        left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }

            return qb.ToString();
        }

        internal static string JoinSubQueryUTETableForOracle(string joinTable, MdmQuarterHourLoadProfileMeasureType measureType, string yyyyMMddFrom, string yyyyMMddTo, bool innerJoinMmuMse, bool joinXlut, TrnEnumArrayFilter<MdmExternalDataSource> source = null)
        {
            StringBuilder qb = new StringBuilder();

            qb.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                            inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                            inner join CAL on CAL.IDN = {joinTable}.IDN and CAL.DTG between '{yyyyMMddFrom}' and '{yyyyMMddTo}'
		                    {(innerJoinMmuMse ? "inner" : "left")} join MMU on MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and KMU =
		                    (  select KMU from (
			                    select  KMU from MMU
			                    where MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and CAL.DTG >= MMU.DMON and CAL.DTG <= MMU.DMOF and rowNum<=1
			                    order by KMU desc )
		                    )
                            left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
		                    left join KMTE on KMTE.KTE = MTM.KTE");

            qb.Append($@"
                            left join M_ILPQ on M_ILPQ.IDN = MMU.IDN and M_ILPQ.KSE = MMU.KSE
							and M_ILPQ.DTQ between CAL.DTG + '0000' and CAL.DTG + '5959'
							and M_ILPQ.TYPQ = '{measureType.GetDbValue()}' ");

            if (source != null && source.IsApplicable())
                qb.Append($@" and M_ILPQ.RSRC in ({string.Join(",", source.Value.Select(x => ($"'{x.GetDbValue()}'")).ToArray())})");


            qb.Append($@"
                        {(innerJoinMmuMse ? "inner" : "left")} join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE ");

            if (joinXlut)
            {
                qb.Append($@"
                        left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }

            return qb.ToString();
        }

        public static string MapM_ILPQSizesForSql(List<MdmQuarterHourLoadProfileMeasureType> typqList)
        {
            StringBuilder text = new StringBuilder();

            bool unionAll = false;
            foreach (var typq in typqList)
            {
                text.Append($"{(unionAll ? "union all" : string.Empty)} select '{typq.GetDbValue()}' as TYPQ, '{MapM_IREASizes(typq)}' as TYPL ");

                if (!unionAll)
                    unionAll = true;
            }

            return text.ToString();
        }

        public static string MapM_ILPQSizesForOracle(List<MdmQuarterHourLoadProfileMeasureType> typqList)
        {
            StringBuilder text = new StringBuilder();

            bool unionAll = false;
            foreach (var typq in typqList)
            {
                text.Append($"{(unionAll ? "union all" : string.Empty)} select '{typq.GetDbValue()}' as TYPQ, '{MapM_IREASizes(typq)}' as TYPL  from dual");

                if (!unionAll)
                    unionAll = true;
            }

            return text.ToString();
        }

        public static string MapM_IREASizes(MdmQuarterHourLoadProfileMeasureType typq)
        {
            switch (typq)
            {
                case MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import:
                    return MdmReadingMeasureType.Tot_EnActive_Wit.GetDBValue();

                case MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export:
                    return MdmReadingMeasureType.Tot_EnActive_Exc.GetDBValue();

                case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Wit.GetDBValue();

                case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Exc.GetDBValue();

                case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Wit.GetDBValue();

                case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Exc.GetDBValue();

                default:
                    throw new NotImplementedException($"totalizer mapping is missing for MdmQuarterHourLoadProfileMeasureType.{typq.ToString()}");
            }
        }
    }
}