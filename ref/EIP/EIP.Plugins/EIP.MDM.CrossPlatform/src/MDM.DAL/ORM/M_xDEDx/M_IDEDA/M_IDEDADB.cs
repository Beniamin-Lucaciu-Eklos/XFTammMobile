using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx
{
    public static class M_IDEDADB
    {
        public static int UnmarkForCleanup(long cleanupTag, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_IDEDA set PTAG = NULL where PTAG <= @PTAG ");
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

        public static int RemoveAndLog(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" delete M_IDEDA 
                              output deleted.ID, deleted.DTS, @DTNOW, deleted.IDN, deleted.KSE, deleted.CODE, deleted.DTA, deleted.DTE, deleted.TSTORE, deleted.DTC, deleted.RSRC, deleted.TSRC, deleted.CAT, deleted.VAL, deleted.UOM
                              into M_IDEDAH (ID, DTS, DTP, IDN, KSE, CODE, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM)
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

        public static int MarkItems(long marker, int maxItems, IMdmUnitOfWork uow)
        {
            string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                // For each device for which data is marked, mark also the other data of the same device
                qb.Append($@"DECLARE @MarkedData int;

                             select M_IDEDA.ID
                             into #T
                             from M_IDEDA
                             inner join (select distinct {queryMaxItems} IDN, KSE
                                         from M_IDEDA
			                             where PTAG is null and DTS <= @DTNOW) midedaGroup
                             on M_IDEDA.IDN = midedaGroup.IDN and M_IDEDA.KSE = midedaGroup.KSE;

                             update M_IDEDA set PTAG = @PTAG
                             from M_IDEDA
                             inner join #T as T on M_IDEDA.ID = T.ID
                             where M_IDEDA.PTAG is null and DTS <= @DTNOW;

                             select @MarkedData = @@ROWCOUNT;
                             select @MarkedData;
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

        public static List<M_IDEDA_KS> GetMarkedItemsForProcessing(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_IDEDA.ID, M_IDEDA.DTS, M_IDEDA.IDN, M_IDEDA.KSE, M_IDEDA.CODE, M_IDEDA.DTA, M_IDEDA.DTE, M_IDEDA.TSTORE, M_IDEDA.DTC, M_IDEDA.RSRC, M_IDEDA.TSRC, M_IDEDA.CAT, M_IDEDA.VAL, M_IDEDA.UOM, M_IDEDA.UCD, MSE.KS
                    from M_IDEDA
                    inner join MSE on MSE.KSE = M_IDEDA.KSE and MSE.IDN = M_IDEDA.IDN
                    where M_IDEDA.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_IDEDA_KS>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IDEDA>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ALMP_DEVDATAID> GetClockMisalignmentProcessingAlarms(IEnumerable<long> clockMisalignmentItemIds, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (clockMisalignmentItemIds.IsNullOrEmpty())
                    return new List<M_ALMP_DEVDATAID>();

                qb = uow.CreateQueryBuilder();

                var idCondition = $"M_IDEDA.ID in ({clockMisalignmentItemIds.SafeJoin(",")})";

                qb.Append(@$"
                    select M_ALMP.*, M_IDEDA.ID as DEVDATAID
                    from M_IDEDA
                    inner join M_ALMP on M_ALMP.KSE = M_IDEDA.KSE 
                           and M_ALMP.VAL = @ALMVAL and M_ALMP.TYP = @ALMTYP and M_ALMP.IDN = M_IDEDA.IDN
                    where {idCondition}");
                qb.AddParam("ALMVAL", MdmAlarmValue.ClockMisalignment);
                //TODO[ALLARMI] use the correct AlarmType for the WATER and GAS services
                qb.AddParam("ALMTYP", MdmAlarmType.NotDefined);

                var items = qb.Search<M_ALMP_DEVDATAID>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ALMP_DEVDATAID>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
