using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static partial class M_ICOMDRDB
    {
        private static string QueryLoadSearchForExtendedForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"select M_ICOMDR.IDN, M_ICOMDR.DTC, M_ICOMDR.SRC, M_ICOMDR.KSE, M_ICOMDR.DTE, M_ICOMDR.FST, M_ICOMDR.GRA, M_ICOMDR.MOD, M_ICOMDR.PRX, M_ICOMDR.PTX, M_ICOMDR.BRX, M_ICOMDR.BTX, M_ICOMDR.DUR, M_ICOMDR.BMK
                    , MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM, MSE.FTYM, MSE.TYP, MSE.IDTLT, MSE.PRT, XLUT.DL as PROTOCOL
                    , MSE.FMS, MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, {MSEHelper.GetSelectMse_BRAND_MODELForOracle()}
	                , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE, {MSEHelper.GetSelectMseMtmKmte_SIZE_CLASSForOracle()}
                    , UTE.KUT, UTE.KS, UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    , UTU.KUU, UFI.KUF, coalesce(UFI.CODUFI, UTU.CODUU) as CODUU, {UTEHelper.GetSelectUfiUtu_UnicodeDESCRForOracle()}              
                    , SINFO.DNE1
                    from M_ICOMDR 
                    left join SINFO on SINFO.IDN = M_ICOMDR.IDN
                    left join MSE on MSE.IDN = M_ICOMDR.IDN and MSE.KSE = M_ICOMDR.KSE
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
                    left join KMTE on KMTE.KTE = MTM.KTE
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
	                left join MMU on MMU.IDN = M_ICOMDR.IDN and MMU.KSE = M_ICOMDR.KSE and KMU = 
	                ( 
                       select kmu from (
		                select KMU from MMU 
		                where MMU.IDN = M_ICOMDR.IDN and MMU.KSE = M_ICOMDR.KSE 
		                and substring(M_ICOMDR.DTC,1,8) >= MMU.DMON and substring(M_ICOMDR.DTC,1,8) <= MMU.DMOF and rownum<=1
		                order by KMU desc)	
	                ) 
	                left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
	                left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
	                left join UTU on UTU.IDN = UTE.IDN and UTU.KUT = UTE.KUT and substring(M_ICOMDR.DTC,1,8) between UTU.DTIN and UTU.DTEN 
	                left join UFI on UFI.IDN = UTE.IDN and UFI.KUF = UTU.KUF
                    where 1=1");

            return query.ToString();
        }
    }
}