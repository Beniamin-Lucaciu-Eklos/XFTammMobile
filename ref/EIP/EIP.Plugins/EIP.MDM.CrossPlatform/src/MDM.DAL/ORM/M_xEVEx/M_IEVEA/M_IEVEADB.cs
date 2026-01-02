using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    public static class M_IEVEADB
    {
        public static int UnmarkForCleanup(long cleanupTag, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_IEVEA set PTAG = NULL where PTAG <= @PTAG ");
                qb.AddParam("PTAG", cleanupTag);

                affectedRowsCount += qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int MarkItems(long marker, int maxItems, IMdmUnitOfWork uow)
        {
            string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" update {queryMaxItems} M_IEVEA set PTAG = @PTAG where PTAG is null and DTS <= @DTNOW");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int RemoveAndLog(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" delete M_IEVEA 
                              output deleted.ID, @DTNOW, deleted.DTS, deleted.DTE, deleted.IDN, deleted.KSE, deleted.EGID, deleted.MCODE, deleted.EQUE, deleted.MDES, deleted.TMG, deleted.PROG, deleted.KUT, deleted.DTR, deleted.RSRC, deleted.DTC, deleted.FINFO 
                              into M_IEVEAH (ID, DTP, DTS, DTE, IDN, KSE, EGID, MCODE, EQUE, MDES, TMG, PROG, KUT, DTR, RSRC, DTC, FINFO)
                              where PTAG = @PTAG ");
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("PTAG", marker);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static List<M_IEVEA_EXT> GetMarkedItemsForProcessing(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_IEVEA.ID, M_IEVEA.DTS, M_IEVEA.DTE, M_IEVEA.IDN, M_IEVEA.KSE, M_IEVEA.EGID, M_IEVEA.MCODE, M_IEVEA.EQUE, M_IEVEA.MDES, M_IEVEA.TMG, M_IEVEA.PROG, M_IEVEA.KUT, M_IEVEA.DTR, M_IEVEA.RSRC, M_IEVEA.DTC, M_IEVEA.FINFO, M_IEVEA.PTAG, M_IEVEA.UCD, MSE.KS
                    from M_IEVEA
                    inner join MSE on M_IEVEA.IDN = MSE.IDN and M_IEVEA.KSE = MSE.KSE
                    where M_IEVEA.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_IEVEA_EXT>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IEVEA_EXT>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
