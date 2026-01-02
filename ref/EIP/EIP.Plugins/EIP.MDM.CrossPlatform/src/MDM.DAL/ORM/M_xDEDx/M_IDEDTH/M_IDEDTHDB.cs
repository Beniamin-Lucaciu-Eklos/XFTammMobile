using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public class M_IDEDTHDB
    {
        public static void BulkInsertForExportedItems(List<M_IDEDTH> items, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            try
            {
                qb.BulkInsert(items, b => b.TargetTable("M_IDEDTH"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int Delete(int maxItems, uint processedDataCleanupExportDays, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} 
                    from M_IDEDTH where DTA < @DELETE_BEFORE
                    ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-processedDataCleanupExportDays), StringDateMode.yyyyMMddHHmmss);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDTH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
