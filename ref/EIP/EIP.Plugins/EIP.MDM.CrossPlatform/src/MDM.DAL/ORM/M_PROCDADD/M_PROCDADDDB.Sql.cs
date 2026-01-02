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
        private static List<M_PROCDADDEx> MarkForSql(string marker,
            TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus,
            MdmCommandStatus commandStatus,
            TrnStringArrayFilter commandCode,
            TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode,
           int maxItems,
           ITrnQueryBuilder qb)
        {
            string topClause = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@"update {topClause} M_PROCDADD set PTAG = '{marker}' output inserted.*,MSE.CODMSE, M_PROC.CODUTE, M_PROC.CODMSE as M_PROC_CODMSE, M_PROC.KSE as M_PROC_KSE,M_PROC.KS,M_PROC.ACTC,M_PROC.CFLOW    
            from M_PROCDADD inner join M_PROC on M_PROCDADD.IDN=M_PROC.IDN and M_PROCDADD.KPROC=M_PROC.KPROC 
            left join MSE on MSE.IDN = M_PROCDADD.IDN and MSE.KSE = M_PROCDADD.KSE 
            where M_PROCDADD.FST ='{commandStatus.GetDbValue()}' and M_PROCDADD.PTAG is null ");

            qb.AddFilterClause(workOrderStatus, "M_PROC.FST");
            qb.AddFilterClause(commandCode, "M_PROCDADD.DKEY");
            qb.AddFilterClause(executionMode, "M_PROC.EXMD");

            var items = qb.ExecuteWithOutput<M_PROCDADDEx>();
            return items;
        }

        private static void BuildMarkToSendForSql(string marker, MdmHesPluginKind plugin, TrnStringArrayFilter dkey, TrnEnumArrayFilter<MdmCommandStatus> procdStatus, bool loadOnlyNotNullLinkedCommand, TrnModelKeyArrayFilter<M_CAMKEY> camkey, TrnBooleanFilter hasKcam, int maxItems, ITrnQueryBuilder qb, string companyInternalId = null)
        {
            bool markByIdn = false;
            string idnFilter = string.Empty;
            if (!companyInternalId.IsNullOrEmpty())
            {
                markByIdn = true;
                idnFilter = " D.IDN = @IDN AND ";
            }

            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            string procdJoinCondition = loadOnlyNotNullLinkedCommand ? "inner join M_PROCD O on O.IDN = D.IDN and O.KPROC = D.KPROC and O.DKEY = D.DKEYL" : "left join M_PROCD O on O.IDN = D.IDN and O.KPROC = D.KPROC and O.DKEY = D.DKEYL";

            qb.Append($@" 
					BEGIN TRY
                        BEGIN TRANSACTION

                        update M_LOCK set MRK=@PTAG WHERE CODE = '{M_LOCKConstants.WorkOrderAdditionalCommandsForHesMark}';

                        update {queryMaxItems} D set D.PTAG = @PTAG
                        from M_PROCDADD D
                        inner join M_PROC P on P.IDN = D.IDN and P.KPROC = D.KPROC
                        {procdJoinCondition}  
                        left join M_PLGMSE M on M.IDN = D.IDN and M.KSE = D.KSE
                        left join M_PLG L on M.IDN = L.IDN and M.KPL = L.KPL 
                        left join M_PLG LDEF on LDEF.IDN = D.IDN and LDEF.FPY = 'X' 
                        where {idnFilter} D.FST = 'N' and D.PTAG is null 
                        and P.FST in ('N', 'P', 'I') and P.FSTP2 in ('N', 'P') 
                        and coalesce(L.TYP,LDEF.TYP) = @TYP ");

            if (markByIdn)
            {
                qb.AddParam("IDN", companyInternalId);
            }

            qb.AddParam("PTAG", marker);
            qb.AddParam("TYP", plugin.GetDbValue());
            qb.AddFilterClause(dkey, "D.DKEY");
            qb.AddFilterClause(camkey, "P");
            qb.AddFilterClause(procdStatus, "O.FST");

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

        private static void BuildBulkUpdateForProcessedItemsIfAllowedForSql(ITrnQueryBuilder qb,
            IEnumerable<M_PROCDADD_PROCESSED_INFO> validItems)
        {
            Func<M_PROCDADD_PROCESSED_INFO, string> buildSelect = mprocd =>
            {
                string querySelect = $"SELECT {mprocd.Key.IDN.GetParamValue()} as IDN," +
                $"{mprocd.Key.KPROC.GetParamValue()} as KPROC, " +
                $"{mprocd.Key.DKEY.GetParamValue()} as DKEY, " +
                $"{mprocd.Key.DTR.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTR, " +
                $"{mprocd.Fst.GetDbValue().GetParamValue()} as FST, " +
                $"{mprocd.Fstd.GetParamValue()} as FSTD, " +
                $"{mprocd.Dtex.GetParamValue(StringDateMode.yyyyMMddHHmmss)} as DTEX"
                ;
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            qb.Append(@"update M_PROCDADD_TO_UPDATE set M_PROCDADD_TO_UPDATE.FST = M_PROCDADD_ITEMS.FST,
            M_PROCDADD_TO_UPDATE.FSTD = M_PROCDADD_ITEMS.FSTD,
            M_PROCDADD_TO_UPDATE.DTEX = M_PROCDADD_ITEMS.DTEX
            from M_PROCDADD as M_PROCDADD_TO_UPDATE");

            qb.Append($" inner join ({itemsSelects}) as M_PROCDADD_ITEMS");

            qb.Append(@" on M_PROCDADD_TO_UPDATE.IDN = M_PROCDADD_ITEMS.IDN
            and M_PROCDADD_TO_UPDATE.KPROC = M_PROCDADD_ITEMS.KPROC
            and M_PROCDADD_TO_UPDATE.DKEY = M_PROCDADD_ITEMS.DKEY
            and M_PROCDADD_TO_UPDATE.DTR = M_PROCDADD_ITEMS.DTR 
            where M_PROCDADD_TO_UPDATE.FST ='R'");
        }

        private static void BuildBulkUpdateForUndeliverableItemsIfAllowedForSql(bool cleanMarker, ITrnQueryBuilder qb, List<M_PROCDADD_UNDELIVERABLE_INFO> validItems)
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
                    $"@DATRS{i} as DATRS";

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

        private static void BuildBulkUpdateForSentItemsIfAllowedForSql(bool cleanMarker,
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
                $"{mprocd.Hestktgrp.GetParamValue()} as HESTKTGRP"
                ;
                return querySelect;
            };

            var procdItems = validItems.Select(x => buildSelect(x));
            string itemsSelects = procdItems.SafeJoin(" union all ");

            string cleanPtagQuery = cleanMarker ? ", M_PROCDADD_TO_UPDATE.PTAG = NULL " : string.Empty;

            qb.Append($@"update M_PROCDADD_TO_UPDATE set M_PROCDADD_TO_UPDATE.FST = 'P',
            M_PROCDADD_TO_UPDATE.HESTKT = M_PROCDADD_ITEMS.HESTKT,
            M_PROCDADD_TO_UPDATE.DTRS = M_PROCDADD_ITEMS.DTRS,
            M_PROCDADD_TO_UPDATE.DATRS = M_PROCDADD_ITEMS.DATRS,
            M_PROCDADD_TO_UPDATE.HESTKTGRP = M_PROCDADD_ITEMS.HESTKTGRP
            {cleanPtagQuery} 
            from M_PROCDADD as M_PROCDADD_TO_UPDATE");

            qb.Append($" inner join ({itemsSelects}) as M_PROCDADD_ITEMS");

            qb.Append(@" on M_PROCDADD_TO_UPDATE.IDN = M_PROCDADD_ITEMS.IDN
            and M_PROCDADD_TO_UPDATE.KPROC = M_PROCDADD_ITEMS.KPROC
            and M_PROCDADD_TO_UPDATE.DKEY = M_PROCDADD_ITEMS.DKEY
            and M_PROCDADD_TO_UPDATE.DTR = M_PROCDADD_ITEMS.DTR 
            where M_PROCDADD_TO_UPDATE.FST in ('N','P')");
        }
    }
}