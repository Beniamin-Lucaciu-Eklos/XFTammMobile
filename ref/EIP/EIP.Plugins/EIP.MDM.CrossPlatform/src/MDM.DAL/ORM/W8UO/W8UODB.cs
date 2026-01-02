using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO
{
    public static class W8UODB
    {
        public static List<W8UO> Search(TrnModelKeyArrayFilter<SINFOKEY> idn, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<W8UO>();                
                qb.AddFilterClause(idn);

                qb.ApplyTopClause(maxItems);

                return qb.Search<W8UO>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<W8UO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<W8UOKEY> SearchByExternalOperator(string idn, string kfo, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                var settings = new TrnSearchSettingsV1();
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<W8UO>();
                qb.AddFilterClause(new TrnStringFilter(idn), "IDN");
                qb.AddFilterClause(new TrnStringFilter(kfo), "KFO");

                qb.ApplyTopClause(settings.MaxItems);

                List<W8UO> w8uos = qb.Search<W8UO>();
                var operativeUnitsIds = w8uos.Select(item => (new W8UOKEY() { IDN = item.IDN, KUO = item.KUO }));

                return operativeUnitsIds.ToList();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<W8UO>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
