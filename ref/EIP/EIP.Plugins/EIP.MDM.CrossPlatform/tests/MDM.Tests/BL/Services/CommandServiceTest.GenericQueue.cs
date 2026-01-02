using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Tests.Queues;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public class TestCommandWorkflowInfo
    {
        public MdmCommandOutcomeSource? MdmCommandOutcomeSource { get; internal set; }
        public StandAloneCommandRequestV1 Request { get; internal set; }
        public QueueTextMessageV1 Response { get; internal set; }
        public InternalStandAloneCommandV1 IsaCmd { get; internal set; }
        public bool HesResult { get; internal set; }
        public FailureInfoV1 FailureInfo { get; internal set; }
        public string StandaloneCommandId { get; internal set; }
    }

    public partial class CommandServiceTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData(true, "AddSupplyPointToHes", false, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSupplyPointToHes", false, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateSupplyPointToHes", false, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateSupplyPointToHes", false, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSupplyPointFromHes", false, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSupplyPointFromHes", false, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddDeviceToHes", true, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddDeviceToHes", true, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateDeviceToHes", true, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateDeviceToHes", true, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveDeviceFromHes", true, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveDeviceFromHes", true, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveDeviceToSupplyPointLinkFromHes", true, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveDeviceToSupplyPointLinkFromHes", true, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddOperationalUnitToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddOperationalUnitToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateOperationalUnitToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateOperationalUnitToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveOperationalUnitFromHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveOperationalUnitFromHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveWorkForceOperatorFromHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveWorkForceOperatorFromHes", false, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSubstationToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSubstationToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateSubstationToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateSubstationToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSubstationFromHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSubstationFromHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddTransformerToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddTransformerToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveTransformerFromHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveTransformerFromHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", false, true, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", false, true, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", false, true, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", false, true, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddLineToTransformerLinkToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddLineToTransformerLinkToHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSupplyPointToHes", false, true, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSupplyPointToHes", false, true, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateSupplyPointToHes", false, true, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateSupplyPointToHes", false, true, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSupplyPointFromHes", false, true, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSupplyPointFromHes", false, true, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddDeviceToHes", true, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddDeviceToHes", true, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateDeviceToHes", true, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateDeviceToHes", true, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveDeviceFromHes", true, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveDeviceFromHes", true, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateDeviceToSupplyPointLinkToHes", true, true, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveDeviceToSupplyPointLinkFromHes", true, true, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveDeviceToSupplyPointLinkFromHes", true, true, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddOperationalUnitToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddOperationalUnitToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateOperationalUnitToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateOperationalUnitToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveOperationalUnitFromHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveOperationalUnitFromHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateWorkForceOperatorToHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveWorkForceOperatorFromHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveWorkForceOperatorFromHes", false, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddSubstationToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSubstationToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateSubstationToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateSubstationToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSubstationFromHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSubstationFromHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddTransformerToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddTransformerToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveTransformerFromHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveTransformerFromHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", false, true, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", false, true, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", false, true, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", false, true, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddLineToTransformerLinkToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddLineToTransformerLinkToHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", false, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", false, false, true, MdmHesPluginKind.IBM)]
        public async Task Tamm_Commands_RabbitMQ_Async(bool hesResult, string commandType, bool useMse, bool useUte, bool lvnModule, MdmHesPluginKind hesPluginKind)
        {
            var cancellationToken = CancellationToken.None;
            var context = TestContext;

            var serverAddress = "amqp://fake.address.com:";
            var messageIntervalMsec = 999999;
            var nMessagesToPublish = 0;
            TestQueueRepository queueRepo = null;
            Func<int, int, IMdmUnitOfWork, IQueueV1Repository> getQueueRepository = (msgInterval, nMsgs, uow) =>
            {
                queueRepo = new TestQueueRepository(msgInterval, nMsgs) { UnitOfWork = uow };
                return queueRepo;
            };

            using (var uow = new TestRabbitMQCustomQueueUnitOfWork(context, messageIntervalMsec, hesPluginKind, nMessagesToPublish, getQueueRepository, fakeTelemanagement: false))
            using (var uowProcessing = new TestRabbitMQFakeQueueFilesystemUnitOfWork(uow, 999999, hesPluginKind, 0))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    if (useMse)
                        if (useUte)
                            CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "UTE", "M_SCFG", "M_MDMCFG");
                        else
                            CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_SCFG", "M_MDMCFG");
                    else if (useUte)
                        CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE", "M_SCFG", "M_MDMCFG");
                    else
                        CleanUpDbTables(uow, "M_SCMD", "M_CMD", "M_SCFG", "M_MDMCFG");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = hesPluginKind;

                    var kitQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    kitQueues.AddRange(StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo());
                    string allQueuesEnabled = kitQueues.Select(q => q.QueueName).SafeJoin(",|");
                    var cmdSetup = new StandAloneCommandEnvironmentSetup();

                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, useMse ? SampleORM.SampleCODMSE : null, useUte ? SampleORM.SampleCODUTE : null, null, null, setupPlugin, null, null, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    var companyMode = "M001";
                    string companyId = setupSinfo.GetId(context.Encryptor);
                    uow.Framework.CreateOrUpdateCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForMetricsEipMode, companyMode);

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    if (lvnModule)
                    {
                        if (hesPluginKind == MdmHesPluginKind.Zecca)
                            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZeccaLVNRemoteManagementSystem);
                        else if (hesPluginKind == MdmHesPluginKind.IBM)
                            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBMLVNRemoteManagementSystem);
                    }
                    else
                    {
                        if (hesPluginKind == MdmHesPluginKind.Zecca)
                            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZeccaMasterDataInterfaceVsRemoteManagementSystem);
                        else if (hesPluginKind == MdmHesPluginKind.IBM)
                            ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBMMasterDataInterfaceVsRemoteManagementSystem);
                    }

                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandService(uow, repoCommands, null, null, null, repoStandardHesIntegrationXml);

                    var request = BuildWebStandaloneCommandRequest(setupCompany.Id, commandType, cmdSetup, uow);

                    var commandTargetKind = GetCommandTargetKind(commandType);
                    var workflowInfo = await Tamm_StandardHesIntegration_RabbitMQ_WorkFlow_Async(serviceCmd, repoStandardHesIntegrationXml, repoCommands, hesResult, setupCompany, setupIdn, request, commandTargetKind, setupPlugin, cancellationToken, companyId, uow)
                        .ConfigureAwait(false);

                    // Process the received message

                    var responseQueue = workflowInfo.Response.QueueName;
                    var receivingQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();
                    var receivingQueueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, receivingQueues).EnabledQueues.Where(x => x.QueueName == responseQueue).First();

                    // remove any existing message from the filesystem
                    uowProcessing.ClearMessages(receivingQueueInfo);

                    uowProcessing.StoreTestMessage(workflowInfo.Response.Value, receivingQueueInfo);

                    await uowProcessing.ProcessMessagesAsync(receivingQueueInfo, 10, 10, cancellationToken);

                    await ValidateResponseProcessing(serviceCmd, workflowInfo, cancellationToken);
                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData(true, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.Zecca)]
        [InlineData(true, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "UpdateSubstationToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSubstationFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddTransformerToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveTransformerFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddSupplyPointToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveSupplyPointToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, true, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "AddLineToTransformerLinkToHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, false, MdmHesPluginKind.IBM)]
        [InlineData(true, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        [InlineData(false, "RemoveLineToTransformerLinkFromHes", TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, false, MdmHesPluginKind.IBM)]
        public async Task TerranovaWorkForce_Commands_RabbitMQ_Async(bool hesResult, string commandType, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, bool useMse, bool useUte, MdmHesPluginKind hesPluginKind)
        {
            var cancellationToken = CancellationToken.None;
            var context = TestContext;

            var serverAddress = "amqp://fake.address.com:";
            var messageIntervalMsec = 999999;
            var nMessagesToPublish = 0;
            TestQueueRepository queueRepo = null;
            Func<int, int, IMdmUnitOfWork, IQueueV1Repository> getQueueRepository = (msgInterval, nMsgs, uow) =>
            {
                queueRepo = new TestQueueRepository(msgInterval, nMsgs) { UnitOfWork = uow };
                return queueRepo;
            };

            using (var uow = new TestRabbitMQCustomQueueUnitOfWork(context, messageIntervalMsec, hesPluginKind, nMessagesToPublish, getQueueRepository, fakeTelemanagement: false))
            using (var uowProcessing = new TestRabbitMQFakeQueueFilesystemUnitOfWork(uow, 999999, hesPluginKind, 0))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    if (useMse)
                        if (useUte)
                            CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "UTE");
                        else
                            CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE");
                    else if (useUte)
                        CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");
                    else
                        CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = hesPluginKind;

                    var kitQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    kitQueues.AddRange(StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo());
                    string allQueuesEnabled = kitQueues.Select(q => q.QueueName).SafeJoin(",|");
                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, useMse ? SampleORM.SampleCODMSE : null, useUte ? SampleORM.SampleCODUTE : null, null, null, setupPlugin, null, null, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;
                    string companyId = setupSinfo.GetId(context.Encryptor);
                    var commandTargetKind = GetCommandTargetKind(commandType);

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    if (MdmHesPluginKind.Zecca == hesPluginKind)
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZeccaLVNRemoteManagementSystem);
                    else if (MdmHesPluginKind.IBM == hesPluginKind)
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBMLVNRemoteManagementSystem);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceCmd = BuildCommandServiceWithFakeEipAuthToken(uow, repoCommands, null, null, wacMDMW, repoStandardHesIntegrationXml);

                    var request = BuildStandaloneCommandRequest(setupIdnex, commandType, cmdSetup, uow);

                    var workflowInfo = await Erp_StandardHesIntegration_WorkFlow_Async(serviceCmd, hesResult, setupCompany, setupIdn, request, commandTargetKind, setupPlugin, cancellationToken, companyId, repoStandardHesIntegrationXml, repoCommands, uow)
                        .ConfigureAwait(false);

                    // Process the received message

                    var responseQueue = workflowInfo.Response.QueueName;
                    var receivingQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();
                    var receivingQueueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, receivingQueues).EnabledQueues.Where(x => x.QueueName == responseQueue).First();

                    // remove any existing message from the filesystem
                    uowProcessing.ClearMessages(receivingQueueInfo);

                    uowProcessing.StoreTestMessage(workflowInfo.Response.Value, receivingQueueInfo);

                    await uowProcessing.ProcessMessagesAsync(receivingQueueInfo, 10, 10, cancellationToken);

                    await ValidateResponseProcessing(serviceCmd, workflowInfo, cancellationToken);

                    // check comm status

                    var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(workflowInfo.StandaloneCommandId);

                    AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.New);

                    await ErpCommunicationWorkFlowAsync(serviceCmd, workflowInfo.StandaloneCommandId, wacMDMW, cancellationToken).ConfigureAwait(false);
                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private async Task<TestCommandWorkflowInfo> Tamm_StandardHesIntegration_RabbitMQ_WorkFlow_Async(ICommandV1Service serviceCmd, StandardHesIntegrationV1XmlRepository repoStandardHesIntegrationXml, CommandV1DbRepository repoCommands, bool hesResult, CompanyMainInfoV1 setupCompany, string setupIdn, WebStandAloneCommandRequestV1 request, MdmCommandTargetKind targetKind, MdmHesPluginKind hesPluginKind, CancellationToken cancellationToken, string companyId, TestRabbitMQCustomQueueUnitOfWork uow)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            CleanUpDbTables(uow, "M_SCMD", "M_CMD");

            TrnDataOutcome<WebStandAloneCommandV1> enqueued = serviceCmd.EnqueueForWebApi(request);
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

            var workflowInfo = await StandardHesIntegration_RabbitMQ_FromValidationToSend_CommandWithoutPublishWorkFlow_Async(standAlonecommandId, request, hesResult, targetKind, repoStandardHesIntegrationXml, repoCommands, serviceCmd, hesPluginKind, cancellationToken, companyId, uow, setupIdn)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);

            return workflowInfo;
        }

        private async Task<TestCommandWorkflowInfo> Erp_StandardHesIntegration_WorkFlow_Async(ICommandV1Service serviceCmd, bool hesResult, CompanyMainInfoV1 setupCompany, string setupIdn, StandAloneCommandRequestV1 request, MdmCommandTargetKind targetKind, MdmHesPluginKind hesPluginKind, CancellationToken cancellationToken, string companyId, StandardHesIntegrationV1XmlRepository repoStandardHesIntegrationXml, CommandV1DbRepository repoCommands, TestRabbitMQCustomQueueUnitOfWork uow)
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

            TrnDataOutcome<StandAloneCommandMainInfoV1> enqueued = serviceCmd.EnqueueForExternalApi(request);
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

            var workflowInfo = await StandardHesIntegration_RabbitMQ_FromValidationToSend_CommandWithoutPublishWorkFlow_Async(standAlonecommandId, request, hesResult, targetKind, repoStandardHesIntegrationXml, repoCommands, serviceCmd, hesPluginKind, cancellationToken, companyId, uow, setupIdn)
                .ConfigureAwait(false);

            return workflowInfo;
        }

        private async Task<TestCommandWorkflowInfo> StandardHesIntegration_RabbitMQ_FromValidationToSend_CommandWithoutPublishWorkFlow_Async(string standAlonecommandId, StandAloneCommandRequestV1 request, bool hesResult, MdmCommandTargetKind targetKind, IStandardHesIntegrationCommandV1Repository repoStandardHesIntegrationXml, CommandV1DbRepository repoCommands, ICommandV1Service serviceCmd, MdmHesPluginKind hesPluginKind, CancellationToken cancellationToken, string companyId, TestRabbitMQCustomQueueUnitOfWork uow, string idn)
        {
            bool manualTest = false;

            var cmdSettings = request.Code.GetCommandCodeSettings();

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
            AssertTrue(!isaCmd.HesCommand.Id.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.New);
            AssertTrue(isaCmd.HesCommand.TargetKind == targetKind);
            AssertTrue(isaCmd.HesCommand.TargetExternalId == request.TargetExternalId);
            string action = null;
            string expectedQueueName, xmlRequestCode;
            (expectedQueueName, xmlRequestCode, action) = GetActionAndQueueName(request);

            var sendQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
            var queueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, sendQueues).EnabledQueues.Where(x => x.QueueName == expectedQueueName).First();

            await uow.ProcessQueueAsync(idn, queueInfo, 100, 100, 0, 0, cancellationToken);

            var sentMsgs = uow.GetSentMessages();
            var sentMessage = sentMsgs.Single();

            AssertTrue(uow.QueueName == expectedQueueName);

            TestCommandWorkflowInfo result;
            if (!manualTest)
            {
                AssertTrue(sentMessage.Contains($":Action=\"{action}\""));
                AssertTrue(sentMessage.Contains($"<{xmlRequestCode} xmlns"));
                AssertTrue(sentMessage.Contains($":{action}>"));
                AssertTrue(sentMessage.Contains($"</{xmlRequestCode}>"));

                StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentMessage);

                isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
                AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);
                Validate(isaCmd.HesCommand.RequestSentDate, DateTime.Now, applyTimeValidation: false);
                Validate(isaCmd.HesCommand.RequestContent.Raw, sentMessage);
                AssertTrue(isaCmd.HesCommand.RequestContent.Target == StandardHesIntegrationV1MappingHelper.MapCommandRequestTarget(expectedQueueName));

                await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                    .ConfigureAwait(false);

                isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
                AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);

                FailureInfoV1 failureInfo = null;
                if (!hesResult)
                {
                    failureInfo = new FailureInfoV1()
                    {
                        Code = StandardHesIntegrationV1GenericErrors.GE01Info.Item1,
                    };
                }

                MdmCommandOutcomeSource? mdmCommandOutcomeSource = null;

                QueueTextMessageV1 response;
                (mdmCommandOutcomeSource, response) = BuildCommandResponse(isaCmd, request, hesResult, failureInfo);

                result = new TestCommandWorkflowInfo()
                {
                    Request = request,
                    Response = response,
                    MdmCommandOutcomeSource = mdmCommandOutcomeSource,
                    IsaCmd = isaCmd,
                    HesResult = hesResult,
                    FailureInfo = failureInfo,
                    StandaloneCommandId = standAlonecommandId
                };
            }
            else
            {
                // For manual tests
                result = new TestCommandWorkflowInfo()
                {
                    Request = request,
                    Response = new QueueTextMessageV1()
                    {
                        //QueueName = StandardHesIntegrationConstants.SupplyPointResponseQueueName,
                        QueueName = StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName,
                        Value = "risposta al comando"
                    },
                    MdmCommandOutcomeSource = MdmCommandOutcomeSource.StandardXmlHesIntegrationSupplyPointResponse,
                    IsaCmd = isaCmd,
                    HesResult = hesResult,
                    FailureInfo = null,
                    StandaloneCommandId = standAlonecommandId
                };
            }

            return result;
        }

        private async Task ValidateResponseProcessing(ICommandV1Service serviceCmd, TestCommandWorkflowInfo workflowInfo, CancellationToken cancellationToken)
        {
            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(workflowInfo.StandaloneCommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Received);
            AssertTrue(!isaCmd.HesCommand.OutcomeContent.Raw.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.OutcomeContent.Source == workflowInfo.MdmCommandOutcomeSource);
            AssertTrue(isaCmd.HesCommand.OutcomeDate.HasValue);

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(workflowInfo.StandaloneCommandId);
            if (workflowInfo.HesResult)
            {
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Completed);
                AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Completed);
            }
            else
            {
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Failed);
                AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Failed);
            }


            AssertTrue(isaCmd.HesCommand.ExecutionDate.HasValue);
            AssertTrue(isaCmd.EndDate.HasValue);

            var webCommand = serviceCmd.SearchForStandAloneCommandWebApi(filters, settings).Data.ConvertTo<List<WebStandAloneCommandV1>>().First();
            AssertTrue(webCommand.ExecutionDate.HasValue);
            Validate(webCommand.ExecutionDate, isaCmd.HesCommand.ExecutionDate);
        }

        private MdmCommandTargetKind GetCommandTargetKind(string commandType)
        {
            switch (commandType)
            {
                case "AddSupplyPointToHes":
                case "UpdateSupplyPointToHes":
                case "RemoveSupplyPointFromHes":
                    return MdmCommandTargetKind.SupplyPoint;
                case "AddDeviceToHes":
                case "UpdateDeviceToHes":
                case "RemoveDeviceFromHes":
                case "AddDeviceToSupplyPointLinkToHes":
                case "UpdateDeviceToSupplyPointLinkToHes":
                case "RemoveDeviceToSupplyPointLinkFromHes":
                    return MdmCommandTargetKind.Meter;
                case "AddOperationalUnitToHes":
                case "UpdateOperationalUnitToHes":
                case "RemoveOperationalUnitFromHes":
                    return MdmCommandTargetKind.OperationalUnit;
                case "AddWorkForceOperatorToHes":
                case "UpdateWorkForceOperatorToHes":
                case "RemoveWorkForceOperatorFromHes":
                    return MdmCommandTargetKind.WorkForceOperator;
                case "AddSubstationToHes":
                case "UpdateSubstationToHes":
                case "RemoveSubstationFromHes":
                    return MdmCommandTargetKind.Substation;
                case "AddTransformerToHes":
                case "RemoveTransformerFromHes":
                case "AddSupplyPointToTransformerLinkToHes":
                case "RemoveSupplyPointToTransformerLinkFromHes":
                    return MdmCommandTargetKind.Transformer;
                case "AddLineToTransformerLinkToHes":
                case "RemoveLineToTransformerLinkFromHes":
                    return MdmCommandTargetKind.Line;
                default:
                    throw new Exception($"Unexpected command type in Unit Test: {commandType}");
            }
        }

        private WebStandAloneCommandRequestV1 BuildWebStandaloneCommandRequest(string companyId, string commandType, StandAloneCommandEnvironmentSetup cmdSetup, IMdmUnitOfWork uow)
        {
            WebStandAloneCommandRequestV1 request = null;

            switch (commandType)
            {
                case "AddSupplyPointToHes":
                    request = SampleDto.BuildSampleAddSupplyPointToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "UpdateSupplyPointToHes":
                    request = SampleDto.BuildSampleUpdateSupplyPointToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "RemoveSupplyPointFromHes":
                    request = SampleDto.BuildSampleRemoveSupplyPointFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "AddDeviceToHes":
                    request = SampleDto.BuildSampleAddDeviceToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    break;
                case "UpdateDeviceToHes":
                    request = SampleDto.BuildSampleUpdateDeviceToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    break;
                case "RemoveDeviceFromHes":
                    request = SampleDto.BuildSampleRemoveDeviceFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    break;
                case "AddDeviceToSupplyPointLinkToHes":
                    request = SampleDto.BuildSampleAddDeviceToSupplyPointLinkToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "UpdateDeviceToSupplyPointLinkToHes":
                    request = SampleDto.BuildSampleUpdateDeviceToSupplyPointLinkToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto, DateTime.Now.AddHours(3));
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "RemoveDeviceToSupplyPointLinkFromHes":
                    request = SampleDto.BuildSampleRemoveDeviceToSupplyPointLinkFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto, DateTime.Now);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "AddOperationalUnitToHes":
                    request = SampleDto.BuildSampleAddOperationalUnitToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0000001";
                    break;
                case "UpdateOperationalUnitToHes":
                    request = SampleDto.BuildSampleUpdateOperationalUnitToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0000001";
                    break;
                case "RemoveOperationalUnitFromHes":
                    request = SampleDto.BuildSampleRemoveOperationalUnitFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0000001";
                    break;
                case "AddWorkForceOperatorToHes":
                    request = SampleDto.BuildSampleAddWorkForceOperatorToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0001";
                    break;
                case "UpdateWorkForceOperatorToHes":
                    request = SampleDto.BuildSampleUpdateWorkForceOperatorToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0001";
                    break;
                case "RemoveWorkForceOperatorFromHes":
                    request = SampleDto.BuildSampleRemoveWorkForceOperatorFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0001";
                    break;
                case "AddSubstationToHes":
                    request = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    break;
                case "UpdateSubstationToHes":
                    request = SampleDto.BuildSampleUpdateSubstationToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    break;
                case "RemoveSubstationFromHes":
                    request = SampleDto.BuildSampleRemoveSubstationFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    break;
                case "AddTransformerToHes":
                    request = SampleDto.BuildSampleAddTransformerToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    break;
                case "RemoveTransformerFromHes":
                    request = SampleDto.BuildSampleRemoveTransformerFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    break;
                case "AddSupplyPointToTransformerLinkToHes":
                    request = SampleDto.BuildSampleAddSupplyPointToTransformerLinkToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "RemoveSupplyPointToTransformerLinkFromHes":
                    request = SampleDto.BuildSampleRemoveSupplyPointToTransformerLinkFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "AddLineToTransformerLinkToHes":
                    request = SampleDto.BuildSampleAddLineToTransformerLinkToHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    break;
                case "RemoveLineToTransformerLinkFromHes":
                    request = SampleDto.BuildSampleRemoveLineToTransformerLinkFromHesWebStandAloneCommandRequest(companyId, uow.Context.Data.Settings.Dto);
                    break;
                default:
                    Assert.True(false, $"Unexpected command type in Unit Test: {commandType}");
                    break;
            }

            return request;
        }

        private StandAloneCommandRequestV1 BuildStandaloneCommandRequest(string setupIdnex, string commandType, StandAloneCommandEnvironmentSetup cmdSetup, IMdmUnitOfWork uow)
        {
            StandAloneCommandRequestV1 request = null;

            switch (commandType)
            {
                case "AddSubstationToHes":
                    request = SampleDto.BuildSampleAddSubstationToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    break;
                case "UpdateSubstationToHes":
                    request = SampleDto.BuildSampleUpdateSubstationToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    break;
                case "RemoveSubstationFromHes":
                    request = SampleDto.BuildSampleRemoveSubstationFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    break;
                case "AddTransformerToHes":
                    request = SampleDto.BuildSampleAddTransformerToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    break;
                case "RemoveTransformerFromHes":
                    request = SampleDto.BuildSampleRemoveTransformerFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    break;
                case "AddSupplyPointToTransformerLinkToHes":
                    request = SampleDto.BuildSampleAddSupplyPointToTransformerLinkToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "RemoveSupplyPointToTransformerLinkFromHes":
                    request = SampleDto.BuildSampleRemoveSupplyPointToTransformerLinkFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;
                    break;
                case "AddLineToTransformerLinkToHes":
                    request = SampleDto.BuildSampleAddLineToTransformerLinkToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    break;
                case "RemoveLineToTransformerLinkFromHes":
                    request = SampleDto.BuildSampleRemoveLineToTransformerLinkFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    break;
                default:
                    Assert.True(false, $"Unexpected command type in Unit Test: {commandType}");
                    break;
            }

            return request;
        }
    }
}
