using DBEnum;
using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE
{
    public partial class M_ILPDEDB
    {
        private static void SearchHourlyforOracle(uint version, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, int maxItems, ITrnQueryBuilder qb, string ks, string correctionFactor, string yyyyMMddFrom, string yyyyMMddTo, bool filterOnMseTable, bool filterOnXlutTable)
        {
            qb.Append($@"select UTE.IDN, UTE.CODUTE, UTE.DUT, SINFO.DNE1, SINFO.TMZ, coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, 'Q' GRAN, UTE_FILTER.DTG, UTE_FILTER.DTE
                    {M_ILPQHelper.BuildTab5(", (case when {0} = 2 then null else {1} end) as {2}", new string[] { "VAL", "TOT", "HOURLY" })}
                    {M_ILPQHelper.BuildTab5(", {0} as {1}", new string[] { "VAL", "VALIDITY" })} ");

            // start: UTE_FILTER
            qb.Append($@"
                    from (	      
		                select A.IDN, A.KUT, A.DTG, A.DTE
                        {M_ILPQHelper.BuildTab6(", ROUND((sum({0}15 + {0}30 + {0}45 + {1}00))" + correctionFactor + ", '2') as {2}", new string[] { "-1H", "H", "TOT" })}
                        {M_ILPQHelper.BuildTab6(@", (case when {0}00VAL + {0}00AS = 'OY' then 2 when {0}00VAL + {0}00AS = 'ON' then 4 when {0}00VAL + {0}00AS = 'KY' then 3 when {0}00VAL + {0}00AS = 'KN' then 5 when {0}00VAL + {0}00AS = 'IY' then 6 when {0}00VAL + {0}00AS = 'IN' then 7 else 1 end ) as {1}", new string[] { "C", "VAL" })} ");

            // start: A
            qb.Append($@"
                        from (
				            select B.IDN, B.KUT, B.DTG, B.DTE, B.KAPI, B.KASI, B.KVPI, B.KVSI	
                            {M_ILPQHelper.BuildTab7(", {0}15, {0}30, {0}45, {1}00", new string[] { "-1H", "H" })} 
                            {M_ILPQHelper.BuildTab7(@", (case when {0}15 = '2' and {0}30 = '2' and {0}45 = '2' and {1}00 = '2' then 'N' when {0}15 in ('1', '3') or {0}30 in ('1', '3') or {0}45 in ('1', '3') or {1}00 in ('1', '3') then 'K' when {0}15 in ('4', '5') or {0}30 in ('4', '5') or {0}45 in ('4', '5') or {1}00 in ('4', '5') then 'I' else 'O' end) as {1}00VAL", new string[] { "-1C", "C" })}
                            {M_ILPQHelper.BuildTab7(",	(case when {0}15 != '2' and {0}30 != '2' and {0}45 != '2' and {1}00 != '2' then 'Y' else 'N' end) as {1}00AS", new string[] { "-1C", "C" })} ");

            // start: B
            qb.Append($@"
                            from (
			                    select UTE.IDN, UTE.KUT, CAL.DTG, M_ILPDE.DTE
							    , (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KAPI,1)<>0 then cast(ISNULL(MMU.KAPI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as KAPI
							    , (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KASI,1)<>0 then cast(ISNULL(MMU.KASI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as KASI
							    , (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVPI,1)<>0 then cast(ISNULL(MMU.KVPI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as KVPI
							    , (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVSI,1)<>0 then cast(ISNULL(MMU.KVSI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as KVSI
                                {M_ILPQHelper.BuildTab8(", coalesce({0}15, 0) as {0}15, coalesce({0}30, 0) as {0}30, coalesce({0}45, 0) as {0}45, coalesce({1}00, 0) as {1}00", new string[] { "-1H", "H" })} 
                                {M_ILPQHelper.BuildTab8(", coalesce({0}15, '2') as {0}15, coalesce({0}30, '2') as {0}30, coalesce({0}45, '2') as {0}45, coalesce({1}00, '2') as {1}00", new string[] { "-1C", "C" })}     
                                from UTE                     
                                {JoinSubQueryUTETableForOracle("UTE", measureType, version, yyyyMMddFrom, yyyyMMddTo, filterOnMseTable, filterOnXlutTable)} 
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
		                group by A.IDN, A.KUT, A.DTG, A.DTE, A.KAPI, A.KASI, A.KVPI, A.KVSI{M_ILPQHelper.BuildNoFormat(", A.{0}00VAL, A.{0}00AS", new string[] { "C" })}  
                    ) UTE_FILTER ");
            // end: UTE_FILTER

            qb.Append($@"
                    {JoinQueryUTETableForOracle("UTE_FILTER", yyyyMMddFrom, yyyyMMddTo)} ");

            qb.ApplyTopClause(maxItems);
        }

        private static void SearchQuarterHourlyForOracle(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, int maxItems, ITrnQueryBuilder qb, string ks, string yyyyMMddFrom, string yyyyMMddTo, bool filterOnMseTable, bool filterOnXlutTable)
        {
            qb.Append($@"select UTE.IDN, UTE.CODUTE, UTE.DUT, SINFO.DNE1, SINFO.TMZ, coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, 'Q' GRAN, UTE_FILTER.DTG, UTE_FILTER.DTE, M_IUTD.VAL TariffValue, UTE_FILTER.WEEKT, CFGNEG.VALPARAM DefaultTariff , 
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
            //{BuildTab5(", {0} as {1}", new string[] { "H", "RATE" })}
            // start: UTE_FILTER

            qb.Append($@"
                    from (
		                select UTE.IDN, UTE.KUT, CAL.DTG, M_ILPDE.DTE
						, (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KAPI,1)<>0 then cast(ISNULL(MMU.KAPI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as CALC_KAPI
						, (case when (KMTE.CODMTE in ('GESIS','GISS') or MTM.TTM = 'C') then (case when ISNULL(MMU.KASI,1)<>0 then cast(ISNULL(MMU.KASI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as CALC_KASI
						, (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVPI,1)<>0 then cast(ISNULL(MMU.KVPI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as CALC_KVPI
						, (case when (MTM.TTM = 'C') then (case when ISNULL(MMU.KVSI,1)<>0 then cast(ISNULL(MMU.KVSI,1) AS NUMBER(28,0)) else 1 end) else 1 end) as CALC_KVSI
                        , case CAL.WKD 
                                when 7 then '7'
                                when 6 then case when CAL.FTG = 'F' then 'F' else '6' end
                                else case when CAL.FTG = 'L' then cast(CAL.WKD as char(1)) else CAL.FTG end
                                end WEEKT                        
                        {M_ILPQHelper.BuildTab6(", {0}15, {0}30, {0}45, {1}00", new string[] { "-1H", "H" })} 
                        {M_ILPQHelper.BuildTab6(", coalesce({0}15, '2') as {0}15, coalesce({0}30, '2') as {0}30, coalesce({0}45, '2') as {0}45, coalesce({1}00, '2') as {1}00", new string[] { "-1C", "C" })} 
                        from UTE                     
                        {JoinSubQueryUTETableForOracle("UTE", measureType, version, yyyyMMddFrom, yyyyMMddTo, filterOnMseTable, filterOnXlutTable)} 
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
                    {JoinQueryUTETableForOracle("UTE_FILTER", yyyyMMddFrom, yyyyMMddTo)}
                    left join M_IUTD on UTE_FILTER.idn = M_IUTD.IDN and UTE_FILTER.KUT = M_IUTD.KUT and M_IUTD.DTA = (select max(iutdI.DTA) DTA from M_IUTD iutdI where UTE_FILTER.idn = iutdI.IDN and UTE_FILTER.KUT = iutdI.KUT and iutdI.DTA <= UTE_FILTER.DTG || '000000'  ) 
                    left join CFGNEG on UTE_FILTER.idn = CFGNEG.IDN and 'WOT' || UTE_FILTER.WEEKT = CFGNEG.PARAM
                    ");
            qb.ApplyTopClause(maxItems);
        }
    }
}
