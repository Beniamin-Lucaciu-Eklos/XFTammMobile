using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGCTLP
{
    public static class LGCTLPDB
    {
        public static LGCTLP Load(LGCTLPKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGCTLP>().AddFilterClause(key);

                LGCTLP item = qb.Load<LGCTLP>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<LGCTLP> Search(string idh, string klgn, TrnStringArrayFilter idctl, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGCTLP>();

                qb.AddFilterEqualClause(idh, "LGCTLP.IDH");
                qb.AddFilterEqualClause(klgn, "LGCTLP.KLGN");
                qb.AddFilterClause(idctl, "LGCTLP.IDCTL");

                qb.ApplyTopClause(maxItems);

                List<LGCTLP> items = qb.Search<LGCTLP>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGCTLP>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static LGCTLP Create(LGCTLP item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("insert into LGCTLP (IDH, KLGN, IDCTL, IDEL, TYPP, VALP) values (@IDH, @KLGN, @IDCTL, @IDEL, @TYPP, @VALP)");
                qb.AddParams(item);

                qb.Execute();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);

                if (uow.Context.Data.IsUniqueConstraintViolatedException(ex))
                    return item;
                else
                    throw;
            }
        }

        public static LGCTLP Update(LGCTLPKEY currentKey, LGCTLP item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!currentKey.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, currentKey);

                qb = uow.CreateQueryBuilder();

                qb.Append("update LGCTLP  set VALP = @VALP, TYPP = @TYPP where 1=1");

                qb.AddParams(item).AddFilterClause(currentKey);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        public static int Delete(LGCTLPKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from LGCTLP where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }
    }
}