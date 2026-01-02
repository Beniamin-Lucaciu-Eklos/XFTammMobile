using DBEnum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    public partial class M_ILPQDB
    {
        public static M_ILPQ Load(M_ILPQKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ILPQ>();
                qb.AddFilterClause(key);

                M_ILPQ item = qb.Load<M_ILPQ>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<UTELoadProfile> SearchforUTELoadProfile(MdmServiceKind service, List<MdmQuarterHourLoadProfileMeasureType> typqItems, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnDateTimeFilter timestamp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter sinfoDne1, TrnStringArrayFilter uteCodute, TrnDateTimeFilter uteDtpms, TrnBooleanFilter utcFsv, TrnStringArrayFilter mseCodmse, TrnStringArrayFilter xlutPrtDl, TrnDateTimeFilter mmuDtpl2G, TrnStringArrayFilter ntobjCodobj, MdmOrmPhysicalDeliveryPointCategory pprFcat, TrnEnumArrayFilter<MdmReadingInterval> utparTrtVas, TrnIntFilter utvPwf, TrnEnumArrayFilter<MdmLoadProfilePrevalidationResult> ilpqFstpv, TrnDateTimeFilter milpqDte, TrnIntFilter milpqPCT, TrnDateTimeFilter mireaDte,
            TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> meterCategory, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            QueryBuilderLoadSearchForSql(qb, service, typqItems, keyUte, timestamp, keySinfo, sinfoDne1, uteCodute, uteDtpms, utcFsv, mseCodmse, xlutPrtDl, mmuDtpl2G, ntobjCodobj, pprFcat, utparTrtVas, utvPwf, ilpqFstpv, milpqDte, milpqPCT, mireaDte, meterCategory);
                        }
                        break;

                    case TrnDatabaseKind.Oracle:
                        {
                            QueryBuilderLoadSearchForOracle(qb, service, typqItems, keyUte, timestamp, keySinfo, sinfoDne1, uteCodute, uteDtpms, utcFsv, mseCodmse, xlutPrtDl, mmuDtpl2G, ntobjCodobj, pprFcat, utparTrtVas, utvPwf, ilpqFstpv, milpqDte, milpqPCT, mireaDte, meterCategory);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                qb.Append(" order by CAL_DTG desc ");

                qb.ApplyTopClause(maxItems);

                List<UTELoadProfile> items = qb.Search<UTELoadProfile>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTELoadProfile>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ILPQChartEx> SearchforM_ILPQChartEx(MdmServiceKind service, List<MdmQuarterHourLoadProfileMeasureType> typqItems, TrnDateTimeFilter timestamp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                string[] typls = typqItems.Select(item => M_ILPQHelper.MapM_IREASizes(item)).ToArray();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        return
                            SearchforM_ILPQChartExForSql(service, typqItems, timestamp, keySinfo, qb, typls);

                    case TrnDatabaseKind.Oracle:
                        {
                            return
                                 SearchforM_ILPQChartExForOracle(service, typqItems, timestamp, keySinfo, qb, typls);
                        }

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQChartEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<UTELoadProfileVersion> SearchforUTELoadProfileInfo(MdmServiceKind service, List<MdmQuarterHourLoadProfileMeasureType> typqListFilter, TrnModelKeyArrayFilter<UTEKEY> keyUte, TrnDateTimeFilter timestamp, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter sinfoDne1, TrnStringArrayFilter uteCodute, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        BuildSearchforUTELoadProfileInfoForSql(service, typqListFilter, keyUte, timestamp, keySinfo, sinfoDne1, uteCodute, qb);
                        break;

                    case TrnDatabaseKind.Oracle:
                        BuildSearchforUTELoadProfileInfoForOracle(service, typqListFilter, keyUte, timestamp, keySinfo, sinfoDne1, uteCodute, qb);
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }    

                qb.ApplyTopClause(maxItems);

                List<UTELoadProfileVersion> items = qb.Search<UTELoadProfileVersion>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<UTELoadProfile>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }        

        public static List<M_ILPQMonthlyGrouped> SearchMonthly(MdmServiceKind service, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnBooleanFilter isInstalledMeter, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                if (from == DateTime.MinValue || to == DateTime.MinValue || from == DateTime.MaxValue || to == DateTime.MaxValue)
                    throw new OperationCanceledException($"a comparison date cannot have the value of DateTime.MinValue or DateTime.MaxValue");

                int months = ((to.Year - from.Year) * 12) + to.Month - from.Month + 1;

                if (months < 1 || months > 12)
                    throw new OperationCanceledException($"the difference between the comparison dates is {months} months");

                DateTime firstMonth = new DateTime(from.Year, from.Month, 1);
                DateTime endMonth = new DateTime(to.Year, to.Month, DateTime.DaysInMonth(to.Year, to.Month));

                string ks = service.GetDbValue();
                string yyyyMMddFrom = firstMonth.GetDbValue(StringDateMode.yyyyMMdd);
                string yyyyMMddTo = endMonth.GetDbValue(StringDateMode.yyyyMMdd);

                bool innerJoinMmuMse = (isInstalledMeter.IsApplicable() && isInstalledMeter.Value == true);
                bool filterOnXlutTable = meterHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            SearchMonthlyForSql(measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, meterSizeClass, deviceStatus, maxItems, qb, firstMonth, ks, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            SearchMonthlyForOracle(measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, meterSizeClass, deviceStatus, maxItems, qb, firstMonth, ks, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                List<M_ILPQMonthlyGrouped> items = qb.Search<M_ILPQMonthlyGrouped>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQMonthlyGrouped>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ILPQDailyGrouped> SearchDaily(MdmServiceKind service, DateTime date, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnBooleanFilter isInstalledMeter, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmExternalDataSource> source, TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass, TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                DateTime firstMonth = new DateTime(date.Year, date.Month, 1);

                if (firstMonth == DateTime.MinValue || firstMonth == DateTime.MaxValue)
                    throw new OperationCanceledException($"date cannot have the value of DateTime.MinValue or DateTime.MaxValue");

                DateTime endMonth = new DateTime(firstMonth.Year, firstMonth.Month, DateTime.DaysInMonth(firstMonth.Year, firstMonth.Month));

                string yyyyMM = firstMonth.GetDbValue(StringDateMode.yyyyMM);
                string yyyyMMddFrom = firstMonth.GetDbValue(StringDateMode.yyyyMMdd);
                string yyyyMMddTo = endMonth.GetDbValue(StringDateMode.yyyyMMdd);

                bool innerJoinMmuMse = (isInstalledMeter.IsApplicable() && isInstalledMeter.Value == true);
                bool filterOnXlutTable = meterHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            SearchDailyForSql(service, date, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, source, meterSizeClass, deviceStatus, maxItems, qb, yyyyMM, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            SearchDailyForOracle(service, date, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, source, meterSizeClass, deviceStatus, maxItems, qb, yyyyMM, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                List<M_ILPQDailyGrouped> items = qb.Search<M_ILPQDailyGrouped>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQDailyGrouped>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ILPQHourlyGrouped> SearchHourly(MdmServiceKind service, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnBooleanFilter isInstalledMeter, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmExternalDataSource> source, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string ks = service.GetDbValue();
                string correctionFactor = service == MdmServiceKind.Electric ? " * ((1.0 * A.KAPI / A.KASI) * (1.0 * A.KVPI / A.KVSI)) " : string.Empty;
                string yyyyFrom = from.GetDbValue(StringDateMode.yyyy);
                string yyyyTo = to.GetDbValue(StringDateMode.yyyy);
                string yyyyMMddFrom = from.GetDbValue(StringDateMode.yyyyMMdd);
                string yyyyMMddTo = to.GetDbValue(StringDateMode.yyyyMMdd);

                bool innerJoinMmuMse = (isInstalledMeter.IsApplicable() && isInstalledMeter.Value == true);
                bool filterOnXlutTable = meterHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            SearchHourlyForSql(measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, source, maxItems, qb, ks, correctionFactor, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            SearchHourlyForOracle(measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, source, maxItems, qb, ks, correctionFactor, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                List<M_ILPQHourlyGrouped> items = qb.Search<M_ILPQHourlyGrouped>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQHourlyGrouped>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ILPQQuarterHourlyGrouped> SearchQuarterHourly(MdmServiceKind service, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnBooleanFilter isInstalledMeter, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmExternalDataSource> source, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string ks = service.GetDbValue();
                string yyyyFrom = from.GetDbValue(StringDateMode.yyyy);
                string yyyyTo = to.GetDbValue(StringDateMode.yyyy);
                string yyyyMMddFrom = from.GetDbValue(StringDateMode.yyyyMMdd);
                string yyyyMMddTo = to.GetDbValue(StringDateMode.yyyyMMdd);

                bool innerJoinMmuMse = (isInstalledMeter.IsApplicable() && isInstalledMeter.Value == true);
                bool filterOnXlutTable = meterHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);
                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            SearchQuarterHourlyForSql(service, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, source, maxItems, qb, ks, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            SearchQuarterHourlyForOracle(service, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, source, maxItems, qb, ks, yyyyMMddFrom, yyyyMMddTo, innerJoinMmuMse, filterOnXlutTable);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                List<M_ILPQQuarterHourlyGrouped> items = qb.Search<M_ILPQQuarterHourlyGrouped>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQHourlyGrouped>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        private static string JoinM_KEFH(string joinTable, string ks, string yyyyMMddFrom, string yyyyMMddTo, string yyyyFrom, string yyyyTo)
        {
            StringBuilder text = new StringBuilder();

            text.Append($@"left join (
		                select CAL.IDN, CAL.DTG, H01, H02, H03, H04, H05, H06, H07, H08, H09, H10, H11, H12, H13, H14, H15, H16, H17, H18, H19, H20, H21, H22, H23, H24, H25
		                from (
			                select CAL.IDN, CAL.DTG, substring(CAL.DTG,1,4) as CAL_YEAR, (case when FTG = 'F' and WKD <> 7 then 0 else WKD end) as CAL_WEEK      
			                from CAL where CAL.DTG between '{yyyyMMddFrom}' and '{yyyyMMddTo}'
		                ) CAL
		                inner join (
			                select AAT, WKD 
			                , max(case when ('0000' >= HMI and '0100' <= HME) then TFH end) as H01, max(case when ('0100' >= HMI and '0200' <= HME) then TFH end) as H02
			                , max(case when ('0200' >= HMI and '0300' <= HME) then TFH end) as H03, max(case when ('0300' >= HMI and '0400' <= HME) then TFH end) as H04
			                , max(case when ('0400' >= HMI and '0500' <= HME) then TFH end) as H05, max(case when ('0500' >= HMI and '0600' <= HME) then TFH end) as H06 
			                , max(case when ('0600' >= HMI and '0700' <= HME) then TFH end) as H07, max(case when ('0700' >= HMI and '0800' <= HME) then TFH end) as H08
			                , max(case when ('0800' >= HMI and '0900' <= HME) then TFH end) as H09, max(case when ('0900' >= HMI and '1000' <= HME) then TFH end) as H10
			                , max(case when ('1000' >= HMI and '1100' <= HME) then TFH end) as H11, max(case when ('1100' >= HMI and '1200' <= HME) then TFH end) as H12
			                , max(case when ('1200' >= HMI and '1300' <= HME) then TFH end) as H13, max(case when ('1300' >= HMI and '1400' <= HME) then TFH end) as H14
			                , max(case when ('1400' >= HMI and '1500' <= HME) then TFH end) as H15, max(case when ('1500' >= HMI and '1600' <= HME) then TFH end) as H16
			                , max(case when ('1600' >= HMI and '1700' <= HME) then TFH end) as H17, max(case when ('1700' >= HMI and '1800' <= HME) then TFH end) as H18
			                , max(case when ('1800' >= HMI and '1900' <= HME) then TFH end) as H19, max(case when ('1900' >= HMI and '2000' <= HME) then TFH end) as H20 
			                , max(case when ('2000' >= HMI and '2100' <= HME) then TFH end) as H21, max(case when ('2100' >= HMI and '2200' <= HME) then TFH end) as H22 
			                , max(case when ('2200' >= HMI and '2300' <= HME) then TFH end) as H23, max(case when ('2300' >= HMI and '2400' <= HME) then TFH end) as H24
			                , max(case when ('2300' >= HMI and '2400' <= HME) then TFH end) as H25
			                from KEFH 
			                where AAT between '{yyyyFrom}' and '{yyyyTo}' and KS = '{ks}'
			                group by AAT, WKD
		                ) KEFH on KEFH.AAT = CAL.CAL_YEAR and KEFH.WKD = CAl.CAL_WEEK
	                ) M_KEFH on M_KEFH.IDN = {joinTable}.IDN and M_KEFH.DTG = {joinTable}.DTG ");

            return text.ToString();
        }

        public static M_ILPQ Create(M_ILPQ item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into M_ILPQ (IDN, KSE, DTQ, TYPQ, NCO, NCK, NCE, NCG, AVOL, DTE, DTIM, RSRC, FSTPV, DTPV, H0015, H0030, H0045, H0100, H0115, H0130, H0145, H0200, H0215, H0230, H0245, H0300, H0315, H0330, H0345, H0400, H0415, H0430, H0445, H0500, H0515, H0530, H0545, H0600, H0615, H0630, H0645, H0700, H0715, H0730, H0745, H0800, H0815, H0830, H0845, H0900, H0915, H0930, H0945, H1000, H1015, H1030, H1045, H1100, H1115, H1130, H1145, H1200, H1215, H1230, H1245, H1300, H1315, H1330, H1345, H1400, H1415, H1430, H1445, H1500, H1515, H1530, H1545, H1600, H1615, H1630, H1645, H1700, H1715, H1730, H1745, H1800, H1815, H1830, H1845, H1900, H1915, H1930, H1945, H2000, H2015, H2030, H2045, H2100, H2115, H2130, H2145, H2200, H2215, H2230, H2245, H2300, H2315, H2330, H2345, H2400, H2415, H2430, H2445, H2500, C0015, C0030, C0045, C0100, C0115, C0130, C0145, C0200, C0215, C0230, C0245, C0300, C0315, C0330, C0345, C0400, C0415, C0430, C0445, C0500, C0515, C0530, C0545, C0600, C0615, C0630, C0645, C0700, C0715, C0730, C0745, C0800, C0815, C0830, C0845, C0900, C0915, C0930, C0945, C1000, C1015, C1030, C1045, C1100, C1115, C1130, C1145, C1200, C1215, C1230, C1245, C1300, C1315, C1330, C1345, C1400, C1415, C1430, C1445, C1500, C1515, C1530, C1545, C1600, C1615, C1630, C1645, C1700, C1715, C1730, C1745, C1800, C1815, C1830, C1845, C1900, C1915, C1930, C1945, C2000, C2015, C2030, C2045, C2100, C2115, C2130, C2145, C2200, C2215, C2230, C2245, C2300, C2315, C2330, C2345, C2400, C2415, C2430, C2445, C2500)
                      values (@IDN, @KSE, @DTQ, @TYPQ, @NCO, @NCK, @NCE, @NCG, @AVOL, @DTE, @DTIM, @RSRC, @FSTPV, @DTPV, @H0015, @H0030, @H0045, @H0100, @H0115, @H0130, @H0145, @H0200, @H0215, @H0230, @H0245, @H0300, @H0315, @H0330, @H0345, @H0400, @H0415, @H0430, @H0445, @H0500, @H0515, @H0530, @H0545, @H0600, @H0615, @H0630, @H0645, @H0700, @H0715, @H0730, @H0745, @H0800, @H0815, @H0830, @H0845, @H0900, @H0915, @H0930, @H0945, @H1000, @H1015, @H1030, @H1045, @H1100, @H1115, @H1130, @H1145, @H1200, @H1215, @H1230, @H1245, @H1300, @H1315, @H1330, @H1345, @H1400, @H1415, @H1430, @H1445, @H1500, @H1515, @H1530, @H1545, @H1600, @H1615, @H1630, @H1645, @H1700, @H1715, @H1730, @H1745, @H1800, @H1815, @H1830, @H1845, @H1900, @H1915, @H1930, @H1945, @H2000, @H2015, @H2030, @H2045, @H2100, @H2115, @H2130, @H2145, @H2200, @H2215, @H2230, @H2245, @H2300, @H2315, @H2330, @H2345, @H2400, @H2415, @H2430, @H2445, @H2500, @C0015, @C0030, @C0045, @C0100, @C0115, @C0130, @C0145, @C0200, @C0215, @C0230, @C0245, @C0300, @C0315, @C0330, @C0345, @C0400, @C0415, @C0430, @C0445, @C0500, @C0515, @C0530, @C0545, @C0600, @C0615, @C0630, @C0645, @C0700, @C0715, @C0730, @C0745, @C0800, @C0815, @C0830, @C0845, @C0900, @C0915, @C0930, @C0945, @C1000, @C1015, @C1030, @C1045, @C1100, @C1115, @C1130, @C1145, @C1200, @C1215, @C1230, @C1245, @C1300, @C1315, @C1330, @C1345, @C1400, @C1415, @C1430, @C1445, @C1500, @C1515, @C1530, @C1545, @C1600, @C1615, @C1630, @C1645, @C1700, @C1715, @C1730, @C1745, @C1800, @C1815, @C1830, @C1845, @C1900, @C1915, @C1930, @C1945, @C2000, @C2015, @C2030, @C2045, @C2100, @C2115, @C2130, @C2145, @C2200, @C2215, @C2230, @C2245, @C2300, @C2315, @C2330, @C2345, @C2400, @C2415, @C2430, @C2445, @C2500)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static int MarkForExportToErp(TrnDateTimeFilter period, TrnEnumFilter<MdmLoadProfileMeasureType> measureType, TrnEnumFilter<MdmLoadProfilePrevalidationResult> prevalidationResult, TrnStringArrayFilter deviceSerialNumber,
            MdmServiceKind service, MdmLoadProfileStatus status, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    insert into M_ILPQP (FST, IDN, KSE, DTQ, TYPQ, DTE, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues)}, UCD  )
                        select distinct @FST, M_ILPQ.IDN, M_ILPQ.KSE, M_ILPQ.DTQ, M_ILPQ.TYPQ, M_ILPQ.DTE, M_ILPQ.DTIM, M_ILPQ.RSRC, M_ILPQ.NCO, M_ILPQ.NCK, M_ILPQ.NCE, M_ILPQ.NCG, M_ILPQ.AVOL, M_ILPQ.FSTPV, M_ILPQ.DTPV, {string.Join(",", M_ILPQHelper.loadProfileValues.Select(tt => "M_ILPQ." + tt))}, @DTNOW as UCD
                        from M_ILPQ inner join MSE on M_ILPQ.IDN = MSE.IDN and M_ILPQ.KSE = MSE.KSE                        
                        where MSE.KS = @KS 
                ");

                qb.AddFilterClause(period, StringDateMode.yyyyMMddHHmm, "M_ILPQ.DTQ");
                qb.AddFilterClause(measureType, "M_ILPQ.TYPQ");
                qb.AddFilterClause(prevalidationResult, "M_ILPQ.FSTPV");
                qb.AddFilterClause(deviceSerialNumber, "MSE.CODMSE");
                qb.AddParam("KS", MdmServiceKind.Electric.GetDbValue());
                qb.AddParam("DTNOW", DateTime.Now, StringDateMode.yyyyMMddHHmmss);
                qb.AddParam("FST", status.GetDbValue());
                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPQ>(ex, TrnDataOperation.Undefined, qb);
                throw;
            }
        }
    }
}
