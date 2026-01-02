using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.W8UP
{
    public static class W8UPDB
    {
        public static List<W8UOKEY> SearchByOperator(string idn, string kop, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                var settings = new TrnSearchSettingsV1();
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<W8UP>();
                qb.AddFilterClause(new TrnStringFilter(idn), "IDN");
                qb.AddFilterClause(new TrnStringFilter(kop), "KOP");

                qb.ApplyTopClause(settings.MaxItems);

                List<W8UP> w8ups = qb.Search<W8UP>();
                var operativeUnitsIds = w8ups.Select(item => (new W8UOKEY() { IDN = item.IDN, KUO = item.KUO }));

                return operativeUnitsIds.ToList();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<W8UP>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
