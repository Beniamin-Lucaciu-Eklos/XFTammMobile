using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE
{
    public static partial class M_MDMCOMTRACEDB
    {
        private static int BulkCreateForSql(List<M_MDMCOMTRACE> items, ITrnQueryBuilder qb)
        {
            qb.BulkInsert(items, b => b.TargetTable("M_MDMCOMTRACE"));

            var affectedItems = items.Count;
            return affectedItems;
        }
    }
}