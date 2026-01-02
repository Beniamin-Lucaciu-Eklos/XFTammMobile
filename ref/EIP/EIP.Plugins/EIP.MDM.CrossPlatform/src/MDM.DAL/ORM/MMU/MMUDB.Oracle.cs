using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMU
{
    public static partial class MMUDB
    {
        private static string QueryLoadSearchForOracle()
        {
            return $@"select MMU.IDN, MMU.KUT, MMU.KMU, MMU.KSE, MMU.DMON, MMU.DMOF, MMU.DTL
	                , coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, coalesce(MSE.CLM, MMU.CLM) as CLM
	                , coalesce(MSE.MOM, MMU.MOM) as MOM, coalesce(MSE.MAM, MMU.MAM) as MAM
	                , (case when coalesce(MSE.MAM, MMU.MAM) is null then coalesce(MSE.MOM, MMU.MOM) else (case when coalesce(MSE.MOM, MMU.MOM) is null then coalesce(MSE.MAM, MMU.MAM) else coalesce(MSE.MAM, MMU.MAM) || ' ' || coalesce(MSE.MOM, MMU.MOM) end) end) BRAND_MODEL
	                , coalesce(MSE.POI, MMU.POI) as POI, coalesce(MSE.POM, MMU.POM) as POM, coalesce(MSE.NCM, MMU.NCM) as NCM, coalesce(MSE.NDM, MMU.NDM) as NDM
	                , coalesce(MSE.IDTLT, MMU.IDTLT) as IDTLT, coalesce(MSE.PRT, MMU.PRT) as PRT, coalesce(XLUT.DL, MMU.PRT) as PROTOCOL
                    , coalesce(MSE.KTM, MMU.KTM) as KTM, coalesce(MSE.FTYM, MMU.FTYM) as FTYM, MSE.TYP
	                , (case when MSE.TYP is not null then '?' else (case when coalesce(MSE.FTYM, MMU.FTYM) = 'C' then '{MdmMeterKind.SmartMeter.ToString()}' else '{MdmMeterKind.Meter.ToString()}' end) end) as METER_KIND
	                , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE, MMS.FSL, MMU.INDFIS, MMU.TEL, MMU.IPA, MMU.IPP, MMU.FCM
	                , UTE.CODUTE, UTE.KS, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
	                from MMU
	                inner join SINFO on SINFO.IDN = MMU.IDN
	                inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
	                left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
	                left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
	                left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MMU.PRT and XLUT.LKS = UTE.KS
	                left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
					left join KMTE on KMTE.KTE = MTM.KTE 
	                left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
	                left join MMS on MMS.IDN = UTE.IDN and MMS.KUT = UTE.KUT and MMS.KMU = MMU.KMU 
	                where MSE.TYP is null";
        }

        private static void BuildDistinctDeviceBrandModelForOracle(TrnStringArrayFilter idnItems, TrnEnumArrayFilter<MdmServiceKind> services,
            ITrnQueryBuilder qb,
            string separationStr)
        {
            qb.Append($@"
                    select * from (
                    select (case when coalesce(MSE.MAM, MMU.MAM) is null then coalesce(MSE.MOM, MMU.MOM) else (case when coalesce(MSE.MOM, MMU.MOM) is null then coalesce(MSE.MAM, MMU.MAM) else coalesce(MSE.MAM, MMU.MAM) || {separationStr} || coalesce(MSE.MOM, MMU.MOM) end) end) BRAND_MODEL, UTE.KS
                    from MMU
                    inner join SINFO on SINFO.IDN = MMU.IDN
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE and MSE.TYP is null
                    where 1=1");

            qb.AddFilterClause(idnItems, "SINFO.IDN");
            qb.AddFilterClause(services, "UTE.KS");

            qb.Append($@"
                    ) MMUEX
                    where BRAND_MODEL is not null
                    group by KS, BRAND_MODEL
                    order by KS, BRAND_MODEL");
        }
    }
}
