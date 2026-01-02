using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    public partial class M_ALMDB
    {
        private static string QueryLoadSearchForOracle(bool includeOccurrences)
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"select M_ALM.ID, M_ALM.IDN, M_ALM.KSE, M_ALM.SRC, M_ALM.CAT, M_ALM.TYP, coalesce(MSE.CLM, MMU.CLM) as CLM,
                M_ALM.VAL, M_ALM.SEV, M_ALM.DTS, M_ALM.DTE, M_ALM.FST, M_ALM.LOKID, M_ALM.LSKID, M_ALM.OCCN, M_ALM.ACFG, M_ALM.UCD,
                M_ALM.UPS, M_ALM.UPD, LASTALMO.FINFO as LASTFINFO, LASTALMO.DTO AS LASTDTO, M_ALMS.NTE
                , SINFO.DNE1 as SINFO_DNE1, UTE.KUT, UTE.CODUTE, UTE.DUT, XLUT.DL, MTM.TTM as MTM_TTM, KMTE.CODMTE as KMTE_CODMTE
                , coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE, MSE.KS
                , MSE.CODMSE as MSE_CODMSE, MSE.IDTLT as IDTLT, coalesce(XLUT.DL, MMU.PRT) as PROTOCOL, CASE WHEN UTE.KS = 'E' THEN PPR.FCAT ELSE NULL END as FCAT,
                CASE WHEN UTE.KS = 'G' THEN UTE.RUT ELSE NULL END as RUTG, CASE WHEN UTE.KS = 'H' THEN UTE.RUT ELSE NULL END as RUTH
                , case when MTM.TTM = 'C' then 'GME' when KMTE.KTE is not null and KMTE.X2G = 'X' then 'Enel2G'
                when KMTE.KTE is not null and KMTE.X2G is null then 'Enel1G' end as METERCAT ");

            if (includeOccurrences)
            {
                query.Append($@"
                , M_ALMO.DTO, M_ALMO.FINFO, M_ALMO.KID as M_ALMOKID ");
            }

            query.Append($@"
                from M_ALM
                inner join SINFO on SINFO.IDN = M_ALM.IDN
                inner join M_ALMO LASTALMO on LASTALMO.ID = M_ALM.ID and LASTALMO.KID = M_ALM.LOKID ");

            if (includeOccurrences)
            {
                query.Append($@"
                inner join M_ALMO on M_ALMO.ID = LASTALMO.ID");
            }

            query.Append($@"
                inner join M_ALMS on M_ALMS.ID = M_ALM.ID and M_ALMS.KID = M_ALM.LSKID
                inner join MSE on MSE.IDN = M_ALM.IDN and MSE.KSE = M_ALM.KSE
	            left join MMU on MMU.IDN = M_ALM.IDN and MMU.KSE = MSE.KSE and MMU.KMU =
                (
                     select kmu from (
                    select M.KMU from
                    (
                        select KMU, DMON, DMOF
                        from MMU
                        where MMU.IDN = M_ALM.IDN and MMU.KSE = M_ALM.KSE
                        and substring(M_ALMS.DTS, 1, 8) between MMU.DMON and MMU.DMOF
                        and rownum<=1
                    ) M order by M.DMOF desc )
                )
                left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = coalesce(MSE.PRT, MMU.PRT) and XLUT.LKS = MSE.KS
                left join UTE on UTE.IDN = M_ALM.IDN and UTE.KUT = MMU.KUT
                left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
                left join KMTE on KMTE.KTE = MTM.KTE and KMTE.KS = MTM.KS
                left join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                where 1=1");

            return query.ToString();
        }
    }
}