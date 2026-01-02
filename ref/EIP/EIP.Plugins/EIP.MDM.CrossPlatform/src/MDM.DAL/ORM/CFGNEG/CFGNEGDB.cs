using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG
{
    public static partial class CFGNEGDB
    {
        public static CFGNEG Load(M_SCFGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<CFGNEG>().AddFilterClause(key);

                CFGNEG item = qb.Load<CFGNEG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<CFGNEGEx> SearchForExtended(TrnStringArrayFilter idh, TrnStringArrayFilter param, TrnStringArrayFilter valparam, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select SINFO.DNE1, CFGNEG.*
                    from CFGNEG
                    inner join SINFOH on SINFOH.IDN = CFGNEG.IDN
                    inner join SINFO on SINFO.IDN = SINFOH.IDN
                    where 1=1 ");

                qb.AddFilterClause(param, "CFGNEG.PARAM");
                qb.AddFilterClause(valparam, "CFGNEG.VALPARAM", System.Data.DbType.String);
                qb.AddFilterClause(idh, "SINFOH.IDH");

                qb.ApplyTopClause(maxItems);

                List<CFGNEGEx> items = qb.Search<CFGNEGEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CFGNEGEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static bool Exists(M_SCFGKEY key, ITrnUnitOfWork uow)
        {
            try
            {
                CFGNEG existingItem = Load(key, uow);
                return existingItem != null;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, key);
                throw;
            }
        }

        public static List<CFGNEG> Search(TrnModelKeyArrayFilter<M_SCFGKEY> keys, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select CFGNEG.*
                    from CFGNEG
                    where 1=1 ");

                qb.AddFilterClause(keys, "CFGNEG");

                List<CFGNEG> items = qb.Search<CFGNEG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CFGNEG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
        public static List<CFGNEG> Search(string idn, TrnStringArrayFilter param, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select CFGNEG.*
                    from CFGNEG
                    where 1=1 ");

                if (!string.IsNullOrWhiteSpace(idn))
                {
                    qb.Append(" and CFGNEG.IDN = @IDN ");
                    qb.AddParam("IDN", idn);
                }

                qb.AddFilterClause(param, "CFGNEG.PARAM");

                qb.ApplyTopClause(maxItems);

                List<CFGNEG> items = qb.Search<CFGNEG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CFGNEG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<CFGNEG> Search(TrnStringArrayFilter idn, TrnStringArrayFilter param, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"select CFGNEG.*
                    from CFGNEG
                    where 1=1 ");

                qb.AddFilterClause(idn, "CFGNEG.IDN");
                qb.AddFilterClause(param, "CFGNEG.PARAM");

                qb.ApplyTopClause(maxItems);

                List<CFGNEG> items = qb.Search<CFGNEG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<CFGNEG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static CFGNEG Create(CFGNEG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("insert into CFGNEG (IDN, PARAM, VALPARAM) values (@IDN, @PARAM, @VALPARAM)");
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

        public static int BulkCreate(List<CFGNEG> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch(uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildBulkCreateForSql(items, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildBulkCreateForOracle(items, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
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

        public static CFGNEG Update(CFGNEG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append("update CFGNEG set VALPARAM = @VALPARAM where IDN = @IDN and PARAM = @PARAM");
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
                qb.Append("delete from CFGNEG where 1=1").AddFilterClause(key);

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
                qb.Append("delete from CFGNEG where 1=1").AddFilterClause(key);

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