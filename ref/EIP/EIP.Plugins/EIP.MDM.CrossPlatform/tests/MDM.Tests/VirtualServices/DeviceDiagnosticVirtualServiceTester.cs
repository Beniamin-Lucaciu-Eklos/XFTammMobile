using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Tests.TriggerSettings;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.Tamm.Abstractions.Devices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class DeviceDiagnosticVirtualServiceTester : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GetIntTestParameterAndCancToken(int n)
        {
            var testData = new List<object[]>
            {
                new object[] { n, CancellationToken.None }
            };
            return testData.AsEnumerable();
        }

        [Theory()]
        [MemberData(nameof(GetIntTestParameterAndCancToken), parameters: 1)]
        [MemberData(nameof(GetIntTestParameterAndCancToken), parameters: 2)]
        [MemberData(nameof(GetIntTestParameterAndCancToken), parameters: 3)]
        [MemberData(nameof(GetIntTestParameterAndCancToken), parameters: 4)]
        [MemberData(nameof(GetIntTestParameterAndCancToken), parameters: 5)]
        public async Task StartTaskForDeviceDataAsync(int nTask, CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceDataV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
                        switch (nTask)
                        {
                            case 1:
                                configuration.DeviceDataImportForProcessing.Enabled = true;
                                break;
                            case 2:
                                configuration.DeviceDataImportForReporting.Enabled = true;
                                break;
                            case 3:
                                configuration.DeviceProcessedDataCleanup.Enabled = true;
                                break;
                            case 4:
                                configuration.DeviceDataAlarms.Enabled = true;
                                break;
                            case 5:
                                configuration.DeviceDataPrepareExport.Enabled = true;
                                break;
                            default:
                                break;
                        }

                        var mockAuth = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
                        mockAuth.Setup(x => x.BuildDeviceDataV1UnitOfWork()).Returns(uow);
                        var virtualService = mockAuth.Object;
                        virtualService.Start();

                        Task.WaitAll(virtualService.ShowVirtualServices);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeviceDataProcessingSequentialTestAsync(bool sequentialProcessing)
        {
            try
            {
                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceDataV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "UTE", "MSE", "MMU", "M_EDED", "M_IDEDP", "M_EDEDR", "M_IDED");

                        var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                        var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                        var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                        var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                        var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                        var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);

                        var serviceEE = MdmServiceKind.Electric;
                        string sampleCODUTE = "0123456789101111";
                        string sampleCODMSE = "59030001";
                        Tuple<MMU, UTE, MSE> sampleData = SampleORM.CreateSampleUTEMMUMSE(serviceEE, uow, codmse: sampleCODMSE, codute: sampleCODUTE);

                        var deviceDataService = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                        List<List<DeviceRawDataV1>> deviceRawDataSets = new List<List<DeviceRawDataV1>>();
                        var mmu = sampleData.Item1;
                        var deviceDataList = SampleStorage.SampleDto.BuildSampleDeviceRawDataList(mmu, 5, 1, DateTime.Now.AddMinutes(-1));
                        deviceRawDataSets.Add(deviceDataList);

                        int nDataRecord = 0;
                        foreach (var rawData in deviceDataList)
                        {
                            deviceDataService.Create(rawData, MdmExternalSoftware.TerranovaHes, DateTime.Now, MdmDataSourceKind.Read);
                            nDataRecord++;
                        }

                        var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
                        configuration.DeviceDataImportForProcessing.Enabled = true;

                        RunDeviceDataTasks(uow, configuration, cancellationToken);

                        configuration.DeviceDataImportForProcessing.Enabled = false;
                        if (sequentialProcessing)
                        {
                            configuration.DeviceDataSequentialProcessing.Enabled = true;
                            RunDeviceDataTasks(uow, configuration, cancellationToken);
                        }
                        else
                        {
                            configuration.DeviceDataImportForReporting.Enabled = true;
                            RunDeviceDataTasks(uow, configuration, cancellationToken);

                            configuration.DeviceDataImportForReporting.Enabled = false;
                            configuration.DeviceDataPrepareExport.Enabled = true;
                            RunDeviceDataTasks(uow, configuration, cancellationToken);

                            configuration.DeviceDataPrepareExport.Enabled = false;
                            configuration.DeviceDataAlarms.Enabled = true;
                            RunDeviceDataTasks(uow, configuration, cancellationToken);
                        }

                        var qb = uow.CreateQueryBuilder();
                        qb.Append("select * from m_IDED");
                        Assert.Equal(5, qb.Search<M_IDED>().Count);

                        qb.Append("select * from m_IDEDP");
                        Assert.Empty(qb.Search<M_IDEDP>());

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        private void RunDeviceDataTasks(DeviceDataV1UnitOfWork uow, DeviceDiagnosticVirtualServiceConfiguration configuration, CancellationToken cancellationToken)
        {
            var mockAuth = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
            var deviceDataV1UnitOfWork = new DeviceDataV1UnitOfWork(uow);
            mockAuth.Setup(x => x.BuildDeviceDataV1UnitOfWork()).Returns(deviceDataV1UnitOfWork);
            var virtualService = mockAuth.Object;
            virtualService.Start();
            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task DeviceCommunicationsProcessingSequentialTestAsync(bool sequentialProcessing)
        {
            try
            {
                var cancellationToken = CancellationToken.None;
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "UTE", "MSE", "MMU", "M_ECOMD", "M_ICOMDP", "M_ICOMD");

                        DateTime commDate = DateTime.Now;
                        var mecomdList = new List<M_ECOMD>();
                        var now = DateTime.Now;

                        var dte = now.AddMinutes(-1);
                        for (int commIdx = 0; commIdx < 5; commIdx++)
                        {
                            M_ECOMD mecomd = new M_ECOMD()
                            {
                                SRC = "123456",
                                DTC = commDate,
                                DTE = dte,
                                FST = MdmDeviceCommunicationResult.Success,
                                GRA = null,
                                MOD = MdmDeviceCommunicationMode.Primary,
                                PRX = commIdx,
                                PTX = commIdx + 1,
                                BRX = commIdx + 2,
                                BTX = commIdx + 3,
                                DUR = commIdx + 4,
                                BMK = HesStrategyStepKind.Identification,
                                HESTKT = null
                            };
                            var mecomdDb = M_ECOMDDB.Create(mecomd, uow);
                            commDate = commDate.AddMinutes(-1);
                            dte = dte.AddMinutes(-1);
                        }

                        var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
                        configuration.DeviceCommunicationImportForProcessing.Enabled = true;

                        RunDeviceCommunicationsTasks(uow, configuration, cancellationToken);

                        configuration.DeviceCommunicationImportForProcessing.Enabled = false;
                        if (sequentialProcessing)
                        {
                            configuration.DeviceCommunicationSequentialProcessing.Enabled = true;
                            RunDeviceCommunicationsTasks(uow, configuration, cancellationToken);
                        }
                        else
                        {
                            configuration.DeviceCommunicationsImportForReporting.Enabled = true;
                            RunDeviceCommunicationsTasks(uow, configuration, cancellationToken);

                            configuration.DeviceCommunicationsImportForReporting.Enabled = false;
                            configuration.DeviceCommunicationsAlarms.Enabled = true;
                            RunDeviceCommunicationsTasks(uow, configuration, cancellationToken);

                            configuration.DeviceCommunicationsAlarms.Enabled = false;
                            configuration.DailyDeviceCommunicationsStatistics.Enabled = true;
                            RunDeviceCommunicationsTasks(uow, configuration, cancellationToken);
                        }

                        var qb = uow.CreateQueryBuilder();
                        qb.Append("select * from m_ICOMD");
                        Assert.Equal(5, qb.Search<M_ICOMD>().Count);

                        qb.Append("select * from M_ICOMDP");
                        Assert.Empty(qb.Search<M_ICOMDP>());

                        inTransaction.Cancel = true;

                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        private void RunDeviceCommunicationsTasks(DeviceCommunicationSessionStatisticsV1UnitOfWork uow, DeviceDiagnosticVirtualServiceConfiguration configuration, CancellationToken cancellationToken)
        {
            var communicationUnitOfWork = new DeviceCommunicationSessionStatisticsV1UnitOfWork(uow);
            var mockAuth = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(communicationUnitOfWork, configuration, cancellationToken);
            mockAuth.Setup(x => x.BuildDeviceCommunicationSessionStatisticsV1UnitOfWork()).Returns(communicationUnitOfWork);
            var virtualService = mockAuth.Object;
            virtualService.Start();
            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMasterFileCreateVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowComm = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(uow))
                using (var uowSupply = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH");

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var ute = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, $"UTETest"), uow);
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, $"MSETest");
                        mseI.IDTLT = SampleORM.SampleIDTLT;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uow);

                        var mmu = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                        mmu.IPA = "192.168.0.1";
                        mmu = MMUDB.Create(mmu, uow);

                        //SIMULATE CREATE MSEEX
                        var uowCommForCreate = new DeviceCommunicationPeriodInfoV1UnitOfWork(uowComm);
                        StartTask_PopulateHesConfigurationTrigger(uowWarehouse, uowSupply, uowSupplyPoint, cancellationToken);

                        var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
                        configuration.ElaborateTriggerDailyDeviceCommunication.Enabled = true;
                        var mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
                        mock.Setup(x => x.BuildDeviceCommunicationPeriodInfoV1UnitOfWork()).Returns(uowCommForCreate);
                        var virtualService = mock.Object;

                        virtualService.Start();
                        Task.WaitAll(virtualService.ShowVirtualServices);

                        mseI.PRT = "02";
                        mse = MSEDB.Update(mseI, uow);

                        mmu.DMOF = mmu.DMON.AddDays(20);
                        mmu = MMUDB.Update(mmu, uow);

                        //SIMULATE UPDATE MSEEX
                        var uowCommForUpdate = new DeviceCommunicationPeriodInfoV1UnitOfWork(uowComm);
                        StartTask_PopulateHesConfigurationTrigger(uowWarehouse, uowSupply, uowSupplyPoint, cancellationToken);

                        mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
                        mock.Setup(x => x.BuildDeviceCommunicationPeriodInfoV1UnitOfWork()).Returns(uowCommForUpdate);
                        virtualService = mock.Object;

                        virtualService.Start();
                        Task.WaitAll(virtualService.ShowVirtualServices);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestDailyDeviceCommunicationsStatisticsVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(context))
                using (var uowComm = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(uow))
                using (var uowSupply = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "UTE", "M_LYCOMDSTAT", "M_ICOMDP");

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var ute = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, $"UTETest"), uow);
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, $"MSETest");
                        mseI.IDTLT = SampleORM.SampleIDTLT;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uow);

                        var mmu = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                        mmu.IPA = "192.168.0.1";
                        mmu = MMUDB.Create(mmu, uow);

                        //SIMULATE CREATE MSEEX
                        StartTask_DailyDeviceCommunicationsStatistics(uow, cancellationToken);

                        var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
                        configuration.ElaborateTriggerDailyDeviceCommunication.Enabled = true;
                        var mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
                        mock.Setup(x => x.BuildDeviceCommunicationPeriodInfoV1UnitOfWork()).Returns(uowComm);
                        var virtualService = mock.Object;

                        virtualService.Start();
                        Task.WaitAll(virtualService.ShowVirtualServices);

                        mseI.PRT = "02";
                        mse = MSEDB.Update(mseI, uow);

                        mmu.DMOF = DateTime.MaxValue.AddDays(-2000);
                        mmu = MMUDB.Update(mmu, uow);

                        //SIMULATE UPDATE MSEEX
                        StartTask_DailyDeviceCommunicationsStatistics(uow, cancellationToken);

                        mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
                        mock.Setup(x => x.BuildDeviceCommunicationPeriodInfoV1UnitOfWork()).Returns(uowComm);
                        virtualService = mock.Object;

                        virtualService.Start();
                        Task.WaitAll(virtualService.ShowVirtualServices);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestExpectedDailyDeviceCommunicationsVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(context))
                using (var uowComm = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(uow))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "M_XLYCOMD", "MSE", "M_MSEEX");

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
                        var ute = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, $"UTETest"), uow);
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, $"MSETest");
                        mseI.IDTLT = SampleORM.SampleIDTLT;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uow);

                        var mmu = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                        mmu.IPA = "192.168.0.1";
                        mmu = MMUDB.Create(mmu, uow);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        await uowWarehouse.WarehouseDeviceV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                        //SIMULATE CREATE M_XLYCOMD
                        StartExpectedDailyDeviceCommunicationsVirtualService(uow, uowWarehouse, 4, cancellationToken);


                        //SIMULATE CREATE M_XLYCOMD
                        StartExpectedDailyDeviceCommunicationsVirtualService(uow, uowWarehouse, 10, cancellationToken);
                        var qb = uow.CreateQueryBuilder();

                        qb.Append($"SELECT * from M_XLYCOMD where IDN = '{mseI.IDN}' and KSE = '{mseI.KSE}' ");
                        int count = qb.Search<M_XLYCOMD>().Count;
                        Assert.Equal(11, count);


                        qb.Append($"UPDATE M_MSEEX set DTXLYCOMD = '{DateTime.Now.AddDays(6).Date.ToString("yyyyMMdd")}' where IDN = '{mseI.IDN}' and KSE = '{mseI.KSE}' ");
                        qb.Execute();


                        StartExpectedDailyDeviceCommunicationsVirtualService(uow, uowWarehouse, 9, cancellationToken);

                        qb.Append($"SELECT * from M_XLYCOMD where IDN = '{mseI.IDN}' and KSE = '{mseI.KSE}' ");
                        count = qb.Search<M_XLYCOMD>().Count;
                        Assert.Equal(10, count);


                        qb.Append($"UPDATE M_MSEEX set DTXLYCOMD = '{DateTime.Now.AddDays(-6).Date.ToString("yyyyMMdd")}' where IDN = '{mseI.IDN}' and KSE = '{mseI.KSE}' ");
                        qb.Execute();
                        StartExpectedDailyDeviceCommunicationsVirtualService(uow, uowWarehouse, 3, cancellationToken);

                        qb.Append($"SELECT * from M_XLYCOMD where IDN = '{mseI.IDN}' and KSE = '{mseI.KSE}' ");
                        var items = qb.Search<M_XLYCOMD>();
                        Assert.Equal(9, items.Count);


                        Assert.Equal(DateTime.Now.AddDays(-5).Date, items.Select(tt => tt.DTLY).Min().Date);
                        Assert.Equal(DateTime.Now.AddDays(3).Date, items.Select(tt => tt.DTLY).Max().Date);

                        qb.Append($"SELECT * from M_MSEEX where IDN = '{mseI.IDN}' and KSE = '{mseI.KSE}' ");
                        var itemsmseex = qb.Search<M_MSEEX>();
                        Assert.Equal(DateTime.Now.AddDays(3).Date, itemsmseex[0].DTXLYCOMD.Value.Date);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        private List<T> QueryOrm<T>(IMdmUnitOfWork uow, string tableName) where T : class
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($"select * from {tableName} ");
            return qb.Search<T>();
        }

        private void StartTask_PopulateHesConfigurationTrigger(IWarehouseDeviceV1UnitOfWork uowWD, ISupplyPointMeterV1UnitOfWork uowSPM, ISupplyPointV1UnitOfWork uowSP, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMasterfilesManagementVirtualServiceConfiguration();
            configuration.MasterfileSynchronization.Enabled = true;

            var deviceUnitOfWork = new WarehouseDeviceV1UnitOfWork(uowWD);
            var mock = MockUtils.CreateVirtualServiceMock<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>(deviceUnitOfWork, configuration, cancellationToken);
            mock.Setup(x => x.BuildWarehouseDeviceV1UnitOfWork()).Returns(deviceUnitOfWork);
            var supplyPointMeterUnitOfWork = new SupplyPointMeterV1UnitOfWork(uowSPM);
            mock.Setup(x => x.BuildSupplyPointMeterV1UnitOfWork()).Returns(supplyPointMeterUnitOfWork);
            var supplyPointUnitOfWork = new SupplyPointV1UnitOfWork(uowSP);
            mock.Setup(x => x.BuildSupplyPointV1UnitOfWork()).Returns(supplyPointUnitOfWork);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void StartTask_DailyDeviceCommunicationsStatistics(IDeviceCommunicationSessionStatisticsV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
            configuration.DailyDeviceCommunicationsStatistics.Enabled = true;
            configuration.DailyDeviceCommunicationsStatistics.MaxItemsPerIteration = 2;
            configuration.DailyDeviceCommunicationsStatistics.MaxIterations = 100;

            var mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
            var deviceUnitOfWork = new DeviceCommunicationSessionStatisticsV1UnitOfWork(uow);
            mock.Setup(x => x.BuildDeviceCommunicationSessionStatisticsV1UnitOfWork()).Returns(deviceUnitOfWork);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void StartExpectedDailyDeviceCommunicationsVirtualService(IDeviceCommunicationSessionStatisticsV1UnitOfWork uow, IWarehouseDeviceV1UnitOfWork uowWarehouse, uint ExpectedDailyDeviceCommunicationsDayToGenerate, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultDeviceDiagnosticVirtualServiceConfiguration();
            configuration.ExpectedDailyDeviceCommunications.Enabled = true;
            configuration.ExpectedDailyDeviceCommunications.MaxItemsPerIteration = 2;
            configuration.ExpectedDailyDeviceCommunications.MaxIterations = 1;
            configuration.ExpectedDailyDeviceCommunicationsDayToGenerate = ExpectedDailyDeviceCommunicationsDayToGenerate;

            var mock = MockUtils.CreateVirtualServiceMock<DeviceDiagnosticVirtualService, DeviceDiagnosticVirtualServiceConfiguration>(uow, configuration, cancellationToken);
            var communicationUnitOfWork = new DeviceCommunicationSessionStatisticsV1UnitOfWork(uow);
            mock.Setup(x => x.BuildDeviceCommunicationSessionStatisticsV1UnitOfWork()).Returns(communicationUnitOfWork);
            var warehouseUnitOfWork = new WarehouseDeviceV1UnitOfWork(uowWarehouse);
            mock.Setup(x => x.BuildWarehouseDeviceV1UnitOfWork()).Returns(warehouseUnitOfWork);

            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }
    }
}
