using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_LOCK;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD
{
    public static partial class M_PROCDDB
    {
        private static void BuildBulkCreateForOracle(List<M_PROCD> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert all ");
            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                Normalize(item);

                string queryValue = $"into M_PROCD (IDN, KPROC, DKEY, KSE, ADDKSE, FST, DAT, DTR, FPY, HESTKT) values('{item.IDN}', '{item.KPROC}', '{item.DKEY}', {item.KSE.GetParamValue()}, {item.ADDKSE.GetParamValue()}, '{item.FST.GetDbValue()}', @DAT{i}, {item.DTR.GetParamValue(StringDateMode.yyyyMMddHHmmss)}, {item.FPY.GetParamValue(MdmConstants.DefaulTrueDbValue, MdmConstants.DefaulFalseDbValue)}, {item.HESTKT.GetParamValue()})";

                qb.Append(queryValue);
                qb.AddParam($"DAT{i}", item.DAT);

                if (i < items.Count() - 1)
                    qb.Append(Environment.NewLine);
            }
            qb.Append("select 1 from dual");
        }

        private static List<M_PROCD> MarkForOracle(string marker,
           int maxItems,
           MdmCommandStatus commandStatus,
           ITrnQueryBuilder qb)
        {
            string topClause = maxItems > 0 ? $" and rownum<={maxItems} " : string.Empty;
            string temporaryTableName = $"{nameof(M_PROCD)}_Update";

            try
            {
                qb.Append($"CREATE TABLE {temporaryTableName} (IDN CHAR(4), KPROC CHAR(6), DKEY VARCHAR2(30))");
                qb.Execute();

                qb.Append($@"
    insert into {temporaryTableName} 
select IDN, KPROC, DKEY from M_PROCD
where M_PROCD.FST ='{commandStatus.GetDbValue()}' and PTAG is null {topClause}");
                qb.Execute();

                qb.Append($@"update M_PROCD x set x.PTAG = '{marker}'
                    where exists (select * from {temporaryTableName} y where x.IDN = y.IDN and x.KPROC = y.KPROC and x.DKEY = y.DKEY)");
                qb.Execute();

                qb.Append($@"SELECT x.* FROM M_PROCD x 
                INNER JOIN {temporaryTableName} y 
                ON x.IDN = y.IDN and x.KPROC = y.KPROC and x.DKEY = y.DKEY");
                var items = qb.ExecuteWithOutput<M_PROCD>();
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

        private static void BuildBulkUpdateForSentItemsIfAllowedForOracle(bool cleanMarker,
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
                $"{mprocd.Hestktgrp.GetParamValue()} as HESTKTGRP" +
                " from dual ";
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            string updatePtagColumn = cleanMarker
               ? ", x.PTAG = NULL " : string.Empty;

            qb.Append("MERGE into M_PROCD x");
            qb.Append($@" USING (
                          SELECT M_PROCD_ITEMS.HESTKT,
                                 M_PROCD_ITEMS.DTRS,
                                 M_PROCD_ITEMS.DATRS,
                                 M_PROCD_ITEMS.HESTKTGRP,
                                 M_PROCD_ITEMS.IDN,
                                 M_PROCD_ITEMS.KPROC,
                                 M_PROCD_ITEMS.DKEY
                    from M_PROCD M_PROCD_TO_UPDATE
                    inner join ({itemsSelects}) M_PROCD_ITEMS
                       on M_PROCD_TO_UPDATE.IDN = M_PROCD_ITEMS.IDN
                          and M_PROCD_TO_UPDATE.KPROC = M_PROCD_ITEMS.KPROC
                          and M_PROCD_TO_UPDATE.DKEY = M_PROCD_ITEMS.DKEY
                    where M_PROCD_TO_UPDATE.FST in ('N','P')");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN
                    and x.KPROC = y.KPROC
                    and x.DKEY = y.DKEY)
                        when matched then
                        update set x.FST = 'P',
                                   x.HESTKT= y.HESTKT,
                                   x.DTRS = y.DTRS,
                                   x.DATRS = y.DATRS,
                                   x.HESTKTGRP = y.HESTKTGRP{updatePtagColumn}");
        }

        private static void BuildBulkUpdateForProcessedItemsIfAllowedForOracle(ITrnQueryBuilder qb,
           IEnumerable<M_PROCD_PROCESSED_INFO> validItems)
        {
            Func<M_PROCD_PROCESSED_INFO, string> buildSelect = mprocd =>
            {
                string querySelect = $"SELECT {mprocd.Key.IDN.GetParamValue()} as IDN," +
                $"{mprocd.Key.KPROC.GetParamValue()} as KPROC, " +
                $"{mprocd.Key.DKEY.GetParamValue()} as DKEY, " +
                $"{mprocd.Fst.GetDbValue().GetParamValue()} as FST, " +
                $"{mprocd.Fstd.GetParamValue()} as FSTD, " +
                $"{mprocd.Dtex.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTEX" + " from dual";
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            qb.Append("MERGE into M_PROCD x");
            qb.Append($@" USING (
                          SELECT M_PROCD_ITEMS.FST,
                                 M_PROCD_ITEMS.FSTD,
                                 M_PROCD_ITEMS.DTEX,
                                 M_PROCD_TO_UPDATE.IDN,
                                 M_PROCD_TO_UPDATE.KPROC,
                                 M_PROCD_TO_UPDATE.DKEY
                    from M_PROCD M_PROCD_TO_UPDATE
                    inner join ({itemsSelects}) M_PROCD_ITEMS
                       on M_PROCD_TO_UPDATE.IDN = M_PROCD_ITEMS.IDN
                       and M_PROCD_TO_UPDATE.KPROC = M_PROCD_ITEMS.KPROC
                       and M_PROCD_TO_UPDATE.DKEY = M_PROCD_ITEMS.DKEY
                    where M_PROCD_TO_UPDATE.FST ='R'");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN
                    and x.KPROC = y.KPROC
                    and x.DKEY = y.DKEY)
                        when matched then
                        update set x.FST = y.FST,
                                   x.FSTD = y.FSTD,
                                   x.DTEX = y.DTEX");
        }

        private static void BuildBulkUpdateForRejectedItemsIfAllowedForOracle(
            bool cleanMarker,
            ITrnQueryBuilder qb,
            IEnumerable<M_PROCD_REJECTED_INFO> validItems)
        {
            Func<M_PROCD_REJECTED_INFO, int, string> buildSelect = (mprocd, i) =>
            {
                string fstd = mprocd.Fstd;
                if (!fstd.IsNullOrWhiteSpace() && fstd.Length > 255)
                    fstd = fstd.Substring(0, 252) + "...";

                DateTime dtar = mprocd.Dtar ?? DateTime.Now;

                string querySelect = $"SELECT {mprocd.Hestkt.GetParamValue()} as HESTKT," +
                $"{dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                $"@FSTD{i} as FSTD, @DATAR{i} as DATAR" +
                " from dual";

                qb.AddParam($"FSTD{i}", fstd);
                qb.AddParam($"DATAR{i}", mprocd.Datar);

                return querySelect;
            };

            var procdItems = validItems.Select((x, i) => buildSelect(x, i));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            string cleanPtagQuery = cleanMarker ? ", x.PTAG = NULL" : string.Empty;

            qb.Append("MERGE into M_PROCD x");
            qb.Append($@" USING (
                          SELECT M_PROCD_ITEMS.DTAR,
                                 M_PROCD_ITEMS.DATAR,
                                 M_PROCD_ITEMS.FSTD,
                                 M_PROCD_TO_UPDATE.IDN,
                                 M_PROCD_TO_UPDATE.KPROC,
                                 M_PROCD_TO_UPDATE.DKEY
                    from M_PROCD M_PROCD_TO_UPDATE
                    inner join ({itemsSelects}) M_PROCD_ITEMS
                       on M_PROCD_TO_UPDATE.HESTKT = M_PROCD_ITEMS.HESTKT
                    where M_PROCD_TO_UPDATE.FST in ('N','P')");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN
                    and x.KPROC = y.KPROC
                    and x.DKEY = y.DKEY)
                        when matched then
                        update set x.FST = 'K',
                                   x.DTAR= y.DTAR,
                                   x.DATAR = y.DATAR,
                                   x.FSTD = y.FSTD{cleanPtagQuery}");
        }

        private static void BuildBulkUpdateForUndeliverableItemsIfAllowedForOracle(bool cleanMarker, ITrnQueryBuilder qb, List<M_PROCD_UNDELIVERABLE_INFO> validItems)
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
                    $"@DATRS{i} as DATRS" +
                    " from dual ";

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

        private static void BuildBulkUpdateForAcceptedItemsIfAllowedForOracle(ITrnQueryBuilder qb, IEnumerable<M_PROCD_ACCEPTED_INFO> validItems)
        {
            Func<M_PROCD_ACCEPTED_INFO, int, string> buildSelect = (mprocd, i) =>
            {
                DateTime dtar = mprocd.Dtar ?? DateTime.Now;
                string querySelect = $"SELECT {mprocd.Hestkt.GetParamValue()} as HESTKT," +
                        $"{dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                        $"@DATAR{i} as DATAR" +
                        " from dual";

                qb.AddParam($"DATAR{i}", mprocd.Datar);
                return querySelect;
            };

            var procdItems = validItems.Select((x, i) => buildSelect(x, i));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            qb.Append("MERGE into M_PROCD x");
            qb.Append($@" USING (
                          SELECT M_PROCD_ITEMS.DTAR,
                                 M_PROCD_ITEMS.DATAR,
                                 M_PROCD_TO_UPDATE.IDN,
                                 M_PROCD_TO_UPDATE.KPROC,
                                 M_PROCD_TO_UPDATE.DKEY
                    from M_PROCD M_PROCD_TO_UPDATE
                    inner join ({itemsSelects}) M_PROCD_ITEMS
                       on M_PROCD_TO_UPDATE.HESTKT = M_PROCD_ITEMS.HESTKT
                    where M_PROCD_TO_UPDATE.FST in ('N','P')");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN
                    and x.KPROC = y.KPROC
                    and x.DKEY = y.DKEY)
                        when matched then
                        update set x.FST = 'P',
                                   x.DTAR= y.DTAR,
                                   x.DATAR = y.DATAR");
        }

        private static void BuildMarkToSendForOracle(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmInternalWorkOrderCode> actc, TrnModelKeyArrayFilter<M_CAMKEY> camkey, TrnBooleanFilter hasKcam, int maxItems, ITrnQueryBuilder qb, string companyInternalId = null)
        {
            bool markByIdn = false;
            string idnFilter = string.Empty;
            if (!companyInternalId.IsNullOrEmpty())
            {
                markByIdn = true;
                idnFilter = " D.IDN = @IDN AND ";
            }

            string queryMaxItems = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;
            qb.Append($@"update M_LOCK set MRK=@PTAG WHERE 
                        CODE = '{M_LOCKConstants.WorkOrderCommandsForHesMark}'");
            qb.AddParam("PTAG", marker);
            qb.Execute();

            qb.Append("MERGE into M_PROCD x");
            qb.Append($@" USING (
                          SELECT D.IDN,
                                 D.KPROC,
                                 D.DKEY
                    from M_PROCD D
                    inner join M_PROC P on P.IDN = D.IDN and P.KPROC = D.KPROC
                    left join M_PLGMSE M on M.IDN = D.IDN and M.KSE = D.KSE
                    left join M_PLG L on M.IDN = L.IDN and M.KPL = L.KPL 
                    left join M_PLG LDEF on LDEF.IDN = D.IDN and LDEF.FPY = 'X' 
                    where {idnFilter} D.FST = 'N' and D.PTAG is null 
                    and P.FST in ('N', 'P') and P.FSTP2 in ('N', 'P') 
                    and coalesce(L.TYP,LDEF.TYP) = @TYP");

            if (markByIdn)
            {
                qb.AddParam("IDN", companyInternalId);
            }

            qb.AddFilterClause(dkey, "D.DKEY");
            qb.AddFilterClause(camkey, "P");
            qb.AddFilterClause(actc, "P.ACTC");
            qb.AddParam("PTAG", marker);

            if (hasKcam.IsApplicable())
            {
                string subquery = $" and P.KCAM is " + (hasKcam.Value.Value ? "not null" : "null");

                qb.Append(subquery);
            }
            qb.Append($" {queryMaxItems}) y");
            qb.AddLine($@"on (x.IDN = y.IDN
                    and x.KPROC = y.KPROC
                    and x.DKEY = y.DKEY)
                        when matched then
                        update set x.PTAG = @PTAG");

            qb.AddParam("TYP", plugin.GetDbValue());
        }
    }
}