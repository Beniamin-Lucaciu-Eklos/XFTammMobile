using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH
{
    public static partial class M_ULPOTHDB
    {
        private static int BulkCreateForSql(List<M_ULPOTH> items, ITrnQueryBuilder qb)
        {
            qb.BulkInsert(items, b => b.TargetTable("M_ULPOTH"));

            var affectedItems = items.Count;
            return affectedItems;
        }
    }
}
