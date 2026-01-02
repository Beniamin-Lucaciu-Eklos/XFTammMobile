using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static partial class M_IDEDDB
    {
        private static string QueryLoadSearchForExtendedForOracle(MdmServiceKind service)
        {
            StringBuilder query = new StringBuilder();

            query.Append($@"select M_IDED.IDN, M_IDED.KSE, M_IDED.CODE,	M_IDED.DTA,	M_IDED.DTU,	M_IDED.DTE,	M_IDED.DTC,	M_IDED.RSRC, M_IDED.TSRC, M_IDED.CAT, M_IDED.VAL, M_IDED.UOM, M_IDED.UPD
                        , MSE.CODMSE, MSE.KS, MSE.CLM, MSE.MOM, MSE.MAM, MSE.FTYM, MSE.TYP, MSE.IDTLT, MSE.PRT, XLUT.DL as PROTOCOL
                        , MSE.FMS, MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, {MSEHelper.GetSelectMse_BRAND_MODELForOracle()}
	                    , MTM.TTM, KMTE.CODMTE, {MSEHelper.GetSelectMseMtmKmte_SIZE_CLASSForOracle()}
                        , M_IDEDC.VAL as VF, SINFO.DNE1
                        from M_IDED 
                        inner join SINFO on SINFO.IDN = M_IDED.IDN
                        inner join MSE on MSE.IDN = M_IDED.IDN and MSE.KSE = M_IDED.KSE and KS = '{service.GetDbValue()}'
					    left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
	                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
	                    left join KMTE on KMTE.KTE = MTM.KTE
	                    left join M_IDEDC on M_IDEDC.IDN = MSE.IDN and M_IDEDC.KSE = MSE.KSE and M_IDEDC.CODE = '{MdmDeviceDataCode.FirmwareVersion}'
                        where 1=1");

            return query.ToString();
        }

        private static string QueryLoadSearchForExtendedExtendedForOracle(MdmServiceKind service)
        {
            string today8 = DateTime.Now.GetDbValue(StringDateMode.yyyyMMdd);

            StringBuilder query = new StringBuilder();

            query.Append($@"select M_IDED.IDN, M_IDED.CODE, M_IDED.DTA, M_IDED.DTU, M_IDED.DTE, M_IDED.DTC, M_IDED.RSRC, M_IDED.TSRC, M_IDED.CAT, M_IDED.VAL, M_IDED.UOM
	                , MSE.KSE, MSE.CODMSE, MSE.CLM, MSE.MOM, MSE.MAM, MSE.FTYM, MSE.TYP, MSE.IDTLT, MSE.PRT, XLUT.DL as PROTOCOL
	                , MSE.FMS, MSE.POI, MSE.POM, MSE.NCM, MSE.NDM, {MSEHelper.GetSelectMse_BRAND_MODELForOracle()}
                    , MTM.TTM, KMTE.CODMTE, IDEDVF.VAL as VF
                    , {MSEHelper.GetSelectMseMtmKmte_SIZE_CLASSForOracle()} 
                    , UTE.KUT, UTE.KS, UTE.CODUTE, coalesce(UTE_MASTER.CODUTE, UTE.CODUTE) as MASTERCODE
                    , UTU.KUU, UFI.KUF, coalesce(UFI.CODUFI, UTU.CODUU) as CODUU, {UTEHelper.GetSelectUfiUtu_UnicodeDESCRForOracle()}
	                , SINFO.DNE1
	                from M_IDED
	                inner join SINFO on SINFO.IDN = M_IDED.IDN
	                inner join MSE on MSE.IDN = M_IDED.IDN and MSE.KSE = M_IDED.KSE
	                left join XLUT on XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS
	                left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM 
	                left join KMTE on KMTE.KTE = MTM.KTE              
	                left join M_IDEDC IDEDVF on IDEDVF.IDN = MSE.IDN and IDEDVF.KSE = MSE.KSE and IDEDVF.CODE = 'FWVERS'
	                left join MMU on MMU.IDN = M_IDED.IDN and MMU.KSE = M_IDED.KSE and KMU = 
	                (  select kmu from (
		                select KMU from MMU 
		                where MMU.IDN = M_IDED.IDN and MMU.KSE = M_IDED.KSE 
		                and substring(M_IDED.DTU,1,8) >= MMU.DMON and substring(M_IDED.DTU,1,8) <= MMU.DMOF and rownum <=1
		                order by KMU desc)	
	                ) 
	                left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
	                left join UTE UTE_MASTER on UTE_MASTER.IDN = UTE.IDN and UTE_MASTER.KUT = UTE.KUTP
	                left join UTU on UTU.IDN = UTE.IDN and UTU.KUT = UTE.KUT and substring(M_IDED.DTU,1,8) between UTU.DTIN and UTU.DTEN 
	                left join UFI on UFI.IDN = UTE.IDN and UFI.KUF = UTU.KUF
	                where MSE.KS = '{service.GetDbValue()}'");

            return query.ToString();
        }

        private static List<M_IDED> BuildUpdateChangeStateForOracle(M_IDED_ForChangesUpdate item, ITrnQueryBuilder qb)
        {
            string temporaryTableName = $"{nameof(M_IDED)}_Update";

            try
            {
                qb.Append($"CREATE TABLE {temporaryTableName} (IDN CHAR(4), KSE CHAR(6), CODE VARCHAR2(8), DTA CHAR(14))");
                qb.Execute();

                qb.Append($@"
    insert into {temporaryTableName} 
select IDN, KSE, CODE, DTA from M_IDED
where IDN = '{item.IDN}' and KSE = '{item.KSE}' and CODE = '{item.CODE}' and DTA = '{item.DTA.GetDbValue(StringDateMode.yyyyMMddHHmmss)}'");
                qb.Execute();

                qb.Append($@"update M_IDED x set 
                 x.UPD = @DTNOW, 
                 x.DTU = (CASE WHEN VAL <> @VAL or DTU > @DTU THEN DTU ELSE @DTU end ),
                 x.DTE = (CASE WHEN VAL <> @VAL or DTU > @DTU THEN DTE ELSE @DTE end )
                            where exists (select * from {temporaryTableName} y where x.IDN = y.IDN and x.KSE = y.KSE and x.CODE = y.CODE and x.DTA = y.DTA)");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("IDN", item.IDN);
                qb.AddParam("KSE", item.KSE);
                qb.AddParam("CODE", item.CODE);
                qb.AddParam("DTA", item.DTA.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                qb.AddParam("VAL", item.VAL);
                qb.AddParam("DTE", item.DTE.GetDbValue(StringDateMode.yyyyMMddHHmm));
                qb.AddParam("DTU", item.DTU.GetDbValue(StringDateMode.yyyyMMddHHmmss));
                qb.Execute();

                qb.Append($@"SELECT x.* FROM M_IDED x 
                INNER JOIN {temporaryTableName} y 
                ON x.IDN = y.IDN and x.KSE = y.KSE and x.CODE = y.CODE and x.DTA = y.DTA");
                var items = qb.ExecuteWithOutput<M_IDED>();
                return items;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                try
                {
                    qb.Append($"drop table {temporaryTableName}");
                    qb.Execute();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }
    }
}