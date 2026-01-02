using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Terranova.Tamm.Abstractions;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class CommAlarmProcessingTest : MdmNonParallelTester
    {
        [Fact]
        public async Task UnitOfWorkInitializationTestAsync()
        {
            CancellationToken cancellationToken = CancellationToken.None;

            using (IDeviceCommunicationSessionStatisticsV1UnitOfWork uow = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "SINFO", "M_ICOMDP", "M_ICOMDPH", "M_ICOMDA", "M_ICOMDAH");

                        var idn = SampleORM.SampleIDN;
                        var sinfo = SampleDto.CreateSampleCompany(idn, uow);

                        DeviceAlarmElectricSettingsV1 alarmSettingsToSave = new()
                        {
                            AutoResolutionInCaseOfDeviceRemoval = true,
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = MdmAlarmSeverity.Medium
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.Id, alarmSettingsToSave);

                        await uow.ProcessAlarmsAsync(10, 1, cancellationToken).ConfigureAwait(false);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task CommunicationAlarmsHistoryCleanupTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_ICOMDA", "M_ICOMDAH", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 1;
                        var nCommunications = 50;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var commIdx = 0; commIdx < nCommunications; commIdx++)
                        {
                            var icomda = new M_ICOMDA();
                            icomda.DTS = dtNow.AddDays(-commIdx).AddMinutes(-1);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItems[0].CODMSE;
                            icomda.IDN = mseItems[0].IDN;
                            icomda.DTE = dtNow.AddDays(-commIdx).AddMinutes(-1);
                            icomda.KSE = mseItems[0].KSE;
                            icomda.FSTC = commIdx % 2 == 0 ? MdmDeviceCommunicationResult.Success : MdmDeviceCommunicationResult.Failed;
                            icomda.GRA = MdmDeviceCommunicationFailReason.HostDisconnected;
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = dtNow.AddDays(-1 - commIdx);
                            icomdaItems.Add(icomda);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        await uowAlarm.CommunicationAlarmsProcessAsync(10, 20, cancellationToken);

                        qb.AppendSelectQuery<M_ICOMDAH>();
                        var commHistory = qb.Search<M_ICOMDAH>();
                        Assert.Equal(icomdaItems.Count, commHistory.Count);

                        uint thresholdDays = 5;

                        // FORCE CLEANUP BY SETTING THE DTP
                        qb.Append("update M_ICOMDAH set DTP = DTE");
                        int affectedItems = qb.Execute();
                        Assert.Equal(nCommunications, affectedItems);

                        await uowAlarm.AlarmV1Service.CommunicationAlarmsCleanupAsync(10, 10, thresholdDays, cancellationToken);

                        qb.AppendSelectQuery<M_ICOMDAH>();
                        commHistory = qb.Search<M_ICOMDAH>();
                        Assert.Equal((int)thresholdDays, commHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory]
        [InlineData(true, MdmDeviceCommunicationResult.Failed)]
        [InlineData(true, MdmDeviceCommunicationResult.PartialSuccess)]
        [InlineData(true, MdmDeviceCommunicationResult.Success)]
        [InlineData(false, MdmDeviceCommunicationResult.Failed)]
        [InlineData(false, MdmDeviceCommunicationResult.PartialSuccess)]
        [InlineData(false, MdmDeviceCommunicationResult.Success)]
        public void AutoresolveNeverCommunicatingTest(bool commAfterAlarm, MdmDeviceCommunicationResult commResult)
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                uow.TransactionalAsync(async inTransaction =>
                {
                    var commService = BuildCommunicationService(uow);
                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    IAlarmV1Service alarmService = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

                    CleanUpDbTables(uow, "SINFO", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "MSE", "MMU", "M_ICOMDP", "M_ICOMDA", "M_ICOMDAH");
                    var qb = uow.CreateQueryBuilder();

                    var startDate = DateTime.Now.AddHours(-1);
                    var resDate = startDate.AddMinutes(30);
                    var idn = SampleORM.SampleIDN;
                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);
                    var companyId = (new SINFOKEY() { IDN = idn }).GetId(uow.Encryptor);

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

                    var commAlarm = new InternalDataForAlarmProcessingV1()
                    {
                        StartDate = startDate,
                        Timestamp = startDate,
                        CompanyId = companyId,
                        WarehouseDeviceId = (new MSEKEY() { IDN = idn, KSE = mse.KSE }).GetId(context.Encryptor),
                        AlarmValue = MdmAlarmValue.DeviceNeverCommunicating,
                        UteId = (new UTEKEY() { IDN = idn, KUT = sampleUte.KUT }).GetId(context.Encryptor),
                        FurtherInfo = string.Empty,
                        Service = MdmServiceKind.Electric,
                        AlarmType = MdmAlarmType.NotDefined
                    };
                    var furtherInfo = new InternalBaseAlarmFurtherInfoV1() {};
                    var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                    {
                        Category = MdmAlarmCategory.Communications,
                        Severity = MdmAlarmSeverity.Medium,
                        AlarmSource = MdmAlarmSource.Device,
                        AlarmType = MdmAlarmType.NotDefined,
                        CurrentConfig = "testConfig"
                    };
                    repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo);

                    qb.AppendSelectQuery<M_ALM>();
                    var alms = qb.Search<M_ALM>();
                    var alm = alms.Single();

                    DeviceAlarmElectricSettingsV1 alarmSettingsToSave = new()
                    {
                        AutoResolutionInCaseOfDeviceRemoval = true,
                        Communications = new CommunicationsAlarmElectricSettingsV1()
                        {
                            DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                            {
                                IsEnabled = true,
                                Severity = MdmAlarmSeverity.Medium
                            }
                        }
                    };
                    uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.Id, alarmSettingsToSave);

                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings(false);

                    var commDate = commAfterAlarm ? startDate.AddMinutes(10) : startDate.AddMinutes(-10);
                    var micomdp = new M_ICOMDP()
                    {
                        FST = MdmDeviceCommunicationStatus.Imported,
                        DC = commDate.ToString("yyyyMMdd"),
                        TC = commDate.ToString("HHmmss"),
                        SRC = mse.IDTLT,
                        IDN = mse.IDN,
                        KSE = mse.KSE,
                        DTE = commDate,
                        FSTC = commResult,
                        GRA = MdmDeviceCommunicationFailReason.HostDisconnected,
                        MOD = MdmDeviceCommunicationMode.Primary,
                        PRX = 1,
                        PTX = 2,
                        BRX = 3,
                        BTX = 4,
                        DUR = 5,
                        BMK = HesStrategyStepKind.Readings,
                        HESTKT = "ABC",
                        UCD = DateTime.Now
                    };
                    qb.Append("INSERT INTO M_ICOMDP (FST, DC, TC, SRC, IDN, KSE, DTE, FSTC, UCD) VALUES (@FST, @DC, @TC, @SRC, @IDN, @KSE, @DTE, @FSTC, @UCD)");
                    qb.AddParams(micomdp);
                    Assert.Equal(1, qb.Execute());

                    // another older communication for the same device
                    qb.Append($"INSERT INTO M_ICOMDP (FST, DC, TC, SRC, IDN, KSE, DTE, FSTC, UCD) VALUES (@FST, '{commDate.AddDays(-1).ToString("yyyyMMdd")}', @TC, @SRC, @IDN, @KSE, @DTE, @FSTC, @UCD)");
                    qb.AddParams(micomdp);
                    Assert.Equal(1, qb.Execute());

                    await commService.ProcessAlarmsAsync(10, 10, deviceAlarmSettings, CancellationToken.None).ConfigureAwait(false);

                    await alarmService.CommunicationAlarmsProcessAsync(10, 10, deviceAlarmSettings, CancellationToken.None);

                    qb.AppendSelectQuery<M_ALM>();
                    alms = qb.Search<M_ALM>();
                    alm = alms.Single();

                    if (commAfterAlarm && (commResult == MdmDeviceCommunicationResult.Success || commResult == MdmDeviceCommunicationResult.PartialSuccess))
                    {
                        Assert.Equal(MdmAlarmStatus.Solved, alm.FST);

                        qb.AppendSelectQuery<M_ALMS>();
                        var almStats = qb.Search<M_ALMS>();
                        var solvedStat = almStats.Where(i => i.FST == MdmAlarmStatus.Solved).Single();
                        Assert.True(solvedStat.ID == alm.ID && solvedStat.KID == alm.LSKID && !solvedStat.NTE.IsNullOrEmpty());

                        Assert.Single(almStats.Where(i => i.FST == MdmAlarmStatus.ToBeSolved && i.ID == alm.ID));
                    }
                    else
                    {
                        Assert.Equal(MdmAlarmStatus.ToBeSolved, alm.FST);
                    }

                    qb.AppendSelectQuery<M_ICOMDA>();
                    var micomdas = qb.Search<M_ICOMDA>();
                    Assert.Empty(micomdas);

                    qb.AppendSelectQuery<M_ICOMDAH>();
                    var micomdah = qb.Search<M_ICOMDAH>().Single();
                    Assert.Equal(micomdah.DC, micomdp.DC);
                    Assert.Equal(micomdah.TC, micomdp.TC);
                    Assert.Equal(micomdah.SRC, micomdp.SRC);
                    Assert.Equal(micomdah.IDN, micomdp.IDN);
                    Assert.Equal(micomdah.KSE, micomdp.KSE);
                    Assert.Equal(micomdah.DTE, micomdp.DTE);
                    Assert.Equal(micomdah.FSTC, micomdp.FSTC);
                    Assert.Equal(micomdah.GRA, micomdp.GRA);
                    Assert.Equal(micomdah.MOD, micomdp.MOD);
                    Assert.Equal(micomdah.PRX, micomdp.PRX);
                    Assert.Equal(micomdah.PTX, micomdp.PTX);
                    Assert.Equal(micomdah.BRX, micomdp.BRX);
                    Assert.Equal(micomdah.BTX, micomdp.BTX);
                    Assert.Equal(micomdah.DUR, micomdp.DUR);
                    Assert.Equal(micomdah.BMK, micomdp.BMK);
                    Assert.Equal(micomdah.HESTKT, micomdp.HESTKT);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory()]
        [InlineData(true, true, true)]
        [InlineData(true, true, false)]
        [InlineData(true, false, true)]
        [InlineData(true, false, false)]
        [InlineData(false, true, true)]
        [InlineData(false, true, false)]
        [InlineData(false, false, true)]
        [InlineData(false, false, false)]
        public async Task MissingCommunicationGenerationTest(bool alarmEnabled, bool missingDailyComms, bool oneDayZeroExpected)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "SINFO", "MMU", "UTE", "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                        var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn: SampleORM.TestIDN);
                        var sinfo = SINFODB.Create(sampleSinfo, uow);

                        var kpp = CreateSamplePPR(SampleORM.TestIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.TestIDN, SampleORM.SampleCODUTE, kpp), uow);

                        MSE sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = "123456";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"234567";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2020, 1, 1);
                        MMUDB.Create(sampleMmu, uow);

                        var now = DateTime.Now;
                        var nDays = 30;
                        uint tolerance = 20;
                        uint daysThreshold = 10;
                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = tolerance,
                                MissingDeviceCommunications = new MissingDeviceCommunicationsAlarmSettingsV1()
                                {
                                    IsEnabled = alarmEnabled,
                                    Severity = MdmAlarmSeverity.Medium,
                                    CounterThreshold = daysThreshold
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);
                        var deviceAlarmSettings = uow.GetDeviceAlarmSettings();

                        var mxlycomds = new List<M_XLYCOMD>();
                        for (int nDay = 1; nDay <= nDays; nDay++)
                        {
                            mxlycomds.Add(new M_XLYCOMD()
                            {
                                IDN = SampleORM.TestIDN,
                                KSE = sampleMse.KSE,
                                DTLY = now.AddDays(-nDay),
                                NEXP = oneDayZeroExpected && nDay == 3 ? 0 : (oneDayZeroExpected ? nDay % 4 : 1)
                            });

                            var lycomdstat = new M_LYCOMDSTAT()
                            {
                                IDN = SampleORM.TestIDN,
                                KSE = sampleMse.KSE,
                                DTLY = now.AddDays(-nDay),
                                NFSTK = missingDailyComms && nDay <= daysThreshold ? 0 : (nDay % 3 == 0 ? 1 : 0),
                                NFSTO = missingDailyComms && nDay <= daysThreshold ? 0 : (nDay % 4 == 0 ? 1 : 0)
                            };
                            qb.Append("insert into M_LYCOMDSTAT (DTLY, IDN, KSE, NFSTO, NFSTK) values (@DTLY, @IDN, @KSE, @NFSTO, @NFSTK)");
                            qb.AddParams(lycomdstat);
                            qb.Execute();
                        }
                        M_XLYCOMDDB.BulkInsert(mxlycomds, uow);

                        await service.MissingCommunicationsProcessAsync(100, deviceAlarmSettings, CancellationToken.None);

                        if (alarmEnabled && missingDailyComms && !oneDayZeroExpected)
                        {
                            qb.AppendSelectQuery<M_ALM>();
                            var malm = qb.Search<M_ALM>().Single();
                            Assert.Equal(MdmAlarmStatus.ToBeSolved, malm.FST);

                            qb.AppendSelectQuery<M_ALMS>();
                            var malms = qb.Search<M_ALMS>().Single();
                            Assert.Equal(malm.LSKID, malms.KID);

                            qb.AppendSelectQuery<M_ALMO>();
                            var malmo = qb.Search<M_ALMO>().Single();
                            Assert.Equal(malm.LOKID, malmo.KID);
                        }
                        else
                        {
                            qb.AppendSelectQuery<M_ALM>();
                            var malmList = qb.Search<M_ALM>();
                            Assert.Empty(malmList);
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory()]
        [InlineData(true, true, true, false)]
        [InlineData(true, true, false, false)]
        [InlineData(true, true, false, true)]
        [InlineData(true, false, true, false)]
        [InlineData(true, false, false, false)]
        [InlineData(false, true, true, false)]
        [InlineData(false, true, false, false)]
        [InlineData(false, false, true, false)]
        [InlineData(false, false, false, false)]
        public async Task CommunicationStabilityGenerationTest(bool alarmEnabled, bool missingDailyComms, bool oneDayZeroExpected, bool testAlarmUpdate)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "SINFO", "MMU", "UTE", "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var idn2 = "2202";
                        var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);
                        var companyId2 = new SINFOKEY { IDN = idn2 }.GetId(uow.Context.Encryptor);

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                        var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                        var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };
                        var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn: SampleORM.TestIDN);
                        var sinfo = SINFODB.Create(sampleSinfo, uow);
                        SINFO sampleSinfo2 = SampleORM.BuildSampleSINFO(idn: idn2);
                        var sinfo2 = SINFODB.Create(sampleSinfo2, uow);

                        var kpp = CreateSamplePPR(SampleORM.TestIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.TestIDN, SampleORM.SampleCODUTE, kpp), uow);

                        MSE sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = "123456";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"234567";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2020, 1, 1);
                        MMUDB.Create(sampleMmu, uow);

                        MSE sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse2.IDN = idn2;
                        sampleMse2.CODMSE = "000222";
                        sampleMse2.PRT = "02";
                        sampleMse2.IDTLT = $"111222";
                        _ = MSEDB.Create(sampleMse2, uow);
                        sampleMse2 = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse2.CODMSE), null, 1, uow).First();

                        var sampleMmu2 = SampleORM.BuildSampleMMU(sampleUte, sampleMse2, uow.Context);
                        sampleMmu2.IDN = idn2;
                        sampleMmu2.DMON = new DateTime(2020, 1, 1);
                        MMUDB.Create(sampleMmu2, uow);

                        var now = DateTime.Now;
                        var nDays = 30;
                        uint tolerance = 20;
                        uint daysThreshold = 10;
                        var settingsDto = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = tolerance,
                                DeviceCommunicationsStability = new DeviceCommunicationsStabilityAlarmSettingsV1()
                                {
                                    IsEnabled = alarmEnabled,
                                    Severity = MdmAlarmSeverity.Medium,
                                    DaysThreshold = daysThreshold
                                }
                            }
                        };
                        var settingsDto2 = new DeviceAlarmElectricSettingsV1()
                        {
                            Communications = new CommunicationsAlarmElectricSettingsV1()
                            {
                                DaysOfToleranceAfterInstallation = tolerance,
                                DeviceCommunicationsStability = new DeviceCommunicationsStabilityAlarmSettingsV1()
                                {
                                    IsEnabled = alarmEnabled,
                                    Severity = MdmAlarmSeverity.Low,
                                    DaysThreshold = daysThreshold * 100
                                }
                            }
                        };
                        settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);
                        settingService.UpdateDeviceAlarmElectricSettings(companyId2, settingsDto2);
                        var deviceAlarmSettings = uow.GetDeviceAlarmSettings();

                        var mxlycomds = new List<M_XLYCOMD>();
                        for (int nDay = 1; nDay <= nDays; nDay++)
                        {
                            mxlycomds.Add(new M_XLYCOMD()
                            {
                                IDN = SampleORM.TestIDN,
                                KSE = sampleMse.KSE,
                                DTLY = now.AddDays(-nDay),
                                NEXP = oneDayZeroExpected && nDay == 3 ? 0 : (oneDayZeroExpected ? nDay % 4 : 1)
                            });

                            var lycomdstat = new M_LYCOMDSTAT()
                            {
                                IDN = SampleORM.TestIDN,
                                KSE = sampleMse.KSE,
                                DTLY = now.AddDays(-nDay),
                                NFSTK = 1,
                                NFSTO = missingDailyComms && nDay <= daysThreshold ? 0 : (nDay % 4 == 0 ? 1 : 0)
                            };
                            qb.Append("insert into M_LYCOMDSTAT (DTLY, IDN, KSE, NFSTO, NFSTK) values (@DTLY, @IDN, @KSE, @NFSTO, @NFSTK)");
                            qb.AddParams(lycomdstat);
                            qb.Execute();

                            if (nDay == 1)
                            {
                                mxlycomds.Add(new M_XLYCOMD()
                                {
                                    IDN = idn2,
                                    KSE = sampleMse2.KSE,
                                    DTLY = now.AddDays(-nDay),
                                    NEXP = 1
                                });

                                lycomdstat.IDN = idn2;
                                qb.Append("insert into M_LYCOMDSTAT (DTLY, IDN, KSE, NFSTO, NFSTK) values (@DTLY, @IDN, @KSE, @NFSTO, @NFSTK)");
                                qb.AddParams(lycomdstat);
                                qb.Execute();
                            }
                        }
                        M_XLYCOMDDB.BulkInsert(mxlycomds, uow);

                        await service.CommunicationStabilityProcessAsync(100, deviceAlarmSettings, CancellationToken.None);

                        M_ALMO malmo = null;
                        if (alarmEnabled && missingDailyComms && !oneDayZeroExpected)
                        {
                            qb.AppendSelectQuery<M_ALM>();
                            var malm = qb.Search<M_ALM>().Single();
                            Assert.Equal(MdmAlarmStatus.ToBeSolved, malm.FST);

                            qb.AppendSelectQuery<M_ALMS>();
                            var malms = qb.Search<M_ALMS>().Single();
                            Assert.Equal(malm.LSKID, malms.KID);

                            qb.AppendSelectQuery<M_ALMO>();
                            malmo = qb.Search<M_ALMO>().Single();
                            Assert.Equal(malm.LOKID, malmo.KID);

                            if (testAlarmUpdate)
                            {
                                var finfo1 = malmo.FINFO.DeserializeJson<InternalCommunicationStabilityAlarmFurtherInfoV1>(uow.Context);

                                var daysBefore = 5;

                                qb.Append($"update m_almp set dtn = '{now.AddDays(-daysBefore).ToString("yyyyMMddhhmmss")}'");
                                qb.Execute();

                                qb.Append($"update m_almo set dto = '{now.AddDays(-daysBefore).ToString("yyyyMMddhhmmss")}'");
                                qb.Execute();

                                qb.Append("delete from m_almdly");
                                qb.Execute();

                                await service.CommunicationStabilityProcessAsync(100, deviceAlarmSettings, CancellationToken.None);

                                qb.AppendSelectQuery<M_ALMO>();
                                malmo = qb.Search<M_ALMO>().Single();
                                Assert.Equal(malm.LOKID, malmo.KID);

                                var finfo2 = malmo.FINFO.DeserializeJson<InternalCommunicationStabilityAlarmFurtherInfoV1>(uow.Context);

                                Assert.Equal(finfo1.DaysWithoutSuccessCommunications + daysBefore - 1, finfo2.DaysWithoutSuccessCommunications);

                                qb.AppendSelectQuery<M_ALMP>();
                                var malmp = qb.Search<M_ALMP>().Single();
                                Assert.Equal(malmp.ALMN, finfo2.DaysWithoutSuccessCommunications);
                            }
                        }
                        else
                        {
                            qb.AppendSelectQuery<M_ALM>();
                            var malmList = qb.Search<M_ALM>();
                            Assert.Empty(malmList);
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory()]
        [InlineData(MdmAlarmValue.DeviceCommunicationStability)]
        [InlineData(MdmAlarmValue.MissingDeviceCommunications)]
        public async Task CommunicationResolutionTest(int alarmValue)
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_ICOMDA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uowAlarm };

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var now = DateTime.Now;
                        var nDevices = 20;
                        var nAlarms = 10;
                        string kseWithSolvedAlm = null;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var icomdaItems = new List<M_ICOMDA>();
                        for (var nAlm = 0; nAlm < nAlarms; nAlm++)
                        {
                            qb.Append("select * from mmu where mmu.KSE = @KSE");
                            qb.AddParam("KSE", mseItems[nAlm].KSE);
                            var mmu = qb.Search<MMU>().First();

                            var commAlarm = new InternalDataForAlarmProcessingV1()
                            {
                                StartDate = now.AddDays(-10),
                                Timestamp = now.AddDays(-10),
                                CompanyId = sinfo.GetId(uowAlarm.Encryptor),
                                WarehouseDeviceId = (new MSEKEY() { IDN = mseItems[nAlm].IDN, KSE = mseItems[nAlm].KSE }).GetId(uowAlarm.Encryptor),
                                AlarmValue = alarmValue,
                                UteId = (new UTEKEY() { IDN = mseItems[nAlm].IDN, KUT = mmu.KUT }).GetId(uowAlarm.Encryptor),
                                FurtherInfo = string.Empty,
                                Service = MdmServiceKind.Electric,
                                AlarmType = MdmAlarmType.NotDefined
                            };
                            var furtherInfo = new InternalBaseAlarmFurtherInfoV1() { };
                            var alarmBaseInfo = new InternalDataForAlarmBaseInfoV1()
                            {
                                Category = MdmAlarmCategory.Communications,
                                AlarmSource = MdmAlarmSource.Device,
                                AlarmType = MdmAlarmType.NotDefined,
                                Severity = MdmAlarmSeverity.Medium,
                                CurrentConfig = "testConfig"
                            };
                            repoAlarm.CreateAlarm(commAlarm, furtherInfo, alarmBaseInfo);

                            if (nAlm == 0)
                            {
                                qb.Append("update M_ALMP set DTM = '20230901160500' where KSE = @KSE");
                                qb.AddParam("KSE", mseItems[nAlm].KSE);
                                qb.Execute();

                                kseWithSolvedAlm = mseItems[nAlm].KSE;
                            }

                            var icomda = new M_ICOMDA();
                            icomda.DTS = now.AddDays(-1);
                            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
                            icomda.TC = icomda.DTS.ToString("HHmmss");
                            icomda.SRC = mseItems[nAlm].CODMSE;
                            icomda.IDN = mseItems[nAlm].IDN;
                            icomda.DTE = now.AddDays(-1);
                            icomda.KSE = mseItems[nAlm].KSE;
                            switch (nAlm)
                            {
                                case 1:
                                    icomda.FSTC = MdmDeviceCommunicationResult.Failed;
                                    icomda.GRA = MdmDeviceCommunicationFailReason.HostDisconnected;
                                    break;
                                case 2:
                                    icomda.FSTC = MdmDeviceCommunicationResult.PartialSuccess;
                                    break;
                                case 0:
                                default:
                                    icomda.FSTC = MdmDeviceCommunicationResult.Success;
                                    break;
                            }
                            icomda.MOD = MdmDeviceCommunicationMode.Primary;
                            icomda.UCD = now.AddDays(-1);
                            icomdaItems.Add(icomda);

                            // add older communications
                            qb.Append($"insert into M_ICOMDA (DTS, DC, TC, SRC, IDN, KSE, DTE, FSTC, GRA, MOD, UCD) values (@DTS, '{icomda.DTS.AddDays(-1).ToString("yyyyMMdd")}', @TC, @SRC, @IDN, @KSE, @DTE, @FSTC, @GRA, @MOD, @UCD)");
                            qb.AddParams(icomda);
                            Assert.Equal(1, qb.Execute());
                        }
                        qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                        await uowAlarm.CommunicationAlarmsProcessAsync(20, 20, cancellationToken);

                        qb.AppendSelectQuery<M_ICOMDAH>();
                        var icomdahs = qb.Search<M_ICOMDAH>();
                        Assert.Equal(2 * nAlarms, icomdahs.Count);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        Assert.Single(almps.Where(x => x.KSE == mseItems[0].KSE)); // manually solved
                        Assert.Single(almps.Where(x => x.KSE == mseItems[1].KSE));
                        if (alarmValue == MdmAlarmValue.DeviceCommunicationStability)
                        {
                            Assert.Equal(3, almps.Count);
                            Assert.Single(almps.Where(x => x.KSE == mseItems[2].KSE));
                        }
                        else if (alarmValue == MdmAlarmValue.MissingDeviceCommunications)
                        {
                            Assert.Equal(2, almps.Count);
                        }

                        qb.Append("select m_alm.* from m_alm");
                        var almList = qb.Search<M_ALM>();
                        Assert.Equal(10, almList.Count);
                        Assert.Single(almList.Where(x => x.KSE == mseItems[0].KSE && x.FST == MdmAlarmStatus.ToBeSolved));
                        Assert.Single(almList.Where(x => x.KSE == mseItems[1].KSE && x.FST == MdmAlarmStatus.ToBeSolved));
                        int firstIdxToCheck = -1;
                        if (alarmValue == MdmAlarmValue.DeviceCommunicationStability)
                        {
                            Assert.Single(almList.Where(x => x.KSE == mseItems[2].KSE && x.FST == MdmAlarmStatus.ToBeSolved));
                            firstIdxToCheck = 3;
                        }
                        else if (alarmValue == MdmAlarmValue.MissingDeviceCommunications)
                        {
                            Assert.Single(almList.Where(x => x.KSE == mseItems[2].KSE && x.FST == MdmAlarmStatus.Solved && !x.DTE.IsNullOrWhiteSpace()));
                            firstIdxToCheck = 2;
                        }

                        for (int idx = firstIdxToCheck; idx < 10; idx++)
                        {
                            var alm = almList.Where(x => x.IDN == mseItems[idx].IDN &&  x.KSE == mseItems[idx].KSE && x.FST == MdmAlarmStatus.Solved && x.OCCN == 1 && x.CAT == MdmAlarmCategory.Communications && x.VAL == alarmValue && x.TYP == MdmAlarmType.NotDefined && !x.DTE.IsNullOrWhiteSpace()).First();

                            qb.Append($"select m_alms.* from m_alms inner join m_alm on m_alms.id = {alm.ID} and m_alms.kid = {alm.LSKID} where m_alm.fst = '{MdmAlarmStatus.Solved.GetDbValue()}'");
                            var almsLIst = qb.Search<M_ALMS>();
                            Assert.True(almsLIst.TrueForAll(x => x.FST == MdmAlarmStatus.Solved && !x.NTE.IsNullOrEmpty()));
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ManuallySolvedAlarmsCleanupTest(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "SINFO", "M_ALMP");

                        var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uowAlarm };
                        var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uowAlarm };
                        IAlarmV1Service alarmService = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uowAlarm };

                        var nDevices = 20;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);
                        var mses = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var now = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        uint thresholdDays = 14;
                        var nProcAlarms = nDevices;
                        var deviceAlarmInfo = new List<DeviceAlarmBaseInfoV1>();

                        for (var devIdx = 0; devIdx < nProcAlarms; devIdx++)
                        {
                            var procAlm = new DeviceAlarmBaseInfoV1()
                            {
                                DeviceId = mses[devIdx].GetId(uowAlarm.Encryptor),
                                AlarmSeverity = MdmAlarmSeverity.Low,
                                AlarmType = MdmAlarmType.NotDefined,
                                AlarmSource = MdmAlarmSource.Device,
                                AlarmCategory = MdmAlarmCategory.Communications,
                                AlarmValue = MdmAlarmValue.FailedDeviceCommunications,
                                CurrentConfig = "testCfg",
                                StartDate = null,
                                AlarmCounter = devIdx,
                                CounterDate = now.ToString("yyyyMMdd").UnpackDate().Value.AddDays(-devIdx)
                            };
                            deviceAlarmInfo.Add(procAlm);
                        }
                        repoAlarm.CreateProcessingAlarms(deviceAlarmInfo);

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.Append("update M_ALMP set DTM = DTN where ALMN > 3"); // test also records with null DTM
                        Assert.Equal(nProcAlarms - 4, qb.Execute());

                        await alarmService.ManuallySolvedAlarmsCleanupAsync(100, 20, thresholdDays, cancellationToken);

                        qb.AppendSelectQuery<M_ALMP>();
                        var procAlarms = qb.Search<M_ALMP>();
                        Assert.Equal((int)thresholdDays, procAlarms.Count);
                        var threshold = now.AddDays(-thresholdDays);
                        var notLongSolved = procAlarms.Where(x => x.DTM  == null || x.DTM >= threshold);
                        Assert.Equal((int)thresholdDays, notLongSolved.Count());
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        private IDeviceCommunicationSessionStatisticsV1Service BuildCommunicationService(MdmV1UnitOfWork uow)
        {
            var repositoryRaw = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
            var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
            var repository = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
            var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
            var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var hesFactory = new HesCommandFactoryV1();

            var service = new DeviceCommunicationSessionStatisticsV1Service(repository, repositoryRaw, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
            { UnitOfWork = uow };

            return service;
        }
    }
}
