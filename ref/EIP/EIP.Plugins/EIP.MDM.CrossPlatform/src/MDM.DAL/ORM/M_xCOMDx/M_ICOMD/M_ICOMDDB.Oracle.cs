using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static partial class M_ICOMDDB
    {
        private static string QueryLoadSearchForExtendedForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"select M_ICOMD.IDN, M_ICOMD.DTC, M_ICOMD.SRC, M_ICOMD.KSE, M_ICOMD.DTE, M_ICOMD.FST, M_ICOMD.GRA, M_ICOMD.MOD, M_ICOMD.PRX, M_ICOMD.PTX, M_ICOMD.BRX, M_ICOMD.BTX, M_ICOMD.DUR, M_ICOMD.BMK       
                    , M_ICOMD.PRX, M_ICOMD.PTX, M_ICOMD.BRX, M_ICOMD.BTX, M_ICOMD.DUR, M_ICOMD.BMK
                    , MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM, MSE.FTYM, MSE.TYP, MSE.IDTLT, MSE.PRT, XLUT.DL as PROTOCOL
                    , MSE.FMS, MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, {MSEHelper.GetSelectMse_BRAND_MODELForOracle()}
	                , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE, {MSEHelper.GetSelectMseMtmKmte_SIZE_CLASSForOracle()}       
                    , SINFO.DNE1, MSE.KSE, MSE.CODMSE
                    from M_ICOMD 
                    left join SINFO on SINFO.IDN = M_ICOMD.IDN
                    left join MSE on MSE.IDN = M_ICOMD.IDN and MSE.KSE = M_ICOMD.KSE
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
                    left join KMTE on KMTE.KTE = MTM.KTE
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                    where 1=1");

            return query.ToString();
        }

        private static string QueryLoadSearchForExtendedExtendedForOracle()
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"select M_ICOMD.IDN, M_ICOMD.DTC, M_ICOMD.SRC, M_ICOMD.KSE, M_ICOMD.DTE, M_ICOMD.FST, M_ICOMD.GRA, M_ICOMD.MOD, M_ICOMD.PRX, M_ICOMD.PTX, M_ICOMD.BRX, M_ICOMD.BTX, M_ICOMD.DUR, M_ICOMD.BMK
                    , MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM, MSE.FTYM, MSE.TYP, MSE.IDTLT, MSE.PRT, XLUT.DL as PROTOCOL
                    , MSE.FMS, MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, {MSEHelper.GetSelectMse_BRAND_MODELForOracle()}
	                , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE, {MSEHelper.GetSelectMseMtmKmte_SIZE_CLASSForOracle()}
                    , UTE.KUT, UTE.KS, UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    , UTU.KUU, UFI.KUF, coalesce(UFI.CODUFI, UTU.CODUU) as CODUU, {UTEHelper.GetSelectUfiUtu_UnicodeDESCRForOracle()}              
                    , SINFO.DNE1
                    from M_ICOMD 
                    left join SINFO on SINFO.IDN = M_ICOMD.IDN
                    left join MSE on MSE.IDN = M_ICOMD.IDN and MSE.KSE = M_ICOMD.KSE
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
                    left join KMTE on KMTE.KTE = MTM.KTE
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
	                left join MMU on MMU.IDN = M_ICOMD.IDN and MMU.KSE = M_ICOMD.KSE and KMU = 
	                ( 
                      select kmu from (
		                select KMU from MMU 
		                where rownum<= 1 and MMU.IDN = M_ICOMD.IDN and MMU.KSE = M_ICOMD.KSE 
		                and substring(M_ICOMD.DTC,1,8) >= MMU.DMON and substring(M_ICOMD.DTC,1,8) <= MMU.DMOF
		                order by KMU desc)	
	                ) 
	                left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
	                left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
	                left join UTU on UTU.IDN = UTE.IDN and UTU.KUT = UTE.KUT and substring(M_ICOMD.DTC,1,8) between UTU.DTIN and UTU.DTEN 
	                left join UFI on UFI.IDN = UTE.IDN and UFI.KUF = UTU.KUF
                    where 1=1");

            return query.ToString();
        }
    }
}
