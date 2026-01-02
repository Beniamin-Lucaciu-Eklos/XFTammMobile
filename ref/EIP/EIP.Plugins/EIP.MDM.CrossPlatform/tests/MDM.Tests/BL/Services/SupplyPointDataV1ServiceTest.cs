using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SupplyPointDataV1ServiceTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GetDataGeneratorForMCDMTest()
        {
            yield return new object[] { CancellationToken.None, 0 };
            yield return new object[] { CancellationToken.None, 5 };
        }

        [Fact]
        public void SupplyPointDataV1ServiceTest_Create_And_Update_DataWithStandardChangesStrategy()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_IUTD");

                    var repo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };
                    var service = new SupplyPointDataV1Service(repo) { UnitOfWork = uow };

                    string idn = SampleORM.SampleIDN;
                    string kut = SampleORM.SampleKUT;
                    string kse = SampleORM.SampleKSE;

                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };

                    string companyId = keySinfo.GetId(uow.Encryptor);
                    string supplyPointId = keyUte.GetId(uow.Encryptor);
                    string deviceId = keyMse.GetId(uow.Encryptor);

                    Action<InternalSupplyPointRawDataV1, InternalSupplyPointDataV1, bool> validate = (expected, actual, expectedNewItems) =>
                    {
                        AssertTrue(expected.SupplyPointId == actual.SupplyPointId);
                        AssertTrue(expected.Code == actual.Code);
                        AssertTrue(expected.CompanyId == actual.CompanyId);
                        AssertTrue(expected.DataSourceKind == actual.DataSourceKind);
                        AssertTrue(expected.DeviceId == actual.DeviceId);
                        AssertTrue(expected.RawValue == actual.RawValue);

                        if (expectedNewItems)
                        {
                            Validate(expected.DeviceCommunicationDate, actual.DeviceCommunicationDate, true);
                            Validate(expected.PeriodFrom, actual.PeriodFrom, true);
                        }
                        else
                        {
                            Validate(expected.PeriodFrom, actual.PeriodTo, true);
                        }

                        if (expected.ReceivingDate.HasValue)
                            AssertTrue(expected.ReceivingDate.TryPackDateTimeyyyyMMddHHmm() == actual.ReceivingDate.TryPackDateTimeyyyyMMddHHmm());
                        else
                            AssertTrue(actual.ReceivingDate.HasValue);

                        AssertTrue(expected.Source == actual.Source);
                    };

                    DateTime receivingDate = new DateTime(2022, 05, 05, 10, 15, 14);
                    DateTime deviceCommunicationDate = new DateTime(2022, 05, 05, 10, 12, 13);
                    DateTime periodFrom = new DateTime(2022, 05, 05, 15, 20, 30);

                    var spRawData = new InternalSupplyPointRawDataV1()
                    {
                        Code = MdmSupplyPointDataCode.OutboundCallingSlotsConfiguration,
                        CompanyId = companyId,
                        DataSourceKind = MdmDataSourceKind.Assumed,
                        DeviceCommunicationDate = deviceCommunicationDate,
                        DeviceId = deviceId,
                        PeriodFrom = periodFrom,
                        RawValue = "Value1",
                        ReceivingDate = receivingDate,
                        Source = MdmExternalDataSource.Hes,
                        SupplyPointId = supplyPointId,
                    };

                    //Test case 1: create first item
                    var resultItem = service.Create(spRawData);
                    string lastCreatedId = resultItem.Id;

                    AssertTrue(resultItem.PeriodFrom == resultItem.PeriodTo);

                    var dbItem = service.Load(lastCreatedId);
                    validate(spRawData, dbItem, true);

                    //Test case 2: change value (create new item) 
                    spRawData.RawValue = "Value2";
                    spRawData.PeriodFrom = periodFrom.AddDays(2);
                    spRawData.ReceivingDate = receivingDate.AddDays(2);
                    spRawData.DeviceCommunicationDate = deviceCommunicationDate.AddDays(2);
                    spRawData.DataSourceKind = MdmDataSourceKind.Read;

                    resultItem = service.Create(spRawData);
                    AssertTrue(resultItem.Id != lastCreatedId);

                    lastCreatedId = resultItem.Id;

                    dbItem = service.Load(lastCreatedId);
                    validate(spRawData, dbItem, true);

                    //Test case 3: the value does not change, only the additional data changes
                    spRawData.PeriodFrom = periodFrom.AddDays(3);
                    spRawData.ReceivingDate = receivingDate.AddDays(3);
                    spRawData.DeviceCommunicationDate = deviceCommunicationDate.AddDays(3);
                    spRawData.DataSourceKind = MdmDataSourceKind.Assumed;

                    resultItem = service.Create(spRawData);
                    AssertTrue(resultItem.Id == lastCreatedId);

                    dbItem = service.Load(lastCreatedId);
                    validate(spRawData, dbItem, false);

                    //Test case 4: operation refused because the period from date is older than the period from date of last created item
                    spRawData.PeriodFrom = dbItem.PeriodFrom.Value.AddDays(-10);
                    spRawData.RawValue = "Value4";

                    resultItem = service.Create(spRawData);
                    AssertTrue(resultItem == null);

                    inTransaction.Cancel = true;
                });
            }
        }



        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public void SupplyPointDataV1ServiceTest_Create_And_Update_TariffConfigurationData(int tick)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_IUTD");

                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;
                    string kut = "00000K";
                    string kse = "00000M";
                    string code = MdmSupplyPointDataCode.TariffConfiguration;
                    DateTime less20Days = DateTime.Now.AddDays(-20);
                    DateTime dta = new DateTime(less20Days.Year, less20Days.Month, less20Days.Day, tick, tick, tick);
                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };

                    var repo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };
                    var service = new SupplyPointDataV1Service(repo) { UnitOfWork = uow };

                    Action<InternalSupplyPointRawDataV1, InternalSupplyPointDataV1, bool> validate = (expected, actual, expectedNewItems) =>
                    {
                        AssertTrue(expected.SupplyPointId == actual.SupplyPointId);
                        AssertTrue(expected.Code == actual.Code);
                        AssertTrue(expected.CompanyId == actual.CompanyId);
                        AssertTrue(expected.DataSourceKind == actual.DataSourceKind);
                        AssertTrue(expected.DeviceId == actual.DeviceId);
                        if (expectedNewItems)
                        {
                            Validate(expected.DeviceCommunicationDate, actual.DeviceCommunicationDate, true);
                            Validate(expected.PeriodFrom, actual.PeriodFrom, true);
                            AssertTrue(expected.RawValue == actual.RawValue);
                        }
                        else
                        {
                            Validate(expected.PeriodFrom, actual.PeriodTo, true);
                            var excepctedConf = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(expected.RawValue, uow.Context);
                            var actualConf = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(actual.RawValue, uow.Context);

                            AssertTrue(actualConf.IsEquivalent(excepctedConf));
                        }

                        if (expected.ReceivingDate.HasValue)
                            AssertTrue(expected.ReceivingDate.TryPackDateTimeyyyyMMddHHmm() == actual.ReceivingDate.TryPackDateTimeyyyyMMddHHmm());
                        else
                            AssertTrue(actual.ReceivingDate.HasValue);

                        AssertTrue(expected.Source == actual.Source);
                    };

                    var sp = new InternalSupplyPointRawDataV1();
                    sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                    sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                    sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                    sp.DataSourceKind = MdmDataSourceKind.Read;
                    sp.Code = code;

                    string lastCurrentId = null;

                    {
                        // Test: create new item, test is OK if I have a new item in M_IUTD
                        sp.DeviceCommunicationDate = DateTime.Now;
                        sp.PeriodFrom = dta;
                        sp.ReceivingDate = DateTime.Now;
                        sp.Source = MdmExternalDataSource.Hes;
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "First", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);
                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        var createdItem = service.Create(sp);
                        lastCurrentId = createdItem.Id;

                        Assert.True(createdItem != null);
                        Assert.True(createdItem.PeriodFrom == createdItem.PeriodTo);

                        var dbItem = service.Load(lastCurrentId);
                        validate(sp, dbItem, true);
                    }

                    {
                        // Test: update current item (the tariff configuration is equivalent to the current)
                        sp.DeviceCommunicationDate = DateTime.Now;
                        sp.PeriodFrom = dta.AddHours(2);
                        sp.ReceivingDate = DateTime.Now;
                        sp.Source = MdmExternalDataSource.Hes;
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "001";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                             new TariffConfigurationV1() { Code = "First", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                         };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);
                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        var updatedItem = service.Create(sp);

                        AssertTrue(updatedItem.Id == lastCurrentId);
                        Assert.True(updatedItem.PeriodFrom == dta && updatedItem.PeriodTo == dta.AddHours(2));

                        var dbItem = service.Load(updatedItem.Id);
                        validate(sp, dbItem, false);
                    }

                    {
                        // Test: update current item (the tariff configuration is equivalent to the current, change only additional values)
                        var dta2 = dta.AddDays(1);
                        sp.PeriodFrom = dta2;
                        sp.DataSourceKind = MdmDataSourceKind.Assumed;

                        //Data Update: Val not change, I update only date
                        var updatedItem = service.Create(sp);
                        AssertTrue(updatedItem.Id == lastCurrentId);

                        //Check in current item , if PeriodTo is changed 
                        var dbItem = service.Load(lastCurrentId);
                        Assert.True(dbItem.PeriodFrom == dta && dbItem.PeriodTo == dta2);

                        validate(sp, dbItem, false);
                    }
                    {
                        // Test: change value, test is OK if I have a new item in M_IUTD
                        var dta3 = dta.AddDays(2);
                        sp.PeriodFrom = dta3;
                        //CHANGE VALUE
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "Change", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);
                        sp.RawValue = week.SerializeAsJson(uow.Context);
                        sp.ReceivingDate = null;

                        var createdItem = service.Create(sp);
                        AssertTrue(createdItem.Id != lastCurrentId);

                        lastCurrentId = createdItem.Id;

                        var dbItem = service.Load(lastCurrentId);
                        Validate(dbItem.PeriodFrom, dbItem.PeriodTo, true);

                        validate(sp, dbItem, true);
                    }
                    {
                        // Test: send old datare, test is OK if is applied recalculation algorithm
                        var dtaPrevious = dta.AddHours(-1);
                        sp.PeriodFrom = dtaPrevious;

                        var createdItem = service.Create(sp);
                        AssertTrue(createdItem.Id != lastCurrentId);
                        Validate(createdItem.PeriodFrom, dtaPrevious, true);
                        Validate(createdItem.PeriodFrom, dtaPrevious, true);

                        var currentItem = service.Load(lastCurrentId);
                        AssertTrue(currentItem.Id != createdItem.Id);
                    }
                    {
                        // Test Send tariff default
                        var defaultConfiguration = dta.AddDays(8);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = defaultConfiguration };
                        sp.PeriodFrom = defaultConfiguration;
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "100";
                        sp.RawValue = week.SerializeAsJson(uow.Context);
                        sp.ReceivingDate = null;

                        var createdItem = service.Create(sp);
                        AssertTrue(createdItem.Id != lastCurrentId);

                        lastCurrentId = createdItem.Id;

                        var dbItem = service.Load(lastCurrentId);
                        Validate(dbItem.PeriodFrom, defaultConfiguration, true);
                        Validate(dbItem.PeriodTo, defaultConfiguration, true);
                    }


                    //Check Missing parameter
                    sp.SupplyPointId = null;
                    Assert.Throws<TrnMissingParameterException>(() => service.Create(sp));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public void SupplyPointDataV1ServiceTest_TestRebuild_TariffConfigurationData(int tick)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {

                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;
                    string kut = "00000K";
                    string kse = "00000M";
                    string code = MdmDeviceDataCode.TariffConfiguration;
                    DateTime less2months = DateTime.Now.AddMonths(-2);
                    DateTime dta = new DateTime(less2months.Year, less2months.Month, 1, tick, tick, tick).AddDays(-1);
                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };

                    WeekTariffConfigurationV1 configuration1 = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                    configuration1.TariffCode = "001";
                    List<TariffConfigurationV1> lstConf1 = new System.Collections.Generic.List<TariffConfigurationV1>() { new TariffConfigurationV1() { Code = "First", EndTime = dta.AddDays(1).AddSeconds(-1).TimeOfDay } };
                    configuration1.TariffConfigurations = PopulateTariffConfiguration(lstConf1);
                    WeekTariffConfigurationV1 configuration2 = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                    configuration2.TariffCode = "002";
                    List<TariffConfigurationV1> lstConf2 = new System.Collections.Generic.List<TariffConfigurationV1>() { new TariffConfigurationV1() { Code = "Change", EndTime = dta.AddDays(1).AddSeconds(-1).TimeOfDay } };
                    configuration2.TariffConfigurations = PopulateTariffConfiguration(lstConf2);

                    var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };
                    var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };


                    InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();
                    sp.Id = key.GetId(TestContext.Encryptor);
                    sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                    sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                    sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                    sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                    sp.Code = code;
                    sp.DeviceCommunicationDate = DateTime.Now;
                    sp.Source = MdmExternalDataSource.Hes;
                    sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                    Action<InternalSupplyPointDataV1, DateTime, WeekTariffConfigurationV1> SetPeriod = (internalSupply, date, week) =>
                    {
                        internalSupply.PeriodFrom = date;
                        internalSupply.PeriodTo = date;
                        internalSupply.ReceivingDate = DateTime.Now;
                        internalSupply.RawValue = week.SerializeAsJson(uow.Context);
                    };
                    //Insert 1
                    SetPeriod(sp, dta.AddDays(1), configuration1);
                    var testResult = DeviceDiagnosticAlarmService.Create(sp);


                    //Insert 2 (no change)
                    SetPeriod(sp, dta.AddDays(2), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //Insert 3 (no change)
                    SetPeriod(sp, dta.AddDays(3), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //ADD OLD  change 4 with conf 1

                    //Insert 5 (no change)
                    SetPeriod(sp, dta.AddDays(5), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 6 (change)
                    SetPeriod(sp, dta.AddDays(6), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 7 (no change)
                    SetPeriod(sp, dta.AddDays(7), configuration2);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 8 with conf 1 

                    //Insert 9 (change)
                    SetPeriod(sp, dta.AddDays(9), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 10 (change)
                    SetPeriod(sp, dta.AddDays(10), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 11 (change)
                    SetPeriod(sp, dta.AddDays(11), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 12 with conf 1 

                    //Insert 13 (change)
                    SetPeriod(sp, dta.AddDays(13), configuration2);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //Insert 14
                    SetPeriod(sp, dta.AddDays(14), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //Insert 15 (no change)
                    SetPeriod(sp, dta.AddDays(15), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //Insert 16 (no change)
                    SetPeriod(sp, dta.AddDays(16), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //ADD OLD  change 17 with conf 2

                    //Insert 18 (no change)
                    SetPeriod(sp, dta.AddDays(18), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //TEST REBULD

                    //Insert 4 
                    SetPeriod(sp, dta.AddDays(4), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 8 
                    SetPeriod(sp, dta.AddDays(8), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 12 
                    SetPeriod(sp, dta.AddDays(12), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 17 
                    SetPeriod(sp, dta.AddDays(17), configuration2);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 0 
                    SetPeriod(sp, dta.AddDays(-10), configuration2);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Insert 0 
                    SetPeriod(sp, dta.AddDays(-15), configuration2);
                    DeviceDiagnosticAlarmService.Create(sp);

                    //Reset to First Item inserted
                    SetPeriod(sp, dta.AddDays(1), configuration1);
                    var m_iutd = SupplyPointDataV1MappingHelper.MapInternalSupplyPointDataV1(sp, TestContext);

                    var lstToTest = M_IUTDDB.SearchGreaterOrEqualThanDay(m_iutd.IDN, m_iutd.KUT, m_iutd.CODE, m_iutd.DTA, uow);
                    Assert.True(lstToTest.Count == 7);

                    for (int i = 0; i < lstToTest.Count; i++)
                    {
                        var item = lstToTest[i];
                        int numberOfRow = i + 1;
                        switch (numberOfRow)
                        {
                            case 1:
                                Assert.True(item.DTA == dta.AddDays(1));
                                Assert.True(item.DTU == dta.AddDays(6));
                                break;
                            case 2:
                                Assert.True(item.DTA == dta.AddDays(7));
                                Assert.True(item.DTU == dta.AddDays(7));
                                break;
                            case 3:
                                Assert.True(item.DTA == dta.AddDays(8));
                                Assert.True(item.DTU == dta.AddDays(12));
                                break;
                            case 4:
                                Assert.True(item.DTA == dta.AddDays(13));
                                Assert.True(item.DTU == dta.AddDays(13));
                                break;
                            case 5:
                                Assert.True(item.DTA == dta.AddDays(14));
                                Assert.True(item.DTU == dta.AddDays(17));
                                break;
                            case 6:
                                Assert.True(item.DTA == dta.AddDays(17));
                                Assert.True(item.DTU == dta.AddDays(17));
                                break;
                            case 7:
                                Assert.True(item.DTA == dta.AddDays(18).Date);
                                Assert.True(item.DTU == dta.AddDays(18));
                                break;
                            default:
                                break;
                        }
                    }
                    inTransaction.Cancel = true;
                });
            }
        }

        #region TEST MCDM

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task SupplyPointDataV1ServiceTest_SendToMcdmRebuildNewTariffInExistingdayAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {


                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;
                    string kut = "00000K";
                    string kse = "00000M";
                    string code = MdmDeviceDataCode.TariffConfiguration;
                    DateTime less20Days = DateTime.Now.AddDays(-20);
                    DateTime dta = new DateTime(less20Days.Year, less20Days.Month, less20Days.Day, 4, 5, 6);
                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };

                    var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };
                    var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };

                    InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();
                    sp.Id = key.GetId(TestContext.Encryptor);
                    sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                    sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                    sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                    sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                    sp.Code = code;

                    {
                        sp.DeviceCommunicationDate = DateTime.Now;
                        sp.PeriodFrom = dta;

                        sp.ReceivingDate = DateTime.Now;
                        sp.Source = MdmExternalDataSource.Hes;
                        sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };

                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        // FIRST INSERT
                        var testResult = DeviceDiagnosticAlarmService.Create(sp);

                    }



                    {
                        var firstKey = sp.Id;
                        var dta2 = dta.AddDays(1);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta2 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta2;
                        sp.PeriodTo = dta2;
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        DeviceDiagnosticAlarmService.Create(sp);

                    }

                    {

                        var dta3 = dta.AddDays(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);

                    }

                    {
                        var firstKey = sp.Id;
                        var dta2 = dta.AddDays(3);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta2 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta2;
                        sp.PeriodTo = dta2;
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);
                        //Data Update: Val not change, I update only date
                        DeviceDiagnosticAlarmService.Create(sp);


                    }

                    {
                        // Test Change Val, test is OK if I have a new item in M_IUTD
                        var dta3 = dta.AddDays(4);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);


                    }



                    {
                        var firstKey = sp.Id;
                        var dta2 = dta.AddDays(5);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta2 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta2;
                        sp.PeriodTo = dta2;
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);
                        //Data Update: Val not change, I update only date
                        DeviceDiagnosticAlarmService.Create(sp);
                    }

                    {
                        // Test Change Val, test is OK if I have a new item in M_IUTD
                        var dta3 = dta.AddDays(6);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);

                    }

                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                    {
                        // Test Change Val, test is OK if I have a new item in M_IUTD
                        var dta3 = dta.AddDays(2).AddSeconds(3);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);


                    }
                    {
                        // Test Change Val, test is OK if I have a new item in M_IUTD
                        var dta3 = dta.AddDays(2).AddSeconds(4);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                 new TariffConfigurationV1() { Code = "1", EndTime = dta.AddDays(1).AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.AddDays(1).AddSeconds(-1).TimeOfDay }
                            };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);

                        var test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2) }, uow);
                        Assert.True(test != null && test.DSENTE != null && test.DTA == dta.AddDays(2) && test.DTU == dta.AddDays(2).AddSeconds(3));
                        test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2).AddSeconds(4) }, uow);
                        Assert.True(test != null && test.DSENTE == null && test.DTA == dta.AddDays(2).AddSeconds(4) && test.DTU == dta.AddDays(2).AddSeconds(4));
                        inTransaction.Cancel = true;

                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    inTransaction.Cancel = true;
                });

            }
        }

        [Theory, MemberData(nameof(GetDataGeneratorForMCDMTest))]
        public async Task SupplyPointDataV1ServiceTest_SendToMcdmAsync(CancellationToken cancellationToken, int tick)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                 {

                     CreateIfNotExistSampleCompany(uow);
                     string idn = SampleORM.SampleIDN;

                     var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };

                     var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };

                     string kut = "00000K";
                     string kse = "00000M";
                     string code = MdmDeviceDataCode.TariffConfiguration;
                     DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, tick, tick, 0);
                     //DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-5);
                     M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                     SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                     MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                     UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };
                     InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();

                     {

                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                         sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                         sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                         sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                         sp.Code = code;


                         sp.DeviceCommunicationDate = DateTime.Now;


                         sp.PeriodFrom = dta;
                         sp.PeriodTo = dta;
                         sp.ReceivingDate = DateTime.Now;
                         sp.Source = MdmExternalDataSource.Hes;
                         sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                         WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         // FIRST INSERT
                         var testResult = DeviceDiagnosticAlarmService.Create(sp);
                     }
                     {
                         var dta3 = dta.AddDays(1);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;

                         //CHANGE VALUE
                         WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }
                     {
                         var dta3 = dta.AddDays(2);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;

                         //CHANGE VALUE
                         WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }
                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                     //TEST
                     var test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(1));
                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == test.DTA);

                     {
                         var dta3 = dta.AddDays(3);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;

                         //No CHANGE VALUE
                         WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }
                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                     //TEST
                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(3));

                     {
                         var dta3 = dta.AddDays(6);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }

                     {
                         var dta3 = dta.AddDays(7);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }

                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(6));

                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(7) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(7));

                     {
                         var dta3 = dta.AddDays(4);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "3", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "6", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }

                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(4));

                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(4) }, uow);
                     Assert.True(test != null && test.DSENTE == null && test.DTU == dta.AddDays(4));

                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.Date.AddDays(5) }, uow);
                     Assert.True(test != null && test.DSENTE == null && test.DTU == dta.AddDays(6));


                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                     {
                         var dta3 = dta.AddDays(5);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }

                     //repeat data
                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                     {
                         var dta3 = dta.AddDays(5);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }
                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(5) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(5));

                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.Date.AddDays(6) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(6));

                     {
                         var dta3 = dta.AddDays(7);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }
                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(7) }, uow);
                     Assert.True(test != null && test.DSENTE != null && test.DTU == dta.AddDays(7));


                     {
                         var dta3 = dta.AddDays(7);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }
                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);


                     ////TEST tariff Default
                     //{
                     //    var dta3 = dta.AddDays(8);
                     //    key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                     //    sp.Id = key.GetId(TestContext.Encryptor);
                     //    sp.PeriodFrom = dta3;
                     //    sp.PeriodTo = dta3;

                     //    var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                     //    week.TariffCode = "000";
                     //    sp.RawValue = week.SerializeAsJson(uow.Context);

                     //    sp.ReceivingDate = null;
                     //    DeviceDiagnosticAlarmService.Create(sp);
                     //}
                     //await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);


                     //Test send in rebuilder row
                     {
                         var dta3 = dta.Date.AddDays(6);
                         key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                         sp.Id = key.GetId(TestContext.Encryptor);
                         sp.PeriodFrom = dta3;
                         sp.PeriodTo = dta3;
                         //Test Change Value
                         var week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                         week.TariffCode = "000";
                         var lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                         week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                         sp.RawValue = week.SerializeAsJson(uow.Context);

                         sp.ReceivingDate = null;
                         DeviceDiagnosticAlarmService.Create(sp);
                     }


                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.Date.AddDays(6) }, uow);
                     Assert.True(test != null && test.DSENTE == null && test.DTA == dta.Date.AddDays(6) && test.DTU == dta.Date.AddDays(6));
                     test = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(6) }, uow);
                     Assert.True(test != null && test.DSENTE == null && test.DTA == dta.AddDays(6) && test.DTU == dta.AddDays(6));
                     await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                     //TEST FAKE RawValue
                     {
                         bool passed = true;
                         try
                         {
                             var dta3 = dta.AddDays(8);
                             key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                             sp.Id = key.GetId(TestContext.Encryptor);
                             sp.PeriodFrom = dta3;
                             sp.PeriodTo = dta3;

                             sp.RawValue = "fake";

                             sp.ReceivingDate = null;
                             DeviceDiagnosticAlarmService.Create(sp);
                             passed = false;
                         }
                         catch (Exception ex)
                         {
                             _ = ex;
                         }
                         Assert.True(passed, "Raw Value not valid");
                     }

                     inTransaction.Cancel = true;
                 });
            }
        }

        //RUN TEST change tariff in the same day
        [Theory, MemberData(nameof(GetDataGeneratorForMCDMTest))]
        public async Task SupplyPointDataV1ServiceTest_SendToMcdmWithTwotariffInOnDayAsync(CancellationToken cancellationToken, int hour)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;

                    var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };
                    var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };

                    string kut = "00000K";
                    string kse = "00000M";
                    string code = MdmDeviceDataCode.TariffConfiguration;
                    DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, hour, 0, 0);

                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };
                    InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();

                    {

                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                        sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                        sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                        sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                        sp.Code = code;


                        sp.DeviceCommunicationDate = DateTime.Now;


                        sp.PeriodFrom = dta;
                        sp.PeriodTo = dta;
                        sp.ReceivingDate = DateTime.Now;
                        sp.Source = MdmExternalDataSource.Hes;
                        sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        var testResult = DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddHours(1);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }

                    M_IUTD m_iutdTobeSent = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddHours(2) }, uow);
                    M_IUTD m_iutdValid = M_IUTDDB.LoadValidByDate(idn, kut, MdmSupplyPointDataCode.TariffConfiguration, dta.AddHours(2), uow);

                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    Assert.True(m_iutdTobeSent.DSENTE == null && m_iutdValid.DTA == dta.AddHours(2));

                    inTransaction.Cancel = true;
                });
            }
        }

        //RUN TEST for rebuilding rates arriving on the same day (Date equal DTA.Date)
        [Theory, MemberData(nameof(GetDataGeneratorForMCDMTest))]
        public async Task SupplyPointDataV1ServiceTest_SendToMcdmWithTwotariffInOnDay2Async(CancellationToken cancellationToken, int hour)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;

                    var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };

                    var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };

                    string kut = "00000K";
                    string kse = "00000M";
                    string code = MdmDeviceDataCode.TariffConfiguration;
                    DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, hour, 0, 0);
                    //DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-5);
                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };
                    InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();

                    {
                        //TARIFF1
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                        sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                        sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                        sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                        sp.Code = code;
                        sp.DeviceCommunicationDate = DateTime.Now;

                        sp.PeriodFrom = dta;
                        sp.PeriodTo = dta;
                        sp.ReceivingDate = DateTime.Now;
                        sp.Source = MdmExternalDataSource.Hes;
                        sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        var testResult = DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddHours(5);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }

                    M_IUTD m_iutdTobeSent = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddHours(2) }, uow);
                    M_IUTD m_iutdValid = M_IUTDDB.LoadValidByDate(idn, kut, MdmSupplyPointDataCode.TariffConfiguration, dta.AddHours(2), uow);

                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    Assert.True(m_iutdTobeSent.DSENTE == null && m_iutdValid.DTA == dta.AddHours(5));

                    inTransaction.Cancel = true;
                });
            }
        }

        //RUN TEST for rate reconstruction (with rate change) arriving at the date of the last update (DTU) 
        [Theory, MemberData(nameof(GetDataGeneratorForMCDMTest))]
        public async Task SupplyPointDataV1ServiceTest_SendToMcdmWithTwotariffInOnDay3Async(CancellationToken cancellationToken, int hour)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;

                    var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };

                    var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };

                    string kut = "00000K";
                    string kse = "00000M";
                    string code = MdmDeviceDataCode.TariffConfiguration;
                    DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, hour, 0, 0);

                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };
                    InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();

                    {
                        //TARIFF1
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                        sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                        sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                        sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                        sp.Code = code;
                        sp.DeviceCommunicationDate = DateTime.Now;

                        sp.PeriodFrom = dta;
                        sp.PeriodTo = dta;
                        sp.ReceivingDate = DateTime.Now;
                        sp.Source = MdmExternalDataSource.Hes;
                        sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        var testResult = DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddDays(2).AddHours(5);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddDays(2).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }

                    M_IUTD m_iutdTobeSent = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2).AddHours(2) }, uow);
                    M_IUTD m_iutdValid = M_IUTDDB.LoadValidByDate(idn, kut, MdmSupplyPointDataCode.TariffConfiguration, dta.AddDays(2).AddHours(2), uow);

                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    Assert.True(m_iutdTobeSent.DSENTE == null && m_iutdValid.DTA == dta.AddDays(2).AddHours(5));

                    inTransaction.Cancel = true;
                });
            }
        }

        //RUN TEST for rate reconstruction (with rate change) arriving at a date > DTA and < of the DTU of the reference rate already recorded 
        [Theory, MemberData(nameof(GetDataGeneratorForMCDMTest))]
        public async Task SupplyPointDataV1ServiceTest_SendToMcdmWithTwotariffInOnDay4Async(CancellationToken cancellationToken, int tick)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;

                    var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };

                    var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };

                    string kut = "00000K";
                    string kse = "00000M";
                    string code = MdmDeviceDataCode.TariffConfiguration;
                    DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, tick, tick, 0);
                    //DateTime dta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(-5);
                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };
                    InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();

                    {
                        //TARIFF1
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                        sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                        sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                        sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                        sp.Code = code;
                        sp.DeviceCommunicationDate = DateTime.Now;

                        sp.PeriodFrom = dta;
                        sp.PeriodTo = dta;
                        sp.ReceivingDate = DateTime.Now;
                        sp.Source = MdmExternalDataSource.Hes;
                        sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddDays(1).AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddDays(1).AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        var testResult = DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddDays(4).AddHours(5);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                    {
                        var dta3 = dta.AddDays(2).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }

                    M_IUTD m_iutdTobeSent = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(2).AddHours(2) }, uow);
                    M_IUTD m_iutdValid = M_IUTDDB.LoadValidByDate(idn, kut, MdmSupplyPointDataCode.TariffConfiguration, dta.AddDays(2).AddHours(2), uow);

                    M_IUTD m_iutdTobeSent2 = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.Date.AddDays(3) }, uow);
                    M_IUTD m_iutdValid2 = M_IUTDDB.LoadValidByDate(idn, kut, MdmSupplyPointDataCode.TariffConfiguration, dta.AddDays(3), uow);

                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    Assert.True(m_iutdTobeSent.DSENTE == null && m_iutdValid.DTA == m_iutdTobeSent.DTA);
                    Assert.True(m_iutdTobeSent2.DSENTE == null && m_iutdValid2.DTA == m_iutdTobeSent2.DTA);


                    {
                        var dta3 = dta.AddDays(3).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddDays(3).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }


                    m_iutdTobeSent = M_IUTDDB.Load(new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta.AddDays(3).AddHours(2) }, uow);
                    Assert.True(m_iutdTobeSent.DSENTE != null);

                    {
                        var dta3 = dta.AddDays(5).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }

                    {
                        var dta3 = dta.AddDays(6).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                    {
                        var dta3 = dta.AddDays(10).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.AddDays(8).AddHours(2);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);





                    {
                        var dta3 = dta.Date.AddDays(14);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    {
                        var dta3 = dta.Date.AddDays(18);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "2", EndTime = dta.Date.AddSeconds(-3600).TimeOfDay },
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.Date.AddDays(16);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "1", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "5", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);

                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    {
                        var dta3 = dta.Date.AddDays(17);
                        key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta3 };
                        sp.Id = key.GetId(TestContext.Encryptor);
                        sp.PeriodFrom = dta3;
                        sp.PeriodTo = dta3;

                        //CHANGE VALUE
                        WeekTariffConfigurationV1 week = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                        week.TariffCode = "000";
                        List<TariffConfigurationV1> lstConf = new System.Collections.Generic.List<TariffConfigurationV1>() {
                                new TariffConfigurationV1() { Code = "4", EndTime = dta.Date.AddSeconds(-900).TimeOfDay },
                                new TariffConfigurationV1() { Code = "6", EndTime = dta.Date.AddSeconds(-1).TimeOfDay }
                             };
                        week.TariffConfigurations = PopulateTariffConfiguration(lstConf);

                        sp.RawValue = week.SerializeAsJson(uow.Context);

                        sp.ReceivingDate = null;
                        DeviceDiagnosticAlarmService.Create(sp);
                    }
                    await DeviceDiagnosticAlarmService.SendToMCDMAsync(10, 10, cancellationToken).ConfigureAwait(false);
                    inTransaction.Cancel = true;
                });
            }
        }

        #endregion

        [Fact]
        public void SupplyPointDataV1ServiceTest_GetLastTwoConfiguration()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CreateIfNotExistSampleCompany(uow);
                    string idn = SampleORM.SampleIDN;

                    CleanUpDbTables(uow, "UTE");

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    UTE uteCreated = UTEDB.Create(ute, uow);

                    string kut = uteCreated.KUT;
                    string kse = "000000";
                    string code = MdmDeviceDataCode.TariffConfiguration;
                    DateTime less2months = DateTime.Now.AddMonths(-2);
                    DateTime dta = new DateTime(less2months.Year, less2months.Month, 1, less2months.Hour, less2months.Minute, 0).AddDays(-1);
                    M_IUTDKEY key = new M_IUTDKEY() { IDN = idn, KUT = kut, CODE = code, DTA = dta };
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
                    MSEKEY keyMse = new MSEKEY() { IDN = idn, KSE = kse };
                    UTEKEY keyUte = new UTEKEY() { IDN = idn, KUT = kut };
                    WeekTariffConfigurationV1 configuration1 = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                    configuration1.TariffCode = "001";
                    List<TariffConfigurationV1> lstConf1 = new System.Collections.Generic.List<TariffConfigurationV1>() { new TariffConfigurationV1() { Code = "First", EndTime = dta.AddDays(1).AddSeconds(-1).TimeOfDay } };
                    configuration1.TariffConfigurations = PopulateTariffConfiguration(lstConf1);
                    WeekTariffConfigurationV1 configuration2 = new WeekTariffConfigurationV1() { TariffConfigurations = new System.Collections.Generic.List<DayTariffConfigurationV1>() };
                    configuration2.TariffCode = "002";
                    List<TariffConfigurationV1> lstConf2 = new System.Collections.Generic.List<TariffConfigurationV1>() { new TariffConfigurationV1() { Code = "Change", EndTime = dta.AddDays(1).AddSeconds(-1).TimeOfDay } };
                    configuration2.TariffConfigurations = PopulateTariffConfiguration(lstConf2);

                    var DeviceDiagnosticAlarmRepo = new SupplyPointDataV1DbRepository() { UnitOfWork = uow };
                    var DeviceDiagnosticAlarmService = new SupplyPointDataV1Service(DeviceDiagnosticAlarmRepo) { UnitOfWork = uow };


                    InternalSupplyPointDataV1 sp = new InternalSupplyPointDataV1();
                    sp.Id = key.GetId(TestContext.Encryptor);
                    sp.CompanyId = keySinfo.GetId(TestContext.Encryptor);
                    sp.SupplyPointId = keyUte.GetId(TestContext.Encryptor);
                    sp.DeviceId = keyMse.GetId(TestContext.Encryptor);
                    sp.Category = MdmSupplyPointDataCategory.MeasureConfiguration;
                    sp.Code = code;
                    sp.DeviceCommunicationDate = DateTime.Now;
                    sp.Source = MdmExternalDataSource.Hes;
                    sp.StorageKind = MdmSupplyPointDataStorageKind.Changes;

                    Action<InternalSupplyPointDataV1, DateTime, WeekTariffConfigurationV1> SetPeriod = (internalSupply, date, week) =>
                    {
                        internalSupply.PeriodFrom = date;
                        internalSupply.PeriodTo = date;
                        internalSupply.ReceivingDate = DateTime.Now;
                        internalSupply.RawValue = week.SerializeAsJson(uow.Context);
                    };
                    //Insert 1
                    SetPeriod(sp, dta.AddDays(1), configuration1);
                    var testResult = DeviceDiagnosticAlarmService.Create(sp);


                    //Insert 2 (change)
                    SetPeriod(sp, dta.AddDays(2), configuration2);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //Insert 3 (change)
                    SetPeriod(sp, dta.AddDays(3), configuration1);
                    DeviceDiagnosticAlarmService.Create(sp);


                    //ADD OLD  change 4 with conf 1

                    //Insert 5 (no change)
                    SetPeriod(sp, dta.AddDays(5), configuration2);
                    DeviceDiagnosticAlarmService.Create(sp);

                    var test = M_IUTDDB.SearchLesserOrEqualThanDay(keySinfo.IDN, keyUte.KUT, code, dta.AddDays(4), 2, uow);
                    var test2 = M_IUTDDB.SearchLesserOrEqualThanDay(new CrossPlatform.Core.Abstractions.Data.TrnStringFilter(uteCreated.CODUTE), code, dta.AddDays(4), 2, uow);

                    Assert.True(test[0].DTA == dta.AddDays(3));
                    Assert.True(test[1].DTA == dta.AddDays(2));
                    Assert.True(test2[0].DTA == dta.AddDays(3));
                    Assert.True(test2[1].DTA == dta.AddDays(2));

                    inTransaction.Cancel = true;
                });
            }
        }

        private List<DayTariffConfigurationV1> PopulateTariffConfiguration(List<TariffConfigurationV1> configurations)
        {
            List<DayTariffConfigurationV1> week = new List<DayTariffConfigurationV1>();
            week.Add(new DayTariffConfigurationV1()
            {
                Day = MdmTariffDay.Monday,
                Configurations = configurations
            });
            week.Add(new DayTariffConfigurationV1()
            {
                Day = MdmTariffDay.Tuesday,
                Configurations = configurations
            });
            week.Add(new DayTariffConfigurationV1()
            {
                Day = MdmTariffDay.Wednesday,
                Configurations = configurations
            });
            week.Add(new DayTariffConfigurationV1()
            {
                Day = MdmTariffDay.Thursday,
                Configurations = configurations
            });
            week.Add(new DayTariffConfigurationV1()
            {
                Day = MdmTariffDay.Friday,
                Configurations = configurations
            });
            week.Add(new DayTariffConfigurationV1()
            {
                Day = MdmTariffDay.Saturday,
                Configurations = configurations
            });
            week.Add(new DayTariffConfigurationV1()
            {
                Day = MdmTariffDay.Sunday,
                Configurations = configurations
            });
            return week;
        }

        private void CreateIfNotExistSampleCompany(MdmV1UnitOfWork uow)
        {
            try
            {
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                CompanyV1Service svcCompanies = new CompanyV1Service(repoCompanies) { UnitOfWork = uow };

                CompanyV1 sampleCompany = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                var createdItem = svcCompanies.Create(sampleCompany).Data;
            }
            catch (Exception)
            {

            }
        }
    }
}
