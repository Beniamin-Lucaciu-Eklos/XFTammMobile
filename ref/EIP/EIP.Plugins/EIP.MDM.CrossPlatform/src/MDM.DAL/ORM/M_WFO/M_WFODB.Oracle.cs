using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO
{
    public static partial class M_WFODB
    {
        private static List<M_WFO> MarkForOracle(string marker, TrnEnumArrayFilter<MdmWorkForceOrderStatus> status,
          int maxItems, ITrnQueryBuilder qb)
        {
            List<M_WFO> items = new List<M_WFO>();

            string temporaryTableName = $"{nameof(M_WFO)}_Update";

            try
            {
                qb.Append($"CREATE TABLE {temporaryTableName} (IDN CHAR(4), KWFO CHAR(6))");
                qb.Execute();

                qb.Append($@"
    insert into {temporaryTableName} 
select IDN, KWFO from M_WFO
where PTAG is null");
                qb.AddFilterClause(status, "M_WFO.FST");
                if (maxItems > 0)
                    qb.Append($@" and rownum<={maxItems} {OrderByConditionForProcessing}");
                qb.Execute();

                qb.Append($@"update M_WFO x set PTAG = {marker.GetParamValue()}
                            where exists (select * from {temporaryTableName} y where x.IDN = y.IDN and x.KWFO = y.KWFO)");
                qb.Execute();

                if (maxItems > 0)
                {
                    qb.Append($@"SELECT x.* FROM M_WFO x 
                INNER JOIN {temporaryTableName} y 
                ON x.IDN = y.IDN and x.KWFO = y.KWFO");
                    items = qb.ExecuteWithOutput<M_WFO>();
                }
                else
                {                   
                    qb.Append($@"select * from M_WFO where PTAG = {marker.GetParamValue()} {OrderByConditionForProcessing}");
                    items = qb.Search<M_WFO>();
                }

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
    }
}
