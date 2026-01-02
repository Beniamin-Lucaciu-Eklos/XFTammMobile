using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using DBEnum;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG
{
    public static class M_TRIGDB
    {
        public static void BulkInsert(List<M_TRIG> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_TRIG"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static List<M_TRIGEx> MarkNewItems(long marker, List<string> triggerActions, string propedeuticTriggerAction, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (triggerActions.IsNullOrEmpty())
                    return new List<M_TRIGEx>();

                var filteredTriggerActions = triggerActions.Where(item => !item.IsNullOrEmpty()).ToList();
                if (filteredTriggerActions.IsNullOrEmpty())
                    return new List<M_TRIGEx>();

                var queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                string actionsFilter = $"TACT in ('{filteredTriggerActions.SafeJoin("','")}')";

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_TRIG set PTAG = @PTAG 
                    from M_TRIG
                    where PTAG is null and {actionsFilter} and FST = '{MdmEventTriggerStatus.New.GetDBValue()}' ");
                qb.AddParam("PTAG", marker);

                if (!propedeuticTriggerAction.IsNullOrWhiteSpace())
                {
                    qb.Append(" and not exists (select ID from M_TRIG c where c.IDN = M_TRIG.IDN and c.TACT = @PRTACT and c.KSRC = M_TRIG.KSRC and c.ID < M_TRIG.ID) ");
                    qb.AddParam("PRTACT", propedeuticTriggerAction);
                }

                qb.Execute();

                // NOTE: data from MSE and MMU is taken as backup. Normally necessary data is contained in the trigger DAT
                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                select M_TRIG.*, 
                      (select max(i.ID) 
                       from M_TRIG i 
                       where i.TACT = M_TRIG.TACT 
                         and i.KSRC = M_TRIG.KSRC 
                         and i.IDN = M_TRIG.IDN) IdMax,
                      COALESCE(MSE_TRIG.KS, MSE_MMU.KS) as ServiceKind
                from M_TRIG
                left join MSE as MSE_TRIG 
                     on M_TRIG.TSRC = @TABMSE
                    and MSE_TRIG.IDN = M_TRIG.IDN 
                    and MSE_TRIG.KSE = M_TRIG.KSRC
                left join MMU as MMU_TRIG 
                       on M_TRIG.TSRC = @TABMMU 
                      and MMU_TRIG.IDN = M_TRIG.IDN 
                      and MMU_TRIG.KMU = M_TRIG.KSRC
                left join MSE as MSE_MMU 
                       on MMU_TRIG.IDN = MSE_MMU.IDN 
                      and MMU_TRIG.KSE = MSE_MMU.KSE
                where PTAG = @PTAG and {actionsFilter} ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("TABMSE", nameof(MSE));
                qb.AddParam("TABMMU", nameof(MMU));

                var items = qb.Search<M_TRIGEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_TRIG> MarkNewItemsById(long marker, List<string> idns, List<string> triggerActions, int maxItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (triggerActions.IsNullOrEmpty())
                    return new List<M_TRIG>();

                var queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);
                var actionsFilter = $"('{triggerActions.SafeJoin("','")}')";
                var idnsFilter = $"('{idns.SafeJoin("','")}')";

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    with TGROUPS (ID, KSRC, TACT, IDN, TSRC) as
                    (select {queryMaxItems} ID, KSRC, TACT, IDN, TSRC
	                        from M_TRIG 
	                        where PTAG is null
                                and IDN in {idnsFilter}
	                            and TACT in {actionsFilter}
		                        and FST = '{MdmEventTriggerStatus.New.GetDBValue()}'
	                        ORDER BY ID ASC)
                    update TRIGS set PTAG = @PTAG
                    from M_TRIG TRIGS
                    inner join TGROUPS on TRIGS.KSRC = TGROUPS.KSRC and TRIGS.TACT = TGROUPS.TACT and TRIGS.IDN = TGROUPS.IDN and TRIGS.TSRC = TGROUPS.TSRC
                    where PTAG is null");

                qb.AddParam("PTAG", marker);

                qb.Execute();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                select M_TRIG.*
                from M_TRIG
                where PTAG = @PTAG  
                order by M_TRIG.ID");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_TRIG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_TRIG_ALMP> MarkNewItemsAndGetProcessingAlarms(long marker, string triggerAction, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (triggerAction.IsNullOrEmpty())
                    return new List<M_TRIG_ALMP>();

                var queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_TRIG set PTAG = @PTAG 
                    from M_TRIG
                    inner join MMU on MMU.IDN = M_TRIG.IDN and MMU.KMU = M_TRIG.KSRC and M_TRIG.TSRC = @MMU
                    where PTAG is null and TACT = @TACT and FST = @FST ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("MMU", nameof(MMU.MMU));
                qb.AddParam("TACT", triggerAction);
                qb.AddParam("FST", MdmEventTriggerStatus.New.GetDBValue());

                qb.Execute();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                select M_TRIG.*, M_ALMP.SRC, M_ALMP.VAL, M_ALMP.TYP, M_ALMP.KALM, M_ALMP.DTS, M_ALMP.KSE
                from M_TRIG
                inner join MMU on MMU.IDN = M_TRIG.IDN and MMU.KMU = M_TRIG.KSRC
                left join M_ALMP on M_ALMP.IDN = MMU.IDN and M_ALMP.KSE = MMU.KSE
                where M_TRIG.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_TRIG_ALMP>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static List<M_TRIG_ALMPKEY> MarkNewAlarmItems(long marker, string triggerAction, int alarmValue, MdmAlarmType alarmType, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (triggerAction.IsNullOrEmpty())
                    return new List<M_TRIG_ALMPKEY>();

                var queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update {queryMaxItems} M_TRIG set PTAG = @PTAG 
                    from M_TRIG
                    where M_TRIG.PTAG is null and TACT = @TACT and FST = @FST");
                qb.AddParam("PTAG", marker);
                qb.AddParam("TACT", triggerAction);
                qb.AddParam("FST", MdmEventTriggerStatus.New);

                qb.Execute();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                    select M_TRIG.*, M_ALMP.KSE, M_ALMP.VAL, M_ALMP.TYP  
                    from M_TRIG
                    inner join MMU on MMU.IDN = M_TRIG.IDN and MMU.KMU = M_TRIG.KSRC and M_TRIG.TSRC = @MMU
                    left join M_ALMP on M_ALMP.KSE = MMU.KSE and M_ALMP.VAL = @ALMVAL and M_ALMP.TYP = @ALMTYP and M_ALMP.IDN = MMU.IDN 
                    where M_TRIG.PTAG = @PTAG");
                qb.AddParam("MMU", nameof(MMU.MMU));
                qb.AddParam("ALMVAL", alarmValue);
                qb.AddParam("ALMTYP", alarmType);
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_TRIG_ALMPKEY>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG_ALMPKEY>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static bool ChangeStatus(M_TRIGKEY key, MdmEventTriggerStatus status, string message, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" 
                    update M_TRIG set FST = @FST, FSTD = @FSTD
                    from M_TRIG
                    where ID = @ID ");
                qb.AddParam("ID", key.ID);
                qb.AddParam("FSTD", message);
                qb.AddParam("FST", status.GetDBValue());

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount > 0;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int ChangeStatusByMarker(long marker, MdmEventTriggerStatus status, string message, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($@" 
                    update M_TRIG set FST = @FST, FSTD = @FSTD 
                    from M_TRIG
                    where PTAG = @PTAG ");
                qb.AddParam("FST", status.GetDBValue());
                qb.AddParam("FSTD", message);
                qb.AddParam("PTAG", marker);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static void Archiviate(long marker, ITrnUnitOfWork uow, bool forCleanup = false)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                var ptagFilter = forCleanup ? " <= " : " = ";

                qb.Append($@"
                    insert into M_TRIGH (ID, IDN, KSRC, TSRC, TYPT, TACT, DTT, DAT, FST, FSTD, DTP) 
                    select mt.ID, mt.IDN, mt.KSRC, mt.TSRC, mt.TYPT, mt.TACT, mt.DTT, mt.DAT, mt.FST, mt.FSTD, @DTNOW as DTP
                    from M_TRIG mt 
                    left join M_TRIGH on mt.ID = M_TRIGH.ID 
                    where mt.PTAG {ptagFilter} @PTAG and mt.FST not in ('{MdmEventTriggerStatus.New.GetDBValue()}') and M_TRIGH.ID is null ");
                qb.AddParam("PTAG", marker);
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.Execute();

                qb = uow.CreateQueryBuilder();
                qb.Append($@"delete from M_TRIG where PTAG {ptagFilter} @PTAG and FST not in ('{MdmEventTriggerStatus.New.GetDBValue()}') ");
                qb.AddParam("PTAG", marker);
                qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }

        public static int UnmarkForCleanup(long cleanupTag, CancellationToken cancellationToken, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                int affectedRowsCount = 0;
                Archiviate(cleanupTag, uow, true);
                cancellationToken.ThrowIfCancellationRequested();

                qb = uow.CreateQueryBuilder();
                qb.Append($"update M_TRIG set PTAG = NULL, FSTD = NULL where PTAG <= @PTAG and FST = '{MdmEventTriggerStatus.New.GetDBValue()}' ");
                qb.AddParam("PTAG", cleanupTag);
                affectedRowsCount += qb.Execute();
                cancellationToken.ThrowIfCancellationRequested();

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIG>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }
    }
}