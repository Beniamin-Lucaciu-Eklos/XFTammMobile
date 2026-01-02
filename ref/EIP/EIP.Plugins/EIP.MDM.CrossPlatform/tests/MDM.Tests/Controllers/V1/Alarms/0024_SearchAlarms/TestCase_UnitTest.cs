using crypto;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http.Filters;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms.AlarmInfo;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Alarms;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.Alarms
{
    [Collection(NonParallelCollection)]
    public class AlarmTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> dataSet = AlarmV1MemberData.GetTestCaseData();

        [Theory(DisplayName = "0024 - Ricerca allarmi EE"), MemberData(nameof(dataSet))]
        public void Functionaltest_0024_Search(MemberData dataSet)
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var settings = new TrnSearchSettingsV1();

                    dataSet.filters.CompanyId = dataSet.filters.CompanyId ?? new TrnStringArrayFilter(companyId);
                    dataSet.filters.StartDate = dataSet.filters.StartDate ?? new TrnDateTimeFilter(new DateTime(2022, 09, 01), new DateTime(2022, 09, 30, 23, 59, 59), StringDateMode.yyyyMMdd) { Mode = TrnFilterMode.Between };

                    Func<WebAlarmV1Filters, TrnSearchSettingsV1, List<WebAlarmV1>> search = (filters, settings) =>
                    {
                        WebAlarmV1Controller controller = new WebAlarmV1Controller(uow).SetupForTest();
                        var result = controller.Search(MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                        HttpResponseMessage responseSearch = result.ExecuteAsync(CancellationToken.None).Result;
                        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                        return result.Content.Data.ConvertTo<List<WebAlarmV1>>();
                    };

                    Action<List<ExpectedOutput>, List<WebAlarmV1>, string> validateTest = (expecteds, searchedItems, testDescription) =>
                    {
                        Assert.True(expecteds.Count() == searchedItems.Count());

                        foreach (var expected in expecteds)
                        {
                            var item = searchedItems.Where(el => expected.DeviceSerialNumber.Contains(el.Device.SerialNumber) &&
                             expected.Value == el.Value && expected.Status == el.Status).FirstOrDefault();

                            Assert.True(expected.SupplyPointCode == item.SupplyPoint.Code, $"{testDescription} SupplyPointCode condition");
                            Assert.True(expected.Category == item.Category.Value, $"{testDescription} Category condition");
                            Assert.True(expected.DeviceSerialNumber == item.Device.SerialNumber, $"{testDescription} DeviceSerialNumber condition");
                            Assert.True(expected.HesProtocolCode == item.Device.HesProtocol.Code, $"{testDescription} HesProtocolCode condition");
                            Assert.True(expected.PhysicalDeliveryPointsCategory == item.SupplyPoint.FurtherInfo.PhysicalDeliveryPointsCategory.Value, $"{testDescription} PhysicalDeliveryPointsCategory condition");
                            Assert.True(expected.Severity == item.Severity.Value, $"{testDescription} Severity condition");
                            Assert.True(expected.Source == item.Source.Value, $"{testDescription} Source condition");
                            Assert.True(expected.Value == item.Value, $"{testDescription} Value condition");
                            Assert.True(expected.Status == item.Status.Value, $"{testDescription} Status condition");
                        }
                    };

                    var searchedItems = search(dataSet.filters, settings);
                    validateTest(dataSet.ExpectedOutput, searchedItems, dataSet.description);

                    inTransaction.Cancel = true;
                });
            }
        }



        [Theory(DisplayName = "Ricerca allarmi Further Info")]
        [InlineData(MdmAlarmValue.DeviceCommunicationStability)]
        [InlineData(MdmAlarmValue.FailedDeviceCommunications)]
        [InlineData(MdmAlarmValue.MissingDeviceCommunications)]
        [InlineData(MdmAlarmValue.AnomalousSamples)]
        [InlineData(MdmAlarmValue.InvalidSamples)]
        [InlineData(MdmAlarmValue.InvalidTotalizers)]
        [InlineData(MdmAlarmValue.DaysWithoutConsumption)]
        [InlineData(MdmAlarmValue.ClockMisalignment)]
        [InlineData((int)Tamm.Abstractions.MdmDeviceEvent.ClockSynchroOK)]
        public void Functionaltest_Search_FurtherInfo(int alarmValue)
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "sinfo", "mse", "m_alm", "m_almo", "m_alms");

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                    var companyId = sinfo.GetId(uow.Encryptor);

                    var now = DateTime.Now;
                    var sampleKse = "000001";

                    var qb = uow.CreateQueryBuilder();
                    M_ALMDB.Create(new M_ALM()
                    {
                        KSE = sampleKse,
                        VAL = alarmValue,
                        TYP = MdmAlarmType.NotDefined,
                        IDN = SampleORM.SampleIDN,
                        SRC = MdmAlarmSource.Device,
                        CAT = MdmAlarmCategory.Communications,
                        SEV = MdmAlarmSeverity.Medium,
                        DTS = now,
                        UCD = now,
                        UPD = null
                    }, uow);
                    qb.Append($"select * from M_ALM where KSE = '{sampleKse}'");
                    var malm = qb.Search<M_ALM>().First();

                    string finfo = null;
                    int val1 = 12;
                    int val2 = 13;
                    switch (alarmValue)
                    {
                        case MdmAlarmValue.DeviceCommunicationStability:
                            finfo = new InternalCommunicationStabilityAlarmFurtherInfoV1()
                            {
                                DaysWithoutSuccessCommunications = val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case MdmAlarmValue.FailedDeviceCommunications:
                            finfo = new InternalConsecutiveKOAlarmFurtherInfoV1()
                            {
                                ConsecutiveKOs = (uint)val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case MdmAlarmValue.MissingDeviceCommunications:
                            finfo = new InternalMissingCommunicationsAlarmFurtherInfoV1()
                            {
                                DaysWithoutCommunications = val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case MdmAlarmValue.AnomalousSamples:
                            finfo = new InternalAnomalousTraceAlarmFurtherInfoV1()
                            {
                                AnomalousTraceCount = val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case MdmAlarmValue.InvalidSamples:
                            finfo = new InternalInvalidTraceAlarmFurtherInfoV1()
                            {
                                InvalidTraceCount = val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case MdmAlarmValue.InvalidTotalizers:
                            finfo = new InternalInvalidTotalizerAlarmFurtherInfoV1()
                            {
                                InvalidReadingsCount = val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case MdmAlarmValue.DaysWithoutConsumption:
                            finfo = new InternalDaysWithoutConsumptionAlarmFurtherInfoV1()
                            {
                                ZeroConsumptionReadingsDaysCount = val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case MdmAlarmValue.ClockMisalignment:
                            finfo = new InternalClockMisalignmentAlarmFurtherInfoV1()
                            {
                                LastClockMisalignmentSec = val1
                            }.SerializeAsJson(uow.Context);
                            break;
                        case (int)Tamm.Abstractions.MdmDeviceEvent.ClockSynchroOK:
                            finfo = new InternalDeviceEventAlarmFurtherInfoV1()
                            {
                                ManufacturerEventCode = $"{val1}",
                                ManufacturerEventDescription = $"{val2}"
                            }.SerializeAsJson(uow.Context);
                            break;
                        default:
                            Assert.True(false, "Unexpected test alarm code");
                            break;
                    }

                    SampleORM.CreateSampleMSE(uow, new MSE()
                    {
                        IDN = SampleORM.SampleIDN,
                        KSE = sampleKse,
                        CODMSE = SampleORM.SampleCODMSE,
                        KS = MdmServiceKind.Electric,
                        FMS = MdmDeviceStatusKind.Installed,
                    });

                    qb.Append($"insert into M_ALMO (ID, DTO, DTD, FINFO) values ({malm.ID}, '{now.AddMinutes(-10).ToString("yyyyMMddHHmmss")}', '{now.AddMinutes(-10).ToString("yyyyMMddHHmmss")}', '{finfo}')");
                    Assert.Equal(1, qb.Execute());

                    qb.Append($"insert into M_ALMS (ID, DTS, FST, UPS) values ({malm.ID}, '20201010121212', 'N', 'MDM')");
                    Assert.Equal(1, qb.Execute());

                    qb.Append($"select * from M_ALMO where ID = '{malm.ID}'");
                    var malmo = qb.Search<M_ALMO>().First();

                    qb.Append($"select * from M_ALMS where ID = '{malm.ID}'");
                    var malms = qb.Search<M_ALMS>().First();

                    qb.Append($"update M_ALM set LOKID = {malmo.KID}, LSKID = {malms.KID}");
                    Assert.Equal(1, qb.Execute());

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var settings = new TrnSearchSettingsV1();

                    WebAlarmV1Controller controller = new WebAlarmV1Controller(uow).SetupForTest();
                    var result = controller.Search(MdmServiceKind.Electric, new WebAlarmV1Filters(), settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                    var alarm = result.Content.Data.ConvertTo<List<WebAlarmV1>>().Single();

                    var webInfo = alarm.FurtherInfo.Details;
                    switch (alarmValue)
                    {
                        case MdmAlarmValue.DeviceCommunicationStability:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case MdmAlarmValue.FailedDeviceCommunications:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case MdmAlarmValue.MissingDeviceCommunications:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case MdmAlarmValue.AnomalousSamples:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case MdmAlarmValue.InvalidSamples:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case MdmAlarmValue.InvalidTotalizers:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case MdmAlarmValue.DaysWithoutConsumption:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case MdmAlarmValue.ClockMisalignment:
                            Assert.EndsWith($" {val1}", webInfo);
                            break;
                        case (int)Tamm.Abstractions.MdmDeviceEvent.ClockSynchroOK:
                            Assert.Equal($"[{val1}] - {val2}", alarm.FurtherInfo.Details);
                            break;
                        default:
                            Assert.True(false, "Unexpected test alarm code");
                            break;
                    }

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}