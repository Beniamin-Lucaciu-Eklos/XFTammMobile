using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE
{
    public static class LGNOPEDB
    {
        public static LGNOPE Load(LGNOPEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGNOPE>();
                qb.AddFilterClause(key);

                LGNOPE item = qb.Load<LGNOPE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<LGNOPE> Search(TrnStringFilter idh, TrnStringFilter klgn, TrnStringFilter idn, TrnStringFilter kop, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("select LGNOPE.* from LGNOPE where 1=1");
                qb.AddFilterClause(idh, "IDH");
                qb.AddFilterClause(klgn, "KLGN");
                qb.AddFilterClause(idn, "IDN");
                qb.AddFilterClause(kop, "KOP");

                qb.ApplyTopClause(maxItems);

                List<LGNOPE> items = qb.Search<LGNOPE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGNOPE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static LGNOPE Create(LGNOPE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into LGNOPE (IDH, KLGN, IDN, KOP) values (@IDH, @KLGN, @IDN, @KOP)");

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

        public static int Delete(LGNOPEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from LGNOPE where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int DeleteByUser(LGNKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from LGNOPE where LGNOPE.IDH = @IDH and LGNOPE.KLGN = @KLGN");
                qb.AddParam("IDH", key.IDH);
                qb.AddParam("KLGN", key.KLGN);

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