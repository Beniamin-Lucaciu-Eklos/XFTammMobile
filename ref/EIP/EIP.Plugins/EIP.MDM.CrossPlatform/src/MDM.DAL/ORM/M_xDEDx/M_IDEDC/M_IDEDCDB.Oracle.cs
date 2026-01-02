using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static partial class M_IDEDCDB
    {
        private static string QueryLoadSearchForOracle(MdmServiceKind service)
        {
            string today8 = DateTime.Now.GetDbValue(StringDateMode.yyyyMMdd);

            StringBuilder query = new StringBuilder();

            query.Append($@"select M_IDEDC.IDN, M_IDEDC.CODE, M_IDEDC.DTA, M_IDEDC.DTE, M_IDEDC.DTC, M_IDEDC.RSRC, M_IDEDC.TSRC, M_IDEDC.CAT, M_IDEDC.VAL, M_IDEDC.UOM, M_IDEDC.UPD
                    , MSE.KSE, MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM, MSE.FTYM, MSE.TYP, MSE.IDTLT, MSE.PRT, XLUT.DL as PROTOCOL
                    , MSE.FMS, MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, {MSEHelper.GetSelectMse_BRAND_MODELForOracle()}
                    , MTM.TTM, KMTE.CODMTE, IDEDVF.VAL as VF
	                , {MSEHelper.GetSelectMseMtmKmte_SIZE_CLASSForOracle()}    
                    , UTE.KUT, UTE.KS, UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
	                , UTU.KUU, UFI.KUF, coalesce(UFI.CODUFI, UTU.CODUU) as CODUU, {UTEHelper.GetSelectUfiUtu_UnicodeDESCRForOracle()}
                    , SINFO.DNE1
                    from M_IDEDC
                    inner join SINFO on SINFO.IDN = M_IDEDC.IDN
                    inner join MSE on MSE.IDN = M_IDEDC.IDN and MSE.KSE = M_IDEDC.KSE
	                left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
                    left join KMTE on KMTE.KTE = MTM.KTE
                    left join M_IDEDC IDEDVF on IDEDVF.IDN = MSE.IDN and IDEDVF.KSE = MSE.KSE and IDEDVF.CODE = 'FWVERS'
                    left join MMU on MMU.IDN = M_IDEDC.IDN and MMU.KSE = M_IDEDC.KSE and KMU =
                    (
                     select kmu from 
                         (
                        select KMU from MMU
                        where rownum<=1 and MMU.IDN = M_IDEDC.IDN and MMU.KSE = M_IDEDC.KSE
                        and substring(M_IDEDC.DTA, 1, 8) >= MMU.DMON and substring(M_IDEDC.DTA,1,8) <= MMU.DMOF
                        order by KMU desc
                          )
                    ) 
                    left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    left join UTU on UTU.IDN = UTE.IDN and UTU.KUT = UTE.KUT and substring(M_IDEDC.DTA,1,8) between UTU.DTIN and UTU.DTEN
	                left join UFI on UFI.IDN = UTE.IDN and UFI.KUF = UTU.KUF
                    where MSE.KS = '{service.GetDbValue()}'");

            return query.ToString();
        }
    }
}
