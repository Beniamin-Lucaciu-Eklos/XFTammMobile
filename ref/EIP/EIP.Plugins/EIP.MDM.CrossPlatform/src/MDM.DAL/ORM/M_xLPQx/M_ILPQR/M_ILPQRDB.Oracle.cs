using DBEnum;
using System;
using System.Collections.Generic;
using System.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public static partial class M_ILPQRDB
    {
        private static void BuildSearchforUTELoadProfileRejectedForOracle(
             MdmQuarterHourLoadProfileMeasureType measureType,
             ITrnQueryBuilder qb,
             bool innerJoinMmuMse,
             bool filterOnXlutTable)
        {
            qb.Append($@"
		            select CAL.DTG as CAL_DTG			
			        , UTE.IDN, UTE.KUT, UTE.CODUTE, UTE.DUT, SINFO.DNE1 as SINFO_DNE1
			        , coalesce(MSE.CODMSE, MMU.CODMSE) as MSE_CODMSE, MSE.FMS as MSE_FMS	 
			        , 'Q' as GRAN
			        , M_ILPQR.TYPQ as M_ILPQR_TYPQ, M_ILPQR.DTE as M_ILPQR_DTE, M_ILPQR.RSRC as M_ILPQR_RSRC
                    , M_ILPQR.AVOL * (
                        case when (MTM.TTM='C') then
                          ((case when COALESCE(MMU.KAPI, 1.0) <> 0.0 then COALESCE(MMU.KAPI * 1.0, 1.0) else 1.0 end)
                            / (case when COALESCE(MMU.KASI,1.0) <> 0.0 then COALESCE(MMU.KASI * 1.0, 1.0) else 1.0 end)) 
                          * 
                          ((case when COALESCE(MMU.KVPI,1.0) <> 0.0 then COALESCE(MMU.KVPI * 1.0, 1.0) else 1.0 end)
                            / (case when COALESCE(MMU.KVSI,1.0) <> 0.0 then COALESCE(MMU.KVSI * 1.0, 1.0) else 1.0 end))
                        else
                          case when (KMTE.CODMTE in ('GESIS','GISS')) then
                            (case when COALESCE(MMU.KAPI, 1.0) <> 0.0 then COALESCE(MMU.KAPI * 1.0, 1.0) else 1.0 end) 
	                         / (case when COALESCE(MMU.KASI,1.0) <> 0.0 then COALESCE(MMU.KASI * 1.0, 1.0) else 1.0 end)
                          else
                            1.0
                          end
                        end
                      ) as M_ILPQR_AVOL
                    , {MSEHelper.GetSelectMseMmuMtmKmte_SIZE_CLASSForOracle()}                            
		            from UTE        
                    inner join SINFO on SINFO.IDN = UTE.IDN
                    inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                    inner join CAL on CAL.IDN = UTE.IDN and CAL.DTG between @DTGFROM and @DTGTO
		            {(innerJoinMmuMse ? "inner" : "left")} join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and KMU =
		            (
                        select kmu from (
			            select KMU from MMU
			            where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and CAL.DTG >= MMU.DMON and CAL.DTG <= MMU.DMOF and rownum<=1
			            order by KMU desc)
		            )
                    left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
		            left join KMTE on KMTE.KTE = MTM.KTE
                    inner join M_ILPQR on M_ILPQR.IDN = MMU.IDN and M_ILPQR.KSE = MMU.KSE
                    and M_ILPQR.DTQ between CAL.DTG || '0000' and CAL.DTG || '5959'
                    and M_ILPQR.TYPQ = '{measureType.GetDbValue()}' ");

            qb.Append($@"
                    {(innerJoinMmuMse ? "inner" : "left")} join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE ");

            if (filterOnXlutTable)
            {
                qb.Append($@"
                    left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }

            qb.Append($@"
                    where UTE.KS = @KS and PPR.FCAT not in ('{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}') ");
        }
    }
}