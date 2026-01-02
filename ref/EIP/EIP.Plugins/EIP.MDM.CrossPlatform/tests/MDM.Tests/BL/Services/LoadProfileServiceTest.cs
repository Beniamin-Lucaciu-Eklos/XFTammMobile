using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVET;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMS;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MTM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HourlyLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class LoadProfileServiceTest : MdmNonParallelTester
    {
        private const int MAX_ITEMS = 99999;

        private ILoadProfileV1Service BuildLoadProfileV1Service(IMdmUnitOfWork uow)
        {
            var repo = new LoadProfileV1DbRepository() { UnitOfWork = uow };
            var service = new LoadProfileV1Service(repo) { UnitOfWork = uow };
            return service;
        }

        private ILoadProfileRejectedV1Service BuildLoadProfileRejectedV1Service(IMdmUnitOfWork uow)
        {
            var repo = new LoadProfileRejectedV1DbRepository() { UnitOfWork = uow };
            var service = new LoadProfileRejectedV1Service(repo) { UnitOfWork = uow };
            return service;
        }

        private IMonthlyLoadProfileV1Service BuildMonthlyLoadProfileV1Service(IMdmUnitOfWork uow)
        {
            var repo = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
            var service = new MonthlyLoadProfileV1Service(repo) { UnitOfWork = uow };
            return service;
        }

        private IDailyLoadProfileV1Service BuildDailyLoadProfileV1Service(IMdmUnitOfWork uow)
        {
            var repo = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
            var service = new DailyLoadProfileV1Service(repo) { UnitOfWork = uow };
            return service;
        }

        private IHourlyLoadProfileV1Service BuildHourlyLoadProfileV1Service(IMdmUnitOfWork uow)
        {
            var repo = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
            var repoHourlyLoadPofileRawData = new HourlyLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
            var repoUnknownHourlyLoadProfileExport = new UnknownHourlyLoadProfileExportV1DbRepository { UnitOfWork = uow };
            var service = new HourlyLoadProfileV1Service(repo, repoHourlyLoadPofileRawData, repoUnknownHourlyLoadProfileExport) { UnitOfWork = uow };
            return service;
        }

        private IQuarterHourLoadProfileV1Service BuildQuarterHourLoadProfileV1Service(IQuarterHourLoadProfileV1UnitOfWork uow)
        {
            var repository = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
            var repositoryBuf = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };

            var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
            var mockMdmm = new Mock<IQuarterHourLoadProfileV1MdmMRepository>();
            mockMdmm.Setup(s => s.SendQuarterHourLoadProfilesAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<InternalQuarterHourLoadProfileV1>>(), It.IsAny<CancellationToken>())).Returns(It.IsAny<Task<TrnHttpClientOutcome<OutcomeImportDailyReading>>>());

            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var service = new QuarterHourLoadProfileV1Service(repository, repositoryBuf, mockMdmm.Object, repoExportQuarterHour, repoCompanySettings) { UnitOfWork = uow };
            return service;
        }

        private static void ParseDate(ref DateTime? from, ref DateTime? to, string dateFromStr, string dateToStr)
        {
            DateTime ret;

            if (DateTime.TryParseExact(dateFromStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ret))
                from = ret;

            if (DateTime.TryParseExact(dateToStr, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ret))
                to = ret;

            if (!(from.HasValue && to.HasValue && from.Value <= to.Value))
                throw new OperationCanceledException($"Invalid range calculated with {dateFromStr} and {dateToStr}");
        }

        private const MdmQuarterHourLoadProfileMeasureType activeEnergyImport = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;
        private const string filterSupplyPointCodeOk = "{\"supplyPointCode\":{\"value\":[\"" + SampleORM.SampleCODUTE + "\"],\"mode\":\"Equal\"}}";
        private const string filterSupplyPointCodeNo = "{\"supplyPointCode\":{\"value\":[\"X" + SampleORM.SampleCODUTE + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceSerialNumberOk = "{\"deviceSerialNumber\":{\"value\":[\"" + SampleORM.SampleCODMSE + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceSerialNumberNo = "{\"deviceSerialNumber\":{\"value\":[\"X" + SampleORM.SampleCODMSE + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceBrandOk = "{\"deviceBrand\":{\"value\":[\"" + SampleORM.SampleMAM + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceBrandNo = "{\"deviceBrand\":{\"value\":[\"X" + SampleORM.SampleMAM + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceModelOk = "{\"deviceModel\":{\"value\":[\"" + SampleORM.SampleMOM + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceModelNo = "{\"deviceModel\":{\"value\":[\"X" + SampleORM.SampleMOM + "\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceHesProtocolOk = "{\"deviceHesProtocolCode\":{\"value\":[\"SIEMENS\"],\"mode\":\"Equal\"}}";
        private const string filterDeviceHesProtocolNo = "{\"deviceHesProtocolCode\":{\"value\":[\"XSIEMENS\"],\"mode\":\"Equal\"}}";
        private const string filterProgramming2GDateOk = "{\"programming2GDate\":{\"value\":\"2020-01-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterProgramming2GDateNo = "{\"programming2GDate\":{\"value\":\"2020-12-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterCommissioning2GDateOk = "{\"commissioning2GDate\":{\"value\":\"2020-01-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterCommissioning2GDateNo = "{\"commissioning2GDate\":{\"value\":\"2020-12-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterPhysicalDeliveryPointsCategoryOk = "{\"physicalDeliveryPointsCategory\":{\"value\":[\"ElectricCabinMeasure\"],\"mode\":\"Equal\"}}";
        private const string filterPhysicalDeliveryPointsCategoryNo = "{\"physicalDeliveryPointsCategory\":{\"value\":[\"ElectricChargingStation\"],\"mode\":\"Equal\"}}";

        private const string filterPhysicalDeliveryPointsCategoryGas = "{\"physicalDeliveryPointsCategory\":{\"value\":[\"GasOutputInterconnection\"],\"mode\":\"Equal\"}}";

        private const string filterTammAcquisitionDateOk = "{\"tammAcquisitionDate\":{\"value\":\"2020-11-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterTammAcquisitionDateNo = "{\"tammAcquisitionDate\":{\"value\":\"2020-12-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterDcAcquisitionDateOk = "{\"dcAcquisitionDate\":{\"value\":\"2020-11-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterDcAcquisitionDateNo = "{\"dcAcquisitionDate\":{\"value\":\"2020-12-01T00:00:00+01:00\",\"mode\":\"GreaterOrEqual\"}}";
        private const string filterPrevalidationResultOk = "{\"prevalidationResult\":{\"value\":[\"Ok\"],\"mode\":\"Equal\"}}";
        private const string filterPrevalidationResultNo = "{\"prevalidationResult\":{\"value\":[\"Ko\"],\"mode\":\"Equal\"}}";
        private const string filterProgressPercentageOk = "{\"progressPercentage\":{\"value\":100,\"mode\":\"Equal\"}}";
        private const string filterProgressPercentageNo = "{\"progressPercentage\":{\"value\":90,\"mode\":\"Equal\"}}";
        private const string filterAvailablePowerOk = "{\"availablePower\":{\"value\":10,\"mode\":\"Equal\"}}";
        private const string filterAvailablePowerNo = "{\"availablePower\":{\"value\":100,\"mode\":\"Equal\"}}";
        private const string filterIsSupplyActiveOk = "{\"isSupplyActive\":{\"value\":true,\"mode\":\"Equal\"}}";
        private const string filterIsSupplyActiveNo = "{\"isSupplyActive\":{\"value\":false,\"mode\":\"Equal\"}}";
        private const string filterReadingIntervalOk = "{\"readingInterval\":{\"value\":[\"Band\"],\"mode\":\"Equal\"}}";
        private const string filterReadingIntervalNo = "{\"readingInterval\":{\"value\":[\"Hourly\"],\"mode\":\"Equal\"}}";
        private const string filterEletricContractConditionPhysicalQuantityRangeOk = "{\"contractConditionPhysicalQuantityRange\":{\"value\":[\"Low\"],\"mode\":\"Equal\"}}";
        private const string filterEletricContractConditionPhysicalQuantityRangeNo = "{\"contractConditionPhysicalQuantityRange\":{\"value\":[\"Medium\"],\"mode\":\"Equal\"}}";
        private const string filterSourceOk = "{\"source\":{\"value\":[\"Hes\"],\"mode\":\"Equal\"}}";
        private const string filterSourceNo = "{\"source\":{\"value\":[\"Import\"],\"mode\":\"Equal\"}}";
        private const string filterPhysicalQuantityCodeActiveEnergyImport = "{\"physicalQuantityCode\":{\"value\":[\"Active_Energy_Import\"],\"mode\":\"Equal\"}}";
        private const string filterPhysicalQuantityCodeActiveEnergyExport = "{\"physicalQuantityCode\":{\"value\":[\"Active_Energy_Export\"],\"mode\":\"Equal\"}}";

        [Theory()]

        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", false, false, null, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", false, true, null, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, false, null, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, null, null, true, null)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, null, true, null)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterSupplyPointCodeOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterSupplyPointCodeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterDeviceSerialNumberOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterDeviceSerialNumberNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterDeviceHesProtocolOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterDeviceHesProtocolNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterProgramming2GDateOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterProgramming2GDateNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterCommissioning2GDateOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterCommissioning2GDateNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterPhysicalDeliveryPointsCategoryOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterPhysicalDeliveryPointsCategoryNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterAvailablePowerOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterAvailablePowerNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterIsSupplyActiveOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterIsSupplyActiveNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterReadingIntervalOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterReadingIntervalNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterTammAcquisitionDateOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterTammAcquisitionDateNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterDcAcquisitionDateOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterDcAcquisitionDateNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterPrevalidationResultOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterPrevalidationResultNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterProgressPercentageOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterProgressPercentageNo, true, 0)]
        public void LoadProfileServiceLoadVersionedTest_SearchForApi(MdmServiceKind serviceKind, uint version, string calDtgFrom, string calDtgTo, string milpqDtg, bool validPPR, bool meterInstalled, MdmQuarterHourLoadProfileMeasureType? typq, string jsonfilter, bool foundItem, int? nFoundItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        string idn = SampleORM.SampleIDN;

                        DateTime? dateFrom = null;
                        DateTime? dateTo = null;
                        ParseDate(ref dateFrom, ref dateTo, calDtgFrom, calDtgTo);

                        CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, dateFrom.Value, dateTo.Value);

                        var service = BuildLoadProfileV1Service(uow);

                        var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var constraints = new VersionedLoadProfileInfoV1Constraints() { Service = serviceKind, Version = version };

                        VersionedLoadProfileInfoV1Filters filters = null;
                        if (jsonfilter.IsNullOrEmpty())
                            filters = new VersionedLoadProfileInfoV1Filters();
                        else
                            filters = jsonfilter.DeserializeJson<VersionedLoadProfileInfoV1Filters>(uow.Context);

                        filters.CompanyId = new TrnStringArrayFilter(companyId);
                        filters.Timestamp = new TrnDateTimeFilter() { Mode = TrnFilterMode.Between, FromValue = dateFrom.Value, ToValue = dateTo.Value };
                        if (typq.HasValue)
                            filters.PhysicalQuantityCode = new TrnStringArrayFilter(typq.Value.ToString());

                        var settings = new TrnSearchSettingsV1();

                        if (constraints.Version > 0)
                        {
                            var exService = Assert.Throws<TrnWrongParameterException>(() => service.SearchForApi(constraints, filters, settings));
                        }
                        else
                        {
                            var outcome = service.SearchForApi(constraints, filters, settings);

                            Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                            if (!foundItem)
                                Assert.True(outcome.Data.Count == 0);

                            if (foundItem && !nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count >= 1);

                            if (foundItem && nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count == nFoundItem.Value);
                        }

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory()]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201107", "202011010000", true, true, filterPhysicalQuantityCodeActiveEnergyImport, true, null)]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201107", "202011010000", true, true, filterPhysicalQuantityCodeActiveEnergyExport, false, null)]
        public void LoadProfileServiceLoadVersionedTest_SearchChartForApi(MdmServiceKind serviceKind, uint version, string calDtgFrom, string calDtgTo, string milpqDtg, bool validPPR, bool meterInstalled, string jsonfilter, bool foundItem, int? nFoundItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        string idn = SampleORM.SampleIDN;

                        DateTime? dateFrom = null;
                        DateTime? dateTo = null;
                        ParseDate(ref dateFrom, ref dateTo, calDtgFrom, calDtgTo);

                        CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, dateFrom.Value, dateTo.Value);

                        var service = BuildLoadProfileV1Service(uow);

                        var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var constraints = new VersionedLoadProfileInfoV1Constraints() { Service = serviceKind, Version = version };

                        VersionedLoadProfileChartV1Filters filters = null;
                        if (jsonfilter.IsNullOrEmpty())
                            filters = new VersionedLoadProfileChartV1Filters();
                        else
                            filters = jsonfilter.DeserializeJson<VersionedLoadProfileChartV1Filters>(uow.Context);

                        filters.CompanyId = new TrnStringArrayFilter(companyId);
                        filters.Timestamp = new TrnDateTimeFilter() { Mode = TrnFilterMode.Between, FromValue = dateFrom.Value, ToValue = dateTo.Value };

                        var settings = new TrnSearchSettingsV1();

                        var outcome = service.SearchChartForApi(constraints, filters, settings);

                        Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                        var firstChartData = outcome.Data.ConvertTo<List<VersionedLoadProfileChartV1>>().First();

                        if (!foundItem)
                            Assert.True(firstChartData.Series6 == 1);

                        if (foundItem && !nFoundItem.HasValue)
                            Assert.True(firstChartData.Series1 == 1);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory()]
        //[InlineData(MdmServiceKind.Electric, 1, MdmLoadProfileGranularity.Hourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        //[InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.Hourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, false, null, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, null, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 2020, 11, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeNo, true, 0)]
        public void MonthlyLoadProfileV1ServiceTest_SearchForApi(MdmServiceKind serviceKind, uint version, MdmLoadProfileGranularity granularity, int yearFrom, int yearTo, int monthFrom, int monthTo, MdmQuarterHourLoadProfileMeasureType typq, string milpqDtg, bool validPPR, bool meterInstalled, string jsonfilter, bool foundItem, int? nFoundItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        string idn = SampleORM.SampleIDN;

                        DateTime dateFrom = new DateTime(yearFrom, monthFrom, 1);
                        DateTime dateTo = new DateTime(yearTo, monthTo, DateTime.DaysInMonth(yearTo, monthTo));

                        CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, dateFrom, dateTo);

                        var service = BuildMonthlyLoadProfileV1Service(uow);

                        var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var constraints = new MonthlyLoadProfileV1Constraints()
                        {
                            Service = serviceKind,
                            Version = version,
                            Granularity = granularity,
                            PhysicalQuantity = typq,
                            YearFrom = yearFrom,
                            YearTo = yearTo,
                            MonthFrom = monthFrom,
                            MonthTo = monthTo,
                        };

                        MonthlyLoadProfileV1Filters filters = null;
                        if (jsonfilter.IsNullOrEmpty())
                            filters = new MonthlyLoadProfileV1Filters();
                        else
                            filters = jsonfilter.DeserializeJson<MonthlyLoadProfileV1Filters>(uow.Context);

                        filters.CompanyId = new TrnStringArrayFilter(companyId);

                        if (meterInstalled)
                            filters.IsInstalledDevice = new TrnBooleanFilter(true);

                        var settings = new TrnSearchSettingsV1();

                        if (constraints.Version > 0 &&
                            constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                        {
                            var exService = Assert.Throws<TrnWrongParameterException>(() => service.SearchForApi(constraints, filters, settings));
                        }
                        else
                        {
                            var outcome = service.SearchForApi(constraints, filters, settings);

                            Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                            if (!foundItem)
                                Assert.True(outcome.Data.Count == 0);

                            if (foundItem && !nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count >= 1);

                            if (foundItem && nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count == nFoundItem.Value);
                        }

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory()]
        //[InlineData(MdmServiceKind.Electric, 1, MdmLoadProfileGranularity.Hourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        //[InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.Hourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, false, null, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, null, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceOk, true, 1)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceNo, true, 0)]
        public void DailyLoadProfileV1ServiceTest_SearchForApi(MdmServiceKind serviceKind, uint version, MdmLoadProfileGranularity granularity, int year, int month, MdmQuarterHourLoadProfileMeasureType typq, string milpqDtg, bool validPPR, bool meterInstalled, string jsonfilter, bool foundItem, int? nFoundItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_ILPQ");

                        string idn = SampleORM.SampleIDN;

                        DateTime date = new DateTime(year, month, 1);

                        CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, date, date);

                        var service = BuildDailyLoadProfileV1Service(uow);

                        var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var constraints = new DailyLoadProfileV1Constraints()
                        {
                            Service = serviceKind,
                            Version = version,
                            Granularity = granularity,
                            PhysicalQuantity = typq,
                            Year = year,
                            Month = month,
                        };

                        DailyLoadProfileV1Filters filters = null;
                        if (jsonfilter.IsNullOrEmpty())
                            filters = new DailyLoadProfileV1Filters();
                        else
                            filters = jsonfilter.DeserializeJson<DailyLoadProfileV1Filters>(uow.Context);

                        filters.CompanyId = new TrnStringArrayFilter(companyId);

                        if (meterInstalled)
                            filters.IsInstalledDevice = new TrnBooleanFilter(true);

                        var settings = new TrnSearchSettingsV1();

                        if (constraints.Version > 0 &&
                            constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                        {
                            var exService = Assert.Throws<TrnWrongParameterException>(() => service.SearchForApi(constraints, filters, settings));
                        }
                        else
                        {
                            var outcome = service.SearchForApi(constraints, filters, settings);

                            Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                            if (!foundItem)
                                Assert.True(outcome.Data.Count == 0);

                            if (foundItem && !nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count >= 1);

                            if (foundItem && nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count == nFoundItem.Value);
                        }

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory()]
        //[InlineData(MdmServiceKind.Electric, 1, MdmLoadProfileGranularity.Hourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        //[InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.Hourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, false, null, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, null, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceNo, true, 30)]
        public void HourlyLoadProfileV1ServiceTest_SearchForApi(MdmServiceKind serviceKind, uint version, MdmLoadProfileGranularity granularity, int year, int month, MdmQuarterHourLoadProfileMeasureType typq, string milpqDtg, bool validPPR, bool meterInstalled, string jsonfilter, bool foundItem, int? nFoundItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        string idn = SampleORM.SampleIDN;

                        DateTime date = new DateTime(year, month, 1);

                        CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, date, date);

                        var service = BuildHourlyLoadProfileV1Service(uow);

                        var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var constraints = new HourlyLoadProfileV1Constraints()
                        {
                            Service = serviceKind,
                            Version = version,
                            Granularity = granularity,
                            PhysicalQuantity = typq,
                            YearFrom = year,
                            MonthFrom = month,
                            DayFrom = 1,
                            YearTo = year,
                            MonthTo = month,
                            DayTo = DateTime.DaysInMonth(year, month),
                        };

                        HourlyLoadProfileV1Filters filters = null;
                        if (jsonfilter.IsNullOrEmpty())
                            filters = new HourlyLoadProfileV1Filters();
                        else
                            filters = jsonfilter.DeserializeJson<HourlyLoadProfileV1Filters>(uow.Context);

                        filters.CompanyId = new TrnStringArrayFilter(companyId);

                        if (meterInstalled)
                            filters.IsInstalledDevice = new TrnBooleanFilter(true);

                        var settings = new TrnSearchSettingsV1();

                        if (constraints.Version > 0 &&
                            constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                        {
                            if (constraints.Version > 0)
                            {
                                Assert.True(true);
                            }
                            else
                            {
                                var exService = Assert.Throws<TrnWrongParameterException>(() => service.SearchForApi(constraints, filters, settings));
                            }
                        }
                        else
                        {
                            var outcome = service.SearchForApi(constraints, filters, settings);

                            Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                            if (!foundItem)
                                Assert.True(outcome.Data.Count == 0);

                            if (foundItem && !nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count >= 1);

                            if (foundItem && nFoundItem.HasValue)
                                Assert.True(outcome.Data.Count == nFoundItem.Value);
                        }

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory()]
        //[InlineData(MdmServiceKind.Electric, 1, MdmLoadProfileGranularity.Hourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        //[InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.Hourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false, null)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, false, null, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, null, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeNo, true, 0)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceOk, true, 30)]
        [InlineData(MdmServiceKind.Electric, 0, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceNo, true, 30)]
        public void QuarterHourlyLoadProfileV1ServiceTest_SearchForApi(MdmServiceKind serviceKind, uint version, MdmLoadProfileGranularity granularity, int year, int month, MdmQuarterHourLoadProfileMeasureType typq, string milpqDtg, bool validPPR, bool meterInstalled, string jsonfilter, bool foundItem, int? nFoundItem)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_IREA");

                    string idn = SampleORM.SampleIDN;

                    DateTime date = new DateTime(year, month, 1);

                    CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, date, date);

                    var service = BuildQuarterHourLoadProfileV1Service(uow);

                    var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var constraints = new QuarterHourlyLoadProfileV1Constraints()
                    {
                        Service = serviceKind,
                        Version = version,
                        Granularity = granularity,
                        PhysicalQuantity = typq,
                        YearFrom = year,
                        MonthFrom = month,
                        DayFrom = 1,
                        YearTo = year,
                        MonthTo = month,
                        DayTo = DateTime.DaysInMonth(year, month),
                    };

                    QuarterHourlyLoadProfileV1Filters filters = null;
                    if (jsonfilter.IsNullOrEmpty())
                        filters = new QuarterHourlyLoadProfileV1Filters();
                    else
                        filters = jsonfilter.DeserializeJson<QuarterHourlyLoadProfileV1Filters>(uow.Context);

                    filters.CompanyId = new TrnStringArrayFilter(companyId);

                    if (meterInstalled)
                        filters.IsInstalledDevice = new TrnBooleanFilter(true);

                    var settings = new TrnSearchSettingsV1();

                    if (constraints.Version > 0 &&
                        constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                    {
                        if (constraints.Version > 0)
                        {
                            Assert.True(true);
                        }
                        else
                        {
                            var exService = Assert.Throws<TrnWrongParameterException>(() => service.SearchForApi(constraints, filters, settings));
                        }
                    }
                    else
                    {
                        var outcome = service.SearchForApi(constraints, filters, settings);

                        Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                        if (!foundItem)
                            Assert.True(outcome.Data.Count == 0);

                        if (foundItem && !nFoundItem.HasValue)
                            Assert.True(outcome.Data.Count >= 1);

                        if (foundItem && nFoundItem.HasValue)
                            Assert.True(outcome.Data.Count == nFoundItem.Value);
                    }

                    inTransaction.Cancel = true;
                },
            afterCommit => { },
            afterRollbackByError =>
            {
                Assert.True(false, afterRollbackByError.Exception.Message);
            });
            }
        }

        [Theory()]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", false, false, null, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, false, null, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, null, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeOk, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSupplyPointCodeNo, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberOk, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceSerialNumberNo, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandOk, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceBrandNo, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelOk, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceModelNo, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolOk, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterDeviceHesProtocolNo, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeOk, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterEletricContractConditionPhysicalQuantityRangeNo, false)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceOk, true)]
        [InlineData(MdmServiceKind.Electric, MdmLoadProfileGranularity.QuarterHourly, 2020, 11, activeEnergyImport, "202011110000", true, true, filterSourceNo, false)]
        public void LoadPofileRejectedV1ServiceTest_SearchForApi(MdmServiceKind serviceKind, MdmLoadProfileGranularity granularity, int year, int month, MdmQuarterHourLoadProfileMeasureType typq, string milpqDtg, bool validPPR, bool meterInstalled, string jsonfilter, bool foundItem)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_IREA");

                    string idn = SampleORM.SampleIDN;

                    DateTime date = new DateTime(year, month, 1);

                    CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, date, date, false, false, true);

                    var service = BuildLoadProfileRejectedV1Service(uow);

                    var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var constraints = new LoadProfileRejectedV1Constraints()
                    {
                        Service = serviceKind,
                        Granularity = granularity,
                        PhysicalQuantity = typq,
                        Year = year,
                        Month = month,
                    };

                    LoadProfileRejectedV1Filters filters = null;
                    if (jsonfilter.IsNullOrEmpty())
                        filters = new LoadProfileRejectedV1Filters();
                    else
                        filters = jsonfilter.DeserializeJson<LoadProfileRejectedV1Filters>(uow.Context);

                    filters.CompanyId = new TrnStringArrayFilter(companyId);

                    if (meterInstalled)
                        filters.IsInstalledDevice = new TrnBooleanFilter(true);

                    var settings = new TrnSearchSettingsV1();

                    if (constraints.Granularity == MdmLoadProfileGranularity.Hourly)
                    {
                        var exService = Assert.Throws<TrnWrongParameterException>(() => service.SearchForApi(constraints, filters, settings));
                    }
                    else
                    {
                        var outcome = service.SearchForApi(constraints, filters, settings);

                        Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                        if (!foundItem)
                            Assert.True(outcome.Data.Count == 0);

                        if (foundItem)
                            Assert.True(outcome.Data.Count >= 1);
                    }

                    inTransaction.Cancel = true;
                },
            afterCommit => { },
            afterRollbackByError =>
            {
                Assert.True(false, afterRollbackByError.Exception.Message);
            });
            }
        }

        private static Tuple<string, string, string, string, string> CreateDataForTestIntoDB(IMdmUnitOfWork uow, string idn, MdmServiceKind serviceKind, string milpqDtg, bool validPPR, bool meterInstalled, DateTime dateFrom, DateTime dateTo, bool createM_IREA = true, bool createM_ILPQ = true, bool createM_ILPQR = false)
        {
            string codute = SampleORM.SampleCODUTE;
            string codmse = SampleORM.SampleCODMSE;
            string key3 = "001";
            string key4 = "0001";
            string key6 = "000001";

            string mseDmon = meterInstalled ? $"{dateFrom.Year}0101" : $"{dateFrom.Year - 1}0101";
            string mseDmof = meterInstalled ? "99999999" : $"{dateFrom.Year - 1}1231";
            string uteDtpms = meterInstalled ? $"{dateFrom.Year}0101" : $"{dateFrom.Year - 1}0101";
            string mmuDtpl2g = meterInstalled ? $"{dateFrom.Year}0101" : $"{dateFrom.Year - 1}0101";
            string utcAmin = meterInstalled ? $"{dateFrom.Year}01" : $"{dateFrom.Year - 1}01";
            string utcAmen = meterInstalled ? "999999" : $"{dateFrom.Year - 1}12";

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            qb.Append($@"
                            insert into SINFO (IDN) values ('{idn}');
                            insert into UTE (IDN, KUT, KS, CODUTE, KPP, DTPMS, XMB) values ('{idn}', '{key6}', '{serviceKind.GetDbValue()}', '{codute}', '{key3}', '{uteDtpms}', '{MdmPhysicalQuantityRangeKind.Low.GetDbValue()}');
                            insert into PPR (IDN, KPP, FCAT) values ('{idn}', '{key3}', '{(validPPR ? $"{MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasure}" : $"{MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange}")}'); 
                            insert into CAL (IDN, DTG, DG, FTG, WKD, WKN, NHH, XPF) 
                            select '{idn}' as IDN, DTG, DG, FTG, WKD, WKN, NHH, XPF from CAL where IDN = '0010' and substring(DTG, 1 ,4) in ('{dateFrom.Year}', '{dateTo.Year}')
                            insert into MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, DTPL2G, MAM, MOM) values ('{idn}', '{key6}', '{key6}', '{key6}', '{mseDmon}', '{mseDmof}', '{codmse}', '{mmuDtpl2g}', '{SampleORM.SampleMAM}', '{SampleORM.SampleMOM}');
                            insert into MSE (IDN, KSE, KS, CODMSE, FMS, PRT, MAM, MOM) values ('{idn}', '{key6}', '{serviceKind.GetDbValue()}', '{codmse}', '{(meterInstalled ? "A" : "N")}', '02', '{SampleORM.SampleMAM}', '{SampleORM.SampleMOM}');
                            insert into UTC (IDN, KUC, KUT, KCLIE, AMIN, AMEN, DCON, DCOF, CIN, FSV) values ('{idn}', '{key6}', '{key6}', '{key4}', '{utcAmin}', '{utcAmen}', '{mseDmon}', '{mseDmof}', 'O', null);
                            insert into UTV (IDN, KUV, KUT, KUC, AMIN, AMEN, DVON, DVOF, PWF) values ('{idn}', '{key6}', '{key6}', '{key6}', '{utcAmin}', '{utcAmen}', '{mseDmon}', '{mseDmof}', 10);
                            insert into UTPAR (IDN, KUT, PAR, DTIN, DTEN, VAS) values ('{idn}', '{key6}', 'TRT', '{mseDmon}', '{mseDmof}', 'Fasce');
                        ");

            qb.Execute();

            if (createM_IREA)
            {
                CreateM_IREADataForTestIntoDB(uow, idn, key6, milpqDtg);
            }

            if (createM_ILPQ)
            {
                CreateM_ILPQDataForTestIntoDB(uow, idn, key6, milpqDtg);
            }

            if (createM_ILPQR)
            {
                CreateM_ILPQRDataForTestIntoDB(uow, idn, key6, milpqDtg);
            }

            return new Tuple<string, string, string, string, string>(codute, codmse, key3, key4, key6);
        }

        private static Tuple<string, string, string, string, string> CreateDataForTestIntoDB(IMdmUnitOfWork uow, string idn, MdmServiceKind serviceKind, bool validPPR, bool meterInstalled, DateTime dateFrom, DateTime dateTo, IEnumerable<string> milpqDtgItems, bool createM_IREA = true, bool createM_ILPQ = true)
        {
            var data = CreateDataForTestIntoDB(uow, idn, serviceKind, null, validPPR, meterInstalled, dateFrom, dateTo);

            if (!milpqDtgItems.IsNullOrEmpty())
            {
                milpqDtgItems.Each(x =>
                {
                    if (createM_IREA)
                        CreateM_IREADataForTestIntoDB(uow, idn, data.Item5, x);

                    if (createM_ILPQ)
                        CreateM_ILPQDataForTestIntoDB(uow, idn, data.Item5, x);
                });
            }

            return data;
        }

        private static void CreateM_IREADataForTestIntoDB(IMdmUnitOfWork uow, string idn, string kse, string milpqDtg)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append($@"
                    insert into M_IREA (IDN, KSE, DTCL, DTE, TYPL, TLE, TSRC, FVAL, RSRC, VTOT, DTIM) values ('{idn}', '{kse}', '{milpqDtg}', '{milpqDtg}', 'APT', 'G', 'SPA', '0', 'H', 1200,'{DateTime.Now.ToString("yyyyMMddHHmmss")}');
                    ");

            qb.Execute();
        }

        private static void CreateM_ILPQDataForTestIntoDB(IMdmUnitOfWork uow, string idn, string kse, string milpqDtg)
        {
            CreateM_ILPQTableDataForTestIntoDB(uow, "M_ILPQ", idn, kse, milpqDtg);
        }

        private static void CreateM_ILPQRDataForTestIntoDB(IMdmUnitOfWork uow, string idn, string kse, string milpqDtg)
        {
            CreateM_ILPQTableDataForTestIntoDB(uow, "M_ILPQR", idn, kse, milpqDtg);
        }

        private static void CreateM_ILPQTableDataForTestIntoDB(IMdmUnitOfWork uow, string tableName, string idn, string kse, string milpqDtg)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            qb.Append($@"
                insert into {tableName} (IDN, KSE, DTQ, DTE, TYPQ, DTIM, RSRC, NCO, NCK, NCE, NCG, AVOL, FSTPV, H0015, C0015) values ('{idn}', '{kse}', '{milpqDtg}', '{milpqDtg}', 'APQ',  '{milpqDtg}00', '{MdmExternalDataSource.Hes.GetDbValue()}', 96, 0, 0, 0, 1, '{MdmLoadProfilePrevalidationResult.Ok.GetDbValue()}', 1, '0'); ");

            qb.Execute();
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task QuarterHourLoadProfileV1Service_ImportNewItemsAsync(CancellationToken cancellationToken)
        {
            using (var uow = new QuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoBufQuarterHour = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
                    var repoQuarterHour = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repoMdmmQuarterHour = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };

                    QuarterHourLoadProfileV1Service svcQuarterHourLoadProfile = new QuarterHourLoadProfileV1Service(repoQuarterHour, repoBufQuarterHour, repoMdmmQuarterHour, repoExportQuarterHour, repoCompanySettings)
                    { UnitOfWork = uow };

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    SampleORM.CreateSampleMSE(uow, new MSE()
                    {
                        IDN = SampleORM.SampleIDN,
                        KSE = "x",
                        CODMSE = SampleORM.SampleCODMSE,
                        KS = MdmServiceKind.Electric,
                        FMS = MdmDeviceStatusKind.Installed,
                    });

                    var items = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(SampleORM.SampleCODMSE, DateTime.Now.AddDays(-3), DateTime.Now, uow);

                    var settings = new TrnDataItemOutcomeSettings();

                    svcQuarterHourLoadProfile.CreateForDataSet(items, MdmExternalDataSource.Multiple, settings);

                    // value at index 20 is H0515
                    double? valBefore = items[0].Values[20];
                    items[0].Values[20] = null;
                    // value at index 20 is C0515
                    MdmLoadProfileValidityRawData checkBefore = items[0].Checks[20].Value;
                    items[0].Checks[20] = MdmLoadProfileValidityRawData.Null;

                    MSE sampleMSE = MSEDB.Search(null, new TrnStringArrayFilter(SampleORM.SampleCODMSE), null, 0, uow).FirstOrDefault();
                    M_ILPQ existingItem = SampleORM.BuildSampleM_ILPQ(sampleMSE.IDN, sampleMSE.KSE, items[0].Timestamp, items[0].PhysicalQuantity, items[0].Values, items[0].Checks, null, null);
                    M_ILPQDB.Create(existingItem, uow);

                    await svcQuarterHourLoadProfile.WorkFlowManager_PerformInsertIntoProcessingTableAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfile.WorkFlowManager_PerformPrevalidationBaseAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfile.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);

                    M_ILPQ loadedItem = M_ILPQDB.Load(existingItem, uow);

                    Assert.True(loadedItem.H0515 == valBefore);
                    Assert.True(loadedItem.C0515 == checkBefore);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }
        [Fact(Skip = "Debug for use only")]
        public void QuarterHourLoadProfileV1Service_DebugImportNewItems()
        {
            using (var uow = new QuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repository = new QuarterHourLoadProfileV1DbRepository();
                    var repositoryBuf = new QuarterHourLoadProfileRawDataV1DbRepository();
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repositoryMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings);
                    var repoCompanySettings = new CompanySettingV1DbRepository();
                    var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                    var svcQuarterHourLoadProfiles = new QuarterHourLoadProfileV1Service(repository, repositoryBuf, repositoryMdmM, repoExportQuarterHour, repoCompanySettings)
                    { UnitOfWork = uow };

                    svcQuarterHourLoadProfiles.WorkFlowManager_PerformInsertIntoProcessingTableAsync(MdmConstants.DefaultMaxItemsPerIteration, MdmConstants.DefaultMaxItemsPerIteration, CancellationToken.None)
                      .Wait();
                    svcQuarterHourLoadProfiles.WorkFlowManager_PerformPrevalidationBaseAsync(MdmConstants.DefaultMaxItemsPerIteration, MdmConstants.DefaultMaxItemsPerIteration, CancellationToken.None)
                        .Wait();
                    svcQuarterHourLoadProfiles.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(MdmConstants.DefaultMaxItemsPerIteration, MdmConstants.DefaultMaxItemsPerIteration, CancellationToken.None)
                        .Wait();
                });
            }
        }

        [Theory(Skip = "Only for test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void QuarterHourLoadProfileV1Service_SendQuarterHourLoadProfileV1ToTerranovaReadings_TestPerformance(CancellationToken cancellationToken)
        {
            try
            {
                Stopwatch performance = new Stopwatch();
                performance.Start();

                List<Task> tasks = new List<Task>();

                for (int i = 0; i < 15; i++)
                {
                    Task t = Task.Run(async () =>
                    {
                        await Task.Delay(TimeSpan.FromSeconds(TrnRandom.NextDouble()), cancellationToken)
                            .ConfigureAwait(false);
                        await StartProcessAsync(cancellationToken)
                            .ConfigureAwait(false);
                    });
                    tasks.Add(t);
                }

                Task.WaitAll(tasks.ToArray(), cancellationToken);

                performance.Stop();
                var timeImport = $"{performance.Elapsed.Hours}:{performance.Elapsed.Minutes}:{performance.Elapsed.Seconds}";
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        private async Task StartProcessAsync(CancellationToken cancellationToken)
        {
            using (var uow = new QuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                var repoQuarterHour = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
                var repoBufQuarterHour = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
                var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };

                var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };

                var svcQuarterHourLoadProfile = new QuarterHourLoadProfileV1Service(repoQuarterHour, repoBufQuarterHour, repoMdmM, repoExportQuarterHour, repoCompanySettings)
                { UnitOfWork = uow };

                for (int i = 0; i < 100; i++)
                {
                    await svcQuarterHourLoadProfile.WorkFlowManager_PerformInsertIntoProcessingTableAsync(100, 1, cancellationToken)
                       .ConfigureAwait(false);
                }
                for (int i = 0; i < 100; i++)
                {
                    await svcQuarterHourLoadProfile.WorkFlowManager_PerformPrevalidationBaseAsync(100, 1, cancellationToken)
                       .ConfigureAwait(false);
                }
                for (int i = 0; i < 100; i++)
                {
                    await svcQuarterHourLoadProfile.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(100, 1, cancellationToken)
                       .ConfigureAwait(false);
                }
                for (int i = 0; i < 100; i++)
                {
                    await svcQuarterHourLoadProfile.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(100, 1, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken)
                       .ConfigureAwait(false);
                }
                for (int i = 0; i < 100; i++)
                {
                    await svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(100, 1, cancellationToken)
                       .ConfigureAwait(false);
                }
                for (int i = 0; i < 100; i++)
                {
                    await svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(100, 1, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken)
                       .ConfigureAwait(false);
                }
                for (int i = 0; i < 100; i++)
                {
                    await svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(100, 1, cancellationToken)
                       .ConfigureAwait(false);
                }
            }
        }

        [Fact(Skip = "Used to fill DB with Reading data (M_ILPQ)")]
        public void QuarterHourLoadProfileV1Service_FillDBWithMeterReadings()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = SampleORM.SampleIDN };

                    List<MSEEx> mseItems = MSEDB.SearchforWarehouseDevice(MdmServiceKind.Electric, null, new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, uow.Encryptor), null, null, null, null, null, null, MAX_ITEMS, uow);

                    for (int j = 0; j < mseItems.Count; j++)
                    {
                        int index = TrnRandom.Next(0, mseItems.Count - 1);

                        MSEEx mse = mseItems[index];

                        for (int i = 0; i < 30; i++)
                        {
                            foreach (MdmQuarterHourLoadProfileMeasureType typq in EnumHelper.GetConstants<MdmQuarterHourLoadProfileMeasureType>())
                            {
                                // force to write recent M_ILPQ
                                if (mse.DMON <= DateTime.Now.AddMonths(-3))
                                    mse.DMON = DateTime.Now.AddMonths(-3);

                                DateTime dtq = mse.DMON.AddDays(TrnRandom.Next(1, 100)).Date;

                                double?[] fakeValues = new double?[100];
                                MdmLoadProfileValidityRawData?[] fakeChecks = new MdmLoadProfileValidityRawData?[100];

                                for (int k = 0; k < 96; k++)
                                {
                                    fakeChecks[k] = MdmLoadProfileValidityRawData.Ok;
                                    fakeValues[k] = TrnRandom.NextDouble() * 100;
                                }

                                M_ILPQ milpq = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, dtq, typq, fakeValues, fakeChecks, MdmExternalDataSource.Hes, null, dtq.AddDays(TrnRandom.Next(1, 50)));

                                try
                                {
                                    M_ILPQDB.Create(milpq, uow);
                                }
                                catch (Exception ex)
                                {
                                    uow.Logger.WriteError(ex.Message);
                                }
                                finally
                                {
                                    j = j++;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task QuarterHourLoadProfileV1Service_FillDBForTestCaseAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext)) //DependencyResolverV1.GetMdmDbV1UnitOfWork(TestContext))
            {
                try
                {
                    await uow.TransactionalAsync(async inTransaction =>
                   {
                       CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                       var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                       var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                       var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                       var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                       ReadingV1Service svcReading = new ReadingV1Service(repoReading, repoBufReading, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };
                       MdmServiceKind service = MdmServiceKind.Electric;

                       var sinfo = SampleORM.BuildSampleSINFO();
                       var createdSinfo = SINFODB.Create(sinfo, uow);

                       var mseC = SampleORM.BuildSampleMSE(service, uow.Context, createdSinfo.IDN, "0123456789");
                       var createdMse = MSEDB.Create(mseC, uow);

                       var ute = SampleORM.BuildSampleUTE(service, uow.Context, createdSinfo.IDN);
                       var createdUte = UTEDB.Create(ute, uow);

                       var mmu = SampleORM.BuildSampleMMU(createdUte, createdMse, uow.Context);
                       mmu.DMON = DateTime.Today.AddDays(-100);
                       var createdMmu = MMUDB.Create(mmu, uow);

                       var mms = SampleORM.BuildSampleMMS(createdUte, createdMse, createdMmu, uow.Context);
                       mms.DTIN = DateTime.Today.AddDays(-100);
                       var createdMms = MMSDB.Create(mms, uow);

                       var mtm = SampleORM.BuildSampleMTM(createdUte, uow.Context);
                       mms.DTIN = DateTime.Today.AddDays(-100);
                       var createdMtm = MTMDB.Create(mtm, uow);

                       string companyId = sinfo.GetId(uow.Encryptor);

                       List<MSEEx> mseItems = MSEDB.SearchforWarehouseDevice(MdmServiceKind.Electric, new TrnModelKeyArrayFilter<MSEKEY>(mseC, uow.Encryptor), null, null, null, null, null, null, null, MAX_ITEMS, uow);

                       MSEEx mse = mseItems[0];

                       double?[] fakeValues = new double?[100];
                       MdmLoadProfileValidityRawData?[] fakeChecks = new MdmLoadProfileValidityRawData?[100];

                       for (int k = 0; k < 96; k++)
                       {
                           fakeChecks[k] = MdmLoadProfileValidityRawData.Ok;
                           fakeValues[k] = TrnRandom.NextDouble() * 100;
                       }

                       DateTime dtq = DateTime.Now.Date; // mse.DMON.AddDays(TrnRandom.Next(1, 100)).Date;

                       //Valid because MdmQuarterHourLoadProfileMeasureType in ('APQ', 'ASQ', 'IPQ', 'ISQ', 'CPQ', 'CSQ')
                       var melpqCPQ = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                       M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqCPQ }, uow);
                       var melpqAPQ = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-1), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                       M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQ }, uow);

                       //Not valid one check is not valid therefore NCK > 0 
                       fakeChecks[0] = MdmLoadProfileValidityRawData.Invalid;
                       var melpqAPQInvalid = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-2), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                       M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQInvalid }, uow);
                       //cutoff  --> NCE > 0 it is Wait cut off
                       fakeChecks[0] = MdmLoadProfileValidityRawData.Null;
                       var melpqAPQWaitForCutoff = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                       M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQWaitForCutoff }, uow);
                       //cutoff  --> NCE > 0 but already in ReadyTobeSend
                       fakeChecks[0] = MdmLoadProfileValidityRawData.Null;
                       DateTime dtqCutOff = dtq.AddDays(-45);
                       var melpqReadyTobeSend = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtqCutOff, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                       M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqReadyTobeSend }, uow);


                       //Check all fakeChecks == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 and NCO = 0
                       for (int i = 0; i < fakeChecks.Length; i++)
                       {
                           fakeChecks[i] = MdmLoadProfileValidityRawData.Invalid;
                       }
                       var melpqAPQAllInvalid = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-3), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));

                       M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQAllInvalid }, uow);

                       var repoQuarterHour = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
                       var repoBufQuarterHour = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
                       var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                       var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                       var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                       var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };

                       var svcQuarterHourLoadProfile = new QuarterHourLoadProfileV1Service(repoQuarterHour, repoBufQuarterHour, repoMdmM, repoExportQuarterHour, repoCompanySettings)
                       { UnitOfWork = uow };

                       await svcQuarterHourLoadProfile.WorkFlowManager_PerformInsertIntoProcessingTableAsync(100, 1, cancellationToken)
                       .ConfigureAwait(false);
                       await svcQuarterHourLoadProfile.WorkFlowManager_PerformPrevalidationBaseAsync(100, 1, cancellationToken)
                           .ConfigureAwait(false);
                       await svcQuarterHourLoadProfile.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(100, 1, cancellationToken)
                           .ConfigureAwait(false);
                       await svcQuarterHourLoadProfile.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(100, 1, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                           MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken)
                           .ConfigureAwait(false);
                       await svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(100, 1, cancellationToken)
                           .ConfigureAwait(false);
                       await svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(100, 1, cancellationToken)
                           .ConfigureAwait(false);
                       await svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(100, 1, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken)
                           .ConfigureAwait(false);
                       await svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(100, 1, cancellationToken)
                           .ConfigureAwait(false);

                       //Valid because MdmQuarterHourLoadProfileMeasureType in ('APQ', 'ASQ', 'IPQ', 'ISQ', 'CPQ', 'CSQ')
                       var milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqCPQ.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqCPQ.TYPQ }, uow);
                       var milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqCPQ.DTQ, melpqCPQ.TYPQ, 0, uow);
                       Assert.True(milpqCheck != null && milpdeCheck != null, "Check MdmQuarterHourLoadProfileMeasureType is CPQ but item is not imported ");

                       milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQ.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQ.TYPQ }, uow);
                       milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQ.DTQ, melpqAPQ.TYPQ, 0, uow);
                       Assert.True(milpqCheck != null && milpdeCheck != null && milpqCheck.NCE == 0, "Check MdmQuarterHourLoadProfileMeasureType is not ('APQ', 'ASQ', 'IPQ', 'ISQ') ");
                       Assert.True(milpqCheck.H0015 / 1000 == milpdeCheck.H0015, "The value is not divided by 1000");
                       Assert.True(milpqCheck.DTPV.HasValue, "DTPV has not a value");

                       //cutoff  --> NCE <> 0 and DTQ > (datetime.now - cutOffMinutesThresholdForExport) it is Wait cut off 
                       milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQWaitForCutoff.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQWaitForCutoff.TYPQ }, uow);
                       milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQWaitForCutoff.DTQ, melpqAPQWaitForCutoff.TYPQ, 0, uow);
                       Assert.True(milpqCheck != null && milpdeCheck == null, "Check item is not in WaitingForCutOff");
                       //Assert.True(milpqCheck.FST == MdmLoadProfileStatus.WaitingForCutOff, "Check item is not in WaitingForCutOff");
                       Assert.True(milpqCheck.NCE != 0 && milpqCheck.DTQ > DateTime.Now.AddMinutes(MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport * -1), "Check item is not in WaitingForCutOff");

                       //cutoff  --> NCE <> 0 and DTQ <= (datetime.now - cutOffMinutesThresholdForExport) but already in ReadyTobeSend
                       milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqReadyTobeSend.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqReadyTobeSend.TYPQ }, uow);
                       milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqReadyTobeSend.DTQ, melpqReadyTobeSend.TYPQ, 0, uow);
                       Assert.True(milpqCheck != null && milpdeCheck != null, "Check item in WaitingForCutOff");
                       Assert.True(milpqCheck.NCE != 0 && milpqCheck.DTQ <= DateTime.Now.AddMinutes(MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport * -1), "Check item in WaitingForCutOff");

                       //Valid:  one check is not valid therefore NCK > 0 
                       milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQInvalid.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQInvalid.TYPQ }, uow);
                       milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQInvalid.DTQ, melpqAPQInvalid.TYPQ, 0, uow);
                       Assert.True(milpqCheck != null && milpdeCheck != null, "Check fakeChecks[i] == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 ");
                       Assert.True(milpqCheck.NCK > 0 && milpqCheck.NCO > 0 && milpqCheck.FSTPV == MdmLoadProfilePrevalidationResult.Partial, "Check fakeChecks[i] == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0");

                       //Valid:  all checks are not valid therefore NCK > 0 and NCO = 0 thefore FSTPV == MdmLoadProfilePrevalidationResult.Ko
                       milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQAllInvalid.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQAllInvalid.TYPQ }, uow);
                       milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQAllInvalid.DTQ, melpqAPQAllInvalid.TYPQ, 0, uow);
                       Assert.True(milpqCheck != null && milpdeCheck != null, "Check all fakeChecks == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 and NCO = 0 ");
                       Assert.True(milpqCheck.NCO == 0 && milpqCheck.NCK > 0 && milpqCheck.FSTPV == MdmLoadProfilePrevalidationResult.Ko, "Check all fakeChecks == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 and NCO = 0");
                       //Assert.True(milpqCheck.FST == MdmLoadProfileStatus.FinalStatus, "Check item is not in FinalStatus");

                       // Cleanup history
                       var nProcessingHistoryRows = GetCountRow("M_ILPQPH", uow);
                       ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                       // Test deletion of only the rows with DTP older than DefaultReadingHistoryCleanupDays.
                       // Must not delete rows with older DTQ
                       qb.Append($@"update top({nProcessingHistoryRows / 2}) M_ILPQPH set DTP = @OLDDT;
                                    update M_ILPQPH set DTQ = @OLDEST");
                       qb.AddParam("@OLDDT", DateTime.Now.AddDays(-(MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays + 1)), StringDateMode.yyyyMMddHHmm);
                       qb.AddParam("@OLDEST", DateTime.Now.AddDays(-(365 + 1)), StringDateMode.yyyyMMddHHmm);
                       var nRowsAffected = qb.Execute();

                       var nExportedRows = GetCountRow("M_ILPQTH", uow);
                       qb.Append($@"update top({nExportedRows / 3}) M_ILPQTH set DTP = @OLDDT");
                       qb.AddParam("@OLDDT", DateTime.Now.AddDays(-(MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays + 1)), StringDateMode.yyyyMMddHHmm);
                       nRowsAffected = qb.Execute();

                       await svcQuarterHourLoadProfile.WorkFlowElaboratedManager_CleanupQuarterHourLoadProfileHistoryAsync(1000, 100, MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays, cancellationToken);

                       Assert.Equal(nProcessingHistoryRows - (nProcessingHistoryRows / 2), GetCountRow("M_ILPQPH", uow));
                       Assert.Equal(nExportedRows - (nExportedRows / 3), GetCountRow("M_ILPQTH", uow));

                       inTransaction.Cancel = true;
                   })
                    .ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory()]
        [InlineData(MdmServiceKind.Electric, 0, "20201101", "20201130", "202011110000", true, true, activeEnergyImport, filterPhysicalDeliveryPointsCategoryOk)]
        public void LoadProfileServiceLoadVersionedTest_PhysicalDeliveryPointsCategory_SearchForApi(MdmServiceKind serviceKind, uint version, string calDtgFrom, string calDtgTo, string milpqDtg, bool validPPR, bool meterInstalled, MdmQuarterHourLoadProfileMeasureType? typq, string jsonfilter)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        string idn = SampleORM.SampleIDN;

                        DateTime? dateFrom = null;
                        DateTime? dateTo = null;
                        ParseDate(ref dateFrom, ref dateTo, calDtgFrom, calDtgTo);

                        CreateDataForTestIntoDB(uow, idn, serviceKind, milpqDtg, validPPR, meterInstalled, dateFrom.Value, dateTo.Value);

                        var service = BuildLoadProfileV1Service(uow);

                        var companyId = new SINFO { IDN = idn }.GetId(uow.Context.Encryptor);

                        uow.Context.User.CompanyIdItems.Add(companyId);

                        var constraints = new VersionedLoadProfileInfoV1Constraints() { Service = serviceKind, Version = version };

                        VersionedLoadProfileInfoV1Filters filters = null;
                        if (jsonfilter.IsNullOrEmpty())
                            filters = new VersionedLoadProfileInfoV1Filters();
                        else
                            filters = jsonfilter.DeserializeJson<VersionedLoadProfileInfoV1Filters>(uow.Context);

                        filters.CompanyId = new TrnStringArrayFilter(companyId);
                        filters.Timestamp = new TrnDateTimeFilter() { Mode = TrnFilterMode.Between, FromValue = dateFrom.Value, ToValue = dateTo.Value };
                        if (typq.HasValue)
                            filters.PhysicalQuantityCode = new TrnStringArrayFilter(typq.Value.ToString());

                        var settings = new TrnSearchSettingsV1();

                        var outcome = service.SearchForApi(constraints, filters, settings);
                        List<VersionedLoadProfileInfoV1> searchedItems = outcome.Data.ConvertTo<List<VersionedLoadProfileInfoV1>>();

                        string codute = searchedItems.First().SupplyPointCode;

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"update PPR SET FCAT = '{MdmOrmElectricPhysicalDeliveryPointsCategory.Production}' from UTE inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP where  UTE.CODUTE = '{codute}' ");
                        qb.Execute();

                        filters.SupplyPointCode = new TrnStringArrayFilter(new string[] { codute });
                        filters.PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>(new MdmPhysicalDeliveryPointsCategory[] { MdmPhysicalDeliveryPointsCategory.ElectricProduction });
                        outcome = service.SearchForApi(constraints, filters, settings);
                        searchedItems = outcome.Data.ConvertTo<List<VersionedLoadProfileInfoV1>>();

                        Assert.True(searchedItems.Count > 0);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update PPR SET FCAT = '{MdmOrmElectricPhysicalDeliveryPointsCategory.ProductionPhotovoltaic}' from UTE inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP where  UTE.CODUTE = '{codute}' ");
                        qb.Execute();

                        filters.SupplyPointCode = new TrnStringArrayFilter(new string[] { codute });
                        filters.PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>(new MdmPhysicalDeliveryPointsCategory[] { MdmPhysicalDeliveryPointsCategory.ElectricProduction });
                        outcome = service.SearchForApi(constraints, filters, settings);
                        searchedItems = outcome.Data.ConvertTo<List<VersionedLoadProfileInfoV1>>();

                        Assert.True(searchedItems.Count > 0);

                        filters.SupplyPointCode = new TrnStringArrayFilter(new string[] { codute });
                        filters.PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>(new MdmPhysicalDeliveryPointsCategory[] { MdmPhysicalDeliveryPointsCategory.ElectricOutputInterconnection });
                        outcome = service.SearchForApi(constraints, filters, settings);
                        searchedItems = outcome.Data.ConvertTo<List<VersionedLoadProfileInfoV1>>();
                        Assert.True(searchedItems.Count == 0);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory(Skip = "Used to validate (M_ILPQ) and fill DB with data (M_ILPDE)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task QuarterHourLoadProfileV1Service_WorkFlowManagerAsync(CancellationToken cancellationToken)
        {
            using (var uow = new QuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                try
                {
                    var repository = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repositoryBuf = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repositoryMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
                    var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };

                    var svcQuarterHourLoadProfiles = new QuarterHourLoadProfileV1Service(repository, repositoryBuf, repositoryMdmM, repoExportQuarterHour, repoCompanySettings)
                    { UnitOfWork = uow };

                    await svcQuarterHourLoadProfiles.WorkFlowManager_PerformInsertIntoProcessingTableAsync(100, 1, cancellationToken)
                                           .ConfigureAwait(false);
                    await svcQuarterHourLoadProfiles.WorkFlowManager_PerformPrevalidationBaseAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfiles.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfiles.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(100, 1, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfiles.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfiles.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfiles.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(100, 1, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken)
                        .ConfigureAwait(false);
                    await svcQuarterHourLoadProfiles.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory(Skip = "Only for test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void QuarterHourLoadProfileV1Service_WorkFlowManager_TestPerformance(CancellationToken cancellationToken)
        {
            try
            {
                Stopwatch performance = new Stopwatch();
                performance.Start();

                List<Task> tasks = new List<Task>();

                for (int i = 0; i < 5; i++)
                {
                    Task t = Task.Run(async () =>
                    {
                        await Task.Delay(3000, cancellationToken)
                            .ConfigureAwait(false);
                        await StartProcessAsync(cancellationToken)
                            .ConfigureAwait(false);
                    });

                    tasks.Add(t);
                }

                Task.WaitAll(tasks.ToArray(), cancellationToken);

                performance.Stop();
                var timeImport = $"{performance.Elapsed.Hours}:{performance.Elapsed.Minutes}:{performance.Elapsed.Seconds}";
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task QuarterHourLoadProfileV1Service_MCDMMetricTestAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                try
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        //TODO [METRICS] ParsePublishEvent Atlantica
                        MdmMetricsFactoryStub metricsFactory = (MdmMetricsFactoryStub)uow.Context.MetricsFactory;
                        metricsFactory.Settings.ProcessingAndExportEnabled = true;
                        metricsFactory.Settings.McdmLoadProfileProcessedItemsMetricEnabled = true;
                        metricsFactory.ForceReload();

                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                        var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                        var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                        var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                        ReadingV1Service svcReading = new ReadingV1Service(repoReading, repoBufReading, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };
                        MdmServiceKind service = MdmServiceKind.Electric;

                        var sinfo = SampleORM.BuildSampleSINFO();
                        var createdSinfo = SINFODB.Create(sinfo, uow);

                        var mseC = SampleORM.BuildSampleMSE(service, uow.Context, createdSinfo.IDN, "0123456789");
                        var createdMse = MSEDB.Create(mseC, uow);

                        var ute = SampleORM.BuildSampleUTE(service, uow.Context, createdSinfo.IDN);
                        var createdUte = UTEDB.Create(ute, uow);

                        var mmu = SampleORM.BuildSampleMMU(createdUte, createdMse, uow.Context);
                        mmu.DMON = DateTime.Today.AddDays(-100);
                        var createdMmu = MMUDB.Create(mmu, uow);

                        var mms = SampleORM.BuildSampleMMS(createdUte, createdMse, createdMmu, uow.Context);
                        mms.DTIN = DateTime.Today.AddDays(-100);
                        var createdMms = MMSDB.Create(mms, uow);

                        var mtm = SampleORM.BuildSampleMTM(createdUte, uow.Context);
                        mms.DTIN = DateTime.Today.AddDays(-100);
                        var createdMtm = MTMDB.Create(mtm, uow);

                        string companyId = sinfo.GetId(uow.Encryptor);

                        List<MSEEx> mseItems = MSEDB.SearchforWarehouseDevice(MdmServiceKind.Electric, new TrnModelKeyArrayFilter<MSEKEY>(mseC, uow.Encryptor), null, null, null, null, null, null, null, MAX_ITEMS, uow);

                        MSEEx mse = mseItems[0];

                        double?[] fakeValues = new double?[100];
                        MdmLoadProfileValidityRawData?[] fakeChecks = new MdmLoadProfileValidityRawData?[100];

                        for (int k = 0; k < 96; k++)
                        {
                            fakeChecks[k] = MdmLoadProfileValidityRawData.Ok;
                            fakeValues[k] = TrnRandom.NextDouble() * 100;
                        }

                        DateTime dtq = DateTime.Now.Date; // mse.DMON.AddDays(TrnRandom.Next(1, 100)).Date;

                        //Valid because MdmQuarterHourLoadProfileMeasureType in ('APQ', 'ASQ', 'IPQ', 'ISQ', 'CPQ', 'CSQ')
                        var melpqCPQ = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqCPQ }, uow);
                        var melpqAPQ = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-1), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQ }, uow);

                        //Not valid one check is not valid therefore NCK > 0 
                        fakeChecks[0] = MdmLoadProfileValidityRawData.Invalid;
                        var melpqAPQInvalid = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-2), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQInvalid }, uow);
                        //cutoff  --> NCE > 0 it is Wait cut off
                        fakeChecks[0] = MdmLoadProfileValidityRawData.Null;
                        var melpqAPQWaitForCutoff = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQWaitForCutoff }, uow);
                        //cutoff  --> NCE > 0 but already in ReadyTobeSend
                        fakeChecks[0] = MdmLoadProfileValidityRawData.Null;
                        DateTime dtqCutOff = dtq.AddDays(-45);
                        var melpqReadyTobeSend = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtqCutOff, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqReadyTobeSend }, uow);

                        //Check all fakeChecks == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 and NCO = 0
                        for (int i = 0; i < fakeChecks.Length; i++)
                        {
                            fakeChecks[i] = MdmLoadProfileValidityRawData.Invalid;
                        }
                        var melpqAPQAllInvalid = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-3), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));

                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQAllInvalid }, uow);

                        var repoQuarterHour = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
                        var repoBufQuarterHour = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
                        var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                        var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                        var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };

                        var svcQuarterHourLoadProfile = new QuarterHourLoadProfileV1Service(repoQuarterHour, repoBufQuarterHour, repoMdmM, repoExportQuarterHour, repoCompanySettings)
                        { UnitOfWork = uow };

                        //TODO [METRICS]

                        await svcQuarterHourLoadProfile.WorkFlowManager_PerformInsertIntoProcessingTableAsync(100, 1, cancellationToken)
                        .ConfigureAwait(false);
                        await svcQuarterHourLoadProfile.WorkFlowManager_PerformPrevalidationBaseAsync(100, 1, cancellationToken)
                            .ConfigureAwait(false);
                        await svcQuarterHourLoadProfile.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(100, 1, cancellationToken)
                            .ConfigureAwait(false);
                        await svcQuarterHourLoadProfile.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(100, 1, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken)
                            .ConfigureAwait(false);
                        await svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(100, 1, cancellationToken)
                            .ConfigureAwait(false);
                        await svcQuarterHourLoadProfile.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(100, 1, cancellationToken)
                            .ConfigureAwait(false);
                        await svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(100, 1, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken)
                            .ConfigureAwait(false);
                        await svcQuarterHourLoadProfile.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(100, 1, cancellationToken)
                            .ConfigureAwait(false);

                        uow.Metrics.ForceFlush();

                        foreach (var metricPoint in metricsFactory.InMemoryExportedItems[0].GetMetricPoints())
                        {
                            Assert.Equal(5, metricPoint.GetSumLong());
                        }

                        inTransaction.Cancel = true;
                    })
                    .ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        //[Theory(), MemberData(nameof(GetCancellationTokenNone))]
        [Theory(Skip = "Need real Terranova Tamm (MDMServiceEvents)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task HourlyLoadProfileV1Service_WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammTestWithRealTerranovaTamm(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetHourlyLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_ULPOT", "M_ULPOTH");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.HourlyLoadProfileV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-1);
                        SampleORM.CreateSampleM_ULPOT(processingDate1, uow);

                        var ulpotItems = M_ULPOTDB.Search(uow);
                        Assert.True(ulpotItems.Count == 1);

                        var ulpothItems = M_ULPOTHDB.Search(uow);
                        Assert.True(ulpothItems.Count == 0);

                        var idnItems = ulpotItems.Select(x => x.IDN).Distinct().ToList();

                        foreach (var idn in idnItems)
                        {
                            var proxySettings = new RetiAmmProxySettingsV1()
                            {
                                IsTammMobileGasKeyRequestProxyEnabled = true,
                                IsTammMobileWaterKeyRequestProxyEnabled = true,
                                IsTammMobileGasDataProxyEnabled = true,
                                IsTammMobileWaterDataProxyEnabled = true,
                                Url = "http://localhost:9949/MDMServiceEvents.svc"
                            };

                            var scfg = new M_SCFG(idn, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                            M_SCFGDB.Create(scfg, uow);
                        }

                        await service.WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        ulpotItems = M_ULPOTDB.Search(uow);
                        Assert.True(ulpotItems.Count == 0);

                        ulpothItems = M_ULPOTHDB.Search(uow);
                        Assert.True(ulpothItems.Count == 1);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        public static IEnumerable<object[]> SendUnknownHourlyLoadProfilesExportedToTammTestWithMockedTerranovaTammDataTest()
        {
            yield return new object[] { "1 | all sent successfully", true, true, CancellationToken.None };
            yield return new object[] { "2 | all sent unsuccessfully", false, true, CancellationToken.None };
            yield return new object[] { "3 | some sent successfully #1", true, false, CancellationToken.None };
            yield return new object[] { "4 | Asome sent successfully #2", false, false, CancellationToken.None };
        }

        [Theory(), MemberData(nameof(SendUnknownHourlyLoadProfilesExportedToTammTestWithMockedTerranovaTammDataTest))]
        public async Task HourlyLoadProfileV1Service_WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammTestWithMockedTerranovaTamm(string userDescription, bool outcomeSending, bool outcomeForAllData, CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetHourlyLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_ULPOT", "M_ULPOTH");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.HourlyLoadProfileV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-1);
                        var processingDate2 = dtNow.AddDays(-2);
                        var processingDate3 = dtNow.AddDays(-3);
                        SampleORM.CreateSampleM_ULPOT(processingDate1, uow);
                        SampleORM.CreateSampleM_ULPOT(processingDate2, uow);
                        SampleORM.CreateSampleM_ULPOT(processingDate3, uow);

                        var ulpotItems = M_ULPOTDB.Search(uow);
                        Assert.True(ulpotItems.Count == 3);

                        var ulpothItems = M_ULPOTHDB.Search(uow);
                        Assert.True(ulpothItems.Count == 0);

                        var idnItems = ulpotItems.Select(x => x.IDN).Distinct().ToList();

                        foreach (var idn in idnItems)
                        {
                            var proxySettings = new RetiAmmProxySettingsV1()
                            {
                                IsTammMobileGasKeyRequestProxyEnabled = true,
                                IsTammMobileWaterKeyRequestProxyEnabled = true,
                                IsTammMobileGasDataProxyEnabled = true,
                                IsTammMobileWaterDataProxyEnabled = true,
                                Url = "http://localhost:9949/MDMServiceEvents.svc"
                            };

                            var scfg = new M_SCFG(idn, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                            M_SCFGDB.Create(scfg, uow);
                        }

                        TerranovaRetiAMMV1HesResolver.SetRepository(MdmHesPluginKind.Terranova, (RetiAmmProxySettingsV1 proxySettings, ITrnUnitOfWork uow) =>
                        {
                            var channelIMDMServiceEvents = MockUtils.CreateChannelIMDMServiceEventsPushErpHourlyTracesMock(outcomeSending, outcomeForAllData);

                            var mockHesTerranovaRepo = MockUtils.CreateTerranovaTammIntegrationV1RepositoryMock(proxySettings, uow, channelIMDMServiceEvents);
                            return mockHesTerranovaRepo.Object;
                        });

                        await service.WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                        ulpotItems = M_ULPOTDB.Search(uow);
                        ulpothItems = M_ULPOTHDB.Search(uow);

                        if (outcomeSending && outcomeForAllData)
                        {
                            Assert.True(ulpotItems.Count == 0);
                            Assert.True(ulpothItems.Count == 3);
                        }

                        if (!outcomeSending && outcomeForAllData)
                        {
                            Assert.True(ulpotItems.Count == 3);
                            Assert.True(ulpothItems.Count == 0);
                        }

                        if (outcomeSending && !outcomeForAllData)
                        {
                            Assert.True(ulpotItems.Count == 2);
                            Assert.True(ulpothItems.Count == 1);
                        }

                        if (!outcomeSending && !outcomeForAllData)
                        {
                            Assert.True(ulpotItems.Count == 1);
                            Assert.True(ulpothItems.Count == 2);
                        }

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"{userDescription} - {ex.Message}";
                Assert.True(false, errorMsg);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task HourlyLoadProfileV1Service_CleanupUnknownHistoricalHourlyLoadProfilesExportedTest(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetHourlyLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_ULPOTH");

                        var qb = uow.CreateQueryBuilder();

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays);
                        var processingDate2 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays - 1);
                        var processingDate3 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays - 2);
                        SampleORM.CreateSampleM_ULPOTH(processingDate1, processingDate1, uow);
                        SampleORM.CreateSampleM_ULPOTH(processingDate2, processingDate2, uow);
                        SampleORM.CreateSampleM_ULPOTH(processingDate3, processingDate3, uow);

                        var ureathItems = M_ULPOTHDB.Search(uow);
                        Assert.True(ureathItems.Count == 3);

                        await uow.HourlyLoadProfileV1Service.WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalHourlyLoadProfilesExportedItemsAsync(1, TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays, cancellationToken).ConfigureAwait(false);
                        ureathItems = M_ULPOTHDB.Search(uow);
                        Assert.True(ureathItems.Count == 1);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        public int GetCountRow(string tableName, ITrnUnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($@"select count(*) from {tableName}");
            return qb.QuerySingle<int>();
        }
    }
}
