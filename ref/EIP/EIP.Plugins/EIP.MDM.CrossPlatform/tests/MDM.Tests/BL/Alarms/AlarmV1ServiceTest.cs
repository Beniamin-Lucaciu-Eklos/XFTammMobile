using System;
using System.Collections.Generic;
using System.Diagnostics.PerformanceData;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL
{
    [Collection(NonParallelCollection)]
    public class AlarmV1ServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void AlarmV1Service_Search()
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    var constraints = new WebAlarmV1Constraints() { Service = MdmServiceKind.Electric };
                    var filters = new WebAlarmV1Filters();
                    var settings = new TrnSearchSettingsV1();

                    DateTime dateFrom = new(2022, 09, 01);
                    DateTime dateTo = new(2022, 09, 30);

                    filters.CompanyId = new TrnStringArrayFilter(companyId) { Mode = TrnFilterMode.Equal };
                    filters.IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true);
                    filters.StartDate = new TrnDateTimeFilter(dateFrom, dateTo, StringDateMode.yyyyMMdd) { Mode = TrnFilterMode.Between };
                    filters.Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                    {
                        Value = new List<MdmAlarmStatus> { MdmAlarmStatus.Solved },
                        Mode = TrnFilterMode.Equal
                    };
                    filters.PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>
                    {
                        Value = new List<MdmPhysicalDeliveryPointsCategory> { MdmPhysicalDeliveryPointsCategory.ElectricProduction }
                    };
                    var alarms = service.SearchForApi(constraints, filters, settings).Data.ConvertTo<List<WebAlarmV1>>();

                    Assert.NotEmpty(alarms);

                    foreach (var alarm in alarms)
                    {
                        Assert.False(alarm.Company.Id.IsNullOrEmpty());
                        Assert.False(alarm.Description.IsNullOrEmpty());
                        Assert.False(alarm.Id.IsNullOrEmpty());
                        Assert.False(alarm.Note.IsNullOrEmpty());
                        Assert.False(alarm.OccurencesCount.ToString().IsNullOrEmpty());
                        Assert.False(alarm.SupplyPointCustomer.IsNullOrEmpty());

                        Assert.True(!alarm.Device.Id.IsNullOrEmpty());

                        Assert.True(!alarm.FurtherInfo.Details.IsNullOrEmpty());
                        Assert.True(alarm.LastOccurenceDate != DateTime.MinValue);
                        Assert.True(!alarm.SupplyPoint.Id.IsNullOrEmpty());
                        Assert.True(alarm.Source.HasDefinedValue());
                        Assert.True(alarm.Severity.HasDefinedValue());
                        Assert.True(alarm.StartDate != DateTime.MinValue);
                        Assert.True(alarm.EndDate.HasValue);

                        Assert.True(alarm.PhysicalDeliveryPointsCategory.Value == MdmPhysicalDeliveryPointsCategory.ElectricProduction);

                        Assert.InRange<int>(alarm.Value, 10001, 10018);
                    }

                    dateFrom = new DateTime(2022, 09, 01);
                    dateTo = new DateTime(2022, 10, 01);

                    filters = SetWebAlarmV1Filters(companyId, "IT250T19860625", "UIT19860625",
                                    new int?[] { (int)MdmAlarmValue.FailedDeviceCommunications, (int)MdmAlarmValue.MissingDeviceCommunications }, MdmAlarmCategory.Communications,
                                    MdmMeterCategoryForElectricServiceKind.GME,
                                    DeviceHesProtocolCode.EMH, MdmPhysicalDeliveryPointsCategory.ElectricProduction,
                                    MdmAlarmSource.Device, dateFrom, dateTo, true);

                    var filteredAlarms = service.SearchForApi(constraints, filters, settings).Data.ConvertTo<List<WebAlarmV1>>();

                    Assert.True(filteredAlarms.Count() == 2);

                    foreach (var filteredAlarm in filteredAlarms)
                    {
                        WebAlarmV1 expectedAlarms = alarms.Find(el => el.Id == filteredAlarm.Id && el.Value == filteredAlarm.Value);

                        AssertObjectsEqual(expectedAlarms, filteredAlarm);
                    }

                    settings.AddProperties(MdmProperty.Category, MdmProperty.Value);

                    WebAlarmV1 expectedResult = new WebAlarmV1()
                    {
                        Category = MdmAlarmCategory.Clock.Wrap(TestContext),
                        Value = MdmAlarmValue.ClockMisalignment
                    };

                    filters = SetWebAlarmV1Filters(companyId, null, null,
                                    new int?[] { (int)MdmAlarmValue.ClockMisalignment }, MdmAlarmCategory.Clock,
                                    MdmMeterCategoryForElectricServiceKind.GME,
                                    DeviceHesProtocolCode.PAFAL, MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
                                    MdmAlarmSource.Device, dateFrom, dateTo, true);

                    filteredAlarms = service.SearchForApi(constraints, filters, settings).Data.ConvertTo<List<WebAlarmV1>>();

                    Assert.True(filteredAlarms.Count() == 1);

                    AssertObjectsEqual(expectedResult, filteredAlarms.FirstOrDefault());

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void AlarmV1Service_Update()
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    var constraints = new WebAlarmV1Constraints() { Service = MdmServiceKind.Electric };
                    var filters = new WebAlarmV1Filters();
                    var settings = new TrnSearchSettingsV1();

                    var alarms = service.SearchForApi(constraints, filters, settings).Data.ConvertTo<List<WebAlarmV1>>();

                    Assert.NotEmpty(alarms);

                    var alarmsToBeUpdated = alarms.Where(el => el.Status.Value != MdmAlarmStatus.Solved).Select(el => el.Id).ToList();
                    var alarmsNotToBeUpdated = alarms.Where(el => el.Status.Value == MdmAlarmStatus.Solved).Select(el => el.Id).ToList();

                    MdmAlarmStatus statusNotToBeUpdated = MdmAlarmStatus.ToBeSolved;

                    var qb = uow.CreateQueryBuilder();
                    foreach (string id in alarmsNotToBeUpdated)
                    {
                        var key = TrnModelKey.FromId<M_ALMKEY>(id, uow.Encryptor);

                        qb.Append(@"update M_ALM set FST = @FST where 1=1 ");
                        qb.AddParam("FST", statusNotToBeUpdated.GetDbValue());
                        qb.AddFilterClause(key, "M_ALM");

                        qb.Execute();
                    }

                    Assert.True(alarmsToBeUpdated.Count() > 0);

                    var alarmsWithProcessing = alarms.DistinctBy(x => x.Device.Id);
                    var almIdx = 0;
                    foreach (var webAlarm in alarmsWithProcessing)
                    {
                        if (!alarmsToBeUpdated.Contains(webAlarm.Id))
                            continue;
                        var id = webAlarm.Id;

                        var key = TrnModelKey.FromId<M_ALMKEY>(id, uow.Encryptor);

                        var alarmInfo = new DeviceAlarmBaseInfoV1()
                        {
                            DeviceId = alarms.Single(x => x.Id == id).Device.Id,
                            AlarmSeverity = MdmAlarmSeverity.Medium,
                            AlarmType = MdmAlarmType.NotDefined,
                            AlarmSource = MdmAlarmSource.Device,
                            AlarmCategory = MdmAlarmCategory.Communications,
                            AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                            CurrentConfig = "testCfg",
                            AlarmCounter = 123,
                            CounterDate = DateTime.Now.AddDays(-10)
                        };
                        repoAlarm.CreateProcessingAlarm(alarmInfo);

                        var mseKey = TrnModelKey.FromId<MSEKEY>(alarmInfo.DeviceId, uow.Encryptor);
                        var procAlmKey = new M_ALMPKEY()
                        {
                            KSE = mseKey.KSE,
                            VAL = MdmAlarmValue.FailedDeviceCommunications,
                            TYP = MdmAlarmType.NotDefined,
                            IDN = mseKey.IDN
                        };
                        qb.Append(@"update M_ALMP set KALM = @KALM where 1=1 ");
                        qb.AddParam("KALM", key.ID);
                        qb.AddFilterClause(procAlmKey, "M_ALMP");
                        Assert.Equal(1, qb.Execute());

                        almIdx++;
                    }

                    MassiveAlarmUpdateStatusRequestV1 request = new() { Status = MdmAlarmStatus.Solved, Note = $"Problema risolto alle {DateTime.Now}", Alarms = alarmsToBeUpdated };

                    var dtThreshold = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);

                    var updatedAlarm = service.Update(constraints, request);

                    Assert.NotEmpty(updatedAlarm);
                    Assert.True(alarmsToBeUpdated.Count() == updatedAlarm.Count());

                    alarms = service.SearchForApi(constraints, filters, settings).Data.ConvertTo<List<WebAlarmV1>>();

                    Assert.NotEmpty(alarms);

                    foreach (var alarm in alarms)
                    {
                        if (alarmsToBeUpdated.Contains(alarm.Id))
                        {
                            Assert.True(alarm.Status.Value == request.Status);
                            Assert.True(alarm.Note == request.Note);

                            var extendedItem = service.LoadForExtended(constraints, alarm.Id);

                            var lastStatusChanged = extendedItem.StatusChanges.Last();

                            Assert.True(lastStatusChanged.Note == request.Note);
                            Assert.True(lastStatusChanged.Status.Value == request.Status);
                            Assert.True(lastStatusChanged.Timestamp >= dtThreshold);
                        }
                        else
                        {
                            Assert.True(alarm.Note != request.Note);
                            Assert.True(alarm.Status.Value == statusNotToBeUpdated);
                        }
                    }

                    var malmps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                    Assert.Single(malmps);
                    Assert.Single(malmps.Where(x => !x.DTM.IsNullOrWhiteSpace() && x.ALMN == 0 && x.DTN.IsNullOrWhiteSpace()));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void AlarmV1Service_SearchForReport()
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    var constraints = new WebAlarmV1Constraints() { Service = MdmServiceKind.Electric };
                    var filters = new WebAlarmV1ReportFilters();
                    var settings = new TrnSearchSettingsV1();

                    DateTime dateFrom = new(2022, 09, 01);
                    DateTime dateTo = new(2022, 09, 30);

                    filters.CompanyId = new TrnStringArrayFilter(companyId) { Mode = TrnFilterMode.Equal };
                    filters.IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true);
                    filters.StartDate = new TrnDateTimeFilter(dateFrom, dateTo, StringDateMode.yyyyMMdd) { Mode = TrnFilterMode.Between };
                    filters.IncludeOccurrences = false;
                    filters.Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                    {
                        Value = new List<MdmAlarmStatus> { MdmAlarmStatus.Solved },
                        Mode = TrnFilterMode.Equal
                    };

                    var alarms = service.SearchForReport(constraints, filters, settings);

                    Assert.NotEmpty(alarms);

                    foreach (var alarm in alarms)
                    {
                        Assert.False(alarm.Company.Id.IsNullOrEmpty());
                        Assert.False(alarm.Description.IsNullOrEmpty());
                        Assert.False(alarm.Id.IsNullOrEmpty());
                        Assert.False(alarm.Note.IsNullOrEmpty());
                        Assert.False(alarm.OccurencesCount.ToString().IsNullOrEmpty());
                        Assert.False(alarm.SupplyPointCustomer.IsNullOrEmpty());

                        Assert.True(alarm.Company != null);
                        Assert.True(alarm.Device != null);
                        Assert.True(alarm.FurtherInfo != null);
                        Assert.True(alarm.LastOccurenceDate != null);
                        Assert.True(alarm.SupplyPoint != null);
                        Assert.True(alarm.Source != null);
                        Assert.True(alarm.Severity != null);
                        Assert.True(alarm.StartDate != null);
                        Assert.True(alarm.EndDate != null);

                        Assert.InRange<int>(alarm.Value, 10001, 10018);
                    }

                    dateFrom = new DateTime(2022, 09, 01);
                    dateTo = new DateTime(2022, 10, 01);

                    filters = SetWebAlarmV1ReportFilters(
                        companyId, "IT250T19860625", "UIT19860625",
                        new int?[] { (int)MdmAlarmValue.FailedDeviceCommunications, (int)MdmAlarmValue.MissingDeviceCommunications },
                        MdmAlarmCategory.Communications, MdmMeterCategoryForElectricServiceKind.GME,
                        DeviceHesProtocolCode.EMH, MdmPhysicalDeliveryPointsCategory.ElectricProduction,
                        MdmAlarmSource.Device, dateFrom, dateTo, true, false);

                    var filteredAlarms = service.SearchForReport(constraints, filters, settings);

                    Assert.True(filteredAlarms.Count() == 2);

                    foreach (var filteredAlarm in filteredAlarms)
                    {
                        WebAlarmReportV1 expectedAlarms = alarms.Find(el => el.Id == filteredAlarm.Id && el.Value == filteredAlarm.Value);

                        AssertObjectsEqual(expectedAlarms, filteredAlarm);
                    }

                    filters = new WebAlarmV1ReportFilters();
                    filters.CompanyId = new TrnStringArrayFilter(companyId) { Mode = TrnFilterMode.Equal };
                    filters.IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true);
                    filters.StartDate = new TrnDateTimeFilter(dateFrom, dateTo, StringDateMode.yyyyMMdd) { Mode = TrnFilterMode.Between };
                    filters.IncludeOccurrences = true;

                    var alarmsOccurrencesIncluded = service.SearchForReport(constraints, filters, settings);

                    Assert.True(alarmsOccurrencesIncluded.Count >= alarms.Count);

                    var alarmsWithOccurences = alarms.Where(x => x.OccurencesCount > 1).ToList();

                    foreach (var alarmWithOccurences in alarmsWithOccurences)
                    {
                        var occurrenceAlarmItems = alarmsOccurrencesIncluded.Where(x => x.Id == alarmWithOccurences.Id).ToList();

                        Assert.True(occurrenceAlarmItems.Count == alarmWithOccurences.OccurencesCount);

                        foreach (var occurrenceAlarmItem in occurrenceAlarmItems)
                        {
                            var lastOccurrence = alarmWithOccurences.LastOccurenceDate == occurrenceAlarmItem.LastOccurenceDate;

                            if (lastOccurrence)
                            {
                                Assert.True(occurrenceAlarmItem.StartDate == alarmWithOccurences.StartDate);
                                Assert.True(occurrenceAlarmItem.EndDate == alarmWithOccurences.EndDate);
                                Assert.True(occurrenceAlarmItem.OccurencesCount == alarmWithOccurences.OccurencesCount);
                            }
                            else
                            {
                                Assert.True(!occurrenceAlarmItem.StartDate.HasValue);
                                Assert.True(!occurrenceAlarmItem.EndDate.HasValue);
                                Assert.True(!occurrenceAlarmItem.OccurencesCount.HasValue);
                            }
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void AlarmV1Service_Load()
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    var constraints = new WebAlarmV1Constraints() { Service = MdmServiceKind.Electric };
                    var filters = new WebAlarmV1Filters();
                    var settings = new TrnSearchSettingsV1();

                    DateTime dateFrom = new(2022, 09, 01);
                    DateTime dateTo = new(2022, 09, 30);

                    filters.CompanyId = new TrnStringArrayFilter(companyId) { Mode = TrnFilterMode.Equal };
                    filters.IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(true);
                    filters.StartDate = new TrnDateTimeFilter(dateFrom, dateTo, StringDateMode.yyyyMMdd) { Mode = TrnFilterMode.Between };
                    filters.Status = new TrnEnumArrayFilter<MdmAlarmStatus>()
                    {
                        Value = new List<MdmAlarmStatus> { MdmAlarmStatus.Solved },
                        Mode = TrnFilterMode.Equal
                    };

                    var searchedAlarms = service.SearchForApi(constraints, filters, settings).Data.ConvertTo<List<WebAlarmV1>>();

                    Assert.NotEmpty(searchedAlarms);

                    foreach (var alarm in searchedAlarms)
                    {
                        WebAlarmExtendedV1 alarmDetail = service.LoadForExtendedForApi(constraints, alarm.Id, settings).Data.ConvertTo<WebAlarmExtendedV1>();
                        var expectedAlarm = alarm.SerializeAsJson(TestContext).DeserializeJson<WebAlarmV1>(TestContext);
                        WebAlarmV1 alarmDetailToAlarmV1 = alarmDetail.SerializeAsJson(TestContext).DeserializeJson<WebAlarmV1>(TestContext);

                        AssertObjectsEqual(expectedAlarm, alarmDetailToAlarmV1);

                        Assert.True(!alarmDetail.Occurrences.IsNullOrEmpty());

                        foreach (var Occurrence in alarmDetail.Occurrences)
                        {
                            Assert.True(!Occurrence.FurtherInfo.Details.IsNullOrEmpty());
                            Assert.True(Occurrence.Timestamp != DateTime.MinValue);
                            Assert.False(Occurrence.Id.IsNullOrEmpty());
                        }

                        var lastOccurrence = alarmDetail.Occurrences.Last();

                        Validate(alarmDetail.LastOccurenceDate == lastOccurrence.Timestamp, true);

                        Assert.True(!alarmDetail.StatusChanges.IsNullOrEmpty());

                        foreach (var statusChange in alarmDetail.StatusChanges)
                        {
                            Assert.True(statusChange.Status.HasDefinedValue());
                            Assert.True(statusChange.Timestamp != DateTime.MinValue);
                            Assert.False(statusChange.Id.IsNullOrEmpty());
                            Assert.False(statusChange.Note.IsNullOrEmpty());
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void AlarmV1Service_ForDashboard()
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                var IDNCript = (new SINFOKEY() { IDN = SampleORM.TestIDN }).GetId(TestContext.Encryptor);
                var searchedAlarms = service.SearchForDashboard(MdmServiceKind.Electric, IDNCript, new TammAlarmDashboardV1Filters()
                {
                    ChartType = new TrnEnumArrayFilter<TammAlarmChartType>()
                    {
                        Value = new List<TammAlarmChartType>() {
                        TammAlarmChartType.AlarmSource,
                        TammAlarmChartType.AlarmCategory,
                        TammAlarmChartType.HesProtocolCode,
                        TammAlarmChartType.PhysicalDeliveryPointsCategory}
                    }
                },
                             new TrnSearchSettingsV1());

                Assert.NotEmpty(searchedAlarms);

                foreach (var alarm in searchedAlarms)
                {
                    Assert.True(alarm.Data.Count > 0);
                }

                IDNCript = (new SINFOKEY() { IDN = "IDFAKE" }).GetId(TestContext.Encryptor);
                searchedAlarms = service.SearchForDashboard(MdmServiceKind.Electric, IDNCript, new TammAlarmDashboardV1Filters()
                {
                    ChartType = new TrnEnumArrayFilter<TammAlarmChartType>()
                    {
                        Value = new List<TammAlarmChartType>() {
                        TammAlarmChartType.AlarmCategory }
                    }
                },
                            new TrnSearchSettingsV1());

                Assert.NotEmpty(searchedAlarms);

                foreach (var alarm in searchedAlarms)
                {
                    Assert.True(alarm.Data.Count == 0);
                }
            }
        }

        [Fact]
        public void AlarmV1Service_SolveAlarmByAlarmId()
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    IAlarmV1Service service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    CleanUpDbTables(uow, "SINFO", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP");
                    var qb = uow.CreateQueryBuilder();

                    var startDate = DateTime.Now.AddHours(-1);
                    var resDate = startDate.AddMinutes(30);
                    var idn = SampleORM.SampleIDN;
                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);
                    var companyId = (new SINFOKEY() { IDN = idn }).GetId(uow.Encryptor);
                    var kse = "001001";
                    var kut = "002002";

                    var devEvent = new InternalDeviceEventForAlarmProcessingV1()
                    {
                        Id = "eveId",
                        StartDate = startDate,
                        Timestamp = startDate,
                        CompanyId = companyId,
                        WarehouseDeviceId = (new MSEKEY() { IDN = idn, KSE = kse }).GetId(context.Encryptor),
                        AlarmValue = (int)Tamm.Abstractions.MdmDeviceEvent.ClockSynchroOK,
                        ManufacturerEventCode = "mec",
                        EventQueue = Tamm.Abstractions.MdmDeviceEventQueue.Metrological,
                        ManufacturerEventDescription = "test event",
                        EventTiming = Tamm.Abstractions.MdmDeviceEventTiming.SnapshotDate,
                        EventProgressiveValue = 123,
                        UteId = (new UTEKEY() { IDN = idn, KUT = kut }).GetId(context.Encryptor),
                        ReceivingDate = startDate,
                        ExternalDataSource = MdmExternalDataSource.Hes,
                        FurtherInfo = "test info",
                        Service = MdmServiceKind.Electric,
                        AlarmType = MdmAlarmType.NotDefined
                    };
                    var furtherInfo = new InternalDeviceEventAlarmFurtherInfoV1()
                    {
                        ManufacturerEventCode = devEvent.ManufacturerEventCode,
                        ManufacturerEventDescription = devEvent.ManufacturerEventDescription
                    };
                    var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                    {
                        Category = MdmAlarmCategory.Diagnostics,
                        AlarmSource = MdmAlarmSource.Event,
                        AlarmType = MdmAlarmType.NotDefined,
                        Severity = MdmAlarmSeverity.Low,
                        CurrentConfig = "testConfig"
                    };
                    repoAlarm.CreateAlarm(devEvent, furtherInfo, alarmBaseInfo);

                    qb.AppendSelectQuery<M_ALM>();
                    var alms = qb.Search<M_ALM>();
                    var alm = alms.Single();

                    var notes = "solved test";
                    service.SolveAlarm(alm.GetId(context.Encryptor), resDate, notes);

                    qb.AppendSelectQuery<M_ALM>();
                    alms = qb.Search<M_ALM>();
                    alm = alms.Single();
                    Assert.Equal(idn, alm.IDN);
                    Assert.Equal(kse, alm.KSE);
                    Assert.Equal(MdmAlarmStatus.Solved, alm.FST);
                    Assert.Equal(1, alm.OCCN);

                    qb.AppendSelectQuery<M_ALMS>();
                    var almStatuses = qb.Search<M_ALMS>();
                    Assert.Equal(2, almStatuses.Count);
                    var almStatus = almStatuses.Where(i => i.FST == MdmAlarmStatus.Solved).Single();
                    Assert.Equal(alm.ID, almStatus.ID);
                    Assert.Equal(alm.LSKID, almStatus.KID);
                    Assert.Equal(resDate.ToString("yyyyMMddHHmmss"), almStatus.DTS.ToString("yyyyMMddHHmmss"));
                    Assert.Equal(notes, almStatus.NTE);
                    Assert.Equal(MdmConstants.MdmOperatorDescription, almStatus.UPS);

                    almStatus = almStatuses.Where(i => i.FST == MdmAlarmStatus.ToBeSolved).Single();
                    Assert.Equal(alm.ID, almStatus.ID);
                    Assert.NotEqual(alm.LSKID, almStatus.KID);
                    Assert.Equal(startDate.ToString("yyyyMMddHHmmss"), almStatus.DTS.ToString("yyyyMMddHHmmss"));
                    Assert.True(almStatus.NTE.IsNullOrEmpty());
                    Assert.Equal(MdmConstants.MdmOperatorDescription, almStatus.UPS);

                    qb.AppendSelectQuery<M_ALMO>();
                    var almos = qb.Search<M_ALMO>();
                    var almo = almos.Single();
                    Assert.Equal(alm.ID, almo.ID);
                    Assert.Equal(alm.LOKID, almo.KID);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public async void AlarmV1Service_ElaborateDeviceInstallationTrigger()
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    CleanUpDbTables(uow, "SINFO", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "M_TRIG", "M_TRIGH", "MMU", "MSE");
                    var qb = uow.CreateQueryBuilder();

                    var idn = "ABYZ";
                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);
                    var companyId = (new SINFOKEY() { IDN = idn }).GetId(uow.Encryptor);

                    var warehouseCodmse1 = "123456";
                    var warehouseIdtlt1 = "abcdef";
                    var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: idn);
                    sampleMse1.CODMSE = warehouseCodmse1;
                    sampleMse1.IDTLT = warehouseIdtlt1;
                    var mse1 = MSEDB.Create(sampleMse1, uow);

                    var warehouseCodmse2 = "654321";
                    var warehouseIdtlt2 = "fedcba";
                    var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: idn);
                    sampleMse2.CODMSE = warehouseCodmse2;
                    sampleMse2.IDTLT = warehouseIdtlt2;
                    var mse2 = MSEDB.Create(sampleMse2, uow);

                    var kpp = CreateSamplePPR(mse1.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                    var codute1 = SampleORM.SampleCODUTE;
                    var codute2 = "0222200000002223";
                    var sampleUte1 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse1.IDN, codute1, kpp), uow);
                    var sampleUte2 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse2.IDN, codute2, kpp), uow);

                    var sampleMmu1 = SampleORM.BuildSampleMMU(sampleUte1, sampleMse1, uow.Context);
                    sampleMmu1.DMON = new DateTime(2022, 1, 25);
                    MMUDB.Create(sampleMmu1, uow);

                    var sampleMmu2 = SampleORM.BuildSampleMMU(sampleUte2, sampleMse2, uow.Context);
                    sampleMmu2.DMON = new DateTime(2023, 1, 25);
                    MMUDB.Create(sampleMmu2, uow);

                    var alarmData = new InternalDataForAlarmProcessingV1()
                    {
                        StartDate = DateTime.Now.AddDays(-10),
                        Timestamp = DateTime.Now.AddDays(-10),
                        CompanyId = companyId,
                        WarehouseDeviceId = (new MSEKEY() { IDN = idn, KSE = sampleMse2.KSE }).GetId(context.Encryptor),
                        AlarmValue = MdmAlarmValue.DeviceNeverCommunicating,
                        UteId = (new UTEKEY() { IDN = idn, KUT = sampleUte2.KUT }).GetId(context.Encryptor),
                        FurtherInfo = "test info",
                        Service = MdmServiceKind.Electric,
                        AlarmType = MdmAlarmType.NotDefined
                    };
                    var furtherInfo = new InternalCommunicationStabilityAlarmFurtherInfoV1() { };
                    var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                    {
                        Category = MdmAlarmCategory.Diagnostics,
                        AlarmSource = MdmAlarmSource.Device,
                        AlarmType = MdmAlarmType.NotDefined,
                        Severity = MdmAlarmSeverity.High,
                        CurrentConfig = "testConfig"
                    };
                    repoAlarm.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo);

                    var itemInfo = new InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>()
                    {
                        Id = sampleMmu1.GetId(context.Encryptor),
                        CompanyId = sinfo.Id,
                        SupplyPointCode = codute1,
                        LastUpdate = DateTime.Now.AddDays(-1),
                        StoredFields = new InternalSupplyPointMeterForTammSynchronizationV1()
                        {
                        },
                        ActualFields = new InternalSupplyPointMeterForTammSynchronizationV1()
                        {
                            ServiceKind = MdmServiceKind.Electric,
                            DeviceId = sampleMse1.GetId(context.Encryptor),
                            InstallationDate = DateTime.Now,
                            RemovalDate = DateTime.MaxValue,
                        }
                    };
                    var additionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceInstallation, itemInfo, context);

                    var mtrig = new M_TRIG()
                    {
                        IDN = idn,
                        KSRC = sampleMmu1.KMU,
                        TSRC = nameof(MMU),
                        TYPT = MdmEventTriggerType.DeviceInstallation,
                        TACT = MdmEventTriggerAction.AlarmDeviceInstallation,
                        DTT = DateTime.Now.AddHours(-1),
                        FST = MdmEventTriggerStatus.New,
                        DAT = additionalInfo
                    };
                    qb.Append("insert into M_TRIG (IDN, KSRC, TSRC, TYPT, TACT, DTT, FST, FSTD, DAT) values (@IDN, @KSRC, @TSRC, @TYPT, @TACT, @DTT, @FST, @FSTD, @DAT)");
                    qb.AddParams(mtrig);
                    Assert.Equal(1, qb.Execute());

                    var itemInfo2 = new InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>()
                    {
                        Id = sampleMmu2.GetId(context.Encryptor),
                        CompanyId = sinfo.Id,
                        SupplyPointCode = codute2,
                        LastUpdate = DateTime.Now.AddDays(-1),
                        StoredFields = new InternalSupplyPointMeterForTammSynchronizationV1()
                        {
                        },
                        ActualFields = new InternalSupplyPointMeterForTammSynchronizationV1()
                        {
                            ServiceKind = MdmServiceKind.Electric,
                            DeviceId = sampleMse2.GetId(context.Encryptor),
                            InstallationDate = DateTime.Now,
                            RemovalDate = DateTime.MaxValue,
                        }
                    };
                    var additionalInfo2 = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceInstallation, itemInfo2, context);

                    var mtrig2 = new M_TRIG()
                    {
                        IDN = idn,
                        KSRC = sampleMmu2.KMU,
                        TSRC = nameof(MMU),
                        TYPT = MdmEventTriggerType.DeviceInstallation,
                        TACT = MdmEventTriggerAction.AlarmDeviceInstallation,
                        DTT = DateTime.Now.AddHours(-2),
                        FST = MdmEventTriggerStatus.New,
                        DAT = additionalInfo2
                    };
                    qb.Append("insert into M_TRIG (IDN, KSRC, TSRC, TYPT, TACT, DTT, FST, FSTD, DAT) values (@IDN, @KSRC, @TSRC, @TYPT, @TACT, @DTT, @FST, @FSTD, @DAT)");
                    qb.AddParams(mtrig2);
                    Assert.Equal(1, qb.Execute());

                    var alarmSettings = uow.GetDeviceAlarmSettings(false);

                    await service.ElaborateDeviceInstallationAlarmTriggersAsync(10, 10, null, alarmSettings, null, CancellationToken.None);

                    qb.AppendSelectQuery<M_ALMP>();
                    var almps = qb.Search<M_ALMP>();
                    Assert.Equal(2, almps.Count);
                    var almp = Assert.Single(almps.Where(i => i.IDN == idn && i.KSE == mse1.KSE && i.KALM == null && i.SRC == MdmAlarmSource.Device && i.CAT == MdmAlarmCategory.Communications && i.TYP == MdmAlarmType.NotDefined && i.VAL == MdmAlarmValue.DeviceNeverCommunicating && i.SEV == MdmAlarmSeverity.Low && !i.DTS.IsNullOrWhiteSpace() && !i.ACFG.IsNullOrWhiteSpace() && i.UCD > DateTime.MinValue && i.UPD > DateTime.MinValue));
                    almp = Assert.Single(almps.Where(i => i.IDN == idn && i.KSE == mse2.KSE && i.KALM != null));

                    qb.AppendSelectQuery<M_TRIG>();
                    var mtrigs = qb.Search<M_TRIG>();
                    Assert.Empty(mtrigs);

                    qb.AppendSelectQuery<M_TRIGH>();
                    var mtrighs = qb.Search<M_TRIGH>();
                    Assert.Equal(2, mtrighs.Count);
                    Assert.Single(mtrighs.Where(i => i.KSRC == sampleMmu1.KMU));
                    Assert.Single(mtrighs.Where(i => i.KSRC == sampleMmu2.KMU));

                    inTransaction.Cancel = true;

                    //- UT Creazione trigger removal
                    //- UT Creazione trigger installation
                });
            }
        }

        [Theory]
        [InlineData(true, MdmAlarmSource.Device)]
        [InlineData(false, MdmAlarmSource.Device)]
        [InlineData(true, MdmAlarmSource.Event)]
        [InlineData(false, MdmAlarmSource.Event)]
        public async void AlarmV1Service_ElaborateDeviceRemoveTrigger(bool autoresolveEnabled, MdmAlarmSource autoResolveAlarmSource)
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    CleanUpDbTables(uow, "SINFO", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "M_TRIG", "M_TRIGH", "MMU", "MSE");
                    var qb = uow.CreateQueryBuilder();

                    var startDate = DateTime.Now.AddHours(-1);
                    var resDate = startDate.AddMinutes(30);
                    var idn = "ABYZ";
                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);
                    var companyId = (new SINFOKEY() { IDN = idn }).GetId(uow.Encryptor);

                    if (autoResolveAlarmSource == MdmAlarmSource.Device)
                    {
                        // Enable the autoresolve only for Source = Device
                        DeviceAlarmElectricSettingsV1 deviceAlarmSettingsToSave = new()
                        {
                            AutoResolutionInCaseOfDeviceRemoval = autoresolveEnabled
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.Id, deviceAlarmSettingsToSave);
                    }
                    else if (autoResolveAlarmSource == MdmAlarmSource.Event)
                    {
                        // Enable the autoresolve only for Source = Event
                        DeviceEventAlarmElectricSettingsV1 deviceEventAlarmSettingsToSave = new()
                        {
                            AutoResolutionInCaseOfDeviceRemoval = autoresolveEnabled,
                            Settings = new List<DeviceEventAlarmSettingsV1>()
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(sinfo.Id, deviceEventAlarmSettingsToSave);
                    }

                    var deviceEventAlarmSettings = uow.GetDeviceEventAlarmSettings(false);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings(false);

                    var warehouseCodmse = "123456";
                    var warehouseIdtlt = "abcdef";
                    var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: idn);
                    sampleMse.CODMSE = warehouseCodmse;
                    sampleMse.IDTLT = warehouseIdtlt;
                    var mse = MSEDB.Create(sampleMse, uow);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                    sampleMmu.DMON = new DateTime(2022, 1, 25);
                    MMUDB.Create(sampleMmu, uow);

                    // alarmData: Source = Device
                    var alarmData = new InternalDataForAlarmProcessingV1()
                    {
                        StartDate = startDate,
                        Timestamp = startDate,
                        CompanyId = companyId,
                        WarehouseDeviceId = (new MSEKEY() { IDN = idn, KSE = sampleMse.KSE }).GetId(context.Encryptor),
                        AlarmValue = MdmAlarmValue.DeviceNeverCommunicating,
                        UteId = (new UTEKEY() { IDN = idn, KUT = sampleUte.KUT }).GetId(context.Encryptor),
                        FurtherInfo = "test info",
                        Service = MdmServiceKind.Electric,
                        AlarmType = MdmAlarmType.NotDefined
                    };
                    var furtherInfo = new InternalCommunicationStabilityAlarmFurtherInfoV1() { };
                    var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                    {
                        Category = MdmAlarmCategory.Diagnostics,
                        AlarmSource = MdmAlarmSource.Device,
                        AlarmType = MdmAlarmType.NotDefined,
                        Severity = MdmAlarmSeverity.High,
                        CurrentConfig = "testConfig"
                    };
                    repoAlarm.CreateAlarm(alarmData, furtherInfo, alarmBaseInfo);

                    // alarmData2: Source = Event
                    var alarmData2 = new InternalDataForAlarmProcessingV1()
                    {
                        StartDate = startDate.AddDays(-10),
                        Timestamp = startDate.AddDays(-10),
                        CompanyId = companyId,
                        WarehouseDeviceId = (new MSEKEY() { IDN = idn, KSE = sampleMse.KSE }).GetId(context.Encryptor),
                        AlarmValue = (int)Tamm.Abstractions.MdmDeviceEvent.InvalidClock,
                        UteId = (new UTEKEY() { IDN = idn, KUT = sampleUte.KUT }).GetId(context.Encryptor),
                        FurtherInfo = "test info to keep",
                        Service = MdmServiceKind.Electric,
                        AlarmType = MdmAlarmType.NotDefined
                    };
                    var furtherInfo2 = new InternalCommunicationStabilityAlarmFurtherInfoV1() { };
                    var alarmBaseInfo2 = new InternalDataForAlarmBaseInfoV1()
                    {
                        Category = MdmAlarmCategory.Clock,
                        AlarmSource = MdmAlarmSource.Event,
                        AlarmType = MdmAlarmType.NotDefined,
                        Severity = MdmAlarmSeverity.Low,
                        CurrentConfig = "testConfig2"
                    };
                    repoAlarm.CreateAlarm(alarmData2, furtherInfo2, alarmBaseInfo2);

                    repoAlarm.CreateProcessingAlarm(new DeviceAlarmBaseInfoV1()
                    {
                        DeviceId = (new MSEKEY() { IDN = idn, KSE = sampleMse.KSE }).GetId(context.Encryptor),
                        AlarmSeverity = MdmAlarmSeverity.Low,
                        AlarmType = MdmAlarmType.NotDefined,
                        AlarmSource = MdmAlarmSource.Event,
                        AlarmCategory = MdmAlarmCategory.Clock,
                        AlarmValue = (int)Tamm.Abstractions.MdmDeviceEvent.BatteryLevelBelow10,
                        CurrentConfig = "testConfig2",
                        StartDate = startDate,
                        AlarmCounter = 10,
                        CounterDate = startDate,
                    });

                    var itemInfo = new InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>()
                    {
                        Id = sampleMmu.GetId(context.Encryptor),
                        CompanyId = sinfo.Id,
                        SupplyPointCode = SampleORM.SampleCODUTE,
                        LastUpdate = DateTime.Now.AddDays(-1),
                        StoredFields = new InternalSupplyPointMeterForTammSynchronizationV1()
                        {
                            RemovalDate = DateTime.MaxValue
                        },
                        ActualFields = new InternalSupplyPointMeterForTammSynchronizationV1()
                        {
                            DeviceId = sampleMse.GetId(context.Encryptor),
                            RemovalDate = DateTime.Now,
                            ServiceKind = MdmServiceKind.Electric
                        }
                    };
                    var additionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(MdmEventTriggerType.DeviceRemoval, itemInfo, context);

                    var mtrig = new M_TRIG()
                    {
                        IDN = idn,
                        KSRC = sampleMmu.KMU,
                        TSRC = nameof(MMU),
                        TYPT = MdmEventTriggerType.DeviceRemoval,
                        TACT = MdmEventTriggerAction.AlarmDeviceRemoval,
                        DTT = DateTime.Now.AddHours(-1),
                        FST = MdmEventTriggerStatus.New,
                        DAT = additionalInfo
                    };

                    qb.Append("insert into M_TRIG (IDN, KSRC, TSRC, TYPT, TACT, DTT, FST, FSTD, DAT) values (@IDN, @KSRC, @TSRC, @TYPT, @TACT, @DTT, @FST, @FSTD, @DAT)");
                    qb.AddParams(mtrig);
                    Assert.Equal(1, qb.Execute());

                    await service.ElaborateDeviceRemovalAlarmTriggersAsync(10, 10, deviceEventAlarmSettings, deviceAlarmSettings, null, CancellationToken.None);

                    qb.AppendSelectQuery<M_TRIG>();
                    var mtrigs = qb.Search<M_TRIG>();
                    Assert.Empty(mtrigs);

                    qb.AppendSelectQuery<M_TRIGH>();
                    var mtrighs = qb.Search<M_TRIGH>();
                    Assert.Single(mtrighs);
                    var mtrigh = mtrighs.Where(item => item.IDN == idn && item.KSRC == sampleMmu.KMU && item.TYPT == MdmEventTriggerType.DeviceRemoval && item.TACT == MdmEventTriggerAction.AlarmDeviceRemoval).Single();

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    var malms = qb.Search<M_ALM>();
                    Assert.Equal(2, malms.Count);

                    qb.AppendSelectQuery<M_ALMS>();
                    var malmStatuses = qb.Search<M_ALMS>();

                    if (autoResolveAlarmSource == MdmAlarmSource.Device)
                    {
                        var malmToBeSolved1 = malms.Where(item => item.IDN == idn && item.KSE == sampleMse.KSE && item.SRC == MdmAlarmSource.Event && item.CAT == MdmAlarmCategory.Clock && item.TYP == MdmAlarmType.NotDefined && item.SEV == MdmAlarmSeverity.Low && item.FST == MdmAlarmStatus.ToBeSolved).Single();

                        var statusNew1 = malmStatuses.Where(i => i.ID == malmToBeSolved1.ID && i.FST == MdmAlarmStatus.ToBeSolved).Single();
                    }
                    else if (autoResolveAlarmSource == MdmAlarmSource.Event)
                    {
                        var malmToBeSolved1 = malms.Where(item => item.IDN == idn && item.KSE == sampleMse.KSE && item.SRC == MdmAlarmSource.Device && item.CAT == MdmAlarmCategory.Diagnostics && item.TYP == MdmAlarmType.NotDefined && item.SEV == MdmAlarmSeverity.High && item.FST == MdmAlarmStatus.ToBeSolved).Single();

                        var statusNew1 = malmStatuses.Where(i => i.ID == malmToBeSolved1.ID && i.FST == MdmAlarmStatus.ToBeSolved).Single();
                    }

                    if (autoresolveEnabled)
                    {
                        if (autoResolveAlarmSource == MdmAlarmSource.Device)
                        {
                            var malmSolved = malms.Where(item => item.IDN == idn && item.KSE == sampleMse.KSE && item.SRC == MdmAlarmSource.Device && item.CAT == MdmAlarmCategory.Diagnostics && item.TYP == MdmAlarmType.NotDefined && item.SEV == MdmAlarmSeverity.High && item.FST == MdmAlarmStatus.Solved).Single();
                            var statusSolved = malmStatuses.Where(i => i.ID == malmSolved.ID && i.FST == MdmAlarmStatus.Solved && i.DTS > malmSolved.DTS && !i.NTE.IsNullOrEmpty()).Single();
                            var statusNew2 = malmStatuses.Where(i => i.ID == malmSolved.ID && i.FST == MdmAlarmStatus.ToBeSolved).Single();
                        }
                        else if (autoResolveAlarmSource == MdmAlarmSource.Event)
                        {
                            var malmSolved = malms.Where(item => item.IDN == idn && item.KSE == sampleMse.KSE && item.SRC == MdmAlarmSource.Event && item.CAT == MdmAlarmCategory.Clock && item.TYP == MdmAlarmType.NotDefined && item.SEV == MdmAlarmSeverity.Low && item.FST == MdmAlarmStatus.Solved).Single();
                            var statusSolved = malmStatuses.Where(i => i.ID == malmSolved.ID && i.FST == MdmAlarmStatus.Solved && i.DTS > malmSolved.DTS && !i.NTE.IsNullOrEmpty()).Single();
                            var statusNew2 = malmStatuses.Where(i => i.ID == malmSolved.ID && i.FST == MdmAlarmStatus.ToBeSolved).Single();
                        }
                    }
                    else
                    {
                        if (autoResolveAlarmSource == MdmAlarmSource.Device)
                        {
                            var malmToBeSolved2 = malms.Where(item => item.IDN == idn && item.KSE == sampleMse.KSE && item.SRC == MdmAlarmSource.Device && item.CAT == MdmAlarmCategory.Diagnostics && item.TYP == MdmAlarmType.NotDefined && item.SEV == MdmAlarmSeverity.High && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                            var statusNew2 = malmStatuses.Where(i => i.ID == malmToBeSolved2.ID && i.FST == MdmAlarmStatus.ToBeSolved).Single();
                        }
                        else if (autoResolveAlarmSource == MdmAlarmSource.Event)
                        {
                            var malmToBeSolved2 = malms.Where(item => item.IDN == idn && item.KSE == sampleMse.KSE && item.SRC == MdmAlarmSource.Event && item.CAT == MdmAlarmCategory.Clock && item.TYP == MdmAlarmType.NotDefined && item.SEV == MdmAlarmSeverity.Low && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                            var statusNew2 = malmStatuses.Where(i => i.ID == malmToBeSolved2.ID && i.FST == MdmAlarmStatus.ToBeSolved).Single();
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static WebAlarmV1Filters SetWebAlarmV1Filters(
                                                    string companyId,
                                                    string SupplyPointCode,
                                                    string serialNumber,
                                                    int?[] alarms,
                                                    MdmAlarmCategory category,
                                                    MdmMeterCategoryForElectricServiceKind meterCategory,
                                                    string protocol,
                                                    MdmPhysicalDeliveryPointsCategory physicalDeliveryPointsCategory,
                                                    MdmAlarmSource source,
                                                    DateTime dateFrom,
                                                    DateTime dateTo,
                                                    bool alarmActiveBeforeStartDate)
        {
            WebAlarmV1Filters filters = new();

            FillWebAlarmV1Filters(filters, companyId, SupplyPointCode, serialNumber, alarms, category, meterCategory, protocol, physicalDeliveryPointsCategory, source, dateFrom, dateTo, alarmActiveBeforeStartDate);

            return filters;
        }

        public static WebAlarmV1ReportFilters SetWebAlarmV1ReportFilters(string companyId, string SupplyPointCode, string serialNumber, int?[] alarms, MdmAlarmCategory category, MdmMeterCategoryForElectricServiceKind meterCategory, string protocol, MdmPhysicalDeliveryPointsCategory physicalDeliveryPointsCategory, MdmAlarmSource source, DateTime dateFrom, DateTime dateTo, bool alarmActiveBeforeStartDate, bool includeOccurrences)
        {
            WebAlarmV1ReportFilters filters = new();

            FillWebAlarmV1Filters(filters, companyId, SupplyPointCode, serialNumber, alarms, category, meterCategory, protocol, physicalDeliveryPointsCategory, source, dateFrom, dateTo, alarmActiveBeforeStartDate);

            filters.IncludeOccurrences = includeOccurrences;

            return filters;
        }

        private static void FillWebAlarmV1Filters(WebAlarmV1Filters filters, string companyId, string SupplyPointCode, string serialNumber, int?[] alarms, MdmAlarmCategory category, MdmMeterCategoryForElectricServiceKind meterCategory, string protocol, MdmPhysicalDeliveryPointsCategory physicalDeliveryPointsCategory, MdmAlarmSource source, DateTime dateFrom, DateTime dateTo, bool alarmActiveBeforeStartDate)
        {
            filters.SupplyPointCode = new TrnStringArrayFilter(SupplyPointCode) { Mode = TrnFilterMode.Equal };
            filters.CompanyId = new TrnStringArrayFilter(companyId) { Mode = TrnFilterMode.Equal };
            filters.DeviceSerialNumber = new TrnStringArrayFilter(serialNumber) { Mode = TrnFilterMode.Equal };
            filters.HesProtocolCode = new TrnStringArrayFilter(protocol) { Mode = TrnFilterMode.Equal };
            filters.IncludeActiveAlarmsOnStartDate = new TrnBooleanFilter(alarmActiveBeforeStartDate);
            filters.StartDate = new TrnDateTimeFilter(dateFrom, dateTo, StringDateMode.yyyyMMdd) { Mode = TrnFilterMode.Between };

            if (alarms.Length > 0)
            {
                filters.Value = new TrnIntArrayFilter(alarms) { Mode = TrnFilterMode.Equal };
            }

            filters.Category = new TrnEnumArrayFilter<MdmAlarmCategory>()
            {
                Value = new List<MdmAlarmCategory> { category },
                Mode = TrnFilterMode.Equal
            };

            filters.ElectricMeterCategory = new TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind>()
            {
                Value = new List<MdmMeterCategoryForElectricServiceKind> { meterCategory },
                Mode = TrnFilterMode.Equal
            };

            filters.PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>()
            {
                Value = new List<MdmPhysicalDeliveryPointsCategory> { physicalDeliveryPointsCategory },
                Mode = TrnFilterMode.Equal
            };

            filters.Source = new TrnEnumArrayFilter<MdmAlarmSource>()
            {
                Value = new List<MdmAlarmSource> { source },
                Mode = TrnFilterMode.Equal
            };
        }

        [Theory]
        [InlineData(false, false, MdmAlarmSeverity.Low)]
        [InlineData(true, false, MdmAlarmSeverity.High)]
        [InlineData(true, true, MdmAlarmSeverity.Medium)]
        public async Task AlarmV1Service_NeverCommunicatingCreateAsync(bool alarmEnabled, bool isNullToleranceDays, MdmAlarmSeverity severity)
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_ALM", "M_ALMP", "M_ALMO", "M_ALMS");

                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };
                    var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                    uint? toleranceDays = isNullToleranceDays ? null : 10;
                    SaveNeverCommunicatingAlarmSettings(alarmEnabled, toleranceDays, severity, companyId, settingService);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings();

                    var nAlarmToCreate = 10;
                    var nAlarmToUpdate = 5;
                    var alarmsToCreate = new List<M_ALMP>();
                    var alarmsNotToCreate = new List<M_ALMP>();
                    var alarmsToUpdate = new List<M_ALMP>();
                    var now = DateTime.Now;
                    MSE sampleMse;
                    var qb = uow.CreateQueryBuilder();
                    M_ALMP almp;

                    for (var almIdx = 0; almIdx < nAlarmToCreate; almIdx++)
                    {
                        sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = $"56-{almIdx}";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"56-{almIdx}";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                        almp = new M_ALMP()
                        {
                            KSE = sampleMse.KSE,
                            VAL = MdmAlarmValue.DeviceNeverCommunicating,
                            TYP = MdmAlarmType.NotDefined,
                            IDN = SampleORM.TestIDN,
                            KALM = null,
                            SRC = MdmAlarmSource.Device,
                            CAT = MdmAlarmCategory.Communications,
                            SEV = severity,
                            DTS = now.AddDays(toleranceDays != null ? -(toleranceDays.Value) : 0),
                            UCD = now,
                            UPD = now.AddHours(-12)
                        };
                        alarmsToCreate.Add(almp);
                        M_ALMPDB.Create(almp, uow);
                    }

                    if (toleranceDays.HasValue)
                    {
                        // under tolerance
                        sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = $"56-ut";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"56-ut";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                        almp = new M_ALMP()
                        {
                            KSE = sampleMse.KSE,
                            VAL = MdmAlarmValue.DeviceNeverCommunicating,
                            TYP = MdmAlarmType.NotDefined,
                            IDN = SampleORM.TestIDN,
                            KALM = null,
                            SRC = MdmAlarmSource.Device,
                            CAT = MdmAlarmCategory.Communications,
                            SEV = severity,
                            DTS = now.AddDays(-(toleranceDays.Value / 2)),
                            UCD = now,
                            UPD = now.AddHours(-12)
                        };
                        alarmsNotToCreate.Add(almp);
                        M_ALMPDB.Create(almp, uow);
                    }
                    // other alarm
                    sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    sampleMse.IDN = SampleORM.TestIDN;
                    sampleMse.CODMSE = $"56-oa";
                    sampleMse.PRT = "02";
                    sampleMse.IDTLT = $"56-oa";
                    _ = MSEDB.Create(sampleMse, uow);
                    sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                    almp = new M_ALMP()
                    {
                        KSE = sampleMse.KSE,
                        VAL = MdmAlarmValue.ClockMisalignment,
                        TYP = MdmAlarmType.NotDefined,
                        IDN = SampleORM.TestIDN,
                        KALM = null,
                        SRC = MdmAlarmSource.Device,
                        CAT = MdmAlarmCategory.Clock,
                        SEV = severity,
                        DTS = now.AddDays(toleranceDays != null ? -(toleranceDays.Value * 2) : -1000),
                        UCD = now,
                        UPD = now.AddHours(-12)
                    };
                    alarmsNotToCreate.Add(almp);
                    M_ALMPDB.Create(almp, uow);

                    // service not configured for alarm
                    sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Water, uow.Context);
                    sampleMse.IDN = SampleORM.TestIDN;
                    sampleMse.CODMSE = $"56-nc";
                    sampleMse.PRT = "02";
                    sampleMse.IDTLT = $"56-nc";
                    _ = MSEDB.Create(sampleMse, uow);
                    sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                    almp = new M_ALMP()
                    {
                        KSE = sampleMse.KSE,
                        VAL = MdmAlarmValue.DeviceNeverCommunicating,
                        TYP = MdmAlarmType.NotDefined,
                        IDN = SampleORM.TestIDN,
                        KALM = null,
                        SRC = MdmAlarmSource.Device,
                        CAT = MdmAlarmCategory.Communications,
                        SEV = severity,
                        DTS = now.AddDays(toleranceDays != null ? -(toleranceDays.Value * 2) : -1000),
                        UCD = now,
                        UPD = now.AddHours(-12)
                    };
                    alarmsNotToCreate.Add(almp);
                    M_ALMPDB.Create(almp, uow);

                    var previousOccurrence = now.AddYears(-1);

                    // already created, to be updated
                    for (var almIdx = 0; almIdx < nAlarmToUpdate; almIdx++)
                    {
                        sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = $"{almIdx}-ac";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"{almIdx}-ac";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                        var malmp = new M_ALMP()
                        {
                            KSE = sampleMse.KSE,
                            VAL = MdmAlarmValue.DeviceNeverCommunicating,
                            TYP = MdmAlarmType.NotDefined,
                            IDN = SampleORM.TestIDN,
                            KALM = -1,
                            SRC = MdmAlarmSource.Device,
                            CAT = MdmAlarmCategory.Communications,
                            SEV = severity,
                            DTS = now.AddDays(toleranceDays != null ? -(toleranceDays.Value * 2) : -1000),
                            UCD = now,
                            UPD = now.AddHours(-12)
                        };
                        alarmsToUpdate.Add(malmp);
                        M_ALMPDB.Create(malmp, uow);

                        M_ALMDB.Create(new M_ALM()
                        {
                            KSE = sampleMse.KSE,
                            VAL = MdmAlarmValue.DeviceNeverCommunicating,
                            TYP = MdmAlarmType.NotDefined,
                            IDN = SampleORM.TestIDN,
                            SRC = MdmAlarmSource.Device,
                            CAT = MdmAlarmCategory.Communications,
                            SEV = severity,
                            DTS = now.AddDays(toleranceDays != null ? -(toleranceDays.Value * 2) : -1000),
                            UCD = now,
                            UPD = null
                        }, uow);
                        qb.Append($"select * from M_ALM where KSE = '{sampleMse.KSE}'");
                        var malm = qb.Search<M_ALM>().First();

                        qb.Append($"insert into M_ALMO (ID, DTO, DTD) values ({malm.ID}, '{previousOccurrence.PackDateTimeyyyyMMddHHmmss()}', '{previousOccurrence.PackDateTimeyyyyMMddHHmmss()}')");
                        Assert.Equal(1, qb.Execute());

                        qb.Append($"select * from M_ALMO where ID = '{malm.ID}'");
                        var malmo = qb.Search<M_ALMO>().First();

                        qb.Append($"update M_ALM set LOKID = {malmo.KID} where ID='{malm.ID}'");
                        Assert.Equal(1, qb.Execute());

                        qb.Append($"update M_ALMP set KALM = {malm.ID} where KSE='{sampleMse.KSE}'");
                        Assert.Equal(1, qb.Execute());
                    }

                    await service.DeviceNeverCommunicatingProcessAsync(2, deviceAlarmSettings, CancellationToken.None);

                    if (!alarmEnabled)
                    {
                        qb.Append($"select * from M_ALM");
                        var malms = qb.Search<M_ALM>();
                        Assert.Equal(nAlarmToUpdate, malms.Count);
                    }
                    else
                    {
                        qb.Append($"select * from M_ALM");
                        var malms = qb.Search<M_ALM>();
                        Assert.Equal(nAlarmToCreate + nAlarmToUpdate, malms.Count);

                        foreach (var alarmToCreate in alarmsToCreate)
                        {
                            qb.Append($"select * from M_ALM where KSE = '{alarmToCreate.KSE}'");
                            var malm = qb.Search<M_ALM>().Single();
                            Assert.Equal(1, malm.OCCN);
                            Assert.Equal(MdmAlarmValue.DeviceNeverCommunicating, malm.VAL);
                            Assert.Equal(severity, malm.SEV);

                            qb.Append($"select * from M_ALMO where ID = {malm.ID} and KID = {malm.LOKID}");
                            var malmo = qb.Search<M_ALM>().Single();
                        }

                        foreach (var alarmNotToCreate in alarmsNotToCreate)
                        {
                            qb.Append($"select * from M_ALM where KSE = '{alarmNotToCreate.KSE}'");
                            malms = qb.Search<M_ALM>();
                            Assert.Empty(malms);
                        }

                        foreach (var alarmToUpdate in alarmsToUpdate)
                        {
                            qb.Append($"select * from M_ALM where KSE = '{alarmToUpdate.KSE}'");
                            var malm = qb.Search<M_ALM>().Single();

                            qb.Append($"select * from M_ALMO where ID = '{malm.ID}'");
                            var malmo = qb.Search<M_ALMO>().Single();
                            Assert.True(previousOccurrence < malmo.DTO);
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public async Task AlarmV1Service_NeverCommunicatingMultipleIDNsAsync()
        {
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "MSE", "M_ALM", "M_ALMP", "M_ALMO", "M_ALMS");

                    var now = DateTime.Now;
                    var idn1 = "0091";
                    var idn2 = "0092";

                    SINFO sampleSinfo1 = SampleORM.BuildSampleSINFO(idn: idn1);
                    var sinfo1 = SINFODB.Create(sampleSinfo1, uow);
                    SINFO sampleSinfo2 = SampleORM.BuildSampleSINFO(idn: idn2);
                    var sinfo2 = SINFODB.Create(sampleSinfo2, uow);

                    var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                    var companyId2 = new SINFOKEY { IDN = idn2 }.GetId(uow.Context.Encryptor);

                    var repoAlarms = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarms, repoTrigger) { UnitOfWork = uow };
                    var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };
                    var qb = uow.CreateQueryBuilder();

                    var severity1 = MdmAlarmSeverity.Low;
                    var severity2 = MdmAlarmSeverity.High;
                    uint? toleranceDays1 = 30;
                    uint? toleranceDays2 = 5;
                    SaveNeverCommunicatingAlarmSettings(true, toleranceDays1, severity1, companyId1, settingService);
                    SaveNeverCommunicatingAlarmSettings(true, toleranceDays2, severity2, companyId2, settingService);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings();

                    var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    sampleMse1.IDN = idn1;
                    sampleMse1.CODMSE = $"mse1";
                    sampleMse1.PRT = "02";
                    sampleMse1.IDTLT = sampleMse1.CODMSE;
                    _ = MSEDB.Create(sampleMse1, uow);
                    sampleMse1 = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse1.CODMSE), null, 1, uow).First();

                    var almp1UnderThreshold = new M_ALMP()
                    {
                        KSE = sampleMse1.KSE,
                        VAL = MdmAlarmValue.DeviceNeverCommunicating,
                        TYP = MdmAlarmType.NotDefined,
                        IDN = idn1,
                        KALM = null,
                        SRC = MdmAlarmSource.Device,
                        CAT = MdmAlarmCategory.Communications,
                        SEV = severity1,
                        DTS = now.AddDays(-toleranceDays1.Value + 2),
                        UCD = now,
                        UPD = now.AddHours(-12)
                    };
                    M_ALMPDB.Create(almp1UnderThreshold, uow);

                    var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    sampleMse2.IDN = idn1;
                    sampleMse2.CODMSE = $"mse2";
                    sampleMse2.PRT = "02";
                    sampleMse2.IDTLT = sampleMse2.CODMSE;
                    _ = MSEDB.Create(sampleMse2, uow);
                    sampleMse2 = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse2.CODMSE), null, 1, uow).First();

                    var almp1OverThreshold = new M_ALMP()
                    {
                        KSE = sampleMse2.KSE,
                        VAL = MdmAlarmValue.DeviceNeverCommunicating,
                        TYP = MdmAlarmType.NotDefined,
                        IDN = idn1,
                        KALM = null,
                        SRC = MdmAlarmSource.Device,
                        CAT = MdmAlarmCategory.Communications,
                        SEV = severity1,
                        DTS = now.AddDays(-toleranceDays1.Value - 2),
                        UCD = now,
                        UPD = now.AddHours(-12)
                    };
                    M_ALMPDB.Create(almp1OverThreshold, uow);

                    var sampleMse3 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    sampleMse3.IDN = idn2;
                    sampleMse3.CODMSE = $"mse3";
                    sampleMse3.PRT = "02";
                    sampleMse3.IDTLT = sampleMse3.CODMSE;
                    _ = MSEDB.Create(sampleMse3, uow);
                    sampleMse3 = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse3.CODMSE), null, 1, uow).First();

                    var almp2UnderThreshold = new M_ALMP()
                    {
                        KSE = sampleMse3.KSE,
                        VAL = MdmAlarmValue.DeviceNeverCommunicating,
                        TYP = MdmAlarmType.NotDefined,
                        IDN = idn2,
                        KALM = null,
                        SRC = MdmAlarmSource.Device,
                        CAT = MdmAlarmCategory.Communications,
                        SEV = severity2,
                        DTS = now.AddDays(-toleranceDays2.Value + 2),
                        UCD = now,
                        UPD = now.AddHours(-12)
                    };
                    M_ALMPDB.Create(almp2UnderThreshold, uow);

                    var sampleMse4 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    sampleMse4.IDN = idn2;
                    sampleMse4.CODMSE = $"mse4";
                    sampleMse4.PRT = "02";
                    sampleMse4.IDTLT = sampleMse4.CODMSE;
                    _ = MSEDB.Create(sampleMse4, uow);
                    sampleMse4 = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse4.CODMSE), null, 1, uow).First();

                    var almp2OverThreshold = new M_ALMP()
                    {
                        KSE = sampleMse4.KSE,
                        VAL = MdmAlarmValue.DeviceNeverCommunicating,
                        TYP = MdmAlarmType.NotDefined,
                        IDN = idn2,
                        KALM = null,
                        SRC = MdmAlarmSource.Device,
                        CAT = MdmAlarmCategory.Communications,
                        SEV = severity2,
                        DTS = now.AddDays(-toleranceDays2.Value - 2),
                        UCD = now,
                        UPD = now.AddHours(-12)
                    };
                    M_ALMPDB.Create(almp2OverThreshold, uow);

                    await service.DeviceNeverCommunicatingProcessAsync(100, deviceAlarmSettings, CancellationToken.None);

                    qb.Append($"select * from M_ALM");
                    var malms = qb.Search<M_ALM>();
                    Assert.Equal(2, malms.Count);
                    var alm1 = malms.Where(item => item.IDN == idn1 && item.KSE == almp1OverThreshold.KSE).Single();
                    var alm2 = malms.Where(item => item.IDN == idn2 && item.KSE == almp2OverThreshold.KSE).Single();
                    Assert.Equal(severity1, alm1.SEV);
                    Assert.Equal(severity2, alm2.SEV);

                    qb.Append($"select * from M_ALMO where ID = {malms[0].ID} and KID = {malms[0].LOKID}");
                    var malmo = qb.Search<M_ALM>().Single();
                    qb.Append($"select * from M_ALMO where ID = {malms[1].ID} and KID = {malms[1].LOKID}");
                    malmo = qb.Search<M_ALM>().Single();

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void BuildServiceIdnFilterTest()
        {
            var dic = new Dictionary<string, List<MdmServiceKind>>();
            var filter = M_ICOMDPDB.BuildServiceIdnFilter(dic);
            Assert.Equal(string.Empty, filter);

            dic.Add("0001", null);
            filter = M_ICOMDPDB.BuildServiceIdnFilter(dic);
            Assert.Equal(string.Empty, filter);

            dic.Clear();
            dic.Add("0001", new List<MdmServiceKind>());
            filter = M_ICOMDPDB.BuildServiceIdnFilter(dic);
            Assert.Equal(string.Empty, filter);

            dic.Clear();
            dic.Add("0001", new List<MdmServiceKind>() { MdmServiceKind.Electric });
            filter = M_ICOMDPDB.BuildServiceIdnFilter(dic);
            Assert.Equal(" and ((MSE.IDN = '0001' and MSE.KS in ('E')))", filter);

            dic.Clear();
            dic.Add("0001", new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas });
            filter = M_ICOMDPDB.BuildServiceIdnFilter(dic);
            Assert.Equal(" and ((MSE.IDN = '0001' and MSE.KS in ('E','G')))", filter);

            dic.Clear();
            dic.Add("0001", new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas });
            dic.Add("0002", new List<MdmServiceKind>() { MdmServiceKind.Gas });
            filter = M_ICOMDPDB.BuildServiceIdnFilter(dic);
            Assert.Equal(" and ((MSE.IDN = '0001' and MSE.KS in ('E','G')) or (MSE.IDN = '0002' and MSE.KS in ('G')))", filter);
        }

        private static void SaveNeverCommunicatingAlarmSettings(bool alarmEnabled, uint? toleranceDays, MdmAlarmSeverity severity, string companyId, AlarmSettingsV1Service settingService)
        {
            var settingsDto = new DeviceAlarmElectricSettingsV1()
            {
                Communications = new CommunicationsAlarmElectricSettingsV1()
                {
                    DaysOfToleranceAfterInstallation = toleranceDays,
                    DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                    {
                        Severity = severity,
                        IsEnabled = alarmEnabled
                    }
                }
            };
            settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);
        }
    }
}