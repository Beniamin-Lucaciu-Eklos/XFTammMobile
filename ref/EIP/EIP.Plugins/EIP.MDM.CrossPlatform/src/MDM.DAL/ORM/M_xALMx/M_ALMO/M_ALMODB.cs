using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    public class M_ALMODB
    {
        public static List<M_ALMO> Search(TrnModelKeyArrayFilter<M_ALMKEY> almKey, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select * from M_ALMO where 1=1");

                qb.AddFilterClause(almKey, "M_ALMO");
                qb.ApplyTopClause(maxItems);

                List<M_ALMO> item = qb.Search<M_ALMO>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_ALMO Create(M_ALMO occurrence, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("insert into M_ALMO (ID, DTO, DTD, FINFO) output inserted.* values (@ID, @DTO, @DTD, @FINFO)");
                qb.AddParams(occurrence);
                var createdItem = qb.ExecuteWithOutput<M_ALMO>().First();

                return createdItem;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int UpdateLastOccurrenceAndDetectionDate(List<long> alarmIDsToUpdate, DateTime newDate, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (alarmIDsToUpdate.IsNullOrEmpty())
                    return 0;

                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    update OCC
                    set OCC.DTO = @DT, OCC.DTD = @DT
                    from (
                      select M_ALMO.DTO, M_ALMO.DTD
                      from M_ALM
                      inner join M_ALMO on M_ALM.ID = M_ALMO.ID and M_ALM.LOKID = M_ALMO.KID
                      where M_ALM.ID IN ({alarmIDsToUpdate.SafeJoin(",")})
                    ) as OCC;");
                qb.AddParam("DT", newDate.PackDateTimeyyyyMMddHHmmss());
                int affectedRows = qb.Execute();

                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateLastOccurrenceIfNewer(M_ALMO alarmOccurrence, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    update OCC
                    set OCC.DTO = @DTO, OCC.DTD = @DTD, FINFO = @FINFO
                    from (
                      select M_ALMO.DTO, M_ALMO.DTD, M_ALMO.FINFO
                      from M_ALM
                      inner join M_ALMO on M_ALM.ID = M_ALMO.ID and M_ALM.LOKID = M_ALMO.KID and M_ALMO.DTO < @DTO
                      where M_ALM.ID = @ALMID
                    ) as OCC;");
                qb.AddParam("DTO", alarmOccurrence.DTO.PackDateTimeyyyyMMddHHmmss());
                qb.AddParam("DTD", alarmOccurrence.DTD.PackDateTimeyyyyMMddHHmmss());
                qb.AddParam("FINFO", alarmOccurrence.FINFO);
                qb.AddParam("ALMID", alarmOccurrence.ID);
                int affectedRows = qb.Execute();

                return affectedRows;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}