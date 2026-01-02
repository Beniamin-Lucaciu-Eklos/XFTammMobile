using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalWarehouseDeviceServiceHesTriggerConfigurationTest : MdmNonParallelTester
    {
        [Theory(DisplayName = "0008 - #1: Hes Protocol code SIEMENS, no M_PLG => Trigger in Error status archived (M_TRIGH.FST= 'E')"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration1Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var service = BuildWarehouseDeviceV1Service(uow);

                        CleanUpDbTables(uow, "M_PLG", "M_PLGMSE");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1);
                        Assert.True(triggers[0].FST == MdmEventTriggerStatus.Error);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #2: Hes Protocol code SIEMENS, no M_PLG for IDN => Trigger in Error status archived (M_TRIGH.FST = 'E')"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration2Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var service = BuildWarehouseDeviceV1Service(uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1);
                        Assert.True(triggers[0].FST == MdmEventTriggerStatus.Error);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #3: Hes Protocol code SIEMENS, 1 M_PLG for IDN of kind EnelTwoBeat => Trigger in Error status archived (M_TRIGH.FST = 'E')"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration3Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var service = BuildWarehouseDeviceV1Service(uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var mplg1 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1);
                        Assert.True(triggers[0].FST == MdmEventTriggerStatus.Error);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #4: Hes Protocol code SIEMENS, 1 M_PLG of kind Terranova and 1 of kind EnelTwoBeat (primary) => M_TRIG elaborated"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration4Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var service = BuildWarehouseDeviceV1Service(uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "02"; //SIEMENS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var mplg1 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, true);
                        var mplg2 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, false);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1);

                        CheckHesPluginMeter(triggers[0], mplg2, uow);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #5: Hes Protocol code ENEL_%, 1 M_PLG of kind Terranova (primary) and 1 of kind EnelTwoBeat => M_TRIG elaborated"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration5Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_TRIG", "MSE");
                        var service = BuildWarehouseDeviceV1Service(uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var mplg1 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, false);
                        var mplg2 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, true);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1);

                        CheckHesPluginMeter(triggers[0], mplg1, uow);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #5b: Hes Protocol code ENEL_%, 1 M_PLG of kind Terranova (primary) and 1 of kind Zecca => M_TRIG elaborated"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration5bAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_TRIG", "MSE");
                        var service = BuildWarehouseDeviceV1Service(uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var mplg1 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, true);
                        var mplg2 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Zecca, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, false);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1 && triggers.First().FST == MdmEventTriggerStatus.Completed);

                        CheckHesPluginMeter(triggers[0], mplg2, uow);

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                        qb.Append(@"select M_PLG.*
                                    from M_PLG
                                    inner join M_PLGMSE on M_PLG.IDN = M_PLGMSE.IDN and M_PLG.KPL = M_PLGMSE.KPL
                                    where M_PLGMSE.KSE = @KSE and M_PLGMSE.IDN = @IDN");
                        qb.AddParam("KSE", sampleMse.KSE);
                        qb.AddParam("IDN", sampleMse.IDN);
                        var mplg = qb.Search<M_PLG>().Single();
                        Assert.Equal(MdmHesPluginKind.Zecca, mplg.TYP);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #5c: Hes Protocol code ENEL_%, 1 M_PLG of kind Terranova (primary) and 1 of kind IBM => M_TRIG elaborated"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration5cAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_TRIG", "MSE");
                        var service = BuildWarehouseDeviceV1Service(uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var mplg1 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, true);
                        var mplg2 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.IBM, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, false);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1 && triggers.First().FST == MdmEventTriggerStatus.Completed);

                        CheckHesPluginMeter(triggers[0], mplg2, uow);

                        ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                        qb.Append(@"select M_PLG.*
                                    from M_PLG
                                    inner join M_PLGMSE on M_PLG.IDN = M_PLGMSE.IDN and M_PLG.KPL = M_PLGMSE.KPL
                                    where M_PLGMSE.KSE = @KSE and M_PLGMSE.IDN = @IDN");
                        qb.AddParam("KSE", sampleMse.KSE);
                        qb.AddParam("IDN", sampleMse.IDN);
                        var mplg = qb.Search<M_PLG>().Single();
                        Assert.Equal(MdmHesPluginKind.IBM, mplg.TYP);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #6: Hes Protocol code ENEL_%, 3 M_PLG of kind EnelTwoBeat => M_TRIG elaborated"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration6Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var service = BuildWarehouseDeviceV1Service(uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var mplg1 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, true);
                        var mplg2 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, false);
                        var mplg3 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, false);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1);

                        CheckHesPluginMeter(triggers[0], mplg1, uow);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(DisplayName = "0008 - #7: Hes Protocol code ENEL_%, 1 M_PLG of kind EnelTwoBeat, M_PLGMSE already in DB => M_TRIG elaborated"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestTriggerHesConfiguration7Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var service = BuildWarehouseDeviceV1Service(uow);

                        var sampleMse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse.CODMSE = "56210532";
                        sampleMse.PRT = "11"; //ENEL_2G_GETIS
                        sampleMse.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse, uow);

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                        var mplg1 = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, SampleORM.SampleIDN, uow, mse.IDN, true);

                        M_PLGMSEDB.Create(new M_PLGMSE() { IDN = mplg1.IDN, KPL = mplg1.KPL, KSE = mse.KSE }, uow);

                        var trigger = CreateHesConfigurationTrigger(mse, uow);

                        await service.ElaborateTriggerHesConfigurationAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        var triggers = Triggers.GetArchiviatedTriggers(uow, trigger);

                        Assert.True(triggers != null && triggers.Count == 1);

                        CheckHesPluginMeter(triggers[0], mplg1, uow);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        private EventTriggerForCreationV1 CreateHesConfigurationTrigger(MSE mse, IMdmUnitOfWork uow)
        {
            var hesProtocolCode = MSEDB.LoadWarehouseDevice(mse, uow).PROTOCOL;

            var additionalInfo = new InternalDeviceConfigurationTriggerInfo()
            {
                WarehouseDeviceId = mse.GetId(uow.Encryptor),
                RemoteReadingId = mse.IDTLT,
                HesProtocolCode = hesProtocolCode,
            };

            var trigger = new EventTriggerForCreationV1()
            {
                SourceId = mse.GetId(TestContext.Encryptor),
                Action = MdmEventTriggerAction.HesConfiguration,
                Type = MdmEventTriggerType.DeviceConfiguration,
                AdditionalInfo = additionalInfo.SerializeAsJson(uow.Context)
            };

            var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

            repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { trigger });

            return trigger;
        }

        private void CheckHesPluginMeter(M_TRIGH mtrigh, M_PLG mplg, IMdmUnitOfWork uow)
        {
            var sourceIdAsKey = EventTriggerV1MappingHelper.GetSourceId(mtrigh, uow.Context);
            var keyMse = TrnModelKey.FromId<MSEKEY>(sourceIdAsKey, uow.Encryptor);

            var mplgMseItems = M_PLGMSEDB.Search(new TrnModelKeyArrayFilter<M_PLGKEY>(mplg, uow.Encryptor), new TrnModelKeyArrayFilter<MSEKEY>(keyMse, uow.Encryptor), 1, uow);

            Assert.True(mplgMseItems != null && mplgMseItems.Count == 1);
            Assert.True(mplgMseItems[0].IDN == keyMse.IDN && mplgMseItems[0].KSE == keyMse.KSE);
        }
    }
}
