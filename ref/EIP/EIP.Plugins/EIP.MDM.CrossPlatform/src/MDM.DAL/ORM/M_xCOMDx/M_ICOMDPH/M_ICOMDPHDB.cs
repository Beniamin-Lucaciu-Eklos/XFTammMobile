using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static class M_ICOMDPHDB
    {
        public static int DeleteItems(long marker, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"delete from M_ICOMDPH where PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDPH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int Cleanup(uint thresholdDays, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    delete {queryMaxItems} M_ICOMDPH
                    from M_ICOMDPH with (index(M_ICOMDPH_DCSRC))
                    where DC < @DELETE_BEFORE
                ");
                qb.AddParam("DELETE_BEFORE", DateTime.Now.AddDays(-thresholdDays), StringDateMode.yyyyMMdd);

                var affectedRowsCount = qb.Execute();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDPH>(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }
    }
}
