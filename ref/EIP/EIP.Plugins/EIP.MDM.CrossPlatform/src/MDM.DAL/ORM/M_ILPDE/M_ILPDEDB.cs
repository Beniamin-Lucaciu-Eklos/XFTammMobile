using DBEnum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE
{
    public partial class M_ILPDEDB
    {
        public static M_ILPDE Load(M_ILPDEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_ILPDE>();
                qb.AddFilterClause(key);

                M_ILPDE item = qb.Load<M_ILPDE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }
        /// <summary>
        /// Only for test
        /// </summary>
        /// <param name="idn"></param>
        /// <param name="kmu"></param>
        /// <param name="dtq"></param>
        /// <param name="typq"></param>
        /// <param name="ver"></param>
        /// <param name="uow"></param>
        /// <returns></returns>
        public static M_ILPDE Load(string idn, string kmu, DateTime dtq, MdmQuarterHourLoadProfileMeasureType typq, int ver, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * from M_ILPDE where IDN = @idn and KMU = @kmu and DTQ = @dtq and TYPQ = @typq and VER = @ver");
                qb.AddParam("IDN", idn);
                qb.AddParam("kmu", kmu);
                qb.AddParam("dtq", dtq.ToString("yyyyMMdd"));
                qb.AddParam("typq", typq.GetDbValue());
                qb.AddParam("ver", ver);
                return qb.Load<M_ILPDE>();
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPDE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
        public static List<M_ILPDEHourlyGrouped> SearchHourly(MdmServiceKind service, uint version, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, int maxItems, ITrnUnitOfWork uow)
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
                bool filterOnMseTable = codmse.IsApplicable() || meterBrand.IsApplicable() || meterModel.IsApplicable();
                bool filterOnXlutTable = meterHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            SearchHourlyforSql(version, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, maxItems, qb, ks, correctionFactor, yyyyMMddFrom, yyyyMMddTo, filterOnMseTable, filterOnXlutTable);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            SearchHourlyforOracle(version, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, maxItems, qb, ks, correctionFactor, yyyyMMddFrom, yyyyMMddTo, filterOnMseTable, filterOnXlutTable);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }

                List<M_ILPDEHourlyGrouped> items = qb.Search<M_ILPDEHourlyGrouped>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPDEHourlyGrouped>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_ILPDEQuarterHourlyGrouped> SearchQuarterHourly(MdmServiceKind service, uint version, DateTime from, DateTime to, MdmQuarterHourLoadProfileMeasureType measureType, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnStringFilter companyDescription, TrnStringArrayFilter codute, TrnStringFilter dut, TrnStringArrayFilter codmse, TrnStringArrayFilter meterBrand, TrnStringArrayFilter meterModel, TrnStringArrayFilter meterHesProtocol, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                string ks = service.GetDbValue();
                string yyyyFrom = from.GetDbValue(StringDateMode.yyyy);
                string yyyyTo = to.GetDbValue(StringDateMode.yyyy);
                string yyyyMMddFrom = from.GetDbValue(StringDateMode.yyyyMMdd);
                string yyyyMMddTo = to.GetDbValue(StringDateMode.yyyyMMdd);
                bool filterOnMseTable = codmse.IsApplicable() || meterBrand.IsApplicable() || meterModel.IsApplicable();
                bool filterOnXlutTable = meterHesProtocol.IsApplicable();

                qb = uow.CreateQueryBuilder(uow.SlowQueryTimeout);

                switch (uow.Context.Data.Settings.DatabaseKind)
                {
                    case TrnDatabaseKind.SqlServer:
                        {
                            SearchQuarterHourlyForSql(service, version, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, maxItems, qb, ks, yyyyMMddFrom, yyyyMMddTo, filterOnMseTable, filterOnXlutTable);
                        }
                        break;
                    case TrnDatabaseKind.Oracle:
                        {
                            SearchQuarterHourlyForOracle(service, version, measureType, keySinfo, companyDescription, codute, dut, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, maxItems, qb, ks, yyyyMMddFrom, yyyyMMddTo, filterOnMseTable, filterOnXlutTable);
                        }
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported database: {uow.Context.Data.Settings.DatabaseKind}");
                }               

                List<M_ILPDEQuarterHourlyGrouped> items = qb.Search<M_ILPDEQuarterHourlyGrouped>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ILPDEQuarterHourlyGrouped>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }     

        private static string JoinSubQueryUTETableForSql(string joinTable, MdmQuarterHourLoadProfileMeasureType measureType, uint version, string yyyyMMddFrom, string yyyyMMddTo, bool joinMse, bool joinXlut)
        {
            StringBuilder text = new StringBuilder();

            text.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                            inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                            inner join CAL on CAL.IDN = {joinTable}.IDN and CAL.DTG between '{yyyyMMddFrom}' and '{yyyyMMddTo}'
		                    left join MMU on MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and KMU = 
		                    ( 
			                    select top (1) KMU from MMU 
			                    where MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and CAL.DTG >= MMU.DMON and CAL.DTG <= MMU.DMOF
			                    order by KMU desc	
		                    ) 
                            left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
		                    left join KMTE on KMTE.KTE = MTM.KTE
                            left join M_ILPDE on M_ILPDE.IDN = MMU.IDN and M_ILPDE.KMU = MMU.KMU and M_ILPDE.DTQ = CAL.DTG and M_ILPDE.TYPQ = '{measureType.GetDbValue()}' and M_ILPDE.VER = {version} ");

            if (joinXlut)
            {
                text.Append(@"
                        left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                        left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }
            else if (joinMse)
            {
                text.Append(@"
                        left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE ");
            }

            return text.ToString();
        }

        private static string JoinSubQueryUTETableForOracle(string joinTable, MdmQuarterHourLoadProfileMeasureType measureType, uint version, string yyyyMMddFrom, string yyyyMMddTo, bool joinMse, bool joinXlut)
        {
            StringBuilder text = new StringBuilder();

            text.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                            inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP
                            inner join CAL on CAL.IDN = {joinTable}.IDN and CAL.DTG between '{yyyyMMddFrom}' and '{yyyyMMddTo}'
		                    left join MMU on MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and KMU = 
		                    (  select KMU from (
			                    select KMU from MMU 
			                    where MMU.IDN = {joinTable}.IDN and MMU.KUT = {joinTable}.KUT and CAL.DTG >= MMU.DMON and CAL.DTG <= MMU.DMOF and rowNum<=1
			                    order by KMU desc)	
		                    ) 
                            left join MTM on MTM.IDN = MMU.IDN and MTM.KTM = MMU.KTM
		                    left join KMTE on KMTE.KTE = MTM.KTE
                            left join M_ILPDE on M_ILPDE.IDN = MMU.IDN and M_ILPDE.KMU = MMU.KMU and M_ILPDE.DTQ = CAL.DTG and M_ILPDE.TYPQ = '{measureType.GetDbValue()}' and M_ILPDE.VER = {version} ");

            if (joinXlut)
            {
                text.Append(@"
                        left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE
                        left join XLUT on XLUT.KLU = MSE.PRT and XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' ");
            }
            else if (joinMse)
            {
                text.Append(@"
                        left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE ");
            }

            return text.ToString();
        }

        private static string JoinQueryUTETableForSql(string joinTable, string yyyyMMddFrom, string yyyyMMddTo)
        {
            StringBuilder text = new StringBuilder();

            text.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                    inner join UTE on UTE.IDN = {joinTable}.IDN and UTE.KUT = {joinTable}.KUT
                    left join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.KMU = 
                    (select top(1) KMU from MMU where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.DMON <= '{yyyyMMddTo}' and MMU.DMOF >= '{yyyyMMddFrom}' order by KMU desc )
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE");

            return text.ToString();
        }

        private static string JoinQueryUTETableForOracle(string joinTable, string yyyyMMddFrom, string yyyyMMddTo)
        {
            StringBuilder text = new StringBuilder();

            text.Append($@"inner join SINFO on SINFO.IDN = {joinTable}.IDN
                    inner join UTE on UTE.IDN = {joinTable}.IDN and UTE.KUT = {joinTable}.KUT
                    left join MMU on MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.KMU = 
                    (select KMU from (select KMU from MMU where MMU.IDN = UTE.IDN and MMU.KUT = UTE.KUT and MMU.DMON <= '{yyyyMMddTo}' and MMU.DMOF >= '{yyyyMMddFrom}'
                      and rowNum<=1
                      order by KMU desc ))
                    left join MSE on MSE.IDN = MMU.IDN and MSE.KSE = MMU.KSE");

            return text.ToString();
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
    }
}
