using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork.Mocks;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.BL.Services.WorkOrderServiceTest;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.WebApi.Query.V1;
using Terranova.EIP.Plugin.MDM.BL.Services.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using WebLogic.Messaging.Transport;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCLOG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;

namespace Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork
{
    [Collection(NonParallelCollection)]
    //TODO [CR][TWOBEAT AXE]
    public class EnelTwoBeatWSUnitOfWorkTester : MdmNonParallelTester
    {

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbStrategyTestAsync(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatWSV1UnitOfWork uowWs = new EnelTwoBeatWSV1UnitOfWork(TestContext, sendQueue))
            {
                await uowWs.TransactionalAsync(async inTransaction =>
                {
                    int dbCommands = 3100;
                    int maxItemsPerIteration = 1000;

                    int lastCount = 0;
                    bool skipFrom = false;

                    Func<int, int> Populate = (lastCount) =>
                    {
                        if (dbCommands >= maxItemsPerIteration)
                        {
                            dbCommands -= maxItemsPerIteration;
                            return maxItemsPerIteration;
                        }
                        else
                        {
                            if (dbCommands > 0)
                            {
                                int remaining = dbCommands;
                                dbCommands = 0;
                                return remaining;
                            }
                            else
                            {
                                return 1;
                            }
                        }
                    };

                    var res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == maxItemsPerIteration);
                    AssertTrue(res.Item2 == false);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == maxItemsPerIteration);
                    AssertTrue(res.Item2 == false);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == maxItemsPerIteration);
                    AssertTrue(res.Item2 == false);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 100);
                    AssertTrue(res.Item2 == true);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 0);
                    AssertTrue(res.Item2 == false);
                    skipFrom = res.Item2;

                    res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 1);
                    AssertTrue(res.Item2 == true);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 0);
                    AssertTrue(res.Item2 == false);
                    skipFrom = res.Item2;

                    res = await uowWs.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 1);
                    AssertTrue(res.Item2 == true);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData(false, false, false, false)]
        [InlineData(true, false, false, true)]
        [InlineData(true, false, false, false)]
        [InlineData(true, true, false, false)]
        [InlineData(true, false, true, false)]
        public async Task SendWriteMeterRegistersTestAsync(bool enabledWs, bool failToken, bool failWS, bool failWriteRegister)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatWSUnitOfWorkMock uow = new EnelTwoBeatWSUnitOfWorkMock(TestContext, sendQueue, failWS, failToken, failWriteRegister))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PLG", "M_PLG", "M_PLGMSE");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
                    var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var woService = BuildWorkOrderService(uow);

                    await CreateAndValidateWorkOrderForEndDeviceConfiguration(enabledWs, woService, repoCommands, repoWarehouseMeters, repoPlugins, uow);

                    var senderState0 = uow.GetSendThreadStatus();

                    uow.StartSending(true, true);

                    var senderState1 = uow.GetSendThreadStatus();

                    var maxDelayMs = 2000; // 86400000;
                    var delayedFor = 0;
                    var iterDelay = 50;
                    while (!uow.IsWriteMeterRegistersPerformed())
                    {
                        await Task.Delay(iterDelay);
                        delayedFor += iterDelay;
                        if (delayedFor > maxDelayMs)
                            break;
                    }

                    var senderState2 = uow.GetSendThreadStatus();

                    if (failToken || failWS)
                    {
                        delayedFor = 0;
                        iterDelay = 50;
                        while (!uow.IsUnsuccessLogged())
                        {
                            await Task.Delay(iterDelay);
                            delayedFor += iterDelay;
                            if (delayedFor > maxDelayMs)
                                break;
                        }
                    }

                    uow.StopAll();

                    delayedFor = 0;
                    iterDelay = 50;
                    while (uow.GetSendThreadStatus() != ThreadState.Stopped)
                    {
                        await Task.Delay(iterDelay);
                        delayedFor += iterDelay;
                        if (delayedFor > maxDelayMs)
                            break;
                    }

                    await uow.RunWorkorderWorkflow();

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.AppendSelectQuery<M_PROC>();
                    var procs = qb.Search<M_PROC>();
                    var proc = procs.Single();

                    qb.AppendSelectQuery<M_PROCD>();
                    var procds = qb.Search<M_PROCD>();
                    var procd = procds.Single();

                    qb.AppendSelectQuery<M_PROCLOG>();
                    var proclogs = qb.Search<M_PROCLOG>();

                    if (!enabledWs)
                    {
                        Assert.Equal(MdmWorkOrderStatus.InProgress, proc.FST);
                        Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP1);
                        Assert.Equal(MdmWorkOrderMacroPhaseStatus.New, proc.FSTP2);
                        Assert.Equal(MdmWorkOrderMacroPhaseStatus.Disabled, proc.FSTP3);

                        Assert.True(procd.FST == MdmCommandStatus.New);

                        Assert.Equal(2, proclogs.Count);
                        Assert.Contains(MdmWorkOrderPhaseKind.RequestReceived.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                        Assert.Contains(MdmWorkOrderPhaseKind.RequestValidated.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                    }
                    else if (failToken || failWS)
                    {
                        Assert.Equal(MdmWorkOrderStatus.Failed, proc.FST);
                        Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP1);
                        Assert.Equal(MdmWorkOrderMacroPhaseStatus.Failed, proc.FSTP2);
                        Assert.Equal(MdmWorkOrderMacroPhaseStatus.New, proc.FSTP3);

                        Assert.True(procd.FST == MdmCommandStatus.Failed);

                        Assert.Equal(3, proclogs.Count);
                        Assert.Contains(MdmWorkOrderPhaseKind.RequestReceived.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                        Assert.Contains(MdmWorkOrderPhaseKind.RequestValidated.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                        Assert.Contains(MdmWorkOrderPhaseKind.RequestSent.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Failed).Select(x => x.PHS.GetDbValue()));
                    }
                    else
                    {
                        if (failWriteRegister)
                        {
                            Assert.Equal(MdmWorkOrderStatus.Failed, proc.FST);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP1);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.Failed, proc.FSTP2);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.New, proc.FSTP3);

                            Assert.True(procd.FST == MdmCommandStatus.Failed);

                            Assert.Equal(3, proclogs.Count);
                            Assert.Contains(MdmWorkOrderPhaseKind.RequestReceived.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                            Assert.Contains(MdmWorkOrderPhaseKind.RequestValidated.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                            Assert.Contains(MdmWorkOrderPhaseKind.RequestSent.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Failed).Select(x => x.PHS.GetDbValue()));
                        }
                        else
                        {
                            Assert.Equal(MdmWorkOrderStatus.Completed, proc.FST);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP1);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP2);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.New, proc.FSTP3);

                            Assert.True(procd.FST == MdmCommandStatus.Completed);

                            Assert.Equal(4, proclogs.Count);
                            Assert.Contains(MdmWorkOrderPhaseKind.RequestReceived.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                            Assert.Contains(MdmWorkOrderPhaseKind.RequestValidated.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                            Assert.Contains(MdmWorkOrderPhaseKind.RequestSent.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                            Assert.Contains(MdmWorkOrderPhaseKind.OutcomeReceived.GetDbValue(), proclogs.Where(y => y.FST == MdmWorkOrderActivityOutcome.Ok).Select(x => x.PHS.GetDbValue()));
                        }
                    }

                    inTransaction.Cancel = true;
                })
            .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task SendWriteMeterRegistersRetryTestAsync(bool moduleEnabled)
        {
            bool enabledWs = true;
            bool failToken = true;
            bool failWS = true;
            bool failWriteRegister = true;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();
            List<QueueCommandV1> commandsToSend;
            QueueCommandV1 commandToSend;

            using (EnelTwoBeatWSUnitOfWorkMock uow = new EnelTwoBeatWSUnitOfWorkMock(TestContext, sendQueue, failWS, failToken, failWriteRegister))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PLG", "M_PLG", "M_PLGMSE", "CFGNEG");

                    uint retryIntervalMinutes = 10;
                    if (moduleEnabled)
                    {
                        var moduleCfg = CFGNEGDB.Create(new CFGNEG()
                        {
                            IDN = "0010",
                            PARAM = MdmSwSettingConstants.ModuleCodeForAutomaticSchedulerForNonMassiveProcesses,
                            VALPARAM = "X"
                        }, uow);

                        moduleCfg = CFGNEGDB.Create(new CFGNEG()
                        {
                            IDN = "0010",
                            PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderRetryIntervalMinutes,
                            VALPARAM = $"{retryIntervalMinutes}"
                        }, uow);
                    }

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
                    var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var woService = BuildWorkOrderService(uow);

                    await CreateAndValidateWorkOrderForEndDeviceConfiguration(enabledWs, woService, repoCommands, repoWarehouseMeters, repoPlugins, uow);

                    // Set the due date
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_PROC set DTE = '{DateTime.Now.AddDays(1).ToString("yyyyMMddHHmmss")}'");
                    var affectedRows = qb.Execute();

                    qb.Append($"update M_PROC set DTE = '{DateTime.Now.AddMinutes(10).ToString("yyyyMMddHHmmss")}'");
                    affectedRows = qb.Execute();

                    for (uint nTry = 1; nTry <= 2; nTry++)
                    {
                        var delta = nTry * 2.0f * retryIntervalMinutes / 3.0f;
                        var failureDate = DateTime.Now.AddMinutes(-delta);
                        qb.Append($"update M_PROCD set FST='K', FSTD='Testing failure', DTRS='{failureDate.ToString("yyyyMMddHHmmss")}'");
                        affectedRows = qb.Execute();

                        await uow.RunTelemanagementForRetryCommandTest();

                        qb.AppendSelectQuery<M_PROC>();
                        var procs = qb.Search<M_PROC>();
                        var proc = procs.Single();

                        qb.AppendSelectQuery<M_PROCD>();
                        var procds = qb.Search<M_PROCD>();
                        var procd = procds.Single();

                        commandsToSend = uow.Telemanagement.MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(10);

                        if (moduleEnabled)
                        {
                            if (delta > retryIntervalMinutes)
                            {
                                Assert.Equal(MdmWorkOrderStatus.InProgress, proc.FST);
                                Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP1);
                                Assert.Equal(MdmWorkOrderMacroPhaseStatus.New, proc.FSTP2);

                                Assert.Equal(MdmCommandStatus.New, procd.FST);

                                commandToSend = commandsToSend.Single();
                            }
                            else
                            {
                                Assert.Equal(MdmWorkOrderStatus.InProgress, proc.FST);
                                Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP1);
                                Assert.Equal(MdmWorkOrderMacroPhaseStatus.New, proc.FSTP2);

                                Assert.Equal(MdmCommandStatus.Failed, procd.FST);

                                Assert.Empty(commandsToSend);
                            }
                        }
                        else
                        {
                            Assert.Equal(MdmWorkOrderStatus.Failed, proc.FST);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc.FSTP1);
                            Assert.Equal(MdmWorkOrderMacroPhaseStatus.Failed, proc.FSTP2);

                            Assert.Equal(MdmCommandStatus.Failed, procd.FST);

                            Assert.Empty(commandsToSend);
                        }

                        qb.Append($"update M_PROCD set PTAG=null");
                        affectedRows = qb.Execute();
                    }

                    // Simulate the expiration
                    qb.Append($"update M_PROC set DTE = '{DateTime.Now.AddDays(-10).ToString("yyyyMMddHHmmss")}'");
                    affectedRows = qb.Execute();

                    await uow.RunTelemanagementForRetryCommandTest();

                    commandsToSend = uow.Telemanagement.MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(10);
                    Assert.Empty(commandsToSend);

                    qb.Append($"update M_PROCD set PTAG=null");
                    affectedRows = qb.Execute();

                    qb.AppendSelectQuery<M_PROC>();
                    var procs2 = qb.Search<M_PROC>();
                    var proc2 = procs2.Single();

                    qb.AppendSelectQuery<M_PROCD>();
                    var procds2 = qb.Search<M_PROCD>();
                    var procd2 = procds2.Single();

                    Assert.Equal(MdmWorkOrderStatus.Failed, proc2.FST);
                    Assert.Equal(MdmWorkOrderMacroPhaseStatus.Completed, proc2.FSTP1);
                    Assert.Equal(MdmWorkOrderMacroPhaseStatus.Failed, proc2.FSTP2);

                    Assert.Equal(MdmCommandStatus.Failed, procd2.FST);

                    inTransaction.Cancel = true;
                })
            .ConfigureAwait(false);
            }
        }

        private IWorkOrderV1Service BuildWorkOrderService(CommandV1DbRepository repoCommands, WarehouseMeterV1DbRepository repoWarehouseMeters, HesPluginV1DbRepository repoPlugins, EnelTwoBeatWSUnitOfWorkMock uow)
        {
            IWorkOrderV1Service woService = null;

            var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
            var repoMasssiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
            var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
            var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
            var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
            var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
            var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

            woService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMasssiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
            { UnitOfWork = uow };

            return woService;
        }

        private async Task CreateAndValidateWorkOrderForEndDeviceConfiguration(bool enabledWs, IWorkOrderV1Service woService, CommandV1DbRepository repoCommands, WarehouseMeterV1DbRepository repoWarehouseMeters, HesPluginV1DbRepository repoPlugins,EnelTwoBeatWSUnitOfWorkMock uow)
        {
            var cancellationToken = CancellationToken.None;
            var externalCompanyCode = "0010";

            MdmServiceKind service = MdmServiceKind.Electric;
            SupplyPointV1DbRepository repoSupply = new SupplyPointV1DbRepository() { UnitOfWork = uow };
            CreateElectricSupplyPointInstalled(service, 1, repoSupply, MdmHesPluginKind.EnelTwoBeat, uow);

            var spid = SearchCreated(service, repoSupply).First();
            string supplyPointCode = spid.Code;
            string meterSerialNumber = spid.Meter.SerialNumber;

            string erpCode = MdmErpCode.TerranovaWorkForce;
            MdmWorkOrderExecutionMode executionMode = MdmWorkOrderExecutionMode.Remote;
            string workOrderCode = MdmWorkOrderCode.EndDeviceConfiguration;

            WorkOrderV1 woCreated = null;
            WorkOrderV1 woLoaded = null;
            CommandV1Constraints cmdConstraints = null;
            List<InternalCommandV1> iCmdItems = null;

            int iterations = 100;
            Guid hesTicket = Guid.NewGuid();
            string requestId = Guid.NewGuid().ToString();

            // Get IWorkOrderV1Service
            #region code for get IWorkOrderV1Service

            var dbMeter = repoWarehouseMeters.Search(new WarehouseMeterV1Constraints() { Service = MdmServiceKind.Electric }, new WarehouseMeterV1Filters() { SerialNumber = new TrnStringArrayFilter(meterSerialNumber) }, new TrnSearchSettingsV1()).Single();
            var dbPlugin = repoPlugins.LoadHesPluginForDevice(dbMeter.Id);
            dbPlugin.AccessTokenUserId = "testTokenUserId";
            dbPlugin.PrimaryAddressFeatures = "EnterLpoInput,LP_REQ_10|EnterLpoOutput,|AcquireLPExecution,|EnterGisDataInput,EMET_REQ_13|EnterGisDataOutput,|AcquireCommissioningExecution,|EnterRROInput,RRO_REQ_10|EnterRROOutput,|AcquireRemoteReadingOrder,|EnterCmoInput,CMO_REQ_11|EnterCmoOutput,|AcquireCmoDataEvent,|PublishDCStandardOutput,|EnterLvnInput,LVN_REQ_11|EnterLvnOutput,|EnterVoltageInterruptionInput,VIRO_REQ_10|EnterVoltageInterruptionOutput,|PublishSpotViroDataExternal,|EnterSpotVoltVarReadingOrderInput,VVRO_REQ_10|EnterSpotVoltVarReadingOrderOutput,|PublishSpotVvroDataExternal";
            dbPlugin.WSUrl = "http://mock.com/writeMeterRegisters";
            if (enabledWs)
            {
                dbPlugin.WSServerFeatures = "WriteMeterRegisters,WMR_REQ_10";
            }
            else
            {
                dbPlugin.WSServerFeatures = "OtherWs,OTH_REQ_10";
            }
            repoPlugins.Update(dbPlugin);

            var mseKey = TrnModelKey.FromId<MSEKEY>(dbMeter.Id, uow.Encryptor);
            var cfgneg = new CFGNEG() { IDN = mseKey.IDN, PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderCompanyCode };
            if (!CFGNEGDB.Exists(cfgneg, uow))
            {
                cfgneg.VALPARAM = "testCompanyCode";
                CFGNEGDB.Create(cfgneg, uow);
            };

            cfgneg = new CFGNEG() { IDN = mseKey.IDN, PARAM = MdmSwSettingConstants.ParamCodeForWorkOrderEnabledCategoriesForCompanyCode };
            if (!CFGNEGDB.Exists(cfgneg, uow))
            {
                cfgneg.VALPARAM = MdmCommandCategory.CustomerManagementOrder.GetDbValue();
                CFGNEGDB.Create(cfgneg, uow);
            }
            else
            {
                cfgneg.VALPARAM = MdmCommandCategory.CustomerManagementOrder.GetDbValue();
                CFGNEGDB.Update(cfgneg, uow);
            }

            #endregion
            //### 1) Create + WorkFlowManager
            #region code for create EndDeviceConfiguration

            bool validateWorkOrder = false;

            string jsonRawContent = null;

            var edc = SampleEnelTwoBeat.BuildWorkOrder_EndDeviceConfiguration(MdmEndDeviceConfigurationCode.Pair, new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1), null);
            jsonRawContent = edc.SerializeAsJson(uow.Context);

            WorkOrderRequestV1 woReq = SampleEnelTwoBeat.BuildWorkOrderRequest(requestId, erpCode, supplyPointCode, meterSerialNumber, externalCompanyCode, workOrderCode, jsonRawContent, executionMode);

            var resultEnqueue = woService.EnqueueForExternalApi(woReq, validateWorkOrder) as TrnDataOutcome<WorkOrderV1>;

            woCreated = resultEnqueue.Data;

            woLoaded = LoadWorkOrder(woService, woCreated.Id);

            bool processCreated = woLoaded != null && woLoaded.RequestId == requestId;
            if (!processCreated)
                AssertTrue(false, "EndDeviceConfiguration process not created");

            cmdConstraints = new CommandV1Constraints()
            {
                WorkOrderId = woLoaded.Id,
                WorkOrderRequestId = woLoaded.RequestId,
            };
            #endregion

            // WorkFlow Manager --> do nothing
            await woService.WorkFlowManagerAsync(iterations, 1, cancellationToken)
               .ConfigureAwait(false);

            woLoaded = LoadWorkOrder(woService, woCreated.Id);
            iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
            bool afterRR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.New, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 0;
            if (!afterRR)
                AssertTrue(false, "WorkFlowManager failed after RR");
            //### END 1)

            //### 2) Validate + WorkFlowManager
            // Validate
            await woService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
               .ConfigureAwait(false);

            woLoaded = LoadWorkOrder(woService, woCreated.Id);
            iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
            bool afterRV = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1;
            if (!afterRV)
                AssertTrue(false, "WorkFlowManager failed after RV");

            // WorkFlow Manager, creates the commands in table M_PROCD
            await woService.WorkFlowManagerAsync(iterations, 1, cancellationToken)
               .ConfigureAwait(false);

            woLoaded = LoadWorkOrder(woService, woCreated.Id);
            iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
            bool beforeRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.New;
            if (!beforeRS)
                AssertTrue(false, "WorkFlowManager failed before RS");
            //### END 2)
        }

        private List<InternalCommandV1> SearchInternalCommand(CommandV1DbRepository repoCommands, CommandV1Constraints constraints)
        {
            return repoCommands.SearchForCommandInfo(constraints, new CommandV1Filters(), new TrnSearchSettingsV1());
        }

        private bool ValidateWorkOrderStatus(WorkOrderV1 wo, MdmWorkOrderStatus woStatus, MdmWorkOrderMacroPhaseStatus woReqStatus, MdmWorkOrderMacroPhaseStatus woExeStatus, MdmWorkOrderMacroPhaseStatus woComStatus)
        {
            return wo.Status == woStatus && wo.MacroPhases.Where(x => x.Kind == MdmWorkOrderMacroPhaseKind.Request).First().Status == woReqStatus
                && wo.MacroPhases.Where(x => x.Kind == MdmWorkOrderMacroPhaseKind.Execution).First().Status == woExeStatus
                && wo.MacroPhases.Where(x => x.Kind == MdmWorkOrderMacroPhaseKind.Communications).First().Status == woComStatus;
        }

        private void CreateElectricSupplyPointInstalled(MdmServiceKind service, int spidCount, ISupplyPointV1Repository repoSupply, MdmHesPluginKind hesPlugin, IMdmUnitOfWork uow)
        {
            WarehouseMeterV1DbRepository repoWarehouse = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
            SupplyPointMeterV1DbRepository repoSupplMeter = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            CompanyMainInfoV1 company = GetDefaultCompany();
            var idn = TrnModelKey.FromId<SINFOKEY>(company.Id, uow.Encryptor).IDN;
            var mplg = SampleORM.CreateSampleM_PLG(hesPlugin, "url", "urlws", uow, idn, true);
            var plugin = new HesPluginMainInfoV1() { Id = mplg.GetId(uow.Encryptor), Description = mplg.DPL };

            for (int i = 0; i < spidCount; i++)
            {
                var supplyPoint = CreateSupplyPoint(service, i, company, repoSupply, uow.Context);
                var warehouseMeter = CreateWarehouseMeter(service, i, company, plugin, repoWarehouse, uow.Context);
                CreateMeterPluginConnection(warehouseMeter.Id, mplg, uow);
                CreateSupplyPointMeter(service, i, repoSupplMeter, supplyPoint, warehouseMeter, uow.Context);
            }
        }

        private void CreateMeterPluginConnection(string deviceId, M_PLG mplg, IMdmUnitOfWork uow)
        {
            var msekey = TrnModelKey.FromId<MSEKEY>(deviceId, uow.Encryptor);
            M_PLGMSEDB.Create(new M_PLGMSE { IDN = msekey.IDN, KSE = msekey.KSE, KPL = mplg.KPL }, uow);
        }

        private SupplyPointV1 CreateSupplyPoint(MdmServiceKind service, int index, CompanyMainInfoV1 company, ISupplyPointV1Repository repoSupply, ITrnContext context)
        {
            string suffix = index < 10 ? $"00{index}" : (index < 1000 ? $"0{index}" : $"{index}");
            SupplyPointV1 supply = new SupplyPointV1();
            supply.Accessibility = MdmAccessibilityKind.Accessible.Wrap();
            supply.Code = $"{TestConstant.PrefixCodute}{suffix}";
            supply.Company = company;
            supply.ConnectionDate = DateTime.Now;
            supply.Id = "";
            supply.IsMaster = false;
            supply.Location = "world";
            supply.MasterCode = supply.Code;
            supply.Note = "";
            supply.Plant = null;
            supply.Position = new PositionV1()
            {
                Id = "xxxx",
                ServedMunicipality = new ServedMunicipalityV1(),
                ServedMunicipalityStreet = new ServedMunicipalityStreetV1(),
                GPSPoint = new GPSPointV1()
            };
            supply.RemovalDate = null;
            supply.Service = service.Wrap();
            return repoSupply.Create(service, supply);
        }

        private WarehouseMeterV1 CreateWarehouseMeter(MdmServiceKind service, int index, CompanyMainInfoV1 company, HesPluginMainInfoV1 plugin, IWarehouseMeterV1Repository repoWarehouse, IMdmContext context)
        {
            string suffix = index < 10 ? $"00{index}" : (index < 1000 ? $"0{index}" : $"{index}");
            WarehouseMeterV1 warehouse = new WarehouseMeterV1();
            warehouse.Brand = $"brand";
            warehouse.CommunicationParameters = new DeviceCommunicationParametersV1();
            warehouse.Company = company;
            warehouse.Description = $"descr {index}";
            warehouse.Digits = 1;
            warehouse.Id = "";
            warehouse.Kind = MdmMeterKind.Meter.Wrap();
            warehouse.MaximumSize = 1000;
            warehouse.MinimumSize = 0;
            warehouse.Model = $"model";
            warehouse.Plugin = plugin;
            warehouse.SerialNumber = $"{TestConstant.EnelGemisPrefix}{suffix}";
            warehouse.RemoteReadingId = "#";
            warehouse.Service = service.Wrap();
            warehouse.Sim = null;
            warehouse.SizeClass = MdmExternalSizeClassKind.Gme.Wrap();
            warehouse.Status = MdmDeviceStatusKind.Available.Wrap();
            return repoWarehouse.Create(service, warehouse);
        }

        private void CreateSupplyPointMeter(MdmServiceKind service, int index, ISupplyPointMeterV1Repository repoSupplMeter,
            SupplyPointV1 supplypoint, WarehouseMeterV1 warehousemeter, IMdmContext context)
        {
            SupplyPointMeterV1 supplMeter = new SupplyPointMeterV1();
            supplMeter.Id = "";
            supplMeter.InstallationDate = DateTime.Now.AddDays(-1);
            supplMeter.Meter = warehousemeter;
            supplMeter.RemovalDate = DateTime.MaxValue;
            supplMeter.SupplyPoint = supplypoint;
            repoSupplMeter.Create(service, supplMeter);
        }

        private static List<SupplyPointExtendedV1> SearchCreated(MdmServiceKind service, SupplyPointV1DbRepository repoSupply)
        {
            var constraints = new SupplyPointV1Constraints() { Service = service };
            var filters = new SupplyPointV1Filters() { Code = new TrnStringArrayFilter() };
            filters.Code.Value = (new string[1] { TestConstant.PrefixCodute }).ToList();
            filters.Code.Mode = TrnFilterMode.Like;
            var spidItems = repoSupply.SearchForExtended(constraints, filters, new TrnSearchSettingsV1());
            return spidItems;
        }

        private static CompanyMainInfoV1 GetDefaultCompany()
        {
            //SINFOKEY keySINFO = new SINFOKEY() { IDN = "0010" };
            //string keySINFOString = keySINFO.GetId(uow.Encryptor);

            return new CompanyMainInfoV1() { Id = "fUl1RRE-MAkqICkkNQ" }; // Sinfo IDN 0010
        }

        private WorkOrderV1 LoadWorkOrder(IWorkOrderV1Service workOrderService, string workOrderId)
        {
            var resultSearch = workOrderService.LoadForApi(workOrderId, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
            return resultSearch.Data.ConvertTo<WorkOrderV1>();
        }
    }
}
