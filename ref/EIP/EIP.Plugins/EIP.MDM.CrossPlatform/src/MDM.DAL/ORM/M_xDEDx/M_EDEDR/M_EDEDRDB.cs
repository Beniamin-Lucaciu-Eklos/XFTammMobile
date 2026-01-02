using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static class M_EDEDRDB
    {
        public static List<M_EDEDR> Search(int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb.Append($@"select {queryMaxItems} ID, CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM, UCD from M_EDEDR");
                var items = qb.Search<M_EDEDR>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static void BulkInsert(List<M_EDEDR> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_EDEDR"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }
    }
}
