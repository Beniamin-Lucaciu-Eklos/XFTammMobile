using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH
{
    public static partial class M_UREATHDB
    {
        public static M_UREATH Load(M_UREATHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_UREATH>();
                qb.AddFilterClause(key);

                M_UREATH item = qb.Load<M_UREATH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_UREATH> Search(ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * 
                    from M_UREATH 
                    where 1=1");

                List<M_UREATH> item = qb.Search<M_UREATH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_UREATH Create(M_UREATH item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_UREATH (DTP, TDEST, DTS, KS, IDN, CODMSE, IDTLT, CODUTE, DTCL, TYPL, TLE, FVAL, FVALD, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, DTR, RSRC)
                    values (@DTP, @TDEST, @DTS, @KS, @IDN, @CODMSE, @IDTLT, @CODUTE, @DTCL, @TYPL, @TLE, @FVAL, @FVALD, @VTOT, @VR1, @VR2, @VR3, @VR4, @VR5, @VR6, @DTR, @RSRC)");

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

        public static int BulkCreate(List<M_UREATH> items, ITrnUnitOfWork uow)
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
                    delete {queryMaxItems} M_UREATH
                    from M_UREATH 
                    where DTP < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.Date.AddDays(-thresholdDays), StringDateMode.yyyyMMddHHmmss);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_UREATH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
