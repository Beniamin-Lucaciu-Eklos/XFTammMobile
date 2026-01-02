using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{
    public static class M_LYCOMDSTATDB
    {
        public static List<M_LYCOMDSTATXLYCOMDEx> Search(
            TrnModelKeyArrayFilter<SINFOKEY> SINFOKEY,
            TrnModelKeyArrayFilter<MSEKEY> MSEKEY,
            MdmServiceKind service,
            TrnDateTimeFilter communicationDate,
            TrnBooleanFilter communicationIsExpected,
            TrnEnumArrayFilter<MdmDailyDeviceCommunicationOutcome> dailyDeviceCommunicationOutcome,
            TrnStringArrayFilter deviceSerialNumber,
            TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> electricMeterCategory,
            TrnStringArrayFilter hesProtocolCode,
            MdmOrmPhysicalDeliveryPointCategory physicalDeliveryPointsCategory,
            TrnStringArrayFilter supplyPointCode,
            TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria> dailyDeviceCommunicationOutcomeCriteria,
            TrnBooleanFilter isSupplyActive,
            int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                int dateRangeDiff = (communicationDate.ToValue.Value.Subtract(communicationDate.FromValue.Value).Days + 1);
                maxItems *= dateRangeDiff;
                DateTime currentDate = DateTime.Now;
                string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;

                qb = uow.CreateQueryBuilder();

                qb.AddLine($@"
                select {queryMaxItems} MSE.IDN, MSE.KSE, UTE.CODUTE, MSE.CODMSE, M_MSEEX.PRT, PPR.FCAT, UTE.RUT, UTE.KS, MMU.KMU, 
                        MMU.KUT, MTM.KTE, coalesce(MSE.IDTLT, MMU.IDTLT) IDTLT,
                        sum(case when MMU.KSE is not null then 1 end) QTA,
		                sum(case when(L.KSE is null) then 1 end) NO_COMM,
		                sum(case when(L.NFSTO = 0 and L.NFSTK > 0) then 1 end) COMM_KO,
		                sum(case when(L.NFSTO > 0 and L.NFSTK = 0) then 1 end) COMM_OK,
		                sum(case when(L.NFSTO > 0 and L.NFSTK > 0) then 1 end) COMM_PARTIAL,
                        case when MTM.TTM = 'C' then 'GME' when KMTE.KTE is not null and KMTE.X2G = 'X' then 'Enel2G' when KMTE.KTE is not null
                        and KMTE.X2G is null then 'Enel1G' end as METERCAT,
                        (case when UTC.IDN is not null and UTC.FSV is null then 'X' else null end) as ISACTIVE
                        into #T

                        from MSE
                        inner join CAL on CAL.IDN = MSE.IDN and CAL.DTG between @DATEFROM and @DATETO
                        inner join M_MSEEX on M_MSEEX.IDN = MSE.IDN and M_MSEEX.KSE = MSE.KSE
                ");

                if (supplyPointCode.IsApplicable())
                {
                    qb.Append($@"
                        left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and MMU.DMOF >= @DATEFROM and MMU.DMON <= @DATETO
                        left join UTE on UTE.IDN = MSE.IDN and UTE.KUT = MMU.KUT
                    ");
                }
                else
                {
                    qb.Append($@"
                        left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and MMU.KMU =
                         (
                            select top 1 M.KMU from
                            (
                                select KMU, DMON, DMOF
                                from MMU
								inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT
								inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP 
                                where MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE
                                and (@DATETO between MMU.DMON and MMU.DMOF or @DATEFROM between MMU.DMON and MMU.DMOF)");

                    physicalDeliveryPointsCategory.ComposeWhereConditionString(qb);

                    qb.Append($@") M order by M.DMOF desc
                         )
                         left join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT and @DATETO between MMU.DMON and MMU.DMOF
                   ");
                }

                qb.Append($@"
                    left join UTC on UTC.IDN = UTE.IDN and UTC.KUC = (select top 1 KUC from UTC where UTC.IDN = UTE.IDN and UTC.KUT = UTE.KUT and CAL.DTG between UTC.DCON and UTC.DCOF order by UTC.DCON desc)
                    left join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                    left join MTM on MTM.IDN = MSE.IDN and MTM.KTM = MSE.KTM
                    left join KMTE on KMTE.KTE = MTM.KTE and KMTE.KS = MTM.KS
                    left join M_LYCOMDSTAT L on L.IDN = MSE.IDN and L.KSE = MSE.KSE and L.DTLY = CAL.DTG
                    left join M_XLYCOMD X on X.IDN = MSE.IDN and X.KSE = MSE.KSE and X.DTLY = CAL.DTG
                    where 1=1 ");

                if (electricMeterCategory != null && electricMeterCategory.Value != null && electricMeterCategory.Value.Count() > 0)
                    qb.Append($@" 
                         and (" + string.Join(" or ", ORMHelper.GetMeterCategoryForElectricService(electricMeterCategory)) + ")");

                if (dailyDeviceCommunicationOutcome.IsApplicable())
                {
                    StringBuilder condition = new();

                    foreach (var outcome in dailyDeviceCommunicationOutcome.Value)
                    {
                        string requiredOr = !string.IsNullOrEmpty(condition.ToString()) ? " or" : string.Empty;

                        switch (outcome)
                        {
                            case MdmDailyDeviceCommunicationOutcome.NoCommunications:
                                condition.Append($@" {requiredOr} ((L.KSE is null and MMU.KUT is not null and X.DTLY = CAL.DTG) and CAL.DTG <= @DATENOW)");
                                break;

                            case MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully:
                                condition.Append($@"{requiredOr} ((L.NFSTO > 0 and L.NFSTK = 0) and CAL.DTG = coalesce(L.DTLY, CAL.DTG) and CAL.DTG = coalesce(X.DTLY, CAL.DTG)) ");
                                break;

                            case MdmDailyDeviceCommunicationOutcome.PartiallyCompletedSuccessfully:
                                condition.Append($@"{requiredOr} ((L.NFSTO > 0 and L.NFSTK > 0) and CAL.DTG = coalesce(L.DTLY, CAL.DTG ) and CAL.DTG = coalesce(X.DTLY, CAL.DTG)) ");
                                break;

                            case MdmDailyDeviceCommunicationOutcome.AllFailed:
                                condition.Append($@"{requiredOr} ((L.NFSTO = 0 and L.NFSTK > 0) and CAL.DTG = coalesce(L.DTLY, CAL.DTG) and CAL.DTG = coalesce(X.DTLY, CAL.DTG)) ");
                                break;
                        }
                    }
                    qb.Append(condition.Insert(0, " and (").Append(" and CAL.DTG <= @DATENOW)").ToString());
                }

                if (communicationIsExpected.IsApplicable())
                    qb.Append($@" and X.NEXP {(communicationIsExpected.Value.Value ? '>' : '=')} 0");

                qb.AddFilterClause(MSEKEY, "MSE");
                qb.AddFilterClause(deviceSerialNumber, "MSE.CODMSE");
                qb.AddFilterClause(hesProtocolCode, "M_MSEEX.PRT");
                qb.AddFilterClause(supplyPointCode, "UTE.CODUTE");
                physicalDeliveryPointsCategory.ComposeWhereConditionString(qb);

                qb.Append(@"
                    group by MSE.IDN, MSE.KSE, UTE.CODUTE, MSE.CODMSE, M_MSEEX.PRT, PPR.FCAT,  UTE.RUT, UTE.KS, MMU.KMU, MMU.KUT, MTM.KTE, MTM.TTM, coalesce(MSE.IDTLT, MMU.IDTLT), KMTE.KTE, KMTE.X2G, MMU.DMON, MMU.DMOF, UTC.IDN, UTC.FSV");

                if (supplyPointCode.IsApplicable())
                    qb.AddLine($@"
                    select case when (MMU.KUT is null or MMU.KUT != STAT_GROUP.KUT) then NULL else 'X' end as INSTALLED, ");

                else
                    qb.AddLine($@"
                    select case when MMU.KUT is null then NULL else 'X' end as INSTALLED, ");

                qb.AddLine($@"
                    CAL.DTG as DTLY, MSE.IDN, MSE.KSE, STAT_GROUP.CODMSE as MSE_CODMSE, STAT_GROUP.CODUTE as UTE_CODUTE, EXPECT.DTLY as EXPECTDTLY,
                    coalesce(EXPECT.NEXP, 0) as XLYCOMD_NEXP, EXPECT.DAT as XLYCOMD_DAT, coalesce(EXPECT.UPD, 0) as UPD, coalesce(ACTUAL.DTLY, CAL.DTG) as ACTUALDTLY,
                    coalesce(ACTUAL.NFSTO, 0) as NFSTO, coalesce(ACTUAL.NFSTK, 0) as NFSTK, SINFO.DNE1 as SINFO_DNE1, STAT_GROUP.PRT as PROTOCOL,
                    STAT_GROUP.KMU as MMU_KMU, STAT_GROUP.KUT as UTE_KUT, STAT_GROUP.IDTLT as IDTLT, STAT_GROUP.CODUTE as MASTERCODE, METERCAT,
                    CASE WHEN STAT_GROUP.KS = 'E' THEN STAT_GROUP.FCAT ELSE NULL END as PPR_FCAT,
                    CASE WHEN STAT_GROUP.KS = 'G' THEN STAT_GROUP.RUT ELSE NULL END as RUTG, CASE WHEN STAT_GROUP.KS = 'H' THEN STAT_GROUP.RUT ELSE NULL END as RUTH, STAT_GROUP.ISACTIVE

                    from #T as STAT_GROUP
                    
                    inner join SINFO on SINFO.IDN = STAT_GROUP.IDN
                    inner join CAL on CAL.IDN = SINFO.IDN and CAL.DTG between @DATEFROM and @DATETO 
                    inner join MSE on MSE.IDN = STAT_GROUP.IDN and STAT_GROUP.KSE = MSE.KSE");

                if (dailyDeviceCommunicationOutcomeCriteria.IsApplicable())
                {
                    switch (dailyDeviceCommunicationOutcomeCriteria.Value.Value)
                    {
                        case MdmDailyDeviceCommunicationOutcomeCriteria.AllDays:

                            int qta;
                            if (dailyDeviceCommunicationOutcome.IsApplicable())
                            {
                                var countUpToDate = currentDate < communicationDate.ToValue.Value ? currentDate : communicationDate.ToValue.Value;
                                qta = countUpToDate.Subtract(communicationDate.FromValue.Value).Days + 1;
                            }
                            else 
                            {
                                qta = dateRangeDiff;
                            }

                            qb.AddLine($@"
                                and (STAT_GROUP.NO_COMM = {qta} or
                                     STAT_GROUP.COMM_KO = {qta} or
                                     STAT_GROUP.COMM_OK = {qta} or
                                     STAT_GROUP.COMM_PARTIAL = {qta})");
                            break;

                        case MdmDailyDeviceCommunicationOutcomeCriteria.InAtLeastOneDay:
                            qb.AddLine($@"
                            and STAT_GROUP.QTA > 0");
                            break;
                    }
                }

                qb.Append(@"
                left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and CAL.DTG between MMU.DMON and MMU.DMOF and MMU.KUT=STAT_GROUP.KUT
                left join M_LYCOMDSTAT ACTUAL on ACTUAL.IDN = MSE.IDN and ACTUAL.KSE = MSE.KSE and ACTUAL.DTLY = CAL.DTG
                left join M_XLYCOMD EXPECT on EXPECT.IDN = MSE.IDN and EXPECT.KSE = MSE.KSE and EXPECT.DTLY = CAL.DTG
                where MSE.KS = @KS ");

                qb.AddFilterClause(SINFOKEY, "MSE");

                qb.AddLine(@"
                and CAL.DTG between @DATEFROM and @DATETO and STAT_GROUP.CODMSE is not null ");

                if (isSupplyActive.IsApplicable() && isSupplyActive.Value.Value)
                    qb.AddLine("and STAT_GROUP.ISACTIVE = 'X' ");

                if (isSupplyActive.IsApplicable() && !isSupplyActive.Value.Value)
                    qb.AddLine("and STAT_GROUP.ISACTIVE is null ");

                qb.AddParam("DATEFROM", communicationDate.FromValue.Value, StringDateMode.yyyyMMdd);
                qb.AddParam("DATETO", communicationDate.ToValue.Value, StringDateMode.yyyyMMdd);
                qb.AddParam("DATENOW", currentDate, StringDateMode.yyyyMMdd);
                qb.AddParam("KS", service.GetDBValue());

                qb.AddLine(@"
                drop table #T;");

                var items = qb.Search<M_LYCOMDSTATXLYCOMDEx>();

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}