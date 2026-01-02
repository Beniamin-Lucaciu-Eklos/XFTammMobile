using System;
using System.Collections.Generic;
using System.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMC
{
    public static partial class MMCDB
    {
        private static string QueryLoadSearchForOracle()
        {
            return $@"select MMC.IDN, MMC.KMC, MMC.KUT, MMC.KMU, MMC.KSE, MMC.TYC, MMC.DCON, MMC.DCOF	
	                , coalesce(MSE.CODMSE, MMC.CODMMC) as CODMMC
	                , coalesce(MSE.MOM, MMC.MOC) as MOC, coalesce(MSE.MAM, MMC.MAC) as MAC
	                , (case when coalesce(MSE.MAM, MMC.MAC) is null then coalesce(MSE.MOM, MMC.MOC) else (case when coalesce(MSE.MOM, MMC.MOC) is null then coalesce(MSE.MAM, MMC.MAC) else coalesce(MSE.MAM, MMC.MAC) || ' ' || coalesce(MSE.MOM, MMC.MOC) end) end) BRAND_MODEL	
	                , coalesce(MSE.POI, MMC.POI) as POI, coalesce(MSE.POM, MMC.POM) as POM, coalesce(MSE.NCM, MMC.NCC) as NCC
	                , coalesce(MSE.TEL, MMC.TEL) as TEL, coalesce(MSE.OPE, MMC.OPE) as OPE, coalesce(MSE.PIN, MMC.PIN) as PIN, coalesce(MSE.PUK, MMC.PUK) as PUK
                    , MSE.KS, MSE.CLM, MSE.IDTLT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL, MSE.PRT
	                , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE
	                , UTE.CODUTE, UTE.KS, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
	                from MMC
	                inner join SINFO ON SINFO.IDN = MMC.IDN
	                inner join UTE ON UTE.IDN = MMC.IDN AND UTE.KUT = MMC.KUT 
	                left join UTE UTE_MASTER ON UTE_MASTER.IDN = UTE.IDN AND UTE_MASTER.KUT = UTE.KUTP 
	                left join MSE ON MSE.IDN = MMC.IDN AND MSE.KSE = MMC.KSE
	                left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = UTE.KS 
	                left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
                    left join KMTE on KMTE.KTE = MTM.KTE
	                left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'	  
	                where @DATE12 between MMC.DCON and MMC.DCOF";
        }
    }
}