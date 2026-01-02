using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    public static partial class MSEDB
    {
        private static string QueryLoadSearchForWarehouseDeviceForOracle()
        {
            string query = $@"select MSE.IDN, MSE.KSE, MSE.KS, MSE.TYP, MSE.FTYM, MSE.FMS, MSE.KTM
                    , MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM
                    , (case when MSE.MAM is null then MSE.MOM else (case when MSE.MOM is null then MSE.MAM else MSE.MAM || ' ' || MSE.MOM end) end) BRAND_MODEL
                    , MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, MSE.IDTLT, MSE.PRT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL
                    , (case when MSE.TYP is not null then '?' else (case when MSE.FTYM = 'C' then '{MdmMeterKind.SmartMeter.ToString()}' else '{MdmMeterKind.Meter.ToString()}' end) end) as METER_KIND
                    , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE
                    , (case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((MSE.CLM * 10) as VARCHAR2(4000)) end) as SIZE_CLASS
                    , SINFO.DNE1
                    , MMU.KMU, MMC.KMC, MMU.DMON, MMU.DMOF, UTE.KUT, UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    from MSE
                    inner join SINFO on SINFO.IDN = MSE.IDN
                    left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and @DATE8 between MMU.DMON and MMU.DMOF
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
					left join KMTE on KMTE.KTE = MTM.KTE 
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                    left join MMC on MMC.IDN = MSE.IDN and MMC.KSE = MSE.KSE and  @DATE12 between MMC.DCON and MMC.DCOF 
                    left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    where 1=1";

            return query;
        }

        private static string QueryLoadSearchforWarehouseMeterForOracle()
        {
            string query = $@"select MSE.IDN, MSE.KSE, MSE.KS, MSE.TYP, MSE.FTYM, MSE.FMS, MSE.KTM
                    , MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM
                    , (case when MSE.MAM is null then MSE.MOM else (case when MSE.MOM is null then MSE.MAM else MSE.MAM || ' ' || MSE.MOM end) end) BRAND_MODEL
                    , MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, MSE.IDTLT, COALESCE(MSE.PRT, MMU.PRT) as PRT, coalesce(XLUT.DL, M_MSEEX.PRT) as PROTOCOL
                    , (case when MSE.TYP is not null then '?' else (case when MSE.FTYM = 'C' then '{MdmMeterKind.SmartMeter.ToString()}' else '{MdmMeterKind.Meter.ToString()}' end) end) as METER_KIND
                    , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE
                    , (case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((MSE.CLM * 10) as VARCHAR2(4000)) end) as SIZE_CLASS
                    , coalesce(SIM_MSE.KSE, MMU.KSE) as SIM_KSE, SIM_MMC.KMC as SIM_KMC, coalesce(SIM_MSE.CODMSE, SIM_MMC.CODMMC) as SIM_CODMSE
                    , coalesce(MMU.TEL, SIM_MSE.TEL, SIM_MMC.TEL) as SIM_TEL, coalesce(MMU.TELD, SIM_MSE.TELD, SIM_MMC.TELD) as SIM_TELD, coalesce(MMU.OPE, SIM_MSE.OPE, SIM_MMC.OPE) as SIM_OPE
                    , SINFO.DNE1
                    , M_PLG.KPL, M_PLG.DPL, MMU.KMU, MMU.FCM MMU_FCM, MMU.IPA MMU_IPA, MMU.IPP MMU_IPP, M_MSEEX.NCLK M_MSEEX_NCLK
                    from MSE
                    inner join SINFO on SINFO.IDN = MSE.IDN
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
					left join KMTE on KMTE.KTE = MTM.KTE 
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                    left join MSE SIM_MSE on SIM_MSE.IDN = MSE.IDN and SIM_MSE.KSE = MSE.KSESIM
                    left join MMC SIM_MMC on SIM_MMC.IDN = MSE.IDN and SIM_MMC.KSE = MSE.KSE and SIM_MMC.KUT is null and SIM_MMC.KMU is null and SIM_MMC.TYC = 'N' and  @DATE12 between SIM_MMC.DCON and SIM_MMC.DCOF 
                    left join M_PLGMSE on M_PLGMSE.IDN = MSE.IDN and M_PLGMSE.KSE = MSE.KSE
                    left join M_PLG on M_PLG.IDN = M_PLGMSE.IDN and M_PLG.KPL = M_PLGMSE.KPL
                    left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and @DATE8 between MMU.DMON and MMU.DMOF
                    left join M_MSEEX on M_MSEEX.IDN = MSE.IDN and M_MSEEX.KSE = MSE.KSE
                    where MSE.TYP is null";

            return query;
        }

        private static string QueryLoadSearchForRegisteredMeterForOracle(bool addMMC)
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"select MSE.IDN, MSE.KSE, MSE.KS, MSE.TYP, MSE.FTYM, MSE.FMS, MSE.KTM
                    , coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, coalesce(MSE.CLM, MMU.CLM) as CLM
                    , coalesce(MSE.MOM, MMU.MOM) as MOM, coalesce(MSE.MAM, MMU.MAM) as MAM
                    , (case when coalesce(MSE.MAM, MMU.MAM) is null then coalesce(MSE.MOM, MMU.MOM) else (case when coalesce(MSE.MOM, MMU.MOM) is null then coalesce(MSE.MAM, MMU.MAM) else coalesce(MSE.MAM, MMU.MAM) || ' ' || coalesce(MSE.MOM, MMU.MOM) end) end) BRAND_MODEL
                    , coalesce(MSE.POI, MMU.POI) as POI, coalesce(MSE.POM, MMU.POM) as POM, coalesce(MSE.NCM, MMU.NCM) as NCM, coalesce(MSE.NDM, MMU.NDM) as NDM
                    , coalesce(MSE.IDTLT, MMU.IDTLT) as IDTLT, coalesce(MSE.PRT, MMU.PRT) as PRT, coalesce(XLUT.DL, M_MSEEX.PRT) as PROTOCOL
                    , (case when MSE.TYP is not null then '?' else (case when coalesce(MSE.FTYM, MMU.FTYM) = 'C' then '{MdmMeterKind.SmartMeter.ToString()}' else '{MdmMeterKind.Meter.ToString()}' end) end) as METER_KIND
                    , MMU.KUT, MMU.KMU, MMU.DMON, MMU.DMOF, MMU.DTL
                    , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE                    
                    , (case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((coalesce(MSE.CLM, MMU.CLM) * 10) as VARCHAR2(4000)) end) as SIZE_CLASS
                    , coalesce(SIM_MSE.KSE, MMU.KSE) as SIM_KSE, SIM_MMC.KMC as SIM_KMC, coalesce(SIM_MSE.CODMSE, SIM_MMC.CODMMC) as SIM_CODMSE
                    , coalesce(SIM_MSE.TEL, MMU.TEL, SIM_MMC.TEL) as SIM_TEL, coalesce(SIM_MSE.TELD, MMU.TELD, SIM_MMC.TELD) as SIM_TELD, coalesce(SIM_MSE.OPE, MMU.OPE, SIM_MMC.OPE) as SIM_OPE
                    , UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE, SINFO.DNE1
                    , M_PLG.KPL, M_PLG.DPL, MMU.FCM MMU_FCM, MMU.IPA MMU_IPA, MMU.IPP MMU_IPP, M_MSEEX.NCLK M_MSEEX_NCLK ");

            if (addMMC)
            {
                query.Append($", MMC.KMC, MMC.CODMMC)");
            }

            query.AppendLine($@"
                    from MSE
                    inner join SINFO on SINFO.IDN = MSE.IDN
                    left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and @DATE8 between MMU.DMON and MMU.DMOF
                    left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
					left join KMTE on KMTE.KTE = MTM.KTE 
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                    left join M_PLGMSE on M_PLGMSE.IDN = MSE.IDN and M_PLGMSE.KSE = MSE.KSE
                    left join M_PLG on M_PLG.IDN = M_PLGMSE.IDN and M_PLG.KPL = M_PLGMSE.KPL
                    left join MSE SIM_MSE on SIM_MSE.IDN = MSE.IDN and SIM_MSE.KSE = MSE.KSESIM
                    left join MMC SIM_MMC on SIM_MMC.IDN = UTE.IDN and SIM_MMC.KUT = UTE.KUT and SIM_MMC.TYC = 'N' and @DATE12 between SIM_MMC.DCON and SIM_MMC.DCOF 
                    left join M_MSEEX on M_MSEEX.IDN = MSE.IDN and M_MSEEX.KSE = MSE.KSE");

            if (addMMC)
            {
                query.AppendLine($"left join MMC on MMC.IDN = UTE.IDN and MMC.KUT = UTE.KUT and @DATE12 between MMC.DCON and MMC.DCOF ");
            }

            query.AppendLine($"where MSE.TYP is null");

            return query.ToString();
        }

        private static string QueryLoadSearchforWarehouseConnectedEquipmentForOracle()
        {
            string query = $@"select MSE.IDN, MSE.KSE, MSE.KS, MSE.TYP, MSE.FTYM, MSE.FMS, MSE.KTM
                    , MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM, MSE.TEL, MSE.OPE, MSE.PIN, MSE.PUK
                    , (case when MSE.MAM is null then MSE.MOM else (case when MSE.MOM is null then MSE.MAM else MSE.MAM || ' ' || MSE.MOM end) end) BRAND_MODEL
                    , MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, MSE.IDTLT, MSE.PRT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL
                    , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE
                    , (case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((MSE.CLM * 10) as VARCHAR2(4000)) end) as SIZE_CLASS
                    , SINFO.DNE1
                    from MSE
                    inner join SINFO on SINFO.IDN = MSE.IDN
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
                    left join KMTE on KMTE.KTE = MTM.KTE 
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                    where MSE.TYP is not null ";

            return query;
        }

        private static string QueryLoadSearchforRegisteredConnectedEquipmentForOracle()
        {
            string query = $@"select MSE.IDN, MSE.KSE, MSE.KS, MSE.TYP, MSE.FTYM, MSE.FMS, MSE.KTM
                    , MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM, MSE.TEL, MSE.OPE, MSE.PIN, MSE.PUK
                    , (case when MSE.MAM is null then MSE.MOM else (case when MSE.MOM is null then MSE.MAM else MSE.MAM || ' ' || MSE.MOM end) end) BRAND_MODEL
                    , MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, MSE.IDTLT, MSE.PRT, coalesce(XLUT.DL, MSE.PRT) as PROTOCOL
                    , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE
                    , (case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((MSE.CLM * 10) as VARCHAR2(4000)) end) as SIZE_CLASS
                    , MMC.KMC, MMC.KUT, MMC.DCON, MMC.DCOF
                    , UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE, SINFO.DNE1
                    from MSE
                    inner join SINFO on SINFO.IDN = MSE.IDN
                    left join MMC on MMC.IDN = MSE.IDN and MMC.KSE = MSE.KSE and @DATE12 between MMC.DCON and MMC.DCOF 
                    left join UTE on UTE.IDN = MMC.IDN and UTE.KUT = MMC.KUT
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
                    left join KMTE on KMTE.KTE = MTM.KTE 
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                    where MSE.TYP is not null ";

            return query;
        }
    }
}