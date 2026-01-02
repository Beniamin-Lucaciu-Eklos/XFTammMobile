using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public class M_ICOMDADB
    {
        public static int UnmarkForCleanup(long cleanupTag, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_ICOMDA set PTAG = NULL where PTAG <= @PTAG ");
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

                // For each device for which communications are marked, mark also the other communications of the same device
                qb.Append($@"DECLARE @MarkedComms int;

                             select M_ICOMDA.ID
                             into #T
                             from M_ICOMDA
                             inner join (select distinct {queryMaxItems} IDN, KSE
                                         from M_ICOMDA
			                             where PTAG is null and DTS <= @DTNOW) micomdaGroup
                             on M_ICOMDA.IDN = micomdaGroup.IDN and M_ICOMDA.KSE = micomdaGroup.KSE;

                             update M_ICOMDA set PTAG = @PTAG
                             from M_ICOMDA
                             inner join #T as T on M_ICOMDA.ID = T.ID
                             where M_ICOMDA.PTAG is null and DTS <= @DTNOW;

                             select @MarkedComms = @@ROWCOUNT;
                             select @MarkedComms;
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

        public static List<M_ICOMDA_KS> GetMarkedItemsForProcessing(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_ICOMDA.ID, M_ICOMDA.DTS, M_ICOMDA.DC, M_ICOMDA.TC, M_ICOMDA.SRC, M_ICOMDA.IDN, M_ICOMDA.KSE, M_ICOMDA.DTE, M_ICOMDA.FSTC, M_ICOMDA.GRA, M_ICOMDA.MOD, M_ICOMDA.PRX, M_ICOMDA.PTX, M_ICOMDA.BRX, M_ICOMDA.BTX, M_ICOMDA.DUR, M_ICOMDA.BMK, M_ICOMDA.HESTKT, M_ICOMDA.PTAG, M_ICOMDA.UCD, MSE.KS
                    from M_ICOMDA
                    inner join MSE on MSE.KSE = M_ICOMDA.KSE and MSE.IDN = M_ICOMDA.IDN
                    where M_ICOMDA.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_ICOMDA_KS>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ICOMDA>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int RemoveAndLog(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@" delete M_ICOMDA 
                              output deleted.ID, deleted.DTS, @DTNOW, deleted.DC, deleted.TC, deleted.SRC, deleted.IDN, deleted.KSE, deleted.DTE, deleted.FSTC, deleted.GRA, deleted.MOD, deleted.PRX, deleted.PTX, deleted.BRX, deleted.BTX, deleted.DUR, deleted.BMK, deleted.HESTKT
                              into M_ICOMDAH (ID, DTS, DTP, DC, TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT)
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

        public static List<M_ALMP> GetNeverCommunicatingSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (communicationItems.IsNullOrEmpty())
                    return new List<M_ALMP>();

                qb = uow.CreateQueryBuilder();

                var commIds = communicationItems.Select(item => item.Id);
                var idCondition = $"M_ICOMDA.ID in ({commIds.SafeJoin(",")})";

                qb.Append(@$"
                    select M_ALMP.*
                    from M_ICOMDA
                    inner join M_ALMP on M_ALMP.KSE = M_ICOMDA.KSE 
                           and M_ALMP.VAL = @ALMVAL and M_ALMP.TYP = @ALMTYP and M_ALMP.IDN = M_ICOMDA.IDN 
                           and CONCAT(M_ICOMDA.DC, M_ICOMDA.TC) > M_ALMP.DTS
                    where {idCondition}");
                qb.AddParam("ALMVAL", MdmAlarmValue.DeviceNeverCommunicating);
                qb.AddParam("ALMTYP", MdmAlarmType.NotDefined);

                var items = qb.Search<M_ALMP>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ALMP>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ALMP> GetCommunicationSolvingProcessingAlarms(IEnumerable<InternalCommunicationForAlarmProcessingV1> communicationItems, int alarmValue, IMdmUnitOfWork uow, bool onlyNotManuallyResolved = true)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (communicationItems.IsNullOrEmpty())
                    return new List<M_ALMP>();

                qb = uow.CreateQueryBuilder();

                var commIds = communicationItems.Select(item => item.Id);
                var idCondition = $"M_ICOMDA.ID in ({commIds.SafeJoin(",")})";
                var resolutionCondition = onlyNotManuallyResolved ? "and DTM is NULL" : string.Empty;

                qb.Append(@$"
                    select M_ALMP.*
                    from M_ICOMDA
                    inner join M_ALMP on M_ICOMDA.KSE = M_ALMP.KSE 
                           and M_ALMP.VAL = @ALMVAL and M_ICOMDA.IDN = M_ALMP.IDN 
                           and M_ALMP.TYP = @ALMTYP
                           and CONCAT(M_ICOMDA.DC, M_ICOMDA.TC) > M_ALMP.DTS
                    where {idCondition}
                          {resolutionCondition}
                ");
                qb.AddParam("ALMVAL", alarmValue);
                qb.AddParam("ALMTYP", MdmAlarmType.NotDefined);

                var items = qb.Search<M_ALMP>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ALMP>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
