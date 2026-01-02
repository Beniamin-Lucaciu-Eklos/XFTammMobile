using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_LOCK;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD
{
    public static partial class M_PROCDDB
    {
        private static void BuildBulkCreateForSql(List<M_PROCD> items, ITrnQueryBuilder qb)
        {
            qb.Append(@"insert into M_PROCD (IDN, KPROC, DKEY, KSE, ADDKSE, FST, DAT, DTR, FPY, HESTKT, FRMT) 
                    values ");

            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                Normalize(item);

                string queryValue = $"('{item.IDN}', '{item.KPROC}', '{item.DKEY}', {item.KSE.GetParamValue()}, {item.ADDKSE.GetParamValue()}, '{item.FST.GetDbValue()}', @DAT{i}, {item.DTR.GetParamValue(StringDateMode.yyyyMMddHHmmss)}, {item.FPY.GetParamValue(MdmConstants.DefaulTrueDbValue, MdmConstants.DefaulFalseDbValue)}, {item.HESTKT.GetParamValue()}, {item.FRMT.GetParamValue(MdmConstants.DefaulTrueDbValue, MdmConstants.DefaulFalseDbValue)})";

                qb.Append(queryValue);
                qb.AddParam($"DAT{i}", item.DAT);

                if (i < items.Count() - 1)
                    qb.Append(" , ");
            }
        }

        private static List<M_PROCD> MarkForSql(string marker,
           int maxItems,
           MdmCommandStatus commandStatus,
           ITrnQueryBuilder qb)
        {
            string topClause = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@"update {topClause} M_PROCD set PTAG = '{marker}' output inserted.* 
                    where M_PROCD.FST ='{commandStatus.GetDbValue()}' and PTAG is null ");

            var items = qb.ExecuteWithOutput<M_PROCD>();
            return items;
        }

        private static void BuildBulkUpdateForSentItemsIfAllowedForSql(bool cleanMarker, 
            ITrnQueryBuilder qb, 
            IEnumerable<M_PROCD_SENT_INFO_WITHOUT_RESPONSE> validItems)
        {
            Func<M_PROCD_SENT_INFO_WITHOUT_RESPONSE, string> buildSelect = mprocd =>
            {
                string querySelect = $"SELECT {mprocd.Key.IDN.GetParamValue()} as IDN," +
                $"{mprocd.Key.KPROC.GetParamValue()} as KPROC, " +
                $"{mprocd.Key.DKEY.GetParamValue()} as DKEY, " +
                $"{mprocd.Hestkt.GetParamValue()} as HESTKT," +
                $"{(mprocd.Dtrs ?? DateTime.Now).GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                $"{mprocd.Datrs.GetParamValue()} as DATRS," +
                $"{mprocd.Hestktgrp.GetParamValue()} as HESTKTGRP"
                ;
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            string cleanPtagQuery = cleanMarker ? ", M_PROCD_TO_UPDATE.PTAG = NULL " : string.Empty;

            qb.Append($@"update M_PROCD_TO_UPDATE set M_PROCD_TO_UPDATE.FST = 'P',
                    M_PROCD_TO_UPDATE.HESTKT = M_PROCD_ITEMS.HESTKT,
                    M_PROCD_TO_UPDATE.DTRS = M_PROCD_ITEMS.DTRS,
                    M_PROCD_TO_UPDATE.DATRS = M_PROCD_ITEMS.DATRS,
                    M_PROCD_TO_UPDATE.HESTKTGRP = M_PROCD_ITEMS.HESTKTGRP
                    {cleanPtagQuery} 
                    from M_PROCD as M_PROCD_TO_UPDATE");

            qb.Append($" inner join ({itemsSelects}) as M_PROCD_ITEMS");

            qb.Append(@" on M_PROCD_TO_UPDATE.IDN = M_PROCD_ITEMS.IDN
                    and M_PROCD_TO_UPDATE.KPROC = M_PROCD_ITEMS.KPROC
                    and M_PROCD_TO_UPDATE.DKEY = M_PROCD_ITEMS.DKEY
                    where M_PROCD_TO_UPDATE.FST in ('N','P')");
        }

        private static void BuildBulkUpdateForProcessedItemsIfAllowedForSql(ITrnQueryBuilder qb,
            IEnumerable<M_PROCD_PROCESSED_INFO> validItems)
        {
            Func<M_PROCD_PROCESSED_INFO, string> buildSelect = mprocd =>
            {
                string querySelect = $"SELECT {mprocd.Key.IDN.GetParamValue()} as IDN," +
                $"{mprocd.Key.KPROC.GetParamValue()} as KPROC, " +
                $"{mprocd.Key.DKEY.GetParamValue()} as DKEY, " +
                $"{mprocd.Fst.GetDbValue().GetParamValue()} as FST, " +
                $"{mprocd.Fstd.GetParamValue()} as FSTD, " +
                $"{mprocd.Dtex.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTEX"
                ;
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            qb.Append(@"update M_PROCD_TO_UPDATE set M_PROCD_TO_UPDATE.FST = M_PROCD_ITEMS.FST,
                    M_PROCD_TO_UPDATE.FSTD = M_PROCD_ITEMS.FSTD,
                    M_PROCD_TO_UPDATE.DTEX = M_PROCD_ITEMS.DTEX
                    from M_PROCD as M_PROCD_TO_UPDATE");

            qb.Append($" inner join ({itemsSelects}) as M_PROCD_ITEMS");

            qb.Append(@" on M_PROCD_TO_UPDATE.IDN = M_PROCD_ITEMS.IDN
                    and M_PROCD_TO_UPDATE.KPROC = M_PROCD_ITEMS.KPROC
                    and M_PROCD_TO_UPDATE.DKEY = M_PROCD_ITEMS.DKEY
                    where M_PROCD_TO_UPDATE.FST ='R'");
        }

        private static void BuildBulkUpdateForRejectedItemsIfAllowedForSql(
            bool cleanMarker, 
            ITrnQueryBuilder qb, 
            IEnumerable<M_PROCD_REJECTED_INFO> validItems)
        {
            string cleanPtagQuery = cleanMarker ? ", M_PROCD_TO_UPDATE.PTAG = NULL" : string.Empty;

            string queryHeader = "update M_PROCD_TO_UPDATE set M_PROCD_TO_UPDATE.FST = 'K', " +
                "M_PROCD_TO_UPDATE.DTAR = M_PROCD_ITEMS.DTAR," +
                "M_PROCD_TO_UPDATE.DATAR = M_PROCD_ITEMS.DATAR," +
                "M_PROCD_TO_UPDATE.FSTD = M_PROCD_ITEMS.FSTD" +
                cleanPtagQuery +
                " from M_PROCD as M_PROCD_TO_UPDATE" +
                $" inner join (";

            qb.Append(queryHeader);

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                string fstd = item.Fstd;
                if (!fstd.IsNullOrWhiteSpace() && fstd.Length > 255)
                    fstd = fstd.Substring(0, 252) + "...";

                DateTime dtar = item.Dtar ?? DateTime.Now;

                string querySelect = $"SELECT {item.Hestkt.GetParamValue()} as HESTKT," +
                $"{dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                $"@FSTD{i} as FSTD, @DATAR{i} as DATAR";

                qb.Append(querySelect);
                qb.AddParam($"FSTD{i}", fstd);
                qb.AddParam($"DATAR{i}", item.Datar);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }

            string queryFooter = ") as M_PROCD_ITEMS" +
                " on M_PROCD_TO_UPDATE.HESTKT = M_PROCD_ITEMS.HESTKT" +
                " where M_PROCD_TO_UPDATE.FST in ('N','P')";
            qb.Append(queryFooter);
        }

        private static void BuildBulkUpdateForUndeliverableItemsIfAllowedForSql(bool cleanMarker, ITrnQueryBuilder qb, List<M_PROCD_UNDELIVERABLE_INFO> validItems)
        {
            string cleanPtagQuery = cleanMarker ? ",M_PROCD_TO_UPDATE.PTAG = NULL" : string.Empty;

            qb.Append(@"update M_PROCD_TO_UPDATE set " +
                "M_PROCD_TO_UPDATE.FST = 'K'," +
                "M_PROCD_TO_UPDATE.FSTD = M_PROCD_ITEMS.FSTD," +
                "M_PROCD_TO_UPDATE.DTRS = M_PROCD_ITEMS.DTRS," +
                "M_PROCD_TO_UPDATE.DATRS = M_PROCD_ITEMS.DATRS" +
                cleanPtagQuery +
                " from M_PROCD as M_PROCD_TO_UPDATE" +
                $" inner join (");

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                string querySelect = $"SELECT " +
                    $"{item.Key.IDN.GetParamValue()} as IDN," +
                    $"{item.Key.KPROC.GetParamValue()} as KPROC," +
                    $"{item.Key.DKEY.GetParamValue()} as DKEY," +
                    $"@FSTD{i} as FSTD," +
                    $"{item.Dtrs.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                    $"@DATRS{i} as DATRS";

                qb.Append(querySelect);

                qb.AddParam($"FSTD{i}", NormalizeFSTDValue(item.Fstd));
                qb.AddParam($"DATRS{i}", item.Datrs);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }

            qb.Append(@") as M_PROCD_ITEMS on M_PROCD_TO_UPDATE.IDN = M_PROCD_ITEMS.IDN
             and M_PROCD_TO_UPDATE.KPROC = M_PROCD_ITEMS.KPROC
             and M_PROCD_TO_UPDATE.DKEY = M_PROCD_ITEMS.DKEY
             where M_PROCD_TO_UPDATE.FST in ('N')");
        }

        private static void BuildBulkUpdateForAcceptedItemsIfAllowedForSql(ITrnQueryBuilder qb, IEnumerable<M_PROCD_ACCEPTED_INFO> validItems)
        {
            string queryHeader = "update M_PROCD_TO_UPDATE set M_PROCD_TO_UPDATE.FST = 'P', " +
                "M_PROCD_TO_UPDATE.DTAR = M_PROCD_ITEMS.DTAR," +
                "M_PROCD_TO_UPDATE.DATAR = M_PROCD_ITEMS.DATAR " +
                " from M_PROCD as M_PROCD_TO_UPDATE" +
                $" inner join (";

            qb.Append(queryHeader);

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                DateTime dtar = item.Dtar ?? DateTime.Now;

                string querySelect = $"SELECT {item.Hestkt.GetParamValue()} as HESTKT," +
                                       $"{dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                                       $"@DATAR{i} as DATAR";

                qb.Append(querySelect);
                qb.AddParam($"DATAR{i}", item.Datar);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }

            string queryFooter = ") as M_PROCD_ITEMS" +
                                " on M_PROCD_TO_UPDATE.HESTKT = M_PROCD_ITEMS.HESTKT" +
                                " where M_PROCD_TO_UPDATE.FST in ('N','P')";

            qb.Append(queryFooter);
        }

        private static void BuildMarkToSendForSql(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmInternalWorkOrderCode> actc, TrnModelKeyArrayFilter<M_CAMKEY> camkey, TrnBooleanFilter hasKcam, int maxItems, ITrnQueryBuilder qb, string companyInternalId = null)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            bool markByIdn = false;
            string idnFilter = string.Empty;
            if (!companyInternalId.IsNullOrEmpty())
            {
                markByIdn = true;
                idnFilter = " D.IDN = @IDN AND ";
            }

            qb.Append($@" 
                    BEGIN TRY
                        BEGIN TRANSACTION

                        update M_LOCK set MRK=@PTAG WHERE CODE = '{M_LOCKConstants.WorkOrderCommandsForHesMark}';

                        update {queryMaxItems} D set D.PTAG = @PTAG
                        from M_PROCD D
                        inner join M_PROC P on P.IDN = D.IDN and P.KPROC = D.KPROC
                        left join M_PLGMSE M on M.IDN = D.IDN and M.KSE = D.KSE
                        left join M_PLG L on M.IDN = L.IDN and M.KPL = L.KPL 
                        left join M_PLG LDEF on LDEF.IDN = D.IDN and LDEF.FPY = 'X' 
                        where {idnFilter} D.FST = 'N' and D.PTAG is null 
                        and P.FST in ('N', 'P') and P.FSTP2 in ('N', 'P') 
                        and coalesce(L.TYP,LDEF.TYP) = @TYP ");

            if (markByIdn)
            {
                qb.AddParam("IDN", companyInternalId);
            }

            qb.AddParam("PTAG", marker);
            qb.AddParam("TYP", plugin.GetDbValue());
            qb.AddFilterClause(dkey, "D.DKEY");
            qb.AddFilterClause(camkey, "P");
            qb.AddFilterClause(actc, "P.ACTC");

            if (hasKcam.IsApplicable())
            {
                string subquery = $" and P.KCAM is " + (hasKcam.Value.Value ? "not null" : "null");

                qb.Append(subquery);
            }

            qb.Append($@"; 
                        COMMIT TRANSACTION
                    END TRY
                    BEGIN CATCH
                        ROLLBACK;
	                    THROW;
                    END CATCH;");
        }
    }
}