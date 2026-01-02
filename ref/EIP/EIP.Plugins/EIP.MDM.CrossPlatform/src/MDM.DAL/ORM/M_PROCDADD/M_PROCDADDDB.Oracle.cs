using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_LOCK;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD
{
    public static partial class M_PROCDADDDB
    {
        private static void BuildMarkToSendForOracle(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmCommandStatus> procdStatus, bool loadOnlyNotNullLinkedCommand, TrnModelKeyArrayFilter<M_CAMKEY> camkey, TrnBooleanFilter hasKcam, int maxItems, ITrnQueryBuilder qb, string companyInternalId = null)
        {
            bool markByIdn = false;
            string idnFilter = string.Empty;
            if (!companyInternalId.IsNullOrEmpty())
            {
                markByIdn = true;
                idnFilter = " D.IDN = @IDN AND ";
            }

            string procdJoinCondition = loadOnlyNotNullLinkedCommand ? "inner join M_PROCD O on O.IDN = D.IDN and O.KPROC = D.KPROC and O.DKEY = D.DKEYL" : "left join M_PROCD O on O.IDN = D.IDN and O.KPROC = D.KPROC and O.DKEY = D.DKEYL";

            string queryMaxItems = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;
            qb.Append($@"update M_LOCK set MRK=@PTAG WHERE 
                        CODE = '{M_LOCKConstants.WorkOrderAdditionalCommandsForHesMark}'");
            qb.AddParam("PTAG", marker);
            qb.Execute();

            qb.Append("MERGE into M_PROCDADD x");
            qb.Append($@" USING (
                          SELECT D.IDN,
                                 D.KPROC,
                                 D.DKEY,
                                 D.DTR 
                    from M_PROCDADD D
                    inner join M_PROC P on P.IDN = D.IDN and P.KPROC = D.KPROC 
                    {procdJoinCondition} 
                    left join M_PLGMSE M on M.IDN = D.IDN and M.KSE = D.KSE
                    left join M_PLG L on M.IDN = L.IDN and M.KPL = L.KPL 
                    left join M_PLG LDEF on LDEF.IDN = D.IDN and LDEF.FPY = 'X' 
                    where {idnFilter} D.FST = 'N' and D.PTAG is null 
                    and P.FST in ('N', 'P', 'I') and P.FSTP2 in ('N', 'P') 
                    and coalesce(L.TYP,LDEF.TYP) = @TYP");

            if (markByIdn)
            {
                qb.AddParam("IDN", companyInternalId);
            }

            qb.AddFilterClause(dkey, "D.DKEY");
            qb.AddFilterClause(camkey, "P");
            qb.AddParam("PTAG", marker);
            qb.AddFilterClause(procdStatus, "O.FST");

            if (hasKcam.IsApplicable())
            {
                string subquery = $" and P.KCAM is " + (hasKcam.Value.Value ? "not null" : "null");

                qb.Append(subquery);
            }
            qb.Append($" {queryMaxItems}) y");
            qb.AddLine($@"on (x.IDN = y.IDN
                    and x.KPROC = y.KPROC
                    and x.DKEY = y.DKEY 
                    and x.DTR = y.DTR)
                        when matched then
                        update set x.PTAG = @PTAG");

            qb.AddParam("TYP", plugin.GetDbValue());
        }

        private static void BuildBulkUpdateForUndeliverableItemsIfAllowedForOracle(bool cleanMarker, ITrnQueryBuilder qb, List<M_PROCDADD_UNDELIVERABLE_INFO> validItems)
        {
            string cleanPtagQuery = cleanMarker ? ",M_PROCDADD_TO_UPDATE.PTAG = NULL" : string.Empty;

            qb.Append(@"update M_PROCDADD_TO_UPDATE set " +
                "M_PROCDADD_TO_UPDATE.FST = 'K'," +
                "M_PROCDADD_TO_UPDATE.FSTD = M_PROCDADD_ITEMS.FSTD," +
                "M_PROCDADD_TO_UPDATE.DTRS = M_PROCDADD_ITEMS.DTRS," +
                "M_PROCDADD_TO_UPDATE.DATRS = M_PROCDADD_ITEMS.DATRS" +
                cleanPtagQuery +
                " from M_PROCDADD as M_PROCDADD_TO_UPDATE" +
                $" inner join (");

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                string querySelect = $"SELECT " +
                    $"{item.Key.IDN.GetParamValue()} as IDN," +
                    $"{item.Key.KPROC.GetParamValue()} as KPROC," +
                    $"{item.Key.DKEY.GetParamValue()} as DKEY," +
                    $"{item.Key.DTR.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTR," +
                    $"@FSTD{i} as FSTD," +
                    $"{item.Dtrs.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                    $"@DATRS{i} as DATRS" +
                    " from dual ";

                qb.Append(querySelect);

                qb.AddParam($"FSTD{i}", NormalizeFSTDValue(item.Fstd));
                qb.AddParam($"DATRS{i}", item.Datrs);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }

            qb.Append(@") as M_PROCDADD_ITEMS on M_PROCDADD_TO_UPDATE.IDN = M_PROCDADD_ITEMS.IDN
                 and M_PROCDADD_TO_UPDATE.KPROC = M_PROCDADD_ITEMS.KPROC
                 and M_PROCDADD_TO_UPDATE.DKEY = M_PROCDADD_ITEMS.DKEY
                 and M_PROCDADD_TO_UPDATE.DTR = M_PROCDADD_ITEMS.DTR
                 where M_PROCDADD_TO_UPDATE.FST in ('N')");
        }

        private static void BuildBulkUpdateForSentItemsIfAllowedForOracle(bool cleanMarker,
               ITrnQueryBuilder qb,
               IEnumerable<M_PROCDADD_SENT_INFO_WITHOUT_RESPONSE> validItems)
        {
            Func<M_PROCDADD_SENT_INFO_WITHOUT_RESPONSE, string> buildSelect = mprocd =>
            {
                string querySelect = $"SELECT {mprocd.Key.IDN.GetParamValue()} as IDN," +
                $"{mprocd.Key.KPROC.GetParamValue()} as KPROC, " +
                $"{mprocd.Key.DKEY.GetParamValue()} as DKEY, " +
                $"{mprocd.Key.DTR.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTR, " +
                $"{mprocd.Hestkt.GetParamValue()} as HESTKT," +
                $"{(mprocd.Dtrs ?? DateTime.Now).GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                $"{mprocd.Datrs.GetParamValue()} as DATRS," +
                $"{mprocd.Hestktgrp.GetParamValue()} as HESTKTGRP" +
                " from dual ";
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            string updatePtagColumn = cleanMarker
               ? ", x.PTAG = NULL " : string.Empty;

            qb.Append("MERGE into M_PROCDADD x");
            qb.Append($@" USING (
                  SELECT M_PROCDADD_ITEMS.HESTKT,
                         M_PROCDADD_ITEMS.DTRS,
                         M_PROCDADD_ITEMS.DATRS,
                         M_PROCDADD_ITEMS.HESTKTGRP,
                         M_PROCDADD_ITEMS.IDN,
                         M_PROCDADD_ITEMS.KPROC,
                         M_PROCDADD_ITEMS.DKEY,
                         M_PROCDADD_ITEMS.DTR 
            from M_PROCD M_PROCDADD_TO_UPDATE
            inner join ({itemsSelects}) M_PROCDADD_ITEMS
               on M_PROCDADD_TO_UPDATE.IDN = M_PROCDADD_ITEMS.IDN
                  and M_PROCDADD_TO_UPDATE.KPROC = M_PROCDADD_ITEMS.KPROC
                  and M_PROCDADD_TO_UPDATE.DKEY = M_PROCDADD_ITEMS.DKEY
                  and M_PROCDADD_TO_UPDATE.DTR = M_PROCDADD_ITEMS.DTR  
            where M_PROCDADD_TO_UPDATE.FST in ('N','P')");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN
            and x.KPROC = y.KPROC
            and x.DKEY = y.DKEY
            and x.DTR = y.DTR)
                when matched then
                update set x.FST = 'P',
                           x.HESTKT= y.HESTKT,
                           x.DTRS = y.DTRS,
                           x.DATRS = y.DATRS,
                           x.HESTKTGRP = y.HESTKTGRP{updatePtagColumn}");
        }
    }
}