using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH
{
    public static partial class M_UREATHDB
    {
        private static int BulkCreateForSql(List<M_UREATH> items, ITrnQueryBuilder qb)
        {
            qb.BulkInsert(items, b => b.TargetTable("M_UREATH"));

            var affectedItems = items.Count;
            return affectedItems;
        }
    }
}
