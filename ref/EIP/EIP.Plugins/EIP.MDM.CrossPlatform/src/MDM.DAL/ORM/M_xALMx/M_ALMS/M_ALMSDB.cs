using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    public class M_ALMSDB
    {
        public static List<M_ALMS> Search(TrnModelKeyArrayFilter<M_ALMKEY> almKey, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_ALMS where 1=1");

                qb.AddFilterClause(almKey, "M_ALMS");
                qb.ApplyTopClause(maxItems);

                List<M_ALMS> item = qb.Search<M_ALMS>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_ALMS Create(M_ALMS item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                item = Normalize(item);

                qb.Append(@"insert into M_ALMS (ID, FST, UPS, NTE, DTS) output inserted.* values (@ID, @FST, @UPS, @NTE, @DTS)");

                qb.AddParam("FST", item.FST.GetDbValue());
                qb.AddParam("UPS", item.UPS);
                qb.AddParam("DTS", item.DTS, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("ID", item.ID);
                qb.AddParam("NTE", item.NTE);

                var createdItem = qb.ExecuteWithOutput<M_ALMS>().First();
                return createdItem;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb, item);
                throw;
            }
        }

        private static M_ALMS Normalize(M_ALMS item)
        {
            if (item != null)
            {
                item.UPS = item.UPS.NormalizeUPS();
                item.NTE = ORMHelper.NormalizeValue(item.NTE, 255);
                if (item.DTS == DateTime.MinValue)
                    item.DTS = DateTime.Now;
            }

            return item;
        }
    }
}