using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGNPREF
{
    public static class LGNPREFDB
    {
        public static LGNPREF Load(LGNPREFKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<LGNPREF>();
                qb.AddFilterClause(key);

                LGNPREF item = qb.Load<LGNPREF>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        //TODO [CR] TrnStringFilter tpref is never used  
        public static List<LGNPREF> Search(string idh, string klgn, TrnModelKeyArrayFilter<LGNPREFKEY> keyLgnpref, TrnStringArrayFilter key, TrnStringFilter operatorCode, TrnStringFilter tpref, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select LGNPREF.*
                    from LGNPREF
                    inner join LGN on LGN.IDH = LGNPREF.IDH and LGN.KLGN = LGNPREF.KLGN
                    where 1=1");

                qb.AddFilterEqualClause(idh, "LGN.IDH");
                qb.AddFilterEqualClause(klgn, "LGN.KLGN");

                qb.AddFilterClause(keyLgnpref, "LGNPREF");

                qb.AddFilterClause(operatorCode, "LGN.KAUTH");
                qb.AddFilterClause(key, "LGNPREF.TPREF");

                qb.ApplyTopClause(maxItems);

                List<LGNPREF> items = qb.Search<LGNPREF>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<LGNPREF>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static bool Exists(LGNPREF item, ITrnUnitOfWork uow)
        {
            try
            {
                LGNPREF existingItem = Load(item, uow);
                return existingItem != null;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, item);
                throw;
            }
        }

        public static LGNPREF Create(LGNPREF item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("insert into LGNPREF (IDH, KLGN, TPREF, VPREF) values (@IDH, @KLGN, @TPREF, @VPREF)");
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

        public static LGNPREF Update(LGNPREFKEY currentKey, LGNPREF item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update LGNPREF set TPREF = @TPREF, VPREF = @VPREF where IDH = @currentIDH and KLGN = @currentKLGN and TPREF = @currentTPREF");
                qb.AddParam("currentIDH", currentKey.IDH);
                qb.AddParam("currentKLGN", currentKey.KLGN);
                qb.AddParam("currentTPREF", currentKey.TPREF);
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
        public static int Delete(LGNPREFKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from LGNPREF where 1=1").AddFilterClause(key);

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