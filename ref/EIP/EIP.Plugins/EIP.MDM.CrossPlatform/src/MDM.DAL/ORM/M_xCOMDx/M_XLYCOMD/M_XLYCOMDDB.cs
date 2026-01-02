using System;
using System.Linq;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static class M_XLYCOMDDB
    {
        public static void BulkInsert(List<M_XLYCOMD> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_XLYCOMD"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static void DeleteGreaterOrEqualThanDay(MSEKEY key, DateTime referenceDay, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.Append($"delete from M_XLYCOMD where IDN = @IDN and KSE = @KSE and DTLY >= @DTLY");
                qb.AddParam("IDN", key.IDN);
                qb.AddParam("KSE", key.KSE);
                qb.AddParam("DTLY", referenceDay.ToString("yyyyMMdd"));
                qb.Execute();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, null);
                throw;
            }
        }

        /// <summary>
        /// Count the number of last consecutive expected communications without actual OK communications after the threshold date and after the processing alarm date if it exists. Also count the number of days after the processing alarm date with OK communications.
        /// </summary>
        /// <param name="thresholdDate"></param>
        /// <param name="mseKey"></param>
        /// <param name="alarmType"></param>
        /// <param name="alarmValue"></param>
        /// <param name="onlySuccessful">If true, KO communications are not considered</param>
        /// <param name="uow"></param>
        /// <returns></returns>
        public static M_XLYCOMD_MissingCommInfo CountLastMissingComms(DateTime thresholdDate, DateTime processingDate, MSEKEY mseKey, MdmAlarmType alarmType, int alarmValue, bool onlySuccessful, ITrnUnitOfWork uow)
        {
            try
            {
                var commStatusCondition = onlySuccessful ? "NFSTO > 0" : "(NFSTO > 0 or NFSTK > 0)";
                var commAfterAlarmCondition = onlySuccessful ? "coalesce(M_LYCOMDSTAT.NFSTO, 0) > 0" : "(coalesce(M_LYCOMDSTAT.NFSTO, 0) > 0 or coalesce(M_LYCOMDSTAT.NFSTK, 0) > 0)";

                var countQuery = @$"
                    with ProcessingAlarms (KSE, IDN, ALMN, DTN) as (
	                    select KSE, IDN, ALMN, DTN 
	                    from M_ALMP
	                    where KSE = @KSE
	                      and VAL = @VAL 
	                      and TYP = @TYP
	                      and IDN = @IDN
                    ),
                    LastExpectedComms (DTLY, IDN, KSE, NFSTO, NFSTK, NEXP, ALMN, COMMAFTERALARM) as  (
	                    select M_XLYCOMD.DTLY, M_XLYCOMD.IDN, M_XLYCOMD.KSE, coalesce(M_LYCOMDSTAT.NFSTO, 0), coalesce(M_LYCOMDSTAT.NFSTK, 0), M_XLYCOMD.NEXP, coalesce(PROCALM.ALMN, 0),
	                           case when {commAfterAlarmCondition} and coalesce(PROCALM.DTN, '99999999') < M_XLYCOMD.DTLY then 1 else 0 end as COMMAFTERALARM
	                    from M_XLYCOMD
	                    left join M_LYCOMDSTAT on M_XLYCOMD.DTLY = M_LYCOMDSTAT.DTLY and M_XLYCOMD.KSE = M_LYCOMDSTAT.KSE and M_XLYCOMD.IDN = M_LYCOMDSTAT.IDN
	                    left join ProcessingAlarms PROCALM on PROCALM.IDN = M_XLYCOMD.IDN and PROCALM.KSE = M_XLYCOMD.KSE
	                    where M_XLYCOMD.DTLY > coalesce(PROCALM.DTN, @THRESHOLDDATE) and M_XLYCOMD.DTLY > @THRESHOLDDATE and M_XLYCOMD.DTLY <= @PROCESSINGDATE
		                    and M_XLYCOMD.KSE = @KSE
		                    and M_XLYCOMD.IDN = @IDN
		                    and M_XLYCOMD.NEXP > 0
                    ),
                    LastComm (KSE, IDN, DTLY) as (
	                    SELECT KSE, IDN, MAX(DTLY) from LastExpectedComms where {commStatusCondition} 
	                    and KSE = @KSE
	                    and IDN = @IDN
	                    group by KSE, IDN
                    )
                    select @IDN as IDN, @KSE as KSE, @DTLY as DTLY, count(1) as MISSINGCOMMS, min(ALMN) as ALMN, (select sum(COMMAFTERALARM) from LastExpectedComms) as COMMAFTERALARM
                    from LastExpectedComms
                    left join LastComm on LastComm.IDN = LastExpectedComms.IDN and LastComm.KSE = LastExpectedComms.KSE
                    where LastExpectedComms.DTLY > COALESCE(LastComm.DTLY, '00000000');";

                ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                qb.Append(countQuery);

                qb.AddParam("IDN", mseKey.IDN);
                qb.AddParam("KSE", mseKey.KSE);
                qb.AddParam("DTLY", thresholdDate.ToString("yyyyMMdd"));
                qb.AddParam("TYP", alarmType);
                qb.AddParam("VAL", alarmValue);
                qb.AddParam("THRESHOLDDATE", thresholdDate.ToString("yyyyMMdd"));
                qb.AddParam("PROCESSINGDATE", processingDate.ToString("yyyyMMdd"));

                var result = qb.Search<M_XLYCOMD_MissingCommInfo>().FirstOrDefault();

                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, null);
                throw;
            }
        }
    }
}
