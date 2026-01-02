using System;
using System.Text;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTE
{
    public static partial class UTEDB
    {
        private static string QueryLoadSearchForOracle(bool Load)
        {
            StringBuilder query = new StringBuilder();

            //TODO: usare i metodi di UTEHelper e MSEHelper

            //TODO: Make in generic for PG and ORA
            query.Append($@"select UTE.IDN
                    , UTE.KUT, UTE.KS, UTE.CODUTE, UTE.KPP, UTE.DTON, UTE.DTOF, UTE.IND, UTE.NIN
                    , UTE.POSX, UTE.POSY, UTE.POSZ, UTE.TGPS, UTE.XMB, UTE.UBM, UTE.FAC, UTE.NTE 
                    , UTE.NCN, UTE.NCA, UTE.NSC, UTE.NPI
                    , (case when UTE.NCA is null then cast(UTE.NCN as VARCHAR2(4000)) else cast(UTE.NCN as VARCHAR2(4000)) || ';' || UTE.NCA end) as STREET_NUMBER
                    , (case when UTE.NSC is null then UTE.NPI else (case when UTE.NPI is null then UTE.NSC else UTE.NSC || ';' || UTE.NPI end) end) as ROOM
                    , UTE.KCOM, UTE.KST
                    , SINFO.DNE1 
                    , coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    , CSE.DCOM, CSE.DREG, CSE.DPRO, CSE.ZIP, CSE.XKSE 
                    , STE.DST, STE.LOC 
                    , (case when STE.KST is null then UTE.IND else ( 
                      (case when CSE.DCOM is null then '' else CSE.DCOM end)  || ';' ||
                      (case when STE.DST is null then '' else STE.DST end)  || ';' ||
	                  (case when UTE.NCN is null then '' else cast(UTE.NCN as VARCHAR2(4000)) end)   || ';' ||
	                  (case when UTE.NCA is null then '' else UTE.NCA end) ) end) as ADDR
                    , PIM.KIA, PIM.AMIN, PIM.AMEN, IMP.DIA
	                , MMU.KMU as KMU, MMU.KSE as KSE, MMU.DMON as DMON, MMU.DMOF as DMOF, MMU.DTL as DTL
	                , coalesce(MSE.CODMSE, MMU.CODMSE) as CODMSE, coalesce(MSE.CLM, MMU.CLM) as CLM
	                , coalesce(MSE.MOM, MMU.MOM) as MOM, coalesce(MSE.MAM, MMU.MAM) as MAM
	                , (case when coalesce(MSE.MAM, MMU.MAM) is null then coalesce(MSE.MOM, MMU.MOM) else (case when coalesce(MSE.MOM, MMU.MOM) is null then coalesce(MSE.MAM, MMU.MAM) else coalesce(MSE.MAM, MMU.MAM) || ' ' || coalesce(MSE.MOM, MMU.MOM) end) end) as BRAND_MODEL
	                , coalesce(MSE.POI, MMU.POI) as POI, coalesce(MSE.POM, MMU.POM) as POM, coalesce(MSE.NCM, MMU.NCM) as NCM, coalesce(MSE.NDM, MMU.NDM) as NDM
	                , coalesce(MSE.IDTLT, MMU.IDTLT) as IDTLT, coalesce(MSE.PRT, MMU.PRT) as PRT, coalesce(XLUT.DL, MMU.PRT) as PROTOCOL
	                , coalesce(MSE.FTYM, MMU.FTYM) as FTYM, MSE.TYP, MSE.KTM
                    , M_IDEDC.VAL as VF, MTM.TTM, KMTE.CODMTE
                    , (case when MSE.KS = 'E' then (case when KMTE.KTE is null then MTM.TTM else KMTE.CODMTE end) else cast((coalesce(MSE.CLM, MMU.CLM) * 10) as VARCHAR2(4000)) end) as SIZE_CLASS
                    , MMS.FSL
                    , UTU.KUU as KUU, UTU.KUF as KUF, UTU.DTIN as DTIN , UTU.DTEN as DTEN                        
	                , coalesce(UFI.CODUFI, UTU.CODUU) as CODUU, coalesce(UFI.RAG, UTU.DUU) as DUU, coalesce(UFI.TEL, UTU.TEL) as TEL
	                , coalesce(UFI.CF, UTU.UCF) as UCF, coalesce(UFI.NOM, UTU.NOM) as NOM, coalesce(UFI.COG, UTU.COG) as COG
	                , cast((case when UFI.KUF is null then UTU.DUU else (case when (UFI.COG is not null and UFI.NOM is not null and (UFI.FTU = 'P' or (UFI.FTU = 'A' and UFI.RAG is null))) then UFI.NOM || ' ' || UFI.COG else UFI.RAG  end) end) as VARCHAR2(4000)) DESCR	
	                , UFI.FST as FST, UFI.FTU as FTU, UFI.EML as EML, UFI.NTE as CUSTOMER_NTE, coalesce(UFI.DTIN, UTU.DTIN) as REGISTER_DATE  
                    , UTC.KUC, UTC.FSV, UTC.DCON, UTC.DCOF, coalesce(UTC.FSV, '{MdmSupplyContractStatusKind.Active.GetDbValue()}') as CONTRACT_STATUS 
                    , UTV.KUV, UTV.DVON, UTV.DVOF, UTV.TTE
                    , (case when UTE.KS = 'E' then UTV.TTE else (case when UTE.XMB = 'X' then 'M' else 'B' end) end) as TENS_PRES 
                    , UTPAR.DTIN as UTPAR_DTIN, UTPAR.DTEN as UTPAR_DTEN, UTPAR.PAR, coalesce(UTPAR.VAS, 'D') as VAS
                    , UTSTA.DTIN as UTSTA_DTIN, UTSTA.DTEN as UTSTA_DTEN, coalesce(UTSTA.FSO, '{MdmSupplyPointStatusKind.Active.GetDbValue()}') as FSO, UTSTA.NTE as UTSTA_NTE, PREVIOUS.DTEN as PREVIOUS_DTEN
                    ,MMU.FCM MMU_FCM,  CASE WHEN UTE.KS = 'E' THEN PPR.FCAT ELSE NULL END as FCAT
                    ,CASE WHEN UTE.KS = 'G' THEN UTE.RUT ELSE NULL END as RUTG, CASE WHEN UTE.KS = 'H' THEN UTE.RUT ELSE NULL END as RUTH
                    from UTE
                    inner join SINFO on SINFO.IDN = UTE.IDN
                    left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
                    left join CSE on CSE.IDN = UTE.IDN and CSE.KCOM = UTE.KCOM
                    left join STE on STE.IDN = UTE.IDN and STE.KST = UTE.KST
                    left join PIM on PIM.IDN = UTE.IDN and PIM.KPP = UTE.KPP and @DATE6 between PIM.AMIN and PIM.AMEN 
                    left join IMP on IMP.IDN = PIM.IDN and IMP.KIA = PIM.KIA
	                left join (
		                select MMU.IDN, MMU.KUT, max(MMU.KMU) KMU from MMU where @DATE8 between MMU.DMON and MMU.DMOF group by MMU.IDN, MMU.KUT
	                ) MMU_ULT on MMU_ULT.IDN = UTE.IDN and MMU_ULT.KUT = UTE.KUT
	                left join MMU on MMU.IDN = MMU_ULT.IDN and MMU.KMU = MMU_ULT.KMU
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE and MSE.TYP is null
                    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = coalesce(MSE.PRT, MMU.PRT) and XLUT.LKS = UTE.KS
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
					left join KMTE on KMTE.KTE = MTM.KTE
                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                    left join MMS on MMS.IDN = UTE.IDN and MMS.KUT = UTE.KUT and @DATE12 between MMS.DTIN and MMS.DTEN                  
                    left join UTU on UTU.IDN = UTE.IDN and UTU.KUT = UTE.KUT and @DATE8 between UTU.DTIN and UTU.DTEN 
                    left join UFI on UFI.IDN = UTE.IDN and UFI.KUF = UTU.KUF
                    left join UTC on UTC.IDN = UTE.IDN and UTC.KUT = UTE.KUT and @DATE8 between UTC.DCON and UTC.DCOF 
                    left join UTV on UTV.IDN = UTE.IDN and UTV.KUC = UTC.KUC and @DATE8 between UTV.DVON and UTV.DVOF
                    left join UTPAR ON UTPAR.KUT = UTE.KUT and UTPAR.IDN = UTE.IDN and UTPAR.PAR = 'PPMD' and @DATE8 between UTPAR.DTIN and UTPAR.DTEN 
                    left join UTSTA on UTSTA.IDN = UTE.IDN and UTSTA.KUT = UTE.KUT and @DATE8 between UTSTA.DTIN and UTSTA.DTEN
                    left join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
        ");

            if (Load)
            {
                query.AppendLine($@"
                    left join (
						select UTSTA.IDN, UTSTA.KUT, max(UTSTA.DTEN) DTEN
						from UTSTA
						inner join UTE on UTE.IDN = @IDN and UTE.KUT = @KUT
						where @DATE8 > UTSTA.DTEN						
						group by UTSTA.IDN, UTSTA.KUT			
					) PREVIOUS on PREVIOUS.IDN = UTE.IDN and PREVIOUS.KUT = UTE.KUT                  
                    where UTE.IDN = @IDN and UTE.KUT = @KUT");
            }
            else
            {
                query.AppendLine($@"
                    left join (
						select UTSTA.IDN, UTSTA.KUT, max(UTSTA.DTEN) DTEN
						from UTSTA
						inner join UTE on UTE.IDN = UTSTA.IDN and UTE.KUT = UTSTA.KUT
						where @DATE8 > UTSTA.DTEN						
						group by UTSTA.IDN, UTSTA.KUT			
					) PREVIOUS on PREVIOUS.IDN = UTE.IDN and PREVIOUS.KUT = UTE.KUT
                    where 1=1");
            }

            return query.ToString();
        }
    }
}
