using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG
{
    public static class M_SCFGDB
    {
        public static M_SCFG Load(M_SCFGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_SCFG>().AddFilterClause(key);

                M_SCFG item = qb.Load<M_SCFG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_SCFGEx> SearchForExtended(TrnStringArrayFilter idh, TrnStringArrayFilter param, TrnStringArrayFilter valparam, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select SINFO.DNE1, M_SCFG.*
                    from M_SCFG
                    inner join SINFOH on SINFOH.IDN = M_SCFG.IDN
                    inner join SINFO on SINFO.IDN = SINFOH.IDN
                    where 1=1 ");

                qb.AddFilterClause(param, "M_SCFG.PARAM");
                qb.AddFilterClause(valparam, "M_SCFG.VALPARAM", System.Data.DbType.String);
                qb.AddFilterClause(idh, "SINFOH.IDH");

                qb.ApplyTopClause(maxItems);

                List<M_SCFGEx> items = qb.Search<M_SCFGEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_SCFGEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static bool Exists(M_SCFGKEY key, ITrnUnitOfWork uow)
        {
            try
            {
                M_SCFG existingItem = Load(key, uow);
                return existingItem != null;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, key);
                throw;
            }
        }

        public static List<M_SCFG> Search( string idn, TrnStringArrayFilter param, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select M_SCFG.*
                    from M_SCFG
                    where 1=1 ");

                if (!string.IsNullOrWhiteSpace(idn))
                {
                    qb.Append(" and M_SCFG.IDN = @IDN ");
                    qb.AddParam("IDN", idn);
                }
               
                qb.AddFilterClause(param, "M_SCFG.PARAM");

                qb.ApplyTopClause(maxItems);

                List<M_SCFG> items = qb.Search<M_SCFG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_SCFG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_SCFG> Search(TrnStringArrayFilter idn, TrnStringArrayFilter param, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select M_SCFG.*
                    from M_SCFG
                    where 1=1 ");

                qb.AddFilterClause(idn, "M_SCFG.IDN");
                qb.AddFilterClause(param, "M_SCFG.PARAM");

                qb.ApplyTopClause(maxItems);

                List<M_SCFG> items = qb.Search<M_SCFG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_SCFG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_SCFG Create(M_SCFG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("insert into M_SCFG (IDN, PARAM, VALPARAM) values (@IDN, @PARAM, @VALPARAM)");
                qb.AddParams(item);

                qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }

            return item;
        }

        public static int BulkCreate(List<M_SCFG> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"insert into M_SCFG (IDN, PARAM, VALPARAM) 
                    values ");

                for (int i = 0; i < items.Count(); i++)
                {
                    var item = items.ElementAt(i);

                    string queryValue = $"(@IDN{i}, @PARAM{i}, @VALPARAM{i})";

                    qb.Append(queryValue);
                    qb.AddParam($"IDN{i}", item.IDN);
                    qb.AddParam($"PARAM{i}", item.PARAM);
                    qb.AddParam($"VALPARAM{i}", item.VALPARAM);

                    if (i < items.Count() - 1)
                        qb.Append(" , ");
                }


                var affectedItems = qb.Execute();
                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static M_SCFG Update(M_SCFG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("update M_SCFG set VALPARAM = @VALPARAM where IDN = @IDN and PARAM = @PARAM");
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

        public static int Delete(M_SCFGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_SCFG where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int BulkDelete(TrnModelKeyArrayFilter<M_SCFGKEY> key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsApplicable())
                    throw new TrnDataInvalidKeyException();

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_SCFG where 1=1").AddFilterClause(key);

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