using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static class M_IREAAHDB
    {
        public static int Cleanup(uint thresholdDays, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_IREAAH
                    from M_IREAAH with (index(M_IREAAH_DTP))
                    where DTP < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-thresholdDays), StringDateMode.yyyyMMddHHmmss);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
