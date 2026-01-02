using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE
{
    public static class M_PLGMSEDB
    {
        public static M_PLGMSE Load(M_PLGMSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_PLGMSE>();
                qb.AddFilterClause(key);

                M_PLGMSE item = qb.Load<M_PLGMSE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_PLGMSE> Search(TrnModelKeyArrayFilter<M_PLGKEY> keyMplg, TrnModelKeyArrayFilter<MSEKEY> keyMse, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_PLGMSE>();
                qb.AddFilterClause(keyMplg);
                qb.AddFilterClause(keyMse);

                qb.ApplyTopClause(maxItems);

                List<M_PLGMSE> items = qb.Search<M_PLGMSE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PLGMSE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_PLGMSE Create(M_PLGMSE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_PLGMSE (IDN, KSE, KPL) values (@IDN, @KSE, @KPL)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static int Delete(M_PLGMSEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_PLGMSE where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int Delete(M_PLGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_PLGMSE where 1=1").AddFilterClause(key);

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