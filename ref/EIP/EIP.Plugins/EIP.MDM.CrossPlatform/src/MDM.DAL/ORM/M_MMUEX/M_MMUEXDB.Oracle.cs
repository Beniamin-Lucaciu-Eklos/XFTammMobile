using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX
{
    public static partial class M_MMUEXDB
    {
        private static void BuildCreateMissingRowsFromMMUForOracle(
             ITrnQueryBuilder qb,
             int maxItems,
             string enabledServiceFilter)
        {
            var queryMaxItems = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;
            string queryInsert = $@"
                    insert into M_MMUEX (IDN, KMU, VCHECK, UPD)
                    select MMU.IDN, MMU.KMU, '{{}}' as VCHECK, 0 as UPD
                    from MMU
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
                    left join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP                   
                    left join M_MMUEX ex on MMU.IDN = ex.IDN and MMU.KMU = ex.KMU
                    where ex.IDN is null {enabledServiceFilter}{queryMaxItems};
                    ";

            qb.Append($@"
                    BEGIN

                    update M_LOCK set MRK = '{DateTime.Now.ToString("yyyyMMddHHmmssfff")}' WHERE CODE = '{M_LOCK.M_LOCKConstants.MMU_M_MMUEX_Synchronization}';

                    {queryInsert}
                    COMMIT;

                    DBMS_OUTPUT.PUT_LINE(SQL%ROWCOUNT);
                    end;
                ");
        }

        private static void BuildMarkNewItemsForOracle(int maxItems, 
            ITrnQueryBuilder qb, string enabledServiceFilter)
        {
            var queryMaxItems = maxItems > 0 ? $" and rownum<={maxItems}" : string.Empty;

            qb.Append($@" 
                    update M_MMUEX set PTAG = @PTAG
                    from M_MMUEX
                    inner join MMU on M_MMUEX.IDN = MMU.IDN and M_MMUEX.KMU = MMU.KMU
                    inner join UTE on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT
                    where M_MMUEX.PTAG is null and M_MMUEX.UPD < @UPD {enabledServiceFilter}{queryMaxItems}");
        }

        private static void BuildUpdateDataChangeForOracle(List<M_MMUEX> items,
           string updateDate, ITrnQueryBuilder qb)
        {
            Func<M_MMUEX, string> buildSelect = item =>
            {
                string querySelect = $"SELECT {item.IDN.GetParamValue()} as IDN," +
                $"{item.KMU.GetParamValue()} as KMU, " +
                $"{item.VCHECK.GetParamValue()} as VCHECK " +
                " from dual "
                ;
                return querySelect;
            };

            var mmuexItems = items.Select(i => buildSelect(i));
            string itemsSelects = mmuexItems.SafeJoin(" union all ");

            qb.Append($@"update M_MMUEX_TO_UPDATE set M_MMUEX_TO_UPDATE.VCHECK = M_MMUEX_ITEMS.VCHECK, M_MMUEX_TO_UPDATE.UPD = @UPD
                    from M_MMUEX as M_MMUEX_TO_UPDATE");

            qb.Append($" inner join ({itemsSelects}) as M_MMUEX_ITEMS");

            qb.Append(@" on M_MMUEX_TO_UPDATE.IDN = M_MMUEX_ITEMS.IDN and M_MMUEX_TO_UPDATE.KMU = M_MMUEX_ITEMS.KMU");

            qb.AddParam("UPD", long.Parse(updateDate));
        }
    }
}