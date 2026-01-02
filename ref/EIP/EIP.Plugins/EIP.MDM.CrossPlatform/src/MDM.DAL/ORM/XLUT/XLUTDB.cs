using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT
{
    public static class XLUTDB
    {
        public static List<XLUT> SearchForHesProtocolCode(TrnEnumArrayFilter<MdmServiceKind> services, TrnStringArrayFilter description, bool order, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select * from XLUT where lut = 'PRT'");


                qb.AddFilterContainsClause(services, "XLUT.LKS");
                qb.AddFilterClause(description, "XLUT.DL");

                if (order)
                    qb.Append(" order by DL");

                qb.ApplyTopClause(maxItems);

                List<XLUT> items = qb.Search<XLUT>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XLUT>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
