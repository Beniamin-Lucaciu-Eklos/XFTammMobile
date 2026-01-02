using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS
{
    public static partial class XPERMISSIONSDB
    {
        public static List<XPERMISSIONS> Search(TrnEnumArrayFilter<TrnApplicationKind> appn, TrnEnumArrayFilter<TrnSwFeatureKind> typ, TrnStringFilter des, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            BuildSearchQueryForSql(appn, typ, des, qb);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            BuildSearchQueryForOracle(appn, typ, des, qb);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }               

                qb.ApplyTopClause(maxItems);

                List<XPERMISSIONS> items = qb.Search<XPERMISSIONS>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XPERMISSIONS>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int BulkCreate(List<XPERMISSIONS> items, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                switch (uow.Context.Data.Settings.DatabaseKind)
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
    }
}