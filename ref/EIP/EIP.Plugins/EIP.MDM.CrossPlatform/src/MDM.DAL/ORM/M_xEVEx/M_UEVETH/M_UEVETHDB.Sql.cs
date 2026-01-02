using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH
{
    public static partial class M_UEVETHDB
    {
        private static int BulkCreateForSql(List<M_UEVETH> items, ITrnQueryBuilder qb)
        {
            qb.BulkInsert(items, b => b.TargetTable("M_UEVETH"));

            var affectedItems = items.Count;
            return affectedItems;
        }
    }
}
