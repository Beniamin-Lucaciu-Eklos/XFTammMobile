using NPOI.SS.Formula.Functions;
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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices;
using Terranova.Tamm.Abstractions.Devices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalAlarmsTest : MdmNonParallelTester
    {
        [Theory(DisplayName = "0032 - #1 #2: Device Installation and communication received before [case 1] or after [case 2] the tolerance => cancellation of processing alarm [case 1] or preparation of Never Communicating alarm, activation of alarm and autoresolution [case 2]")]
        [InlineData(true)]
        [InlineData(false)]
        public async Task NeverCommunicatingFromInstallationToCommunicationAndAutoresolutionTestAsync(bool commBeforeTolerance)
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
            using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
            using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var commService = BuildCommunicationService(uow);
                    var alarmService = BuildAlarmService(uow);
                    var supplyPointService = uowSupplyPoint.SupplyPointV1Service;
                    var warehouseDeviceService = uowWarehouse.WarehouseDeviceV1Service;
                    var supplyPointMeterService = uowSupplyPointMeter.SupplyPointMeterV1Service;

                    CleanUpDbTables(uow, "SINFO", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "UTE", "MSE", "MMU", "M_UTEEX", "M_MSEEX", "M_MMUEX", "M_ICOMDP", "M_ICOMDA", "M_ICOMDAH", "M_ECOMD");
                    var qb = uow.CreateQueryBuilder();

                    var startDate = DateTime.Now.AddHours(-1);
                    var resDate = startDate.AddMinutes(30);
                    var idn = SampleORM.SampleIDN;
                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);

                    var now = DateTime.Now;
                    var daysOfTolerance = 10u;
                    var installationDate = commBeforeTolerance ? now.AddDays(-daysOfTolerance / 2) : now.AddDays(-daysOfTolerance * 1.5);
                    var communicationDate = now;

                    var warehouseCodmse = "123456";
                    var warehouseIdtlt = "abcdef";
                    var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: idn);
                    sampleMse.CODMSE = warehouseCodmse;
                    sampleMse.IDTLT = warehouseIdtlt;
                    sampleMse.PRT = "01";
                    var mse = MSEDB.Create(sampleMse, uow);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                    sampleMmu.DMON = installationDate;
                    MMUDB.Create(sampleMmu, uow);

                    var severity = MdmAlarmSeverity.High;
                    DeviceAlarmElectricSettingsV1 alarmSettingsToSave = new()
                    {
                        AutoResolutionInCaseOfDeviceRemoval = true,
                        Communications = new CommunicationsAlarmElectricSettingsV1()
                        {
                            DaysOfToleranceAfterInstallation = daysOfTolerance,
                            DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                            {
                                IsEnabled = true,
                                Severity = severity
                            }
                        }
                    };
                    uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.Id, alarmSettingsToSave);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings(false);

                    var mecomd = new M_ECOMD()
                    {
                        DTC = communicationDate,
                        SRC = sampleMse.IDTLT,
                        DTE = communicationDate,
                        FST = MdmDeviceCommunicationResult.Success,
                        GRA = MdmDeviceCommunicationFailReason.HostDisconnected,
                        MOD = MdmDeviceCommunicationMode.Async,
                        PRX = 9,
                        PTX = 8,
                        BRX = 7,
                        BTX = 6,
                        DUR = 5,
                        BMK = HesStrategyStepKind.Configuration,
                        HESTKT = "xyz"
                    };
                    qb.Append("insert into M_ECOMD (DTC, SRC, DTE, FST, GRA, MOD, PRX, PTX, BRX, BTX, DUR, BMK, HESTKT) values (@DTC, @SRC, @DTE, @FST, @GRA, @MOD, @PRX, @PTX, @BRX, @BTX, @DUR, @BMK, @HESTKT)");
                    qb.AddParams(mecomd);
                    qb.Execute();

                    MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn, new List<MdmServiceKind>() { MdmServiceKind.Electric });
                    MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn, new List<MdmServiceKind>() { MdmServiceKind.Electric });

                    // Masterfile synchronization and triggers creation
                    await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, CancellationToken.None).ConfigureAwait(false);
                    await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, CancellationToken.None).ConfigureAwait(false);

                    await warehouseDeviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 10, CancellationToken.None).ConfigureAwait(false);
                    await warehouseDeviceService.CheckDataChangeForTriggerCreationAsync(10, 10, 0, CancellationToken.None).ConfigureAwait(false);

                    await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, CancellationToken.None).ConfigureAwait(false);
                    await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 10, 0, CancellationToken.None).ConfigureAwait(false);
                    // Alarm trigger processing (insert in M_ALMP)
                    await alarmService.ElaborateDeviceInstallationAlarmTriggersAsync(10, 10, null, deviceAlarmSettings, null, CancellationToken.None);
                    // Alarm creation (M_ALM, M_ALMO, M_ALMS)
                    await alarmService.DeviceNeverCommunicatingProcessAsync(10, deviceAlarmSettings, CancellationToken.None);
                    // Import communications (from M_ECOMD)
                    await commService.ImportNewItemsAsync(10, 10, CancellationToken.None);
                    // Import for reporting (M_ICOMD)
                    await commService.ImportItemsForReportingAsync(10, 10, CancellationToken.None);
                    // Prepare communication for processing (M_ICOMDA)
                    await commService.ProcessAlarmsAsync(10, 10, deviceAlarmSettings, CancellationToken.None);
                    // Alarm update (M_ALM, M_ALMO, M_ALMS)
                    await alarmService.DeviceNeverCommunicatingProcessAsync(10, deviceAlarmSettings, CancellationToken.None);
                    // Alarm Autoresolution
                    await alarmService.CommunicationAlarmsProcessAsync(10, 10, deviceAlarmSettings, CancellationToken.None);
                    // Alarm history cleanup
                    await alarmService.CommunicationAlarmsCleanupAsync(10, 10, 0, CancellationToken.None);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    if (commBeforeTolerance)
                    {
                        qb.AppendSelectQuery<M_ALM>();
                        var malms = qb.Search<M_ALM>();
                        Assert.Empty(malms);

                        qb.AppendSelectQuery<M_ALMO>();
                        var malmos = qb.Search<M_ALMO>();
                        Assert.Empty(malmos);

                        qb.AppendSelectQuery<M_ALMS>();
                        var malmsList = qb.Search<M_ALMS>();
                        Assert.Empty(malmsList);
                    }
                    else
                    {
                        qb.AppendSelectQuery<M_ALM>();
                        var malm = qb.Search<M_ALM>().Single();
                        Assert.True(malm.IDN == idn && malm.KSE == sampleMse.KSE && malm.SRC == MdmAlarmSource.Device && malm.CAT == MdmAlarmCategory.Communications && malm.TYP == MdmAlarmType.NotDefined && malm.VAL == MdmAlarmValue.DeviceNeverCommunicating && malm.SEV == severity && malm.FST == MdmAlarmStatus.Solved && malm.OCCN == 1);

                        qb.AppendSelectQuery<M_ALMO>();
                        var malmo = qb.Search<M_ALMO>().Single();
                        Assert.True(malmo.ID == malm.ID && malmo.KID == malm.LOKID);

                        qb.AppendSelectQuery<M_ALMS>();
                        var malmsList = qb.Search<M_ALMS>();
                        Assert.Single(malmsList.Where(malms => malms.ID == malm.ID && malms.KID != malm.LSKID && malms.NTE.IsNullOrEmpty() && malms.FST == MdmAlarmStatus.ToBeSolved));
                        Assert.Single(malmsList.Where(malms => malms.ID == malm.ID && malms.KID == malm.LSKID && !malms.NTE.IsNullOrEmpty() && malms.FST == MdmAlarmStatus.Solved));
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0032 - #3: Device Installation, no communication received before the tolerance and device removal => activation of alarm and autoresolution on device removal")]
        public async Task NeverCommunicatingFromInstallationToRemovalAndAutoresolutionTestAsync()
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
            using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
            using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var commService = BuildCommunicationService(uow);
                    var alarmService = BuildAlarmService(uow);
                    var supplyPointService = uowSupplyPoint.SupplyPointV1Service;
                    var warehouseDeviceService = uowWarehouse.WarehouseDeviceV1Service;
                    var supplyPointMeterService = uowSupplyPointMeter.SupplyPointMeterV1Service;

                    CleanUpDbTables(uow, "SINFO", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "UTE", "MSE", "MMU", "M_UTEEX", "M_MSEEX", "M_MMUEX", "M_ICOMDP", "M_ICOMDA");
                    var qb = uow.CreateQueryBuilder();

                    var startDate = DateTime.Now.AddHours(-1);
                    var resDate = startDate.AddMinutes(30);
                    var idn = SampleORM.SampleIDN;
                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);

                    var now = DateTime.Now;
                    var daysOfTolerance = 10u;
                    var installationDate = now.AddDays(-daysOfTolerance * 1.5);
                    var communicationDate = now;

                    var warehouseCodmse = "123456";
                    var warehouseIdtlt = "abcdef";
                    var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: idn);
                    sampleMse.CODMSE = warehouseCodmse;
                    sampleMse.IDTLT = warehouseIdtlt;
                    sampleMse.PRT = "01";
                    var mse = MSEDB.Create(sampleMse, uow);

                    var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                    var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                    sampleMmu.DMON = installationDate;
                    MMUDB.Create(sampleMmu, uow);

                    var severity = MdmAlarmSeverity.High;
                    DeviceAlarmElectricSettingsV1 alarmSettingsToSave = new()
                    {
                        AutoResolutionInCaseOfDeviceRemoval = true,
                        Communications = new CommunicationsAlarmElectricSettingsV1()
                        {
                            DaysOfToleranceAfterInstallation = daysOfTolerance,
                            DeviceNeverCommunicating = new DeviceNeverCommunicatingAlarmSettingsV1()
                            {
                                IsEnabled = true,
                                Severity = severity
                            }
                        }
                    };
                    uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.Id, alarmSettingsToSave);
                    var deviceEventAlarmSettings = uow.GetDeviceEventAlarmSettings(false);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings(false);
                    var measurementAlarmSettings = uow.GetMeasurementAlarmSettings(false);

                    MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, idn, new List<MdmServiceKind>() { MdmServiceKind.Electric });
                    MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, idn, new List<MdmServiceKind>() { MdmServiceKind.Electric });

                    // Masterfile synchronization and triggers creation
                    await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, CancellationToken.None).ConfigureAwait(false);
                    await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, CancellationToken.None).ConfigureAwait(false);

                    await warehouseDeviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 10, CancellationToken.None).ConfigureAwait(false);
                    await warehouseDeviceService.CheckDataChangeForTriggerCreationAsync(10, 10, 0, CancellationToken.None).ConfigureAwait(false);

                    await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, CancellationToken.None).ConfigureAwait(false);
                    await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 10, 0, CancellationToken.None).ConfigureAwait(false);
                    // Alarm trigger processing (insert in M_ALMP)
                    await alarmService.ElaborateDeviceInstallationAlarmTriggersAsync(10, 10, null, deviceAlarmSettings, null, CancellationToken.None);
                    // Alarm creation (M_ALM, M_ALMO, M_ALMS)
                    await alarmService.DeviceNeverCommunicatingProcessAsync(10, deviceAlarmSettings, CancellationToken.None);
                    // Device removal + masterfile synchronization
                    qb.Append("update MMU set DMOF = @DMOF where IDN = @IDN and KMU = @KMU");
                    qb.AddParam("DMOF", now.ToString("yyyyMMdd"));
                    qb.AddParam("IDN", sampleMmu.IDN);
                    qb.AddParam("KMU", sampleMmu.KMU);
                    Assert.Equal(1, qb.Execute());
                    qb.Append("update M_UTEEX set MMUUPD = @UPD where IDN = @IDN and KUT = @KUT");
                    qb.AddParam("UPD", long.Parse(now.AddDays(-2).ToString("yyyyMMdd")));
                    qb.AddParam("IDN", sampleUte.IDN);
                    qb.AddParam("KUT", sampleUte.KUT);
                    Assert.Equal(1, qb.Execute());
                    await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 10, 0, CancellationToken.None).ConfigureAwait(false);
                    // Alarm update (M_ALM, M_ALMO, M_ALMS)
                    await alarmService.DeviceNeverCommunicatingProcessAsync(10, deviceAlarmSettings, CancellationToken.None);
                    // Alarm Autoresolution
                    await alarmService.ElaborateDeviceRemovalAlarmTriggersAsync(10, 10, deviceEventAlarmSettings, deviceAlarmSettings, measurementAlarmSettings, CancellationToken.None);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    var malm = qb.Search<M_ALM>().Single();
                    Assert.True(malm.IDN == idn && malm.KSE == sampleMse.KSE && malm.SRC == MdmAlarmSource.Device && malm.CAT == MdmAlarmCategory.Communications && malm.TYP == MdmAlarmType.NotDefined && malm.VAL == MdmAlarmValue.DeviceNeverCommunicating && malm.SEV == severity && malm.FST == MdmAlarmStatus.Solved && malm.OCCN == 1);

                    qb.AppendSelectQuery<M_ALMO>();
                    var malmo = qb.Search<M_ALMO>().Single();
                    Assert.True(malmo.ID == malm.ID && malmo.KID == malm.LOKID);

                    qb.AppendSelectQuery<M_ALMS>();
                    var malmsList = qb.Search<M_ALMS>();
                    Assert.Single(malmsList.Where(malms => malms.ID == malm.ID && malms.KID != malm.LSKID && malms.NTE.IsNullOrEmpty() && malms.FST == MdmAlarmStatus.ToBeSolved));
                    Assert.Single(malmsList.Where(malms => malms.ID == malm.ID && malms.KID == malm.LSKID && !malms.NTE.IsNullOrEmpty() && malms.FST == MdmAlarmStatus.Solved));

                    inTransaction.Cancel = true;
                });
            }
        }

        /// <summary>
        /// This test for stability and missing communications:
        /// - creates some devices, each with expected and actual communications for last day and the day before
        /// - makes some devices refer to new installations so they must be excluded from alarm generation
        /// - creates a Never Communicating alarm for a device so that the alarm generation is not evaluated
        /// - creates an old alarm already manually resolved so that it is replaced by a new generated alarm
        /// - creates an old alarm not yet resolved so that its occurrence is updated with new FINFO
        /// </summary>
        [Theory(DisplayName = "0032 - #4 #5: Communication Stability and Missing Communications Alarm Test")]
        [InlineData(MdmAlarmValue.DeviceCommunicationStability)]
        [InlineData(MdmAlarmValue.MissingDeviceCommunications)]
        public async Task CommunicationAlarmTest(int alarmValue)
        {
            Func<int, bool> isNewInstallation = almIdx => almIdx % 3 == 0;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "MSE", "MMU", "SINFO", "M_ALM", "M_ALMP", "M_ALMO", "M_ALMS", "M_ALMDLY", "M_XLYCOMD", "M_LYCOMDSTAT");

                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };
                    var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                    SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn: SampleORM.TestIDN);
                    var sinfo = SINFODB.Create(sampleSinfo, uow);

                    uint? daysThreshold = 2;
                    bool alarmEnabled = true;
                    uint tolerance = 1;
                    if (alarmValue == MdmAlarmValue.DeviceCommunicationStability)
                        SaveCommunicationStabilityAlarmSettings(tolerance, alarmEnabled, daysThreshold, MdmAlarmSeverity.Medium, companyId, settingService);
                    else if (alarmValue == MdmAlarmValue.MissingDeviceCommunications)
                        SaveMissingCommunicationsAlarmSettings(tolerance, alarmEnabled, daysThreshold, MdmAlarmSeverity.Medium, companyId, settingService);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings();

                    var kpp = CreateSamplePPR(SampleORM.TestIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.TestIDN, SampleORM.SampleCODUTE, kpp), uow);

                    var nDevicesToCreate = 30;
                    var recentlyResolvedAlarmReference = 200;
                    var now = DateTime.Now;
                    MSE sampleMse;
                    var qb = uow.CreateQueryBuilder();

                    var dataOldInstallations = new List<string>();
                    var dataProcDayWithMissingExpCommunications = new List<string>();
                    var dataExpectedCommunicationDays = new Dictionary<string, int>();
                    var dataExpectedNewAlarmsKse = new List<string>();
                    var dataExpectedMissingCommKse = new List<string>();

                    var currentAlmCounter = 33;

                    string kseWithExistingNeverCommAlarm = null;
                    string kseWithExistingRecentManuallyResolvedAlarm = null;
                    string kseWithExistingOldManuallyResolvedAlarm = null;
                    string kseWithExistingNotResolvedAlarm = null;
                    for (var almIdx = 0; almIdx < nDevicesToCreate; almIdx++)
                    {
                        sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = $"67-{almIdx}";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"67-{almIdx}";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = isNewInstallation(almIdx) ? DateTime.Now : new DateTime(2020, 1, 1);
                        MMUDB.Create(sampleMmu, uow);

                        if (!isNewInstallation(almIdx))
                            dataOldInstallations.Add(sampleMse.KSE);

                        // old daily processing alarms
                        var malmdly = new M_ALMDLY()
                        {
                            IDN = SampleORM.TestIDN,
                            KSE = sampleMse.KSE,
                            VAL = alarmValue,
                            DTLY = now.AddDays(-20).ToString("yyyyMMdd")
                        };
                        qb.Append("insert into M_ALMDLY (DTLY, IDN, KSE, VAL, PTAG) values (@DTLY, @IDN, @KSE, @VAL, @PTAG)");
                        qb.AddParams(malmdly);
                        qb.Execute();

                        // old XLYCOMD
                        var OldMxlycomd = new M_XLYCOMD()
                        {
                            IDN = SampleORM.TestIDN,
                            KSE = sampleMse.KSE,
                            DTLY = now.AddDays(-2),
                            NEXP = 10 + almIdx
                        };
                        // XLYCOMD of the day to process
                        var mxlycomd = new M_XLYCOMD()
                        {
                            IDN = SampleORM.TestIDN,
                            KSE = sampleMse.KSE,
                            DTLY = now.AddDays(-1),
                            NEXP = almIdx % 2
                        };
                        // next day XLYCOMD
                        var nextDayMxlycomd = new M_XLYCOMD()
                        {
                            IDN = SampleORM.TestIDN,
                            KSE = sampleMse.KSE,
                            DTLY = now,
                            NEXP = 1
                        };

                        var mxlycomds = new List<M_XLYCOMD>() { OldMxlycomd, mxlycomd, nextDayMxlycomd };
                        M_XLYCOMDDB.BulkInsert(mxlycomds, uow);

                        // old LYCOMDSTAT
                        var OldLycomdstat = new M_LYCOMDSTAT()
                        {
                            IDN = SampleORM.TestIDN,
                            KSE = sampleMse.KSE,
                            DTLY = now.AddDays(-2),
                            NFSTK = alarmValue == MdmAlarmValue.DeviceCommunicationStability ? 10 : ((almIdx % 3) == 1 ? 1 : 0),
                            NFSTO = (almIdx % 5) == 4 ? 1 : 0
                        };
                        qb.Append("insert into M_LYCOMDSTAT (DTLY, IDN, KSE, NFSTO, NFSTK) values (@DTLY, @IDN, @KSE, @NFSTO, @NFSTK)");
                        qb.AddParams(OldLycomdstat);
                        qb.Execute();

                        // LYCOMDSTAT of the day to process
                        var lycomdstat = new M_LYCOMDSTAT()
                        {
                            IDN = SampleORM.TestIDN,
                            KSE = sampleMse.KSE,
                            DTLY = now.AddDays(-1),
                            NFSTK = alarmValue == MdmAlarmValue.DeviceCommunicationStability ? 10 : ((almIdx % 3) == 1 ? 1 : 0),
                            NFSTO = (almIdx % 4) == 3 ? 1 : 0
                        };
                        qb.Append("insert into M_LYCOMDSTAT (DTLY, IDN, KSE, NFSTO, NFSTK) values (@DTLY, @IDN, @KSE, @NFSTO, @NFSTK)");
                        qb.AddParams(lycomdstat);
                        qb.Execute();

                        if ((alarmValue == MdmAlarmValue.DeviceCommunicationStability && mxlycomd.NEXP > 0 && lycomdstat.NFSTO == 0) || (alarmValue == MdmAlarmValue.MissingDeviceCommunications && mxlycomd.NEXP > 0 && lycomdstat.NFSTO == 0 && lycomdstat.NFSTK == 0))
                            dataProcDayWithMissingExpCommunications.Add(mxlycomd.KSE);

                        if (mxlycomd.NEXP == 1 && lycomdstat.NFSTO == 0 && !isNewInstallation(almIdx))
                        {
                            var almp = new M_ALMP()
                            {
                                IDN = mxlycomd.IDN,
                                KSE = mxlycomd.KSE,
                                KALM = 123,
                                SRC = MdmAlarmSource.Device,
                                CAT = MdmAlarmCategory.Communications,
                                TYP = MdmAlarmType.NotDefined,
                                SEV = MdmAlarmSeverity.Medium,
                                UCD = DateTime.Now,
                                UPD = DateTime.Now
                            };
                            if (kseWithExistingNeverCommAlarm == null)
                            {
                                almp.KALM = 100;
                                almp.VAL = MdmAlarmValue.DeviceNeverCommunicating;
                                M_ALMPDB.Create(almp, uow);

                                kseWithExistingNeverCommAlarm = mxlycomd.KSE;
                            }
                            else if (kseWithExistingRecentManuallyResolvedAlarm == null)
                            {
                                almp.KALM = recentlyResolvedAlarmReference;
                                almp.VAL = alarmValue;
                                almp.DTM = DateTime.Now.AddMinutes(-10);
                                M_ALMPDB.Create(almp, uow);

                                kseWithExistingRecentManuallyResolvedAlarm = mxlycomd.KSE;
                            }
                            else if (kseWithExistingOldManuallyResolvedAlarm == null)
                            {
                                almp.KALM = 201;
                                almp.VAL = alarmValue;
                                almp.DTM = DateTime.Now.AddMonths(-10);
                                M_ALMPDB.Create(almp, uow);

                                kseWithExistingOldManuallyResolvedAlarm = mxlycomd.KSE;

                                var nexp = mxlycomd.NEXP;
                                if (OldLycomdstat.NFSTO == 0)
                                    nexp += OldMxlycomd.NEXP;
                                dataExpectedCommunicationDays.Add(mxlycomd.KSE, (int)daysThreshold);

                                if (lycomdstat.NFSTO + lycomdstat.NFSTK == 0 && mxlycomd.NEXP > 0 &&
                                    OldLycomdstat.NFSTO + OldLycomdstat.NFSTK == 0 && OldMxlycomd.NEXP > 0)
                                    dataExpectedMissingCommKse.Add(mxlycomd.KSE);

                                dataExpectedNewAlarmsKse.Add(kseWithExistingOldManuallyResolvedAlarm);
                            }
                            else if (kseWithExistingNotResolvedAlarm == null)
                            {
                                M_ALMDB.Create(new M_ALM()
                                {
                                    KSE = mxlycomd.KSE,
                                    VAL = alarmValue,
                                    TYP = MdmAlarmType.NotDefined,
                                    IDN = mxlycomd.IDN,
                                    SRC = MdmAlarmSource.Device,
                                    CAT = MdmAlarmCategory.Communications,
                                    SEV = MdmAlarmSeverity.Medium,
                                    DTS = now.AddDays(-20),
                                    UCD = now,
                                    UPD = null,
                                    OCCN = 1
                                }, uow);
                                qb.Append($"select * from M_ALM where KSE = '{mxlycomd.KSE}'");
                                var malm = qb.Search<M_ALM>().First();

                                qb.Append($"insert into M_ALMO (ID, DTO, DTD) values ({malm.ID}, '20201010121212', '20201010121212')");
                                Assert.Equal(1, qb.Execute());

                                qb.Append($"select * from M_ALMO where ID = {malm.ID}");
                                var malmo = qb.Search<M_ALMO>().First();

                                qb.Append($"insert into M_ALMS (ID, DTS, FST, UPS) values ({malm.ID}, '20201010121212', 'N', 'MDM')");
                                Assert.Equal(1, qb.Execute());

                                qb.Append($"select * from M_ALMS where ID = {malm.ID}");
                                var malms = qb.Search<M_ALMS>().First();

                                qb.Append($"update M_ALM set LOKID = {malmo.KID}, LSKID = {malms.KID} where ID = {malm.ID}");
                                Assert.Equal(1, qb.Execute());

                                almp.KALM = malm.ID;
                                almp.VAL = alarmValue;
                                almp.DTS = now.AddDays(-20);
                                almp.ALMN = currentAlmCounter;
                                almp.DTN = now.AddMonths(-1);
                                M_ALMPDB.Create(almp, uow);

                                kseWithExistingNotResolvedAlarm = mxlycomd.KSE;

                                var nexp = mxlycomd.NEXP;
                                if (OldLycomdstat.NFSTO == 0)
                                    nexp += OldMxlycomd.NEXP;
                                dataExpectedCommunicationDays.Add(mxlycomd.KSE, currentAlmCounter + (int)daysThreshold);

                                if (lycomdstat.NFSTO + lycomdstat.NFSTK == 0 && mxlycomd.NEXP > 0 &&
                                    OldLycomdstat.NFSTO + OldLycomdstat.NFSTK == 0 && OldMxlycomd.NEXP > 0)
                                    dataExpectedMissingCommKse.Add(mxlycomd.KSE);

                                dataExpectedNewAlarmsKse.Add(kseWithExistingNotResolvedAlarm);
                            }
                            else
                            {
                                dataExpectedNewAlarmsKse.Add(mxlycomd.KSE);

                                var nexp = mxlycomd.NEXP;
                                if (OldLycomdstat.NFSTO == 0)
                                {
                                    nexp += OldMxlycomd.NEXP;
                                    dataExpectedCommunicationDays.Add(mxlycomd.KSE, (int)daysThreshold);
                                }

                                if (lycomdstat.NFSTO + lycomdstat.NFSTK == 0 && mxlycomd.NEXP > 0 &&
                                    OldLycomdstat.NFSTO + OldLycomdstat.NFSTK == 0 && OldMxlycomd.NEXP > 0)
                                    dataExpectedMissingCommKse.Add(mxlycomd.KSE);
                            }
                        }
                    }

                    if (alarmValue == MdmAlarmValue.DeviceCommunicationStability)
                        await service.CommunicationStabilityProcessAsync(100, deviceAlarmSettings, CancellationToken.None);
                    else if (alarmValue == MdmAlarmValue.MissingDeviceCommunications)
                        await service.MissingCommunicationsProcessAsync(100, deviceAlarmSettings, CancellationToken.None);

                    qb.AppendSelectQuery<MSE>();
                    var mses = qb.Search<MSE>();
                    Assert.Equal(nDevicesToCreate, mses.Count);

                    var expAlmDlyIds = mses.Select(x => x.KSE).Where(kse => dataOldInstallations.Contains(kse) && kse != kseWithExistingNeverCommAlarm && dataProcDayWithMissingExpCommunications.Contains(kse)).ToList();

                    qb.AppendSelectQuery<M_ALMDLY>();
                    var malmdlys = qb.Search<M_ALMDLY>();
                    Assert.Equal(expAlmDlyIds.Count, malmdlys.Count);
                    malmdlys.TrueForAll(x => expAlmDlyIds.Contains(x.KSE));

                    qb.AppendSelectQuery<M_ALMP>();
                    var malps = qb.Search<M_ALMP>();

                    var malp = malps.Where(x => x.KSE == kseWithExistingRecentManuallyResolvedAlarm && x.KALM == recentlyResolvedAlarmReference).First();
                    Assert.NotNull(malp);

                    malp = malps.Where(x => x.KSE == kseWithExistingOldManuallyResolvedAlarm && x.KALM != recentlyResolvedAlarmReference).First();
                    Assert.NotNull(malp);

                    qb.AppendSelectQuery<M_ALM>();
                    var malmList = qb.Search<M_ALM>();

                    if (alarmValue == MdmAlarmValue.DeviceCommunicationStability)
                    {
                        foreach (var kse in dataExpectedCommunicationDays.Keys)
                        {
                            var malm = malmList.Where(x => x.KSE == kse).First();
                            qb.Append($"select * from M_ALMO where ID = {malm.ID} and KID = {malm.LOKID}");
                            var malmo = qb.Search<M_ALMO>().First();
                            var finfo = malmo.FINFO.DeserializeJson<InternalCommunicationStabilityAlarmFurtherInfoV1>(uow.Context);
                            Assert.Equal(dataExpectedCommunicationDays[kse], finfo.DaysWithoutSuccessCommunications);
                        }
                    }
                    else if (alarmValue == MdmAlarmValue.MissingDeviceCommunications)
                    {
                        foreach (var kse in dataExpectedMissingCommKse)
                        {
                            var malm = malmList.Where(x => x.KSE == kse).First();
                            qb.Append($"select * from M_ALMO where ID = {malm.ID} and KID = {malm.LOKID}");
                            var malmo = qb.Search<M_ALMO>().First();
                            var finfo = malmo.FINFO.DeserializeJson<InternalMissingCommunicationsAlarmFurtherInfoV1>(uow.Context);
                            Assert.Equal((int)daysThreshold.Value + currentAlmCounter, finfo.DaysWithoutCommunications);
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0032 - #6: Consecutive KOs Alarm Test - KO sequence over threshold")]
        public async Task ConsecutiveKOsSequenceOverThresholdAlarmTest()
        {
            var nDevices = 10;
            Func<int, bool> isNewInstallation = devIdx => devIdx < nDevices / 2;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "MSE", "MMU", "SINFO", "M_ALM", "M_ALMP", "M_ALMO", "M_ALMS");

                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };
                    var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                    SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn: SampleORM.TestIDN);
                    var sinfo = SINFODB.Create(sampleSinfo, uow);

                    uint? daysThreshold = 10;
                    SaveConsecutiveKOsAlarmSettings(daysThreshold, MdmAlarmSeverity.High, companyId, settingService);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings();

                    var kpp = CreateSamplePPR(SampleORM.TestIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.TestIDN, SampleORM.SampleCODUTE, kpp), uow);

                    var now = DateTime.Now;
                    var oldDevicesAge = 100;
                    var newDevicesAge = 20;
                    var oldInstallationDate = now.AddDays(-oldDevicesAge);
                    var newInstallationDate = now.AddDays(-newDevicesAge);
                    MSE sampleMse;
                    var sampleMses = new List<MSE>();
                    var qb = uow.CreateQueryBuilder();

                    for (var devIdx = 0; devIdx < nDevices; devIdx++)
                    {
                        sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = $"99-{devIdx}";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"99-{devIdx}";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();
                        sampleMses.Add(sampleMse);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = isNewInstallation(devIdx) ? newInstallationDate : oldInstallationDate;
                        MMUDB.Create(sampleMmu, uow);
                    }

                    // create sequences of OK comms
                    var firstCommAge = newDevicesAge + 10;
                    var okSeqLength = 5;
                    var icomdaItems = new List<M_ICOMDA>();
                    foreach (var mse in sampleMses)
                    {
                        for (var nComm = 0; nComm < okSeqLength; nComm++)
                            icomdaItems.Add(CreateCommunication(mse, now.AddDays(-firstCommAge + nComm), MdmDeviceCommunicationResult.Success));
                    }
                    qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                    await service.CommunicationAlarmsProcessAsync(100, 50, deviceAlarmSettings, CancellationToken.None);

                    var malmps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                    Assert.Empty(malmps);
                    var malms = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                    Assert.Empty(malmps);

                    // create sequences of failed comms with length above threshold
                    firstCommAge = newDevicesAge + 4;
                    var koSeqLength = 15;
                    int? nAfterNewInstallation = null;
                    DateTime? lastComm = null;
                    icomdaItems = new List<M_ICOMDA>();
                    foreach (var mse in sampleMses)
                    {
                        var counterNewInst = 0;
                        DateTime? lastDevComm = null;
                        for (var nComm = 0; nComm < koSeqLength; nComm++)
                        {
                            var icomda = CreateCommunication(mse, now.AddDays(-firstCommAge + nComm), MdmDeviceCommunicationResult.PartialSuccess);
                            icomdaItems.Add(icomda);

                            if (icomda.DTS > newInstallationDate)
                                counterNewInst++;

                            lastDevComm = icomda.DTS;
                        }

                        if (nAfterNewInstallation == null)
                            nAfterNewInstallation = counterNewInst;
                        if (lastComm == null)
                            lastComm = lastDevComm;
                    }
                    qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                    await service.CommunicationAlarmsProcessAsync(100, 50, deviceAlarmSettings, CancellationToken.None);

                    malmps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                    Assert.Equal(nDevices, malmps.Count);
                    for (var devIdx = 0; devIdx < nDevices; devIdx++)
                    {
                        var almp = malmps.Where(x => x.IDN == sampleMses[devIdx].IDN && x.KSE == sampleMses[devIdx].KSE).Single();
                        if (isNewInstallation(devIdx))
                        {
                            Assert.Equal(nAfterNewInstallation, almp.ALMN);
                        }
                        else
                        {
                            Assert.Equal(koSeqLength, almp.ALMN);
                        }
                        Assert.Equal(lastComm.Value.ToString("yyyyMMddHHmmss"), almp.DTN.Value.ToString("yyyyMMddHHmmss"));
                    }

                    malms = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                    Assert.Equal(nDevices, malms.Count);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0032 - #7: Consecutive KOs Alarm Test - creation and autosolve")]
        public async Task ConsecutiveKOsCreationAndAutosolveAlarmTest()
        {
            var nDevices = 10;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "MSE", "MMU", "SINFO", "M_ALM", "M_ALMP", "M_ALMO", "M_ALMS");

                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
                    var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var service = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };
                    var settingService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                    SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn: SampleORM.TestIDN);
                    var sinfo = SINFODB.Create(sampleSinfo, uow);

                    uint? daysThreshold = 5;
                    SaveConsecutiveKOsAlarmSettings(daysThreshold, MdmAlarmSeverity.High, companyId, settingService);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings();

                    var kpp = CreateSamplePPR(SampleORM.TestIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                    var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.TestIDN, SampleORM.SampleCODUTE, kpp), uow);

                    var now = DateTime.Now;
                    MSE sampleMse;
                    var sampleMses = new List<MSE>();
                    var qb = uow.CreateQueryBuilder();

                    for (var devIdx = 0; devIdx < nDevices; devIdx++)
                    {
                        sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.IDN = SampleORM.TestIDN;
                        sampleMse.CODMSE = $"99-{devIdx}";
                        sampleMse.PRT = "02";
                        sampleMse.IDTLT = $"99-{devIdx}";
                        _ = MSEDB.Create(sampleMse, uow);
                        sampleMse = MSEDB.Search(null, new TrnStringArrayFilter(sampleMse.CODMSE), null, 1, uow).First();
                        sampleMses.Add(sampleMse);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = now.AddDays(-100);
                        MMUDB.Create(sampleMmu, uow);
                    }

                    // create sequences of OK comms
                    var firstCommAge = 10;
                    var okSeqLength = 2;
                    var icomdaItems = new List<M_ICOMDA>();
                    foreach (var mse in sampleMses)
                    {
                        for (var nComm = 0; nComm < okSeqLength; nComm++)
                            icomdaItems.Add(CreateCommunication(mse, now.AddDays(-firstCommAge + nComm), MdmDeviceCommunicationResult.Success));
                    }
                    qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                    await service.CommunicationAlarmsProcessAsync(100, 50, deviceAlarmSettings, CancellationToken.None);

                    var malmps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                    Assert.Empty(malmps);
                    var malms = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                    Assert.Empty(malmps);

                    // create sequences of failed comms with length below threshold
                    firstCommAge = 8;
                    var koSeqLength = 3;
                    DateTime? lastComm = null;
                    icomdaItems = new List<M_ICOMDA>();
                    foreach (var mse in sampleMses)
                    {
                        DateTime? lastDevComm = null;
                        for (var nComm = 0; nComm < koSeqLength; nComm++)
                        {
                            var icomda = CreateCommunication(mse, now.AddDays(-firstCommAge + nComm), MdmDeviceCommunicationResult.PartialSuccess);
                            icomdaItems.Add(icomda);

                            lastDevComm = icomda.DTS;
                        }

                        if (lastComm == null)
                            lastComm = lastDevComm;
                    }
                    qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                    await service.CommunicationAlarmsProcessAsync(100, 50, deviceAlarmSettings, CancellationToken.None);

                    malmps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                    Assert.Equal(nDevices, malmps.Where(x => x.KALM == null && x.ALMN == koSeqLength && x.DTN.Value.ToString("yyyyMMddHHmmss") == lastComm.Value.ToString("yyyyMMddHHmmss")).Count());

                    malms = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                    Assert.Empty(malms);

                    // create further sequences of failed comms with length below threshold but creating alarms together with previous failures
                    firstCommAge = 5;
                    koSeqLength = 3;
                    lastComm = null;
                    icomdaItems = new List<M_ICOMDA>();
                    foreach (var mse in sampleMses)
                    {
                        DateTime? lastDevComm = null;
                        for (var nComm = 0; nComm < koSeqLength; nComm++)
                        {
                            var icomda = CreateCommunication(mse, now.AddDays(-firstCommAge + nComm), MdmDeviceCommunicationResult.PartialSuccess);
                            icomdaItems.Add(icomda);

                            lastDevComm = icomda.DTS;
                        }

                        if (lastComm == null)
                            lastComm = lastDevComm;
                    }
                    qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                    await service.CommunicationAlarmsProcessAsync(100, 50, deviceAlarmSettings, CancellationToken.None);

                    malmps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                    Assert.Equal(nDevices, malmps.Where(x => x.KALM != null && x.ALMN == 6 && x.DTN.Value.ToString("yyyyMMddHHmmss") == lastComm.Value.ToString("yyyyMMddHHmmss")).Count());

                    malms = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                    Assert.Equal(nDevices, malmps.Where(x => x.VAL == MdmAlarmValue.FailedDeviceCommunications).Count());

                    // create further sequences of Success comms
                    firstCommAge = 2;
                    lastComm = null;
                    icomdaItems = new List<M_ICOMDA>();
                    foreach (var mse in sampleMses)
                    {
                        DateTime? lastDevComm = null;
                        var icomda = CreateCommunication(mse, now.AddDays(-firstCommAge), MdmDeviceCommunicationResult.Success);
                        icomdaItems.Add(icomda);

                        lastDevComm = icomda.DTS;

                        if (lastComm == null)
                            lastComm = lastDevComm;
                    }
                    qb.BulkInsert(icomdaItems, b => b.TargetTable("M_ICOMDA"));

                    await service.CommunicationAlarmsProcessAsync(100, 50, deviceAlarmSettings, CancellationToken.None);

                    malmps = qb.AppendSelectQuery<M_ALMP>().Search<M_ALMP>();
                    Assert.Empty(malmps);

                    malms = qb.AppendSelectQuery<M_ALM>().Search<M_ALM>();
                    Assert.Equal(nDevices, malms.Count);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact(DisplayName = "0032 - #8: Clock misalignment test: creation, manual resolution, autoresolution")]
        public async Task ClockMisalignmentTestAsync()
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            using (var uowDeviceData = DependencyResolverV1.GetDeviceDataV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var commService = BuildCommunicationService(uow);
                    var alarmService = BuildAlarmService(uow);

                    CleanUpDbTables(uow, "SINFO", "SINFOH", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "M_EDED", "M_IDEDP", "M_IDED", "M_IDEDA", "M_IDEDAH");
                    var qb = uow.CreateQueryBuilder();

                    var nDevices = 3;
                    StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uow);

                    var mseItems = MSEDB.Search(null, null, null, 0, uow);

                    var idn = mseItems[0].IDN;
                    SINFOKEY sinfoKey = new SINFOKEY() { IDN = idn };

                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);

                    var clockThreshold = 10u;
                    var severity = MdmAlarmSeverity.High;
                    DeviceAlarmElectricSettingsV1 alarmSettingsToSave = new()
                    {
                        Clock = new ClockAlarmElectricSettingsV1()
                        {
                            Misalignment = new ClockMisalignmentAlarmSettingsV1()
                            {
                                IsEnabled = true,
                                SecThreshold = clockThreshold,
                                Severity = severity
                            }
                        }
                    };
                    uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfoKey.GetId(uow.Encryptor), alarmSettingsToSave);
                    var deviceAlarmSettings = uow.GetDeviceAlarmSettings(false);

                    var dtNow = DateTime.Now;
                    var meded1 = BuildClockMisalignment(mseItems[0], dtNow.AddMinutes(-31), (int)clockThreshold - 1);
                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded1);
                    qb.Execute();

                    var misalignmentDev2a = (int)clockThreshold + 2;
                    var meded2 = BuildClockMisalignment(mseItems[1], dtNow.AddMinutes(-32), misalignmentDev2a);
                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded2);
                    qb.Execute();
                    var misalignmentDev3a = (int)clockThreshold + 3;
                    var meded3 = BuildClockMisalignment(mseItems[2], dtNow.AddMinutes(-33), misalignmentDev3a);

                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded3);
                    qb.Execute();

                    await RunDeviceDataWFAndAlarmProcessing(uow, uowDeviceData, deviceAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Equal(2, malmps.Count);
                    var almp1 = malmps.Where(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE).Single();
                    var almp2 = malmps.Where(item => item.IDN == mseItems[2].IDN && item.KSE == mseItems[2].KSE).Single();

                    qb.AppendSelectQuery<M_ALM>();
                    var malms = qb.Search<M_ALM>();
                    Assert.Equal(2, malms.Count);
                    var alm1 = malms.Where(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE && item.ID == almp1.KALM).Single();
                    var alm2 = malms.Where(item => item.IDN == mseItems[2].IDN && item.KSE == mseItems[2].KSE && item.ID == almp2.KALM).Single();

                    qb.AppendSelectQuery<M_ALMO>();
                    var malmos = qb.Search<M_ALMO>();
                    Assert.Equal(2, malmos.Count);
                    var almo1 = malmos.Where(item => item.ID == alm1.ID).Single();
                    var finfo = almo1.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(meded2.VAL.TryParseAsInt(), finfo.LastClockMisalignmentSec);
                    var almo2 = malmos.Where(item => item.ID == alm2.ID).Single();
                    finfo = almo2.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(meded3.VAL.TryParseAsInt(), finfo.LastClockMisalignmentSec);

                    qb.AppendSelectQuery<M_ALMS>();
                    var malmsList = qb.Search<M_ALMS>();
                    Assert.Equal(2, malmsList.Count);
                    var alms1 = malmsList.Where(item => item.ID == alm1.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    var alms2 = malmsList.Where(item => item.ID == alm2.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();

                    // insert device data with previous dates
                    meded2 = BuildClockMisalignment(mseItems[1], dtNow.AddMinutes(-41), (int)clockThreshold + 20);
                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded2);
                    qb.Execute();
                    meded3 = BuildClockMisalignment(mseItems[2], dtNow.AddMinutes(-42), (int)clockThreshold + 30);

                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded3);
                    qb.Execute();

                    await RunDeviceDataWFAndAlarmProcessing(uow, uowDeviceData, deviceAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Equal(2, malmps.Count);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Equal(2, malms.Count);

                    qb.AppendSelectQuery<M_ALMO>();
                    malmos = qb.Search<M_ALMO>();
                    Assert.Equal(2, malmos.Count);
                    almo1 = malmos.Where(item => item.ID == alm1.ID).Single();
                    finfo = almo1.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(misalignmentDev2a, finfo.LastClockMisalignmentSec);
                    almo2 = malmos.Where(item => item.ID == alm2.ID).Single();
                    finfo = almo2.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(misalignmentDev3a, finfo.LastClockMisalignmentSec);

                    qb.AppendSelectQuery<M_ALMS>();
                    malmsList = qb.Search<M_ALMS>();
                    Assert.Equal(2, malmsList.Count);
                    alms1 = malmsList.Where(item => item.ID == alm1.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    alms2 = malmsList.Where(item => item.ID == alm2.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();

                    // insert newer device data
                    meded2 = BuildClockMisalignment(mseItems[1], dtNow.AddMinutes(-21), (int)clockThreshold + 200);
                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded2);
                    qb.Execute();
                    meded3 = BuildClockMisalignment(mseItems[2], dtNow.AddMinutes(-22), (int)clockThreshold + 300);
                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded3);
                    qb.Execute();

                    await RunDeviceDataWFAndAlarmProcessing(uow, uowDeviceData, deviceAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMO>();
                    malmos = qb.Search<M_ALMO>();
                    Assert.Equal(2, malmos.Count);
                    almo1 = malmos.Where(item => item.ID == alm1.ID).Single();
                    finfo = almo1.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(meded2.VAL.TryParseAsInt(), finfo.LastClockMisalignmentSec);
                    almo2 = malmos.Where(item => item.ID == alm2.ID).Single();
                    finfo = almo2.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(meded3.VAL.TryParseAsInt(), finfo.LastClockMisalignmentSec);

                    qb.AppendSelectQuery<M_ALMS>();
                    malmsList = qb.Search<M_ALMS>();
                    Assert.Equal(2, malmsList.Count);
                    alms1 = malmsList.Where(item => item.ID == alm1.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    alms2 = malmsList.Where(item => item.ID == alm2.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();

                    // insert newer device data below the misalignment threshold
                    meded2 = BuildClockMisalignment(mseItems[1], dtNow.AddMinutes(-11), (int)clockThreshold / 2);
                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded2);
                    qb.Execute();

                    // Resolve manually the other alarm
                    var mAlms = M_ALMSDB.Create(new M_ALMS() { ID = alm2.ID, DTS = dtNow, FST = MdmAlarmStatus.Solved, NTE = "solved by UT" }, uow);
                    var affectedAlmRows = M_ALMDB.UpdateStatusInfo(alm2, mAlms.FST, mAlms.KID, "operator", dtNow, uow, dtNow);
                    M_ALMPDB.ResetProcessingAlarmOnManualResolution(alm2, dtNow, uow);

                    await RunDeviceDataWFAndAlarmProcessing(uow, uowDeviceData, deviceAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Single(malmps.Where(item => item.KSE == mseItems[2].KSE && item.DTM != null));

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Single(malms.Where(item => item.KSE == mseItems[1].KSE && item.FST == MdmAlarmStatus.Solved));
                    Assert.Single(malms.Where(item => item.KSE == mseItems[2].KSE && item.FST == MdmAlarmStatus.Solved));

                    qb.AppendSelectQuery<M_ALMO>();
                    malmos = qb.Search<M_ALMO>();
                    Assert.Equal(2, malmos.Count);
                    almo1 = malmos.Where(item => item.ID == alm1.ID).Single();
                    almo2 = malmos.Where(item => item.ID == alm2.ID).Single();

                    qb.AppendSelectQuery<M_ALMS>();
                    malmsList = qb.Search<M_ALMS>();
                    Assert.Equal(4, malmsList.Count);
                    alms1 = malmsList.Where(item => item.ID == alm1.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    alms2 = malmsList.Where(item => item.ID == alm2.ID && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    alms1 = malmsList.Where(item => item.ID == alm1.ID && item.FST == MdmAlarmStatus.Solved).Single();
                    alms2 = malmsList.Where(item => item.ID == alm2.ID && item.FST == MdmAlarmStatus.Solved).Single();

                    // insert a new misalignment corresponding to the manually resolved alarm
                    meded3 = BuildClockMisalignment(mseItems[2], dtNow.AddMinutes(-8), (int)clockThreshold + 10);
                    qb.Append("insert into M_EDED (CODE, CODMSE, IDTLT, DTA, DTE, TSTORE, DTC, RSRC, TSRC, CAT, VAL, UOM) values (@CODE, @CODMSE, @IDTLT, @DTA, @DTE, @TSTORE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM)");
                    qb.AddParams(meded3);
                    qb.Execute();

                    await RunDeviceDataWFAndAlarmProcessing(uow, uowDeviceData, deviceAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Single(malmps.Where(item => item.KSE == mseItems[2].KSE && item.DTM == null));

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Single(malms.Where(item => item.KSE == mseItems[2].KSE && item.FST == MdmAlarmStatus.Solved));
                    Assert.Single(malms.Where(item => item.KSE == mseItems[2].KSE && item.FST == MdmAlarmStatus.ToBeSolved));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0032 - #9: Invalid Totalizer test: creation, update, autoresolution")]
        public async Task InvalidTotalizerTestAsync()
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            using (var uowReadings = DependencyResolverV1.GetReadingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var alarmService = BuildAlarmService(uow);

                    CleanUpDbTables(uow, "SINFO", "SINFOH", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "M_EREA", "M_IREAP", "M_IREA", "M_IREAA", "M_IREAAH");
                    var qb = uow.CreateQueryBuilder();

                    var nDevices = 3;
                    StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uow);

                    var mseItems = MSEDB.Search(null, null, null, 0, uow);

                    var idn = mseItems[0].IDN;
                    SINFOKEY sinfoKey = new SINFOKEY() { IDN = idn };

                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);

                    MeasurementAlarmElectricSettingsV1 alarmSettingsToSave = new()
                    {
                        Consumption = new ConsumptionAlarmElectricSettingsV1()
                        {
                            InvalidTotalizer = new InvalidConsumptionAlarmElectricSettingsV1()
                            {
                                ActiveEnergyExport = new InvalidSampleAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    CounterThreshold = 5,
                                    Severity = MdmAlarmSeverity.Medium,
                                    ValidSamplesCounterThresholdForAutoResolution = 2
                                },
                                ActiveEnergyImport = new InvalidSampleAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    CounterThreshold = 5,
                                    Severity = MdmAlarmSeverity.High,
                                    ValidSamplesCounterThresholdForAutoResolution = 2
                                }
                            }
                        }
                    };
                    uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfoKey.GetId(uow.Encryptor), alarmSettingsToSave);
                    var readingsAlarmSettings = uow.GetMeasurementAlarmSettings(false);

                    var dtNow = DateTime.Now;

                    // Readings: OK
                    CreateTestMeasurement(4, dtNow.AddDays(-30), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Ok, uow);
                    CreateTestMeasurement(4, dtNow.AddDays(-30), mseItems[1], MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingValidity.Ok, uow);
                    CreateTestMeasurement(4, dtNow.AddDays(-30), mseItems[2], MdmReadingMeasureType.PeakPower_Active_Exc, MdmReadingValidity.Ok, uow);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    var malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // Readings: Invalid below threshold
                    CreateTestMeasurement(4, dtNow.AddDays(-25), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Invalid, uow);
                    CreateTestMeasurement(4, dtNow.AddDays(-25), mseItems[1], MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingValidity.Invalid, uow);
                    CreateTestMeasurement(4, dtNow.AddDays(-25), mseItems[2], MdmReadingMeasureType.PeakPower_Active_Exc, MdmReadingValidity.Invalid, uow);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // Readings: Ok below threshold and Invalid
                    CreateTestMeasurement(2, dtNow.AddDays(-15), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Ok, uow);
                    CreateTestMeasurement(2, dtNow.AddDays(-15), mseItems[1], MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingValidity.Invalid, uow);
                    CreateTestMeasurement(2, dtNow.AddDays(-15), mseItems[2], MdmReadingMeasureType.PeakPower_Active_Exc, MdmReadingValidity.Invalid, uow);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Single(malmps);
                    var almp1a = malmps.Where(item => item.KSE == mseItems[1].KSE && item.IDN == mseItems[1].IDN).Single();
                    Assert.Equal(5, almp1a.ALMN);
                    Assert.NotNull(almp1a.DTN);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Single(malms);
                    var alm1a = malms.Where(item => item.KSE == mseItems[1].KSE && item.IDN == mseItems[1].IDN && item.TYP == MdmAlarmType.ActiveEnergyExport && item.VAL == MdmAlarmValue.InvalidTotalizers && item.CAT == MdmAlarmCategory.Consumption && item.FST == MdmAlarmStatus.ToBeSolved).Single();

                    qb.AppendSelectQuery<M_ALMO>();
                    var almos = qb.Search<M_ALMO>();
                    Assert.Single(almos);
                    var almo1a = almos.Where(item => item.ID == alm1a.ID).Single();
                    var finfo = almo1a.FINFO.DeserializeJson<InternalInvalidTotalizerAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(5, finfo.InvalidReadingsCount);

                    // Invalid on meter with alarm: alarm update
                    CreateTestMeasurement(1, dtNow.AddDays(-10), mseItems[1], MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingValidity.Invalid, uow);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Single(malmps);
                    var almp1b = malmps.Where(item => item.KSE == mseItems[1].KSE && item.IDN == mseItems[1].IDN).Single();
                    Assert.Equal(6, almp1b.ALMN);
                    Assert.NotNull(almp1b.DTN);

                    // Ok on meter with alarm: no alarm update
                    CreateTestMeasurement(1, dtNow.AddDays(-5), mseItems[1], MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingValidity.Ok, uow);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Single(malmps);
                    var almp1c = malmps.Where(item => item.KSE == mseItems[1].KSE && item.IDN == mseItems[1].IDN).Single();
                    Assert.Equal(6, almp1b.ALMN);
                    Assert.NotNull(almp1b.DTN);

                    // Another Ok on meter with alarm: alarm autoresolution
                    CreateTestMeasurement(1, dtNow.AddDays(-4), mseItems[1], MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingValidity.Ok, uow);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Single(malms);
                    var alm1d = malms.Where(item => item.KSE == mseItems[1].KSE && item.IDN == mseItems[1].IDN && item.TYP == MdmAlarmType.ActiveEnergyExport && item.VAL == MdmAlarmValue.InvalidTotalizers && item.CAT == MdmAlarmCategory.Consumption && item.FST == MdmAlarmStatus.Solved).Single();
                    Assert.Equal(alm1a.ID, alm1d.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    almos = qb.Search<M_ALMO>();
                    Assert.Single(almos);
                    var almo1d = almos.Where(item => item.ID == alm1d.ID).Single();
                    finfo = almo1d.FINFO.DeserializeJson<InternalInvalidTotalizerAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo.InvalidReadingsCount);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0032 - #10: Invalid Totalizer test: creation, update, autoresolution")]
        public async Task DaysWithoutConsumptionTestAsync()
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            using (var uowReadings = DependencyResolverV1.GetReadingsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var alarmService = BuildAlarmService(uow);

                    CleanUpDbTables(uow, "SINFO", "SINFOH", "UTE", "MSE", "MMU", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "M_EREA", "M_IREAP", "M_IREA", "M_IREAA", "M_IREAAH");
                    var qb = uow.CreateQueryBuilder();

                    var nDevices = 1;
                    StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uow);

                    var mseItems = MSEDB.Search(null, null, null, 0, uow);

                    var idn = mseItems[0].IDN;
                    SINFOKEY sinfoKey = new SINFOKEY() { IDN = idn };

                    var sinfo = SampleDto.CreateSampleCompany(idn, uow);

                    // set roles
                    qb.Append("update ute set kpp = '11'");
                    int affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    qb.Append("insert into ppr (idn, kpp, fcat) values (@idn, @kpp, @fcat)");
                    qb.AddParam("idn", SampleORM.SampleIDN);
                    qb.AddParam("kpp", "11");
                    qb.AddParam("fcat", "E");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    // set size classes
                    qb.Append("update mse set ktm = 'S0' where kse=@kse");
                    qb.AddParam("kse", mseItems[0].KSE);
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    // GEMIS
                    qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm, kte) values (@idn, @ktm, @ks, @dtm, @ttm, @kte)");
                    qb.AddParam("idn", SampleORM.SampleIDN);
                    qb.AddParam("ktm", "S0");
                    qb.AddParam("ks", "E");
                    qb.AddParam("dtm", "test DTM");
                    qb.AddParam("ttm", "H");
                    qb.AddParam("kte", "00");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    qb.Append("insert into kmte (kte, codmte, ks, fase) values (@kte, @codmte, @ks, @fase)");
                    qb.AddParam("kte", "00");
                    qb.AddParam("codmte", "GEMIS");
                    qb.AddParam("ks", "E");
                    qb.AddParam("fase", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    var daysTreshold = 5u;
                    MeasurementAlarmElectricSettingsV1 alarmSettingsToSave = new()
                    {
                        Consumption = new ConsumptionAlarmElectricSettingsV1()
                        {
                            DaysWithoutConsumption = new DaysWithoutConsumptionAlarmElectricSettingsV1()
                            {
                                GmeDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = MdmAlarmSeverity.High,
                                    DaysThreshold = 99
                                },
                                MonoPhaseDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = MdmAlarmSeverity.Medium,
                                    DaysThreshold = daysTreshold
                                },
                                ThreePhaseDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = MdmAlarmSeverity.Low,
                                    DaysThreshold = 98
                                },
                                SemiDirectDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = MdmAlarmSeverity.High,
                                    DaysThreshold = 97
                                }
                            }
                        }
                    };
                    uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfoKey.GetId(uow.Encryptor), alarmSettingsToSave);
                    var readingsAlarmSettings = uow.GetMeasurementAlarmSettings(false);

                    var dtNow = DateTime.Now;

                    // PPQ, constant VTOT
                    for (int idx = 0; idx < 10; idx++)
                        CreateTestMeasurement(1, dtNow.AddDays(-30 - idx), mseItems[0], MdmReadingMeasureType.PeakPower_Active_Exc, MdmReadingValidity.Ok, uow, 100);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    var malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // APT, increasing VTOT
                    for (int idx = 0; idx < 10; idx++)
                        CreateTestMeasurement(1, dtNow.AddDays(-20 - idx), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Ok, uow, 100 + (10 - idx));

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // APT, same VTOT under threshold
                    for (int idx = 0; idx < 3; idx++)
                        CreateTestMeasurement(1, dtNow.AddDays(-17 - idx), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Ok, uow, 110);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // APT, same VTOT above threshold if summed to the history
                    for (int idx = 0; idx < 3; idx++)
                        CreateTestMeasurement(1, dtNow.AddDays(-14 - idx), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Ok, uow, 110);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.ALMN == daysTreshold);

                    qb.AppendSelectQuery<M_ALM>();
                    var malm = qb.Search<M_ALM>().Single();

                    qb.AppendSelectQuery<M_ALMO>();
                    var malmo = qb.Search<M_ALMO>().Single();
                    Assert.True(malmo.ID == malm.ID && malmo.DTD > malmo.DTO);
                    var startFinfo = malmo.FINFO.DeserializeJson<InternalDaysWithoutConsumptionAlarmFurtherInfoV1>(uow.Context);

                    // PPQ
                    CreateTestMeasurement(1, dtNow.AddDays(-13), mseItems[0], MdmReadingMeasureType.PeakPower_Active_Exc, MdmReadingValidity.Ok, uow, 111);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALM>();
                    malm = qb.Search<M_ALM>().Single();
                    Assert.Equal(MdmAlarmStatus.ToBeSolved, malm.FST);

                    // APT, same VTOT as previous APT
                    CreateTestMeasurement(1, dtNow.AddDays(-12), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Ok, uow, 110);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMO>();
                    malmo = qb.Search<M_ALMO>().Single();
                    Assert.True(malmo.ID == malm.ID && malmo.DTD > malmo.DTO);
                    var updatedFinfo = malmo.FINFO.DeserializeJson<InternalDaysWithoutConsumptionAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal((int)daysTreshold + 2, updatedFinfo.ZeroConsumptionReadingsDaysCount);

                    // APT, increasing VTOT
                    CreateTestMeasurement(1, dtNow.AddDays(-11), mseItems[0], MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingValidity.Ok, uow, 111);

                    await RunReadingsWFAndAlarmProcessing(uow, uowReadings, readingsAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALM>();
                    malm = qb.Search<M_ALM>().Single();
                    Assert.Equal(MdmAlarmStatus.Solved, malm.FST);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0032 - #11: Anomalous samples test: creation, update, autoresolution")]
        public async Task AnomalousSamplesTestAsync()
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            using (var uowLoadProfile = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var alarmService = BuildAlarmService(uow);

                    CleanUpDbTables(uow, "SINFO", "SINFOH", "UTE", "MSE", "MMU", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "M_ELPQ", "M_ILPQP", "M_ILPQ", "M_ILPQA", "M_ILPQAH");
                    var qb = uow.CreateQueryBuilder();

                    var idn1 = "0001";
                    MSE mse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    mse1.IDN = idn1;
                    mse1.KSE = null;
                    mse1.TYP = null;
                    mse1.PRT = "0C";
                    mse1.CODMSE = mse1.IDTLT = TrnRandom.Next().ToString("00000000000000000000").Substring(0, 20);
                    mse1 = MSEDB.Create(mse1, uow);

                    var idn2 = "0002";
                    MSE mse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    mse2.IDN = idn2;
                    mse2.KSE = null;
                    mse2.TYP = null;
                    mse2.PRT = "0C";
                    mse2.CODMSE = mse2.IDTLT = TrnRandom.Next().ToString("00000000000000000000").Substring(0, 20);
                    mse2 = MSEDB.Create(mse2, uow);

                    SINFOKEY sinfoKey1 = new SINFOKEY() { IDN = idn1 };
                    SINFOKEY sinfoKey2 = new SINFOKEY() { IDN = idn2 };

                    var sinfo1 = SampleDto.CreateSampleCompany(idn1, uow);
                    var sinfo2 = SampleDto.CreateSampleCompany(idn2, uow);

                    var threshold = 5u;
                    var severity = MdmAlarmSeverity.Medium;
                    MeasurementAlarmElectricSettingsV1 alarmSettingsToSave1 = new()
                    {
                        Consumption = new ConsumptionAlarmElectricSettingsV1()
                        {
                            AnomalousTrace = new AnomalousConsumptionAlarmElectricSettingsV1()
                            {
                                ActiveEnergyImport = new AnomalousSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = severity,
                                    IsEnabled = true
                                },
                                ActiveEnergyExport = new AnomalousSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = MdmAlarmSeverity.High,
                                    IsEnabled = false
                                },
                            }
                        }
                    };
                    MeasurementAlarmElectricSettingsV1 alarmSettingsToSave2 = new()
                    {
                        Consumption = new ConsumptionAlarmElectricSettingsV1()
                        {
                            AnomalousTrace = new AnomalousConsumptionAlarmElectricSettingsV1()
                            {
                                ActiveEnergyImport = new AnomalousSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = MdmAlarmSeverity.Medium,
                                    IsEnabled = false
                                },
                                ActiveEnergyExport = new AnomalousSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = MdmAlarmSeverity.High,
                                    IsEnabled = false
                                },
                            }
                        }
                    };
                    uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfoKey1.GetId(uow.Encryptor), alarmSettingsToSave1);
                    uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfoKey2.GetId(uow.Encryptor), alarmSettingsToSave2);
                    var measurementAlarmSettings = uow.GetMeasurementAlarmSettings(false);

                    var dtNow = DateTime.Now;

                    // 1. LP without interruption
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, false, uow);
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, true, false, false, uow);
                    CreateTestLoadProfileForThreshold5(2, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, false, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    var malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // 2. LP with interruptions under threshold
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, true, uow);
                    CreateTestLoadProfileForThreshold5(2, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, true, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // 3. LP with interruptions above threshold on disabled LP type
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, false, true, true, uow);
                    CreateTestLoadProfileForThreshold5(2, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, false, true, true, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // 4. LP with interruptions above threshold on enabled LP type
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, true, true, uow);
                    CreateTestLoadProfileForThreshold5(1, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, true, true, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.AnomalousSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    var malm = qb.Search<M_ALM>().Single();
                    Assert.True(malm.VAL == MdmAlarmValue.AnomalousSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.ToBeSolved);

                    qb.AppendSelectQuery<M_ALMS>();
                    var alms = qb.Search<M_ALMS>().Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    var almos = qb.Search<M_ALMO>().Where(almo => almo.ID == malm.ID && !almo.FINFO.IsNullOrEmpty()).ToList();
                    Assert.Equal(2, almos.Count());
                    var almo1 = almos[0];
                    var finfo1 = almo1.FINFO.DeserializeJson<InternalAnomalousTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo1.AnomalousTraceCount);
                    var almo2 = almos[1];
                    var finfo2 = almo2.FINFO.DeserializeJson<InternalAnomalousTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo2.AnomalousTraceCount);
                    Assert.True(almo1.DTO != almo2.DTO);

                    // 5. resolving LP and LP with interruptions
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-15), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, false, uow);
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-14), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, false, false, uow);
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-13), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, true, true, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.AnomalousSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    malm = malms.Where(item => item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    var solvedMalm = malms.Where(item => item.FST == MdmAlarmStatus.Solved).Single();
                    Assert.True(malm.VAL == MdmAlarmValue.AnomalousSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.ToBeSolved);

                    qb.AppendSelectQuery<M_ALMS>();
                    alms = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    almos = qb.Search<M_ALMO>();
                    var almo = almos.Where(almo => almo.ID == malm.ID && !almo.FINFO.IsNullOrEmpty()).Single();
                    var finfo = almo.FINFO.DeserializeJson<InternalAnomalousTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo.AnomalousTraceCount);
                    almos.TrueForAll(item => item.ID == malm.ID || almo.DTO > item.DTO);

                    // 6. update of existing alarm
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-10), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, true, true, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.AnomalousSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    malm = malms.Where(item => item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    solvedMalm = malms.Where(item => item.FST == MdmAlarmStatus.Solved).Single();
                    Assert.True(malm.VAL == MdmAlarmValue.AnomalousSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.ToBeSolved);

                    qb.AppendSelectQuery<M_ALMS>();
                    alms = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    almos = qb.Search<M_ALMO>().Where(item => item.ID == malm.ID).ToList();
                    Assert.Equal(2, almos.Count);
                    almo1 = almos[0];
                    finfo1 = almo1.FINFO.DeserializeJson<InternalAnomalousTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo1.AnomalousTraceCount);
                    almo2 = almos[1];
                    finfo2 = almo2.FINFO.DeserializeJson<InternalAnomalousTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo2.AnomalousTraceCount);

                    // 7. LP without interruptions and OK samples below thresholds
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-8), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, false, false, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.AnomalousSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    malm = malms.Where(item => item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    solvedMalm = malms.Where(item => item.FST == MdmAlarmStatus.Solved).Single();
                    Assert.True(malm.VAL == MdmAlarmValue.AnomalousSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.ToBeSolved);

                    qb.AppendSelectQuery<M_ALMS>();
                    alms = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    almos = qb.Search<M_ALMO>().Where(item => item.ID == malm.ID).ToList();
                    Assert.Equal(2, almos.Count);

                    // 8. Auto-resoulution
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-8), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, true, uow);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    var solvedMalms = malms.Where(item => item.FST == MdmAlarmStatus.Solved).ToList();
                    Assert.Equal(2, solvedMalms.Count());
                    malm = solvedMalms[0];
                    Assert.True(malm.VAL == MdmAlarmValue.AnomalousSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.Solved);
                    malm = solvedMalms[1];
                    Assert.True(malm.VAL == MdmAlarmValue.AnomalousSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.Solved);

                    qb.AppendSelectQuery<M_ALMS>();
                    var almss = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).ToList();
                    Assert.Equal(2, almss.Count());
                    Assert.Single(almss.Where(item => item.FST == MdmAlarmStatus.ToBeSolved && item.ID == malm.ID));
                    Assert.Single(almss.Where(item => item.FST == MdmAlarmStatus.Solved && item.ID == malm.ID));

                    // force the cleanup
                    qb.Append("update M_ILPQAH set DTP = @OLDDTP where DTQ < @DTQ");
                    qb.AddParam("OLDDTP", dtNow.AddDays(-360).ToString("yyyyMMddhhmmss"));
                    qb.AddParam("DTQ", dtNow.AddDays(-10).ToString("yyyyMMddhhmmss"));
                    var affectedRows = qb.Execute();
                    Assert.True(affectedRows > 0);

                    qb.Append("select COUNT(1) from M_ILPQAH");
                    int nRowsBefore = qb.ExecuteScalar<int>();
                    Assert.True(nRowsBefore > 0);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.Append("select COUNT(1) from M_ILPQAH");
                    var nRowsAfter = qb.ExecuteScalar<int>();
                    Assert.True(nRowsAfter < nRowsBefore);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0032 - #12: Invalid samples test: creation, update, autoresolution")]
        public async Task InvalidSamplesTestAsync()
        {
            var context = TestContext;

            using (var uow = DependencyResolverV1.GetAlarmV1UnitOfWork(context))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
            using (var uowLoadProfile = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var alarmService = BuildAlarmService(uow);

                    CleanUpDbTables(uow, "SINFO", "SINFOH", "UTE", "MSE", "MMU", "M_ALM", "M_ALMS", "M_ALMO", "M_ALMP", "M_ELPQ", "M_ILPQP", "M_ILPQ", "M_ILPQA", "M_ILPQAH");
                    var qb = uow.CreateQueryBuilder();

                    var idn1 = "0001";
                    MSE mse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    mse1.IDN = idn1;
                    mse1.KSE = null;
                    mse1.TYP = null;
                    mse1.PRT = "0C";
                    mse1.CODMSE = mse1.IDTLT = TrnRandom.Next().ToString("00000000000000000000").Substring(0, 20);
                    mse1 = MSEDB.Create(mse1, uow);

                    var idn2 = "0002";
                    MSE mse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                    mse2.IDN = idn2;
                    mse2.KSE = null;
                    mse2.TYP = null;
                    mse2.PRT = "0C";
                    mse2.CODMSE = mse2.IDTLT = TrnRandom.Next().ToString("00000000000000000000").Substring(0, 20);
                    mse2 = MSEDB.Create(mse2, uow);

                    SINFOKEY sinfoKey1 = new SINFOKEY() { IDN = idn1 };
                    SINFOKEY sinfoKey2 = new SINFOKEY() { IDN = idn2 };

                    var sinfo1 = SampleDto.CreateSampleCompany(idn1, uow);
                    var sinfo2 = SampleDto.CreateSampleCompany(idn2, uow);

                    var threshold = 5u;
                    var severity = MdmAlarmSeverity.High;
                    MeasurementAlarmElectricSettingsV1 alarmSettingsToSave1 = new()
                    {
                        Consumption = new ConsumptionAlarmElectricSettingsV1()
                        {
                            InvalidTrace = new InvalidConsumptionAlarmElectricSettingsV1()
                            {
                                ActiveEnergyImport = new InvalidSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = severity,
                                    IsEnabled = true
                                },
                                ActiveEnergyExport = new InvalidSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = MdmAlarmSeverity.High,
                                    IsEnabled = false
                                },
                            }
                        }
                    };
                    MeasurementAlarmElectricSettingsV1 alarmSettingsToSave2 = new()
                    {
                        Consumption = new ConsumptionAlarmElectricSettingsV1()
                        {
                            InvalidTrace = new InvalidConsumptionAlarmElectricSettingsV1()
                            {
                                ActiveEnergyImport = new InvalidSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = MdmAlarmSeverity.Medium,
                                    IsEnabled = false
                                },
                                ActiveEnergyExport = new InvalidSampleAlarmSettingsV1()
                                {
                                    CounterThreshold = threshold,
                                    ValidSamplesCounterThresholdForAutoResolution = threshold,
                                    Severity = MdmAlarmSeverity.High,
                                    IsEnabled = false
                                },
                            }
                        }
                    };
                    uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfoKey1.GetId(uow.Encryptor), alarmSettingsToSave1);
                    uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfoKey2.GetId(uow.Encryptor), alarmSettingsToSave2);
                    var measurementAlarmSettings = uow.GetMeasurementAlarmSettings(false);

                    var dtNow = DateTime.Now;

                    // 1. LP without invalid samples
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, false, uow, false);
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, true, false, false, uow, false);
                    CreateTestLoadProfileForThreshold5(2, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, false, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    var malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // 2. LP with invalid samples under threshold
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, true, uow, false);
                    CreateTestLoadProfileForThreshold5(2, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, true, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // 3. LP with invalid samples above threshold on disabled LP type
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, false, true, true, uow, false);
                    CreateTestLoadProfileForThreshold5(2, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, false, true, true, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    Assert.Empty(malms);

                    // 4. LP with invalid samples above threshold on enabled LP type
                    CreateTestLoadProfileForThreshold5(2, mse1.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, true, true, uow, false);
                    CreateTestLoadProfileForThreshold5(1, mse2.CODMSE, dtNow.AddDays(-20), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, true, true, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    var malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.InvalidSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    var malm = qb.Search<M_ALM>().Single();
                    Assert.True(malm.VAL == MdmAlarmValue.InvalidSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.ToBeSolved);

                    qb.AppendSelectQuery<M_ALMS>();
                    var alms = qb.Search<M_ALMS>().Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    var almos = qb.Search<M_ALMO>().Where(almo => almo.ID == malm.ID && !almo.FINFO.IsNullOrEmpty()).ToList();
                    Assert.Single(almos);
                    var almo1 = almos[0];
                    var finfo1 = almo1.FINFO.DeserializeJson<InternalInvalidTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo1.InvalidTraceCount);

                    // 5. resolving LP and LP with invalid samples
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-15), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, false, uow, false);
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-14), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, false, false, uow, false);
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-13), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, true, true, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.InvalidSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    malm = malms.Where(item => item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    var solvedMalms = malms.Where(item => item.FST == MdmAlarmStatus.Solved).ToList();
                    Assert.Empty(solvedMalms);
                    Assert.True(malm.VAL == MdmAlarmValue.InvalidSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.ToBeSolved);

                    qb.AppendSelectQuery<M_ALMS>();
                    alms = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    almos = qb.Search<M_ALMO>();
                    var almoBeforeUpdate = almos.Where(almo => almo.ID == malm.ID && !almo.FINFO.IsNullOrEmpty()).Single();
                    var finfo = almoBeforeUpdate.FINFO.DeserializeJson<InternalInvalidTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo.InvalidTraceCount);

                    // 6. update of existing alarm
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-10), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, true, true, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.InvalidSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    malm = malms.Where(item => item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    solvedMalms = malms.Where(item => item.FST == MdmAlarmStatus.Solved).ToList();
                    Assert.Empty(solvedMalms);

                    qb.AppendSelectQuery<M_ALMS>();
                    alms = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    almos = qb.Search<M_ALMO>().Where(item => item.ID == malm.ID).ToList();
                    Assert.Single(almos);
                    var almoAfterUpdate = almos[0];
                    Assert.True(almoBeforeUpdate.DTO < almoAfterUpdate.DTO);
                    finfo1 = almoAfterUpdate.FINFO.DeserializeJson<InternalInvalidTraceAlarmFurtherInfoV1>(uow.Context);
                    Assert.Equal(6, finfo1.InvalidTraceCount);

                    // 7. LP without invalid samples and OK samples below thresholds
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-8), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, false, false, false, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmp = qb.Search<M_ALMP>().Single();
                    Assert.True(malmp.VAL == MdmAlarmValue.InvalidSamples && malmp.TYP == MdmAlarmType.ActiveEnergyImport && malmp.CAT == MdmAlarmCategory.Consumption && malmp.SEV == severity && malmp.IDN == mse1.IDN && malmp.KSE == mse1.KSE);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    malm = malms.Where(item => item.FST == MdmAlarmStatus.ToBeSolved).Single();
                    solvedMalms = malms.Where(item => item.FST == MdmAlarmStatus.Solved).ToList();
                    Assert.Empty(solvedMalms);
                    Assert.True(malm.VAL == MdmAlarmValue.InvalidSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.ToBeSolved);

                    qb.AppendSelectQuery<M_ALMS>();
                    alms = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).Single();
                    Assert.True(alms.FST == MdmAlarmStatus.ToBeSolved && alms.ID == malm.ID);

                    qb.AppendSelectQuery<M_ALMO>();
                    almos = qb.Search<M_ALMO>().Where(item => item.ID == malm.ID).ToList();
                    Assert.Single(almos);

                    // 8. Auto-resoulution
                    CreateTestLoadProfileForThreshold5(1, mse1.CODMSE, dtNow.AddDays(-8), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, true, false, true, uow, false);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.AppendSelectQuery<M_ALMP>();
                    malmps = qb.Search<M_ALMP>();
                    Assert.Empty(malmps);

                    qb.AppendSelectQuery<M_ALM>();
                    malms = qb.Search<M_ALM>();
                    solvedMalms = malms.Where(item => item.FST == MdmAlarmStatus.Solved).ToList();
                    Assert.Single(solvedMalms);
                    malm = solvedMalms[0];
                    Assert.True(malm.VAL == MdmAlarmValue.InvalidSamples && malm.TYP == MdmAlarmType.ActiveEnergyImport && malm.CAT == MdmAlarmCategory.Consumption && malm.SEV == severity && malm.IDN == mse1.IDN && malm.KSE == mse1.KSE && malm.DTS != null && malm.FST == MdmAlarmStatus.Solved);

                    qb.AppendSelectQuery<M_ALMS>();
                    var almss = qb.Search<M_ALMS>().Where(item => item.ID == malm.ID).ToList();
                    Assert.Equal(2, almss.Count());
                    Assert.Single(almss.Where(item => item.FST == MdmAlarmStatus.ToBeSolved && item.ID == malm.ID));
                    Assert.Single(almss.Where(item => item.FST == MdmAlarmStatus.Solved && item.ID == malm.ID));

                    // force the cleanup
                    qb.Append("update M_ILPQAH set DTP = @OLDDTP where DTQ < @DTQ");
                    qb.AddParam("OLDDTP", dtNow.AddDays(-360).ToString("yyyyMMddhhmmss"));
                    qb.AddParam("DTQ", dtNow.AddDays(-10).ToString("yyyyMMddhhmmss"));
                    var affectedRows = qb.Execute();
                    Assert.True(affectedRows > 0);

                    qb.Append("select COUNT(1) from M_ILPQAH");
                    int nRowsBefore = qb.ExecuteScalar<int>();
                    Assert.True(nRowsBefore > 0);

                    await RunLoadProfilesWFAndAlarmProcessing(uow, uowLoadProfile, measurementAlarmSettings).ConfigureAwait(false);

                    qb.Append("select COUNT(1) from M_ILPQAH");
                    var nRowsAfter = qb.ExecuteScalar<int>();
                    Assert.True(nRowsAfter < nRowsBefore);

                    inTransaction.Cancel = true;
                });
            }
        }

        private async Task RunLoadProfilesWFAndAlarmProcessing(AlarmV1UnitOfWork uow, QuarterHourLoadProfileV1UnitOfWork uowLoadProfile, MeasurementAlarmSettingsHelperV1 loadProfilesAlarmSettings)
        {
            // Load profiles workflow
            var maxItemsPerIteration = 100;
            var maxIterations = 10;
            await uowLoadProfile.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            await uowLoadProfile.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformPrevalidationBaseAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            await uowLoadProfile.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            await uowLoadProfile.QuarterHourLoadProfileV1Service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(maxItemsPerIteration, maxIterations, 1, 1, CancellationToken.None).ConfigureAwait(false);

            await uowLoadProfile.QuarterHourLoadProfileV1Service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, loadProfilesAlarmSettings, CancellationToken.None).ConfigureAwait(false);

            await uowLoadProfile.QuarterHourLoadProfileV1Service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            // alarm processing
            await uow.AlarmV1Service.LoadProfileAlarmsProcessAsync(maxItemsPerIteration, maxIterations, loadProfilesAlarmSettings, CancellationToken.None).ConfigureAwait(false);
            await uow.AlarmV1Service.LoadProfileAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, 2, CancellationToken.None);
        }

        private void CreateTestLoadProfileForThreshold5(int nLoadProfiles, string codmse, DateTime date, MdmQuarterHourLoadProfileMeasureType type, bool okOverThreshold, bool forAlarmOverThreshold, bool anyForAlarm, AlarmV1UnitOfWork uow, bool interruptions = true)
        {
            var qb = uow.CreateQueryBuilder();

            var melpqs = new List<M_ELPQ>();
            for (int idx = 0; idx < nLoadProfiles; idx++)
            {
                var melpq = new M_ELPQ()
                {
                    CODMSE = codmse,
                    IDTLT = codmse,
                    DTQ = date.AddDays(-nLoadProfiles + idx),
                    TYPQ = type,
                    DTE = date,
                    RSRC = MdmExternalDataSource.Hes,
                };
                if (okOverThreshold)
                {
                    melpq.C0015 = MdmLoadProfileValidityRawData.Ok;
                    melpq.C0030 = MdmLoadProfileValidityRawData.Ok;
                    melpq.C0915 = MdmLoadProfileValidityRawData.Ok;
                    melpq.C0930 = MdmLoadProfileValidityRawData.Ok;
                    melpq.C1015 = MdmLoadProfileValidityRawData.Ok;
                    melpq.C1030 = MdmLoadProfileValidityRawData.Ok;
                }
                if (forAlarmOverThreshold)
                {
                    if (interruptions)
                    {
                        melpq.C1415 = MdmLoadProfileValidityRawData.OutageOfLessThan1Minute;
                        melpq.C1430 = MdmLoadProfileValidityRawData.OutageOfLessThan1Minute;
                        melpq.C1615 = MdmLoadProfileValidityRawData.OutageOfLessThan1Minute;
                        melpq.C1630 = MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                        melpq.C2215 = MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                        melpq.C2230 = MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                    }
                    else
                    {
                        melpq.C1415 = MdmLoadProfileValidityRawData.Invalid;
                        melpq.C1430 = MdmLoadProfileValidityRawData.Invalid;
                        melpq.C1615 = MdmLoadProfileValidityRawData.Invalid;
                        melpq.C1630 = MdmLoadProfileValidityRawData.OutOfRange;
                        melpq.C2215 = MdmLoadProfileValidityRawData.OutOfRange;
                        melpq.C2230 = MdmLoadProfileValidityRawData.OutOfRange;
                    }
                }
                else if (anyForAlarm)
                {
                    if (interruptions)
                    {
                        melpq.C1715 = MdmLoadProfileValidityRawData.OutageOfLessThan1Minute;
                    }
                    else
                    {
                        melpq.C1715 = MdmLoadProfileValidityRawData.Invalid;
                    }
                }

                melpqs.Add(melpq);
            }
            qb.BulkInsert<M_ELPQ>(melpqs, b => b.TargetTable("M_ELPQ"));
        }

        private void CreateTestMeasurement(int readingsNumber, DateTime refDate, MSE mse, MdmReadingMeasureType measureType, MdmReadingValidity validity, AlarmV1UnitOfWork uow, double? vtot = null)
        {
            var qb = uow.CreateQueryBuilder();

            var mereas = new List<M_EREA>();
            for (int idx = 0; idx < readingsNumber; idx++)
            {
                var merea = new M_EREA()
                {
                    CODMSE = mse.CODMSE,
                    IDTLT = mse.IDTLT,
                    DTCL = refDate.AddDays(-idx),
                    TYPL = measureType,
                    TLE = MdmReadingType.Daily,
                    TSRC = MdmReadingOrigin.Spontaneous,
                    DTE = refDate.AddDays(-idx),
                    FVAL = validity,
                    RSRC = MdmExternalDataSource.Hes,
                    VTOT = vtot.HasValue ? vtot.Value : 10,
                    VR1 = 1,
                    VR2 = 2,
                    VR3 = 3,
                    VR4 = 4,
                    VR5 = 5,
                    VR6 = 6,
                    REQID = new Guid(),
                    ORDC = idx
                };
                mereas.Add(merea);
            }
            qb.BulkInsert<M_EREA>(mereas, b => b.TargetTable("M_EREA"));
        }

        private static M_EDED BuildClockMisalignment(MSE mse, DateTime date, int misalignment)
        {
            var meded = new M_EDED()
            {
                CODE = MdmDeviceDataCode.ClockMisalignment,
                CODMSE = mse.CODMSE,
                IDTLT = mse.IDTLT,
                DTA = date.AddMinutes(-10),
                DTE = date.AddMinutes(-9),
                TSTORE = MdmDeviceDataStorageKind.Changes,
                DTC = date.AddMinutes(-9),
                RSRC = MdmExternalDataSource.Hes,
                TSRC = MdmDataSourceKind.Read,
                CAT = MdmDeviceDataCategory.DeviceDiagnostics,
                VAL = $"{misalignment}",
                UOM = "SEC"
            };
            return meded;
        }

        private static async Task RunDeviceDataWFAndAlarmProcessing(AlarmV1UnitOfWork uow, DeviceDataV1UnitOfWork uowDeviceData, DeviceAlarmSettingsHelperV1 deviceAlarmSettings)
        {
            // Device data workflow
            await uowDeviceData.DeviceDataV1Service.ImportNewItemsAsync(100, 10, CancellationToken.None).ConfigureAwait(false);
            await uowDeviceData.DeviceDataV1Service.ImportForReportingAsync(100, 10, CancellationToken.None).ConfigureAwait(false);
            await uowDeviceData.DeviceDataV1Service.PrepareExportAsync(100, 10, CancellationToken.None).ConfigureAwait(false);
            await uowDeviceData.ProcessForAlarmGenerationAsync(100, 10, CancellationToken.None).ConfigureAwait(false);
            await uowDeviceData.DeviceDataV1Service.CleanProcessedDataAsync(100, 10, 100, 100, CancellationToken.None).ConfigureAwait(false);

            // alarm processing
            await uow.AlarmV1Service.DeviceDataAlarmsProcessAsync(100, 10, deviceAlarmSettings, CancellationToken.None).ConfigureAwait(false);
            await uow.AlarmV1Service.DeviceDataAlarmsCleanupAsync(100, 10, 2, CancellationToken.None);
        }

        private static async Task RunReadingsWFAndAlarmProcessing(AlarmV1UnitOfWork uow, ReadingV1UnitOfWork uowReadings, MeasurementAlarmSettingsHelperV1 readingsAlarmSettings)
        {
            // Readings workflow
            var maxItemsPerIteration = 100;
            var maxIterations = 10;
            await uowReadings.ReadingV1Service.ImportNewItemsAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);
            await uowReadings.ReadingV1Service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            await uowReadings.ReadingV1Service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            await uowReadings.ReadingV1Service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            await uowReadings.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            await uowReadings.ReadingV1Service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(maxItemsPerIteration, maxIterations, CancellationToken.None).ConfigureAwait(false);

            // alarm processing
            await uow.AlarmV1Service.ReadingAlarmsProcessAsync(maxItemsPerIteration, maxIterations, readingsAlarmSettings, CancellationToken.None).ConfigureAwait(false);
            await uow.AlarmV1Service.ReadingAlarmsCleanupAsync(maxItemsPerIteration, maxIterations, 2, CancellationToken.None);
        }

        private M_ICOMDA CreateCommunication(MSE mse, DateTime dts, MdmDeviceCommunicationResult commResult)
        {
            var icomda = new M_ICOMDA();
            icomda.DTS = dts;
            icomda.DC = icomda.DTS.ToString("yyyyMMdd");
            icomda.TC = icomda.DTS.ToString("HHmmss");
            icomda.SRC = mse.CODMSE;
            icomda.IDN = mse.IDN;
            icomda.DTE = icomda.DTS;
            icomda.KSE = mse.KSE;
            icomda.FSTC = commResult;
            icomda.MOD = MdmDeviceCommunicationMode.Primary;
            icomda.UCD = dts;

            return icomda;
        }

        private static void SaveConsecutiveKOsAlarmSettings(uint? daysThreshold, MdmAlarmSeverity severity, string companyId, AlarmSettingsV1Service settingService)
        {
            var settingsDto = new DeviceAlarmElectricSettingsV1()
            {
                Communications = new CommunicationsAlarmElectricSettingsV1()
                {
                    FailedDeviceCommunications = new FailedDeviceCommunicationsAlarmSettingsV1()
                    {
                        IsEnabled = true,
                        Severity = severity,
                        CounterThreshold = daysThreshold
                    }
                }
            };
            settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);
        }

        private static void SaveCommunicationStabilityAlarmSettings(uint tolerance, bool alarmEnabled, uint? daysThreshold, MdmAlarmSeverity severity, string companyId, AlarmSettingsV1Service settingService)
        {
            var settingsDto = new DeviceAlarmElectricSettingsV1()
            {
                Communications = new CommunicationsAlarmElectricSettingsV1()
                {
                    DaysOfToleranceAfterInstallation = tolerance,
                    DeviceCommunicationsStability = new DeviceCommunicationsStabilityAlarmSettingsV1()
                    {
                        IsEnabled = alarmEnabled,
                        Severity = severity,
                        DaysThreshold = daysThreshold
                    }
                }
            };
            settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);
        }

        private static void SaveMissingCommunicationsAlarmSettings(uint tolerance, bool alarmEnabled, uint? daysThreshold, MdmAlarmSeverity severity, string companyId, AlarmSettingsV1Service settingService)
        {
            var settingsDto = new DeviceAlarmElectricSettingsV1()
            {
                Communications = new CommunicationsAlarmElectricSettingsV1()
                {
                    DaysOfToleranceAfterInstallation = tolerance,
                    MissingDeviceCommunications = new MissingDeviceCommunicationsAlarmSettingsV1()
                    {
                        IsEnabled = alarmEnabled,
                        Severity = severity,
                        CounterThreshold = daysThreshold
                    }
                }
            };
            settingService.UpdateDeviceAlarmElectricSettings(companyId, settingsDto);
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

        private IAlarmV1Service BuildAlarmService(MdmV1UnitOfWork uow)
        {
            var repoAlarm = new AlarmV1DbRepository() { UnitOfWork = uow };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
            IAlarmV1Service alarmService = new AlarmV1Service(repoAlarm, repoTrigger) { UnitOfWork = uow };

            return alarmService;
        }
    }
}
