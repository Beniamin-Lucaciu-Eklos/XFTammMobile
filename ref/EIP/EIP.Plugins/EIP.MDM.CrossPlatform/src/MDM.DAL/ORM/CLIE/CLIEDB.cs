using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CLIE
{
    public static class CLIEDB
    {
        public static CLIE Load(CLIEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<CLIE>();
                qb.AddFilterClause(key);

                CLIE item = qb.Load<CLIE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<CLIE> Search(TrnModelKeyArrayFilter<CLIEKEY> keyClie, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select CLIE.* 
                    from CLIE 
                    inner join SINFO on SINFO.IDN = CLIE.IDN
                    where 1=1");

                qb.AddFilterClause(keyClie, "CLIE");
                qb.AddFilterClause(keySinfo, "SINFO");

                qb.ApplyTopClause(maxItems);

                List<CLIE> items = qb.Search<CLIE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CLIE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}