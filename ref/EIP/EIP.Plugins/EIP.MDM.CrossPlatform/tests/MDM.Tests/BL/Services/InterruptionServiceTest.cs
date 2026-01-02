using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_INTR;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Interruptions;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class InterruptionServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void VoltageInterruptionServiceV1()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                DateTime receivingDate = System.DateTime.Now;
                string idSample3 = "T01";
                string idSampleKse = "T0100K";
                string idSampleKut = "T0100U";
                int elementsCount = 6;
                uow.Transactional(inTransaction =>
                {
                    List<InternalElectricInterruptionV1> interruptions = new List<InternalElectricInterruptionV1>();
                    for (int i = 0; i < elementsCount; i++)
                    {
                        interruptions.Add(CreateMockData(SampleORM.SampleIDN, idSampleKut, idSampleKse, idSample3, receivingDate.AddDays(-i), uow));
                    }
                    InterruptionV1DbRepository repo = new InterruptionV1DbRepository() { UnitOfWork = uow };

                    InterruptionV1Service interruption = new InterruptionV1Service(repo) { UnitOfWork = uow };

                    List<InternalElectricInterruptionV1> result = interruption.CreateForDataSet(interruptions);

                    List<M_INTR> test = M_INTRDB.Search(SampleORM.SampleIDN, idSampleKut, idSampleKse, uow);
                    Assert.True(test.Count == elementsCount);

                    var ordered = test.Select(tt => tt.GetId(uow.Encryptor)).OrderBy(tt => tt).ToList();
                    var inserted = result.OrderBy(tt => tt.Id).ToList();
                    for (int i = 0; i < inserted.Count; i++)
                    {
                        Assert.True(ordered[i] == inserted[i].Id);
                    }

                    //Test Single Insert
                    interruptions.ForEach(tt => tt.Id = "");
                    interruptions.Add(CreateMockData(SampleORM.SampleIDN, idSampleKut, idSampleKse, idSample3, receivingDate.AddDays(elementsCount), uow));
                    result = interruption.CreateForDataSet(interruptions);

                    test = M_INTRDB.Search(SampleORM.SampleIDN, idSampleKut, idSampleKse, uow);
                    ordered = test.Select(tt => tt.GetId(uow.Encryptor)).OrderBy(tt => tt).ToList();
                    inserted = result.OrderBy(tt => tt.Id).ToList();
                    for (int i = 0; i < inserted.Count; i++)
                    {
                        Assert.True(ordered[i] == inserted[i].Id);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void VoltageInterruptionServiceV1_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repository = new InterruptionV1DbRepository() { UnitOfWork = uow };
                    var service = new InterruptionV1Service(repository) { UnitOfWork = uow };

                    Action<ElectricInterruptionV1, InternalElectricInterruptionV1> validateInterruption = (loadedInterruption, createdInterruption) =>
                    {
                        Assert.True(loadedInterruption.StartDate == createdInterruption.RawData.StartDate);
                        Assert.True(loadedInterruption.Kind == createdInterruption.RawData.Kind);
                        Assert.True(loadedInterruption.Phase == createdInterruption.RawData.Phase);
                        Assert.True(loadedInterruption.DurationSecs.ToString() == createdInterruption.RawData.DurationSecs.ToString());
                        Assert.True(loadedInterruption.SupplyPoint.Id == createdInterruption.SupplyPointId);
                    };

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                    var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? MSEDB.Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);

                    List<InternalElectricInterruptionV1> sampleInterruptions = new List<InternalElectricInterruptionV1>();

                    string sampleKse_A = mse.KSE;
                    string sampleKut_A = ute.KUT;
                    string sampleksmcd_A = "T0A000";
                    DateTime receivingDate_A = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 14, 00, 00);

                    InternalElectricInterruptionV1 interruptionA = CreateMockData(sinfo.IDN, sampleKut_A, sampleKse_A, sampleksmcd_A, receivingDate_A, uow);
                    interruptionA.RawData.DurationSecs = 15;
                    interruptionA.RawData.Kind = MdmElectricInterruptionKind.PowerFailure;
                    interruptionA.RawData.Phase = MdmElectricPowerPhase.L1;
                    sampleInterruptions.Add(interruptionA);

                    string sampleKse_B = mse.KSE;
                    string sampleKut_B = ute.KUT;
                    string sampleksmcd_B = "T0B000";
                    DateTime receivingDate_B = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 16, 30, 15);

                    InternalElectricInterruptionV1 interruptionB = CreateMockData(sinfo.IDN, sampleKut_B, sampleKse_B, sampleksmcd_B, receivingDate_B, uow);
                    interruptionB.RawData.DurationSecs = 55;
                    interruptionB.RawData.Kind = MdmElectricInterruptionKind.PowerFailure;
                    interruptionB.RawData.Phase = MdmElectricPowerPhase.L2;
                    sampleInterruptions.Add(interruptionB);

                    string sampleKse_C = mse.KSE;
                    string sampleKut_C = ute.KUT;
                    string sampleksmcd_C = "T0C000";
                    DateTime receivingDate_C = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 22, 50, 55);

                    InternalElectricInterruptionV1 interruptionC = CreateMockData(sinfo.IDN, sampleKut_C, sampleKse_C, sampleksmcd_C, receivingDate_C, uow);
                    interruptionC.RawData.DurationSecs = 3;
                    interruptionC.RawData.Kind = MdmElectricInterruptionKind.VoltageInterruption;
                    interruptionC.RawData.Phase = MdmElectricPowerPhase.L3;
                    sampleInterruptions.Add(interruptionC);

                    List<InternalElectricInterruptionV1> createdInterruptions = service.CreateForDataSet(sampleInterruptions);
                    AssertObjectsEqual(sampleInterruptions, createdInterruptions);

                    ElectricInterruptionV1Filters filters = new();
                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    var companyId = new SINFOKEY { IDN = SampleORM.SampleIDN }.GetId(uow.Context.Encryptor);
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    filters.CompanyId = new TrnStringArrayFilter(companyId);
                    filters.StartDate = new TrnDateTimeFilter()
                    {
                        FromValue = receivingDate_A,
                        Mode = TrnFilterMode.Between,
                        ToValue = receivingDate_C,
                    };

                    var searchedInterruptions = service.Search(filters, settings);
                    Assert.True(searchedInterruptions.Count() == 3, "Search didn't return three companies");

                    foreach (var item in searchedInterruptions)
                    {
                        if (item.StartDate == interruptionA.RawData.AcquisitionDate)
                            validateInterruption(item, interruptionA);

                        if (item.StartDate == interruptionB.RawData.AcquisitionDate)
                            validateInterruption(item, interruptionB);

                        if (item.StartDate == interruptionC.RawData.AcquisitionDate)
                            validateInterruption(item, interruptionC);
                    }

                    filters.Kind = new TrnEnumArrayFilter(searchedInterruptions.First().Kind.Value.GetDbValue()) { Mode = TrnFilterMode.Equal };
                    filters.Kind.Value.Add(searchedInterruptions.First().Kind.Value.Value);
                    filters.SupplyPointCode = new TrnStringArrayFilter(searchedInterruptions.First().SupplyPoint.Code);
                    filters.DeviceSerialNumber = new TrnStringArrayFilter(searchedInterruptions.First().Device.SerialNumber);
                    filters.StartDate = new TrnDateTimeFilter() { FromValue = receivingDate_A, Mode = TrnFilterMode.Between, ToValue = receivingDate_A };
                    filters.DurationSecs = new TrnIntFilter() { FromValue = (int)interruptionA.RawData.DurationSecs, ToValue = (int)interruptionA.RawData.DurationSecs, Mode = TrnFilterMode.Between };

                    searchedInterruptions = service.Search(filters, settings);

                    Assert.True(searchedInterruptions.Count() == 1, "Search didn't return one company");
                    validateInterruption(searchedInterruptions.FirstOrDefault(), interruptionA);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void VoltageInterruptionServiceV1_SearchForReport()
        {
            using var uow = DependencyResolverV1.GetInterruptionV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                var repository = new InterruptionV1DbRepository() { UnitOfWork = uow };
                var service = new InterruptionV1Service(repository) { UnitOfWork = uow };

                var filters = new ElectricInterruptionV1Filters();

                filters.CompanyId = new TrnStringArrayFilter(companyId);
                filters.StartDate = new TrnDateTimeFilter()
                {
                    Mode = TrnFilterMode.Between,
                    FromValue = new DateTime(2022, 01, 01),
                    ToValue = new DateTime(2023, 01, 31)
                };

                var constraints = new InterruptionV1Constraints() { Service = MdmServiceKind.Electric };

                var searchedItems = service.Search(filters, new TrnSearchSettingsV1());
               
                AssertTrue(searchedItems.Count() == 3);

                var reportSettings = new TrnReportSettingsV1()
                {
                    FileKind = TrnWebApiFileKind.Excel,
                    Target = TrnOperationTarget.ReportForDownload,
                    Properties = new TrnPropertyInfo[]
                    {
                                new TrnPropertyInfo(MdmProperty.Device, "Device"),
                                new TrnPropertyInfo(MdmProperty.Phase, "Phase"),
                                new TrnPropertyInfo(MdmProperty.DurationSecs, "Duration"),
                                new TrnPropertyInfo(MdmProperty.SupplyPoint, "PdM"),
                                new TrnPropertyInfo(MdmProperty.StatisticsDescription, "Summary"),
                    }
                };

                var TrnDtoReport = service.SearchForReport(constraints, filters, reportSettings);

                Assert.NotEmpty(TrnDtoReport);

                foreach (var report in TrnDtoReport)
                {
                    Func<WebElectricInterruptionV1> GetExpectedItem = () =>
                    {
                        string deviceSerialNumber = string.Empty;
                        string supplyPointCode = string.Empty;

                        if (report.TryGetValue("device_SerialNumber", out object value))
                            deviceSerialNumber = report["device_SerialNumber"].ToString();

                        if (report.TryGetValue("supplyPoint_Code", out value))
                            supplyPointCode = report["supplyPoint_Code"].ToString();

                        return searchedItems.Find(elm =>
                                                 elm.SupplyPoint.Code == supplyPointCode &&
                                                 elm.Device.SerialNumber == deviceSerialNumber);
                    };

                    WebElectricInterruptionV1 expectedItem = GetExpectedItem();

                    if (report.TryGetValue("device_SerialNumber", out object value))
                    {
                        var dtoValue = report["device_SerialNumber"].ToString();
                        Assert.True(dtoValue == expectedItem.Device.SerialNumber);
                    };

                    if (report.TryGetValue("supplyPoint_Id", out value))
                    {
                        var dtoValue = report["supplyPoint_Id"].ToString();
                        Assert.True(dtoValue == expectedItem.SupplyPoint.Id);
                    };

                    if (report.TryGetValue("supplyPoint_Code", out value))
                    {
                        var dtoValue = report["supplyPoint_Code"].ToString();
                        Assert.True(dtoValue == expectedItem.SupplyPoint.Code);
                    };

                    if (report.TryGetValue("phase_Value", out value))
                    {
                        var dtoValue = (MdmElectricPowerPhase)report["phase_Value"];
                        Assert.True(dtoValue == expectedItem.Phase.Value.Value);
                    };

                    if (report.TryGetValue("DurationSecs", out value))
                    {
                        var dtoValue = (ulong)report["DurationSecs"];
                        Assert.True(dtoValue == expectedItem.DurationSecs);
                    };

                    if (report.TryGetValue("StatisticsDescription", out value))
                    {
                        var dtoValue = (string)report["StatisticsDescription"];
                        Assert.True(dtoValue == expectedItem.StatisticsDescription);
                    };
                }

                inTransaction.Cancel = true;
            });
        }

        public InternalElectricInterruptionV1 CreateMockData(string idn, string kut, string kse, string kscmd, DateTime dateRef, MdmV1UnitOfWork uow)
        {
            var element = new InternalElectricInterruptionV1();
            SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };
            M_SCMDKEY keyCommand = new M_SCMDKEY() { IDN = idn, KSCMD = kscmd };
            MSEKEY keyDeviceId = new MSEKEY() { IDN = idn, KSE = kse };
            UTEKEY keySupplyPointId = new UTEKEY() { IDN = idn, KUT = kut };

            element.ReceivingDate = dateRef;
            element.CommandId = keyCommand.GetId(uow.Context.Encryptor);
            element.CompanyId = keySinfo.GetId(uow.Context.Encryptor);
            element.DeviceId = keyDeviceId.GetId(uow.Context.Encryptor);
            element.Id = "";
            element.RawData = new ElectricInterruptionRawDataV1()
            {
                AcquisitionDate = element.ReceivingDate,
                DeviceSerialNumber = SampleORM.SampleCODMSE,
                DurationSecs = 3,
                Kind = MdmElectricInterruptionKind.PowerFailure,
                Phase = MdmElectricPowerPhase.L1,
                RemoteReadingId = "BBBB",
                StartDate = element.ReceivingDate,
                Statistics = new ElectricInterruptionStatisticsV1()
                {
                    LongVoltageInterruptionsCount = 3,
                    LongVoltageInterruptionsSecs = 15,
                    ShortVoltageInterruptionsCount = 6,
                    ShortVoltageInterruptionsSecs = 43,
                    TransientVoltageInterruptionsCount = 8,
                    TransientVoltageInterruptionsSecs = 13
                },
                SupplyPointCode = SampleORM.SampleCODUTE,
            };

            element.SupplyPointId = keySupplyPointId.GetId(uow.Context.Encryptor);
            return element;
        }
    }
}