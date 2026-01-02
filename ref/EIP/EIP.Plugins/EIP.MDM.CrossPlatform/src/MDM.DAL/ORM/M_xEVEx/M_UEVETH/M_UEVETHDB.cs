using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH
{
    public static partial class M_UEVETHDB
    {
        public static M_UEVETH Load(M_UEVETHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_UEVETH>();
                qb.AddFilterClause(key);

                M_UEVETH item = qb.Load<M_UEVETH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_UEVETH> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * 
                    from M_UEVETH 
                    where 1=1");

                List<M_UEVETH> item = qb.Search<M_UEVETH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_UEVETH Create(M_UEVETH item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_UEVETH (DTP, TDEST, DTS, KS, IDN, CODMSE, IDTLT, CODUTE, DTE, EGID, MCODE, EQUE, MDES, TMG, FINFO, PROG, DTR, RSRC) 
                    values (@DTP, @TDEST, @DTS, @KS, @IDN, @CODMSE, @IDTLT, @CODUTE, @DTE, @EGID, @MCODE, @EQUE, @MDES, @TMG, @FINFO, @PROG, @DTR, @RSRC)");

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

        public static int BulkCreate(List<M_UEVETH> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                int affectedItems;

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            affectedItems = BulkCreateForSql(items, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            affectedItems = BulkCreateForOracle(items, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int CleanUp(uint thresholdDays, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_UEVETH
                    from M_UEVETH 
                    where DTP < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.Date.AddDays(-thresholdDays), StringDateMode.yyyyMMddHHmmss);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UEVETH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
