using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.KMTE
{
    public static class KMTEDB
    {
        public static KMTE Load(KMTEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<KMTE>();
                qb.AddFilterClause(key);

                KMTE item = qb.Load<KMTE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<KMTEEx> Search(TrnEnumArrayFilter<MdmServiceKind> services, TrnStringArrayFilter code, bool order, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@" 
                        select KMTE.*, MTM.KTM
                        from KMTE 
                        inner join MTM on MTM.KTE = KMTE.KTE
                        where 1=1 ");

                qb.AddFilterClause(services, "KMTE.KS");
                qb.AddFilterClause(code, "KMTE.CODMTE");

                if (order)
                    qb.Append(" order by KMTE.CODMTE");

                qb.ApplyTopClause(maxItems);

                List<KMTEEx> items = qb.Search<KMTEEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<KMTEEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}