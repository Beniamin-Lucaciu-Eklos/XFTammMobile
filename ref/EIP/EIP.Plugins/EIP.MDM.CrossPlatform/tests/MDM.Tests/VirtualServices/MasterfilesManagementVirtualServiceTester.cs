using HesTerranova;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Defaults;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.EIP.Plugin.MDM.Tests.TriggerSettings;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class MasterfilesManagementVirtualServiceTester : MdmNonParallelTester
    {
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestElaborateTriggerCallingWindowChangeVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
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
                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);
                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, false, true, cancellationToken);

                        mseI.PRT = "0D";
                        mse = MSEDB.Update(mseI, uow);
                        ForceMSEEXLastUpdate(mseI, uow);

                        //SIMULATE UPDATE MSEEX
                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);
                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, false, true, cancellationToken);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMultipleMtrigVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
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
                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);

                        mseI.PRT = "0D";
                        mse = MSEDB.Update(mseI, uow);
                        ForceMSEEXLastUpdate(mseI, uow);

                        //SIMULATE UPDATE MSEEX
                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);
                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, false, true, cancellationToken);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(Skip = "Need real Terranova SAC"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMultipleMtrigVirtualService2Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowTerranovaHesIntegration = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH");

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var codmseAndIdtlt = TrnRandom.Next(100000, 999999).ToString();
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, codmseAndIdtlt);
                        mseI.IDTLT = codmseAndIdtlt;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);
                        RunTerranovaHesIntegrationTask(uowTerranovaHesIntegration, cancellationToken);

                        var kpp = CreateSamplePPR(mse.IDN, mse.KS, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(mse.KS, uow.Context, mse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var mmu = SampleORM.BuildSampleMMU(sampleUte, mse, uow.Context);
                        mmu.IPA = "192.168.0.1";
                        mmu = MMUDB.Create(mmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);
                        RunTerranovaHesIntegrationTask(uowTerranovaHesIntegration, cancellationToken);

                        mmu.IDTLT = mseI.IDTLT = TrnRandom.Next(100000, 999999).ToString();
                        mse = MSEDB.Update(mseI, uow);
                        mmu = MMUDB.Update(mmu, uow);

                        ForceMSEEXLastUpdate(mseI, uow);
                        ForceMMUEXLastUpdate(mmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);
                        RunTerranovaHesIntegrationTask(uowTerranovaHesIntegration, cancellationToken);

                        mmu.IPA = "192.168.0.199";
                        mmu.IPP = "8080";
                        mmu = MMUDB.Update(mmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uowSupplyPointMeter, uowSupplyPoint, true, false, cancellationToken);
                        RunTerranovaHesIntegrationTask(uowTerranovaHesIntegration, cancellationToken);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(Skip = "Need real Terranova SAC"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestElaborateTriggerDisableClockSyncroAsync(CancellationToken cancellationToken)
        {
            try
            {
                var tmz = TrnTimeZone.CentralEuropeStandardTime;
                string url = "http://172.31.50.109/SACService/";
                string urlkws = "http://172.31.50.109/SACService/";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositorySyncroClockMockChecker(url, uow, false)
                        {
                            UpdateRequestChecker = (request) =>
                                request.disabledClock.HasValue && request.disabledClock.Value
                                && request.tmz.HasValue && int.Parse(tmz.GetDbValue()) == request.tmz.Value
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1();
                        await ElaborateTriggerDisableClockSynchroAsync(sinfo, url, urlkws, uowWarehouse, hesDeviceFactory, cancellationToken).ConfigureAwait(false);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }


        [Theory(Skip = "Only for Debug: real Terranova SAC needed"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestElaborateTriggerPhysicalAddressRealAsync(CancellationToken cancellationToken)
        {
            try
            {
                string url = "http://172.31.50.109/SACService/";
                string urlkws = "http://172.31.50.109/SACService/";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        var sinfo = SampleORM.BuildSampleSINFO();
                        sinfo.LHC = TrnDaylightSavingTime.Europe;
                        sinfo = SINFODB.Create(sinfo, uow);

                        var hesDeviceFactory = new HesDeviceFactoryV1();
                        await ElaborateTriggerPhysicalAddressRealAsync(sinfo, url, urlkws, uowWarehouse, uowSupplyPointMeter, hesDeviceFactory, cancellationToken).ConfigureAwait(false);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        /// <summary>
        /// It uses a mocked SAC that receives the requests, checks them and replies
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestElaborateTriggerDisableClockSyncroWithoutSACAsync(CancellationToken cancellationToken)
        {
            try
            {
                var tmz = TrnTimeZone.CentralEuropeStandardTime;
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";

                SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn: "YYYY");
                sampleSinfo.TMZ = tmz;

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        var sinfo = SINFODB.Create(sampleSinfo, uow);

                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositorySyncroClockMockChecker(url, uow, false)
                        {
                            UpdateRequestChecker = (request) =>
                                request.disabledClock.HasValue && request.disabledClock.Value
                                && request.tmz.HasValue && request.tmz.Value == int.Parse(tmz.GetDbValue())
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);
                        await ElaborateTriggerDisableClockSynchroAsync(sinfo, url, urlkws, uowWarehouse, hesDeviceFactory, cancellationToken).ConfigureAwait(false);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerPropedeucityAsync(CancellationToken cancellationToken)
        {
            try
            {
                var tmz = TrnTimeZone.CentralEuropeStandardTime;
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MSEEX", "M_MMUEX", "MMU", "MSE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositorySyncroClockMockChecker(url, uow, false)
                        {
                            UpdateRequestChecker = (request) =>
                                request.disabledClock.HasValue && request.disabledClock.Value
                                && request.tmz.HasValue && request.tmz.Value == int.Parse(tmz.GetDbValue())
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);

                        // Create the device
                        var codmseAndIdtlt = TrnRandom.Next(100000, 999999).ToString();
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, codmseAndIdtlt);
                        mseI.IDTLT = codmseAndIdtlt;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uowWarehouse);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        // Create the plugin info
                        M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
                        M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);

                        var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
                        var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesDeviceFactory);

                        // warehouse device synchronization
                        await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceCreate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        // hes configuration
                        await deviceService.ElaborateTriggerHesConfigurationAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // remove trigger for Hes configuration
                        expectedTriggers.Remove(new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration));

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MSE));

                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        // all triggers are supposed to be processed
                        SampleStorage.Triggers.CheckExpectedTriggers(uow, null);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        public static IEnumerable<object[]> PhysicalAddressSynchroTestData()
        {
            yield return new object[] { CancellationToken.None, 0x1234, 0xABCD, 0xABCD };
            yield return new object[] { CancellationToken.None, null, 0xAA00, 0xAA00 };
            yield return new object[] { CancellationToken.None, 0xAB01, null, -1 };
        }

        [Theory, MemberData(nameof(PhysicalAddressSynchroTestData))]
        public async Task TestElaborateTriggerPhysicalAddressAsync(CancellationToken cancellationToken, int? physicalAddressFrom, int? physicalAddressTo, int? expectedPhysicalAddress)
        {
            try
            {
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        try
                        {
                            CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");
                            SINFO sampleSinfo = SampleORM.BuildSampleSINFO();
                            var sinfo = SINFODB.Create(sampleSinfo, uow);
                            MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                            MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                            var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryPhysicalAddrMockChecker(url, uow, false)
                            {
                                ExpectedPhysicalAddress = expectedPhysicalAddress,
                            };
                            var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowSupplyPointMeter, hesDeviceV1TerranovaRepository, false);

                            await ElaborateTriggerPhysicalAddressSynchroAsync(sinfo, url, urlkws, uowWarehouse, uowSupplyPoint, uowSupplyPointMeter, hesDeviceFactory, physicalAddressFrom, physicalAddressTo, cancellationToken).ConfigureAwait(false);

                        }
                        finally
                        {
                            inTransaction.Cancel = true;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        public static IEnumerable<object[]> DaylightTimeSynchroTestData()
        {
            yield return new object[] { "ZZZ1", CancellationToken.None, TrnDaylightSavingTime.Europe };
            yield return new object[] { "ZZZ1", CancellationToken.None, TrnDaylightSavingTime.Disabled };
            yield return new object[] { "ZZZ2", CancellationToken.None, TrnDaylightSavingTime.Disabled };
            yield return new object[] { "ZZZ3", CancellationToken.None, null };
        }

        [Theory, MemberData(nameof(DaylightTimeSynchroTestData))]
        public async Task TestElaborateTriggerDaylightSavingTimeAsync(string idn, CancellationToken cancellationToken, TrnDaylightSavingTime? daylightSavingTime)
        {
            try
            {
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        try
                        {
                            CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");
                            SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn);
                            sampleSinfo.LHC = daylightSavingTime;
                            var sinfo = SINFODB.Create(sampleSinfo, uow);
                            MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                            MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                            var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryPhysicalAddrMockChecker(url, uow, false, true)
                            {
                                ExpectedPhysicalAddress = null,
                                ExpectedDaylightSavingTime = daylightSavingTime ?? TrnDaylightSavingTime.Disabled,
                            };
                            var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowSupplyPointMeter, hesDeviceV1TerranovaRepository, false);

                            var supplyPointMeterService = uowSupplyPointMeter.SupplyPointMeterV1Service;
                            var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesDeviceFactory);
                            await ElaborateTriggerDaylightSavingTimeSynchroAsync(sinfo, url, urlkws, uowWarehouse, uowSupplyPointMeter, hesDeviceFactory, daylightSavingTime, cancellationToken).ConfigureAwait(false);

                        }
                        finally
                        {
                            inTransaction.Cancel = true;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSynchronizeAndGenerateTriggerOnDisabledServicesAsync(CancellationToken cancellationToken)
        {
            try
            {
                var tmz = TrnTimeZone.CentralEuropeStandardTime;
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MSEEX", "M_MMUEX", "MMU", "MSE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE", "M_SCFG");

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositorySyncroClockMockChecker(url, uow, false)
                        {
                            UpdateRequestChecker = (request) =>
                                (request.disabledClock == null ? false : (bool)request.disabledClock) && request.tmz == int.Parse(tmz.GetDbValue())
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);

                        // Create the device
                        var codmseAndIdtlt = TrnRandom.Next(100000, 999999).ToString();
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, codmseAndIdtlt);
                        mseI.IDTLT = codmseAndIdtlt;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uowWarehouse);

                        // NOTE: Do not enable the IDN to perform masterfiles management on the service

                        // Create the plugin info
                        M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
                        M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);

                        var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
                        var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesDeviceFactory);

                        // warehouse device synchronization
                        await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, null);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        public static IEnumerable<object[]> TestEndOfMetrologicalDayData()
        {
            // Note: use different IDNs otherwise the companies cache doesn't allow to use different parameters
            yield return new object[] { "AA01", MdmServiceKind.Electric, null, 3, 4, MetrologicalDay.DefaultEndOfConventionalMetrologicalElectricDayHour, CancellationToken.None };
            yield return new object[] { "AA02", MdmServiceKind.Electric, 0, 3, 4, 0, CancellationToken.None };
            yield return new object[] { "AA03", MdmServiceKind.Electric, 7, 8, 9, 7, CancellationToken.None };
            yield return new object[] { "AA04", MdmServiceKind.Gas, 1, null, 3, MetrologicalDay.DefaultEndOfConventionalMetrologicalGasDayHour, CancellationToken.None };
            yield return new object[] { "AA05", MdmServiceKind.Gas, 1, 0, 4, 0, CancellationToken.None };
            yield return new object[] { "AA06", MdmServiceKind.Gas, 12, 13, 14, 13, CancellationToken.None };
            yield return new object[] { "AA07", MdmServiceKind.Water, 10, 19, null, MetrologicalDay.DefaultEndOfConventionalMetrologicalWaterDayHour, CancellationToken.None };
            yield return new object[] { "AA08", MdmServiceKind.Water, 1, 13, 0, 0, CancellationToken.None };
            yield return new object[] { "AA09", MdmServiceKind.Water, 2, 5, 17, 17, CancellationToken.None };
        }

        [Theory, MemberData(nameof(TestEndOfMetrologicalDayData))]
        public async Task TestElaborateTriggerEndOfMetrologicalDayAsync(string idn, MdmServiceKind serviceKind, int? companyOFE, int? companyOFG, int? companyOFH, int expectedOFGC, CancellationToken cancellationToken)
        {
            try
            {
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";
                SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn);
                sampleSinfo.OFE = companyOFE;
                sampleSinfo.OFG = companyOFG;
                sampleSinfo.OFH = companyOFH;

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        var sinfo = SINFODB.Create(sampleSinfo, uow);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryMockChecker(url, uow, false)
                        {
                            CreateRequestChecker = (request) => request.OFGC == expectedOFGC
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);
                        await ElaborateTriggerEndMetrologicalDayAsync(sinfo, url, urlkws, uowWarehouse, hesDeviceFactory, serviceKind, cancellationToken).ConfigureAwait(false);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        public static IEnumerable<object[]> ElectricMultiInstallationTestData()
        {
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.VirtualOutput, null, null, false };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange, null, null, false };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, null, null, true };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.Production, null, null, true };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.InputInterconnection, null, null, false };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasure, null, null, true };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.OutputInterconnection, null, null, true };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasureInput, null, null, false };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.Production, null, null, true };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.ChargingStation, null, null, true };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.SDAAbsorption, null, null, false };
            yield return new object[] { CancellationToken.None, MdmOrmElectricPhysicalDeliveryPointsCategory.SDARelease, null, null, false };
        }

        [Theory, MemberData(nameof(ElectricMultiInstallationTestData))]
        public async Task TestElectricMultiInstallationAsync(CancellationToken cancellationToken, string electricDeliveryPointCategory, string waterDeliveryPointCategory, string gasDeliveryPointCategory, bool expectedCreatedTrigger)
        {
            try
            {
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        try
                        {
                            CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE", "PPR");
                            SINFO sampleSinfo = SampleORM.BuildSampleSINFO();
                            var sinfo = SINFODB.Create(sampleSinfo, uow);
                            var settingsSupplyPointDevice = TriggerDefaultSettings.CreateSupplyPointMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) })
                            .ToDictionary(t => t.Key, t => t.Value.SupplyPointDeviceSettings);

                            var supplyPointTriggerActions = new List<string>();
                            var supplyPointMetersTriggerActions = new List<string>()
                            {
                                MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                                MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                MdmEventTriggerAction.TrnMasterfilesDeviceRemove,
                                MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute,
                                MdmEventTriggerAction.DailyDeviceCommunication
                            };

                            MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN, supplyPointTriggerActions, supplyPointMetersTriggerActions, new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Water, MdmServiceKind.Gas });
                            MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Water, MdmServiceKind.Gas });

                            ConfigureModule(uow, sinfo.IDN, true);

                            MdmServiceKind serviceKind = MdmServiceKind.Electric;
                            string deliveryPointCategoryDBValue = null;
                            if (electricDeliveryPointCategory != null)
                            {
                                serviceKind = MdmServiceKind.Electric;
                                deliveryPointCategoryDBValue = electricDeliveryPointCategory;
                            }
                            else if (waterDeliveryPointCategory != null)
                            {
                                serviceKind = MdmServiceKind.Water;
                                deliveryPointCategoryDBValue = waterDeliveryPointCategory;
                            }
                            else if (gasDeliveryPointCategory != null)
                            {
                                serviceKind = MdmServiceKind.Gas;
                                deliveryPointCategoryDBValue = gasDeliveryPointCategory;
                            }

                            var qb = uowWarehouse.CreateQueryBuilder();
                            var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryMockChecker(url, uow, false);
                            var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);

                            var sampleMse = SampleORM.BuildSampleMSE(serviceKind, uowWarehouse.Context);
                            sampleMse.CODMSE = "56210532";
                            sampleMse.PRT = "02";
                            sampleMse.IDTLT = "56210532";
                            var mse = MSEDB.Create(sampleMse, uowWarehouse);

                            // Associate the plugin info to the device
                            M_PLG mplg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
                            M_PLG mplgCreated = M_PLGDB.Create(mplg, uowWarehouse);
                            M_PLGMSE mplgmse = SampleORM.BuildSampleM_PLGMSE(mplgCreated, sinfo.IDN, mse.KSE);
                            M_PLGMSE mplgmseCreated = M_PLGMSEDB.Create(mplgmse, uowWarehouse);
                            mplgmse.KSE = mplgmseCreated.KSE;

                            var kpp = CreateSamplePPR(mse.IDN, serviceKind, deliveryPointCategoryDBValue, uowWarehouse);

                            var codute = "0123456789100001";
                            var sampleUte = SampleORM.BuildSampleUTE(serviceKind, uowWarehouse.Context, sampleMse.IDN, codute, kpp);
                            sampleUte = UTEDB.Create(sampleUte, uowWarehouse);
                            if (waterDeliveryPointCategory != null)
                            {
                                qb.Append("update UTE set RUT=@CAT WHERE 1=1");
                                qb.AddParam("CAT", waterDeliveryPointCategory != null ? waterDeliveryPointCategory : "NULL");
                                qb.AddFilterClause<UTEKEY>(sampleUte);
                                qb.Execute();
                            }
                            else if (gasDeliveryPointCategory != null)
                            {
                                qb.Append("update UTE set RUT=@CAT WHERE 1=1");
                                qb.AddParam("CAT", gasDeliveryPointCategory != null ? gasDeliveryPointCategory : "NULL");
                                qb.AddFilterClause<UTEKEY>(sampleUte);
                                qb.Execute();
                            }

                            var mmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uowWarehouse.Context);
                            mmu.DMON = new DateTime(2022, 1, 25);
                            mmu = MMUDB.Create(mmu, uowWarehouse);
                            var mmudb = MMUDB.Load(mmu, uowWarehouse);

                            var supplyPointMeterService = uowSupplyPointMeter.SupplyPointMeterV1Service;
                            var supplyPointService = uowSupplyPoint.SupplyPointV1Service;

                            var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesDeviceFactory);

                            // NEW
                            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 1, cancellationToken).ConfigureAwait(false);

                            await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
                            var mtrigs = LoadTriggersForMasterfileOp(uowWarehouse);
                            if (expectedCreatedTrigger) Assert.Single(mtrigs);
                            else Assert.Empty(mtrigs);

                            CleanUpDbTables(uowWarehouse, "M_TRIG");

                            // INSTALLATION DATE CHANGED
                            ForceUTEEXLastUpdate(sampleUte, uowWarehouse, -100);
                            ForceMMUEXLastUpdate(mmudb, uowWarehouse, -100);

                            qb.Append("update MMU set DMON='20230223' WHERE 1=1");
                            qb.AddFilterClause<MMUKEY>(mmudb);
                            _ = qb.Execute();
                            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 1, cancellationToken).ConfigureAwait(false);

                            await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
                            mtrigs = LoadTriggersForMasterfileOp(uowWarehouse);
                            if (expectedCreatedTrigger) Assert.Single(mtrigs);
                            else Assert.Empty(mtrigs);

                            CleanUpDbTables(uowWarehouse, "M_TRIG");

                            // UPDATE
                            ForceUTEEXLastUpdate(sampleUte, uowWarehouse, -100);
                            ForceMMUEXLastUpdate(mmudb, uowWarehouse, -100);

                            qb.Append($"update MMU set INDFIS = 123 where 1=1");
                            qb.AddFilterClause<MMUKEY>(mmudb);
                            var affectedItems = qb.Execute();
                            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 1, cancellationToken).ConfigureAwait(false);

                            await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
                            mtrigs = LoadTriggersForMasterfileOp(uowWarehouse);
                            if (expectedCreatedTrigger)
                            {
                                Assert.Single(mtrigs);
                                Assert.Equal(nameof(MMU), mtrigs.First().TSRC);
                            }
                            else Assert.Empty(mtrigs);

                            CleanUpDbTables(uowWarehouse, "M_TRIG");

                            // REMOVAL
                            ForceUTEEXLastUpdate(sampleUte, uowWarehouse, -100);
                            ForceMMUEXLastUpdate(mmudb, uowWarehouse, -100);

                            qb.Append($"update MMU set DMOF = '20230223' where 1=1");
                            qb.AddFilterClause<MMUKEY>(mmudb);
                            affectedItems = qb.Execute();
                            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 1, cancellationToken).ConfigureAwait(false);

                            await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                            await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
                            mtrigs = LoadTriggersForMasterfileOp(uowWarehouse);
                            if (expectedCreatedTrigger) Assert.Single(mtrigs);
                            else Assert.Empty(mtrigs);

                        }
                        finally
                        {
                            inTransaction.Cancel = true;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        public static IEnumerable<object[]> TestWarehouseDeviceSerialNumberData()
        {
            yield return new object[] { "10000000001111111", "10000000001111111", "10000000001111111", "10000000001111111", true, CancellationToken.None };
            yield return new object[] { "10000000001111111", "10000000001111111", "10000000001111111", "10000000001111111", false, CancellationToken.None };
            yield return new object[] { "00000000001111111", "00000000001111112", "00000000001111111", "00000000001111112", false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(TestWarehouseDeviceSerialNumberData))]
        public async Task TestWarehouseDeviceSerialNumberAsync(string initialSerial, string newSerial, string expectedSerialCreate, string expectedSerialUpdate, bool updateOtherProperty, CancellationToken cancellationToken)
        {
            try
            {
                string url = "http://mockedUrl";
                string urlkws = "http://mockedUrlkws";
                string idtlt1 = "00001";
                string idtlt2 = "00002";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        SINFO sampleSinfo = SampleORM.BuildSampleSINFO();
                        var sinfo = SINFODB.Create(sampleSinfo, uow);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryMockChecker(url, uow, false)
                        {
                            CreateRequestChecker = (request) => request.CODMIS == expectedSerialCreate,
                            UpdateRequestChecker = (request) => updateOtherProperty ? request.CODMIS_NEW == null : request.CODMIS_NEW == expectedSerialUpdate
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);

                        // Create the device
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, initialSerial);
                        mseI.IDTLT = idtlt1;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uowWarehouse);

                        // Associate the plugin info to the device
                        M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
                        M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);
                        M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse.KSE);
                        M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uowWarehouse);
                        m_plgmse.KSE = m_plgmseCreated.KSE;

                        var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
                        var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesDeviceFactory);

                        // warehouse device synchronization
                        ForceMSEEXLastUpdate(mse, uowWarehouse);
                        await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.AppendSelectQuery<M_TRIG>();
                        var mtrigs = qb.Search<M_TRIG>().Where(el => el.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceCreate);
                        Assert.Single(mtrigs);
                        var mtrig = mtrigs.First();
                        InternalDeviceConfigurationTriggerInfo additionalInfo = mtrig.DAT.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(uow.Context);
                        Assert.Null(additionalInfo.OldSerialNumber);
                        Assert.Equal(expectedSerialCreate, additionalInfo.SerialNumber);

                        await deviceService.ElaborateTriggerHesConfigurationAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        if (updateOtherProperty)
                        {
                            // the CODMSE is not changed, so the Update request to HES must not contain the serial number
                            mse.IDTLT = idtlt2;
                        }
                        else
                        {
                            // Update the serial number
                            mse.CODMSE = newSerial;
                        }
                        MSEDB.Update(mse, uowWarehouse);

                        // warehouse device synchronization
                        ForceMSEEXLastUpdate(mse, uowWarehouse);
                        await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

                        qb.AppendSelectQuery<M_TRIG>();
                        mtrigs = qb.Search<M_TRIG>().Where(el => el.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceUpdate);
                        if (updateOtherProperty || newSerial != initialSerial)
                        {
                            Assert.Single(mtrigs);
                            mtrig = mtrigs.First();
                            additionalInfo = mtrig.DAT.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(uow.Context);
                            Assert.Equal(initialSerial, additionalInfo.OldSerialNumber);
                            Assert.Equal(expectedSerialUpdate, additionalInfo.SerialNumber);
                        }
                        else
                        {
                            Assert.Empty(mtrigs);
                        }

                        await deviceService.ElaborateTriggerHesConfigurationAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        public static IEnumerable<object[]> TestSupplyPointSerialNumberData()
        {
            yield return new object[] { "12345678901111111", true, CancellationToken.None };
            yield return new object[] { "12345678901111111", false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(TestSupplyPointSerialNumberData))]
        public async Task TestSupplyPointSerialNumberAsync(string serialNumber, bool resetLastUpdate, CancellationToken cancellationToken)
        {
            try
            {
                string url = "http://mockedUrl";
                string urlkws = "http://mockedUrlkws";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        SINFO sampleSinfo = SampleORM.BuildSampleSINFO();
                        var sinfo = SINFODB.Create(sampleSinfo, uow);

                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
                        var settingsSupplyPointDevice = TriggerDefaultSettings.CreateSupplyPointMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) })
                        .ToDictionary(t => t.Key, t => t.Value.SupplyPointDeviceSettings);

                        var supplyPointTriggers = new List<string>();
                        var supplyPointDeviceTriggers = new List<string>()
                            {
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute,
                                MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                                MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                MdmEventTriggerAction.TrnMasterfilesDeviceRemove,
                                MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute,
                                MdmEventTriggerAction.DailyDeviceCommunication
                            };
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN, supplyPointTriggers, supplyPointDeviceTriggers);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryMockChecker(url, uow, false)
                        {
                            CreateRequestChecker = (request) => request.CODMIS == serialNumber,
                            UpdateRequestChecker = (request) => request.CODMIS_NEW == null // serial number update cannot happen with MMU triggers
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);

                        // Create the device
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, serialNumber);
                        mseI.IDTLT = "abcdefg";
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uowWarehouse);

                        // Associate the plugin info to the device
                        M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
                        M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);
                        M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse.KSE);
                        M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uowWarehouse);
                        m_plgmse.KSE = m_plgmseCreated.KSE;

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, "E", uowWarehouse);

                        var codute = "0123456789100001";
                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uowWarehouse.Context, mse.IDN, codute, kpp);
                        sampleUte = UTEDB.Create(sampleUte, uowWarehouse);

                        var mmu = SampleORM.BuildSampleMMU(sampleUte, mse, uowWarehouse.Context);
                        mmu.DMON = new DateTime(2022, 1, 25);
                        mmu = MMUDB.Create(mmu, uowWarehouse);
                        var mmudb = MMUDB.Load(mmu, uowWarehouse);

                        var supplyPointService = uowSupplyPoint.SupplyPointV1Service;
                        var supplyPointMeterService = uowSupplyPointMeter.SupplyPointMeterV1Service;
                        var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesDeviceFactory);

                        await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 1, cancellationToken).ConfigureAwait(false);

                        await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        if (resetLastUpdate)
                        {
                            mmudb.UPD = null;
                            MMUDB.Update(mmudb, uowWarehouse);
                        }

                        // NEW
                        await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
                        var mtrigs = LoadTriggersForMasterfileOp(uowWarehouse);
                        Assert.Single(mtrigs);

                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        CleanUpDbTables(uowWarehouse, "M_TRIG");

                        // UPDATE
                        var qb = uow.CreateQueryBuilder();
                        qb.Append($"update MMU set INDFIS = 123 where 1=1");
                        qb.AddFilterClause<MMUKEY>(mmudb);
                        var affectedItems = qb.Execute();
                        ForceUTEEXLastUpdate(sampleUte, uowWarehouse, -100);
                        ForceMMUEXLastUpdate(mmudb, uowWarehouse, -100);

                        await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
                        mtrigs = LoadTriggersForMasterfileOp(uowWarehouse);
                        Assert.Single(mtrigs);
                        var additionalInfo = mtrigs.ElementAt(0).DAT.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(uow.Context);
                        Assert.Equal(serialNumber, additionalInfo.SerialNumber);

                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronizationAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var supplyPointTriggers = new List<string>()
                        {
                                MdmEventTriggerAction.ExtMasterfileSupplyPointCreate,
                                MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate,
                                MdmEventTriggerAction.ExtMasterfileSupplyPointDelete
                        };
                        var supplyPointDeviceTriggers = new List<string>()
                            {
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove,
                                MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute,
                                MdmEventTriggerAction.DailyDeviceCommunication
                            };
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN, supplyPointTriggers, supplyPointDeviceTriggers);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var kpp = CreateSamplePPR(sinfo.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleMseA1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMseA1.CODMSE = "52220000";
                        sampleMseA1.PRT = "11"; //ENEL_2G_GETIS
                        sampleMseA1.IDTLT = "52220000";
                        var mse1 = MSEDB.Create(sampleMseA1, uow);

                        var sampleMseA2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMseA2.CODMSE = "52220001";
                        sampleMseA2.PRT = "11"; //ENEL_2G_GETIS
                        sampleMseA2.IDTLT = "52220001";
                        var mseA2 = MSEDB.Create(sampleMseA2, uow);

                        var sampleUteA = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmuA1 = SampleORM.BuildSampleMMU(sampleUteA, sampleMseA1, uow.Context);
                        sampleMmuA1.DMON = new DateTime(2022, 1, 25);
                        sampleMmuA1 = MMUDB.Create(sampleMmuA1, uow);

                        var sampleMseB1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMseB1.CODMSE = "53330003";
                        sampleMseB1.PRT = "11"; //ENEL_2G_GETIS
                        sampleMseB1.IDTLT = "53330003";
                        var mseB1 = MSEDB.Create(sampleMseB1, uow);

                        var sampleUteB = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, "0123222222222222", kpp), uow);

                        var sampleMmuB1 = SampleORM.BuildSampleMMU(sampleUteB, sampleMseB1, uow.Context);
                        sampleMmuB1.DMON = new DateTime(2023, 6, 15);
                        sampleMmuB1 = MMUDB.Create(sampleMmuB1, uow);

                        var sampleMseC1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMseC1.CODMSE = "52225551";
                        sampleMseC1.PRT = "11"; //ENEL_2G_GETIS
                        sampleMseC1.IDTLT = "52225551";
                        var mseC = MSEDB.Create(sampleMseC1, uow);

                        var sampleMseC2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMseC2.CODMSE = "52225552";
                        sampleMseC2.PRT = "11"; //ENEL_2G_GETIS
                        sampleMseC2.IDTLT = "52225552";
                        var mseC2 = MSEDB.Create(sampleMseC2, uow);

                        var sampleUteC = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, "0123555555555555", kpp), uow);

                        var sampleMmuC1 = SampleORM.BuildSampleMMU(sampleUteC, sampleMseC1, uow.Context);
                        sampleMmuC1.DMON = new DateTime(2023, 1, 1);
                        sampleMmuC1 = MMUDB.Create(sampleMmuC1, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmuA1, uow);
                        ForceMMUEXLastUpdate(sampleMmuB1, uow);
                        ForceUTEEXLastUpdate(sampleUteA, uow);
                        ForceUTEEXLastUpdate(sampleUteB, uow);

                        // Uninstall for substitution on UTE A
                        sampleMmuA1.DMOF = new DateTime(2022, 2, 26);
                        MMUDB.Update(sampleMmuA1, uow);
                        // Install for substitution another device on UTE A
                        var sampleMmuA2 = SampleORM.BuildSampleMMU(sampleUteA, sampleMseA2, uow.Context);
                        sampleMmuA2.DMON = new DateTime(2022, 2, 26);
                        sampleMmuA2 = MMUDB.Create(sampleMmuA2, uow);

                        // New warehouse device
                        var sampleMse4 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse4.CODMSE = "54440004";
                        sampleMse4.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse4.IDTLT = "54440004";
                        var mse4 = MSEDB.Create(sampleMse4, uow);

                        // Modify another installation
                        sampleMmuB1.TEL = "0564123456";
                        sampleMmuB1.INDFIS = 0x3210;
                        MMUDB.Update(sampleMmuB1, uow);

                        // Uninstall for substitution on UTE C
                        sampleMmuC1.DMOF = new DateTime(2023, 1, 31);
                        MMUDB.Update(sampleMmuC1, uow);
                        // Install for substitution another device on UTE C
                        var sampleMmuC2 = SampleORM.BuildSampleMMU(sampleUteC, sampleMseC2, uow.Context);
                        sampleMmuC2.DMON = new DateTime(2023, 2, 3);
                        sampleMmuC2 = MMUDB.Create(sampleMmuC2, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.EnelMasterfileDeviceCreate),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceSubstitution, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceSubstitution, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MSE), nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmuA1.IDN, sampleMmuA1.KMU, null, null, null, null, null, sampleMmuA1.DMON, sampleMmuA1.DMOF, "ENEL_2G_GETIS");
                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmuA2.IDN, sampleMmuA2.KMU, null, null, null, null, null, sampleMmuA2.DMON, sampleMmuA2.DMOF, "ENEL_2G_GETIS");
                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmuB1.IDN, sampleMmuB1.KMU, null, null, null, sampleMmuB1.TEL, null, sampleMmuB1.DMON, sampleMmuB1.DMOF, "ENEL_2G_GETIS", expectedPyhsicalAddr: sampleMmuB1.INDFIS);
                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmuC1.IDN, sampleMmuC1.KMU, null, null, null, null, null, sampleMmuC1.DMON, sampleMmuC1.DMOF, "ENEL_2G_GETIS");
                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmuC2.IDN, sampleMmuC2.KMU, null, null, null, null, null, sampleMmuC2.DMON, sampleMmuC2.DMOF, "ENEL_2G_GETIS");

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestElaborateTriggerTrnSubstituteAsync(CancellationToken cancellationToken)
        {
            try
            {
                string url = "http://mockedUrl";
                string urlkws = "http://mockedUrlkws";
                string idtlt1 = "00001";
                string idtlt2 = "00002";

                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE");

                        SINFO sampleSinfo = SampleORM.BuildSampleSINFO();
                        var sinfo = SINFODB.Create(sampleSinfo, uow);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        string codMse1 = SampleORM.SampleCODMSE;
                        string codMse2 = "00000002";
                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryMockChecker(url, uow, false)
                        {
                            CreateRequestChecker = (request) => false,
                            UpdateRequestChecker = (request) => request.IDTLT == idtlt1 || request.IDTLT == idtlt2
                        };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);

                        // Create the devices
                        var mseI1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, codMse1);
                        mseI1.IDTLT = idtlt1;
                        mseI1.PRT = "01";
                        var mse1 = MSEDB.Create(mseI1, uowWarehouse);

                        var mseI2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, codMse2);
                        mseI2.IDTLT = idtlt2;
                        mseI2.PRT = "01";
                        var mse2 = MSEDB.Create(mseI2, uowWarehouse);

                        // Associate the plugin info to the devices
                        M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
                        M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);

                        M_PLGMSE m_plgmse1 = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse1.KSE);
                        M_PLGMSE m_plgmseCreated1 = M_PLGMSEDB.Create(m_plgmse1, uowWarehouse);
                        m_plgmse1.KSE = m_plgmseCreated1.KSE;

                        M_PLGMSE m_plgmse2 = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse2.KSE);
                        M_PLGMSE m_plgmseCreated2 = M_PLGMSEDB.Create(m_plgmse2, uowWarehouse);
                        m_plgmse2.KSE = m_plgmseCreated2.KSE;

                        // Create the substitution triggers
                        var triggerInfo = new InternalDeviceSubstitutionTriggerInfo()
                        {
                            RemovalInfo = new InternalDeviceRemovalTriggerInfo()
                            {
                                RemovalDate = new DateTime(2023, 6, 15),
                            },
                            InstallationInfo = new InternalDeviceInstallationTriggerInfo()
                            {
                            },
                            RemovalSupplyPointDeviceId = (new UTEKEY() { IDN = sinfo.IDN, KUT = "000" }).GetId(uow.Encryptor)
                        };
                        triggerInfo.RemovalInfo.ServiceKind = mse1.KS;
                        triggerInfo.RemovalInfo.SupplyPointCode = (new UTEKEY() { IDN = sinfo.IDN, KUT = "000" }).GetId(uow.Encryptor);
                        triggerInfo.RemovalInfo.RemoteReadingId = mse1.IDTLT;
                        triggerInfo.RemovalInfo.HesProtocolCode = m_plg.EPRT;
                        triggerInfo.RemovalInfo.SerialNumber = mse1.CODMSE;
                        triggerInfo.RemovalInfo.WarehouseDeviceId = (new MSEKEY() { IDN = sinfo.IDN, KSE = mse1.KSE }).GetId(uow.Encryptor);
                        triggerInfo.RemovalInfo.InstallationDate = new DateTime(2023, 1, 1);
                        triggerInfo.RemovalInfo.DisableClockSynchronization = false;
                        triggerInfo.RemovalInfo.DeviceStatus = MdmDeviceStatusKind.Removed;
                        triggerInfo.RemovalInfo.PrimaryPhoneNumber = "123000";
                        triggerInfo.RemovalInfo.SecondaryPhoneNumber = null;
                        triggerInfo.RemovalInfo.IpAddress = "5551";
                        triggerInfo.RemovalInfo.IpPort = "2221";
                        triggerInfo.RemovalInfo.CommunicationModeForElectricService = null;
                        triggerInfo.RemovalInfo.PhysicalAddress = 171;

                        triggerInfo.InstallationInfo.ServiceKind = mse2.KS;
                        triggerInfo.InstallationInfo.SupplyPointCode = (new UTEKEY() { IDN = sinfo.IDN, KUT = "000" }).GetId(uow.Encryptor);
                        triggerInfo.InstallationInfo.RemoteReadingId = mse2.IDTLT;
                        triggerInfo.InstallationInfo.HesProtocolCode = m_plg.EPRT;
                        triggerInfo.InstallationInfo.SerialNumber = mse2.CODMSE;
                        triggerInfo.InstallationInfo.WarehouseDeviceId = (new MSEKEY() { IDN = sinfo.IDN, KSE = mse2.KSE }).GetId(uow.Encryptor);
                        triggerInfo.InstallationInfo.InstallationDate = new DateTime(2023, 6, 15);
                        triggerInfo.InstallationInfo.DisableClockSynchronization = false;
                        triggerInfo.InstallationInfo.DeviceStatus = MdmDeviceStatusKind.Installed;
                        triggerInfo.InstallationInfo.PrimaryPhoneNumber = "123001";
                        triggerInfo.InstallationInfo.SecondaryPhoneNumber = null;
                        triggerInfo.InstallationInfo.IpAddress = "5552";
                        triggerInfo.InstallationInfo.IpPort = "2222";
                        triggerInfo.InstallationInfo.CommunicationModeForElectricService = null;
                        triggerInfo.InstallationInfo.PhysicalAddress = 172;

                        var ksrc = "010";
                        var additionalInfo = triggerInfo.SerializeAsJson(uow.Context);
                        var mtrigDeviceSubstitute = new M_TRIG()
                        {
                            IDN = sinfo.IDN,
                            KSRC = ksrc,
                            TSRC = "MMU",
                            TYPT = "SUB",
                            TACT = MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute,
                            DTT = DateTime.Now,
                            FST = MdmEventTriggerStatus.New,
                            DAT = additionalInfo
                        };
                        var mtrigDeviceCommunication = new M_TRIG()
                        {
                            IDN = sinfo.IDN,
                            KSRC = ksrc,
                            TSRC = "MMU",
                            TYPT = "SUB",
                            TACT = MdmEventTriggerAction.DailyDeviceCommunication,
                            DTT = DateTime.Now,
                            FST = MdmEventTriggerStatus.New,
                            DAT = additionalInfo
                        };
                        M_TRIGDB.BulkInsert(new List<M_TRIG>() { mtrigDeviceCommunication, mtrigDeviceSubstitute }, uow);

                        var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesDeviceFactory);
                        var deviceCommunicationService = CreateDeviceCommunicationV1Service(uowWarehouse);

                        await deviceCommunicationService.ElaborateTriggerDailyDeviceCommunicationAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesSubstituteAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($" select * from M_TRIGH where IDN='{sinfo.IDN}' and TSRC='MMU' AND TYPT='SUB' and KSRC='{ksrc}'");
                        var mtrighs = qb.Search<M_TRIGH>();

                        Assert.Equal(2, mtrighs.Count);
                        Assert.Equal(1, mtrighs.Count(item => item.TACT == MdmEventTriggerAction.DailyDeviceCommunication));
                        Assert.Equal(1, mtrighs.Count(item => item.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute));

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }


        private void CheckSupplyPointExpectedSynchronizationData(ITrnUnitOfWork uow, string idn, string kmu, string expectedIpAddress, string expectedIpPort, string expectedCommunicationMode, string expectedPrimaryPhoneNumber, string expectedSecondaryPhoneNumber, DateTime? expectedInstallationDate, DateTime? expectedRemovalDate, string hesProtocolCode, int? expectedPyhsicalAddr = null)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" select * from M_MMUEX where IDN='{idn}' and KMU='{kmu}' ");
            var mmuex = qb.Search<M_MMUEX>();

            var checkFields = mmuex.First().VCHECK.DeserializeJson<InternalSupplyPointMeterForTammSynchronizationV1>(uow.Context);

            Assert.Equal(expectedInstallationDate?.ToString("yyyyMMddHHmmss"), checkFields.InstallationDate?.ToString("yyyyMMddHHmmss"));
            Assert.Equal(expectedRemovalDate?.ToString("yyyyMMddHHmmss"), checkFields.RemovalDate?.ToString("yyyyMMddHHmmss"));
            Assert.Equal(expectedIpAddress ?? "", checkFields.IpAddress ?? "");
            Assert.Equal(expectedIpPort ?? "", checkFields.IpPort ?? "");
            Assert.Equal(expectedCommunicationMode ?? "", checkFields.CommunicationModeForElectricService ?? "");
            Assert.Equal(expectedPrimaryPhoneNumber ?? "", checkFields.PrimaryPhoneNumber ?? "");
            Assert.Equal(expectedSecondaryPhoneNumber ?? "", checkFields.SecondaryPhoneNumber ?? "");
            Assert.Equal(expectedPyhsicalAddr, checkFields.PhysicalAddress);
            Assert.Equal(hesProtocolCode, checkFields.HesProtocolCode);
        }

        private void CleanupTriggers(ITrnUnitOfWork uow, string idn = SampleORM.SampleIDN)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" delete from M_TRIG where IDN = '{idn}' ");
            qb.Execute();
        }

        private List<M_TRIG> LoadTriggersForMasterfileOp(WarehouseDeviceV1UnitOfWork uow)
        {
            var qbTrigs = uow.CreateQueryBuilder();

            qbTrigs.Append(@$"select * from M_TRIG where TACT in (
                            '{MdmEventTriggerAction.TrnMasterfilesDeviceCreate}', 
                            '{MdmEventTriggerAction.TrnMasterfilesDeviceInstallation}', 
                            '{MdmEventTriggerAction.TrnMasterfilesDeviceUpdate}', 
                            '{MdmEventTriggerAction.TrnMasterfilesDeviceRemove}', 
                            '{MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute}', 
                            '{MdmEventTriggerAction.TrnHesProtocolCodesUpdate}',
                            '{MdmEventTriggerAction.EnelMasterfileDeviceCreate}',
                            '{MdmEventTriggerAction.EnelMasterfileDeviceUpdate}',
                            '{MdmEventTriggerAction.EnelMasterfileDeviceDelete}',
                            '{MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation}',
                            '{MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove}',
                            '{MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute}',
                            '{MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate}',
                            '{MdmEventTriggerAction.ExtMasterfileSupplyPointCreate}',
                            '{MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate}',
                            '{MdmEventTriggerAction.ExtMasterfileSupplyPointDelete}'
                            )");
            var mtrigs = qbTrigs.Search<M_TRIG>();

            return mtrigs;
        }

        private async Task ElaborateTriggerEndMetrologicalDayAsync(SINFO sinfo, string url, string urlkws, WarehouseDeviceV1UnitOfWork uowWarehouse, IHesFactoryV1 hesFactory, MdmServiceKind serviceKind, CancellationToken cancellationToken)
        {
            var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
            // Create the device
            var codmseAndIdtlt = TrnRandom.Next(100000, 999999).ToString();
            var mseI = SampleORM.BuildSampleMSE(serviceKind, uowWarehouse.Context, sinfo.IDN, codmseAndIdtlt);
            mseI.IDTLT = codmseAndIdtlt;
            mseI.PRT = "01";
            var mse = MSEDB.Create(mseI, uowWarehouse);

            // Associate the plugin info to the device
            M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
            M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);
            M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse.KSE);
            M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uowWarehouse);
            m_plgmse.KSE = m_plgmseCreated.KSE;

            var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
            var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesFactory);

            // warehouse device synchronization
            await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

            await deviceService.ElaborateTriggerHesConfigurationAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
        }

        private void RunMasterfilesSynchronizationTask(IWarehouseDeviceV1UnitOfWork uowWD, ISupplyPointMeterV1UnitOfWork uowSPM, ISupplyPointV1UnitOfWork uowSP,
            CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMasterfilesManagementVirtualServiceConfiguration();
            configuration.MasterfileSynchronization.Enabled = true;

            var deviceUow = new WarehouseDeviceV1UnitOfWork(uowWD);
            var mockVirtualService = MockUtils.CreateVirtualServiceMock<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>(deviceUow, configuration, cancellationToken);

            mockVirtualService.Setup(x => x.BuildWarehouseDeviceV1UnitOfWork()).Returns(deviceUow);
            var supplyPointMeterUow = new SupplyPointMeterV1UnitOfWork(uowSPM);
            mockVirtualService.Setup(x => x.BuildSupplyPointMeterV1UnitOfWork()).Returns(supplyPointMeterUow);
            var supplyPointUow = new SupplyPointV1UnitOfWork(uowSP);
            mockVirtualService.Setup(x => x.BuildSupplyPointV1UnitOfWork()).Returns(supplyPointUow);

            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunMasterfilesSynchronizationTask(IWarehouseDeviceV1UnitOfWork uowWD, ISupplyPointMeterV1UnitOfWork uowSPM, ISupplyPointV1UnitOfWork uowSP,
            bool warehouseDevicesSynchronization, bool triggerHesConfiguration, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMasterfilesManagementVirtualServiceConfiguration();
            configuration.MasterfileSynchronization.Enabled = warehouseDevicesSynchronization;
            configuration.TriggerHesConfiguration.Enabled = triggerHesConfiguration;

            var deviceUow = new WarehouseDeviceV1UnitOfWork(uowWD);
            var mock = MockUtils.CreateVirtualServiceMock<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>(deviceUow, configuration, cancellationToken);
            mock.Setup(x => x.BuildWarehouseDeviceV1UnitOfWork()).Returns(deviceUow);
            var supplyPointMeterUow = new SupplyPointMeterV1UnitOfWork(uowSPM);
            mock.Setup(x => x.BuildSupplyPointMeterV1UnitOfWork()).Returns(supplyPointMeterUow);
            var supplyPointUow = new SupplyPointV1UnitOfWork(uowSP);
            mock.Setup(x => x.BuildSupplyPointV1UnitOfWork()).Returns(supplyPointUow);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }
        private void RunTerranovaHesIntegrationTask(ITerranovaHesIntegrationV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultTerranovaHesIntegrationVirtualServiceConfiguration();
            configuration.MasterfilesCreateAndUpdate.Enabled = true;

            var hesUow = new TerranovaHesIntegrationV1UnitOfWork(uow);
            var mock = MockUtils.CreateVirtualServiceMock<TerranovaHesIntegrationVirtualService, TerranovaHesIntegrationVirtualServiceConfiguration>(hesUow, configuration, cancellationToken);
            mock.Setup(x => x.BuildTerranovaHesIntegrationV1UnitOfWork()).Returns(hesUow);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private async Task ElaborateTriggerDisableClockSynchroAsync(SINFO sinfo, string url, string urlkws, WarehouseDeviceV1UnitOfWork uowWarehouse, IHesFactoryV1 hesFactory, CancellationToken cancellationToken)
        {
            var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
            var settingsSupplyPointDevice = TriggerDefaultSettings.CreateSupplyPointMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
            // Create the device
            var codmseAndIdtlt = TrnRandom.Next(100000, 999999).ToString();
            var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, codmseAndIdtlt);
            mseI.IDTLT = codmseAndIdtlt;
            mseI.PRT = "01";
            var mse = MSEDB.Create(mseI, uowWarehouse);

            MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uowWarehouse, sinfo.IDN);
            MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uowWarehouse, sinfo.IDN);

            // Associate the plugin info to the device
            M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
            M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);
            M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse.KSE);
            M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uowWarehouse);
            m_plgmse.KSE = m_plgmseCreated.KSE;

            // By default the disable clock synchronization flag is false

            var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
            var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesFactory);

            // warehouse device synchronization
            await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
            // hes configuration
            await deviceService.ElaborateTriggerHesConfigurationAsync(10, 1, cancellationToken).ConfigureAwait(false);

            await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

            // Check that the completed triggers for HES insert and configuration are in the triggers history
            CheckClockSyncInTriggerHistory(uowWarehouse, MdmEventTriggerAction.HesConfiguration, false);
            CheckClockSyncInTriggerHistory(uowWarehouse, MdmEventTriggerAction.TrnMasterfilesDeviceCreate, false);

            // Update the device details to disable clock synchronization
            ForceMSEEXLastUpdate(mseI, uowWarehouse);
            UpdateMSEEXClockSynchronization(mseI, true, uowWarehouse);

            // warehouse device synchronization
            await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

            // Send the update request to SAC with the updated clock synchronization flag
            await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

            CheckClockSyncInTriggerHistory(uowWarehouse, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate, true);
        }

        private async Task ElaborateTriggerPhysicalAddressRealAsync(SINFO sinfo, string url, string urlkws, WarehouseDeviceV1UnitOfWork uowWarehouse, SupplyPointMeterV1UnitOfWork uowSupplyPointMeter, IHesFactoryV1 hesFactory, CancellationToken cancellationToken)
        {

            var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
            var settingsSupplyPointDevice = TriggerDefaultSettings.CreateSupplyPointMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) })
                .ToDictionary(t => t.Key, t => t.Value.SupplyPointDeviceSettings); ;
            // Create the device
            var codmseAndIdtlt = TrnRandom.Next(100000, 999999).ToString(); // "02020233"
            var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, codmseAndIdtlt);
            mseI.IDTLT = codmseAndIdtlt;
            mseI.PRT = "01";
            var mse = MSEDB.Create(mseI, uowWarehouse);

            // Associate the plugin info to the device
            M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
            M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);
            M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse.KSE);
            M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uowWarehouse);
            m_plgmse.KSE = m_plgmseCreated.KSE;

            // By default the disable clock synchronization flag is false

            var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
            var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesFactory);

            // warehouse device synchronization
            await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
            // hes configuration
            await deviceService.ElaborateTriggerHesConfigurationAsync(10, 1, cancellationToken).ConfigureAwait(false);

            await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

            // Check that the completed triggers for HES insert and configuration are in the triggers history
            CheckClockSyncInTriggerHistory(uowWarehouse, MdmEventTriggerAction.HesConfiguration, false);
            CheckClockSyncInTriggerHistory(uowWarehouse, MdmEventTriggerAction.TrnMasterfilesDeviceInstallation, false);

            var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uowWarehouse);

            var codute1 = "0123456789100001";
            var sampleUte1 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uowWarehouse.Context, mseI.IDN, codute1, kpp), uowWarehouse);
            var sampleMmu1 = SampleORM.BuildSampleMMU(sampleUte1, mseI, uowWarehouse.Context);
            sampleMmu1.DMON = new DateTime(2022, 1, 25);
            sampleMmu1 = MMUDB.Create(sampleMmu1, uowWarehouse);
            var qb = uowWarehouse.CreateQueryBuilder();
            int? physicalAddress = 0x1122;
            qb.Append($"update MMU set INDFIS = {physicalAddress?.ToString() ?? "NULL"} where 1=1");
            qb.AddFilterClause<MMUKEY>(sampleMmu1);
            var affectedItems = qb.Execute();

            //var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
            var supplyPointService = uowSupplyPointMeter.SupplyPointMeterV1Service;
            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            ForceMMUEXLastUpdate(sampleMmu1, uowWarehouse);
            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
            await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);
        }

        private async Task ElaborateTriggerPhysicalAddressSynchroAsync(SINFO sinfo, string url, string urlkws, WarehouseDeviceV1UnitOfWork uowWarehouse, MDM.BL.Services.V1.SupplyPoints.SupplyPointV1UnitOfWork uowSupplyPoint, SupplyPointMeterV1UnitOfWork uowSupplyPointMeter, IHesFactoryV1 hesFactory, int? physicalAddressFrom, int? physicalAddressTo, CancellationToken cancellationToken)
        {
            var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context);
            sampleMse.CODMSE = "56210532";
            sampleMse.PRT = "02"; //SIEMENS
            sampleMse.IDTLT = "56210532";
            var mse = MSEDB.Create(sampleMse, uowWarehouse);

            // Associate the plugin info to the device
            M_PLG mplg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
            M_PLG mplgCreated = M_PLGDB.Create(mplg, uowWarehouse);
            M_PLGMSE mplgmse = SampleORM.BuildSampleM_PLGMSE(mplgCreated, sinfo.IDN, mse.KSE);
            M_PLGMSE mplgmseCreated = M_PLGMSEDB.Create(mplgmse, uowWarehouse);
            mplgmse.KSE = mplgmseCreated.KSE;

            var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uowWarehouse);

            var codute = "0123456789100001";
            var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uowWarehouse.Context, sampleMse.IDN, codute, kpp), uowWarehouse);
            var mmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uowWarehouse.Context);
            mmu.DMON = new DateTime(2022, 1, 25);
            mmu = MMUDB.Create(mmu, uowWarehouse);
            var mmudb1 = MMUDB.Load(mmu, uowWarehouse);

            var qb = uowWarehouse.CreateQueryBuilder();
            qb.Append($"update MMU set INDFIS = {physicalAddressFrom?.ToString() ?? "NULL"} where 1=1");
            qb.AddFilterClause<MMUKEY>(mmudb1);
            var affectedItems = qb.Execute();

            //var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
            var supplyPointService = uowSupplyPoint.SupplyPointV1Service;
            var supplyPointMeterService = uowSupplyPointMeter.SupplyPointMeterV1Service;
            var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesFactory);

            // supply point meter synchronization
            ForceMMUEXLastUpdate(mmudb1, uowWarehouse, -100);
            ForceUTEEXLastUpdate(sampleUte, uowWarehouse, -100);

            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 1, cancellationToken).ConfigureAwait(false);

            await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

            var mmudb2 = MMUDB.Load(mmu, uowWarehouse);
            var mmudb2ex = M_MMUEXDB.Load(mmu, uowWarehouse);

            var mmudb3 = MMUDB.Load(mmu, uowWarehouse);
            var mmudb3ex = M_MMUEXDB.Load(mmu, uowWarehouse);

            // Update the physical address
            qb.Append($"update MMU set INDFIS = {physicalAddressTo?.ToString() ?? "NULL"} where 1=1");
            qb.AddFilterClause<MMUKEY>(mmudb1);
            affectedItems = qb.Execute();

            CleanUpDbTables(uowWarehouse, "M_TRIG");

            ForceMMUEXLastUpdate(mmudb1, uowWarehouse, -100);
            ForceUTEEXLastUpdate(sampleUte, uowWarehouse, -100);

            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 1, cancellationToken).ConfigureAwait(false);

            await supplyPointMeterService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
            await supplyPointMeterService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);

            var mmudb4 = MMUDB.Load(mmu, uowWarehouse);
            var mmudb4ex = M_MMUEXDB.Load(mmu, uowWarehouse);

            var mmudb5 = MMUDB.Load(mmu, uowWarehouse);
            var mmudb5ex = M_MMUEXDB.Load(mmu, uowWarehouse);

            qb.AppendSelectQuery<M_TRIG>();
            var mtrigs = qb.Search<M_TRIG>();

            string debugMsg = "Triggers: " + mtrigs.Select(x => $"{x.SerializeAsJson(uowWarehouse.Context)}").SafeJoin("###");
            debugMsg += "MMU 1: " + mmudb1.SerializeAsJson(uowWarehouse.Context);
            debugMsg += "MMU 2: " + mmudb2.SerializeAsJson(uowWarehouse.Context) + " - " + mmudb2ex.SerializeAsJson(uowWarehouse.Context);
            debugMsg += "MMU 3: " + mmudb3.SerializeAsJson(uowWarehouse.Context) + " - " + mmudb3ex.SerializeAsJson(uowWarehouse.Context);
            debugMsg += "MMU 4: " + mmudb4.SerializeAsJson(uowWarehouse.Context) + " - " + mmudb4ex.SerializeAsJson(uowWarehouse.Context);
            debugMsg += "MMU 5: " + mmudb5.SerializeAsJson(uowWarehouse.Context) + " - " + mmudb5ex.SerializeAsJson(uowWarehouse.Context);
            Assert.True(1 == mtrigs.Count, debugMsg);

            var filteredMtrigs = mtrigs.Where(x => x.IDN == sinfo.IDN && x.TYPT == MdmEventTriggerType.DeviceConfiguration && x.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceUpdate);
            Assert.Single(filteredMtrigs);

            var mtrig = filteredMtrigs.First();
            var eventTrigger = EventTriggerV1MappingHelper.Map(mtrig, uowWarehouse.Context);
            var configData = eventTrigger.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(uowWarehouse.Context);
            Assert.Equal(physicalAddressFrom, configData.OldPhysicalAddress);
            Assert.Equal(physicalAddressTo, configData.PhysicalAddress);

            // hes configuration
            await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);
        }

        private async Task ElaborateTriggerDaylightSavingTimeSynchroAsync(SINFO sinfo, string url, string urlkws, WarehouseDeviceV1UnitOfWork uowWarehouse, SupplyPointMeterV1UnitOfWork uowSupplyPointMeter, IHesFactoryV1 hesFactory, /*int physicalAddress,*/ TrnDaylightSavingTime? daylightSavingTime, CancellationToken cancellationToken)
        {
            var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
            var settingsSupplyPointDevice = TriggerDefaultSettings.CreateSupplyPointMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) })
                .ToDictionary(t => t.Key, t => t.Value.SupplyPointDeviceSettings); ;
            var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN);
            sampleMse.CODMSE = "56210532";
            sampleMse.PRT = "02"; //SIEMENS
            sampleMse.IDTLT = "56210532";
            var mse = MSEDB.Create(sampleMse, uowWarehouse);

            // Associate the plugin info to the device
            M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN);
            M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);
            M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse.KSE);
            M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uowWarehouse);
            m_plgmse.KSE = m_plgmseCreated.KSE;

            var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uowWarehouse);

            var codute1 = "0123456789100001";
            var sampleUte1 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uowWarehouse.Context, sampleMse.IDN, codute1, kpp), uowWarehouse);
            var sampleMmu1 = SampleORM.BuildSampleMMU(sampleUte1, sampleMse, uowWarehouse.Context);
            sampleMmu1.DMON = new DateTime(2022, 1, 25);
            sampleMmu1 = MMUDB.Create(sampleMmu1, uowWarehouse);
            var qb = uowWarehouse.CreateQueryBuilder();
            qb.Append($"update MMU set INDFIS = NULL where 1=1");
            qb.AddFilterClause<MMUKEY>(sampleMmu1);
            var affectedItems = qb.Execute();

            var deviceService = CreateWarehouseDeviceV1Service(uowWarehouse);
            var supplyPointService = uowSupplyPointMeter.SupplyPointMeterV1Service;
            var hesService = CreateHesIntegrationV1Service(uowWarehouse, hesFactory);

            // device synchronization
            await deviceService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await deviceService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);
            ForceMSEEXLastUpdate(sampleMse, uowWarehouse);
            await deviceService.ElaborateTriggerHesConfigurationAsync(10, 1, cancellationToken).ConfigureAwait(false);
            await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
            qb.Append("select * from M_TRIG where FST=@FST");
            qb.AddParam("FST", MdmEventTriggerStatus.Error);
            var errorTriggers = qb.Search<M_TRIG>();
            Assert.Empty(errorTriggers);

            // supply point meter synchronization
            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            ForceMMUEXLastUpdate(sampleMmu1, uowWarehouse);
            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

            // Update the physical address
            qb.Append($"update MMU set INDFIS = NULL where 1=1");
            qb.AddFilterClause<MMUKEY>(sampleMmu1);
            affectedItems = qb.Execute();

            await supplyPointService.SynchronizeFromMasterTableToTammExtendedTableAsync(10, 1, cancellationToken).ConfigureAwait(false);
            ForceMMUEXLastUpdate(sampleMmu1, uowWarehouse);
            await supplyPointService.CheckDataChangeForTriggerCreationAsync(10, 1, 0, cancellationToken).ConfigureAwait(false);

            // hes configuration
            await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);
            qb.Append("select * from M_TRIG where FST=@FST");
            qb.AddParam("FST", MdmEventTriggerStatus.Error);
            errorTriggers = qb.Search<M_TRIG>();
            Assert.Empty(errorTriggers);
        }

        private WarehouseDeviceV1Service CreateWarehouseDeviceV1Service(WarehouseDeviceV1UnitOfWork uowWarehouse)
        {
            var repoWarehouseDevice = new WarehouseDeviceV1DbRepository() { UnitOfWork = uowWarehouse };
            var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = uowWarehouse };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uowWarehouse };
            var repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = uowWarehouse };

            var service = new WarehouseDeviceV1Service(repoWarehouseDevice, repoFileStorage, repoTrigger, repoHesPlugin)
            { UnitOfWork = uowWarehouse };

            return service;
        }

        private TerranovaHesIntegrationV1Service CreateHesIntegrationV1Service(WarehouseDeviceV1UnitOfWork uowWarehouse, IHesFactoryV1 hesFactory)
        {
            var repoComanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uowWarehouse };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uowWarehouse };
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uowWarehouse };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uowWarehouse };
            var service = new TerranovaHesIntegrationV1Service(repoTrigger, repoComanySettings, repoPlugins, repoCompanies, hesFactory)
            { UnitOfWork = uowWarehouse };

            return service;
        }

        private DeviceCommunicationPeriodV1Service CreateDeviceCommunicationV1Service(IMdmUnitOfWork uow)
        {
            var repository = new DeviceCommunicationPeriodInfoV1DBRepository() { UnitOfWork = uow };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
            var repoWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
            var repoCommunicationStatistic = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };

            var service = new DeviceCommunicationPeriodV1Service(repository, repoTrigger, repoWarehouse, repoCommunicationStatistic) { UnitOfWork = uow };

            return service;
        }

        private void CheckClockSyncInTriggerHistory(ITrnUnitOfWork uow, string triggerAction, bool expectedDisableClockSync)
        {
            var qb = uow.CreateQueryBuilder();
            qb.AppendSelectQuery<M_TRIGH>();
            qb.AddFilterClause(new TrnStringFilter(triggerAction), "TACT");
            var triggers = qb.Search<M_TRIGH>();

            var qb2 = uow.CreateQueryBuilder();
            qb2.AppendSelectQuery<M_TRIG>();
            var triggers2 = qb2.Search<M_TRIG>();
            var msg = "";
            foreach (var tr2 in triggers2) msg += $"FST: {tr2.FST} - FSTD: {tr2.FSTD}";
            Assert.True(triggers.Count == 1, msg);

            Assert.Single(triggers);

            var trigger = triggers[0];
            InternalWarehouseDeviceForTammSynchronizationV1 syncInfo = trigger.DAT.DeserializeJson<InternalWarehouseDeviceForTammSynchronizationV1>(uow.Context);
            Assert.Equal(expectedDisableClockSync, syncInfo.DisableClockSynchronization);
        }

        private static void ConfigureModule(IMdmUnitOfWork uow, string idn, bool enabled)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            qb.Append($"insert into CFGNEG (IDN, PARAM, VALPARAM) values (@IDN, @PARAM, @VALPARAM)");
            qb.AddParam("IDN", idn);
            qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);
            qb.AddParam("VALPARAM", enabled ? "X" : string.Empty);
            int affectedRows = qb.Execute();
            Assert.Equal(1, affectedRows);
        }
    }

    public class HesDeviceV1TerranovaRepositorySyncroClockMockChecker : HesDeviceV1TerranovaRepositoryMock
    {
        public HesDeviceV1TerranovaRepositorySyncroClockMockChecker(string remoteAddress, IMdmUnitOfWork uow, bool generateError) : base(remoteAddress, uow, generateError)
        {
        }

        public Func<CreaPDR2Request, bool> CreateRequestChecker { get; set; }
        public Func<AggiornaDatiPDR2Request, bool> UpdateRequestChecker { get; set; }

        public override CreaPDR2Response InvokeCreaPDR(CreaPDR2Request request)
        {
            if (CreateRequestChecker != null)
            {
                Assert.True(CreateRequestChecker(request));
            }

            return new CreaPDR2Response(Guid.NewGuid(), null, null);
        }

        public override AggiornaDatiPDR2Response InvokeAggiornaDatiPDR(AggiornaDatiPDR2Request request)
        {
            if (UpdateRequestChecker != null)
            {
                Assert.True(UpdateRequestChecker(request));
            }

            return new AggiornaDatiPDR2Response(true, null, null);
        }
    }

    public class HesDeviceV1TerranovaRepositoryMockChecker : HesDeviceV1TerranovaRepositoryMock
    {
        public HesDeviceV1TerranovaRepositoryMockChecker(string remoteAddress, IMdmUnitOfWork uow, bool generateError) : base(remoteAddress, uow, generateError)
        {
        }

        public Func<CreaPDR2Request, bool> CreateRequestChecker { get; set; }
        public Func<AggiornaDatiPDR2Request, bool> UpdateRequestChecker { get; set; }

        public override CreaPDR2Response InvokeCreaPDR(CreaPDR2Request request)
        {
            if (CreateRequestChecker != null)
            {
                Assert.True(CreateRequestChecker(request));
            }

            return new CreaPDR2Response(Guid.NewGuid(), null, null);
        }

        public override AggiornaDatiPDR2Response InvokeAggiornaDatiPDR(AggiornaDatiPDR2Request request)
        {
            if (UpdateRequestChecker != null)
            {
                Assert.True(UpdateRequestChecker(request));
            }

            return new AggiornaDatiPDR2Response(true, null, null);
        }
    }

    public class HesDeviceV1TerranovaRepositoryPhysicalAddrMockChecker : HesDeviceV1TerranovaRepositoryMock
    {
        public HesDeviceV1TerranovaRepositoryPhysicalAddrMockChecker(string remoteAddress, IMdmUnitOfWork uow, bool generateError, bool checkDaylightSavingTime = false) : base(remoteAddress, uow, generateError)
        {
            _checkDaylightSavingTime = checkDaylightSavingTime;
        }

        private bool _checkDaylightSavingTime;

        public int? ExpectedPhysicalAddress { get; set; }
        public TrnDaylightSavingTime ExpectedDaylightSavingTime { get; set; }

        public override AggiornaDatiPDR2Response InvokeAggiornaDatiPDR(AggiornaDatiPDR2Request request)
        {
            if (_generateError)
            {
                return new AggiornaDatiPDR2Response(false, "Test error message", null);
            }

            Assert.Equal(ExpectedPhysicalAddress, request.PhysicalAddress);

            if (_checkDaylightSavingTime)
            {
                Assert.Equal(ExpectedDaylightSavingTime.GetDbValue(), request.dst);
            }

            return new AggiornaDatiPDR2Response(true, null, null);
        }

        public override CreaPDR2Response InvokeCreaPDR(CreaPDR2Request request)
        {
            if (_checkDaylightSavingTime)
            {
                Assert.True((ExpectedDaylightSavingTime == TrnDaylightSavingTime.Disabled && request.DST == DSTValue.Disabled) ||
                    (ExpectedDaylightSavingTime == TrnDaylightSavingTime.Europe && request.DST == DSTValue.Europe));
            }
            return new CreaPDR2Response() { CreaPDR2Result = Guid.NewGuid() };
        }
        public override HesProtocolCodesUpdateOutcomeV1 SaveHesProtocolCodes(string disco, IEnumerable<string> protocolCodes)
        {
            throw new NotImplementedException("This mock should only be used to test the masterfile update");
        }

        public override DeletePDRResponse InvokeDeletePDR(DeletePDRRequest request)
        {
            throw new NotImplementedException("This mock should only be used to test the masterfile update");
        }
    }
}
