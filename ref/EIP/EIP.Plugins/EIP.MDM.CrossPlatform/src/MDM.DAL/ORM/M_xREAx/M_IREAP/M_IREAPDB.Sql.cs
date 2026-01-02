using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static partial class M_IREAPDB
    {
        private static void BulkCreateForSql(List<M_IREAP_INSERT> mireaps, ITrnQueryBuilder qb)
        {
            qb.BulkInsert<M_IREAP_INSERT>(mireaps, b => b.TargetTable("M_IREAP"));
        }
    }
}