using HesTerranova;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.Tamm;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.WebApi.Data;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalCommandTester : MdmNonParallelTester
    {
        private void MockTerranovaHes(bool result = true, int errorCode = 0, string errorDescription = null)
        {
            CommandV1HesResolver.SetRepository(MdmHesPluginKind.Terranova,
                    (InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow) =>
                    {
                        var channelISacService = new Mock<HesTerranova.ISACService>();

                        channelISacService.Setup(tt => tt.ConfiguraPdrMultipli(It.IsAny<ConfiguraPdrMultipliRequest>())).Returns((HesTerranova.ConfiguraPdrMultipliRequest request) =>
                                        {
                                            HesTerranova.ConfiguraPdrMultipliResponse response = new ConfiguraPdrMultipliResponse();

                                            List<HesTerranova.CommandRequestResult> tmp = new List<CommandRequestResult>();
                                            foreach (var item in request.requests)
                                            {
                                                if (result)
                                                    tmp.Add(new CommandRequestResult() { TKT = item.requestedTicket, error_code = 0 });
                                                else
                                                    tmp.Add(new CommandRequestResult() { TKT = item.requestedTicket, error_code = errorCode, error_description = errorDescription });
                                            }

                                            response.ConfiguraPdrMultipliResult = tmp.ToArray();
                                            return response;
                                        });

                        var mockHesTerranovaRepo = MockUtils.CreateCommandV1HesTerranovaRepositoryMock(plugin, uow, channelISacService);
                        return mockHesTerranovaRepo.Object;
                    });
        }

        [Theory(DisplayName = "0016 - #1 - Creazione Comando di tipo Sincro Clock Forzata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0016_TestCase1_ClockSynchronizationCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    //Not synchronization flag
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_MSEEX set NCLK = 'X' where IDN = '{cmdSetup.Mse.IDN}' and KSE = '{cmdSetup.Mse.KSE}'");
                    Assert.True(qb.Execute() == 1, "Failed to set M_MSEEX.NCLK = 'X'");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleClockSynchronizationWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscm = load();

                    AssertTrue(iscm.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscm = load();

                    AssertTrue(iscm.Status == MdmStandAloneCommandStatus.Failed);
                    AssertTrue(iscm.FailureInfo.Message == "The command cannot be performed on this meter");
                    AssertTrue(iscm.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    //Invio con metodo obsoleto
                    var enqueueForhesCmds = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);

                    AssertTrue(enqueueForhesCmds.IsNullOrEmpty());

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0016 - #2 - Creazione Comando di tipo Sincro Clock Forzata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0016_TestCase2_ClockSynchronizationCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "M_PROCD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleClockSynchronizationWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "SET_CLOCK";
                    string expectedTrnHesCommandValue = "0";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

                    DateTime executionDate = DateTime.Now;

                    var cmdContentUpdate = new TammHesCommandActionRequestV1()
                    {
                        DeliveredDate = DateTime.Now,
                        ExecutionDate = executionDate,
                        ExternalId = iscmd.HesCommand.HesTicket.ToString(),
                        Status = MdmCommandRequestedStatus.Completed,
                    };
                    var controller = new HesTammCommandV1Controller(uow).SetupForTest();
                    var result = controller.UpdateForDataSet(new TammHesCommandActionRequestV1[] { cmdContentUpdate }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Completed);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0016 - #3 - Creazione Comando di tipo Sincro Clock Forzata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0016_TestCase3_ClockSynchronizationCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "M_PROCD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleClockSynchronizationWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "SET_CLOCK";
                    string expectedTrnHesCommandValue = "0";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

                    DateTime executionDate = DateTime.Now;

                    var cmdContentUpdate = new TammHesCommandActionRequestV1()
                    {
                        DeliveredDate = DateTime.Now,
                        ExecutionDate = executionDate,
                        ExternalId = iscmd.HesCommand.HesTicket.ToString(),
                        Status = MdmCommandRequestedStatus.Failed,
                        FailureInfo = new FailureInfoV1()
                        {
                            Message = "Generic error"
                        }
                    };
                    var controller = new HesTammCommandV1Controller(uow).SetupForTest();
                    var result = controller.UpdateForDataSet(new TammHesCommandActionRequestV1[] { cmdContentUpdate }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Failed);
                    AssertTrue(iscmd.FailureInfo.Message == cmdContentUpdate.FailureInfo.Message);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0017 - #1 - Creazione Comando di tipo Recupero curva parziale per sostituzione meter"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0017_TestCase1_PartialLoadProfileRecoveryCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSamplePartialLoadProfileRecoveryWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "TODAY_LOAD_PROFILE";
                    string expectedTrnHesCommandValue = "0";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

                    DateTime executionDate = DateTime.Now;

                    var cmdContentUpdate = new TammHesCommandActionRequestV1()
                    {
                        DeliveredDate = DateTime.Now,
                        ExecutionDate = executionDate,
                        ExternalId = iscmd.HesCommand.HesTicket.ToString(),
                        Status = MdmCommandRequestedStatus.Completed,
                    };
                    var controller = new HesTammCommandV1Controller(uow).SetupForTest();
                    var result = controller.UpdateForDataSet(new TammHesCommandActionRequestV1[] { cmdContentUpdate }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Completed);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0017 - #2 - Creazione Comando di tipo Recupero curva parziale per sostituzione meter"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0017_TestCase2_PartialLoadProfileRecoveryCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "M_PROCD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSamplePartialLoadProfileRecoveryWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "TODAY_LOAD_PROFILE";
                    string expectedTrnHesCommandValue = "0";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);

                    DateTime executionDate = DateTime.Now;

                    var cmdContentUpdate = new TammHesCommandActionRequestV1()
                    {
                        DeliveredDate = DateTime.Now,
                        ExecutionDate = executionDate,
                        ExternalId = iscmd.HesCommand.HesTicket.ToString(),
                        Status = MdmCommandRequestedStatus.Failed,
                        FailureInfo = new FailureInfoV1()
                        {
                            Message = "Generic error"
                        }
                    };
                    var controller = new HesTammCommandV1Controller(uow).SetupForTest();
                    var result = controller.UpdateForDataSet(new TammHesCommandActionRequestV1[] { cmdContentUpdate }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Failed);
                    AssertTrue(iscmd.FailureInfo.Message == cmdContentUpdate.FailureInfo.Message);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0018 - #1 - Creazione Comando di tipo Forza chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0018_TestCase1_OutboundCallCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uowDC = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "CALL";
                    string expectedTrnHesCommandValue = "X";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Pending);

                    var deviceCommunication = new DeviceCommunicationSessionStatisticsRawDataV1()
                    {
                        Source = cmdSetup.Device.RemoteReadingId,
                        Date = DateTime.Now,
                        Mode = MdmDeviceCommunicationMode.Async,
                        Result = MdmDeviceCommunicationResult.Success,
                        LastHesStrategyStep = HesStrategyStepKind.Logout,
                        CommandExternalId = iscmd.HesCommand.HesTicket.Value.ToString(),
                    };
                    var controller = new HesDeviceCommunicationSessionStatisticsV1Controller(uowDC).SetupForTest();
                    var result = controller.EnqueueForDataSet(new DeviceCommunicationSessionStatisticsRawDataV1[] { deviceCommunication }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>;
                    var response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Completed);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0018 - #2 - Creazione Comando di tipo Forza chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0018_TestCase2_OutboundCallCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "CALL";
                    string expectedTrnHesCommandValue = "X";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    int hesErrorCode = 1;
                    string hesErrorDescription = "Generic error";
                    MockTerranovaHes(false, hesErrorCode, hesErrorDescription);
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Failed);
                    AssertTrue(iscmd.FailureInfo.Message == $"{hesErrorCode}{TrnSeparators.ValuesSeparator}{hesErrorDescription}");
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0018 - #3 - Creazione Comando di tipo Forza chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0018_TestCase3_OutboundCallCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uowDC = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "CALL";
                    string expectedTrnHesCommandValue = "X";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Pending);

                    var deviceCommunication = new DeviceCommunicationSessionStatisticsRawDataV1()
                    {
                        Source = cmdSetup.Device.RemoteReadingId,
                        Date = DateTime.Now,
                        Mode = MdmDeviceCommunicationMode.Async,
                        Result = MdmDeviceCommunicationResult.Failed,
                        FailReason = MdmDeviceCommunicationFailReason.HostNotResponding,
                        CommandExternalId = iscmd.HesCommand.HesTicket.Value.ToString(),
                    };
                    var controller = new HesDeviceCommunicationSessionStatisticsV1Controller(uowDC).SetupForTest();
                    var result = controller.EnqueueForDataSet(new DeviceCommunicationSessionStatisticsRawDataV1[] { deviceCommunication }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>;
                    var response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Failed);
                    string errorMessage = MdmDeviceCommunicationFailReason.HostNotResponding.Wrap(uow.Context).Description;
                    AssertTrue(iscmd.FailureInfo.Message == errorMessage);
                    AssertTrue(iscmd.HesCommand.FailureInfo.Message == errorMessage);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0018 - #4 - Creazione Comando di tipo Forza chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0018_TestCase4_OutboundCallCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uowDC = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "CALL";
                    string expectedTrnHesCommandValue = "X";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Pending);

                    var deviceCommunication = new DeviceCommunicationSessionStatisticsRawDataV1()
                    {
                        Source = cmdSetup.Device.RemoteReadingId,
                        Date = DateTime.Now,
                        Mode = MdmDeviceCommunicationMode.Async,
                        Result = MdmDeviceCommunicationResult.PartialSuccess,
                        LastHesStrategyStep = HesStrategyStepKind.Readings,
                        CommandExternalId = iscmd.HesCommand.HesTicket.Value.ToString(),
                    };
                    var controller = new HesDeviceCommunicationSessionStatisticsV1Controller(uowDC).SetupForTest();
                    var result = controller.EnqueueForDataSet(new DeviceCommunicationSessionStatisticsRawDataV1[] { deviceCommunication }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>;
                    var response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Failed);
                    string errorMessage = uow.Context.Resources.GetResource("FailedStepMask", uow.Context.User.GetCultureInfo()) + deviceCommunication.LastHesStrategyStep.Wrap(uow.Context).Description;
                    AssertTrue(iscmd.FailureInfo.Message == errorMessage);
                    AssertTrue(iscmd.HesCommand.FailureInfo.Message == errorMessage);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0018 - #5 - Creazione Comando di tipo Forza chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0018_TestCase5_OutboundCallCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uowDC = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "CALL";
                    string expectedTrnHesCommandValue = "X";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Pending);

                    var deviceCommunication = new DeviceCommunicationSessionStatisticsRawDataV1()
                    {
                        Source = cmdSetup.Device.RemoteReadingId,
                        Date = DateTime.Now,
                        Mode = MdmDeviceCommunicationMode.Async,
                        Result = MdmDeviceCommunicationResult.PartialSuccess,
                        HesStrategyCompletedSteps = new List<HesStrategyStepKind>() { HesStrategyStepKind.Identification, HesStrategyStepKind.Login },
                        LastHesStrategyStep = HesStrategyStepKind.Clock,
                        CommandExternalId = iscmd.HesCommand.HesTicket.Value.ToString(),
                    };
                    var controller = new HesDeviceCommunicationSessionStatisticsV1Controller(uowDC).SetupForTest();
                    var result = controller.EnqueueForDataSet(new DeviceCommunicationSessionStatisticsRawDataV1[] { deviceCommunication }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>;
                    var response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Failed);
                    string errorMessage = uow.Context.Resources.GetResource("StepsSuccessfullyExecutedMask", uow.Context.User.GetCultureInfo()) + new string[] { HesStrategyStepKind.Identification.Wrap(uow.Context).Description, HesStrategyStepKind.Login.Wrap(uow.Context).Description }.SafeJoin(",") +
                    " - " + uow.Context.Resources.GetResource("FailedStepMask", uow.Context.User.GetCultureInfo()) + deviceCommunication.LastHesStrategyStep.Wrap(uow.Context).Description;
                    AssertTrue(iscmd.FailureInfo.Message == errorMessage);
                    AssertTrue(iscmd.HesCommand.FailureInfo.Message == errorMessage);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0018 - #6 - Creazione Comando di tipo Forza chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task FunctionalTest_0018_TestCase6_OutboundCallCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uowDC = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(uow))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", null, null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.RequestId = "ReqId";
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = null;

                    var enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<IInternalStandAloneCommandV1> load = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                        return cmd;
                    };

                    var iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.New);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    string expectedTrnHesCommandCode = "CALL";
                    string expectedTrnHesCommandValue = "X";

                    //Verifica metodo Obsoleto
                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);
                    AssertTrue(sentCommands != null && sentCommands.Count() == 1 && sentCommands.Count(y => y.Command.Id == iscmd.HesCommand.Id) == 1);

                    var configuraPdr = CommandV1HesTerranovaMappingHelper.BuildRequestForSingleSending(sentCommands.First().Command, uow.Context);
                    AssertTrue(configuraPdr.idtlt == cmdSetup.Device.RemoteReadingId);
                    AssertTrue(configuraPdr.requestedTicket.Value == iscmd.HesCommand.HesTicket.Value);
                    AssertTrue(configuraPdr.param.Nome == expectedTrnHesCommandCode);
                    AssertTrue(configuraPdr.param.Valore == expectedTrnHesCommandValue);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"update M_CMD set FST = 'N', DTRS = null, DATRS = null, DATAR = null, DTAR = null");
                    int affectedRowsCount = qb.Execute();
                    //

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Pending);

                    var deviceCommunication = new DeviceCommunicationSessionStatisticsRawDataV1()
                    {
                        Source = cmdSetup.Device.RemoteReadingId,
                        Date = DateTime.Now,
                        Mode = MdmDeviceCommunicationMode.Async,
                        Result = MdmDeviceCommunicationResult.Success,
                        LastHesStrategyStep = HesStrategyStepKind.Logout,
                        HesStrategyCompletedSteps = EnumHelper.GetConstants<HesStrategyStepKind>().ToList(),
                        CommandExternalId = iscmd.HesCommand.HesTicket.Value.ToString(),
                    };
                    var controller = new HesDeviceCommunicationSessionStatisticsV1Controller(uowDC).SetupForTest();
                    var result = controller.EnqueueForDataSet(new DeviceCommunicationSessionStatisticsRawDataV1[] { deviceCommunication }, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>;
                    var response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    iscmd = load();
                    AssertTrue(iscmd.HesCommand.Status == MdmCommandStatus.Received);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmd = load();

                    AssertTrue(iscmd.Status == MdmStandAloneCommandStatus.Completed);
                    AssertTrue(iscmd.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
