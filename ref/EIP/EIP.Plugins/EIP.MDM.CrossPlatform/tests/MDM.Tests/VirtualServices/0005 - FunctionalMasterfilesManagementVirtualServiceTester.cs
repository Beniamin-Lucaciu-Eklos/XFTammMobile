using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.FORN;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_UTEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UP;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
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
using static Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator.MdmWorkforceSynchronizationEnums;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class FunctionalMasterfilesManagementVirtualServiceTester : MdmNonParallelTester
    {
        [Theory(DisplayName = "0005 - #1: new warehouse device, Hes Protocol code ENEL_% => 1 trigger [DEVC-HC]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronization1Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "MSE", "M_MSEEX", "MMU", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = null;
                        var mse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MSE));

                        CheckWarehouseDeviceExpectedSynchronizationData(uow, sampleMse.IDN, sampleMse.KSE, null, "ENEL_2G_GETIS", null);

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

        [Theory(DisplayName = "0005 - #2: new warehouse device, Hes Protocol code SIEMENS (NOT ENEL_%) => 2 triggers [DEVC-HC], [DEVC-HI]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronization2Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceCreate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MSE));

                        CheckWarehouseDeviceExpectedSynchronizationData(uow, sampleMse.IDN, sampleMse.KSE, sampleMse.IDTLT, "SIEMENS", false);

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

        [Theory(DisplayName = "0005 - #3: existing warehouse device with Hes protocol ENEL_%, change to SIEMENS (NOT ENEL_%) => 2 triggers [DEVC-HC], [DEVC-HI]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronization3Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMSEEXLastUpdate(sampleMse, uow);

                        mse.PRT = "02"; //SIEMENS
                        MSEDB.Update(mse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceCreate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MSE));

                        CheckWarehouseDeviceExpectedSynchronizationData(uow, sampleMse.IDN, sampleMse.KSE, sampleMse.IDTLT, "SIEMENS", false);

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

        [Theory(DisplayName = "0005 - #4: existing warehouse device with Hes protocol ENEL_%, change remote reading ID => no triggers/ENLHMFDEVUPD")]
        [InlineData(false)]
        [InlineData(true)]
        public async Task TestWarehouseDevicesSynchronization4Async(bool enableEnelTriggers)
        {
            try
            {
                var context = TestContext;
                CancellationToken cancellationToken = new CancellationTokenSource().Token;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        //MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        var enabledTriggers = new List<string>()
                            {
                                MdmEventTriggerAction.HesConfiguration
                            };
                        if (enableEnelTriggers)
                        {
                            enabledTriggers.Add(MdmEventTriggerAction.EnelMasterfileDeviceCreate);
                            enabledTriggers.Add(MdmEventTriggerAction.EnelMasterfileDeviceUpdate);
                        }
                        else
                        {
                            enabledTriggers.Add(MdmEventTriggerAction.TrnMasterfilesDeviceCreate);
                            enabledTriggers.Add(MdmEventTriggerAction.TrnMasterfilesDeviceUpdate);
                        }
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN, enabledTriggers: enabledTriggers);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        sampleMse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMSEEXLastUpdate(sampleMse, uow);

                        var newIDTLT = "LGZ95143052";
                        sampleMse.IDTLT = newIDTLT;
                        MSEDB.Update(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        if (enableEnelTriggers)
                        {
                            var expectedTriggers = new List<KeyValuePair<string, string>>()
                            {
                                new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.EnelMasterfileDeviceUpdate),
                            };
                            SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        }
                        else
                            SampleStorage.Triggers.CheckExpectedTriggers(uow, null);

                        CheckWarehouseDeviceExpectedSynchronizationData(uow, sampleMse.IDN, sampleMse.KSE, newIDTLT, "ENEL_2G_GETIS", null);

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

        [Theory(DisplayName = "0005 - #5: existing warehouse device with Hes Protocol code SIEMENS (NOT ENEL_%), change remote reading ID => trigger [DEVC-HU]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronization5Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        sampleMse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMSEEXLastUpdate(sampleMse, uow);

                        var newIDTLT = "LGZ95143052";
                        sampleMse.IDTLT = newIDTLT;
                        MSEDB.Update(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MSE));

                        CheckWarehouseDeviceExpectedSynchronizationData(uow, sampleMse.IDN, sampleMse.KSE, newIDTLT, "SIEMENS", false);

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

        [Theory(DisplayName = "0005 - #6: new warehouse device with NO Hes Protocol code set => no triggers"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronization6Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG");
                        SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, SampleORM.SampleIDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, SampleORM.SampleIDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = null;
                        var mse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, null);

                        // no M_MSEEX to be generated, no check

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

        [Theory(DisplayName = "0005 - #7: install device with Hes Protocol code SIEMENS (NOT ENEL_%)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization7Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; // SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        MMUDB.Create(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.SupplyPointChange, MdmEventTriggerAction.ExtMasterfileSupplyPointCreate),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceCreate),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.TrnMasterfilesDeviceInstallation),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(UTE), nameof(MSE), nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #8: install device with Hes Protocol code ENEL_%/")]
        [InlineData(false)]
        [InlineData(true)]
        public async Task TestSupplyPointMeterSynchronization8Async(bool triggerEnabled)
        {
            try
            {
                var context = TestContext;
                CancellationToken cancellationToken = new CancellationTokenSource().Token;
                using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG", "M_SCFG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var enabledDeviceTriggers = new List<string>()
                            {
                                MdmEventTriggerAction.TrnMasterfilesDeviceCreate,
                                MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                MdmEventTriggerAction.TrnHesProtocolCodesUpdate,
                            };
                        var enabledSupplyPointTriggers = new List<string>()
                        {
                        };
                        var enabledSupplyPointDeviceTriggers = new List<string>()
                            {
                                MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                                MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                MdmEventTriggerAction.TrnMasterfilesDeviceRemove,
                                MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute,
                            };
                        if (triggerEnabled)
                        {
                            enabledDeviceTriggers.Add(MdmEventTriggerAction.HesConfiguration);
                            enabledDeviceTriggers.Add(MdmEventTriggerAction.EnelMasterfileDeviceCreate);
                            enabledDeviceTriggers.Add(MdmEventTriggerAction.EnelMasterfileDeviceUpdate);

                            enabledSupplyPointTriggers.Add(MdmEventTriggerAction.ExtMasterfileSupplyPointCreate);

                            enabledSupplyPointDeviceTriggers.Add(MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation);
                            enabledSupplyPointDeviceTriggers.Add(MdmEventTriggerAction.DailyDeviceCommunication);
                            enabledSupplyPointDeviceTriggers.Add(MdmEventTriggerAction.AlarmDeviceInstallation);
                        }
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric }, true, false, false, enabledTriggers: enabledDeviceTriggers);
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN,
                            enabledSupplyPointTriggers, enabledSupplyPointDeviceTriggers);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        MMUDB.Create(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "ENEL_2G_GETIS");

                        if (triggerEnabled)
                        {
                            var expectedTriggers = new List<KeyValuePair<string, string>>()
                            {
                                new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                                new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.EnelMasterfileDeviceCreate),
                                new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.DailyDeviceCommunication),
                                new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceInstallation),
                                new KeyValuePair<string, string>(MdmEventTriggerType.SupplyPointChange, MdmEventTriggerAction.ExtMasterfileSupplyPointCreate),
                                new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.AlarmDeviceInstallation),
                            };
                            SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        }
                        else
                            SampleStorage.Triggers.CheckExpectedTriggers(uow, null);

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

        [Theory(DisplayName = "0005 - #9: change installation date of device with Hes Protocol code SIEMENS (NOT ENEL_%)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization9Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        sampleMmu.DMON = new DateTime(2022, 1, 26);
                        MMUDB.Update(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.DailyDeviceCommunication),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #10: change brand of installed device with Hes Protocol code SIEMENS (NOT ENEL_%) => no triggers"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization10Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu.MAM = "SIEMENS";
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        sampleMmu.MAM = "SIEMENSCHANGED";
                        MMUDB.Update(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, null);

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

        [Theory(DisplayName = "0005 - #11: change IP Address of installed device with Hes Protocol code SIEMENS (NOT ENEL_%)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization11Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentIpAddress = "124.32.55.67";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, currentIpAddress, null, null, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        var newIpAddress = "9.12.167.8";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, newIpAddress, null, null, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, newIpAddress, null, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #12: change Removal date of installed device with Hes Protocol code SIEMENS (NOT ENEL_%)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization12Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        sampleMmu.DMOF = new DateTime(2022, 2, 26);
                        MMUDB.Update(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.TrnMasterfilesDeviceRemove),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.AlarmDeviceRemoval),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #13: existing warehouse device with Hes protocol SIEMENS (NOT ENEL_%), change to ENEL_% => trigger [DEVC-MDMDEVHESCFG] e [DEVC-ENLHMFDEVCRE]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDeviceSynchronization13Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "M_MSEEX", "MSE", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMSEEXLastUpdate(sampleMse, uow);

                        mse.PRT = "11"; //ENEL_2G_GETIS
                        MSEDB.Update(mse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.EnelMasterfileDeviceCreate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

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

        [Theory(DisplayName = "0005 - #14: existing warehouse device with Hes protocol SIEMENS (NOT ENEL_%), change to ISKRA_IEC62056 (NOT ENEL_%) => trigger [DEVC-TRNHDEVUPD]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDeviceSynchronization14Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMSEEXLastUpdate(sampleMse, uow);

                        mse.PRT = "03"; //ISKRA_IEC62056
                        MSEDB.Update(mse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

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

        [Theory(DisplayName = "0005 - #15: change IP Port of installed device with Hes Protocol code SIEMENS (NOT ENEL_%) => 1 trigger [DEVC-TRNHDEVUPD]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization15Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentIpAddress = "124.32.55.67";
                        var currentIpPort = "80";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, currentIpAddress, currentIpPort, null, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        var newIpPort = "443";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, newIpPort, null, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, currentIpAddress, newIpPort, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #16: change Primary phone of installed device with Hes Protocol code SIEMENS (NOT ENEL_%) => 1 trigger [DEVC-TRNHDEVUP]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization16Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentPrimaryPhoneNumber = "334455";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, null, currentPrimaryPhoneNumber, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        var newPrimaryPhoneNumber = "547765567";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, null, newPrimaryPhoneNumber, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, newPrimaryPhoneNumber, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #17: change Secondary phone of installed device with Hes Protocol code SIEMENS (NOT ENEL_%) => 1 trigger [DEVC-TRNHDEVUPD]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization17Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentSecondaryPhoneNumber = "547765567";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, currentSecondaryPhoneNumber, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        var newSecondaryPhoneNumber = "889900";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, newSecondaryPhoneNumber, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, newSecondaryPhoneNumber, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #18: change Communication mode of installed device with Hes Protocol code SIEMENS (NOT ENEL_%) => 1 trigger [DEVC-TRNHDEVUPD]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization18Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentCommunicationMode = "1";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, currentCommunicationMode, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        var newCommunicationMode = "3";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, newCommunicationMode, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, newCommunicationMode, null, null, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #19: change multiple data of installed device with Hes Protocol code SIEMENS (NOT ENEL_%) => 1 trigger [DEVC-TRNHDEVUPD]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization19Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentIpAddress = "124.32.55.67";
                        var currentIpPort = "80";
                        var currentCommunicationMode = "1";
                        var currentPrimaryPhoneNumber = "334455";
                        var currentSecondaryPhoneNumber = "556677";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, currentIpAddress, currentIpPort, currentCommunicationMode, currentPrimaryPhoneNumber, currentSecondaryPhoneNumber, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        var newIpAddress = "124.32.55.68";
                        var newIpPort = "81";
                        var newCommunicationMode = "3";
                        var newPrimaryPhoneNumber = "3344556";
                        var newSecondaryPhoneNumber = "5566778";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, newIpAddress, newIpPort, newCommunicationMode, newPrimaryPhoneNumber, newSecondaryPhoneNumber, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, newIpAddress, newIpPort, newCommunicationMode, newPrimaryPhoneNumber, newSecondaryPhoneNumber, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #20: new warehouse device, Hes Protocol code SIEMENS (NOT ENEL_%), no remote reading Id => 1 trigger [DEVC-DEVHESCFG]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronization20Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        var mse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckWarehouseDeviceExpectedSynchronizationData(uow, sampleMse.IDN, sampleMse.KSE, sampleMse.IDTLT, "SIEMENS", false);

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

        [Theory(DisplayName = "0005 - #21: change Communication mode of installed device with Hes protocol ENEL_% => [INS-ENLHSUDEVUPD]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization21Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentCommunicationMode = "1";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, currentCommunicationMode, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        sampleMmu.DMON = new DateTime(2022, 1, 26);
                        MMUDB.Update(sampleMmu, uow);

                        var newCommunicationMode = "3";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, newCommunicationMode, null, null, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceUpdate),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.DailyDeviceCommunication),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, newCommunicationMode, null, null, sampleMmu.DMON, sampleMmu.DMOF, "ENEL_2G_GETIS");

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

        [Theory(DisplayName = "0005 - #22: install device with Hes Protocol code SIEMENS (NOT ENEL_%) on interconnection point (MPRN of Exchange and Output) => => 2 triggers [INS-DC], [INS-HU]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization22Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; // SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange, uow);
                        var sampleUteOfExchange = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, "S_IT005E00155205", kpp), uow);
                        var sampleMmuOfExchange = SampleORM.BuildSampleMMU(sampleUteOfExchange, sampleMse, uow.Context);
                        sampleMmuOfExchange.DMON = new DateTime(2022, 1, 25);
                        MMUDB.Create(sampleMmuOfExchange, uow);

                        kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                        var sampleUteOfOutput = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, "IT005E00155205", kpp), uow);
                        var sampleMmuOfOutput = SampleORM.BuildSampleMMU(sampleUteOfOutput, sampleMse, uow.Context);
                        sampleMmuOfOutput.DMON = new DateTime(2022, 1, 25);
                        MMUDB.Create(sampleMmuOfOutput, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.HesConfiguration),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceCreate),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.TrnMasterfilesDeviceInstallation),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.AlarmDeviceInstallation),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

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



        [Theory(DisplayName = "Existing warehouse device with Hes Protocol code SIEMENS (NOT ENEL_%), change disable clock synchronization => trigger [DEVC-HU]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronizationClockAsync(CancellationToken cancellationToken)
        {
            try
            {

                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSetting = DependencyResolverV1.GetSwSettingV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        sampleMse = MSEDB.Create(sampleMse, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMSEEXLastUpdate(sampleMse, uow);
                        UpdateMSEEXClockSynchronization(sampleMse, true, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckWarehouseDeviceExpectedSynchronizationData(uow, sampleMse.IDN, sampleMse.KSE, sampleMse.IDTLT, "SIEMENS", true);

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



        [Theory(DisplayName = "0005 - #23: Test Trigger alignment mode for create masterfile")]
        [InlineData(MdmHesMasterfilesTriggerAlignmentMode.Skip)]
        [InlineData(null)]
        [InlineData(MdmHesMasterfilesTriggerAlignmentMode.Delete)]
        [InlineData(MdmHesMasterfilesTriggerAlignmentMode.Process)]

        public async Task TestTerranovaHesMasterfileCreateTriggerAlignmentModeAsync(MdmHesMasterfilesTriggerAlignmentMode? triggerAlignmentMode)
        {
            try
            {
                CancellationToken cancellationToken = new CancellationTokenSource().Token;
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

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE", "PPR");

                        var sinfo = SINFODB.Create(sampleSinfo, uow);
                        var settingsDeviceMasterfile = TriggerDefaultSettings.CreateDefaultDeviceMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });
                        var settingsSupplyPointDevice = TriggerDefaultSettings.CreateSupplyPointMasterfilesManagementSettings(new string[] { sinfo.GetId(uowWarehouse.Encryptor) });

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryMock(url, uow, false);
                        var hesFactory = new HesDeviceFactoryV1Mock(uowWarehouse, hesDeviceV1TerranovaRepository, false);

                        var codmseAndIdtlt = TrnRandom.Next(100000, 999999).ToString();
                        var mseI = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowWarehouse.Context, sinfo.IDN, codmseAndIdtlt);
                        mseI.IDTLT = codmseAndIdtlt;
                        mseI.PRT = "01";
                        var mse = MSEDB.Create(mseI, uowWarehouse);

                        // Associate the plugin info to the device
                        M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN, false, null, null, triggerAlignmentMode.HasValue ? triggerAlignmentMode.Value : MdmHesMasterfilesTriggerAlignmentMode.Process);
                        if (!triggerAlignmentMode.HasValue)
                        {
                            //Test default
                            m_plg.CUSPARS = null;
                        }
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
                        //await hesService.ElaborateTriggerMasterfilesUpdate(10, 1, cancellationToken).ConfigureAwait(false);
                        var qb = uow.CreateQueryBuilder();
                        qb.AppendSelectQuery<M_TRIGH>();
                        var triggers = qb.Search<M_TRIGH>();
                        var trigger = triggers.FirstOrDefault(tt => tt.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceCreate);
                        if (triggerAlignmentMode.HasValue)
                        {
                            switch (triggerAlignmentMode)
                            {
                                case MdmHesMasterfilesTriggerAlignmentMode.Skip:
                                    Assert.True(trigger == null, "TriggerAlignmentMode is Skip but is elaborated");
                                    break;
                                case MdmHesMasterfilesTriggerAlignmentMode.Process:
                                    Assert.True(trigger != null && trigger.FST != MdmEventTriggerStatus.Skipped, "TriggerAlignmentMode is Process but FSKIP is false");
                                    break;
                                case MdmHesMasterfilesTriggerAlignmentMode.Delete:
                                    Assert.True(trigger != null && trigger.FST == MdmEventTriggerStatus.Skipped, "TriggerAlignmentMode is Delete but FSKIP is false");

                                    break;
                            }
                        }
                        else
                        {
                            Assert.True(trigger == null, "TriggerAlignmentMode is Skip but is elaborated");
                        }
                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, $"{ex.InnerException?.Message} - {ex.InnerException?.StackTrace}\n{ex.Message} - {ex.StackTrace}");
            }
        }

        [Theory(DisplayName = "0005 - #24: Test Trigger alignment mode for update masterfile")]
        [InlineData(MdmHesMasterfilesTriggerAlignmentMode.Skip)]
        [InlineData(null)]
        [InlineData(MdmHesMasterfilesTriggerAlignmentMode.Delete)]
        [InlineData(MdmHesMasterfilesTriggerAlignmentMode.Process)]
        public async Task TestTerranovaHesMasterfilesUpdateTriggerAlignmentModeAsync(MdmHesMasterfilesTriggerAlignmentMode? triggerAlignmentMode)
        {
            try
            {
                CancellationToken cancellationToken = new CancellationTokenSource().Token;
                string url = "http://mockedUrl";
                string urlkws = "http://mockedKwsUrl";
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "M_MMUEX", "MMU", "MSE", "UTE", "M_TRIG", "M_TRIGH", "M_PLG", "M_PLGMSE", "PPR");
                        var tmz = TrnTimeZone.CentralEuropeStandardTime;
                        SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn: "ZZZZ");

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sampleSinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sampleSinfo.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric }, false, true, true);

                        sampleSinfo.TMZ = tmz;
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        var sinfo = SINFODB.Create(sampleSinfo, uow);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        // Associate the plugin info to the device

                        M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlkws, uowWarehouse.Context, sinfo.IDN, false, null, null, triggerAlignmentMode.HasValue ? triggerAlignmentMode.Value : MdmHesMasterfilesTriggerAlignmentMode.Process);
                        if (!triggerAlignmentMode.HasValue)
                        {
                            //Test default
                            m_plg.CUSPARS = null;
                        }

                        M_PLG m_plgCreated = M_PLGDB.Create(m_plg, uowWarehouse);
                        M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plgCreated, sinfo.IDN, mse.KSE);
                        M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uowWarehouse);
                        m_plgmse.KSE = m_plgmseCreated.KSE;

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentSecondaryPhoneNumber = "547765567";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, currentSecondaryPhoneNumber, uow);
                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var hesDeviceV1TerranovaRepository = new HesDeviceV1TerranovaRepositoryMock("http://www.fake.it", uow, false);
                        var repoComanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                        var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                        var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                        var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                        var hesDeviceFactory = new HesDeviceFactoryV1Mock(uow, hesDeviceV1TerranovaRepository, false);
                        var hesService = new TerranovaHesIntegrationV1Service(repoTrigger, repoComanySettings, repoPlugins, repoCompanies, hesDeviceFactory)
                        { UnitOfWork = uow };


                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        var qb = uow.CreateQueryBuilder();

                        var upd = DateTime.Now.AddHours(-200).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

                        qb.Append("update M_MMUEX set UPD = " + long.Parse(upd));
                        qb.Execute();
                        qb.Append("update M_UTEEX set MMUUPD = " + long.Parse(upd));
                        qb.Execute();

                        currentSecondaryPhoneNumber = "000000000";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, currentSecondaryPhoneNumber, uow);
                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        await hesService.ElaborateTriggerHesProtocolCodesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesCreateAsync(10, 1, cancellationToken).ConfigureAwait(false);
                        await hesService.ElaborateTriggerMasterfilesUpdateAsync(10, 1, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.AppendSelectQuery<M_TRIGH>();
                        var triggers = qb.Search<M_TRIGH>();
                        var trigger = triggers.FirstOrDefault(tt => tt.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceUpdate || tt.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceInstallation || tt.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceCreate);
                        if (triggerAlignmentMode.HasValue)
                        {
                            switch (triggerAlignmentMode)
                            {
                                case MdmHesMasterfilesTriggerAlignmentMode.Skip:
                                    Assert.True(trigger == null, "TriggerAlignmentMode is Skip but is elaborated");
                                    break;
                                case MdmHesMasterfilesTriggerAlignmentMode.Process:
                                    Assert.True(trigger != null && trigger.FST != MdmEventTriggerStatus.Skipped, "TriggerAlignmentMode is Process but FSKIP is true");
                                    break;
                                case MdmHesMasterfilesTriggerAlignmentMode.Delete:
                                    Assert.True(trigger != null && trigger.FST == MdmEventTriggerStatus.Skipped, "TriggerAlignmentMode is Delete but FSKIP is false");

                                    break;
                            }
                        }
                        else
                        {
                            Assert.True(trigger == null, "TriggerAlignmentMode is Skip but is elaborated");
                        }
                        inTransaction.Cancel = true;


                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Fact(DisplayName = "0005 - #25: change physical address of non-ENEL installed devices => [DEVC-HU] trigger")]
        public void TestSupplyPointMeterSynchronization25()
        {
            var cancellationToken = CancellationToken.None;
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    uow.Transactional(inTransaction =>
                    {
                        try
                        {
                            CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "UTE", "M_MSEEX", "M_TRIG");

                            var idn = "ABCZ";
                            SINFO sampleSinfo = SampleORM.BuildSampleSINFO(idn);
                            var sinfo = SINFODB.Create(sampleSinfo, uow);

                            MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                            MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                            var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn);
                            sampleMse.CODMSE = "56210532";
                            sampleMse.PRT = "02"; //SIEMENS
                            sampleMse.IDTLT = "56210532";
                            var mse = MSEDB.Create(sampleMse, uow);

                            var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                            var physicalAddr1 = 0x0001;
                            var physicalAddr2 = 0x0002;

                            // test address change installation
                            var codute1 = "0123456789100001";
                            var sampleUte1 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, codute1, kpp), uow);
                            var sampleMmu1 = SampleORM.BuildSampleMMU(sampleUte1, sampleMse, uow.Context);
                            sampleMmu1.DMON = new DateTime(2022, 1, 25);
                            sampleMmu1 = MMUDB.Create(sampleMmu1, uow);
                            var qb = uow.CreateQueryBuilder();
                            qb.Append($"update MMU set INDFIS = {physicalAddr1} where 1=1");
                            qb.AddFilterClause<MMUKEY>(sampleMmu1);
                            var affectedRecords = qb.Execute();

                            // test address not changed installation
                            var codute2 = "0123456789100002";
                            var sampleUte2 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, codute2, kpp), uow);
                            var sampleMmu2 = SampleORM.BuildSampleMMU(sampleUte2, sampleMse, uow.Context);
                            sampleMmu2.DMON = new DateTime(2022, 1, 26);
                            sampleMmu2 = MMUDB.Create(sampleMmu2, uow);
                            qb.Append($"update MMU set INDFIS = {physicalAddr1} where 1=1");
                            qb.AddFilterClause<MMUKEY>(sampleMmu2);
                            affectedRecords = qb.Execute();

                            // test address added installation
                            var codute3 = "0123456789100003";
                            var sampleUte3 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, codute3, kpp), uow);
                            var sampleMmu3 = SampleORM.BuildSampleMMU(sampleUte3, sampleMse, uow.Context);
                            sampleMmu3.DMON = new DateTime(2022, 1, 27);
                            sampleMmu3 = MMUDB.Create(sampleMmu3, uow);
                            qb.Append($"update MMU set INDFIS = NULL where 1=1");
                            qb.AddFilterClause<MMUKEY>(sampleMmu3);
                            affectedRecords = qb.Execute();

                            // test address removed installation
                            var codute4 = "0123456789100004";
                            var sampleUte4 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, codute4, kpp), uow);
                            var sampleMmu4 = SampleORM.BuildSampleMMU(sampleUte4, sampleMse, uow.Context);
                            sampleMmu4.DMON = new DateTime(2022, 1, 28);
                            sampleMmu4 = MMUDB.Create(sampleMmu4, uow);
                            qb.Append($"update MMU set INDFIS = {physicalAddr1} where 1=1");
                            qb.AddFilterClause<MMUKEY>(sampleMmu4);
                            affectedRecords = qb.Execute();

                            RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                            CleanupTriggers(uow, idn);

                            // change the address for sampleMmu1
                            qb.Append($"update MMU set INDFIS = {physicalAddr2} where 1=1");
                            qb.AddFilterClause<MMUKEY>(sampleMmu1);
                            affectedRecords = qb.Execute();
                            Assert.Equal(1, affectedRecords);
                            // do not change the address of sampleMmu2
                            // add the physical address for sampleMmu3
                            qb.Append($"update MMU set INDFIS = {physicalAddr2} where 1=1");
                            qb.AddFilterClause<MMUKEY>(sampleMmu3);
                            affectedRecords = qb.Execute();
                            Assert.Equal(1, affectedRecords);
                            // remove the address for sampleMmu4
                            qb.Append($"update MMU set INDFIS = NULL where 1=1");
                            qb.AddFilterClause<MMUKEY>(sampleMmu4);
                            affectedRecords = qb.Execute();
                            Assert.Equal(1, affectedRecords);

                            ForceMMUEXLastUpdate(sampleMmu1, uow, -100);
                            ForceUTEEXLastUpdate(sampleUte1, uow);
                            ForceMMUEXLastUpdate(sampleMmu2, uow, -100);
                            ForceUTEEXLastUpdate(sampleUte2, uow);
                            ForceMMUEXLastUpdate(sampleMmu3, uow, -100);
                            ForceUTEEXLastUpdate(sampleUte3, uow);
                            ForceMMUEXLastUpdate(sampleMmu4, uow, -100);
                            ForceUTEEXLastUpdate(sampleUte4, uow);

                            RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                            sampleMmu1 = MMUDB.Load(sampleMmu1, uow);
                            sampleMmu2 = MMUDB.Load(sampleMmu2, uow);
                            sampleMmu3 = MMUDB.Load(sampleMmu3, uow);
                            sampleMmu4 = MMUDB.Load(sampleMmu4, uow);

                            CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu1.IDN, sampleMmu1.KMU, null, null, null, null, null, sampleMmu1.DMON, sampleMmu1.DMOF, "SIEMENS", physicalAddr2);
                            CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu2.IDN, sampleMmu2.KMU, null, null, null, null, null, sampleMmu2.DMON, sampleMmu2.DMOF, "SIEMENS", physicalAddr1);
                            CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu3.IDN, sampleMmu3.KMU, null, null, null, null, null, sampleMmu3.DMON, sampleMmu3.DMOF, "SIEMENS", physicalAddr2);
                            CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu4.IDN, sampleMmu4.KMU, null, null, null, null, null, sampleMmu4.DMON, sampleMmu4.DMOF, "SIEMENS", null);

                            qb = uow.CreateQueryBuilder();
                            qb.Append($" select * from M_TRIG where IDN = '{idn}' ");
                            var mtrigs = qb.Search<M_TRIGEx>();
                            string trigsMsg = mtrigs.Select(x => $"{x.KSRC}-{x.TYPT}-{x.TACT}{x.DAT}").SafeJoin("###");

                            Assert.True(3 == mtrigs.Count, trigsMsg);

                            var filteredMtrigs = mtrigs.Where(x => x.IDN == idn && x.TYPT == MdmEventTriggerType.DeviceConfiguration && x.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceUpdate).ToList();

                            Assert.True(3 == filteredMtrigs.Count, trigsMsg);
                            var devConfigurationEvents = filteredMtrigs.Select(x =>
                            {
                                var eventTriggerForProcessing = EventTriggerV1MappingHelper.Map(x, uow.Context);
                                return eventTriggerForProcessing.AdditionalInfo.TryDeserializeJson<InternalDeviceConfigurationTriggerInfo>(uow.Context);
                            });

                            var devConfigurationEvent = devConfigurationEvents.First(x => x.InstallationDate == sampleMmu1.DMON);
                            Assert.Equal(physicalAddr1, devConfigurationEvent.OldPhysicalAddress);
                            Assert.Equal(physicalAddr2, devConfigurationEvent.PhysicalAddress);

                            devConfigurationEvent = devConfigurationEvents.First(x => x.InstallationDate == sampleMmu3.DMON);
                            Assert.Null(devConfigurationEvent.OldPhysicalAddress);
                            Assert.Equal(physicalAddr2, devConfigurationEvent.PhysicalAddress);

                            devConfigurationEvent = devConfigurationEvents.First(x => x.InstallationDate == sampleMmu4.DMON);
                            Assert.Equal(physicalAddr1, devConfigurationEvent.OldPhysicalAddress);
                            Assert.Null(devConfigurationEvent.PhysicalAddress);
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
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Fact(DisplayName = "0005 - #26: Removal and re-installation of non-ENEL device =>step 1: [REM-TRNHDEVREM] and [REM-MDMDLYCOMCAL ] triggers, step 2:  [INS-TRNHDEVUPD] and [INS-MDMDLYCOMCAL] triggers")]
        public void TestSupplyPointMeterReinstallation26()
        {
            var cancellationToken = CancellationToken.None;
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    uow.Transactional(inTransaction =>
                    {
                        try
                        {
                            CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "UTE", "M_MSEEX", "M_TRIG");

                            var idn = "ABCZ";
                            var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO(idn));

                            MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                            MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                            var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn);
                            sampleMse.CODMSE = "56210123";
                            sampleMse.PRT = "02"; //SIEMENS
                            sampleMse.IDTLT = sampleMse.CODMSE;
                            var mse = MSEDB.Create(sampleMse, uow);

                            var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                            var codute1 = "0123456789100001";
                            var sampleUte1 = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, codute1, kpp), uow);
                            var sampleMmu1 = SampleORM.BuildSampleMMU(sampleUte1, sampleMse, uow.Context);
                            sampleMmu1.DMON = new DateTime(2022, 1, 25);
                            sampleMmu1 = MMUDB.Create(sampleMmu1, uow);
                            var qb = uow.CreateQueryBuilder();

                            RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                            CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu1.IDN, sampleMmu1.KMU, null, null, null, null, null, sampleMmu1.DMON, sampleMmu1.DMOF, "SIEMENS", null);

                            CleanupTriggers(uow, idn);

                            // removal
                            sampleMmu1.DMOF = new DateTime(2022, 1, 26);
                            MMUDB.Update(sampleMmu1, uow);
                            ForceMMUEXLastUpdate(sampleMmu1, uow, -100);
                            ForceUTEEXLastUpdate(sampleUte1, uow);

                            RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                            CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu1.IDN, sampleMmu1.KMU, null, null, null, null, null, sampleMmu1.DMON, sampleMmu1.DMOF, "SIEMENS", null);

                            qb = uow.CreateQueryBuilder();
                            qb.Append($" select * from M_TRIG where IDN = '{idn}' ");
                            var mtrigs = qb.Search<M_TRIGEx>();

                            var filteredMtrigs = mtrigs.Where(x => x.IDN == idn && x.TYPT == MdmEventTriggerType.DeviceRemoval && x.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceRemove).ToList();
                            Assert.Single(filteredMtrigs);

                            filteredMtrigs = mtrigs.Where(x => x.IDN == idn && x.TYPT == MdmEventTriggerType.DeviceRemoval && x.TACT == MdmEventTriggerAction.DailyDeviceCommunication).ToList();
                            Assert.Single(filteredMtrigs);

                            filteredMtrigs = mtrigs.Where(x => x.IDN == idn && x.TYPT == MdmEventTriggerType.DeviceRemoval && x.TACT == MdmEventTriggerAction.AlarmDeviceRemoval).ToList();
                            Assert.Single(filteredMtrigs);

                            CleanupTriggers(uow, idn);

                            // re-installation
                            sampleMmu1.DMOF = DateTime.MaxValue;
                            MMUDB.Update(sampleMmu1, uow);
                            ForceMMUEXLastUpdate(sampleMmu1, uow, -100);
                            ForceUTEEXLastUpdate(sampleUte1, uow);

                            RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                            CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu1.IDN, sampleMmu1.KMU, null, null, null, null, null, sampleMmu1.DMON, sampleMmu1.DMOF, "SIEMENS", null);

                            qb = uow.CreateQueryBuilder();
                            qb.Append($" select * from M_TRIG where IDN = '{idn}' ");
                            mtrigs = qb.Search<M_TRIGEx>();

                            filteredMtrigs = mtrigs.Where(x => x.IDN == idn && x.TYPT == MdmEventTriggerType.DeviceInstallation && x.TACT == MdmEventTriggerAction.TrnMasterfilesDeviceUpdate).ToList();
                            Assert.Single(filteredMtrigs);

                            filteredMtrigs = mtrigs.Where(x => x.IDN == idn && x.TYPT == MdmEventTriggerType.DeviceInstallation && x.TACT == MdmEventTriggerAction.DailyDeviceCommunication).ToList();
                            Assert.Single(filteredMtrigs);

                            filteredMtrigs = mtrigs.Where(x => x.IDN == idn && x.TYPT == MdmEventTriggerType.DeviceInstallation && x.TACT == MdmEventTriggerAction.AlarmDeviceInstallation).ToList();
                            Assert.Single(filteredMtrigs);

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
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0005 - #27: change multiple data of installed device, including changing the activation date, with Hes Protocol code SIEMENS (NOT ENEL_%) => 2 triggers [INS-HU], [INS-DC]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization27Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        var currentIpAddress = "124.32.55.67";
                        var currentIpPort = "80";
                        var currentCommunicationMode = "1";
                        var currentPrimaryPhoneNumber = "334455";
                        var currentSecondaryPhoneNumber = "556677";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, currentIpAddress, currentIpPort, currentCommunicationMode, currentPrimaryPhoneNumber, currentSecondaryPhoneNumber, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        sampleMmu.DMON = new DateTime(2022, 1, 26);
                        MMUDB.Update(sampleMmu, uow);

                        var newIpAddress = "124.32.55.68";
                        var newIpPort = "81";
                        var newCommunicationMode = "3";
                        var newPrimaryPhoneNumber = "3344556";
                        var newSecondaryPhoneNumber = "5566778";
                        ChangeMMUData(sampleMmu.IDN, sampleMmu.KMU, newIpAddress, newIpPort, newCommunicationMode, newPrimaryPhoneNumber, newSecondaryPhoneNumber, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.TrnMasterfilesDeviceUpdate),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.DailyDeviceCommunication),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, newIpAddress, newIpPort, newCommunicationMode, newPrimaryPhoneNumber, newSecondaryPhoneNumber, sampleMmu.DMON, sampleMmu.DMOF, "SIEMENS");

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

        [Theory(DisplayName = "0005 - #28: Synchronize workforce operator data"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWorkforceOperatorSynchronization28Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG", "FORN", "M_FORNEX", "W8UP");
                        string idn1 = "XXX1";
                        var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                        var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var enabledTriggers1 = new List<string>() {
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                        };

                        MasterfilesManagementTestHelper.ConfigureOperatorTriggers(uow, idn1, enabledTriggers1, true);

                        // Create
                        var ops = CreateOPData(idn1, 100, uow);
                        var nUos = 10;
                        var uos = CreateUOData(idn1, nUos, uow);
                        var ups = CreateUPData(ops, uos.Select(e => e.KUO).ToList(), uow);

                        qb.Append($" update M_FORNEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        var triggers = qb.Search<M_TRIG>();

                        Assert.Equal(100, triggers.Count);
                        Assert.Equal(100, triggers.Where(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperatorChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate).Count());

                        CleanUpDbTables(uow, "M_TRIG");

                        // Modify description
                        string newDescr = "New Descr";
                        qb.Append($"update forn set RAG = '{newDescr}' where IDN = '{idn1}' and KFO = '{50}'");
                        var affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append($" update M_FORNEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        triggers = qb.Search<M_TRIG>();
                        Assert.Single(triggers);
                        var trigger = triggers.Single(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperatorChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate);
                        Assert.Equal(idn1, trigger.IDN);
                        Assert.Equal("50", trigger.KSRC);
                        Assert.Equal("FORN", trigger.TSRC);
                        Assert.Equal(MdmEventTriggerStatus.New, trigger.FST);
                        Assert.Equal(string.Empty, trigger.FSTD);
                        var trigInfo = trigger.DAT.DeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(uow.Context);
                        Assert.Equal(newDescr, trigInfo.Description);
                        Assert.Equal("Operator-50", trigInfo.OldDescription);
                        Assert.Single(trigInfo.OperationalUnits);
                        var ouId = (new W8UOKEY() { IDN = idn1, KUO = $"{50 % nUos}" }.GetId(uow.Encryptor));
                        Assert.Equal(ouId, trigInfo.OperationalUnits.First().Id);

                        CleanUpDbTables(uow, "M_TRIG");

                        // Add operational unit
                        qb.Append($@"insert into W8UP (IDN, KUO, KOP) VALUES ('{idn1}', '{"3"}', '{"75"}')");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append($" update M_FORNEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        triggers = qb.Search<M_TRIG>();
                        Assert.Single(triggers);
                        trigger = triggers.Single(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperatorChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate);
                        Assert.Equal(idn1, trigger.IDN);
                        Assert.Equal("75", trigger.KSRC);
                        Assert.Equal("FORN", trigger.TSRC);
                        Assert.Equal(MdmEventTriggerStatus.New, trigger.FST);
                        Assert.Equal(string.Empty, trigger.FSTD);
                        trigInfo = trigger.DAT.DeserializeJson<InternalWorkforceOperatorUpdateTriggerInfo>(uow.Context);
                        Assert.Equal(2, trigInfo.OperationalUnits.Count);
                        var uoKey1 = W8UOKEY.FromId<W8UOKEY>(trigInfo.OperationalUnits.ElementAt(0).Id, uow.Encryptor);
                        var uoKey2 = W8UOKEY.FromId<W8UOKEY>(trigInfo.OperationalUnits.ElementAt(1).Id, uow.Encryptor);
                        var expUo1 = $"{3 % nUos}";
                        var expUO2 = $"{75 % nUos}";
                        Assert.True(uoKey1.IDN == idn1 && uoKey2.IDN == idn1);
                        Assert.True((uoKey1.KUO == expUo1 && uoKey2.KUO == expUO2) || (uoKey2.KUO == expUo1 && uoKey1.KUO == expUO2));
                        Assert.Equal(trigInfo.ExternalId, trigger.IDN + trigger.KSRC);
                        var fornKey = FORNKEY.FromId<FORNKEY>(trigInfo.Id, uow.Encryptor);
                        Assert.Equal(idn1, fornKey.IDN);
                        Assert.Equal("75", fornKey.KFO);
                        Assert.Single(trigInfo.OldOperationalUnits);
                        uoKey1 = W8UOKEY.FromId<W8UOKEY>(trigInfo.OldOperationalUnits.ElementAt(0).Id, uow.Encryptor);
                        expUo1 = $"{75 % nUos}";
                        Assert.Equal(expUo1, uoKey1.KUO);

                        CleanUpDbTables(uow, "M_TRIG");

                        // Delete
                        qb.Append($"delete from FORN where idn = '{idn1}' and kfo = '{25}'");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append($" update M_FORNEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        triggers = qb.Search<M_TRIG>();
                        Assert.Single(triggers);
                        trigger = triggers.Single(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperatorChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete);
                        Assert.Equal(idn1, trigger.IDN);
                        Assert.Equal("25", trigger.KSRC);
                        Assert.Equal("FORN", trigger.TSRC);
                        Assert.Equal(MdmEventTriggerStatus.New, trigger.FST);
                        Assert.Equal(string.Empty, trigger.FSTD);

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

        [Theory(DisplayName = "0005 - #29: Synchronize workforce operational unit data"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWorkforceOperationalUnitSynchronization29Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "SINFOH", "CFGNEG", "M_SCFG", "W8UO", "M_W8UOEX", "M_TRIG", "FORN", "M_FORNEX", "W8UP");
                        string idn1 = "XXX1";
                        var companyId1 = new SINFOKEY { IDN = idn1 }.GetId(uow.Context.Encryptor);
                        var company1 = SampleDto.CreateSampleCompany(idn1, uow);

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                        var enabledTriggers1 = new List<string>() {
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate,
                            MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate,
                        };

                        MasterfilesManagementTestHelper.ConfigureOperationalUnitTriggers(uow, idn1, enabledTriggers1, MdmSwSettingConstants.ParamCodeForMasterfileManagementOperationalUnit, true);

                        // Create
                        var uos = CreateUOData(idn1, 10, uow);

                        qb.Append($" update M_W8UOEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        var triggers = qb.Search<M_TRIG>();

                        Assert.Equal(10, triggers.Count);
                        Assert.Equal(10, triggers.Where(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperationalUnitChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate).Count());

                        CleanUpDbTables(uow, "M_TRIG");

                        // Modify description
                        string newDescr = "New Descr";
                        qb.Append($"update w8uo set RAG = '{newDescr}' where IDN = '{idn1}' and KUO = '{5}'");
                        var affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append($" update M_W8UOEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        triggers = qb.Search<M_TRIG>();
                        Assert.Single(triggers);
                        var trigger = triggers.Single(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperationalUnitChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate);
                        Assert.Equal(idn1, trigger.IDN);
                        Assert.Equal("5", trigger.KSRC);
                        Assert.Equal("W8UO", trigger.TSRC);
                        Assert.Equal(MdmEventTriggerStatus.New, trigger.FST);
                        Assert.Equal(string.Empty, trigger.FSTD);
                        var trigInfo = trigger.DAT.DeserializeJson<InternalWorkforceOperationalUnitUpdateTriggerInfo>(uow.Context);
                        Assert.Equal(newDescr, trigInfo.Description);
                        Assert.Equal(WorkForceOperationalUnitKind.Internal, trigInfo.Kind);

                        CleanUpDbTables(uow, "M_TRIG");

                        // Change kind
                        qb.Append($@"update W8UO set KFO = 'ext' where idn='{idn1}' and kuo='{2}' ");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append($" update M_W8UOEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        triggers = qb.Search<M_TRIG>();
                        Assert.Single(triggers);
                        trigger = triggers.Single(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperationalUnitChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate);
                        Assert.Equal(idn1, trigger.IDN);
                        Assert.Equal("2", trigger.KSRC);
                        Assert.Equal("W8UO", trigger.TSRC);
                        Assert.Equal(MdmEventTriggerStatus.New, trigger.FST);
                        Assert.Equal(string.Empty, trigger.FSTD);
                        trigInfo = trigger.DAT.DeserializeJson<InternalWorkforceOperationalUnitUpdateTriggerInfo>(uow.Context);
                        Assert.Equal(WorkForceOperationalUnitKind.External, trigInfo.Kind);

                        CleanUpDbTables(uow, "M_TRIG");

                        // Delete
                        qb.Append($"delete from W8UO where idn = '{idn1}' and kuo = '{8}'");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append($" update M_W8UOEX set UPD = {long.Parse(DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss"))} where IDN = '{idn1}' ");
                        qb.Execute();

                        RunWorkforceSynchronizationTask(uow, cancellationToken);

                        qb.AppendSelectQuery<M_TRIG>();
                        triggers = qb.Search<M_TRIG>();
                        Assert.Single(triggers);
                        trigger = triggers.Single(tr => tr.TYPT == MdmEventTriggerType.WorkforceOperationalUnitChange && tr.TACT == MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete);
                        Assert.Equal(idn1, trigger.IDN);
                        Assert.Equal("8", trigger.KSRC);
                        Assert.Equal("W8UO", trigger.TSRC);
                        Assert.Equal(MdmEventTriggerStatus.New, trigger.FST);
                        Assert.Equal(string.Empty, trigger.FSTD);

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


        [Theory(DisplayName = "0005 - #30: Syncronize Supplypoint"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointSynchronization30Async(CancellationToken cancellationToken)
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
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG", "M_UTEEX", "NTUTE");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        var sinfo2 = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO("YYYY", "YYYY", "YYYY"));

                        var kpp = CreateSamplePPR(SampleORM.SampleIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                        var kpp2 = CreateSamplePPR(SampleORM.SampleIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasure, uow);

                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, SampleORM.SampleCODUTE, kpp);
                        sampleUte.NCN = 1;
                        sampleUte.NCA = "A";
                        sampleUte.KCOM = "0001";
                        sampleUte.KST = "0001";
                        sampleUte = UTEDB.Create(sampleUte, uow);

                        var qb = uow.CreateQueryBuilder();

                        var kob = "kob1";
                        qb.Append($"insert into NTUTE (IDN, KUT, KOB, DTIN, DTEN) VALUES ('{sampleUte.IDN}', '{sampleUte.KUT}', '{kob}', '20101010', '20501010')");
                        qb.Execute();

                        var oldLineExternalId = "abcdefg123456";
                        qb.Append($"insert into NTOBJ (IDN, KOB, KS, TOB, CODOBJ) VALUES ('{sampleUte.IDN}', '{kob}', '{MdmServiceKind.Electric.GetDbValue()}', 'CB', '{oldLineExternalId}')");
                        qb.Execute();

                        qb.Append($"insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS)VALUES ('{SampleORM.SampleIDN}','GRP','{sampleUte.KUT}','00000000','99999999','VASTEST')");
                        qb.Execute();

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"insert into STE (IDN, KST, KCOM, ZON, DST )
                                            VALUES 
                                        ('{SampleORM.SampleIDN}','0001','0001','0', 'Street1'),
                                        ('{SampleORM.SampleIDN}','0002','0001','0', 'Street2'),
                                        ('{SampleORM.SampleIDN}','0003','0002','0', 'Street3')
                                    ");
                        qb.Execute();

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"insert into CSE (IDN, KCOM, CISTAT, DCOM, KPRO, DPRO, SPRO,KREG, DREG)
                                            VALUES 
                                        ('{SampleORM.SampleIDN}','0001','C0001','Com1','A','B','C','D','E'),
                                        ('{SampleORM.SampleIDN}','0002','C0002','Com2','A','B','C','D','E')
                                        
                                    ");
                        qb.Execute();

                        //1) ------- No configuration
                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_UTEEX where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}' ");
                        var count = qb.Search<M_UTEEX>().Count();
                        Assert.True(count == 0);

                        //2) -------Service Electric non enabled
                        var sinfoTmp = sinfo.GetId(uow.Encryptor);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric }, false, false, false);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_UTEEX where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}' ");
                        count = qb.Search<M_UTEEX>().Count();
                        Assert.True(count == 0);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        count = qb.Search<M_TRIG>().Count();
                        Assert.True(count == 0);

                        //3) -------Service Electric enabled with no trigger
                        CleanUpDbTables(uow, "M_SCFG");
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN, new List<MdmServiceKind>() { MdmServiceKind.Electric }, true, false, false, true);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_UTEEX where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}' ");
                        count = qb.Search<M_UTEEX>().Count();
                        Assert.True(count == 1);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        count = qb.Search<M_TRIG>().Count();
                        Assert.True(count == 0);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"delete from M_UTEEX ");
                        qb.Execute();

                        //4) -------Test Trigger Creation
                        CleanUpDbTables(uow, "M_SCFG");
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN, null, false, false, false);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo2.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo2.IDN, null, false, false, false);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select top 1 * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        var mtrig = qb.QuerySingle<M_TRIG>();
                        var info = mtrig.DAT.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);
                        Assert.Equal(MdmEventTriggerType.SupplyPointChange, mtrig.TYPT);
                        Assert.Equal("UTE", mtrig.TSRC);
                        Assert.Equal(MdmEventTriggerAction.ExtMasterfileSupplyPointCreate, mtrig.TACT);
                        Assert.Equal(SampleORM.SampleCODUTE, info.Code);
                        Assert.Null(info.OldCode);
                        Assert.Equal(sampleUte.GetId(uow.Encryptor), info.Id);
                        Assert.Equal("Com1", info.Municipality);
                        Assert.Null(info.OldMunicipality);
                        Assert.Equal("Street1", info.Street);
                        Assert.Null(info.OldStreet);
                        Assert.Equal(sampleUte.NCN, info.StreetNumber);
                        Assert.Null(info.OldStreetNumber);
                        Assert.Equal(sampleUte.NCA, info.StreetNumberExtension);
                        Assert.Null(info.OldStreetNumberExtension);
                        Assert.Equal(MdmPhysicalDeliveryPointsCategory.ElectricOutput, info.PhysicalDeliveryPointsCategory);
                        Assert.Null(info.OldPhysicalDeliveryPointsCategory);
                        Assert.Equal("VASTEST", info.SupplyPointGroup);
                        Assert.Null(info.OldSupplyPointGroup);
                        Assert.Equal(oldLineExternalId, info.LineExternalId);

                        //5) Test Trigger Update

                        CleanupTriggers(uow);
                        ForceUTEEXLastUpdate(sampleUte, uow, -30);

                        sampleUte.CODUTE = "CHANGED";
                        sampleUte.NCN = 2000;
                        sampleUte.KST = "0003";
                        sampleUte.KCOM = "0002";
                        sampleUte.NCA = "B";
                        sampleUte.KPP = kpp2;

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"update UTE set CODUTE='CHANGED', KPP= '{kpp2}' where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}'; ");
                        qb.Execute();

                        var newLineExternalId = "aaaaaaa999999";
                        qb.Append($"update NTOBJ set CODOBJ = '{newLineExternalId}' where IDN = '{sampleUte.IDN}' and KOB = '{kob}'");
                        qb.Execute();

                        UTEDB.Update(sampleUte, uow);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"delete from UTPAR where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}';  insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS)VALUES ('{SampleORM.SampleIDN}','GRP','{sampleUte.KUT}','00000000','99999999','VASTEST2')");
                        qb.Execute();

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select top 1 * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        mtrig = qb.QuerySingle<M_TRIG>();
                        info = mtrig.DAT.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);


                        Assert.Equal(MdmEventTriggerType.SupplyPointChange, mtrig.TYPT);
                        Assert.Equal("UTE", mtrig.TSRC);
                        Assert.Equal(MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate, mtrig.TACT);
                        Assert.Equal(sampleUte.CODUTE, info.Code);
                        Assert.Equal(SampleORM.SampleCODUTE, info.OldCode);
                        Assert.Equal(sampleUte.GetId(uow.Encryptor), info.Id);
                        Assert.Equal("Com2", info.Municipality);
                        Assert.Equal("Com1", info.OldMunicipality);
                        Assert.Equal("Street3", info.Street);
                        Assert.Equal("Street1", info.OldStreet);
                        Assert.Equal(sampleUte.NCN, info.StreetNumber);
                        Assert.Equal(1, info.OldStreetNumber);
                        Assert.Equal(sampleUte.NCA, info.StreetNumberExtension);
                        Assert.Equal("A", info.OldStreetNumberExtension);
                        Assert.Equal(MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure, info.PhysicalDeliveryPointsCategory);
                        Assert.Equal(MdmPhysicalDeliveryPointsCategory.ElectricOutput, info.OldPhysicalDeliveryPointsCategory);
                        Assert.Equal("VASTEST2", info.SupplyPointGroup);
                        Assert.Equal("VASTEST", info.OldSupplyPointGroup);
                        Assert.Equal(oldLineExternalId, info.OldLineExternalId);
                        Assert.Equal(newLineExternalId, info.LineExternalId);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_UTEEX where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}' ");
                        count = qb.Search<M_UTEEX>().Count();

                        Assert.True(count == 1);

                        //6) -------Test Trigger Delete

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"delete from UTE where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}'; ");
                        qb.Execute();

                        CleanupTriggers(uow);
                        ForceUTEEXLastUpdate(sampleUte, uow, -30);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select top 1 * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        mtrig = qb.QuerySingle<M_TRIG>();
                        info = mtrig.DAT.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);

                        Assert.NotNull(info);
                        Assert.Equal(MdmEventTriggerType.SupplyPointChange, mtrig.TYPT);
                        Assert.Equal("UTE", mtrig.TSRC);
                        Assert.Equal(MdmEventTriggerAction.ExtMasterfileSupplyPointDelete, mtrig.TACT);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_UTEEX where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}' ");
                        count = qb.Search<M_UTEEX>().Count();

                        Assert.True(count == 0);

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

        [Theory(DisplayName = "0005 - #30b: Syncronize Supplypoint group"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointSynchronization30bAsync(CancellationToken cancellationToken)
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
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG", "M_UTEEX", "NTUTE");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        var sinfo2 = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO("YYYY", "YYYY", "YYYY"));

                        var kpp = CreateSamplePPR(SampleORM.SampleIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                        var kpp2 = CreateSamplePPR(SampleORM.SampleIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasure, uow);

                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, SampleORM.SampleCODUTE, kpp);
                        sampleUte.NCN = 1;
                        sampleUte.NCA = "A";
                        sampleUte.KCOM = "0001";
                        sampleUte.KST = "0001";
                        sampleUte = UTEDB.Create(sampleUte, uow);

                        var qb = uow.CreateQueryBuilder();

                        var kob = "kob1";
                        qb.Append($"insert into NTUTE (IDN, KUT, KOB, DTIN, DTEN) VALUES ('{sampleUte.IDN}', '{sampleUte.KUT}', '{kob}', '20101010', '20501010')");
                        qb.Execute();

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"insert into STE (IDN, KST, KCOM, ZON, DST )
                                            VALUES 
                                        ('{SampleORM.SampleIDN}','0001','0001','0', 'Street1'),
                                        ('{SampleORM.SampleIDN}','0002','0001','0', 'Street2'),
                                        ('{SampleORM.SampleIDN}','0003','0002','0', 'Street3')
                                    ");
                        qb.Execute();

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"insert into CSE (IDN, KCOM, CISTAT, DCOM, KPRO, DPRO, SPRO,KREG, DREG)
                                            VALUES 
                                        ('{SampleORM.SampleIDN}','0001','C0001','Com1','A','B','C','D','E'),
                                        ('{SampleORM.SampleIDN}','0002','C0002','Com2','A','B','C','D','E')
                                        
                                    ");
                        qb.Execute();

                        CleanUpDbTables(uow, "M_SCFG");
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN, null, false, false, false);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo2.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo2.IDN, null, false, false, false);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select top 1 * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        var mtrig = qb.QuerySingle<M_TRIG>();
                        var info = mtrig.DAT.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);
                        Assert.Equal(MdmEventTriggerType.SupplyPointChange, mtrig.TYPT);
                        Assert.Equal("UTE", mtrig.TSRC);
                        Assert.Equal(MdmEventTriggerAction.ExtMasterfileSupplyPointCreate, mtrig.TACT);
                        Assert.Equal(SampleORM.SampleCODUTE, info.Code);
                        Assert.Null(info.OldCode);
                        Assert.Equal(sampleUte.GetId(uow.Encryptor), info.Id);
                        Assert.Equal("Com1", info.Municipality);
                        Assert.Null(info.OldMunicipality);
                        Assert.Equal("Street1", info.Street);
                        Assert.Null(info.OldStreet);
                        Assert.Equal(sampleUte.NCN, info.StreetNumber);
                        Assert.Null(info.OldStreetNumber);
                        Assert.Equal(sampleUte.NCA, info.StreetNumberExtension);
                        Assert.Null(info.OldStreetNumberExtension);
                        Assert.Equal(MdmPhysicalDeliveryPointsCategory.ElectricOutput, info.PhysicalDeliveryPointsCategory);
                        Assert.Null(info.OldPhysicalDeliveryPointsCategory);
                        Assert.True(info.SupplyPointGroup.IsNullOrEmpty());
                        Assert.Null(info.OldSupplyPointGroup);
                        Assert.True(info.LineExternalId.IsNullOrEmpty());

                        // Test Trigger Update

                        CleanupTriggers(uow);
                        ForceUTEEXLastUpdate(sampleUte, uow, -30);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"delete from UTPAR where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}';  insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS)VALUES ('{SampleORM.SampleIDN}','GRP','{sampleUte.KUT}','00000000','99999999','VASTEST2')");
                        qb.Execute();

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select top 1 * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        mtrig = qb.QuerySingle<M_TRIG>();
                        info = mtrig.DAT.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);

                        Assert.Equal(MdmEventTriggerType.SupplyPointChange, mtrig.TYPT);
                        Assert.Equal("UTE", mtrig.TSRC);
                        Assert.Equal(MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate, mtrig.TACT);
                        Assert.Equal(sampleUte.CODUTE, info.Code);
                        Assert.Equal(SampleORM.SampleCODUTE, info.OldCode);
                        Assert.Equal(sampleUte.GetId(uow.Encryptor), info.Id);
                        Assert.Equal("VASTEST2", info.SupplyPointGroup);
                        Assert.True(info.OldSupplyPointGroup.IsNullOrEmpty());
                        Assert.True(info.OldLineExternalId.IsNullOrEmpty());

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_UTEEX where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}' ");
                        var count = qb.Search<M_UTEEX>().Count();

                        Assert.True(count == 1);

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

        [Theory(DisplayName = "0005 - #30c: Syncronize ExternalLineId"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointSynchronization30cAsync(CancellationToken cancellationToken)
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
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MMUEX", "MMU", "MSE", "M_MSEEX", "UTE", "M_TRIG", "M_UTEEX", "NTUTE");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        var sinfo2 = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO("YYYY", "YYYY", "YYYY"));

                        var kpp = CreateSamplePPR(SampleORM.SampleIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);
                        var kpp2 = CreateSamplePPR(SampleORM.SampleIDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasure, uow);

                        var sampleUte = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, SampleORM.SampleCODUTE, kpp);
                        sampleUte.NCN = 1;
                        sampleUte.NCA = "A";
                        sampleUte.KCOM = "0001";
                        sampleUte.KST = "0001";
                        sampleUte = UTEDB.Create(sampleUte, uow);

                        var qb = uow.CreateQueryBuilder();

                        var kob = "kob1";
                        qb.Append($"insert into NTUTE (IDN, KUT, KOB, DTIN, DTEN) VALUES ('{sampleUte.IDN}', '{sampleUte.KUT}', '{kob}', '20101010', '20501010')");
                        qb.Execute();

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"insert into STE (IDN, KST, KCOM, ZON, DST )
                                            VALUES 
                                        ('{SampleORM.SampleIDN}','0001','0001','0', 'Street1'),
                                        ('{SampleORM.SampleIDN}','0002','0001','0', 'Street2'),
                                        ('{SampleORM.SampleIDN}','0003','0002','0', 'Street3')
                                    ");
                        qb.Execute();

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"insert into CSE (IDN, KCOM, CISTAT, DCOM, KPRO, DPRO, SPRO,KREG, DREG)
                                            VALUES 
                                        ('{SampleORM.SampleIDN}','0001','C0001','Com1','A','B','C','D','E'),
                                        ('{SampleORM.SampleIDN}','0002','C0002','Com2','A','B','C','D','E')
                                        
                                    ");
                        qb.Execute();

                        // Test Trigger Creation
                        CleanUpDbTables(uow, "M_SCFG");
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN, null, false, false, false);

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo2.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo2.IDN, null, false, false, false);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select top 1 * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        var mtrig = qb.QuerySingle<M_TRIG>();
                        var info = mtrig.DAT.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);
                        Assert.Equal(MdmEventTriggerType.SupplyPointChange, mtrig.TYPT);
                        Assert.Equal("UTE", mtrig.TSRC);
                        Assert.Equal(MdmEventTriggerAction.ExtMasterfileSupplyPointCreate, mtrig.TACT);
                        Assert.Equal(SampleORM.SampleCODUTE, info.Code);
                        Assert.Null(info.OldCode);
                        Assert.Equal(sampleUte.GetId(uow.Encryptor), info.Id);
                        Assert.Equal("Com1", info.Municipality);
                        Assert.Null(info.OldMunicipality);
                        Assert.Equal("Street1", info.Street);
                        Assert.Null(info.OldStreet);
                        Assert.Equal(sampleUte.NCN, info.StreetNumber);
                        Assert.Null(info.OldStreetNumber);
                        Assert.Equal(sampleUte.NCA, info.StreetNumberExtension);
                        Assert.Null(info.OldStreetNumberExtension);
                        Assert.Equal(MdmPhysicalDeliveryPointsCategory.ElectricOutput, info.PhysicalDeliveryPointsCategory);
                        Assert.Null(info.OldPhysicalDeliveryPointsCategory);
                        Assert.True(info.SupplyPointGroup.IsNullOrEmpty());
                        Assert.Null(info.OldSupplyPointGroup);
                        Assert.True(info.LineExternalId.IsNullOrEmpty());

                        // Test Trigger Update
                        CleanupTriggers(uow);
                        ForceUTEEXLastUpdate(sampleUte, uow, -30);

                        var newLineExternalId = "aaaaaaa999999";
                        qb.Append($"insert into NTOBJ (IDN, KOB, KS, TOB, CODOBJ) VALUES ('{sampleUte.IDN}', '{kob}', '{MdmServiceKind.Electric.GetDbValue()}', 'CB', '{newLineExternalId}')");
                        qb.Execute();

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select top 1 * from M_TRIG where IDN = '{SampleORM.SampleIDN}' and KSRC = '{sampleUte.KUT}' ");
                        mtrig = qb.QuerySingle<M_TRIG>();
                        info = mtrig.DAT.TryDeserializeJson<InternalSupplyPointConfigurationTriggerInfo>(uow.Context);

                        Assert.Equal(MdmEventTriggerType.SupplyPointChange, mtrig.TYPT);
                        Assert.Equal("UTE", mtrig.TSRC);
                        Assert.Equal(MdmEventTriggerAction.ExtMasterfileSupplyPointUpdate, mtrig.TACT);
                        Assert.Equal(sampleUte.CODUTE, info.Code);
                        Assert.Equal(SampleORM.SampleCODUTE, info.OldCode);
                        Assert.Equal(sampleUte.GetId(uow.Encryptor), info.Id);
                        Assert.True(info.SupplyPointGroup.IsNullOrEmpty());
                        Assert.True(info.OldSupplyPointGroup.IsNullOrEmpty());
                        Assert.True(info.OldLineExternalId.IsNullOrEmpty());
                        Assert.Equal(newLineExternalId, info.LineExternalId);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($"select * from M_UTEEX where IDN = '{SampleORM.SampleIDN}' and KUT = '{sampleUte.KUT}' ");
                        var count = qb.Search<M_UTEEX>().Count();

                        Assert.True(count == 1);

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

        [Theory(DisplayName = "0005 - #31: remove warehouse device, Hes Protocol code ENEL_% => 1 trigger [DEVC-ENLHMFDEVDEL]"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestWarehouseDevicesSynchronization31Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(TestContext))
                using (var uowSupplyPointMeter = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(uow))
                using (var uowSupplyPoint = DependencyResolverV1.GetSupplyPointV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_MSEEX", "MSE", "MMU", "UTE", "M_TRIG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var mseex = new M_MSEEX();
                        mseex.IDN = sinfo.IDN;
                        mseex.KSE = SampleORM.SampleKSE;
                        var deviceExt = new InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1>()
                        {
                            ActualFields = new InternalWarehouseDeviceForTammSynchronizationV1()
                            {
                                HesProtocolCode = "ENEL_1G_GISM",
                                DeviceStatus = MdmDeviceStatusKind.Installed,
                                SerialNumber = "12345600",
                                InstallationDate = DateTime.Now.AddDays(-20),
                                CommunicationModeForElectricDevices = MdmCommunicationModeForElectricService.GPRS,
                                RemoteReadingId = "12345600",
                                Service = MdmServiceKind.Electric,
                                DisableClockSynchronization = false
                            }
                        };
                        string upd = DateTime.Now.AddDays(-2).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                        mseex.VCHECK = deviceExt.ActualFields.SerializeAsJson(uow.Context);
                        mseex.PRT = deviceExt.ActualFields.HesProtocolCode;
                        mseex.UPD = long.Parse(upd);
                        M_MSEEXDB.Create(mseex, uow);

                        RunMasterfilesSynchronizationTask(uow, uowSupplyPointMeter, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceConfiguration, MdmEventTriggerAction.EnelMasterfileDeviceDelete),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MSE));

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($" select * from M_MSEEX where IDN = '{mseex.IDN}' and KSE = '{mseex.KSE}' ");
                        var mseexs = qb.Search<M_MSEEX>();
                        Assert.Empty(mseexs);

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

        [Theory(DisplayName = "0005 - #32: change Removal date of installed device with Hes Protocol ENEL_%"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization32Async(CancellationToken cancellationToken)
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

                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var kpp = CreateSamplePPR(mse.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sampleMse.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu = SampleORM.BuildSampleMMU(sampleUte, sampleMse, uow.Context);
                        sampleMmu.DMON = new DateTime(2022, 1, 25);
                        sampleMmu = MMUDB.Create(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        sampleMmu.DMOF = new DateTime(2022, 2, 26);
                        MMUDB.Update(sampleMmu, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceRemove),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.AlarmDeviceRemoval),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu.IDN, sampleMmu.KMU, null, null, null, null, null, sampleMmu.DMON, sampleMmu.DMOF, "ENEL_2G_GETIS");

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

        [Theory(DisplayName = "0005 - #33: substitution of installed device with Hes Protocol ENEL_%"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization33Async(CancellationToken cancellationToken)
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
                                MdmEventTriggerAction.DailyDeviceCommunication,
                                MdmEventTriggerAction.AlarmDeviceRemoval,
                                MdmEventTriggerAction.AlarmDeviceInstallation
                            };
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN, supplyPointTriggers, supplyPointDeviceTriggers);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var kpp = CreateSamplePPR(sinfo.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse1.CODMSE = "56210000";
                        sampleMse1.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse1.IDTLT = "56210000";
                        var mse1 = MSEDB.Create(sampleMse1, uow);

                        var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse2.CODMSE = "56210001";
                        sampleMse2.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse2.IDTLT = "56210001";
                        var mse2 = MSEDB.Create(sampleMse2, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu1 = SampleORM.BuildSampleMMU(sampleUte, sampleMse1, uow.Context);
                        sampleMmu1.DMON = new DateTime(2022, 1, 25);
                        sampleMmu1 = MMUDB.Create(sampleMmu1, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu1, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        // Uninstall
                        sampleMmu1.DMOF = new DateTime(2022, 2, 26);
                        MMUDB.Update(sampleMmu1, uow);

                        // Install another device
                        var sampleMmu2 = SampleORM.BuildSampleMMU(sampleUte, sampleMse2, uow.Context);
                        sampleMmu2.DMON = new DateTime(2022, 2, 26);
                        sampleMmu2 = MMUDB.Create(sampleMmu2, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceSubstitution, MdmEventTriggerAction.EnelMasterfileSupplyPointDeviceSubstitute),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceSubstitution, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.AlarmDeviceInstallation),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.AlarmDeviceRemoval),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu1.IDN, sampleMmu1.KMU, null, null, null, null, null, sampleMmu1.DMON, sampleMmu1.DMOF, "ENEL_2G_GETIS");
                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu2.IDN, sampleMmu2.KMU, null, null, null, null, null, sampleMmu2.DMON, sampleMmu2.DMOF, "ENEL_2G_GETIS");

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

        [Theory(DisplayName = "0005 - #34: substitution of installed device with Hes Protocol SIEMENS (NOT ENEL_%)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestSupplyPointMeterSynchronization34Async(CancellationToken cancellationToken)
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
                        };
                        var supplyPointDeviceTriggers = new List<string>()
                            {
                                MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                                MdmEventTriggerAction.TrnMasterfilesDeviceUpdate,
                                MdmEventTriggerAction.TrnMasterfilesDeviceRemove,
                                MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute,
                                MdmEventTriggerAction.DailyDeviceCommunication,
                                MdmEventTriggerAction.AlarmDeviceRemoval,
                                MdmEventTriggerAction.AlarmDeviceInstallation
                            };
                        MasterfilesManagementTestHelper.ConfigureDefaultSupplyPointTriggers(uow, sinfo.IDN, supplyPointTriggers, supplyPointDeviceTriggers);
                        MasterfilesManagementTestHelper.ConfigureDefaultDeviceTriggers(uow, sinfo.IDN);

                        var kpp = CreateSamplePPR(sinfo.IDN, MdmServiceKind.Electric, MdmOrmElectricPhysicalDeliveryPointsCategory.Output, uow);

                        var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse1.CODMSE = "52220000";
                        sampleMse1.PRT = "02"; //SIEMENS
                        sampleMse1.IDTLT = "52220000";
                        var mse1 = MSEDB.Create(sampleMse1, uow);

                        var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse2.CODMSE = "52220001";
                        sampleMse2.PRT = "02"; //SIEMENS
                        sampleMse2.IDTLT = "52220001";
                        var mse2 = MSEDB.Create(sampleMse2, uow);

                        var sampleUte = UTEDB.Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN, SampleORM.SampleCODUTE, kpp), uow);

                        var sampleMmu1 = SampleORM.BuildSampleMMU(sampleUte, sampleMse1, uow.Context);
                        sampleMmu1.DMON = new DateTime(2022, 1, 25);
                        sampleMmu1 = MMUDB.Create(sampleMmu1, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);
                        CleanupTriggers(uow);
                        ForceMMUEXLastUpdate(sampleMmu1, uow);
                        ForceUTEEXLastUpdate(sampleUte, uow);

                        // Uninstall
                        sampleMmu1.DMOF = new DateTime(2022, 2, 26);
                        MMUDB.Update(sampleMmu1, uow);

                        // Install another device
                        var sampleMmu2 = SampleORM.BuildSampleMMU(sampleUte, sampleMse2, uow.Context);
                        sampleMmu2.DMON = new DateTime(2022, 2, 26);
                        sampleMmu2 = MMUDB.Create(sampleMmu2, uow);

                        RunMasterfilesSynchronizationTask(uowWarehouse, uow, uowSupplyPoint, cancellationToken);

                        var expectedTriggers = new List<KeyValuePair<string, string>>()
                        {
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceSubstitution, MdmEventTriggerAction.TrnMasterfilesDeviceSubstitute),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceSubstitution, MdmEventTriggerAction.DailyDeviceCommunication),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceInstallation, MdmEventTriggerAction.AlarmDeviceInstallation),
                            new KeyValuePair<string, string>(MdmEventTriggerType.DeviceRemoval, MdmEventTriggerAction.AlarmDeviceRemoval),
                        };

                        SampleStorage.Triggers.CheckExpectedTriggers(uow, expectedTriggers.ToArray());
                        SampleStorage.Triggers.CheckTriggersSourceTables(uow, SampleORM.SampleIDN, nameof(MMU));

                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu1.IDN, sampleMmu1.KMU, null, null, null, null, null, sampleMmu1.DMON, sampleMmu1.DMOF, "SIEMENS");
                        CheckSupplyPointExpectedSynchronizationData(uow, sampleMmu2.IDN, sampleMmu2.KMU, null, null, null, null, null, sampleMmu2.DMON, sampleMmu2.DMOF, "SIEMENS");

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

        private List<FORN> CreateOPData(string idn, int nItems, IMdmUnitOfWork uow)
        {
            var result = new List<FORN>();

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            for (int idx = 0; idx < nItems; idx++)
            {
                var forn = new FORN()
                {
                    IDN = idn,
                    KFO = idx.ToString(),
                    RAG = $"Operator-{idx}"
                };
                qb.Append($@"insert into FORN (IDN, KFO, RAG, FFO) VALUES (@IDN, @KFO, @RAG, @FFO)");
                qb.AddParam("IDN", forn.IDN);
                qb.AddParam("KFO", forn.KFO);
                qb.AddParam("RAG", forn.RAG);
                var ffo = ProviderKind.Operator.GetDbValue();
                qb.AddParam("FFO", ffo);
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);
                result.Add(forn);
            }

            return result;
        }

        private List<W8UO> CreateUOData(string idn, int nItems, IMdmUnitOfWork uow)
        {
            var result = new List<W8UO>();

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();
            for (int idx = 0; idx < nItems; idx++)
            {
                var w8uo = new W8UO()
                {
                    IDN = idn,
                    KUO = idx.ToString(),
                    KFO = null,
                    RAG = $"OperationalUnit-{idx}"
                };
                qb.Append($@"insert into W8UO (IDN, KUO, KFO, RAG, FST) VALUES (@IDN, @KUO, @KFO, @RAG, @FST)");
                qb.AddParam("IDN", w8uo.IDN);
                qb.AddParam("KUO", w8uo.KUO);
                qb.AddParam("KFO", w8uo.KFO);
                qb.AddParam("RAG", w8uo.RAG);
                qb.AddParam("FST", "A");
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);
                result.Add(w8uo);
            }

            return result;
        }

        private List<List<W8UP>> CreateUPData(List<FORN> opData, List<string> kuos, IWorkForceSynchronizationV1UnitOfWork uow)
        {
            var result = new List<List<W8UP>>();
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            var idx = 0;
            foreach (var op in opData)
            {
                var wupList = new List<W8UP>();
                var wup = new W8UP()
                {
                    IDN = op.IDN,
                    KOP = op.KFO,
                    KUO = kuos.ElementAt(idx % kuos.Count())
                };
                qb.Append($@"insert into W8UP (IDN, KUO, KOP) VALUES (@IDN, @KUO, @KOP)");
                qb.AddParam("IDN", wup.IDN);
                qb.AddParam("KUO", wup.KUO);
                qb.AddParam("KOP", wup.KOP);
                var affectedItems = qb.Execute();
                Assert.Equal(1, affectedItems);

                wupList.Add(wup);

                result.Add(wupList);
                idx++;
            }

            return result;
        }

        private void CleanupTriggers(ITrnUnitOfWork uow, string idn = SampleORM.SampleIDN)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" delete from M_TRIG where IDN = '{idn}' ");
            qb.Execute();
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

        private void CheckWarehouseDeviceExpectedSynchronizationData(ITrnUnitOfWork uow, string idn, string kse, string expectedRemoteReadingId, string expectedHesProtocolCode, bool? expectedClockSynchronization)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($" select * from M_MSEEX where IDN='{idn}' and KSE='{kse}' ");
            var mmseex = qb.Search<M_MSEEX>();

            var checkFields = mmseex.First().VCHECK.DeserializeJson<InternalWarehouseDeviceForTammSynchronizationV1>(uow.Context);

            Assert.Equal(expectedHesProtocolCode ?? "", checkFields.HesProtocolCode ?? "");
            Assert.Equal(expectedRemoteReadingId ?? "", checkFields.RemoteReadingId ?? "");
            Assert.Equal(expectedClockSynchronization ?? false, checkFields.DisableClockSynchronization);
        }

        private void RunMasterfilesSynchronizationTask(IWarehouseDeviceV1UnitOfWork uowWD, ISupplyPointMeterV1UnitOfWork uowSPM, ISupplyPointV1UnitOfWork uowSP,
            CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMasterfilesManagementVirtualServiceConfiguration();
            configuration.MasterfileSynchronization.Enabled = true;

            var mockVirtualService = MockUtils.CreateVirtualServiceMock<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>(uowWD, configuration, cancellationToken);

            var deviceUow = new WarehouseDeviceV1UnitOfWork(uowWD);
            mockVirtualService.Setup(x => x.BuildWarehouseDeviceV1UnitOfWork()).Returns(deviceUow);
            var supplyPointMeterUow = new SupplyPointMeterV1UnitOfWork(uowSPM);
            mockVirtualService.Setup(x => x.BuildSupplyPointMeterV1UnitOfWork()).Returns(supplyPointMeterUow);
            var supplyPointUow = new SupplyPointV1UnitOfWork(uowSP);
            mockVirtualService.Setup(x => x.BuildSupplyPointV1UnitOfWork()).Returns(supplyPointUow);

            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private void RunWorkforceSynchronizationTask(IWorkForceSynchronizationV1UnitOfWork uow, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMasterfilesManagementVirtualServiceConfiguration();
            configuration.WorkforceSynchronization.Enabled = true;

            var workforceUow = new WorkForceSynchronizationV1UnitOfWork(uow);
            var mockVirtualService = MockUtils.CreateVirtualServiceMock<MasterfilesManagementVirtualService, MasterfilesManagementVirtualServiceConfiguration>(workforceUow, configuration, cancellationToken);

            mockVirtualService.Setup(x => x.BuildWorkForceSynchronizationV1UnitOfWork()).Returns(workforceUow);
            var virtualService = mockVirtualService.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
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
    }
}
