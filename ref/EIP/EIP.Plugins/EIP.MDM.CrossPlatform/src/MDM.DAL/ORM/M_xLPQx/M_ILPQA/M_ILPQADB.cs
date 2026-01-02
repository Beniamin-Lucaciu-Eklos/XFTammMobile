using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public static class M_ILPQADB
    {
        public static int UnmarkForCleanup(long cleanupTag, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_ILPQA set PTAG = NULL where PTAG <= @PTAG ");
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

                // For each device for which load profiles are marked, mark also the other load profiles of the same device
                qb.Append($@"DECLARE @MarkedLoadProfiles int;

                             select M_ILPQA.ID
                             into #T
                             from M_ILPQA
                             inner join (select distinct {queryMaxItems} IDN, KSE
                                         from M_ILPQA
			                             where PTAG is null and DTS <= @DTNOW) milpqaGroup
                             on M_ILPQA.IDN = milpqaGroup.IDN and M_ILPQA.KSE = milpqaGroup.KSE;

                             update M_ILPQA set PTAG = @PTAG
                             from M_ILPQA
                             inner join #T as T on M_ILPQA.ID = T.ID
                             where M_ILPQA.PTAG is null and DTS <= @DTNOW;

                             select @MarkedLoadProfiles = @@ROWCOUNT;
                             select @MarkedLoadProfiles;
                ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);

                int affectedRowsCount = qb.ExecuteScalar<int>();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_ILPQA_AlarmInfo> GetMarkedItemsForProcessing(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@$"
                    select M_ILPQA.ID, M_ILPQA.DTS, M_ILPQA.IDN, M_ILPQA.KSE, M_ILPQA.DTQ, M_ILPQA.TYPQ, M_ILPQA.DTE, M_ILPQA.RSRC, M_ILPQA.DTIM, M_ILPQA.NCO, M_ILPQA.NCK, M_ILPQA.NCE, M_ILPQA.NCG, MSE.KS
                    from M_ILPQA
                    inner join MSE on MSE.KSE = M_ILPQA.KSE and MSE.IDN = M_ILPQA.IDN
                    where M_ILPQA.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_ILPQA_AlarmInfo>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQA_AlarmInfo>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int RemoveAndLog(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" delete M_ILPQA 
                              output deleted.ID, deleted.DTS, @DTNOW, deleted.IDN, deleted.KSE, deleted.DTQ, deleted.TYPQ, deleted.DTE, deleted.RSRC, deleted.DTIM, deleted.NCO, deleted.NCK, deleted.NCE, deleted.NCG
                              into M_ILPQAH (ID, DTS, DTP, IDN, KSE, DTQ, TYPQ, DTE, RSRC, DTIM, NCO, NCK, NCE, NCG)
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
    }
}
