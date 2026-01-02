using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGFRMW
{
    public class M_PLGFRMWDB
    {
        public static M_PLGFRMW Load(M_PLGFRMWKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_PLGFRMW>();
                qb.AddFilterClause(key);

                M_PLGFRMW item = qb.Load<M_PLGFRMW>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_PLGFRMW> Search(TrnModelKeyArrayFilter<M_PLGFRMWKEY> keyFrmw, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            List<M_PLGFRMW> items = new List<M_PLGFRMW>();

            try
            {
                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                qb.Append($@" select M_PLGFRMW.* from M_PLGFRMW where 1=1");

                qb.AddFilterClause(keyFrmw, "M_PLGFRMW");

                qb.ApplyTopClause(maxItems);
                items = qb.Search<M_PLGFRMW>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PLGFRMW>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_PLGFRMW Create(M_PLGFRMW item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_PLGFRMW (IDN, KPL, FLN, UHD) values (@IDN, @KPL, @FLN, @UHD)");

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

        public static M_PLGFRMW UpdateforHesAlignment(M_PLGFRMW item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_PLGFRMW set UHD = @UHD where IDN = @IDN and KPL = @KPL and FLN = @FLN");

                qb.AddParams(item);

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
    }
}
