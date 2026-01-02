using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx
{
    public static class M_IREAADB
    {
        public static int UnmarkForCleanup(long cleanupTag, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_IREAA set PTAG = NULL where PTAG <= @PTAG ");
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

                // For each device for which readings are marked, mark also the other readings of the same device
                qb.Append($@"DECLARE @MarkedReadings int;

                             select M_IREAA.ID
                             into #T
                             from M_IREAA
                             inner join (select distinct {queryMaxItems} IDN, KSE
                                         from M_IREAA
			                             where PTAG is null and DTS <= @DTNOW) mireaaGroup
                             on M_IREAA.IDN = mireaaGroup.IDN and M_IREAA.KSE = mireaaGroup.KSE;

                             update M_IREAA set PTAG = @PTAG
                             from M_IREAA
                             inner join #T as T on M_IREAA.ID = T.ID
                             where M_IREAA.PTAG is null and DTS <= @DTNOW;

                             select @MarkedReadings = @@ROWCOUNT;
                             select @MarkedReadings;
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

        public static List<M_IREAA_AlarmInfo> GetMarkedItemsForProcessing(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append(@$"
                    select M_IREAA.ID, M_IREAA.DTS, M_IREAA.IDN, M_IREAA.KSE, M_IREAA.DTCL, M_IREAA.TYPL, M_IREAA.TLE, M_IREAA.FVAL, M_IREAA.VTOT, MSE.KS
                    from M_IREAA
                    inner join MSE on MSE.KSE = M_IREAA.KSE and MSE.IDN = M_IREAA.IDN
                    where M_IREAA.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_IREAA_AlarmInfo>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREAA_AlarmInfo>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int RemoveAndLog(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" delete M_IREAA 
                              output deleted.ID, deleted.DTS, @DTNOW, deleted.IDN, deleted.KSE, deleted.DTCL, deleted.TYPL, deleted.TLE, deleted.TSRC, deleted.DTE, deleted.FVAL, deleted.FVALD, deleted.RSRC, deleted.VTOT, deleted.VR1, deleted.VR2, deleted.VR3, deleted.VR4, deleted.VR5, deleted.VR6, deleted.FSTPV, deleted.DTPV, deleted.REQID, deleted.ORDC
                              into M_IREAAH (ID, DTS, DTP, IDN, KSE, DTCL, TYPL, TLE, TSRC, DTE, FVAL, FVALD, RSRC, VTOT, VR1, VR2, VR3, VR4, VR5, VR6, FSTPV, DTPV, REQID, ORDC)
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
