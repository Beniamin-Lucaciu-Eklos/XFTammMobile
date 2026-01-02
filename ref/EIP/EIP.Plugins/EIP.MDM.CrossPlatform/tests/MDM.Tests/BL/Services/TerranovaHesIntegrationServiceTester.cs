using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Services
{
    [Collection(NonParallelCollection)]
    public class TerranovaHesIntegrationServiceTester : MdmNonParallelTester
    {
        [Theory(Skip = "For Debug"), MemberData(nameof(GetCancellationTokenNone))]
        public void TestForDebuggingCreaPDR2(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    RunService(uow, cancellationToken, false);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(Skip="For Debug"), MemberData(nameof(GetCancellationTokenNone))]
        public void TestForDebuggingAggiornaDatiPDR2(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    RunServiceMasterfilesUpdate(uow, cancellationToken, false);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        private async void RunServiceMasterfilesUpdate(ITerranovaHesIntegrationV1UnitOfWork uow, CancellationToken cancellationToken, bool useMock = true)
        {
            var repoComanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            IHesFactoryV1 hesFactory;
            if (useMock)
                hesFactory = new HesDeviceFactoryV1Mock(uow);
            else
                hesFactory = new HesDeviceFactoryV1();

            var service = new TerranovaHesIntegrationV1Service(repoTrigger, repoComanySettings, repoPlugins, repoCompanies, hesFactory)
            { UnitOfWork = uow };

            await service.ElaborateTriggerMasterfilesUpdateAsync(1, 1, cancellationToken).ConfigureAwait(false);
        }

        [Theory(DisplayName = "#1: create masterfile on Hes Ok"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTerranovaHesIntegration1Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_PLG", "M_PLGMSE", "MSE", "M_TRIG", "M_TRIGH");

                        var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var mplg1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "http://fakeUrl1", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, company.InternalId, true);
                        mplg1 = M_PLGDB.Create(mplg1, uow);

                        var mplg2 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "http://fakeUrl2", "noUrl", uow.Context, company.InternalId, false);
                        mplg2 = M_PLGDB.Create(mplg2, uow);

                        M_PLGMSE m_plgmsePlg = new M_PLGMSE() { IDN = mplg2.IDN, KPL = mplg2.KPL, KSE = mse.KSE };
                        m_plgmsePlg = M_PLGMSEDB.Create(m_plgmsePlg, uow);

                        var additionalInfo = new InternalDeviceConfigurationTriggerInfo()
                        {
                            WarehouseDeviceId = mse.GetId(uow.Encryptor),
                            RemoteReadingId = mse.IDTLT,
                            HesProtocolCode = "SIEMENS",
                        };

                        var trigger = new EventTriggerForCreationV1()
                        {
                            SourceId = mse.GetId(uow.Encryptor),
                            Action = MdmEventTriggerAction.TrnMasterfilesDeviceCreate,
                            Type = MdmEventTriggerType.DeviceConfiguration,
                            AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
                        };

                        repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

                        RunService(uow, cancellationToken);

                        var mtrigh = SampleStorage.Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(mtrigh != null && mtrigh.Count == 1);
                        Assert.Equal(mtrigh[0].DAT, trigger.AdditionalInfo);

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

        [Theory(DisplayName = "#2: create masterfile on Hes Ko: no plugin found"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTerranovaHesIntegrationService2Async(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_PLG", "M_PLGMSE", "MSE", "M_TRIG", "M_TRIGH");

                        var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var additionalInfo = new InternalDeviceConfigurationTriggerInfo()
                        {
                            WarehouseDeviceId = mse.GetId(uow.Encryptor),
                            RemoteReadingId = mse.IDTLT,
                            HesProtocolCode = "SIEMENS",
                        };

                        var trigger = new EventTriggerForCreationV1()
                        {
                            SourceId = mse.GetId(uow.Encryptor),
                            Action = MdmEventTriggerAction.TrnMasterfilesDeviceCreate,
                            Type = MdmEventTriggerType.DeviceConfiguration,
                            AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
                        };

                        repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

                        RunService(uow, cancellationToken);

                        var mtrigh = SampleStorage.Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(mtrigh != null && mtrigh.Count == 1);
                        Assert.Equal(mtrigh[0].DAT, trigger.AdditionalInfo);
                        Assert.True(mtrigh[0].FST == MdmEventTriggerStatus.Error);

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

        [Theory(DisplayName = "#2-bis: create masterfile on Hes Ko: no plugin found at first run, then create Hes plugin and link to meter, trigger Ok"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTerranovaHesIntegrationService2bisAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        // setup

                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_PLG", "M_PLGMSE", "MSE", "M_TRIG", "M_TRIGH");

                        var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var additionalInfo = new InternalDeviceConfigurationTriggerInfo()
                        {
                            WarehouseDeviceId = mse.GetId(uow.Encryptor),
                            RemoteReadingId = mse.IDTLT,
                            HesProtocolCode = "SIEMENS",
                        };

                        var trigger = new EventTriggerForCreationV1()
                        {
                            SourceId = mse.GetId(uow.Encryptor),
                            Action = MdmEventTriggerAction.TrnMasterfilesDeviceCreate,
                            Type = MdmEventTriggerType.DeviceConfiguration,
                            AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
                        };

                        repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

                        // first run
                        RunService(uow, cancellationToken);

                        var mtrigh = SampleStorage.Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(mtrigh != null && mtrigh.Count == 1);
                        Assert.Equal(mtrigh[0].DAT, trigger.AdditionalInfo);
                        Assert.True(mtrigh[0].FST == MdmEventTriggerStatus.Error);

                        // second run: set plugin
                        var mplg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "http://fakeUrl2", "noUrl", uow.Context, company.InternalId, false);
                        mplg = M_PLGDB.Create(mplg, uow);

                        M_PLGMSE m_plgmsePlg = new M_PLGMSE() { IDN = mplg.IDN, KPL = mplg.KPL, KSE = mse.KSE };
                        m_plgmsePlg = M_PLGMSEDB.Create(m_plgmsePlg, uow);

                        repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

                        RunService(uow, cancellationToken);

                        mtrigh = SampleStorage.Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(mtrigh != null && mtrigh.Count == 2);

                        mtrigh = mtrigh.OrderBy(x => x.DTT).ToList();

                        Assert.Equal(mtrigh[1].DAT, trigger.AdditionalInfo);
                        Assert.True(mtrigh[1].FST == MdmEventTriggerStatus.Completed);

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

        [Theory(DisplayName = "update Hes Protocol codes Ok"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTerranovaHesProtocolCodeUpdateOkAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_TRIG", "M_TRIGH");

                        var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                        string url = "http://1.1.1.1/SACService/";
                        string urlKws = "http://1.1.1.2/SACService/";

                        var hesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.CEWE };
                        var hesProtocolCodesEnabledStr = hesProtocolCodesEnabled.SafeJoin(TrnSeparators.ValuesSeparator);

                        var newHesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.CEWE, DeviceHesProtocolCode.DPEE };

                        InternalHesPluginV1 hesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, url, urlKws, true, hesProtocolCodesEnabledStr, null, null, uow);

                        var additionalInfo = new InternalHesConfigurationTriggerInfo()
                        {
                            OldHesProtocolCodesEnabled = hesProtocolCodesEnabled,
                            HesProtocolCodesEnabled = newHesProtocolCodesEnabled
                        };

                        var trigger = new EventTriggerForCreationV1()
                        {
                            SourceId = hesPlugin.Id,
                            Action = MdmEventTriggerAction.TrnHesProtocolCodesUpdate,
                            Type = MdmEventTriggerType.HesConfiguration,
                            AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
                        };

                        repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

                        RunServiceForProtocolCodesUpdate(true, uow, cancellationToken);

                        var mtrig = SampleStorage.Triggers.GetHesProtocolCodesUpdateArchiviatedTriggers(uow, trigger);

                        Assert.True(mtrig != null && mtrig.Count == 1);
                        Assert.Equal(mtrig[0].DAT, trigger.AdditionalInfo);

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

        [Theory(DisplayName = "update Hes Protocol codes error"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTerranovaHesProtocolCodeUpdateErrorAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_TRIG", "M_TRIGH");

                        var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                        string url = "http://1.1.1.1/SACService/";
                        string urlKws = "http://1.1.1.2/SACService/";

                        var hesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.CEWE };
                        var hesProtocolCodesEnabledStr = hesProtocolCodesEnabled.SafeJoin(TrnSeparators.ValuesSeparator);

                        var newHesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.CEWE, DeviceHesProtocolCode.DPEE };

                        InternalHesPluginV1 hesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, url, urlKws, true, hesProtocolCodesEnabledStr, null, null, uow);

                        var additionalInfo = new InternalHesConfigurationTriggerInfo()
                        {
                            OldHesProtocolCodesEnabled = hesProtocolCodesEnabled,
                            HesProtocolCodesEnabled = newHesProtocolCodesEnabled
                        };

                        var trigger = new EventTriggerForCreationV1()
                        {
                            SourceId = hesPlugin.Id,
                            Action = MdmEventTriggerAction.TrnHesProtocolCodesUpdate,
                            Type = MdmEventTriggerType.HesConfiguration,
                            AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
                        };

                        repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

                        RunServiceForProtocolCodesUpdate(true, uow, cancellationToken, true);

                        var mtrigh = SampleStorage.Triggers.GetHesProtocolCodesUpdateArchiviatedTriggers(uow, trigger);

                        Assert.True(mtrigh != null && mtrigh.Count == 1);
                        Assert.Equal(mtrigh[0].DAT, trigger.AdditionalInfo);
                        Assert.True(mtrigh[0].FST == MdmEventTriggerStatus.Error);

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

        [Theory(Skip = "Real Hes used", DisplayName = "update Hes Protocol codes Ok, real Hes"), MemberData(nameof(GetCancellationTokenNone))]
        private async Task TestTerranovaHesProtocolCodeUpdateRealHesOkAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        CleanUpDbTables(uow, /*"SINFO", */"M_PLG", "M_TRIG", "M_TRIGH");

                        //var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var idn = "0010";
                        var repoCompany = new CompanyV1DbRepository() { UnitOfWork = uow };
                        var company = repoCompany.Load((new SINFOKEY() { IDN = idn }).GetId(uow.Encryptor));

                        string url = "http://172.31.50.109/SACService/";
                        string urlKws = "http://172.31.50.109/SACService/";

                        var hesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.CEWE };
                        var hesProtocolCodesEnabledStr = hesProtocolCodesEnabled.SafeJoin(TrnSeparators.ValuesSeparator);

                        var newHesProtocolCodesEnabled = new List<string>()
                        { DeviceHesProtocolCode.ACTARIS, DeviceHesProtocolCode.CEWE, DeviceHesProtocolCode.ISKRA_DLMS, DeviceHesProtocolCode.ISKRA_IEC62056, DeviceHesProtocolCode.EMH, DeviceHesProtocolCode.SIEMENS };

                        InternalHesPluginV1 hesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, idn, url, urlKws, true, hesProtocolCodesEnabledStr, null, null, uow);

                        var additionalInfo = new InternalHesConfigurationTriggerInfo()
                        {
                            OldHesProtocolCodesEnabled = hesProtocolCodesEnabled,
                            HesProtocolCodesEnabled = newHesProtocolCodesEnabled
                        };

                        var trigger = new EventTriggerForCreationV1()
                        {
                            SourceId = hesPlugin.Id,
                            Action = MdmEventTriggerAction.TrnHesProtocolCodesUpdate,
                            Type = MdmEventTriggerType.HesConfiguration,
                            AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
                        };

                        repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

                        RunServiceForProtocolCodesUpdate(false, uow, cancellationToken);

                        var mtrig = SampleStorage.Triggers.GetHesProtocolCodesUpdateArchiviatedTriggers(uow, trigger);

                        Assert.True(mtrig != null && mtrig.Count == 1);
                        Assert.Equal(mtrig[0].DAT, trigger.AdditionalInfo);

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

        [Theory(Skip = "Real Hes used", DisplayName = "Workflow Hes Protocols synchronization"), MemberData(nameof(GetCancellationTokenNone))]
        private async Task TestTerranovaHesProtocolCodeUpdateWorkflowAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        CleanUpDbTables(uow, "M_MDMCFG", "SINFO", "M_PLG", "M_PLGMSE", "MSE", "M_TRIG", "M_TRIGH");

                        var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                        uow.Context.User.CompanyIdItems.AddRange(new string[] { company.Id });
                        uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { company.Id });

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        var rndCod = TrnRandom.Next(10000000, 99999999).ToString();
                        sampleMse.CODMSE = rndCod;
                        sampleMse.PRT = "06"; //ACTARIS
                        sampleMse.IDTLT = rndCod;
                        var mse = MSEDB.Create(sampleMse, uow);

                        string url = "http://172.31.50.109/SACService/";
                        string urlKws = "http://172.31.50.109/SACService/";

                        // Set the enabled protocols not including ACTARIS
                        var protocols = new List<string>() { DeviceHesProtocolCode.DPEE };
                        InternalHesPluginV1 hesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, url, urlKws, true, protocols.SafeJoin("|"), null, null, uow);

                        // associate the PLG to the MSE
                        M_PLGKEY mplgKey = M_PLGKEY.FromId<M_PLGKEY>(hesPlugin.Id, uow.Context.Encryptor);
                        M_PLGMSE m_plgmsePlg = new M_PLGMSE() { IDN = mplgKey.IDN, KPL = mplgKey.KPL, KSE = mse.KSE };
                        m_plgmsePlg = M_PLGMSEDB.Create(m_plgmsePlg, uow);

                        // remove previous test devices
                        var hesDeviceRepoFactory = new HesDeviceFactoryV1();
                        IHesDeviceV1Repository hesDeviceRepository = hesDeviceRepoFactory.CreateHesDeviceRepository(hesPlugin, uow);
                        var deleteOutcome = hesDeviceRepository.DeleteDevice(mse.IDTLT);

                        SetEnabledProtocols(uow, hesPlugin.Id, repoEventTrigger, cancellationToken, protocols);
                        // already checked the trigger history, clean it to perform next checks
                        CleanUpDbTables(uow, "M_TRIGH");

                        // try to create the device on HES using ACTARIS, expecting an error
                        var trigger = CreateTriggetForMasterfileCreate(uow, sampleMse, repoEventTrigger, cancellationToken, DeviceHesProtocolCode.ACTARIS, MdmEventTriggerStatus.Error);

                        // clean the trigger with error to rework it
                        string marker = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}000";
                        repoEventTrigger.UnmarkForCleanup(long.Parse(marker), cancellationToken);

                        // Set the enabled protocols including ACTARIS
                        protocols = new List<string>() { DeviceHesProtocolCode.DPEE, DeviceHesProtocolCode.ACTARIS };
                        // update the protocols in M_PLG too
                        M_PLG mplg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, url, urlKws, uow.Context, SampleORM.SampleIDN, true, protocols.SafeJoin("|"));
                        mplgKey = M_PLGKEY.FromId<M_PLGKEY>(hesPlugin.Id, uow.Context.Encryptor);
                        mplg.KPL = mplgKey.KPL;
                        M_PLG samplePLG = M_PLGDB.Update(mplg, uow);

                        SetEnabledProtocols(uow, samplePLG.GetId(uow.Context.Encryptor), repoEventTrigger, cancellationToken, protocols);
                        CleanUpDbTables(uow, "M_TRIGH");

                        // try to create the device on HES using ACTARIS, expecting a succesfull result
                        RunService(uow, cancellationToken, false);
                        CheckTriggerStatus(MdmEventTriggerStatus.Completed, trigger, uow);

                        // remove the created test device
                        deleteOutcome = hesDeviceRepository.DeleteDevice(mse.IDTLT);
                        Assert.True(deleteOutcome.Result);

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

        private EventTriggerForCreationV1 CreateTriggetForMasterfileCreate(ITerranovaHesIntegrationV1UnitOfWork uow, MSE mse, EventTriggerV1DBRepository repoEventTrigger, CancellationToken cancellationToken, string hesProtocolCode, MdmEventTriggerStatus expectedStatus)
        {
            var additionalInfoMasterfileInsert = new InternalDeviceConfigurationTriggerInfo()
            {
                WarehouseDeviceId = mse.GetId(uow.Encryptor),
                RemoteReadingId = mse.IDTLT,
                HesProtocolCode = hesProtocolCode,
            };

            var triggerMasterfileInsert = new EventTriggerForCreationV1()
            {
                SourceId = mse.GetId(uow.Encryptor),
                Action = MdmEventTriggerAction.TrnMasterfilesDeviceInstallation,
                Type = MdmEventTriggerType.DeviceConfiguration,
                AdditionalInfo = additionalInfoMasterfileInsert.SerializeAsJson(uow.Context)
            };

            repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { triggerMasterfileInsert });

            RunService(uow, cancellationToken, false);

            CheckTriggerStatus(expectedStatus, triggerMasterfileInsert, uow);

            return triggerMasterfileInsert;
        }

        private void CheckTriggerStatus(MdmEventTriggerStatus expectedStatus, EventTriggerForCreationV1 triggerMasterfileInsert, ITerranovaHesIntegrationV1UnitOfWork uow)
        {
            if (expectedStatus == MdmEventTriggerStatus.Error)
            {
                var mtrig = SampleStorage.Triggers.GetTriggers(uow, triggerMasterfileInsert);
                Assert.True(mtrig != null && mtrig.Count == 1);
                Assert.Equal(mtrig[0].DAT, triggerMasterfileInsert.AdditionalInfo);
                Assert.True(mtrig[0].FST == MdmEventTriggerStatus.Error);
            }
            else
            {
                var mtrigh = SampleStorage.Triggers.GetArchiviatedTriggers(uow, triggerMasterfileInsert);
                Assert.True(mtrigh != null && mtrigh.Count == 1);
                Assert.Equal(mtrigh[0].DAT, triggerMasterfileInsert.AdditionalInfo);
            }
        }

        private void SetEnabledProtocols(ITerranovaHesIntegrationV1UnitOfWork uow, string pluginId, EventTriggerV1DBRepository repoEventTrigger, CancellationToken cancellationToken, List<string> newHesProtocolCodesEnabled)
        {
            var hesProtocolCodesEnabled = new List<string>() { };

            var additionalInfo = new InternalHesConfigurationTriggerInfo()
            {
                OldHesProtocolCodesEnabled = hesProtocolCodesEnabled,
                HesProtocolCodesEnabled = newHesProtocolCodesEnabled
            };

            var trigger = new EventTriggerForCreationV1()
            {
                SourceId = pluginId,
                Action = MdmEventTriggerAction.TrnHesProtocolCodesUpdate,
                Type = MdmEventTriggerType.HesConfiguration,
                AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
            };

            repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

            RunServiceForProtocolCodesUpdate(false, uow, cancellationToken);

            // check that the trigger has been executed succesfully and archived
            var mtrig = SampleStorage.Triggers.GetHesProtocolCodesUpdateArchiviatedTriggers(uow, trigger);
            Assert.True(mtrig != null && mtrig.Count == 1);
            Assert.Equal(mtrig[0].DAT, trigger.AdditionalInfo);
        }

        private async void RunService(ITerranovaHesIntegrationV1UnitOfWork uow, CancellationToken cancellationToken, bool useMock = true)
        {
            var repoComanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            IHesFactoryV1 hesFactory;
            if (useMock)
                hesFactory = new HesDeviceFactoryV1Mock(uow);
            else
                hesFactory = new HesDeviceFactoryV1();

            var service = new TerranovaHesIntegrationV1Service(repoTrigger, repoComanySettings, repoPlugins, repoCompanies, hesFactory)
            { UnitOfWork = uow };

            await service.ElaborateTriggerMasterfilesCreateAsync(1, 1, cancellationToken).ConfigureAwait(false);
        }

        private async void RunServiceForProtocolCodesUpdate(bool useMock, ITerranovaHesIntegrationV1UnitOfWork uow, CancellationToken cancellationToken, bool generateError = false)
        {
            var repoComanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            IHesFactoryV1 hesFactory;
            if (useMock)
                hesFactory = new HesDeviceFactoryV1Mock(uow, generateError: generateError);
            else
                hesFactory = new HesDeviceFactoryV1();

            var service = new TerranovaHesIntegrationV1Service(repoTrigger, repoComanySettings, repoPlugins, repoCompanies, hesFactory)
            { UnitOfWork = uow };

            await service.ElaborateTriggerHesProtocolCodesUpdateAsync(1, 1, cancellationToken).ConfigureAwait(false);
        }

    }
}
