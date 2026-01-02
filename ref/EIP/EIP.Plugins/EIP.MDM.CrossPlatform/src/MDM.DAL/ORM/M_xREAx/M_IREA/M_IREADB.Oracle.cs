using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static partial class M_IREADB
    {
        private static void BuildBulkCreateForOracle(IEnumerable<M_IREA_INSERT> validItems, ITrnQueryBuilder qb)
        {
            Func<M_IREA_INSERT, string> buildSelect = m_irea =>
            {
                var querySelect = $"SELECT {m_irea.Key.IDN.GetParamValue()} as IDN," +
                $"{m_irea.Key.KSE.GetParamValue()} as KSE, " +
                $"{m_irea.Key.DTCL.GetParamValue(StringDateMode.yyyyMMddHHmm)} as DTCL, " +
                $"{m_irea.Key.TYPL.GetDbValue().GetParamValue()} as TYPL, " +
                $"{m_irea.Key.TLE.GetDbValue().GetParamValue()} as TLE, " +
                $"{m_irea.Dte.GetParamValue(StringDateMode.yyyyMMddHHmm)} as DTE, " +
                $"{m_irea.Fval.GetDbValue().GetParamValue()} as FVAL, " +
                $"{m_irea.Fvald.GetParamValue()} as FVALD, " +
                $"{m_irea.Rsrc.GetDbValue().GetParamValue()} as RSRC, " +
                $"{m_irea.Tsrc.GetDbValue().GetParamValue()} as TSRC, " +
                $"{m_irea.Vtot.GetParamValue()} as VTOT, " +
                $"{m_irea.Vr1.GetParamValue()} as VR1, " +
                $"{m_irea.Vr2.GetParamValue()} as VR2, " +
                $"{m_irea.Vr3.GetParamValue()} as VR3, " +
                $"{m_irea.Vr4.GetParamValue()} as VR4, " +
                $"{m_irea.Vr5.GetParamValue()} as VR5, " +
                $"{m_irea.Vr6.GetParamValue()} as VR6," +
                $"{DateTime.Now.GetParamValue(StringDateMode.yyyyMMddHHmm)}"
                +$" from dual {Environment.NewLine}";
                
                return querySelect;
            };

            var m_ireaItems = validItems.Select(x => buildSelect(x));
            var itemsSelects = m_ireaItems.SafeJoin($" union all ");

            qb.Append($@"insert into M_IREA (IDN,KSE,DTCL,TYPL,TLE,DTE,FVAL,FVALD,RSRC,TSRC,VTOT,VR1,VR2,VR3,VR4,VR5,VR6,DTIM) 
                            {itemsSelects}");
        }

        private static void BuildSearchForOracle(MdmServiceKind service, TrnModelKeyArrayFilter<M_IREAKEY> keyMirea,
            TrnModelKeyArrayFilter<SINFOKEY> keySinfo,
            TrnStringArrayFilter codute,
            TrnStringFilter dut,
            TrnStringArrayFilter codmse,
            TrnStringArrayFilter brand,
            TrnStringArrayFilter model,
            TrnStringArrayFilter hesProtocol,
            TrnEnumArrayFilter<MdmReadingMeasureType> typl,
            TrnDateTimeFilter dtcl,
            TrnEnumArrayFilter<MdmReadingType> tle,
            TrnEnumArrayFilter<MdmExternalDataSource> rsrc, TrnEnumArrayFilter<MdmReadingValidity> fval,
            TrnEnumArrayFilter<MdmReadingOrigin> tsrc,
            TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus,
            int maxItems, ITrnQueryBuilder qb)
        {
            qb.Append(
                    $@"select M_IREA.*, UTE.CODUTE, UTE.DUT, MSE.CODMSE, SINFO.DNE1, MSE.FMS as MSE_FMS,
                        {MSEHelper.GetSelectMseMmuMtmKmte_SIZE_CLASSForOracle()} 
                    from M_IREA   
                    inner join SINFO on SINFO.IDN = M_IREA.IDN                 
                    inner join MMU on MMU.IDN = M_IREA.IDN and MMU.KSE = M_IREA.KSE and substring(M_IREA.DTCL,1,8) between MMU.DMON and MMU.DMOF
                    inner join MSE on MSE.IDN = M_IREA.IDN and MSE.KSE = M_IREA.KSE
                    inner join UTE on UTE.IDN = M_IREA.IDN and UTE.KS = '{service.GetDbValue()}' and UTE.KUT = MMU.KUT 
                    left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
		                    left join KMTE on KMTE.KTE = MTM.KTE");

            if (hesProtocol.IsApplicable())
                qb.Append(@"
                    left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");

            qb.AddLine("where 1=1");

            qb.AddFilterClause(GetReadingTypeList(service), "M_IREA.TYPL");

            qb.AddFilterClause(keyMirea, "M_IREA");
            qb.AddFilterClause(keySinfo, "SINFO");
            qb.AddFilterClause(codute, "UTE.CODUTE");
            qb.AddFilterClause(dut, "UTE.DUT");
            qb.AddFilterClause(codmse, "MSE.CODMSE");
            qb.AddFilterClause(brand, "MSE.MAM");
            qb.AddFilterClause(model, "MSE.MOM");
            qb.AddFilterClause(hesProtocol, "XLUT.DL");
            qb.AddFilterClause(typl, "M_IREA.TYPL");
            qb.AddFilterClause(tle, "M_IREA.TLE");
            qb.AddFilterClause(dtcl, StringDateMode.yyyyMMddHHmm, "M_IREA.DTCL");
            qb.AddFilterClause(fval, "M_IREA.FVAL");
            qb.AddFilterClause(rsrc, "M_IREA.RSRC");
            qb.AddFilterClause(tsrc, "M_IREA.TSRC");
            qb.AddFilterClause(deviceStatus, "MSE.FMS");

            if (meterSizeClass.IsApplicable())
            {
                qb.AddLine($@" and {MSEHelper.GetSelectMseMmuMtmKmte_SIZE_CLASSWithoutAliasForOracle()} in ('{string.Join("','", meterSizeClass.Value.Select(tt => tt.GetDbValue()))}')");
            }


            qb.AddLine("order by UTE.CODUTE, M_IREA.DTCL ");

            qb.ApplyTopClause(maxItems);
        }
    }
}
