using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    public class M_ALMPDB
    {
        public static M_ALMP Load(M_ALMPKEY almpKey, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!almpKey.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, almpKey);

                qb = uow.CreateQueryBuilder();

                qb.Append(@$"select M_ALMP.* 
                             FROM M_ALMP
                             WHERE KSE = @KSE and VAL = @VAL and TYP = @TYP and IDN = @IDN");
                qb.AddParam("KSE", almpKey.KSE);
                qb.AddParam("VAL", almpKey.VAL);
                qb.AddParam("TYP", almpKey.TYP.GetDbValue());
                qb.AddParam("IDN", almpKey.IDN);

                M_ALMP item = qb.Load<M_ALMP>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_ALMP_Timing LoadTimingInfo(M_ALMPKEY almpKey, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!almpKey.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, almpKey);

                qb = uow.CreateQueryBuilder();

                qb.Append(@$"select M_ALMP.KSE, M_ALMP.VAL, M_ALMP.TYP, M_ALMP.IDN, 
                                    M_ALMP.DTM, M_ALMP.KALM, M_ALMP.ALMN, M_ALMP.DTN, M_ALMO.DTO
                             from M_ALMP
                             left join M_ALM on M_ALM.ID = M_ALMP.KALM
                             left join M_ALMO on M_ALMO.ID = M_ALM.ID and M_ALMO.KID = M_ALM.LOKID
                             where M_ALMP.KSE = @KSE and M_ALMP.VAL = @VAL and M_ALMP.TYP = @TYP and M_ALMP.IDN = @IDN");
                qb.AddParam("KSE", almpKey.KSE);
                qb.AddParam("VAL", almpKey.VAL);
                qb.AddParam("TYP", almpKey.TYP.GetDbValue());
                qb.AddParam("IDN", almpKey.IDN);

                M_ALMP_Timing item = qb.Load<M_ALMP_Timing>();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int Create(M_ALMP alarmInProgress, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("insert into M_ALMP (IDN, KSE, KALM, SRC, CAT, TYP, VAL, SEV, DTS, DTM, ALMN, DTN, SLVN, ACFG, UCD, UPD) values (@IDN, @KSE, @KALM, @SRC, @CAT, @TYP, @VAL, @SEV, @DTS, @DTM, @ALMN, @DTN, @SLVN, @ACFG, @UCD, @UPD)");
                qb.AddParams(alarmInProgress); 
                var affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }


        public static int UnmarkForCleanup(long cleanupTag, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                int affectedRowsCount = 0;

                qb.Append($"update M_ALMP set PTAG = NULL where PTAG <= @PTAG ");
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

        public static int MarkItems(long marker, int maxItems, int alarmValue, Dictionary<string, Dictionary<MdmServiceKind, uint>> thresholdsDaysForIDN, IMdmUnitOfWork uow)
        {
            string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

            ITrnQueryBuilder qb = null;
            try
            {
                string thresholdsQuery = BuildThresholdQuery(thresholdsDaysForIDN);

                if (thresholdsQuery.IsNullOrEmpty())
                    return 0;

                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    update ALMSERV
                    set ALMSERV.PTAG = @PTAG 
                    from (
                      select {queryMaxItems} M_ALMP.*, MSE.KS 
                      from M_ALMP
                      inner join MSE on M_ALMP.IDN = MSE.IDN and M_ALMP.KSE = MSE.KSE
                      where M_ALMP.PTAG is null
                        and M_ALMP.VAL = @ALMVAL
                        and {thresholdsQuery}
                    ) as ALMSERV
                ");

                qb.AddParam("PTAG", marker);
                qb.AddParam("ALMVAL", alarmValue);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static List<M_ALMP> GetMarkedItemsForProcessing(long marker, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_ALMP.*
                    from M_ALMP
                    where M_ALMP.PTAG = @PTAG ");
                qb.AddParam("PTAG", marker);

                var items = qb.Search<M_ALMP>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ALMP>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static int Unmark(List<long> markers, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"update M_ALMP set PTAG = NULL where PTAG in ('{string.Join("','", markers)}') ");

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ALMP>(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int UpdateReportingReference(M_ALMPKEY alarmKey, long reportingAlarmID, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update M_ALMP " +
                          "set KALM = @KALM " +
                          "where 1=1 ");

                qb.AddFilterClause(alarmKey, "M_ALMP");
                qb.AddParam("KALM", reportingAlarmID);
                int affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        private static string BuildThresholdQuery(Dictionary<string, Dictionary<MdmServiceKind, uint>> thresholdsDaysForIDN)
        {
            if (thresholdsDaysForIDN.IsNullOrEmpty())
                return null;

            int nCondition = 0;
            string thresholdsQuery = string.Empty;
            foreach (string idn in thresholdsDaysForIDN.Keys)
            {
                var serviceThresholds = thresholdsDaysForIDN[idn];
                if (serviceThresholds.IsNullOrEmpty())
                    continue;

                var serviceSubQuery = BuildServiceSubQuery(serviceThresholds);
                if (serviceSubQuery.IsNullOrEmpty())
                    continue;

                if (nCondition > 0)
                    thresholdsQuery += " or ";

                thresholdsQuery += $@"(M_ALMP.IDN = '{idn}' and {serviceSubQuery})";

                nCondition++;
            }
            if (nCondition == 0)
                return null;

            thresholdsQuery = $"({thresholdsQuery})";

            return thresholdsQuery;
        }

        private static string BuildServiceSubQuery(Dictionary<MdmServiceKind, uint> serviceThresholds)
        {
            if (serviceThresholds.IsNullOrEmpty())
                return null;

            int nCondition = 0;
            var result = string.Empty;
            var now = DateTime.Now;
            foreach (MdmServiceKind service in serviceThresholds.Keys)
            {
                if (nCondition > 0)
                    result += " or ";

                var threshold = now.AddDays(-serviceThresholds[service]);
                result += $@"(MSE.ks = '{service.GetDbValue()}' and M_ALMP.DTS <= '{threshold.PackDateTimeyyyyMMddHHmmss()}')";

                nCondition++;
            }
            if (nCondition == 0)
                return null;

            result = $"({result})";

            return result;
        }

        public static int Delete(M_ALMPKEY alarmInProgress, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_ALMP where KSE = @KSE and VAL = @VAL and TYP = @TYP and IDN = @IDN");
                qb.AddParams(alarmInProgress);
                var affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static void BulkInsert(List<M_ALMP> procAlarms, IMdmUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(procAlarms, b => b.TargetTable("M_ALMP"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static int DeleteFromAlarmId(long alarmId, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("delete from M_ALMP where KALM = @KALM ");
                qb.AddParam("KALM", alarmId);
                var affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static int UpdateProcessingAlarmCounter(M_ALMPKEY processingAlarmKey, int counter, DateTime occurrenceTimestamp, IMdmUnitOfWork uow)
        {
            if (processingAlarmKey == null)
                return 0;

            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update M_ALMP set ALMN = @ALMN, DTN = @DTN where KSE = @KSE and VAL = @VAL and TYP = @TYP and IDN = @IDN ");
                qb.AddParam("KSE", processingAlarmKey.KSE);
                qb.AddParam("VAL", processingAlarmKey.VAL);
                qb.AddParam("TYP", processingAlarmKey.TYP);
                qb.AddParam("IDN", processingAlarmKey.IDN);
                qb.AddParam("ALMN", counter);
                qb.AddParam("DTN", occurrenceTimestamp.ToString("yyyyMMddHHmmss"));
                var affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int ResetProcessingAlarmOnManualResolution(M_ALMKEY alarmKey, DateTime resolutionDate, IMdmUnitOfWork uow)
        {
            if (alarmKey == null)
                return 0;

            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append("update M_ALMP set DTM = @DTM, ALMN = @ALMN, DTN = NULL where KALM = @KALM ");
                qb.AddParam("DTM", resolutionDate.ToString("yyyyMMddHHmmss"));
                qb.AddParam("ALMN", 0);
                qb.AddParam("KALM", alarmKey.ID);
                var affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Update, qb);
                throw;
            }
        }

        public static int CleanupOldItems(uint thresholdDays, int maxItems, IMdmUnitOfWork uow)
        {
            if (maxItems <= 0 || thresholdDays == 0)
                return 0;

            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                var now = DateTime.Now;
                var deleteBefore = now.AddDays(-thresholdDays);

                string queryMaxItems = ORMHelper.BuildMaxItemsQuery(maxItems);

                qb.Append($"delete {queryMaxItems} from M_ALMP where DTM < @DTM and PTAG is NULL");
                qb.AddParam("DTM", deleteBefore.ToString("yyyyMMddHHmmss"));
                var affectedItems = qb.Execute();

                return affectedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static List<M_ALMP> GetProcessingAlarms(string idn, IEnumerable<string> kseList, MdmAlarmType alarmType, int alarmValue, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (kseList.IsNullOrEmpty() || idn.IsNullOrEmpty())
                    return new List<M_ALMP>();

                qb = uow.CreateQueryBuilder();

                qb.Append(@$"
                    select M_ALMP.*
                    from M_ALMP
                    where M_ALMP.VAL = @ALMVAL and M_ALMP.TYP = @ALMTYP
                      and IDN = @IDN and KSE in ('{kseList.SafeJoin("','")}')");
                qb.AddParam("ALMVAL", alarmValue);
                qb.AddParam("ALMTYP", alarmType);
                qb.AddParam("IDN", idn);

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
