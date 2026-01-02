using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeterCommissioning;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SupplyPointMeterCommissioningServiceTest : MdmNonParallelTester
    {
        private const int MAX_ITEMS = 99999;
        private const string TerranovaReadingsEipModeParamForTest = "TWS";
        private const string TerranovaReadingsApiUrlParamForTest = "http://10.0.0.89:8124";

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task SupplyPointMeterCommissioningServiceForCommissioning_ApplyCommissioningAlghorithmAndNotifyToErpSingleDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = new SupplyPointMeterNotificationsV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "XMDL");

                    var repoErpNotifications = new ErpNotificationV1DbRepository();
                    var repoSupplyPointMeterCommissioningMdmm = new SupplyPointMeterCommissioningV1MdmMRepository();
                    var repoCompanySettings = new CompanySettingV1DbRepository();
                    var repoSupplyPointMeter2GEnablingMdmW = new SupplyPointMeter2GEnablingV1MdmWRepository();

                    var svcCommissioning = new SupplyPointMeterNotificationsV1Service(repoErpNotifications, repoSupplyPointMeterCommissioningMdmm, repoCompanySettings, repoSupplyPointMeter2GEnablingMdmW) { UnitOfWork = uow };

                    CreateSampleEnvironmentForCommissioning(uow);

                    MdmServiceKind service = MdmServiceKind.Electric;

                    var meterInstallationDate = new DateTime(2023, 12, 13);
                    var readingTimestamp = new DateTime(2023, 12, 14); // meterInstallationDate + 1 day

                    Tuple<UTE, MMU> sampleMasterfile = CreateSampleMeterAndPdmForCommissioning(service, meterInstallationDate, DateTime.MaxValue, uow);

                    SampleStorage.SampleDto.CreateSampleReadingForRetiEnergiaCommissioning(sampleMasterfile.Item2.KSE, MdmReadingType.Daily, readingTimestamp, uow);

                    await svcCommissioning.ApplyCommissioningAlghorithmAndNotifyToErpAsync(3, 2, cancellationToken)
                        .ConfigureAwait(false);

                    var notifications = M_NTFEDB.Search(null, null, null, 0, uow);

                    Assert.Equal(MdmErpNotificationStatus.Processed, notifications[0].FST);
                    Assert.Contains("\"supplyPointCode\":\"00007E06004135\",\"deviceSerialNumber\":\"59030479\",\"commissioningDate\":\"2023-12-14T00:00:00+01:00\"", notifications[0].DATS);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task SupplyPointMeterCommissioningServiceForCommissioning_ApplyCommissioningAlghorithmAndNotifyToErpSingleDataAsync_NoReading(CancellationToken cancellationToken)
        {
            using (var uow = new SupplyPointMeterNotificationsV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "XMDL");

                    var repoErpNotifications = new ErpNotificationV1DbRepository();
                    var repoSupplyPointMeterCommissioningMdmm = new SupplyPointMeterCommissioningV1MdmMRepository();
                    var repoCompanySettings = new CompanySettingV1DbRepository();
                    var repoSupplyPointMeter2GEnablingMdmW = new SupplyPointMeter2GEnablingV1MdmWRepository();

                    var svcCommissioning = new SupplyPointMeterNotificationsV1Service(repoErpNotifications, repoSupplyPointMeterCommissioningMdmm, repoCompanySettings, repoSupplyPointMeter2GEnablingMdmW) { UnitOfWork = uow };

                    CreateSampleEnvironmentForCommissioning(uow);

                    MdmServiceKind service = MdmServiceKind.Electric;

                    var meterInstallationDate = new DateTime(2023, 12, 13);
                    var readingTimestamp = new DateTime(2023, 12, 14); // meterInstallationDate + 1 day

                    Tuple<UTE, MMU> sampleMasterfile = CreateSampleMeterAndPdmForCommissioning(service, meterInstallationDate, DateTime.MaxValue, uow);

                    await svcCommissioning.ApplyCommissioningAlghorithmAndNotifyToErpAsync(3, 2, cancellationToken)
                        .ConfigureAwait(false);

                    var notifications = M_NTFEDB.Search(null, null, null, 0, uow);

                    Assert.Equal(MdmErpNotificationStatus.New, notifications[0].FST);
                    Assert.True(notifications[0].DATS.IsNullOrWhiteSpace());

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(DisplayName = @"Run following methods before: 
            1) SupplyPointMeterCommissioningService_FillDBWithCompanyData
            2) StressTestHelper.FillDBWithMeterData
            3) StressTestHelper.FillDBWithMeterReadings",
            Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task SupplyPointMeterCommissioningServiceForCommissioning_ApplyCommissioningAlghorithmAndNotifyToErpWithExistingDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = new SupplyPointMeterNotificationsV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoErpNotifications = new ErpNotificationV1DbRepository();
                    var repoSupplyPointMeterCommissioningMdmm = new SupplyPointMeterCommissioningV1MdmMRepository();
                    var repoCompanySettings = new CompanySettingV1DbRepository();
                    var repoSupplyPointMeter2GEnablingMdmW = new SupplyPointMeter2GEnablingV1MdmWRepository();

                    var service = new SupplyPointMeterNotificationsV1Service(repoErpNotifications, repoSupplyPointMeterCommissioningMdmm, repoCompanySettings, repoSupplyPointMeter2GEnablingMdmW);

                    await service.ApplyCommissioningAlghorithmAndNotifyToErpAsync(1000, 3, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(Skip = "Only for test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task SupplyPointMeterCommissioningServiceForCommissioning_TestPerformanceAsync(CancellationToken cancellationToken)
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
                        await StartProcessAsync(cancellationToken).ConfigureAwait(false);
                    });
                    tasks.Add(t);
                }

                await Task.WhenAll(tasks).ConfigureAwait(false);

                performance.Stop();
                var timeImport = $"{performance.Elapsed.Hours}:{performance.Elapsed.Minutes}:{performance.Elapsed.Seconds}";

                _ = string.Empty;
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        private async Task StartProcessAsync(CancellationToken cancellationToken)
        {
            using (var uow = new SupplyPointMeterNotificationsV1UnitOfWork(TestContext))
            {
                var repoErpNotifications = new ErpNotificationV1DbRepository();
                var repoSupplyPointMeterCommissioningMdmm = new SupplyPointMeterCommissioningV1MdmMRepository();
                var repoCompanySettings = new CompanySettingV1DbRepository();
                var repoSupplyPointMeter2GEnablingMdmW = new SupplyPointMeter2GEnablingV1MdmWRepository();

                var service = new SupplyPointMeterNotificationsV1Service(repoErpNotifications, repoSupplyPointMeterCommissioningMdmm, repoCompanySettings, repoSupplyPointMeter2GEnablingMdmW);

                await service.ApplyCommissioningAlghorithmAndNotifyToErpAsync(1000, 3, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        [Fact(Skip = "Used to fill DB with Company data (SINFO, CFGNEG)")]
        public void SupplyPointMeterCommissioningService_FillDBWithCompanyData()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    // create SINFO
                    SampleStorage.SampleDto.CreateSampleCompany(SampleStorage.SampleORM.SampleIDN, uow);

                    // create XMDL 'CON1'
                    SampleStorage.SampleORM.CreateSampleModule(SampleStorage.SampleORM.BuildSampleModule(SampleStorage.SampleORM.SampleIDN, MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface, uow), uow);

                    // create CFGNEG 'CON1'
                    SampleStorage.SampleORM.CreateSampleCFGNEG(SampleStorage.SampleORM.SampleIDN, MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface, "X", uow);

                    // create MDMM API Url and EIP Mode param
                    SampleStorage.SampleORM.CreateSampleCFGNEG(SampleStorage.SampleORM.SampleIDN, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, TerranovaReadingsApiUrlParamForTest, uow);
                    SampleStorage.SampleORM.CreateSampleCFGNEG(SampleStorage.SampleORM.SampleIDN, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, TerranovaReadingsEipModeParamForTest, uow);
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        private static void CreateSampleEnvironmentForCommissioning(IMdmUnitOfWork uow)
        {
            string idn = SampleStorage.SampleORM.SampleIDN;

            // creare SINFO, XMDL, CFGNEG
            SampleStorage.SampleDto.CreateSampleCompany(idn, uow);

            SampleStorage.SampleORM.CreateSampleCFGNEG(idn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, TerranovaReadingsApiUrlParamForTest, uow);
            SampleStorage.SampleORM.CreateSampleCFGNEG(idn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, TerranovaReadingsEipModeParamForTest, uow);

            SampleStorage.SampleORM.CreateSampleModule(SampleStorage.SampleORM.BuildSampleModule(idn, MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface, uow), uow);
            SampleStorage.SampleORM.CreateSampleCFGNEG(idn, MdmSwSettingConstants.ModuleCodeForRetiEnergiaMasterfilesAndMeasurementInterface, "X", uow);
        }

        private static Tuple<UTE, MMU> CreateSampleMeterAndPdmForCommissioning(MdmServiceKind service, DateTime meterInstallationDate, DateTime? meterRemovalDate, IMdmUnitOfWork uow)
        {
            MSE mse = SampleStorage.SampleORM.BuildSampleMSE(service, uow.Context);
            mse.CODMSE = "08I4E5Q2104204952";
            mse.KSE = null;
            mse.TYP = null; //MSE.TYP := Meter
            mse.PRT = "0F"; // protocol ENEL_2G_GEMIS
            mse = MSEDB.Create(mse, uow);

            UTE ute = SampleStorage.SampleORM.BuildSampleUTE(service, uow.Context);
            ute.CODUTE = "00007E06004135";
            ute.KUT = null;
            ute = UTEDB.Create(ute, uow);

            MMU mmu = SampleStorage.SampleORM.BuildSampleMMU(uow.Context);
            mmu.IDN = ute.IDN;
            mmu.KMU = null;
            mmu.KUT = ute.KUT;
            mmu.KSE = mse.KSE;
            mmu.DMON = meterInstallationDate;
            mmu.DMOF = meterRemovalDate ?? DateTime.MaxValue;
            mmu.PRT = mse.PRT;
            mmu = MMUDB.Create(mmu, uow);

            return new Tuple<UTE, MMU>(ute, mmu);
        }
    }
}
