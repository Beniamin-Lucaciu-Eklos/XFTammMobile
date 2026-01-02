using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.PPR
{
    public static class PPRDB
    {
        public static PPR Load(PPRKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<PPR>();
                qb.AddFilterClause(key);

                PPR item = qb.Load<PPR>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<PPR> Search(TrnModelKeyArrayFilter<PPRKEY> keyPPR, TrnStringArrayFilter idnItems, TrnStringArrayFilter code, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"select IDN,	KPP, CODRE from PPR where 1=1");

                qb.AddFilterClause(keyPPR, "PPR");
                qb.AddFilterClause(idnItems, "PPR.IDN");
                qb.AddFilterClause(code, "PPR.CODRE");

                qb.ApplyTopClause(maxItems);

                List<PPR> items = qb.Search<PPR>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<PPR>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}