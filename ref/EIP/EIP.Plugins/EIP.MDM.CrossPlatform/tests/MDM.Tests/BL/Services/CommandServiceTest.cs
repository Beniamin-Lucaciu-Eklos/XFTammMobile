using HesTerranova;
using Moq;
using NPOI.SS.Formula.Functions;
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
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.Tamm;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public partial class CommandServiceTest : MdmNonParallelTester
    {
        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task PreparatoryCommandAsync(CancellationToken cancellationToken)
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

                    var cmdSetup1 = new StandAloneCommandEnvironmentSetup();
                    cmdSetup1.Create(uow, setupService, setupIdn, setupIdnex, "123456", "codute1", null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    var cmdSetup2 = new StandAloneCommandEnvironmentSetup();
                    cmdSetup2.Create(uow, setupService, setupIdn, setupIdnex, "7891011", "codute2", null, null, setupPlugin, cmdSetup1.Sinfo, cmdSetup1.Mplg, "ACTARIS", "7891011");

                    SINFO setupSinfo = cmdSetup1.Sinfo;
                    M_PLG setupMplg = cmdSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup1.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var requestForPreparatoryCommand = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    requestForPreparatoryCommand.RequestId = "ReqIdPreparatory";
                    requestForPreparatoryCommand.TargetExternalId = cmdSetup1.Device.SerialNumber;
                    requestForPreparatoryCommand.SupplyPointCode = null;

                    var enqueuedPreparatoryCommand = serviceCmd.EnqueueForWebApi(requestForPreparatoryCommand);

                    var requestForSecondaryCommand = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    requestForSecondaryCommand.RequestId = "ReqIdSecondary";
                    requestForSecondaryCommand.TargetExternalId = cmdSetup2.Device.SerialNumber;
                    requestForSecondaryCommand.SupplyPointCode = null;
                    requestForSecondaryCommand.PreparatoryId = enqueuedPreparatoryCommand.Data.Id;

                    var enqueuedSecondaryCommand = serviceCmd.EnqueueForWebApi(requestForSecondaryCommand);

                    Func<IInternalStandAloneCommandV1> loadPreparatory = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(enqueuedPreparatoryCommand.Data.Id);
                        return cmd;
                    };

                    Func<IInternalStandAloneCommandV1> loadSecondary = () =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(enqueuedSecondaryCommand.Data.Id);
                        return cmd;
                    };

                    var cmdPreparatory = loadPreparatory();
                    var cmdSecondary = loadSecondary();

                    Assert.Null(cmdPreparatory.PreparatoryId);
                    Assert.NotNull(cmdSecondary.PreparatoryId);
                    Assert.Equal(cmdSecondary.PreparatoryId, cmdPreparatory.Id);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).ConfigureAwait(false);

                    cmdPreparatory = loadPreparatory();
                    cmdSecondary = loadSecondary();

                    Assert.True(cmdPreparatory.Status == MdmStandAloneCommandStatus.Created);
                    Assert.True(cmdSecondary.Status == MdmStandAloneCommandStatus.WaitingForLinkedCommandOutcome);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).ConfigureAwait(false);

                    cmdPreparatory = loadPreparatory();
                    cmdSecondary = loadSecondary();

                    Assert.True(cmdPreparatory.Status == MdmStandAloneCommandStatus.Created);
                    Assert.True(cmdSecondary.Status == MdmStandAloneCommandStatus.WaitingForLinkedCommandOutcome);

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    int hesErrorCode = 1;
                    string hesErrorDescription = "Generic error";
                    MockTerranovaHes(false, hesErrorCode, hesErrorDescription);
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).ConfigureAwait(false);

                    cmdPreparatory = loadPreparatory();
                    cmdSecondary = loadSecondary();

                    Assert.True(cmdPreparatory.Status == MdmStandAloneCommandStatus.Failed);
                    Assert.True(cmdSecondary.Status == MdmStandAloneCommandStatus.WaitingForLinkedCommandOutcome);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    cmdPreparatory = loadPreparatory();
                    cmdSecondary = loadSecondary();

                    Assert.True(cmdPreparatory.Status == MdmStandAloneCommandStatus.Failed);
                    Assert.True(cmdSecondary.Status == MdmStandAloneCommandStatus.Created);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task SendDatasetWithNotSupportedCommandToTerranovaHesAsync(CancellationToken cancellationToken)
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
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, "123456", "codute", null, null, setupPlugin, null, null, "ACTARIS", "123456");

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatTechnicalDataInterfaceRemoteManagementSystem);

                    var requestForOutboundCallCmd = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    requestForOutboundCallCmd.RequestId = "ReqId1";
                    requestForOutboundCallCmd.TargetExternalId = cmdSetup.Device.SerialNumber;
                    requestForOutboundCallCmd.SupplyPointCode = null;

                    var requestForUnsendableCmd = SampleDto.BuildSampleInterruptionsReadingWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    requestForUnsendableCmd.RequestId = "ReqId2";
                    requestForUnsendableCmd.TargetExternalId = cmdSetup.Device.SerialNumber;
                    requestForUnsendableCmd.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    var enqueuedOutboundCall = serviceCmd.EnqueueForWebApi(requestForOutboundCallCmd);
                    var commandOutboundCall = enqueuedOutboundCall.Data;
                    string sacmdOutboundCallId = commandOutboundCall.Id;

                    var enqueuedUnsendableCmd = serviceCmd.EnqueueForWebApi(requestForUnsendableCmd);
                    var commandUnsendable = enqueuedUnsendableCmd.Data;
                    string sacmdUnsendableId = commandUnsendable.Id;

                    AssertTrue(enqueuedOutboundCall.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(enqueuedUnsendableCmd.Info.Status == TrnDataOutcomeStatus.Success);

                    Func<string, IInternalStandAloneCommandV1> load = (id) =>
                    {
                        var cmd = serviceCmd.LoadForStandAloneCommandExtended(id);
                        return cmd;
                    };

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                            ConfigureAwait(false);

                    var iscmdOutboundCall = load(sacmdOutboundCallId);
                    var iscmdUnsendable = load(sacmdUnsendableId);

                    AssertTrue(iscmdOutboundCall.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmdOutboundCall.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmdOutboundCall.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    AssertTrue(iscmdUnsendable.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(iscmdUnsendable.FailureInfo?.Message.IsNullOrEmpty() ?? true);
                    AssertTrue(iscmdUnsendable.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    //Mock chiamata sac utilizzando metodo invocato da servizio virtuale
                    MockTerranovaHes();
                    await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);
                    //

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).
                        ConfigureAwait(false);

                    iscmdOutboundCall = load(sacmdOutboundCallId);
                    iscmdUnsendable = load(sacmdUnsendableId);

                    AssertTrue(iscmdOutboundCall.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(iscmdOutboundCall.FailureInfo?.Message.IsNullOrEmpty() ?? true);

                    AssertTrue(iscmdUnsendable.Status == MdmStandAloneCommandStatus.Failed);
                    AssertTrue(!iscmdUnsendable.FailureInfo.Message.IsNullOrEmpty());
                    AssertTrue(iscmdUnsendable.FailureInfo.Code == MdmStandAloneCommandErrorCode.GenericError);

                    inTransaction.Cancel = true;
                });
            }
        }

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

        [Fact]
        public void CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROCLOG");

                    var qc = new QueueCommandV1();
                    qc.Command = new InternalCommandHesV1()
                    {
                        WorkOrder = new WorkOrderMainInfoV1()
                        {
                            Id = new M_PROCKEY() { IDN = SampleORM.SampleIDN, KPROC = SampleORM.SampleKey6Numbers }.GetId(uow.Encryptor),
                        },
                        Code = MdmCommandCode.OutboundCallingSlotsConfiguration
                    };

                    //Case undelivered
                    qc.EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = null, FailureInfo = new CommandFailureInfoV1() { Code = "X", Message = "Y" } };
                    var items = uow.Telemanagement.Command.CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded(qc);

                    Assert.Single(items);
                    var log = items.First();
                    AssertTrue(log.Outcome == false);
                    AssertTrue(log.MacroPhase.Value == MdmWorkOrderMacroPhaseKind.Execution);
                    AssertTrue(log.Phase == MdmWorkOrderPhaseKind.RequestSent);
                    AssertTrue(log.FailureInfo.Code == qc.EnqueuingResponse.FailureInfo.Code);
                    AssertTrue(log.FailureInfo.Message == qc.EnqueuingResponse.FailureInfo.Message);

                    CleanUpDbTables(uow, "M_PROCLOG");

                    //Case delivered
                    qc.EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = MdmCommandRequestedStatus.Delivered };
                    items = uow.Telemanagement.Command.CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded(qc);

                    Assert.Single(items);
                    log = items.First();
                    AssertTrue(log.Outcome == true);
                    AssertTrue(log.MacroPhase.Value == MdmWorkOrderMacroPhaseKind.Execution);
                    AssertTrue(log.Phase == MdmWorkOrderPhaseKind.RequestSent);
                    AssertTrue(log.FailureInfo == null || log.FailureInfo.Code.IsNullOrEmpty());
                    AssertTrue(log.FailureInfo == null || log.FailureInfo.Message.IsNullOrEmpty());

                    CleanUpDbTables(uow, "M_PROCLOG");

                    //Case completed
                    qc.EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = MdmCommandRequestedStatus.Completed };
                    items = uow.Telemanagement.Command.CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded(qc);

                    Assert.Single(items);
                    log = items.First();
                    AssertTrue(log.Outcome == true);
                    AssertTrue(log.MacroPhase.Value == MdmWorkOrderMacroPhaseKind.Execution);
                    AssertTrue(log.Phase == MdmWorkOrderPhaseKind.RequestSent);
                    AssertTrue(log.FailureInfo == null || log.FailureInfo.Code.IsNullOrEmpty());
                    AssertTrue(log.FailureInfo == null || log.FailureInfo.Message.IsNullOrEmpty());

                    CleanUpDbTables(uow, "M_PROCLOG");

                    qc.EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = MdmCommandRequestedStatus.Failed, FailureInfo = new CommandFailureInfoV1() { Code = "X", Message = "Y" } };
                    items = uow.Telemanagement.Command.CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded(qc);

                    AssertTrue(items.Count == 2);
                    var logSent = items[0];
                    var logReceived = items[1];
                    AssertTrue(logSent.Outcome == true);
                    AssertTrue(logSent.MacroPhase.Value == MdmWorkOrderMacroPhaseKind.Execution);
                    AssertTrue(logSent.Phase == MdmWorkOrderPhaseKind.RequestSent);
                    AssertTrue(logSent.FailureInfo == null || log.FailureInfo.Code.IsNullOrEmpty());
                    AssertTrue(logSent.FailureInfo == null || log.FailureInfo.Message.IsNullOrEmpty());

                    AssertTrue(logReceived.Outcome == false);
                    AssertTrue(logReceived.MacroPhase.Value == MdmWorkOrderMacroPhaseKind.Execution);
                    AssertTrue(logReceived.Phase == MdmWorkOrderPhaseKind.OutcomeReceived);
                    AssertTrue(logReceived.FailureInfo.Code == qc.EnqueuingResponse.FailureInfo.Code);
                    AssertTrue(logReceived.FailureInfo.Message == qc.EnqueuingResponse.FailureInfo.Message);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_AddSubstationToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetTammAddSubstationToHesWithFailedOutcomeWorkflowData()
        {
            yield return new object[] { "<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterLvnResponseList to:company=\"edyna\" to:informationAboutTheError=\"The submitted XML that does not comply to the XSD (XML Schema)\" to:requestListIdentifier=\"HESTICKET\" to:responseStatus=\"ERROR\" xmlns:to=\"http://twobeat.enel.com/enterlvn/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/enterlvn/types/1.1 EnterLVNResponse11.xsd \"></to:enterLvnResponseList>", CancellationToken.None };
            yield return new object[] { "<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterLvnResponseList to:company=\"edyna\" to:requestListIdentifier=\"\" to:responseStatus=\"FAILED\" xmlns:to=\"http://twobeat.enel.com/enterlvn/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/enterlvn/types/1.1 EnterLVNResponse11.xsd \"> <to:enterLvnResponse to:errorCode=\"EL05\" to:errorReason=\"LVS does not exist. The request from the external system references an LVS that does not exist in the TWOBEAT System.\" to:itemId=\"0\" to:operationType=\"InsertLVS\" to:replyId=\"HESTICKET\" to:result=\"FAILED\" /></to:enterLvnResponseList>", CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetTammAddSubstationToHesWithFailedOutcomeWorkflowData))]
        public async Task Tamm_AddSubstationToHes_EnelTwoBeat_FailedOutcomeWorkflow_Async(string xmlResponse, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    TrnDataOutcome<WebStandAloneCommandV1> enqueued = null;

                    Assert.Throws<TrnUnauthorizedResourceException>(() => serviceCmd.EnqueueForWebApi(request));

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);

                    enqueued = serviceCmd.EnqueueForWebApi(request);
                    var command = enqueued.Data;
                    string standAlonecommandId = command.Id;

                    AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);
                    ValidateEnqueueCommand(setupCompany, request, command);

                    var filters = new StandAloneCommandV1Filters() { };
                    var settings = new TrnSearchSettingsV1();

                    var commands = serviceCmd.SearchForWebStandAloneCommands(filters, settings);

                    AssertTrue(commands.Count == 1);
                    ValidateCommand(setupCompany, request, commands.First());

                    var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

                    ValidateCommand(setupCompany, request, isaCmd);
                    AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Validated);
                    AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                    AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(!isaCmd.HesCommand.Id.IsNullOrEmpty());
                    AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.New);
                    AssertTrue(isaCmd.HesCommand.TargetKind == MdmCommandTargetKind.Substation);
                    AssertTrue(isaCmd.HesCommand.TargetExternalId == request.TargetExternalId);

                    var enqueueForhesCmds = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);

                    AssertTrue(enqueueForhesCmds != null && enqueueForhesCmds.Count() >= 1 && enqueueForhesCmds.Where(y => y.Command.Id == isaCmd.HesCommand.Id)?.Count() == 1);

                    var enqueueHesCmd = enqueueForhesCmds.Where(y => y.Command.Id == isaCmd.HesCommand.Id).First();

                    AssertTrue(enqueueHesCmd.Command.HesTicket.HasValue);

                    var sentContent = new CommandRequestContentV1 { Raw = "sentrawcontent", Address = "Address", Target = MdmCommandRequestTarget.EnelTwoBeatEnterLVNRequest };
                    var cmdSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = isaCmd.HesCommand.Id, RawContent = sentContent.TrySerializeAsJson(uow.Context), Ticket = isaCmd.HesCommand.HesTicket };

                    var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
                    commandsSentInfo.Add(cmdSentInfo);

                    var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
                    AssertTrue(updatedCmds == 1);

                    isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                    AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
                    AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);
                    Validate(isaCmd.HesCommand.RequestSentDate, cmdSentInfo.Date);
                    Validate(isaCmd.HesCommand.RequestContent.Raw, sentContent.Raw);
                    AssertTrue(isaCmd.HesCommand.RequestContent.Target == sentContent.Target);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                    AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);

                    xmlResponse = xmlResponse.Replace("HESTICKET", isaCmd.HesCommand.HesTicket.Value.ToString());
                    var parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterLvnResponseQueueName, xmlResponse);
                    parsedCommands.ForEach(x =>
                        repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
                    );

                    isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                    AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
                    AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Received);
                    AssertTrue(!isaCmd.HesCommand.OutcomeContent.Raw.IsNullOrEmpty());
                    AssertTrue(isaCmd.HesCommand.OutcomeContent.Source == MdmCommandOutcomeSource.EnelTwoBeatEnterLVNResponse);
                    AssertTrue(isaCmd.HesCommand.OutcomeDate.HasValue);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                    AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Failed);
                    AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Failed);
                    AssertTrue(isaCmd.HesCommand.ExecutionDate.HasValue);
                    AssertTrue(!isaCmd.FailureInfo.Code.IsNullOrEmpty());
                    AssertTrue(!isaCmd.FailureInfo.Message.IsNullOrEmpty());
                    AssertTrue(!isaCmd.HesCommand.FailureInfo.Code.IsNullOrEmpty());
                    AssertTrue(!isaCmd.HesCommand.FailureInfo.Message.IsNullOrEmpty());
                    AssertTrue(isaCmd.EndDate.HasValue);
                    AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

                    var webCommand = serviceCmd.SearchForStandAloneCommandWebApi(filters, settings).Data.ConvertTo<List<WebStandAloneCommandV1>>().First();
                    AssertTrue(webCommand.ExecutionDate.HasValue);
                    Validate(webCommand.ExecutionDate, isaCmd.HesCommand.ExecutionDate);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_UpdateSubstationToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleUpdateSubstationToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_RemoveSubstationFromHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleRemoveSubstationFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_AddTransformerToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddTransformerToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_RemoveTransformerFromHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleRemoveTransformerFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_AddSupplyPointToTransformerLinkToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddSupplyPointToTransformerLinkToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    var ute = SampleORM.BuildSampleUTE(request.Service.Value, uow.Context, setupIdn, request.SupplyPointCode);
                    SampleORM.CreateSampleUTE(uow, ute);

                    await Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_RemoveSupplyPointToTransformerLinkFromHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleRemoveSupplyPointToTransformerLinkFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    var ute = SampleORM.BuildSampleUTE(request.Service.Value, uow.Context, setupIdn, request.SupplyPointCode);
                    SampleORM.CreateSampleUTE(uow, ute);

                    await Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task Tamm_InterruptionsReading_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleInterruptionsReadingWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    var ute = SampleORM.BuildSampleUTE(request.Service.Value, uow.Context, setupIdn, request.SupplyPointCode);
                    ute = SampleORM.CreateSampleUTE(uow, ute);

                    var mse = SampleORM.BuildSampleMSE(request.Service.Value, uow.Context, setupIdn, request.TargetExternalId);
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    await Tamm_ViroVvro_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, setupCompany, setupIdn, request, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_InterruptionsReading_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleInterruptionsReadingTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var ute = SampleORM.BuildSampleUTE(request.Service.Value, uow.Context, setupIdn, request.SupplyPointCode);
                    ute = SampleORM.CreateSampleUTE(uow, ute);

                    var mse = SampleORM.BuildSampleMSE(request.Service.Value, uow.Context, setupIdn, request.TargetExternalId);
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_ViroVvro_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_VoltageVariationsReading_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleVoltageVariationTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var ute = SampleORM.BuildSampleUTE(request.Service.Value, uow.Context, setupIdn, request.SupplyPointCode);
                    ute = SampleORM.CreateSampleUTE(uow, ute);

                    var mse = SampleORM.BuildSampleMSE(request.Service.Value, uow.Context, setupIdn, request.TargetExternalId);
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_ViroVvro_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_AddTransformerToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddTransformerToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_AddTransformerToHes_EnelTwoBeat_FailedErpCommunicationWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddTransformerToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound;

                    string standAloneCommandId = await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                                                    .ConfigureAwait(false);

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandServiceWithFakeEipAuthToken(uow, repoCommands, repoEnelTwoBeatXml, null, wacMDMW);

                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo;
                    await ErpCommunicationWorkFlowAsync(serviceCmd, standAloneCommandId, wacMDMW, cancellationToken)
                            .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_AddSubstationToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddSubstationToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, cancellationToken)
                            .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_AddSupplyPointToTransformerLinkToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleAddSupplyPointToTransformerLinkToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var ute = SampleORM.BuildSampleUTE(request.Service.Value, uow.Context, setupIdn, request.SupplyPointCode);
                    SampleORM.CreateSampleUTE(uow, ute);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                            .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_RemoveSupplyPointToTransformerLinkFromHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleRemoveSupplyPointToTransformerLinkFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var ute = SampleORM.BuildSampleUTE(request.Service.Value, uow.Context, setupIdn, request.SupplyPointCode);
                    SampleORM.CreateSampleUTE(uow, ute);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                            .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_UpdateSubstationToHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleUpdateSubstationToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_RemoveSubstationFromHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleRemoveSubstationFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task TerranovaWorkForce_RemoveTransformerFromHes_EnelTwoBeat_CompletedOutcomeWorkflow_Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    var request = SampleDto.BuildSampleRemoveTransformerFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                    await Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(uow, wacMDMW, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task ExpiredStandAloneCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);

                    TrnDataOutcome<WebStandAloneCommandV1> enqueued = null;

                    var request1 = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    enqueued = serviceCmd.EnqueueForWebApi(request1);
                    var command1 = enqueued.Data;
                    string standAlonecommandId1 = command1.Id;

                    var request2 = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    enqueued = serviceCmd.EnqueueForWebApi(request2);
                    var command2 = enqueued.Data;
                    string standAlonecommandId2 = command2.Id;

                    var scmd2 = M_SCMDDB.Load(TrnModelKey.FromId<M_SCMD>(standAlonecommandId2, uow.Encryptor), uow);
                    scmd2.DTE = DateTime.Now.AddDays(-1);
                    M_SCMDDB.Update(scmd2, uow);

                    await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                           .ConfigureAwait(false);

                    var isaCmd1 = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId1);
                    AssertTrue(isaCmd1.Status != MdmStandAloneCommandStatus.Failed);

                    var isaCmd2 = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId2);
                    AssertTrue(isaCmd2.Status == MdmStandAloneCommandStatus.Failed);
                    AssertTrue(isaCmd2.FailureInfo.Code == MdmCommandErrorCode.Expired);
                    AssertTrue(isaCmd2.EndDate.HasValue);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private async Task Tamm_ViroVvro_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(CommandV1UnitOfWork uow, CompanyMainInfoV1 setupCompany, string setupIdn, WebStandAloneCommandRequestV1 request, CancellationToken cancellationToken)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            var enelTBTarget = request.Code == MdmCommandCode.InterruptionsReading ? MdmCommandRequestTarget.EnelTwoBeatEnterViroRequest : MdmCommandRequestTarget.EnelTwoBeatEnterVvroRequest;

            CleanUpDbTables(uow, "M_SCMD", "M_CMD");

            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
            var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

            TrnDataOutcome<WebStandAloneCommandV1> enqueued = null;

            Assert.Throws<TrnUnauthorizedResourceException>(() => serviceCmd.EnqueueForWebApi(request));

            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatTechnicalDataInterfaceRemoteManagementSystem);

            enqueued = serviceCmd.EnqueueForWebApi(request);
            var command = enqueued.Data;
            string standAlonecommandId = command.Id;

            AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);
            ValidateEnqueueCommand(setupCompany, request, command);

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            var commands = serviceCmd.SearchForWebStandAloneCommands(filters, settings);

            AssertTrue(commands.Count == 1);
            ValidateCommand(setupCompany, request, commands.First());

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            if (cmdSettings.IsValidationNeeded)
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.New);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }
            else
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Validated);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }

            await ViroVvro_EnelTwoBeat_FromValidationToProcessOutcomeWorkFlow_Async(standAlonecommandId, request, uow, repoEnelTwoBeatXml, repoCommands, serviceCmd, serviceWo, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);
        }

        private async Task<string> Erp_ViroVvro_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(CommandV1UnitOfWork uow, TerranovaWorkForceV1WebApiClientMock wacTerranovaWorkForce, CompanyMainInfoV1 setupCompany, string setupIdn, StandAloneCommandRequestV1 request, CancellationToken cancellationToken)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            CleanUpDbTables(uow, "M_SCMD", "M_CMD");

            switch (request.ErpCode)
            {
                case MdmErpCode.TerranovaWorkForce:
                default:
                    {
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");
                    }
                    break;
            }

            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceCmd = BuildCommandServiceWithFakeEipAuthToken(uow, repoCommands, repoEnelTwoBeatXml, null, wacTerranovaWorkForce);
            var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

            TrnDataOutcome<StandAloneCommandMainInfoV1> enqueued = null;

            Assert.Throws<TrnUnauthorizedResourceException>(() => serviceCmd.EnqueueForExternalApi(request));

            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatTechnicalDataInterfaceRemoteManagementSystem);

            enqueued = serviceCmd.EnqueueForExternalApi(request);
            var command = enqueued.Data;
            string standAlonecommandId = command.Id;

            AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);
            ValidateEnqueueCommand(setupCompany, request, command);

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            var commands = serviceCmd.SearchForWebStandAloneCommands(filters, settings);

            AssertTrue(commands.Count == 1);
            ValidateCommand(setupCompany, request, commands.First());

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            if (cmdSettings.IsValidationNeeded)
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.New);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }
            else
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Validated);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }

            await ViroVvro_EnelTwoBeat_FromValidationToProcessOutcomeWorkFlow_Async(standAlonecommandId, request, uow, repoEnelTwoBeatXml, repoCommands, serviceCmd, serviceWo, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.New);

            await ErpCommunicationWorkFlowAsync(serviceCmd, standAlonecommandId, wacTerranovaWorkForce, cancellationToken)
                    .ConfigureAwait(false);

            return standAlonecommandId;
        }

        private async Task ViroVvro_EnelTwoBeat_FromValidationToProcessOutcomeWorkFlow_Async(string standAlonecommandId, StandAloneCommandRequestV1 request, CommandV1UnitOfWork uow, EnelTwoBeatV1XmlRepository repoEnelTwoBeatXml, CommandV1DbRepository repoCommands, ICommandV1Service serviceCmd, IWorkOrderV1Service serviceWo, CancellationToken cancellationToken)
        {
            var enelTBTarget = request.Code == MdmCommandCode.InterruptionsReading ? MdmCommandRequestTarget.EnelTwoBeatEnterViroRequest : MdmCommandRequestTarget.EnelTwoBeatEnterVvroRequest;

            var targetKind = MdmCommandTargetKind.Meter;

            var cmdSettings = request.Code.GetCommandCodeSettings();

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
            AssertTrue(!isaCmd.HesCommand.Id.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.New);
            AssertTrue(isaCmd.HesCommand.TargetKind == targetKind);
            AssertTrue(isaCmd.HesCommand.TargetExternalId == request.TargetExternalId);

            var enqueueForhesCmds = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);

            AssertTrue(enqueueForhesCmds != null && enqueueForhesCmds.Count() >= 1 && enqueueForhesCmds.Where(y => y.Command.Id == isaCmd.HesCommand.Id)?.Count() == 1);

            var enqueueHesCmd = enqueueForhesCmds.Where(y => y.Command.Id == isaCmd.HesCommand.Id).First();

            AssertTrue(enqueueHesCmd.Command.HesTicket.HasValue);

            var sentContent = new CommandRequestContentV1 { Raw = "sentrawcontent", Address = "Address", Target = enelTBTarget };
            var cmdSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = isaCmd.HesCommand.Id, RawContent = sentContent.TrySerializeAsJson(uow.Context), Ticket = isaCmd.HesCommand.HesTicket };

            var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
            commandsSentInfo.Add(cmdSentInfo);

            var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
            AssertTrue(updatedCmds == 1);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);
            Validate(isaCmd.HesCommand.RequestSentDate, cmdSentInfo.Date);
            Validate(isaCmd.HesCommand.RequestContent.Raw, sentContent.Raw);
            AssertTrue(isaCmd.HesCommand.RequestContent.Target == sentContent.Target);

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);

            // TODO: aggiungere codice per switch VIRO - VVRO
            var xmlResponse = string.Empty;
            var parsedCommands = new List<InternalCommandV1>();
            switch (enelTBTarget)
            {
                case MdmCommandRequestTarget.EnelTwoBeatEnterViroRequest:
                    xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?><xs:enterViroResponseList xmlns:xs=\"http://twobeat.enel.com/enterviro/types/1.0\" xs:requestListIdentifier=\"1\" xs:responseStatus=\"OK\" xs:informationAboutTheError=\"\"><xs:enterViroResponse xs:replyId=\"{isaCmd.HesCommand.HesTicket.Value.ToString()}\" xs:itemId=\"1\" xs:result=\"OK\"/></xs:enterViroResponseList>";
                    parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterViroResponseQueueName, xmlResponse);
                    break;

                case MdmCommandRequestTarget.EnelTwoBeatEnterVvroRequest:
                    xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?><xs:enterVvroResponseList xmlns:xs=\"http://twobeat.enel.com/entervvro/types/1.0\" xs:requestListIdentifier=\"1\" xs:responseStatus=\"OK\" xs:informationAboutTheError=\"\"><xs:enterVvroResponse xs:replyId=\"{isaCmd.HesCommand.HesTicket.Value.ToString()}\" xs:result=\"OK\"/></xs:enterVvroResponseList>";
                    parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterVvroResponseQueueName, xmlResponse);
                    break;
            }

            parsedCommands.ForEach(x =>
                repoCommands.UpdateAnswerReceivedInfoFromHes(x.HesTicket.Value.ToString(), true, DateTime.Now, x.RequestAnswerContent.TrySerializeAsJson(uow.Context), null, null, null)
            );

            // TODO: aggiungere codice per switch VIRO - VVRO
            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);
            AssertTrue(!isaCmd.HesCommand.RequestAnswerContent.Raw.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.RequestAnswerDate.HasValue);

            var xmlPublish = string.Empty;

            switch (enelTBTarget)
            {
                case MdmCommandRequestTarget.EnelTwoBeatEnterViroRequest:
                    AssertTrue(isaCmd.HesCommand.RequestAnswerContent.Source == MdmCommandAnswerSource.EnelTwoBeatEnterViroResponse);

                    xmlPublish = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishViroList xmlns:ns2=\"http://twobeat.enel.com/publishviro/types/1.0\" ns2:responseListIdentifier=\"528\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2021-03-12T10:25:41.137+01:00\"><ns2:publishViro ns2:itemId=\"0\" ns2:replyId=\"{isaCmd.HesCommand.HesTicket.Value.ToString()}\" ns2:supplyPointId=\"DPLAB0500\" ns2:meterSerialNumber=\"07I1E5P2102017085\" ns2:status=\"EXE\" ns2:readingDate=\"2021-03-12T10:11:09.000+01:00\" ns2:ntvd=\"1\" ns2:result=\"OK\" ns2:timestamp=\"2021-03-12T10:25:41.137+01:00\"><ns2:phaseR ns2:tshv=\"0\" ns2:tavv=\"212\" ns2:tlov=\"1158\" ns2:nshv=\"0\" ns2:navv=\"3\" ns2:nlov=\"4\"><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-09T16:06:55.000+01:00\" ns2:duration=\"21\"/><ns2:voltageInterruptionEvent ns2:type=\"PF\" ns2:dateTime=\"2021-03-10T17:54:53.000+01:00\" ns2:duration=\"1\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:22:43.000+01:00\" ns2:duration=\"64\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:25:02.000+01:00\" ns2:duration=\"127\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:31:18.000+01:00\" ns2:duration=\"315\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:41:46.000+01:00\" ns2:duration=\"297\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:51:43.000+01:00\" ns2:duration=\"266\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T08:02:27.000+01:00\" ns2:duration=\"280\"/></ns2:phaseR><ns2:phaseS ns2:tshv=\"0\" ns2:tavv=\"212\" ns2:tlov=\"1158\" ns2:nshv=\"0\" ns2:navv=\"3\" ns2:nlov=\"4\"><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-09T16:06:55.000+01:00\" ns2:duration=\"21\"/><ns2:voltageInterruptionEvent ns2:type=\"PF\" ns2:dateTime=\"2021-03-10T17:54:53.000+01:00\" ns2:duration=\"1\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:22:43.000+01:00\" ns2:duration=\"64\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:25:02.000+01:00\" ns2:duration=\"127\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:31:18.000+01:00\" ns2:duration=\"315\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:41:46.000+01:00\" ns2:duration=\"297\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:51:43.000+01:00\" ns2:duration=\"266\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T08:02:27.000+01:00\" ns2:duration=\"280\"/></ns2:phaseS><ns2:phaseT ns2:tshv=\"0\" ns2:tavv=\"212\" ns2:tlov=\"1158\" ns2:nshv=\"0\" ns2:navv=\"3\" ns2:nlov=\"4\"><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-09T16:06:55.000+01:00\" ns2:duration=\"21\"/><ns2:voltageInterruptionEvent ns2:type=\"PF\" ns2:dateTime=\"2021-03-10T17:54:53.000+01:00\" ns2:duration=\"1\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:22:43.000+01:00\" ns2:duration=\"64\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:25:02.000+01:00\" ns2:duration=\"127\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:31:18.000+01:00\" ns2:duration=\"315\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:41:46.000+01:00\" ns2:duration=\"297\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:51:43.000+01:00\" ns2:duration=\"266\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T08:02:27.000+01:00\" ns2:duration=\"280\"/></ns2:phaseT>	</ns2:publishViro></ns2:publishViroList>";
                    parsedCommands = repoEnelTwoBeatXml.ParsePublishViroForInternalCommands(xmlPublish);

                    break;

                case MdmCommandRequestTarget.EnelTwoBeatEnterVvroRequest:
                    AssertTrue(isaCmd.HesCommand.RequestAnswerContent.Source == MdmCommandAnswerSource.EnelTwoBeatEnterVvroResponse);

                    xmlPublish = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishVvroList xmlns:ns2=\"http://twobeat.enel.com/publishvvro/types/1.0\" ns2:responseListIdentifier=\"2021111001\" ns2:numberOfRecords=\"1\" ns2:company=\"Enel\" ns2:currentDate=\"2021-11-10T10:09:43.058+01:00\"><ns2:publishVvro ns2:replyId=\"{isaCmd.HesCommand.HesTicket.Value.ToString()}\" ns2:supplyPointId=\"IT002E0085812B\" ns2:meterSerialNumber=\"20R4E5KAA00000049\" ns2:status=\"EXE\" ns2:result=\"OK\" ns2:period=\"Y\" ns2:startPeriodDate=\"2021-12-01T00:00:00.000+01:00\" ns2:endPeriodDate=\"2021-12-31T23:59:59.000+01:00\" ns2:invertedPhaseFlag=\"false\" ns2:timestamp=\"2021-11-10T10:09:43.058+01:00\"><ns2:phaseR ns2:vMin=\"3\" ns2:vMax=\"9987\" ns2:vtPlusKoY=\"0\" ns2:vtMinusKoY=\"0\" ns2:vt2PlusKoY=\"0\" ns2:vt2MinusKoY=\"0\" ns2:vtPlusKoPY=\"0\" ns2:vtMinusKoPY=\"0\" ns2:vt2PlusKoPY=\"0\" ns2:vt2MinusKoPY=\"0\"/></ns2:publishVvro></ns2:publishVvroList>";
                    parsedCommands = repoEnelTwoBeatXml.ParsePublishVvroForInternalCommands(xmlPublish);
                    break;
            }

            parsedCommands.ForEach(x =>
                repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
            );

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Received);
            AssertTrue(!isaCmd.HesCommand.OutcomeContent.Raw.IsNullOrEmpty());

            switch (enelTBTarget)
            {
                case MdmCommandRequestTarget.EnelTwoBeatEnterViroRequest:
                    AssertTrue(isaCmd.HesCommand.OutcomeContent.Source == MdmCommandOutcomeSource.EnelTwoBeatPublishViro);
                    break;

                case MdmCommandRequestTarget.EnelTwoBeatEnterVvroRequest:
                    AssertTrue(isaCmd.HesCommand.OutcomeContent.Source == MdmCommandOutcomeSource.EnelTwoBeatPublishVvro);
                    break;
            }

            AssertTrue(isaCmd.HesCommand.OutcomeDate.HasValue);

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Completed);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Completed);
            AssertTrue(isaCmd.HesCommand.ExecutionDate.HasValue);
            AssertTrue(isaCmd.EndDate.HasValue);

            var webCommand = serviceCmd.SearchForStandAloneCommandWebApi(filters, settings).Data.ConvertTo<List<WebStandAloneCommandV1>>().First();
            AssertTrue(webCommand.ExecutionDate.HasValue);
            Validate(webCommand.ExecutionDate, isaCmd.HesCommand.ExecutionDate);
        }

        private void ValidateEnqueueCommand(CompanyMainInfoV1 setupCompany, WebStandAloneCommandRequestV1 req, WebStandAloneCommandV1 enqueueResult)
        {
            Validate(req.Code, enqueueResult.Code);
            Validate(req.CompanyId, enqueueResult.Company.Id);
            Validate(setupCompany.Description, enqueueResult.Company.Description);
            Validate(req.DueDate, enqueueResult.DueDate);
            Validate(req.ErpCode, enqueueResult.ErpCode);
            Validate(req.ExternalId, enqueueResult.ExternalId);
            Validate(req.OperatorDescription, enqueueResult.OperatorDescription);
            Validate(req.RequestId, enqueueResult.RequestId);
            AssertTrue(req.Service.Value == enqueueResult.Service.Value);
            AssertTrue(enqueueResult.StartDate.HasValue);
            Validate(req.SupplyPointCode, enqueueResult.SupplyPointCode);
            Validate(req.TargetExternalId, enqueueResult.Target.ExternalId);
        }

        private void ValidateCommand(CompanyMainInfoV1 setupCompany, WebStandAloneCommandRequestV1 req, InternalStandAloneCommandV1 stCmd)
        {
            Validate(req.Code, stCmd.Code);
            Validate(req.CompanyId, stCmd.Company.Id);
            Validate(setupCompany.Description, stCmd.Company.Description);
            Validate(req.DueDate, stCmd.DueDate);
            Validate(req.ErpCode, stCmd.ErpCode);
            Validate(req.ExternalId, stCmd.ExternalId);
            Validate(req.OperatorDescription, stCmd.CreationOperatorDescription);
            Validate(req.RequestId, stCmd.RequestId);
            AssertTrue(req.Service.Value == stCmd.Service);
            AssertTrue(stCmd.StartDate.HasValue);
            Validate(req.SupplyPointCode, stCmd.SupplyPointCode);
            Validate(req.TargetExternalId, stCmd.TargetExternalId);
        }

        private async Task Tamm_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(CommandV1UnitOfWork uow, CompanyMainInfoV1 setupCompany, string setupIdn, WebStandAloneCommandRequestV1 request, MdmCommandTargetKind targetKind, CancellationToken cancellationToken)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            CleanUpDbTables(uow, "M_SCMD", "M_CMD");

            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceCmd = BuildCommandService(uow, repoCommands, repoEnelTwoBeatXml);
            var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

            TrnDataOutcome<WebStandAloneCommandV1> enqueued = null;

            Assert.Throws<TrnUnauthorizedResourceException>(() => serviceCmd.EnqueueForWebApi(request));

            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);

            enqueued = serviceCmd.EnqueueForWebApi(request);
            var command = enqueued.Data;
            string standAlonecommandId = command.Id;

            AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);
            ValidateEnqueueCommand(setupCompany, request, command);

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            var commands = serviceCmd.SearchForWebStandAloneCommands(filters, settings);

            AssertTrue(commands.Count == 1);
            ValidateCommand(setupCompany, request, commands.First());

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            if (cmdSettings.IsValidationNeeded)
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.New);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }
            else
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Validated);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }

            await Lvn_EnelTwoBeat_FromValidationToProcessOutcomeWorkFlow_Async(standAlonecommandId, request, targetKind, uow, repoEnelTwoBeatXml, repoCommands, serviceCmd, serviceWo, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);
        }

        private async Task Lvn_EnelTwoBeat_FromValidationToProcessOutcomeWorkFlow_Async(string standAlonecommandId, StandAloneCommandRequestV1 request, MdmCommandTargetKind targetKind, CommandV1UnitOfWork uow, EnelTwoBeatV1XmlRepository repoEnelTwoBeatXml, CommandV1DbRepository repoCommands, ICommandV1Service serviceCmd, IWorkOrderV1Service serviceWo, CancellationToken cancellationToken)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
            AssertTrue(!isaCmd.HesCommand.Id.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.New);
            AssertTrue(isaCmd.HesCommand.TargetKind == targetKind);
            AssertTrue(isaCmd.HesCommand.TargetExternalId == request.TargetExternalId);

            var enqueueForhesCmds = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);

            AssertTrue(enqueueForhesCmds != null && enqueueForhesCmds.Count() >= 1 && enqueueForhesCmds.Where(y => y.Command.Id == isaCmd.HesCommand.Id)?.Count() == 1);

            var enqueueHesCmd = enqueueForhesCmds.Where(y => y.Command.Id == isaCmd.HesCommand.Id).First();

            AssertTrue(enqueueHesCmd.Command.HesTicket.HasValue);

            var sentContent = new CommandRequestContentV1 { Raw = "sentrawcontent", Address = "Address", Target = MdmCommandRequestTarget.EnelTwoBeatEnterLVNRequest };
            var cmdSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = isaCmd.HesCommand.Id, RawContent = sentContent.TrySerializeAsJson(uow.Context), Ticket = isaCmd.HesCommand.HesTicket };

            var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1>();
            commandsSentInfo.Add(cmdSentInfo);

            var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
            AssertTrue(updatedCmds == 1);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);
            Validate(isaCmd.HesCommand.RequestSentDate, cmdSentInfo.Date);
            Validate(isaCmd.HesCommand.RequestContent.Raw, sentContent.Raw);
            AssertTrue(isaCmd.HesCommand.RequestContent.Target == sentContent.Target);

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);

            string xmlResponse = $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterLvnResponseList to:company=\"edyna\" to:requestListIdentifier=\"{isaCmd.HesCommand.HesTicket.Value.ToString()}\" to:responseStatus=\"OK\" xmlns:to=\"http://twobeat.enel.com/enterlvn/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/enterlvn/types/1.1 EnterLVNResponse11.xsd \"><to:enterLvnResponse to:itemId=\"1\" to:operationType=\"InsertLVS\" to:replyId=\"{isaCmd.HesCommand.HesTicket.Value.ToString()}\" to:result=\"OK\"/></to:enterLvnResponseList>";
            var parsedCommands = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterLvnResponseQueueName, xmlResponse);
            parsedCommands.ForEach(x =>
                repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
            );

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Received);
            AssertTrue(!isaCmd.HesCommand.OutcomeContent.Raw.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.OutcomeContent.Source == MdmCommandOutcomeSource.EnelTwoBeatEnterLVNResponse);
            AssertTrue(isaCmd.HesCommand.OutcomeDate.HasValue);

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Completed);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Completed);
            AssertTrue(isaCmd.HesCommand.ExecutionDate.HasValue);
            AssertTrue(isaCmd.EndDate.HasValue);

            var webCommand = serviceCmd.SearchForStandAloneCommandWebApi(filters, settings).Data.ConvertTo<List<WebStandAloneCommandV1>>().First();
            AssertTrue(webCommand.ExecutionDate.HasValue);
            Validate(webCommand.ExecutionDate, isaCmd.HesCommand.ExecutionDate);
        }

        private async Task<string> Erp_Lvn_EnelTwoBeat_CompletedOutcomeWorkFlow_Async(CommandV1UnitOfWork uow, TerranovaWorkForceV1WebApiClientMock wacTerranovaWorkForce, CompanyMainInfoV1 setupCompany, string setupIdn, StandAloneCommandRequestV1 request, MdmCommandTargetKind targetKind, CancellationToken cancellationToken)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            CleanUpDbTables(uow, "M_SCMD", "M_CMD");

            switch (request.ErpCode)
            {
                case MdmErpCode.TerranovaWorkForce:
                default:
                    {
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");
                    }
                    break;
            }

            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceCmd = BuildCommandServiceWithFakeEipAuthToken(uow, repoCommands, repoEnelTwoBeatXml, null, wacTerranovaWorkForce);
            var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

            TrnDataOutcome<StandAloneCommandMainInfoV1> enqueued = null;

            Assert.Throws<TrnUnauthorizedResourceException>(() => serviceCmd.EnqueueForExternalApi(request));

            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);

            enqueued = serviceCmd.EnqueueForExternalApi(request);
            var command = enqueued.Data;
            string standAlonecommandId = command.Id;

            AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);
            ValidateEnqueueCommand(setupCompany, request, command);

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            var commands = serviceCmd.SearchForWebStandAloneCommands(filters, settings);

            AssertTrue(commands.Count == 1);
            ValidateCommand(setupCompany, request, commands.First());

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            if (cmdSettings.IsValidationNeeded)
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.New);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }
            else
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Validated);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }

            await Lvn_EnelTwoBeat_FromValidationToProcessOutcomeWorkFlow_Async(standAlonecommandId, request, targetKind, uow, repoEnelTwoBeatXml, repoCommands, serviceCmd, serviceWo, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.New);

            await ErpCommunicationWorkFlowAsync(serviceCmd, standAlonecommandId, wacTerranovaWorkForce, cancellationToken)
                .ConfigureAwait(false);

            return standAlonecommandId;
        }

        private async Task ErpCommunicationWorkFlowAsync(ICommandV1Service serviceCmd, string standAlonecommandId, TerranovaWorkForceV1WebApiClientMock wacTerranovaWorkForce, CancellationToken cancellationToken)
        {
            await serviceCmd.NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            switch (wacTerranovaWorkForce.ExecutionResult)
            {
                case TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk:
                    {
                        AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Completed);
                        AssertTrue(isaCmd.ErpCommunicationDate.HasValue);
                        AssertTrue((isaCmd.ErpCommunicationFailureInfo?.Code.IsNullOrEmpty() ?? true) && (isaCmd.ErpCommunicationFailureInfo?.Message.IsNullOrEmpty() ?? true));
                        AssertTrue(!isaCmd.ErpCommunicationReceivedRawContent.IsNullOrEmpty());
                        AssertTrue(!isaCmd.ErpCommunicationSentRawContent.IsNullOrEmpty());
                    }
                    break;

                case TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo:
                    {
                        AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Failed);
                        AssertTrue(isaCmd.ErpCommunicationDate.HasValue);
                        AssertTrue(!isaCmd.ErpCommunicationFailureInfo.Code.IsNullOrEmpty() && !isaCmd.ErpCommunicationFailureInfo.Message.IsNullOrEmpty());
                        AssertTrue(!isaCmd.ErpCommunicationReceivedRawContent.IsNullOrEmpty());
                        AssertTrue(!isaCmd.ErpCommunicationSentRawContent.IsNullOrEmpty());
                    }
                    break;

                case TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound:
                    {
                        AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.InProgress);
                    }
                    break;
            }
        }

        private void ValidateEnqueueCommand(CompanyMainInfoV1 setupCompany, StandAloneCommandRequestV1 req, StandAloneCommandMainInfoV1 enqueueResult)
        {
            Validate(req.RequestId, enqueueResult.RequestId);
        }

        private void ValidateCommand(CompanyMainInfoV1 setupCompany, StandAloneCommandRequestV1 req, InternalStandAloneCommandV1 stCmd)
        {
            Validate(req.Code, stCmd.Code);
            Validate(req.ExternalCompanyCode, stCmd.ExternalCompanyCode);
            Validate(setupCompany.Description, stCmd.Company.Description);
            Validate(req.DueDate, stCmd.DueDate);
            Validate(req.ErpCode, stCmd.ErpCode);
            Validate(req.ExternalId, stCmd.ExternalId);
            Validate(req.OperatorDescription, stCmd.CreationOperatorDescription);
            Validate(req.RequestId, stCmd.RequestId);
            AssertTrue(req.Service.Value == stCmd.Service);
            AssertTrue(stCmd.StartDate.HasValue);
            Validate(req.SupplyPointCode, stCmd.SupplyPointCode);
            Validate(req.TargetExternalId, stCmd.TargetExternalId);
        }

        public enum TerranovaWorkForceV1WebApiClientMockExecutionResult
        {
            PluginReturnOk,
            PluginReturnKo,
            UrlNotFound,
            PluginReturnKoAtFirstElementOkOtherwise
        }

        public class TerranovaWorkForceV1WebApiClientMock : ITerranovaWorkForceV1WebApiClient
        {
            public TerranovaWorkForceV1WebApiClientMockExecutionResult ExecutionResult { get; set; }

            public Task<TrnHttpClientOutcome<int>> ExecutePostToStandAloneCommandRouteAsync(string pluginUrl,
                                                                                            string eipMode,
                                                                                            string token,
                                                                                            StandAloneResponse standAloneReponse,
                                                                                            CancellationToken cancellationToken)
            {
                TrnHttpClientOutcome<int> clientOutcome;
                TrnDataOutcome<int> trnOutcome = null;

                switch (ExecutionResult)
                {
                    case TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo:
                        trnOutcome = new TrnDataOutcome<int>(0, 1, 0, true, TrnDataOutcomeStatus.Error);
                        clientOutcome = new TrnHttpClientOutcome<int>(pluginUrl, new HttpResponseMessage { StatusCode = HttpStatusCode.OK }, trnOutcome);
                        break;

                    case TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound:
                        clientOutcome = new TrnHttpClientOutcome<int>(pluginUrl, new HttpResponseMessage { StatusCode = HttpStatusCode.NotFound }, trnOutcome);
                        break;

                    case TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk:
                    default:
                        trnOutcome = new TrnDataOutcome<int>(1, 1, 0, true, TrnDataOutcomeStatus.Success);
                        clientOutcome = new TrnHttpClientOutcome<int>(pluginUrl, new HttpResponseMessage { StatusCode = HttpStatusCode.OK }, trnOutcome);
                        break;
                }

                return Task.FromResult(clientOutcome);
            }

            public Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>> ExecutePostToCommissioningInfoRouteAsync(string pluginUrl, string eipMode, string token, List<AdditionalDataArgs> items, CancellationToken cancellationToken)
            {
                TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>> clientOutcome;
                TrnDataOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>> trnOutcome = null;

                List<TrnDataItemOutcome<AdditionalDataArgs>> itemsOutcome = null;
                switch (ExecutionResult)
                {
                    case TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo:
                        itemsOutcome = new();
                        foreach (var item in items)
                        {
                            itemsOutcome.Add(new TrnDataItemOutcome<AdditionalDataArgs>(item.RequestID, item, TrnDataOutcomeStatus.Error));
                        }
                        trnOutcome = new TrnDataOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>(itemsOutcome, items.Count, items.Count, false, TrnDataOutcomeStatus.Error);
                        clientOutcome = new TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>(pluginUrl, new HttpResponseMessage { StatusCode = HttpStatusCode.OK }, trnOutcome);
                        break;

                    case TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound:
                        clientOutcome = new TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>(pluginUrl, new HttpResponseMessage { StatusCode = HttpStatusCode.NotFound }, trnOutcome);
                        break;

                    case TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise:
                        {
                            itemsOutcome = new();

                            int i = 0;
                            items.ForEach(x =>
                            {
                                itemsOutcome.Add(new TrnDataItemOutcome<AdditionalDataArgs>(x.RequestID, x, i == 0 ? TrnDataOutcomeStatus.Error : TrnDataOutcomeStatus.Success));
                                i++;
                            });

                            trnOutcome = new TrnDataOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>(itemsOutcome, itemsOutcome.Count(), 0, true, TrnDataOutcomeStatus.PartialSuccess);
                            clientOutcome = new TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>(pluginUrl, new HttpResponseMessage { StatusCode = HttpStatusCode.OK }, trnOutcome);

                            break;
                        }

                    case TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk:
                    default:
                        itemsOutcome = new();
                        foreach (var item in items)
                        {
                            itemsOutcome.Add(new TrnDataItemOutcome<AdditionalDataArgs>(item.RequestID, item, TrnDataOutcomeStatus.Success));
                        }
                        trnOutcome = new TrnDataOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>(itemsOutcome, items.Count, items.Count, false, TrnDataOutcomeStatus.Error);
                        clientOutcome = new TrnHttpClientOutcome<List<TrnDataItemOutcome<AdditionalDataArgs>>>(pluginUrl, new HttpResponseMessage { StatusCode = HttpStatusCode.OK }, trnOutcome);
                        break;
                }

                return Task.FromResult(clientOutcome);
            }
        }


        #region Skip
        [Fact(Skip = "For debug use only")]
        public void Load()
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                try
                {
                    ICommandV1Service svcCommand = BuildCommandService(uow);

                    M_PROCDKEY mProcKey = new M_PROCDKEY() { IDN = "0025", KPROC = "0036C5", DKEY = "INSTALL" };

                    string workOrderId = mProcKey.GetId(uow.Encryptor);

                    var command = svcCommand.LoadForApi(workOrderId, Abstractions.MdmCommandSource.WorkOrder, new WebApi.Query.V1.TrnSearchSettingsV1());
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(Skip = "For debug use only")]
        public void Search()
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                try
                {
                    ICommandV1Service svcCommand = BuildCommandService(uow);

                    M_PROCKEY mProcKey = new M_PROCKEY() { IDN = "0025", KPROC = "0036DF" };

                    string workOrderId = mProcKey.GetId(uow.Encryptor);

                    var commands = svcCommand.SearchForApi(new CommandV1Constraints() { WorkOrderId = workOrderId }, new CommandV1Filters(), new WebApi.Query.V1.TrnSearchSettingsV1());
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task SendToErpAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                try
                {
                    var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                    ICommandV1Service svcCommand = BuildCommandService(uow, null, null, null, wacTerranovaWorkForce);

                    await svcCommand.NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(0, 0, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }


        [Theory(Skip = "For debug use only", DisplayName = "Creazione Comando di tipo Sincro Clock Forzata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DebugClockSynchronizationCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "M_PROCD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = "0AF";
                    string setupIdnex = "0AF";
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var sinfo = SampleORM.BuildSampleSINFO(setupIdn, $"Company {setupIdn}", setupIdn);
                    sinfo = SampleORM.CreateSampleSINFO(uow, sinfo);

                    var mse = SampleORM.BuildSampleMSE(setupService, uow.Context, sinfo.IDN, "08837344");
                    mse.IDTLT = "08837344";
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var mplg = SampleORM.BuildSampleM_PLG(setupPlugin, "http://172.31.60.68:8731/SACService/", "http://172.31.60.67/TexnoparkWSFake/WSImplService.svc", uow.Context, sinfo.IDN, true);
                    mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, mse.CODMSE, null, null, null, setupPlugin, sinfo, mplg, "EMH", mse.IDTLT, mse);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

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

                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);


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


        [Theory(Skip = "For debug use only", DisplayName = "Creazione Comando di tipo Recupero curva parziale per sostituzione meter"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DebugPartialLoadProfileRecoveryCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "M_PROCD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = "0AF";
                    string setupIdnex = "0AF";
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var sinfo = SampleORM.BuildSampleSINFO(setupIdn, $"Company {setupIdn}", setupIdn);
                    sinfo = SampleORM.CreateSampleSINFO(uow, sinfo);

                    var mse = SampleORM.BuildSampleMSE(setupService, uow.Context, sinfo.IDN, "08837344");
                    mse.IDTLT = "08837344";
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var mplg = SampleORM.BuildSampleM_PLG(setupPlugin, "http://172.31.60.68:8731/SACService/", "http://172.31.60.67/TexnoparkWSFake/WSImplService.svc", uow.Context, sinfo.IDN, true);
                    mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, mse.CODMSE, null, null, null, setupPlugin, sinfo, mplg, "EMH", mse.IDTLT, mse);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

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

                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);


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

        [Theory(Skip = "For debug use only", DisplayName = "Creazione Comando di tipo Forza chiamata"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DebugOutboundCallRecoveryCommandAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "M_PROCD", "MSE", "M_MSEEX");

                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var serviceWo = BuildWorkOrderService(uow, null, repoCommands);

                    string setupIdn = "0AF";
                    string setupIdnex = "0AF";
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Terranova;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var sinfo = SampleORM.BuildSampleSINFO(setupIdn, $"Company {setupIdn}", setupIdn);
                    sinfo = SampleORM.CreateSampleSINFO(uow, sinfo);

                    var mse = SampleORM.BuildSampleMSE(setupService, uow.Context, sinfo.IDN, "08837344");
                    mse.IDTLT = "08837344";
                    mse = SampleORM.CreateSampleMSE(uow, mse);

                    var mplg = SampleORM.BuildSampleM_PLG(setupPlugin, "http://172.31.60.68:8731/SACService/", "http://172.31.60.67/TexnoparkWSFake/WSImplService.svc", uow.Context, sinfo.IDN, true);
                    mplg = SampleORM.CreateSampleM_PLG(uow, mplg);

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, mse.CODMSE, null, null, null, setupPlugin, sinfo, mplg, "EMH", mse.IDTLT, mse);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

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

                    var sentCommands = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == request.Code);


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

        #endregion
    }
}
