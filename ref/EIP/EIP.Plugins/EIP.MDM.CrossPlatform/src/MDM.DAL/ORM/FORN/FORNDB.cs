using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.FORN
{
    public static class FORNDB
    {
        public static List<FORN> Search(TrnModelKeyArrayFilter<SINFOKEY> idn, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select * from FORN where FFO in ('O','X') ");              
                qb.AddFilterClause(idn);

                qb.ApplyTopClause(maxItems);

                return qb.Search<FORN>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<FORN>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}