using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO
{
    public static partial class M_WFODB
    {
        private static List<M_WFO> MarkForSql(string marker, TrnEnumArrayFilter<MdmWorkForceOrderStatus> status, 
            int maxItems, ITrnQueryBuilder qb)
        {
            List<M_WFO> items = new List<M_WFO>();

            string topClause = ORMHelper.BuildMaxItemsQuery(maxItems);

            qb.Append($@"update M_WFO_TO_PROCESS set PTAG = {marker.GetParamValue()} output inserted.* from (select {topClause} * from M_WFO where PTAG is null ");

            qb.AddFilterClause(status, "M_WFO.FST");

            if (!topClause.IsNullOrWhiteSpace())
                qb.Append($@" {OrderByConditionForProcessing}");

            qb.Append($@") AS M_WFO_TO_PROCESS");

            if (!topClause.IsNullOrWhiteSpace())
                items = qb.ExecuteWithOutput<M_WFO>();
            else
            {
                qb.Execute();
                qb.Append($@"select * from M_WFO where PTAG = {marker.GetParamValue()} {OrderByConditionForProcessing}");
                items = qb.Search<M_WFO>();
            }
            return items;
        }
    }
}
