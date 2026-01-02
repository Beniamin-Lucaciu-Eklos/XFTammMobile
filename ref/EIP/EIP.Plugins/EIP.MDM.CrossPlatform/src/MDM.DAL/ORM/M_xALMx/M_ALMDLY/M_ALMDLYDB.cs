using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{
    public class M_ALMDLYDB
    {
        public static int DeleteBefore(DateTime clearBefore, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($" delete from M_ALMDLY where DTLY < @BEFORE ");
                qb.AddParam("BEFORE", clearBefore, StringDateMode.yyyyMMdd);

                var affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb);
                throw;
            }
        }

        public static List<M_ALMDLY> MarkForCommunicationStability(DateTime processingDay, long marker, int maxItems, MdmServiceKind service, List<string> enabledIdns, Dictionary<string, uint> daysOfToleranceByIdn, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (enabledIdns.IsNullOrEmpty())
                    return new List<M_ALMDLY>();

                qb = uow.CreateQueryBuilder();

                var topQuery = ORMHelper.BuildMaxItemsQuery(maxItems);

                var idnServiceQuery = BuildServiceIdnsQuery(service, enabledIdns);
                if (idnServiceQuery.IsNullOrEmpty())
                    return new List<M_ALMDLY>();

                var toleranceQuery = BuildToleranceForIdnsQuery(processingDay, daysOfToleranceByIdn);

                qb.Append(@$"
                BEGIN TRY
	                BEGIN TRANSACTION

	                update M_LOCK set MRK = @MRK WHERE CODE = @LOCKCODE;

                    insert into M_ALMDLY (DTLY, IDN, KSE, VAL, PTAG) output inserted.*
                    select distinct {topQuery} M_XLYCOMD.DTLY, M_XLYCOMD.IDN, M_XLYCOMD.KSE, @VALSTABILITY as VAL, @PTAG as PTAG
                    from M_XLYCOMD
                    left join M_ALMDLY on M_ALMDLY.KSE = M_XLYCOMD.KSE and M_ALMDLY.IDN = M_XLYCOMD.IDN and M_ALMDLY.VAL = @VALSTABILITY
                    left join M_ALMP on M_ALMP.KSE = M_XLYCOMD.KSE and M_ALMP.VAL = @VALNEVERCOMM and M_ALMP.TYP = @TYPND and M_ALMP.IDN = M_XLYCOMD.IDN and M_ALMP.KALM is not NULL
                    left join M_LYCOMDSTAT on M_LYCOMDSTAT.DTLY = M_XLYCOMD.DTLY and M_LYCOMDSTAT.KSE = M_XLYCOMD.KSE and M_LYCOMDSTAT.IDN = M_XLYCOMD.IDN
                    inner join MSE on MSE.IDN = M_XLYCOMD.IDN and MSE.KSE = M_XLYCOMD.KSE and {idnServiceQuery}
                    inner join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE {toleranceQuery} and MMU.DMOF > @PROCDAY
                    where M_XLYCOMD.DTLY = @PROCDAY and M_XLYCOMD.NEXP > 0 and COALESCE(M_LYCOMDSTAT.NFSTO, 0) = 0
                      and M_ALMDLY.IDN is null
                      and M_ALMP.IDN is null;

                    COMMIT TRANSACTION
                END TRY
                BEGIN CATCH
                    ROLLBACK;
	                THROW;
                END CATCH;
                ");
                qb.AddParam("MRK", DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                qb.AddParam("LOCKCODE", M_LOCK.M_LOCKConstants.DailyAlarmProcessing);

                qb.AddParam("VALSTABILITY", MdmAlarmValue.DeviceCommunicationStability);
                qb.AddParam("VALNEVERCOMM", MdmAlarmValue.DeviceNeverCommunicating);
                qb.AddParam("TYPND", MdmAlarmType.NotDefined);
                qb.AddParam("PTAG", marker);
                qb.AddParam("PROCDAY", processingDay, StringDateMode.yyyyMMdd);

                var markedItems = qb.ExecuteWithOutput<M_ALMDLY>();

                return markedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static List<M_ALMDLY> MarkForMissingCommunications(DateTime processingDay, long marker, int maxItems, MdmServiceKind service, List<string> enabledIdns, Dictionary<string, uint> daysOfToleranceByIdn, IMdmUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                var topQuery = ORMHelper.BuildMaxItemsQuery(maxItems);

                var idnServiceQuery = BuildServiceIdnsQuery(service, enabledIdns);
                if (idnServiceQuery.IsNullOrEmpty())
                    return new List<M_ALMDLY>();

                var toleranceQuery = BuildToleranceForIdnsQuery(processingDay, daysOfToleranceByIdn);

                qb.Append(@$"
                BEGIN TRY
	                BEGIN TRANSACTION

	                update M_LOCK set MRK = @MRK WHERE CODE = @LOCKCODE;

                    insert into M_ALMDLY (DTLY, IDN, KSE, VAL, PTAG) output inserted.*
                    select distinct {topQuery} M_XLYCOMD.DTLY, M_XLYCOMD.IDN, M_XLYCOMD.KSE, @VALMISSINGCOMM as VAL, @PTAG as PTAG
                    from M_XLYCOMD
                    left join M_ALMDLY on M_ALMDLY.KSE = M_XLYCOMD.KSE and M_ALMDLY.IDN = M_XLYCOMD.IDN and M_ALMDLY.VAL = @VALMISSINGCOMM
                    left join M_ALMP on M_ALMP.KSE = M_XLYCOMD.KSE and M_ALMP.VAL = @VALNEVERCOMM and M_ALMP.TYP = @TYPND and M_ALMP.IDN = M_XLYCOMD.IDN and M_ALMP.KALM is not NULL
                    left join M_LYCOMDSTAT on M_LYCOMDSTAT.DTLY = M_XLYCOMD.DTLY and M_LYCOMDSTAT.KSE = M_XLYCOMD.KSE and M_LYCOMDSTAT.IDN = M_XLYCOMD.IDN
                    inner join MSE on MSE.IDN = M_XLYCOMD.IDN and MSE.KSE = M_XLYCOMD.KSE and {idnServiceQuery}
                    inner join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE {toleranceQuery} and MMU.DMOF > @PROCDAY
                    where M_XLYCOMD.DTLY = @PROCDAY and M_XLYCOMD.NEXP > 0 and COALESCE(M_LYCOMDSTAT.NFSTO, 0) = 0 and COALESCE(M_LYCOMDSTAT.NFSTK, 0) = 0
                      and M_ALMDLY.IDN is null
                      and M_ALMP.IDN is null;

                    COMMIT TRANSACTION
                END TRY
                BEGIN CATCH
                    ROLLBACK;
	                THROW;
                END CATCH;
                ");
                qb.AddParam("MRK", DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                qb.AddParam("LOCKCODE", M_LOCK.M_LOCKConstants.DailyAlarmProcessing);

                qb.AddParam("VALMISSINGCOMM", MdmAlarmValue.MissingDeviceCommunications);
                qb.AddParam("VALNEVERCOMM", MdmAlarmValue.DeviceNeverCommunicating);
                qb.AddParam("TYPND", MdmAlarmType.NotDefined);
                qb.AddParam("PTAG", marker);
                qb.AddParam("PROCDAY", processingDay, StringDateMode.yyyyMMdd);

                var markedItems = qb.ExecuteWithOutput<M_ALMDLY>();

                return markedItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        private static string BuildServiceIdnsQuery(MdmServiceKind service, List<string> enabledIdns)
        {
            if (enabledIdns.IsNullOrEmpty())
                return string.Empty;

            var result = $"(MSE.KS = '{service.GetDbValue()}' and MSE.IDN in ('{enabledIdns.SafeJoin("','")}'))";

            return result;
        }

        private static string BuildToleranceForIdnsQuery(DateTime processingDay, Dictionary<string, uint> daysOfToleranceByIdn)
        {
            string result = string.Empty;

            if (daysOfToleranceByIdn.IsNullOrEmpty())
                return string.Empty;

            bool isFirst = true;

            foreach (var idn in daysOfToleranceByIdn.Keys)
            {
                var daysOfTolerance = daysOfToleranceByIdn[idn];
                if (!isFirst)
                    result += " or ";

                var toleranceDay = processingDay.AddDays(-daysOfTolerance).ToString("yyyyMMdd");
                result += $"(MMU.IDN = '{idn}' and MMU.DMON < '{toleranceDay}')";

                isFirst = false;
            }

            if (!isFirst)
                result = $" and ({result})";

            return result;
        }
    }
}
