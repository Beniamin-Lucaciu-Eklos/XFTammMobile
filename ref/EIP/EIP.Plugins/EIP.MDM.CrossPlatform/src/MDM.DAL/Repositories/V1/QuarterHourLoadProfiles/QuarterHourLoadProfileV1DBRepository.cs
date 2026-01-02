using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles
{
    public partial class QuarterHourLoadProfileV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IQuarterHourLoadProfileV1Repository
    {
        public MonthlyLoadProfileAggregatedV1 LoadMonthly(MonthlyLoadProfileV1Constraints constraints, string supplyPointCode)
        {
            try
            {
                DateTime searchDate = DateTime.Now;

                MonthlyLoadProfileAggregatedV1 item = null;

                var from = new DateTime(constraints.YearFrom, constraints.MonthFrom, 1);
                var to = new DateTime(constraints.YearTo, constraints.MonthTo, DateTime.DaysInMonth(constraints.YearTo, constraints.MonthTo));

                var filterSupplyPointCode = new TrnStringArrayFilter(supplyPointCode) { Mode = TrnFilterMode.Equal };

                List<M_ILPQMonthlyGrouped> ilpqMGroupedItems = M_ILPQDB.SearchMonthly(constraints.Service, from, to, constraints.PhysicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, null, null, null, 0, UnitOfWork);

                if (ilpqMGroupedItems.Count > 0)
                    item = QuarterHourLoadProfileV1MappingHelper.MapMonthlyLoadProfileV1(constraints.Service, constraints.Version, ilpqMGroupedItems[0], searchDate, from, to, constraints.PhysicalQuantity, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<MonthlyLoadProfileAggregatedV1> SearchMonthly(MonthlyLoadProfileV1Constraints constraints, MonthlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                DateTime searchDate = DateTime.Now;

                List<MonthlyLoadProfileAggregatedV1> items = new List<MonthlyLoadProfileAggregatedV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var from = new DateTime(constraints.YearFrom, constraints.MonthFrom, 1);
                var to = new DateTime(constraints.YearTo, constraints.MonthTo, DateTime.DaysInMonth(constraints.YearTo, constraints.MonthTo));

                TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange;
                TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange;
                LoadProfileInfoV1MappingHelper.MapPhysicalQuantityRangeKindForAllService(constraints.Service, filters.ContractConditionPhysicalQuantityRange, out gasPhysicalQuantityRange, out noGasPhysicalQuantityRange);

                List<M_ILPQMonthlyGrouped> ilpqMGroupedItems = M_ILPQDB.SearchMonthly(constraints.Service, from, to, constraints.PhysicalQuantity, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.IsInstalledDevice, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass), filters.DeviceStatus, settings.MaxItems, UnitOfWork);

                foreach (var ilpqMGrouped in ilpqMGroupedItems)
                    items.Add(QuarterHourLoadProfileV1MappingHelper.MapMonthlyLoadProfileV1(constraints.Service, constraints.Version, ilpqMGrouped, searchDate, from, to, constraints.PhysicalQuantity, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DailyLoadProfileAggregatedV1 LoadDaily(DailyLoadProfileV1Constraints constraints, string supplyPointCode)
        {
            try
            {
                DailyLoadProfileAggregatedV1 item = null;

                DateTime searchDate = DateTime.Now;

                var from = new DateTime(constraints.Year, constraints.Month, 1);
                var to = new DateTime(constraints.Year, constraints.Month, DateTime.DaysInMonth(constraints.Year, constraints.Month));

                var filterSupplyPointCode = new TrnStringArrayFilter(supplyPointCode) { Mode = TrnFilterMode.Equal };

                List<M_ILPQDailyGrouped> ilpqDGroupedItems = M_ILPQDB.SearchDaily(constraints.Service, from, constraints.PhysicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, null, null, null, null, 0, UnitOfWork);

                if (ilpqDGroupedItems.Count > 0)
                    item = QuarterHourLoadProfileV1MappingHelper.MapDailyLoadProfileV1(constraints.Service, constraints.Version, ilpqDGroupedItems[0], searchDate, from, to, constraints.PhysicalQuantity, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DailyLoadProfileAggregatedV1> SearchDaily(DailyLoadProfileV1Constraints constraints, DailyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                DateTime searchDate = DateTime.Now;

                List<DailyLoadProfileAggregatedV1> items = new List<DailyLoadProfileAggregatedV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var from = new DateTime(constraints.Year, constraints.Month, 1);
                var to = new DateTime(constraints.Year, constraints.Month, DateTime.DaysInMonth(constraints.Year, constraints.Month));

                TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange;
                TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange;
                LoadProfileInfoV1MappingHelper.MapPhysicalQuantityRangeKindForAllService(constraints.Service, filters.ContractConditionPhysicalQuantityRange, out gasPhysicalQuantityRange, out noGasPhysicalQuantityRange);

                var ilpqDGroupedItems = M_ILPQDB.SearchDaily(constraints.Service, from, constraints.PhysicalQuantity, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.IsInstalledDevice, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, filters.Source,
                    WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass), filters.DeviceStatus, settings.MaxItems, UnitOfWork);

                foreach (var ilpqDGrouped in ilpqDGroupedItems)
                {
                    items.Add(QuarterHourLoadProfileV1MappingHelper.MapDailyLoadProfileV1(constraints.Service, constraints.Version, ilpqDGrouped, searchDate, from, to, constraints.PhysicalQuantity, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public HourlyLoadProfileAggregatedV1 LoadHourly(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, string supplyPointCode)
        {
            try
            {
                HourlyLoadProfileAggregatedV1 item = null;

                var filterSupplyPointCode = new TrnStringArrayFilter(supplyPointCode) { Mode = TrnFilterMode.Equal };

                if (version == 0)
                    item = LoadHourlyRaw(service, version, physicalQuantity, date, filterSupplyPointCode);
                else
                    item = LoadHourlyElaborated(service, version, physicalQuantity, date, filterSupplyPointCode);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private HourlyLoadProfileAggregatedV1 LoadHourlyRaw(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, TrnStringArrayFilter filterSupplyPointCode)
        {
            HourlyLoadProfileAggregatedV1 item = null;

            List<M_ILPQHourlyGrouped> ilpqHGroupedItems = M_ILPQDB.SearchHourly(service, date, date, physicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, null, null, 0, UnitOfWork);

            if (ilpqHGroupedItems.Count > 0)
                item = QuarterHourLoadProfileV1MappingHelper.MapHourlyLoadProfileV1(service, version, ilpqHGroupedItems[0], physicalQuantity, UnitOfWork.Context);

            return item;
        }

        private HourlyLoadProfileAggregatedV1 LoadHourlyElaborated(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, TrnStringArrayFilter filterSupplyPointCode)
        {
            HourlyLoadProfileAggregatedV1 item = null;

            List<M_ILPDEHourlyGrouped> ilpdeHGroupedItems = M_ILPDEDB.SearchHourly(service, version, date, date, physicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, 0, UnitOfWork);

            if (ilpdeHGroupedItems.Count > 0)
                item = QuarterHourLoadProfileV1MappingHelper.MapHourlyLoadProfileV1(service, version, ilpdeHGroupedItems[0], physicalQuantity, UnitOfWork.Context);

            return item;
        }

        public List<HourlyLoadProfileAggregatedV1> SearchHourly(HourlyLoadProfileV1Constraints constraints, HourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<HourlyLoadProfileAggregatedV1> items = new List<HourlyLoadProfileAggregatedV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange;
                TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange;
                LoadProfileInfoV1MappingHelper.MapPhysicalQuantityRangeKindForAllService(constraints.Service, filters.ContractConditionPhysicalQuantityRange, out gasPhysicalQuantityRange, out noGasPhysicalQuantityRange);

                DateTime from = new DateTime(constraints.YearFrom, constraints.MonthFrom, constraints.DayFrom);
                DateTime to = new DateTime(constraints.YearTo, constraints.MonthTo, constraints.DayTo);

                if (constraints.Version == 0)
                {
                    items = SearchHourlyRaw(constraints, from, to, keySinfo, gasPhysicalQuantityRange, noGasPhysicalQuantityRange, filters, settings);
                }
                else
                {
                    items = SearchHourlyElaborated(constraints, from, to, keySinfo, gasPhysicalQuantityRange, noGasPhysicalQuantityRange, filters, settings);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<HourlyLoadProfileAggregatedV1> SearchHourlyRaw(HourlyLoadProfileV1Constraints constraints, DateTime from, DateTime to, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, HourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = new List<HourlyLoadProfileAggregatedV1>();

            List<M_ILPQHourlyGrouped> ilpqHGroupedItems = M_ILPQDB.SearchHourly(constraints.Service, from, to, constraints.PhysicalQuantity, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.IsInstalledDevice, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, filters.Source, settings.MaxItems, UnitOfWork);

            foreach (var ilpqHGrouped in ilpqHGroupedItems)
            {
                items.Add(QuarterHourLoadProfileV1MappingHelper.MapHourlyLoadProfileV1(constraints.Service, constraints.Version, ilpqHGrouped, constraints.PhysicalQuantity, UnitOfWork.Context));
            }

            return items;
        }

        private List<HourlyLoadProfileAggregatedV1> SearchHourlyElaborated(HourlyLoadProfileV1Constraints constraints, DateTime from, DateTime to, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, HourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = new List<HourlyLoadProfileAggregatedV1>();

            List<M_ILPDEHourlyGrouped> ilpdeHGroupedItems = M_ILPDEDB.SearchHourly(constraints.Service, constraints.Version, from, to, constraints.PhysicalQuantity, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, settings.MaxItems, UnitOfWork);

            foreach (var ilpdeHGrouped in ilpdeHGroupedItems)
                items.Add(QuarterHourLoadProfileV1MappingHelper.MapHourlyLoadProfileV1(constraints.Service, constraints.Version, ilpdeHGrouped, constraints.PhysicalQuantity, UnitOfWork.Context));

            return items;
        }

        public List<RateStatistics> LoadRateStatistics(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime dateFrom, DateTime dateTo, string supplyPointCode)
        {
            try
            {
                var filterSupplyPointCode = new TrnStringArrayFilter(supplyPointCode) { Mode = TrnFilterMode.Equal };
                List<QuarterHourlyLoadProfileAggregatedV1> items = new List<QuarterHourlyLoadProfileAggregatedV1>();

                if (version == 0)
                {
                    var ilpqQHGroupedItems = M_ILPQDB.SearchQuarterHourly(service, dateFrom, dateTo, physicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, null, null, 0, UnitOfWork);
                    if (ilpqQHGroupedItems == null || ilpqQHGroupedItems.Count == 0)
                        return null;
                    foreach (var ilpqQHGrouped in ilpqQHGroupedItems)
                        items.Add(QuarterHourLoadProfileV1MappingHelper.MapQuarterHourlyLoadProfileV1(service, version, ilpqQHGrouped, physicalQuantity, UnitOfWork.Context));
                }
                else
                {
                    var ilpdeQHGroupedItems = M_ILPDEDB.SearchQuarterHourly(service, version, dateFrom, dateTo, physicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, 0, UnitOfWork);

                    if (ilpdeQHGroupedItems == null || ilpdeQHGroupedItems.Count == 0)
                        return null;

                    foreach (var ilpqQHGrouped in ilpdeQHGroupedItems)
                        items.Add(QuarterHourLoadProfileV1MappingHelper.MapQuarterHourlyLoadProfileV1(service, version, ilpqQHGrouped, physicalQuantity, UnitOfWork.Context));
                }

                Func<Dictionary<string, double>, string, Dictionary<string, double>> safeDict = (dict, key) =>
                {
                    if (!dict.ContainsKey(key))
                    {
                        dict.Add(key, 0);
                    }
                    return dict;
                };

                Func<TrnEnum<MdmLoadProfileValidity>, double?, double> safeValue = (validity, value) =>
                {
                    double result = 0;
                    if (validity != null && validity.Value.HasValue && validity.Value.Value != MdmLoadProfileValidity.Null)
                    {
                        result = value ?? (double)0;
                    }
                    return result;
                };

                Action<QuarterHourlyLoadProfileValueV1, Dictionary<string, double>> funcRateQuarter = (quarterLoadProfile, statByRates) =>
                {
                    safeDict(statByRates, quarterLoadProfile.Rate1)[quarterLoadProfile.Rate1] += safeValue(quarterLoadProfile.Validity1, quarterLoadProfile.Value1);
                    safeDict(statByRates, quarterLoadProfile.Rate2)[quarterLoadProfile.Rate2] += safeValue(quarterLoadProfile.Validity2, quarterLoadProfile.Value2);
                    safeDict(statByRates, quarterLoadProfile.Rate3)[quarterLoadProfile.Rate3] += safeValue(quarterLoadProfile.Validity3, quarterLoadProfile.Value3);
                    safeDict(statByRates, quarterLoadProfile.Rate4)[quarterLoadProfile.Rate4] += safeValue(quarterLoadProfile.Validity4, quarterLoadProfile.Value4);
                    safeDict(statByRates, quarterLoadProfile.Rate5)[quarterLoadProfile.Rate5] += safeValue(quarterLoadProfile.Validity5, quarterLoadProfile.Value5);
                    safeDict(statByRates, quarterLoadProfile.Rate6)[quarterLoadProfile.Rate6] += safeValue(quarterLoadProfile.Validity6, quarterLoadProfile.Value6);
                    safeDict(statByRates, quarterLoadProfile.Rate7)[quarterLoadProfile.Rate7] += safeValue(quarterLoadProfile.Validity7, quarterLoadProfile.Value7);
                    safeDict(statByRates, quarterLoadProfile.Rate8)[quarterLoadProfile.Rate8] += safeValue(quarterLoadProfile.Validity8, quarterLoadProfile.Value8);
                    safeDict(statByRates, quarterLoadProfile.Rate9)[quarterLoadProfile.Rate9] += safeValue(quarterLoadProfile.Validity9, quarterLoadProfile.Value9);
                    safeDict(statByRates, quarterLoadProfile.Rate10)[quarterLoadProfile.Rate10] += safeValue(quarterLoadProfile.Validity10, quarterLoadProfile.Value10);
                    safeDict(statByRates, quarterLoadProfile.Rate11)[quarterLoadProfile.Rate11] += safeValue(quarterLoadProfile.Validity11, quarterLoadProfile.Value11);
                    safeDict(statByRates, quarterLoadProfile.Rate12)[quarterLoadProfile.Rate12] += safeValue(quarterLoadProfile.Validity12, quarterLoadProfile.Value12);
                    safeDict(statByRates, quarterLoadProfile.Rate13)[quarterLoadProfile.Rate13] += safeValue(quarterLoadProfile.Validity13, quarterLoadProfile.Value13);
                    safeDict(statByRates, quarterLoadProfile.Rate14)[quarterLoadProfile.Rate14] += safeValue(quarterLoadProfile.Validity14, quarterLoadProfile.Value14);
                    safeDict(statByRates, quarterLoadProfile.Rate15)[quarterLoadProfile.Rate15] += safeValue(quarterLoadProfile.Validity15, quarterLoadProfile.Value15);
                    safeDict(statByRates, quarterLoadProfile.Rate16)[quarterLoadProfile.Rate16] += safeValue(quarterLoadProfile.Validity16, quarterLoadProfile.Value16);
                    safeDict(statByRates, quarterLoadProfile.Rate17)[quarterLoadProfile.Rate17] += safeValue(quarterLoadProfile.Validity17, quarterLoadProfile.Value17);
                    safeDict(statByRates, quarterLoadProfile.Rate18)[quarterLoadProfile.Rate18] += safeValue(quarterLoadProfile.Validity18, quarterLoadProfile.Value18);
                    safeDict(statByRates, quarterLoadProfile.Rate19)[quarterLoadProfile.Rate19] += safeValue(quarterLoadProfile.Validity19, quarterLoadProfile.Value19);
                    safeDict(statByRates, quarterLoadProfile.Rate20)[quarterLoadProfile.Rate20] += safeValue(quarterLoadProfile.Validity20, quarterLoadProfile.Value20);
                    safeDict(statByRates, quarterLoadProfile.Rate21)[quarterLoadProfile.Rate21] += safeValue(quarterLoadProfile.Validity21, quarterLoadProfile.Value21);
                    safeDict(statByRates, quarterLoadProfile.Rate22)[quarterLoadProfile.Rate22] += safeValue(quarterLoadProfile.Validity22, quarterLoadProfile.Value22);
                    safeDict(statByRates, quarterLoadProfile.Rate23)[quarterLoadProfile.Rate23] += safeValue(quarterLoadProfile.Validity23, quarterLoadProfile.Value23);
                    safeDict(statByRates, quarterLoadProfile.Rate24)[quarterLoadProfile.Rate24] += safeValue(quarterLoadProfile.Validity24, quarterLoadProfile.Value24);
                    if (quarterLoadProfile.Validity25.Value != MdmLoadProfileValidity.Null)
                    {
                        safeDict(statByRates, quarterLoadProfile.Rate25)[quarterLoadProfile.Rate25] += safeValue(quarterLoadProfile.Validity25, quarterLoadProfile.Value25);
                    }
                };

                List<RateStatistics> statistics = new List<RateStatistics>();

                foreach (QuarterHourlyLoadProfileAggregatedV1 element in items)
                {
                    Dictionary<string, double> statByRates = new Dictionary<string, double>();

                    funcRateQuarter(element.QuarterHourlyValue0015, statByRates);
                    funcRateQuarter(element.QuarterHourlyValue1530, statByRates);
                    funcRateQuarter(element.QuarterHourlyValue3045, statByRates);
                    funcRateQuarter(element.QuarterHourlyValue4500, statByRates);

                    foreach (var singleRate in statByRates)
                    {
                        statistics.Add(new RateStatistics() { Day = element.Date.Value.Day, Rate = singleRate.Key, Total = singleRate.Value });
                    }
                }

                return statistics;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public QuarterHourlyLoadProfileAggregatedV1 LoadQuarterHourly(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, string supplyPointCode)
        {
            try
            {
                QuarterHourlyLoadProfileAggregatedV1 item = null;

                var filterSupplyPointCode = new TrnStringArrayFilter(supplyPointCode) { Mode = TrnFilterMode.Equal };

                if (version == 0)
                    item = LoadQuarterHourlyRaw(service, version, physicalQuantity, date, filterSupplyPointCode);
                else
                    item = LoadQuarterHourlyElaborated(service, version, physicalQuantity, date, filterSupplyPointCode);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private QuarterHourlyLoadProfileAggregatedV1 LoadQuarterHourlyRaw(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, TrnStringArrayFilter filterSupplyPointCode)
        {
            List<M_ILPQQuarterHourlyGrouped> ilpqQHGroupedItems = M_ILPQDB.SearchQuarterHourly(service, date, date, physicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, null, null, 0, UnitOfWork);

            if (ilpqQHGroupedItems == null || ilpqQHGroupedItems.Count == 0)
                return null;

            var item = QuarterHourLoadProfileV1MappingHelper.MapQuarterHourlyLoadProfileV1(service, version, ilpqQHGroupedItems[0], physicalQuantity, UnitOfWork.Context);

            return item;
        }

        private QuarterHourlyLoadProfileAggregatedV1 LoadQuarterHourlyElaborated(MdmServiceKind service, uint version, MdmQuarterHourLoadProfileMeasureType physicalQuantity, DateTime date, TrnStringArrayFilter filterSupplyPointCode)
        {
            List<M_ILPDEQuarterHourlyGrouped> ilpdeQHGroupedItems = M_ILPDEDB.SearchQuarterHourly(service, version, date, date, physicalQuantity, null, null, filterSupplyPointCode, null, null, null, null, null, null, null, 0, UnitOfWork);

            if (ilpdeQHGroupedItems == null || ilpdeQHGroupedItems.Count == 0)
                return null;

            var item = QuarterHourLoadProfileV1MappingHelper.MapQuarterHourlyLoadProfileV1(service, version, ilpdeQHGroupedItems[0], physicalQuantity, UnitOfWork.Context);

            return item;
        }

        public List<QuarterHourlyLoadProfileAggregatedV1> SearchQuarterHourly(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<QuarterHourlyLoadProfileAggregatedV1> items = new List<QuarterHourlyLoadProfileAggregatedV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange;
                TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange;
                LoadProfileInfoV1MappingHelper.MapPhysicalQuantityRangeKindForAllService(constraints.Service, filters.ContractConditionPhysicalQuantityRange, out gasPhysicalQuantityRange, out noGasPhysicalQuantityRange);

                DateTime from = new DateTime(constraints.YearFrom, constraints.MonthFrom, constraints.DayFrom);
                DateTime to = new DateTime(constraints.YearTo, constraints.MonthTo, constraints.DayTo);

                if (constraints.Version == 0)
                {
                    items = SearchQuarterHourlyRaw(constraints, from, to, keySinfo, gasPhysicalQuantityRange, noGasPhysicalQuantityRange, filters, settings);
                }
                else
                {
                    items = SearchQuarterHourlyElaborated(constraints, from, to, keySinfo, gasPhysicalQuantityRange, noGasPhysicalQuantityRange, filters, settings);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<QuarterHourlyLoadProfileAggregatedV1> SearchQuarterHourlyRaw(QuarterHourlyLoadProfileV1Constraints constraints, DateTime from, DateTime to, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = new List<QuarterHourlyLoadProfileAggregatedV1>();

            List<M_ILPQQuarterHourlyGrouped> ilpqQHGroupedItems = M_ILPQDB.SearchQuarterHourly(constraints.Service, from, to, constraints.PhysicalQuantity, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.IsInstalledDevice, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, filters.Source, settings.MaxItems, UnitOfWork);

            foreach (var ilpqQHGrouped in ilpqQHGroupedItems)
                items.Add(QuarterHourLoadProfileV1MappingHelper.MapQuarterHourlyLoadProfileV1(constraints.Service, constraints.Version, ilpqQHGrouped, constraints.PhysicalQuantity, UnitOfWork.Context));

            return items;
        }

        private List<QuarterHourlyLoadProfileAggregatedV1> SearchQuarterHourlyElaborated(QuarterHourlyLoadProfileV1Constraints constraints, DateTime from, DateTime to, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange, TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange, QuarterHourlyLoadProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            var items = new List<QuarterHourlyLoadProfileAggregatedV1>();

            List<M_ILPDEQuarterHourlyGrouped> ilpdeQHGroupedItems = M_ILPDEDB.SearchQuarterHourly(constraints.Service, constraints.Version, from, to, constraints.PhysicalQuantity, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, settings.MaxItems, UnitOfWork);

            foreach (var ilpqQHGrouped in ilpdeQHGroupedItems)
                items.Add(QuarterHourLoadProfileV1MappingHelper.MapQuarterHourlyLoadProfileV1(constraints.Service, constraints.Version, ilpqQHGrouped, constraints.PhysicalQuantity, UnitOfWork.Context));

            return items;
        }
        public int MarkForPrevalidationBase(long marker, int maxItems)
        {
            try
            {
                return M_ILPQPDB.MarkItems(MdmLoadProfileStatus.New, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void PerformPrevalidationBase(long marker)
        {
            try
            {
                M_ILPQPDB.PerformPreValidationBase(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForInsertIntoReportingTable(long marker, int maxItems)
        {
            try
            {
                return M_ILPQPDB.MarkItems(MdmLoadProfileStatus.Validated, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void InsertIntoReportingTable(long marker)
        {
            try
            {
                M_ILPQPDB.InsertIntoReportingTable(marker, null, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public int MarkForInsertIntoExportingTable(long marker, int maxItems)
        {
            try
            {
                return M_ILPQPDB.MarkItems(MdmLoadProfileStatus.ImportedIntoReportingTable, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public int MarkForInsertIntoExportingTableOnlyExportMcdm(long marker, int maxItems)
        {
            try
            {
                return M_ILPQPDB.MarkItems(MdmLoadProfileStatus.OnlyExportTableForMcdm, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public int MarkForInsertIntoExportingTableOnlyExportMdmm(long marker, int maxItems)
        {
            try
            {
                return M_ILPQPDB.MarkItems(MdmLoadProfileStatus.OnlyExportTableForMdmm, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void InsertIntoExportingTable(long marker, int cutOffMinutesThresholdForExport, uint monthsBackward)
        {
            try
            {
                M_ILPQPDB.InsertIntoExportTableMcdm(marker, MdmLoadProfileStatus.ImportedIntoReportingTable, MdmLoadProfileStatus.ImportedIntoExportTable, cutOffMinutesThresholdForExport, UnitOfWork);
                M_ILPQPDB.InsertIntoExportTableMdmm(marker, MdmLoadProfileStatus.ImportedIntoReportingTable, monthsBackward, UnitOfWork);
                M_ILPQPDB.ChangeStatusAndLog(marker, MdmLoadProfileStatus.ImportedIntoReportingTable, MdmLoadProfileStatus.ImportedIntoExportTable, true, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void InsertIntoExportingTableOnlyExportMcdm(long marker, int cutOffMinutesThresholdForExport)
        {
            try
            {
                M_ILPQPDB.InsertIntoExportTableMcdm(marker, MdmLoadProfileStatus.OnlyExportTableForMcdm, MdmLoadProfileStatus.FinalStatus, cutOffMinutesThresholdForExport, UnitOfWork);

                M_ILPQPDB.DeleteAndLog(marker, MdmLoadProfileStatus.OnlyExportTableForMcdm, MdmLoadProfileStatus.FinalStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public void InsertIntoExportingTableOnlyExportMdmm(long marker, uint monthsBackward)
        {
            try
            {
                M_ILPQPDB.InsertIntoExportTableMdmm(marker, MdmLoadProfileStatus.OnlyExportTableForMdmm, monthsBackward, UnitOfWork);

                M_ILPQPDB.DeleteAndLog(marker, MdmLoadProfileStatus.OnlyExportTableForMdmm, MdmLoadProfileStatus.FinalStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForFinalizeProcessedItems(long marker, int maxItems)
        {
            try
            {
                return M_ILPQPDB.MarkItems(MdmLoadProfileStatus.ImportedIntoExportTable, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn)
        {
            try
            {
                int affectedItems = M_ILPQPDB.InsertIntoProcessingForAlarms(marker, enabledServicesByIdn, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeProcessedItemsForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn)
        {
            try
            {
                M_ILPQPDB.DeleteAndLog(marker, MdmLoadProfileStatus.ImportedIntoExportTable, MdmLoadProfileStatus.ProcessedForAlarmsGeneration, UnitOfWork, enabledServicesByIdn);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void FinalizeProcessedItems(long marker)
        {
            try
            {
                M_ILPQPDB.DeleteAndLog(marker, MdmLoadProfileStatus.ImportedIntoExportTable, MdmLoadProfileStatus.FinalStatus, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForDeleteProcessedItems(long marker, int maxItems)
        {
            try
            {
                return M_ILPQPDB.MarkItems(MdmLoadProfileStatus.FinalStatus, marker, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteProcessedItems(long marker)
        {
            try
            {
                int affectedItems = M_ILPQPDB.Delete(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ProcessingHistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_ILPQPHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ExportHistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_ILPQTHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int RejectedHistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_ILPQRDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private static List<string> GetCompanyInternalIdItems(List<string> companyIdItems, ITrnUnitOfWork uow)
        {
            List<string> companyInternalIdItems = new List<string>();

            companyIdItems.ForEach(x =>
            {
                string internalId = CompanyV1MappingHelper.MapToInternalId(x, uow.Context);
                companyInternalIdItems.Add(internalId);
            });

            return companyInternalIdItems;
        }

        public int UnmarkProcessingAndExportingForCleanup(long cleanupMarker)
        {
            try
            {
                int affectedItems = M_ILPQPDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                affectedItems += M_ILPQTDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkRejectedForCleanup(long cleanupMarker)
        {
            try
            {
                int affectedItems = M_ELPQRDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForImportMobileRejectedData(long marker, int maxItems)
        {
            try
            {
                int affectedItems = M_ELPQRDB.MarkMobileItemsToVerify(marker, maxItems, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int TryImportMobileRejectedData(long marker, int maxItems)
        {
            try
            {
                List<M_ELPQRaw> items = M_ELPQRDB.GetRecognizedItemsForProcessing(marker, UnitOfWork);
                var procItems = new List<M_ILPQP>();

                if (!items.IsNullOrEmpty())
                {
                    foreach (var item in items)
                    {
                        var procItem = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(item, UnitOfWork.Context);
                        procItems.Add(procItem);
                    }

                    M_ILPQPDB.BulkInsert(procItems, UnitOfWork);

                    M_ELPQRDB.DeleteVerifiedImported(items.Select(rejItem => rejItem.ID), marker, UnitOfWork);
                }

                return procItems.Count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateVerificationDateAndUnmark(long marker)
        {
            try
            {
                int affectedItems = M_ELPQRDB.UpdateVerificationDateAndUnmark(marker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}