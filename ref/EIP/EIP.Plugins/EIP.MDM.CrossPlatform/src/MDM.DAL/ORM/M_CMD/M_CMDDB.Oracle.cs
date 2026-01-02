using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_LOCK;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD
{
    public static partial class M_CMDDB
    {
        private static void BuildBulkInsertForOracle(List<M_CMD> items, ITrnQueryBuilder qb)
        {
            qb.Append("insert all ");

            for (int i = 0; i < items.Count(); i++)
            {
                var item = items.ElementAt(i);

                Normalize(item, qb);

                string queryValue = $"({item.IDN.GetParamValue()}, {item.KCMD.GetParamValue()}, {item.DKEY.GetParamValue()}, {item.TSRC.GetDbValue().GetParamValue()}, {item.KSE.GetParamValue()}, {item.FST.GetDbValue().GetParamValue()}, @DAT{i}, {item.DTR.GetParamValue(StringDateMode.yyyyMMddHHmmss)}, {item.FPY.GetParamValue(MdmConstants.DefaulTrueDbValue, MdmConstants.DefaulFalseDbValue)})";

                qb.Append($" into M_CMD (IDN, KCMD, DKEY, TSRC, KSE, FST, DAT, DTR, FPY) \r\n                    values {queryValue}");
                qb.AddParam($"DAT{i}", item.DAT);

                if (i < items.Count() - 1)
                    qb.Append(Environment.NewLine);
            }

            qb.Append("select 1 from dual");
        }

        private static void BuildBulkUpdateForSentItemsIfAllowedForOracle(bool cleanMarker, ITrnQueryBuilder qb, IEnumerable<M_CMD_SENT_INFO_WITHOUT_RESPONSE> validItems)
        {
            Func<M_CMD_SENT_INFO_WITHOUT_RESPONSE, string> buildSelect = mcmd =>
            {
                string querySelect = $"SELECT {mcmd.Key.IDN.GetParamValue()} as IDN," +
                $"{mcmd.Key.KCMD.GetParamValue()} as KCMD, " +
                $"{mcmd.Key.DKEY.GetParamValue()} as DKEY, " +
                $"{mcmd.Key.TSRC.GetDbValue().GetParamValue()} as TSRC, " +
                $"{mcmd.Hestkt.GetParamValue()} as HESTKT," +
                $"{(mcmd.Dtrs ?? DateTime.Now).GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                $"{mcmd.Datrs.GetParamValue()} as DATRS," +
                $"{mcmd.Hestktgrp.GetParamValue()} as HESTKTGRP" +
                " from dual";
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            string updatePtagColumn = cleanMarker
                ? ", x.PTAG = NULL " : string.Empty;

            qb.Append("MERGE into M_CMD x");
            qb.Append($@" USING (
                          SELECT M_CMD_ITEMS.HESTKT,
                                 M_CMD_ITEMS.DTRS,
                                 M_CMD_ITEMS.DATRS,
                                 M_CMD_ITEMS.HESTKTGRP,
                                 M_CMD_ITEMS.IDN,
                                 M_CMD_ITEMS.KCMD,
                                 M_CMD_ITEMS.DKEY,
                                 M_CMD_ITEMS.TSRC
                    from M_CMD M_CMD_TO_UPDATE 
                    inner join ({itemsSelects}) M_CMD_ITEMS
                       on M_CMD_TO_UPDATE.IDN = M_CMD_ITEMS.IDN
                       and M_CMD_TO_UPDATE.KCMD = M_CMD_ITEMS.KCMD
                       and M_CMD_TO_UPDATE.DKEY = M_CMD_ITEMS.DKEY
                       and M_CMD_TO_UPDATE.TSRC = M_CMD_ITEMS.TSRC
                    where M_CMD_TO_UPDATE.FST IN ('N','P')");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN and x.KCMD = y.KCMD
                            and x.DKEY = y.DKEY and x.TSRC = y.TSRC)
                        when matched then
                        update set x.FST = 'P',
                                   x.HESTKT= y.HESTKT,
                                   x.DTRS = y.DTRS,
                                   x.DATRS = y.DATRS,
                                   x.HESTKTGRP = y.HESTKTGRP{updatePtagColumn}");
        }

        private static void BuildBulkUpdateForAcceptedItemsIfAllowedForOracle(ITrnQueryBuilder qb, IEnumerable<M_CMD_ACCEPTED_INFO> validItems)
        {
            qb.Append("MERGE into M_CMD x");
            qb.Append(@" USING (select 
                    M_CMD_ITEMS.HESTKT, 
                    M_CMD_ITEMS.DTAR,
                    M_CMD_ITEMS.DATAR
                    from M_CMD M_CMD_TO_UPDATE inner join (");

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                DateTime dtar = item.Dtar ?? DateTime.Now;

                string querySelect = $"SELECT {item.Hestkt.GetParamValue()} as HESTKT," +
                                       $"{dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                                       $"@DATAR{i} as DATAR" +
                                       " from dual ";

                qb.Append(querySelect);
                qb.AddParam($"DATAR{i}", item.Datar);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }
            qb.Append(@") M_CMD_ITEMS on M_CMD_TO_UPDATE.HESTKT = M_CMD_ITEMS.HESTKT
                where M_CMD_TO_UPDATE.FST in ('N','P')");
            qb.Append(" ) y");
            qb.AddLine($@"on (x.HESTKT = y.HESTKT)
                        when matched then
                        update set x.FST = 'P',
                                   x.DTAR = y.DTAR,
                                   x.DATAR = y.DATAR");
        }

        private static void BuildBulkUpdateForRejectedItemsIfAllowedForOracle(bool cleanMarker, ITrnQueryBuilder qb, IEnumerable<M_CMD_REJECTED_INFO> validItems)
        {
            string updatePtagColumn = cleanMarker
               ? ", x.PTAG = NULL " : string.Empty;

            qb.Append("MERGE into M_CMD x");
            qb.Append(@" USING (select 
                    M_CMD_ITEMS.HESTKT, 
                    M_CMD_ITEMS.DTAR,
                    M_CMD_ITEMS.DATAR,
                    M_CMD_ITEMS.FSTD
                    from M_CMD M_CMD_TO_UPDATE inner join (");

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                string fstd = item.Fstd;
                if (!fstd.IsNullOrWhiteSpace() && fstd.Length > 255)
                    fstd = fstd.Substring(0, 252) + "...";

                DateTime dtar = item.Dtar ?? DateTime.Now;

                string querySelect = $"SELECT {item.Hestkt.GetParamValue()} as HESTKT," +
                $"{dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                $"@FSTD{i} as FSTD, @DATAR{i} as DATAR" +
                " from dual ";

                qb.Append(querySelect);
                qb.AddParam($"FSTD{i}", fstd);
                qb.AddParam($"DATAR{i}", item.Datar);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }

            qb.Append(@") M_CMD_ITEMS on M_CMD_TO_UPDATE.HESTKT = M_CMD_ITEMS.HESTKT
                where M_CMD_TO_UPDATE.FST in ('N','P')");
            qb.Append(" ) y");
            qb.AddLine($@"on (x.HESTKT = y.HESTKT)
                        when matched then
                        update set x.FST = 'K',
                                   x.DTAR = y.DTAR,
                                   x.DATAR = y.DATAR,
                                   x.FSTD = y.FSTD{updatePtagColumn}");
        }

        private static void BuildBulkUpdateForProcessedItemsIfAllowedForOracle(ITrnQueryBuilder qb, IEnumerable<M_CMD_PROCESSED_INFO> validItems)
        {
            Func<M_CMD_PROCESSED_INFO, string> buildSelect = mcmd =>
            {
                string querySelect = $"SELECT {mcmd.Key.IDN.GetParamValue()} as IDN," +
                $"{mcmd.Key.KCMD.GetParamValue()} as KCMD, " +
                $"{mcmd.Key.DKEY.GetParamValue()} as DKEY, " +
                $"{mcmd.Key.TSRC.GetDbValue().GetParamValue()} as TSRC, " +
                $"{mcmd.Fst.GetDbValue().GetParamValue()} as FST, " +
                $"{NormalizeFSTDValue(mcmd.Fstd).GetParamValue()} as FSTD, " +
                $"{mcmd.Dtex.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTEX" +
                " from dual ";
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            qb.Append("MERGE into M_CMD x");
            qb.Append($@" USING (
                          SELECT M_CMD_ITEMS.FST,
                                 M_CMD_ITEMS.FSTD,
                                 M_CMD_ITEMS.DTEX,
                                 M_CMD_ITEMS.IDN,
                                 M_CMD_ITEMS.KCMD,
                                 M_CMD_ITEMS.DKEY,
                                 M_CMD_ITEMS.TSRC
                    from M_CMD M_CMD_TO_UPDATE 
                    inner join ({itemsSelects}) M_CMD_ITEMS
                       on M_CMD_TO_UPDATE.IDN = M_CMD_ITEMS.IDN
                       and M_CMD_TO_UPDATE.KCMD = M_CMD_ITEMS.KCMD
                       and M_CMD_TO_UPDATE.DKEY = M_CMD_ITEMS.DKEY
                       and M_CMD_TO_UPDATE.TSRC = M_CMD_ITEMS.TSRC
                    where M_CMD_TO_UPDATE.FST ='R'");

            qb.Append(" ) y");
            qb.AddLine($@"on (x.IDN = y.IDN and x.KCMD = y.KCMD
                            and x.DKEY = y.DKEY and x.TSRC = y.TSRC)
                        when matched then
                        update set x.FST = y.FST,
                                   x.FSTD= y.FSTD,
                                   x.DTEX = y.DTEX");
        }

        private static void BuildBulkUpdateForSentItemsIfAllowedForOracle(bool cleanMarker, ITrnQueryBuilder qb, List<M_CMD_SENT_INFO> validItems)
        {
            string cleanPtagQuery = cleanMarker ? ",M_CMD_TO_UPDATE.PTAG = NULL" : string.Empty;

            qb.Append(@"update M_CMD_TO_UPDATE set " +
                "M_CMD_TO_UPDATE.FST = M_CMD_ITEMS.FST," +
                "M_CMD_TO_UPDATE.HESTKT = COALESCE(M_CMD_ITEMS.HESTKT,M_CMD_TO_UPDATE.HESTKT)," +
                "M_CMD_TO_UPDATE.HESTKTGRP = COALESCE(M_CMD_ITEMS.HESTKTGRP,M_CMD_TO_UPDATE.HESTKTGRP)," +
                "M_CMD_TO_UPDATE.FSTD = M_CMD_ITEMS.FSTD," +
                "M_CMD_TO_UPDATE.DTRS = M_CMD_ITEMS.DTRS," +
                "M_CMD_TO_UPDATE.DATRS = M_CMD_ITEMS.DATRS," +
                "M_CMD_TO_UPDATE.DTAR = M_CMD_ITEMS.DTAR," +
                "M_CMD_TO_UPDATE.DATAR = M_CMD_ITEMS.DATAR," +
                "M_CMD_TO_UPDATE.DTOR = M_CMD_ITEMS.DTOR," +
                "M_CMD_TO_UPDATE.DATOR = M_CMD_ITEMS.DATOR" +
                cleanPtagQuery +
                " from M_CMD as M_CMD_TO_UPDATE" +
                $" inner join (");

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                string querySelect = $"SELECT " +
                    $"{item.Key.IDN.GetParamValue()} as IDN," +
                    $"{item.Key.KCMD.GetParamValue()} as KCMD," +
                    $"{item.Key.DKEY.GetParamValue()} as DKEY," +
                    $"{item.Key.TSRC.GetDbValue().GetParamValue()} as TSRC," +
                    $"{item.Fst.GetDbValue().GetParamValue()} as FST," +
                    $"{item.Hestkt.GetParamValue()} as HESTKT," +
                    $"{item.Hestktgrp.GetParamValue()} as HESTKTGRP," +
                    $"@FSTD{i} as FSTD," +
                    $"{item.Dtrs.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                    $"@DATRS{i} as DATRS, " +
                    $"{item.Dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                    $"@DATAR{i} as DATAR, " +
                    $"{item.Dtor.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTOR," +
                    $"@DATOR{i} as DATOR" +
                    " from dual ";

                qb.Append(querySelect);

                qb.AddParam($"FSTD{i}", NormalizeFSTDValue(item.Fstd));
                qb.AddParam($"DATRS{i}", item.Datrs);
                qb.AddParam($"DATAR{i}", item.Datar);
                qb.AddParam($"DATOR{i}", item.Dator);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }

            qb.Append(@") as M_CMD_ITEMS on M_CMD_TO_UPDATE.IDN = M_CMD_ITEMS.IDN 
                     and M_CMD_TO_UPDATE.KCMD = M_CMD_ITEMS.KCMD 
                     and M_CMD_TO_UPDATE.DKEY = M_CMD_ITEMS.DKEY 
                     and M_CMD_TO_UPDATE.TSRC = M_CMD_ITEMS.TSRC 
                     where M_CMD_TO_UPDATE.FST in ('N','P')");
        }

        private static void BuildBulkUpdateForUndeliveredItemsIfAllowedForOracle(bool cleanMarker, ITrnQueryBuilder qb, List<M_CMD_UNDELIVERED_INFO> validItems)
        {
            string cleanPtagQuery = cleanMarker ? ",M_CMD_TO_UPDATE.PTAG = NULL" : string.Empty;

            qb.Append(@"update M_CMD_TO_UPDATE set " +
                "M_CMD_TO_UPDATE.FSTD = M_CMD_ITEMS.FSTD," +
                "M_CMD_TO_UPDATE.DTRS = M_CMD_ITEMS.DTRS," +
                "M_CMD_TO_UPDATE.DATRS = M_CMD_ITEMS.DATRS," +
                "M_CMD_TO_UPDATE.DTAR = M_CMD_ITEMS.DTAR," +
                "M_CMD_TO_UPDATE.DATAR = M_CMD_ITEMS.DATAR" +
                cleanPtagQuery +
                " from M_CMD as M_CMD_TO_UPDATE" +
                $" inner join (");

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                string querySelect = $"SELECT " +
                    $"{item.Key.IDN.GetParamValue()} as IDN," +
                    $"{item.Key.KCMD.GetParamValue()} as KCMD," +
                    $"{item.Key.DKEY.GetParamValue()} as DKEY," +
                    $"{item.Key.TSRC.GetDbValue().GetParamValue()} as TSRC," +
                    $"@FSTD{i} as FSTD," +
                    $"{item.Dtrs.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTRS," +
                    $"@DATRS{i} as DATRS, " +
                    $"{item.Dtar.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTAR," +
                    $"@DATAR{i} as DATAR" +
                    " from dual ";

                qb.Append(querySelect);

                qb.AddParam($"FSTD{i}", NormalizeFSTDValue(item.Fstd));
                qb.AddParam($"DATRS{i}", item.Datrs);
                qb.AddParam($"DATAR{i}", item.Datar);

                if (i < validItems.Count() - 1)
                    qb.Append(" union all ");
            }

            qb.Append(@") as M_CMD_ITEMS on M_CMD_TO_UPDATE.IDN = M_CMD_ITEMS.IDN 
             and M_CMD_TO_UPDATE.KCMD = M_CMD_ITEMS.KCMD 
             and M_CMD_TO_UPDATE.DKEY = M_CMD_ITEMS.DKEY 
             and M_CMD_TO_UPDATE.TSRC = M_CMD_ITEMS.TSRC 
             where M_CMD_TO_UPDATE.FST in ('N')");
        }

        private static void BuildBulkUpdateForUndeliverableItemsIfAllowedForOracle(bool cleanMarker,
            ITrnQueryBuilder qb,
            List<M_CMD_UNDELIVERABLE_INFO> validItems)
        {
            string cleanPtagQuery = cleanMarker ? ",M_CMD_TO_UPDATE.PTAG = NULL" : string.Empty;

            qb.Append(@$"update M_CMD_TO_UPDATE set " +
                "M_CMD_TO_UPDATE.FST = 'K'," +
                "M_CMD_TO_UPDATE.FSTD = M_CMD_ITEMS.FSTD," +
                "M_CMD_TO_UPDATE.DTRS = M_CMD_ITEMS.DTRS," +
                "M_CMD_TO_UPDATE.DATRS = M_CMD_ITEMS.DATRS" +
                cleanPtagQuery +
                " from M_CMD as M_CMD_TO_UPDATE" +
                $" inner join (");

            for (int i = 0; i < validItems.Count(); i++)
            {
                var item = validItems.ElementAt(i);

                string querySelect = $"SELECT " +
                    $"{item.Key.IDN.GetParamValue()} as IDN," +
                    $"{item.Key.KCMD.GetParamValue()} as KCMD," +
                    $"{item.Key.DKEY.GetParamValue()} as DKEY," +
                    $"{item.Key.TSRC.GetDbValue().GetParamValue()} as TSRC," +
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

            qb.Append(@") as M_CMD_ITEMS on M_CMD_TO_UPDATE.IDN = M_CMD_ITEMS.IDN 
     and M_CMD_TO_UPDATE.KCMD = M_CMD_ITEMS.KCMD 
     and M_CMD_TO_UPDATE.DKEY = M_CMD_ITEMS.DKEY 
     and M_CMD_TO_UPDATE.TSRC = M_CMD_ITEMS.TSRC 
     where M_CMD_TO_UPDATE.FST in ('N')");
        }

        private static void BuildMarkForProcessingForOracle(string marker, ITrnQueryBuilder qb, int maxItems)
        {
            string queryMaxItems = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;
            qb.Append($@"update M_CMD set PTAG = '{marker}' output inserted.* 
                    where PTAG is null{queryMaxItems}");
        }

        private static void BuildMarkToSendForOracle(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, int maxItems, ITrnQueryBuilder qb, string companyInternalId = null)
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
                        CODE = '{M_LOCKConstants.StandAloneCommandsForHesMark}'");
            qb.AddParam("PTAG", marker);
            qb.Execute();

            qb.Append("MERGE into M_CMD x");
            qb.Append($@" USING (
                          SELECT D.IDN,
                                 D.KCMD,
                                 D.DKEY,
                                 D.TSRC
                    from M_CMD D
                    inner join M_SCMD on D.IDN = M_SCMD.IDN and D.KCMD = M_SCMD.KSCMD and D.TSRC = {MdmCommandSource.Standalone.GetDbValue().GetParamValue()}
                    left join M_PLGMSE M on M.IDN = D.IDN and M.KSE = D.KSE
                    left join M_PLG L on M.IDN = L.IDN and M.KPL = L.KPL 
                    left join M_PLG LDEF on LDEF.IDN = D.IDN and LDEF.FPY = 'X' 
                    where {idnFilter} M_SCMD.FST = @M_SCMDFST and D.FST = @M_CMDFST and D.PTAG is null  
                    and coalesce(L.TYP,LDEF.TYP) = @TYP");

            if (markByIdn)
            {
                qb.AddParam("IDN", companyInternalId);
            }

            qb.AddParam("PTAG", marker);
            qb.AddParam("M_SCMDFST", MdmStandAloneCommandStatus.Created.GetDbValue());
            qb.AddParam("M_CMDFST", MdmCommandStatus.New.GetDbValue());
            qb.AddParam("TYP", plugin.GetDbValue());
            qb.AddFilterClause(dkey, "D.DKEY");
           
            qb.Append($" {queryMaxItems}) y");
            qb.AddLine($@"on (x.IDN = y.IDN
                    and x.KCMD = y.KCMD
                    and x.DKEY = y.DKEY
                    and x.TSRC = y.TSRC)
                        when matched then
                        update set x.PTAG = @PTAG");
        }

        private static void BuildMarkWorkForceOrderCommandToSendForOracle(string marker, int maxItems, ITrnQueryBuilder qb)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@" 
                    BEGIN TRANSACTION

                    update M_LOCK set MRK=@PTAG WHERE CODE = '{M_LOCK.M_LOCKConstants.WorkForceOrderCommandsForHesMark}';

                    update {queryMaxItems} D set D.PTAG = @PTAG
                    from M_CMD D 
                    inner join 
                    (select {queryMaxItems} M_CMD.IDN as IDN,M_CMD.KCMD as KCMD,M_CMD.DKEY as DKEY,M_CMD.TSRC as TSRC from M_CMD
                    inner join M_WFO on M_WFO.IDN = M_CMD.IDN and M_CMD.KCMD = M_WFO.KWFO and M_CMD.TSRC = {MdmCommandSource.WorkForceOrder.GetDbValue().GetParamValue()}                    
                    where M_WFO.FST = @M_WFOFST and M_CMD.PTAG is null and M_CMD.FST = @M_CMDFST 
                    {M_WFODB.OrderByConditionForProcessing}) CMD_TO_PTAG 
                    on D.IDN = CMD_TO_PTAG.IDN and D.KCMD = CMD_TO_PTAG.KCMD and D.DKEY = CMD_TO_PTAG.DKEY and D.TSRC = CMD_TO_PTAG.TSRC");

            qb.AddParam("PTAG", marker);
            qb.AddParam("M_WFOFST", MdmWorkForceOrderStatus.HesCommandToBeSent.GetDbValue());
            qb.AddParam("M_CMDFST", MdmCommandStatus.New.GetDbValue());


            qb.Append($@";
                    COMMIT TRANSACTION");
        }
    }
}
