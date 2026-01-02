using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.Queues;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.Tamm.Abstractions;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using static Terranova.EIP.Plugin.MDMM.Domain.V1.ReadingData;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public partial class WorkOrderServiceTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GetTerranovaWorkForceMainSubstitutionWorkForceOrder_ExternalHesFlow_RabbitMQ_Data()
        {
            yield return new object[] { MdmWorkOrderCode.Substitution, false, true, CancellationToken.None, MdmHesPluginKind.Zecca };
            yield return new object[] { MdmWorkOrderCode.Substitution, true, true, CancellationToken.None, MdmHesPluginKind.Zecca };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, false, true, CancellationToken.None, MdmHesPluginKind.Zecca };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true, true, CancellationToken.None, MdmHesPluginKind.Zecca };

            yield return new object[] { MdmWorkOrderCode.Substitution, false, false, CancellationToken.None, MdmHesPluginKind.Zecca };
            yield return new object[] { MdmWorkOrderCode.Substitution, true, false, CancellationToken.None, MdmHesPluginKind.Zecca };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, false, false, CancellationToken.None, MdmHesPluginKind.Zecca };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true, false, CancellationToken.None, MdmHesPluginKind.Zecca };

            yield return new object[] { MdmWorkOrderCode.Substitution, false, true, CancellationToken.None, MdmHesPluginKind.IBM };
            yield return new object[] { MdmWorkOrderCode.Substitution, true, true, CancellationToken.None, MdmHesPluginKind.IBM };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, false, true, CancellationToken.None, MdmHesPluginKind.IBM };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true, true, CancellationToken.None, MdmHesPluginKind.IBM };

            yield return new object[] { MdmWorkOrderCode.Substitution, false, false, CancellationToken.None, MdmHesPluginKind.IBM };
            yield return new object[] { MdmWorkOrderCode.Substitution, true, false, CancellationToken.None, MdmHesPluginKind.IBM };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, false, false, CancellationToken.None, MdmHesPluginKind.IBM };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true, false, CancellationToken.None, MdmHesPluginKind.IBM };
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceMainSubstitutionWorkForceOrder_ExternalHesFlow_RabbitMQ_Data))]
        public async Task WorkOrderService_TerranovaWorkForceMainSubstitutionWorkForceOrder_RabbitMQ_Async(string workOrderCode, bool is1G2G, bool hesCommandResult, CancellationToken cancellationToken, MdmHesPluginKind hesPluginKind)
        {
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
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IUTD");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = hesPluginKind;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    string removalHesProtocolCode = null;
                    string expectedInstallationMeterCode = null;

                    if (MdmHesPluginKind.Zecca == hesPluginKind)
                    {
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem);
                    }
                    else if (MdmHesPluginKind.IBM == hesPluginKind)
                    {
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem);
                    }

                    if (is1G2G)
                    {
                        removalHesProtocolCode = "ENEL_1G_GISM";
                        expectedInstallationMeterCode = MdmElectricMeterCode.GEMIS;
                    }
                    else
                    {
                        removalHesProtocolCode = "ENEL_2G_GEMIS";
                        expectedInstallationMeterCode = MdmElectricMeterCode.GEMIS;
                    }

                    var kitQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    kitQueues.AddRange(StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo());
                    string allQueuesEnabled = kitQueues.Select(q => q.QueueName).SafeJoin(",|");

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, removalHesProtocolCode, null, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);
                    var toInstallMse = SampleORM.BuildSampleMSE(setupService, uow.Context, setupIdn, "00000000001");
                    toInstallMse = SampleORM.CreateSampleMSE(uow, toInstallMse);

                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string removalCause = "CAUSALERIM";
                    string tariffCode = "TARIFFCODE";
                    uint primaryElementRatioTransformer = 125;
                    uint secondaryElementRatioTransformer = 5;

                    BuildDefaultCommandSettings(uow, setupCompany.Id);

                    WorkOrderRequestV1 request = null;
                    string expectedCommandCode = null;

                    switch (workOrderCode)
                    {
                        case MdmWorkOrderCode.Substitution:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionForSecondGenerationDeviceOfElectricService(expectedInstallationMeterCode, tariffCode);

                                expectedCommandCode = MdmCommandCode.Substitution;
                            }
                            break;

                        case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                            {
                                request = WorkOrders
                                    .Request(MdmServiceKind.Electric, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                    .SubstitutionWithoutReprogrammingForSecondGenerationDeviceOfElectricService(expectedInstallationMeterCode, tariffCode);

                                expectedCommandCode = MdmCommandCode.SubstitutionWithoutReprogramming;
                            }
                            break;
                    }

                    request.SupplyPointGroup = "SUPGRP0001";
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;
                    request.CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    string companyId = setupSinfo.GetId(context.Encryptor);
                    var queueName = StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName;
                    var sendQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    var queueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, sendQueues).EnabledQueues.Where(x => x.QueueName == queueName).First();

                    // Send the command
                    await uow.ProcessQueueAsync(setupIdn, queueInfo, 100, 100, 0, 0, cancellationToken);

                    var sentMsgs = uow.GetSentMessages();
                    var sentMessage = sentMsgs.Single();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentMessage);
                    var orderRequest = sentMessage.DeserializeXml<CustomerManagementOrderRequest>();

                    Assert.Equal(cmdWo.HesTicket.Value.ToString(), orderRequest.RequestId);

                    var cmoCode = WorkOrderCode.Substitution;

                    if (is1G2G)
                    {
                        cmoCode = WorkOrderCode.Substitution1G2G;
                        AssertTrue(orderRequest.Create.WorkOrderCode == cmoCode);
                        AssertTrue(orderRequest.Create.Substitution1G2G.MeterSerialNumber == request.DeviceSerialNumber);
                    }
                    else
                    {
                        cmoCode = WorkOrderCode.Substitution;
                        AssertTrue(orderRequest.Create.WorkOrderCode == cmoCode);
                        AssertTrue(orderRequest.Create.Substitution.MeterSerialNumber == request.DeviceSerialNumber);
                    }

                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), hesCommandResult, hesCommandResult ? null : new FailureInfoV1() { Code = "GE01", Message = "Non-compliant XML" });

                    // Build and process the response message

                    var responseQueue = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName;
                    var receivingQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();
                    var receivingResponseQueueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, receivingQueues).EnabledQueues.Where(x => x.QueueName == responseQueue).First();

                    // remove any existing message from the filesystem
                    uowProcessing.ClearMessages(receivingResponseQueueInfo);

                    uowProcessing.StoreTestMessage(responseContent, receivingResponseQueueInfo);

                    await uowProcessing.ProcessMessagesAsync(receivingResponseQueueInfo, 10, 10, cancellationToken);

                    cmdWo = loadPrimaryCommand();

                    if (hesCommandResult)
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);
                    }
                    else
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Failed);
                    }

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    if (hesCommandResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        var wfoInfo = new WorkForceOrderInfoV1()
                        {
                            OperationalUnitExternalId = request.WorkForceInfo.OperationalUnitExternalId,
                            OperatorExternalId = request.WorkForceInfo.OperatorExternalId,
                        };

                        var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, true, toInstallMse.CODMSE, request.DeviceSerialNumber, wfoInfo, removalCause, primaryElementRatioTransformer, secondaryElementRatioTransformer);

                        // Build and process the publish message

                        var publishQueue = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName;
                        var receivingPublishQueueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, receivingQueues).EnabledQueues.Where(x => x.QueueName == publishQueue).First();

                        var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);

                        // remove any existing message from the filesystem
                        uowProcessing.ClearMessages(receivingPublishQueueInfo);

                        uowProcessing.StoreTestMessage(publishContent, receivingPublishQueueInfo);

                        await uowProcessing.ProcessMessagesAsync(receivingPublishQueueInfo, 10, 10, cancellationToken);

                        cmdWo = loadPrimaryCommand();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdWo = loadPrimaryCommand();
                        wo = loadWorkOrder();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);

                        AssertTrue(cmdWo.AdditionalDeviceId == toInstallMse.GetId(uow.Encryptor));
                        AssertTrue(cmdWo.AdditionalDeviceSerialNumber == toInstallMse.CODMSE);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "P");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                        AssertTrue(mdmwOutcome.OperatorExternalId == request.WorkForceInfo.OperatorExternalId);
                        AssertTrue(mdmwOutcome.OperationalUnitExternalId == request.WorkForceInfo.OperationalUnitExternalId);
                        AssertTrue(mdmwOutcome.Removal.RemovalCause == removalCause);
                        AssertTrue(!mdmwOutcome.Removal.Readings.IsNullOrEmpty());
                        AssertTrue(!mdmwOutcome.Installation.Readings.IsNullOrEmpty());
                        AssertTrue(mdmwOutcome.Installation.MeterCode == toInstallMse.CODMSE);
                        AssertTrue(mdmwOutcome.Installation.PrimaryElementRatioTransformer == primaryElementRatioTransformer); ;
                        AssertTrue(mdmwOutcome.Installation.SecondaryElementRatioTransformer == secondaryElementRatioTransformer);

                        var cmdInfo = serviceCmd.SearchForApi(new CommandV1Constraints() { WorkOrderId = wo.Id }, new CommandV1Filters(), new TrnSearchSettingsV1()).Data.First().ConvertTo<CommandInfoV1>();
                        AssertTrue(cmdInfo.AdditionalDeviceSerialNumber == toInstallMse.CODMSE);
                        AssertTrue(cmdInfo.AdditionalDeviceId == toInstallMse.GetId(uow.Encryptor));

                        var currentIutd = M_IUTDDB.LoadCurrent(setupIdn, woSetup.Ute.KUT, MdmSupplyPointDataCode.TariffConfiguration, uow);
                        var valIutd = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(currentIutd.VAL, uow.Context);

                        AssertTrue(tariffCode == valIutd.TariffCode);
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);

                        var mdmwOutcome = serviceWo.BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(wo);

                        AssertTrue(mdmwOutcome.Esito == "N");
                        AssertTrue(mdmwOutcome.RequestId == request.RequestId);
                    }

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                    {
                        Id = wo.Id,
                        CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                        Result = true,
                        Status = wo.Status,
                        EndDate = DateTime.Now,
                        LastEditingDate = DateTime.Now,
                        OutcomeDate = DateTime.Now,
                        OutcomeRawContent = "ORC",
                        SentDate = DateTime.Now,
                        SentRawContent = "SRC",
                    });

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task WorkOrderService_TerranovaReadingsRemoteDataReadingMassiveWorkOrderWithRetrieveDataFromStorageOrDefaultStrategy_RabbitMQ_Async(MdmHesPluginKind hesPluginKind)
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
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_IREA");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = hesPluginKind;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var kitQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    kitQueues.AddRange(StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo());
                    string allQueuesEnabled = kitQueues.Select(q => q.QueueName).SafeJoin(",|");

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    if (MdmHesPluginKind.Zecca == hesPluginKind)
                    {
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                    }
                    else if (MdmHesPluginKind.IBM == hesPluginKind)
                    {
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                    }

                    var woSetup2 = new WorkOrderEnvironmentSetup();
                    woSetup2.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012802", "IT017E90000002", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);

                    var woSetup3 = new WorkOrderEnvironmentSetup();
                    woSetup3.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012803", "IT017E90000003", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);

                    var woSetup4 = new WorkOrderEnvironmentSetup();
                    woSetup4.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012804", "IT017E90000004", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);

                    var woSetup5 = new WorkOrderEnvironmentSetup();
                    woSetup5.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012805", "IT017E90000005", setupMmuDmon, setupDmof, setupPlugin, setupSinfo, setupMplg, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);

                    var notExistingSerialNumber = "08T4E5A7414012806";
                    var notExistingSupplyPointCode = "IT017E90000006";

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    string requestWorkOrderCode = MdmWorkOrderCode.DataReading;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";
                    string requestExternalId2 = "CA2";

                    var requestContent1 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                    };

                    var requestContent2 = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = MdmDataReadingCode.Totalizers,
                        Criteria = MdmDataReadingFilterMode.Billing,
                        BillingPeriod = MdmDataReadingBillingPeriod.Last,
                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.RetrieveDataFromStorageOrDefault,
                        Sign = MdmElectricReadingSign.Input
                    };

                    var request1_1 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ1", DeviceSerialNumber = woSetup1.Device.SerialNumber, SupplyPointCode = woSetup1.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ2", DeviceSerialNumber = woSetup2.Device.SerialNumber, SupplyPointCode = woSetup2.SupplyPoint.Code}
                        }).ToList(),
                    };

                    var request1_2 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = woSetup3.Device.SerialNumber, SupplyPointCode = woSetup3.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ4", DeviceSerialNumber = woSetup4.Device.SerialNumber, SupplyPointCode = woSetup4.SupplyPoint.Code}
                        }).ToList(),
                    };

                    var request2 = new MassiveWorkOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.DataReading,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent2.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId2,
                        LinkedId = request1_1.ExternalId,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ5", DeviceSerialNumber = woSetup5.Device.SerialNumber, SupplyPointCode = woSetup5.SupplyPoint.Code },
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ6", DeviceSerialNumber = notExistingSerialNumber, SupplyPointCode = notExistingSupplyPointCode}
                        }).ToList(),
                    };

                    var result1_1 = serviceWo.EnqueueForMassiveExternalApi(request1_1);
                    AssertTrue(result1_1.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1_1.Info.Count == request1_1.WorkOrderRequests.Count());
                    AssertTrue(result1_1.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1_1.WorkOrderRequests.Count());
                    AssertTrue(result1_1.Data.Where(x => x.Id == request1_1.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1_1.Data.Where(x => x.Id == request1_1.WorkOrderRequests[1].RequestId).Count() == 1);

                    var result1_2 = serviceWo.EnqueueForMassiveExternalApi(request1_2);
                    AssertTrue(result1_2.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result1_2.Info.Count == request1_2.WorkOrderRequests.Count());
                    AssertTrue(result1_2.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request1_2.WorkOrderRequests.Count());
                    AssertTrue(result1_2.Data.Where(x => x.Id == request1_2.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result1_2.Data.Where(x => x.Id == request1_2.WorkOrderRequests[1].RequestId).Count() == 1);


                    var result2 = serviceWo.EnqueueForMassiveExternalApi(request2);
                    AssertTrue(result2.Info.Status == TrnDataOutcomeStatus.Success);
                    AssertTrue(result2.Info.Count == request2.WorkOrderRequests.Count());
                    AssertTrue(result2.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == request2.WorkOrderRequests.Count());
                    AssertTrue(result2.Data.Where(x => x.Id == request2.WorkOrderRequests[0].RequestId).Count() == 1);
                    AssertTrue(result2.Data.Where(x => x.Id == request2.WorkOrderRequests[1].RequestId).Count() == 1);

                    Func<List<InternalMassiveWorkOrderExtendedV1>> searchMassiveWo = () =>
                    {
                        var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1_1.ExternalId, request2.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                        return serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1()); ;
                    };

                    var inProgressMWo = searchMassiveWo();

                    AssertTrue(inProgressMWo.Count() == 2);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);
                    M_CAMKEY mcamKey2 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-1);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_PROC set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where (IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}') or (IDN ='{mcamKey2.IDN}' and kcam='{mcamKey2.KCAM}')");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1_1.WorkOrderRequests.Count() + request1_2.WorkOrderRequests.Count();
                    int totWo2 = request2.WorkOrderRequests.Count();
                    int totWo = totWo1 + totWo2;

                    AssertTrue(affectedRowsCount == totWo);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(1, 100, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId2).Count() == 1);

                    var mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    var mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == (request1_1.WorkOrderRequests.Count() + request1_2.WorkOrderRequests.Count()));
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == request2.WorkOrderRequests.Count());
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    var mse1 = woSetup1.Mse;
                    var mse2 = woSetup2.Mse;
                    var mse3 = woSetup3.Mse;
                    var mse4 = woSetup4.Mse;
                    var mse5 = woSetup5.Mse;
                    var codmse6 = notExistingSerialNumber;

                    var lastBillingDateTime = new DateTime(dtNow.Year, dtNow.Month, 1, 0, 0, 0, DateTimeKind.Local);

                    M_IREA mireaMse1Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage4 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage5 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse1Storage6 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse1.IDN, KSE = mse1.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse1Storage1, uow);
                    M_IREADB.Create(mireaMse1Storage2, uow);
                    M_IREADB.Create(mireaMse1Storage3, uow);
                    M_IREADB.Create(mireaMse1Storage4, uow);
                    M_IREADB.Create(mireaMse1Storage5, uow);
                    M_IREADB.Create(mireaMse1Storage6, uow);

                    M_IREA mireaMse2Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage4 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage5 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse2Storage6 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Exc, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse2.IDN, KSE = mse2.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse2Storage1, uow);
                    M_IREADB.Create(mireaMse2Storage2, uow);
                    M_IREADB.Create(mireaMse2Storage3, uow);
                    M_IREADB.Create(mireaMse2Storage4, uow);
                    M_IREADB.Create(mireaMse2Storage5, uow);
                    M_IREADB.Create(mireaMse2Storage6, uow);

                    M_IREA mireaMse5Storage1 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_EnActive_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse5Storage2 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.Tot_IndReactiveEn_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };
                    M_IREA mireaMse5Storage3 = new M_IREA { DTCL = lastBillingDateTime, TYPL = MdmReadingMeasureType.PeakPower_Active_Wit, DTE = dtNow, FVAL = MdmReadingValidity.Ok, IDN = mse5.IDN, KSE = mse5.KSE, RSRC = MdmExternalDataSource.Hes, TLE = MdmReadingType.BillingPeriod, TSRC = MdmReadingOrigin.DataReading, VR1 = 10, VR2 = 11, VR3 = 12, VR4 = 13, VR5 = 14, VR6 = 15, VTOT = 15 };

                    M_IREADB.Create(mireaMse5Storage1, uow);
                    M_IREADB.Create(mireaMse5Storage2, uow);
                    M_IREADB.Create(mireaMse5Storage3, uow);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    var mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    var mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    var woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    var woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    var woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    var woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();
                    var woMse5 = mwo2Items.Where(x => x.DeviceSerialNumber == mse5.CODMSE).First();
                    var woMse6 = mwo2Items.Where(x => x.DeviceSerialNumber == codmse6).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse5.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse5.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse5.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse6.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse6.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse6.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse6.Status == MdmWorkOrderStatus.Failed);
                    AssertTrue(woMse6.FailureInfo != null && !woMse6.FailureInfo.Message.IsNullOrWhiteSpace());

                    var cmdsWoMse1 = repoCommands.SearchForWorkOrder(woMse1.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse1?.Count() ?? 0) == 0);

                    var cmdsWoMse2 = repoCommands.SearchForWorkOrder(woMse2.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse2?.Count() ?? 0) == 0);

                    var cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse3.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Code == MdmCommandCode.TotalizersReading && cmdsWoMse4.First().Status == MdmCommandStatus.New);

                    var cmdsWoMse5 = repoCommands.SearchForWorkOrder(woMse5.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse5?.Count() ?? 0) == 0);

                    var cmdsWoMse6 = repoCommands.SearchForWorkOrder(woMse6.Id, new TrnSearchSettingsV1());
                    AssertTrue((cmdsWoMse6?.Count() ?? 0) == 0);

                    var cmdWoMse3 = cmdsWoMse3.First();
                    var cmdWoMse4 = cmdsWoMse4.First();

                    string companyId = setupSinfo.GetId(context.Encryptor);
                    var queueName = StandardHesIntegrationConstants.ReadingOrderRequestQueueName;
                    var sendQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    var queueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, sendQueues).EnabledQueues.Where(x => x.QueueName == queueName).First();

                    // Send the command
                    await uow.ProcessQueueAsync(setupSinfo.IDN, queueInfo, 100, 100, 0, 0, cancellationToken);

                    var sentMsgs = uow.GetSentMessages();
                    var sentMessage = sentMsgs.Single();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentMessage);

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Pending);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Pending);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 2);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    woMse1 = mwo1Items.Where(x => x.DeviceSerialNumber == mse1.CODMSE).First();
                    woMse2 = mwo1Items.Where(x => x.DeviceSerialNumber == mse2.CODMSE).First();
                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();
                    woMse5 = mwo2Items.Where(x => x.DeviceSerialNumber == mse5.CODMSE).First();
                    woMse6 = mwo2Items.Where(x => x.DeviceSerialNumber == codmse6).First();

                    AssertTrue(woMse1.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse1.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse1.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse2.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse2.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse2.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse5.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse5.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse5.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse6.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse6.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse6.RequestStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse6.Status == MdmWorkOrderStatus.Failed);

                    // Build and process the response message

                    var responseQueue = StandardHesIntegrationConstants.ReadingOrderResponseQueueName;
                    var receivingQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();
                    var receivingResponseQueueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, receivingQueues).EnabledQueues.Where(x => x.QueueName == responseQueue).First();

                    // remove any existing message from the filesystem
                    uowProcessing.ClearMessages(receivingResponseQueueInfo);

                    var responseMse3Content = SampleStandardHesIntegration.BuildReadingOrderResponseRawValue(cmdWoMse3.HesTicket.Value.ToString(), true);
                    uowProcessing.StoreTestMessage(responseMse3Content, receivingResponseQueueInfo);

                    var responseMse4Content = SampleStandardHesIntegration.BuildReadingOrderResponseRawValue(cmdWoMse4.HesTicket.Value.ToString(), true);
                    uowProcessing.StoreTestMessage(responseMse4Content, receivingResponseQueueInfo);

                    // process the responses
                    await uowProcessing.ProcessMessagesAsync(receivingResponseQueueInfo, 10, 10, cancellationToken);


                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    AssertTrue(cmdWoMse3.Status == MdmCommandStatus.Pending);
                    AssertTrue(cmdWoMse4.Status == MdmCommandStatus.Pending);

                    // Build and process the publish message

                    var publishQueue = StandardHesIntegrationConstants.ReadingOrderPublishQueueName;
                    var receivingPublishQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();
                    var receivingPublishQueueInfo = uow.SearchEnabledQueuesForAddress(true, companyId, receivingPublishQueues).EnabledQueues.Where(x => x.QueueName == publishQueue).First();

                    // remove any existing message from the filesystem
                    uowProcessing.ClearMessages(receivingPublishQueueInfo);

                    var publishMse3Content = SampleStandardHesIntegration.BuildReadingOrderPublish(cmdWoMse3.HesTicket.Value.ToString(), false, cmdWoMse3.DeviceSerialNumber, woMse3.SupplyPointCode).SerializeAsXml(Encoding.UTF8);
                    uowProcessing.StoreTestMessage(publishMse3Content, receivingPublishQueueInfo);

                    var publishMse4Content = SampleStandardHesIntegration.BuildReadingOrderPublish(cmdWoMse4.HesTicket.Value.ToString(), true, cmdWoMse4.DeviceSerialNumber, woMse3.SupplyPointCode).SerializeAsXml(Encoding.UTF8);
                    uowProcessing.StoreTestMessage(publishMse4Content, receivingPublishQueueInfo);

                    // process the responses
                    await uowProcessing.ProcessMessagesAsync(receivingPublishQueueInfo, 10, 10, cancellationToken);



                    await serviceWo.ImportCommandsRawDataAsync(100, 10, cancellationToken).ConfigureAwait(false);

                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Received);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Received);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(0, 0, cancellationToken);
                    await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(0, 0, cancellationToken);


                    cmdsWoMse3 = repoCommands.SearchForWorkOrder(woMse3.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse3 != null && cmdsWoMse3.Count == 1 && cmdsWoMse3.First().Status == MdmCommandStatus.Failed);

                    cmdsWoMse4 = repoCommands.SearchForWorkOrder(woMse4.Id, new TrnSearchSettingsV1());
                    AssertTrue(cmdsWoMse4 != null && cmdsWoMse4.Count == 1 && cmdsWoMse4.First().Status == MdmCommandStatus.Completed);

                    cmdWoMse3 = cmdsWoMse3.First();
                    cmdWoMse4 = cmdsWoMse4.First();

                    inProgressMWo = searchMassiveWo();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = searchMassiveWo();

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    woMse3 = mwo1Items.Where(x => x.DeviceSerialNumber == mse3.CODMSE).First();
                    woMse4 = mwo1Items.Where(x => x.DeviceSerialNumber == mse4.CODMSE).First();

                    AssertTrue(woMse3.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse3.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                    AssertTrue(woMse3.Status == MdmWorkOrderStatus.InProgress);

                    AssertTrue(woMse4.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(woMse4.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(woMse4.Status == MdmWorkOrderStatus.InProgress);

                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse1.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse2.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse3.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse4.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse5.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Completed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });
                    repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1 { Id = woMse6.Id, CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed, Result = true, Status = MdmWorkOrderStatus.Failed, EndDate = DateTime.Now, LastEditingDate = DateTime.Now });

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    inProgressMWo = serviceWo.SearchMassive(new MassiveWorkOrderV1Filters() { Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished) }, new TrnSearchSettingsV1());

                    mwo1 = inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First();
                    mwo2 = inProgressMWo.Where(x => x.ExternalId == requestExternalId2).First();

                    mwo1Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo1.Id) }, new TrnSearchSettingsV1());
                    mwo2Items = serviceWo.SearchForExtended(new WorkOrderV1Filters { MassiveWorkOrderId = new TrnStringFilter(mwo2.Id) }, new TrnSearchSettingsV1());

                    AssertTrue(mwo1.SupplyPointsInvolvedCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersCounter == 3);
                    AssertTrue(mwo1.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo1.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo1.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo1.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo1);
                    AssertTrue(mwo1.CompletedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 4);
                    AssertTrue(mwo1.EndedWorkOrdersCounter == 4);
                    AssertTrue(mwo1.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo1.FailedWorkOrdersInExecutionMacroPhaseCounter == 1);
                    AssertTrue(mwo1.FailedWorkOrdersInRequestMacroPhaseCounter == 0);

                    AssertTrue(mwo2.SupplyPointsInvolvedCounter == totWo2);
                    AssertTrue(mwo2.CompletedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.FailedWorkOrdersCounter == 1);
                    AssertTrue(mwo2.CanceledWorkOrdersCounter == 0);
                    AssertTrue(mwo2.InProgressWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInRequestMacroPhaseCounter == totWo2 - 1);
                    AssertTrue(mwo2.CompletedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.CompletedWorkOrdersInCommunicationMacroPhaseCounter == 2);
                    AssertTrue(mwo2.EndedWorkOrdersCounter == 2);
                    AssertTrue(mwo2.FailedWorkOrdersInCommunicationMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInExecutionMacroPhaseCounter == 0);
                    AssertTrue(mwo2.FailedWorkOrdersInRequestMacroPhaseCounter == 1);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }



        [Theory]
        [InlineData(MdmHesPluginKind.Zecca, true, true, true)]
        [InlineData(MdmHesPluginKind.Zecca, true, true, false)]
        [InlineData(MdmHesPluginKind.Zecca, true, false, true)]
        [InlineData(MdmHesPluginKind.Zecca, true, false, false)]
        [InlineData(MdmHesPluginKind.IBM, true, true, true)]
        [InlineData(MdmHesPluginKind.IBM, true, true, false)]
        [InlineData(MdmHesPluginKind.IBM, true, false, true)]
        [InlineData(MdmHesPluginKind.IBM, true, false, false)]
        [InlineData(MdmHesPluginKind.Zecca, false, true, true)]
        [InlineData(MdmHesPluginKind.Zecca, false, true, false)]
        [InlineData(MdmHesPluginKind.Zecca, false, false, true)]
        [InlineData(MdmHesPluginKind.Zecca, false, false, false)]
        [InlineData(MdmHesPluginKind.IBM, false, true, true)]
        [InlineData(MdmHesPluginKind.IBM, false, true, false)]
        [InlineData(MdmHesPluginKind.IBM, false, false, true)]
        [InlineData(MdmHesPluginKind.IBM, false, false, false)]
        public async Task WorkOrderService_TerranovaReadingsDataReadingWorkForceOrderWithCompleteMeasuresCode_RabbitMQ_Async(MdmHesPluginKind hesPluginKind, bool useBillingPeriodCriteria, bool hesCommandResult, bool buildMdmmNotificationFromOrder)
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
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_IREA", "M_IREAP");

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, repoReadings);
                    var serviceCmd = BuildCommandService(uow, repoCommands);
                    var readingService = BuildReadingService(uow);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = hesPluginKind;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    switch (hesPluginKind)
                    {
                        case MdmHesPluginKind.Zecca:
                            {
                                ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZecca1GMeterRemoteManagementSystem);
                                ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                                ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForZeccaFieldOrderManagementSystem);
                            }
                            break;

                        case MdmHesPluginKind.IBM:
                            {
                                ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBM1GMeterRemoteManagementSystem);
                                ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                                ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForIBMFieldOrderManagementSystem);
                            }
                            break;
                    }

                    var kitQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    kitQueues.AddRange(StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo());
                    string allQueuesEnabled = kitQueues.Select(q => q.QueueName).SafeJoin(",|");

                    var woSetup = new WorkOrderEnvironmentSetup();
                    woSetup.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null, "ENEL_2G_GEMIS", null, primaryAddressFeatures: allQueuesEnabled, queueServiceUserName: "fakeuser", queueServiceEncryptedPassword: uow.Encryptor.Encrypt("fakepwd"), serverAddress: serverAddress);
                    SINFO setupSinfo = woSetup.Sinfo;
                    M_PLG setupMplg = woSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup.Company;

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaReadings;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.WorkForce;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;
                    string expectedCommandCode = MdmCommandCode.CompleteMeasuresReading;

                    MdmDataReadingFilterMode? criteria = useBillingPeriodCriteria ? MdmDataReadingFilterMode.Billing : null;
                    MdmDataReadingBillingPeriod? billingPeriod = useBillingPeriodCriteria ? MdmDataReadingBillingPeriod.Last : null;

                    WorkOrderRequestV1 request = WorkOrders
                        .Request(setupService, woSetup.SupplyPoint.Code, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                        .DataReadingCompleteMeasuresElectricService(criteria, billingPeriod);
                    request.WorkForceInfo = WorkOrders.BuildSampleWorkForceOrderInfo();
                    request.DueDate = requestDueDate;
                    request.ErpCode = requestErpCode;
                    request.ExecutionMode = requestMode;
                    request.ExternalCompanyCode = setupSinfo.IDNEX;
                    request.ExternalId = "EXT";
                    request.LinkedId = null;
                    request.OperatorDescription = requestOperatorDescription;
                    request.StartDate = requestStartDate;
                    request.CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    var result = serviceWo.EnqueueForExternalApi(request, true);
                    AssertTrue(result.Info.Status == TrnDataOutcomeStatus.Success);

                    string createdWoId = result.Data.Id;

                    Func<InternalWorkOrderV1> loadWorkOrder = () =>
                    {
                        return serviceWo.SearchForExtended(new WorkOrderV1Filters() { Id = new TrnStringFilter(createdWoId) }, new TrnSearchSettingsV1()).First();
                    };

                    Func<InternalCommandV1> loadPrimaryCommand = () =>
                    {
                        return repoCommands.SearchForWorkOrder(createdWoId, new TrnSearchSettingsV1()).First();
                    };

                    var wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.New);

                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var cmdsWo = repoCommands.SearchForWorkOrder(wo.Id, new TrnSearchSettingsV1());

                    AssertTrue(cmdsWo != null && cmdsWo.Count == 1);
                    AssertTrue(cmdsWo.Where(x => x.Code == expectedCommandCode).Count() == 1);
                    var cmdWo = cmdsWo.First();
                    AssertTrue(cmdWo.Status == MdmCommandStatus.New);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                    AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.New);
                    AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                    var queueName = StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName;
                    var sendQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                    var queueInfo = uow.SearchEnabledQueuesForAddress(true, setupCompany.Id, sendQueues).EnabledQueues.Where(x => x.QueueName == queueName).First();

                    // Send the command
                    await uow.ProcessQueueAsync(setupSinfo.IDN, queueInfo, 100, 100, 0, 0, cancellationToken);

                    var sentMsgs = uow.GetSentMessages();
                    var sentMessage = sentMsgs.Single();

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(sentMessage);
                    var xmlRequest = sentMessage.DeserializeXml<CustomerManagementOrderRequest>();

                    AssertTrue(xmlRequest.RequestId == cmdWo.HesTicket.Value.ToString());

                    var cmoCode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.CompleteMeasuresReading;
                    AssertTrue(xmlRequest.Create.WorkOrderCode == cmoCode);
                    AssertTrue(xmlRequest.Create.CompleteMeasuresReading.MeterSerialNumber == request.DeviceSerialNumber);

                    var responseContent = SampleStandardHesIntegration.BuildCustomerManagementOrderResponseRawValue(cmdWo.HesTicket.Value.ToString(), hesCommandResult, hesCommandResult ? null : new FailureInfoV1() { Code = "GE01", Message = "Non-compliant XML" });

                    // Build and process the response message

                    var responseQueue = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName;
                    var receivingQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();
                    var receivingResponseQueueInfo = uow.SearchEnabledQueuesForAddress(true, setupCompany.Id, receivingQueues).EnabledQueues.Where(x => x.QueueName == responseQueue).First();

                    // remove any existing message from the filesystem
                    uowProcessing.ClearMessages(receivingResponseQueueInfo);

                    uowProcessing.StoreTestMessage(responseContent, receivingResponseQueueInfo);

                    await uowProcessing.ProcessMessagesAsync(receivingResponseQueueInfo, 10, 10, cancellationToken);

                    cmdWo = loadPrimaryCommand();

                    if (hesCommandResult)
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Pending);
                    }
                    else
                    {
                        AssertTrue(cmdWo.Status == MdmCommandStatus.Failed);
                    }

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);
                    await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                    wo = loadWorkOrder();

                    if (hesCommandResult)
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.InProgress);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);

                        var wfoInfo = new WorkForceOrderInfoV1()
                        {
                            OperationalUnitExternalId = request.WorkForceInfo.OperationalUnitExternalId,
                            OperatorExternalId = request.WorkForceInfo.OperatorExternalId,
                        };

                        var publishItem = SampleStandardHesIntegration.BuildCustomerManagementOrderPublish(cmdWo.HesTicket.Value.ToString(), true, null, cmoCode, true, request.DeviceSerialNumber, null, wfoInfo);

                        // Build and process the publish message

                        var publishQueue = StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName;
                        var receivingPublishQueueInfo = uow.SearchEnabledQueuesForAddress(true, setupCompany.Id, receivingQueues).EnabledQueues.Where(x => x.QueueName == publishQueue).First();

                        var publishContent = publishItem.SerializeAsXml(Encoding.UTF8);

                        // remove any existing message from the filesystem
                        uowProcessing.ClearMessages(receivingPublishQueueInfo);

                        uowProcessing.StoreTestMessage(publishContent, receivingPublishQueueInfo);

                        await uowProcessing.ProcessMessagesAsync(receivingPublishQueueInfo, 10, 10, cancellationToken);

                        cmdWo = loadPrimaryCommand();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Received);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.ApplyStrategyForExpiredWorkOrdersAsync(0, 0, cancellationToken).ConfigureAwait(false);
                        await serviceWo.WorkFlowManagerAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        cmdWo = loadPrimaryCommand();
                        wo = loadWorkOrder();

                        AssertTrue(cmdWo.Status == MdmCommandStatus.Completed);
                        AssertTrue(cmdWo.AdditionalDeviceId.IsNullOrEmpty());

                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);
                    }
                    else
                    {
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.New);
                        AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        AssertTrue(wo.RequestStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        AssertTrue(wo.Status == MdmWorkOrderStatus.InProgress);
                    }

                    if (buildMdmmNotificationFromOrder)
                    {
                        var workOrderNotificationsOutcomes = new List<InternalSentWorkOrderNotificationOutcomeV1>();

                        var workOrderDataReadingContent = wo.ExternalContent.Request.Content.Raw.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(uow.Context);

                        workOrderDataReadingContent.FillSpecializedContentWithDefaultData(wo.RequestedStartDate, wo.StartDate, wo.DueDate);

                        var outcome = serviceWo.GetReadingsData(wo, workOrderDataReadingContent);

                        var workOrderNotificationOutcome = new InternalSentWorkOrderNotificationOutcomeV1
                        {
                            Id = wo.Id,
                            Status = outcome.WorkOrderResult ? MdmWorkOrderStatus.Completed : MdmWorkOrderStatus.Failed,
                            SentRawContent = outcome?.ReadingsData.TrySerializeAsJson(uow.Context),
                        };

                        workOrderNotificationOutcome.LastEditingDate = dtNow;
                        workOrderNotificationOutcome.EndDate = dtNow;
                        workOrderNotificationOutcome.SentDate = dtNow;
                        workOrderNotificationOutcome.OutcomeDate = dtNow;

                        workOrderNotificationOutcome.CommunicationStatus = workOrderNotificationOutcome.HasReadings ?? true ? MdmWorkOrderMacroPhaseStatus.Completed : MdmWorkOrderMacroPhaseStatus.Disabled;
                        workOrderNotificationOutcome.Result = true;

                        if (workOrderNotificationOutcome.Status != MdmWorkOrderStatus.Completed)
                        {
                            workOrderNotificationOutcome.FailureInfo = new WorkOrderFailureInfoV1
                            {
                                Code = MdmWorkOrderErrorCode.NoDataRetrieved
                            };
                        }

                        workOrderNotificationsOutcomes.Add(workOrderNotificationOutcome);

                        repoWorkOrders.UpdateForNotificationsOutcomes(workOrderNotificationsOutcomes);

                        wo = loadWorkOrder();

                        if (hesCommandResult)
                        {
                            AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                            AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                        }
                        else
                        {
                            AssertTrue(wo.Status == MdmWorkOrderStatus.Failed);
                            AssertTrue(wo.ExecutionStatus == MdmWorkOrderMacroPhaseStatus.Failed);
                        }

                        var qb = uow.CreateQueryBuilder();
                        qb.Append("select IDN, KPROC, FST, FSTP3, DATCRS from M_PROC");
                        var notificationInfos = qb.Search<M_PROC_SENT_NOTIFICATION_OUTCOME>();
                        var notificationInfo = notificationInfos.Single();

                        List<ReadingData> readingData = notificationInfo.Datcrs.DeserializeJson<List<ReadingData>>(uow.Context);
                        Assert.Equal(2, readingData.Count);

                        if (hesCommandResult)
                        {
                            if (useBillingPeriodCriteria)
                            {
                                var readingDataN = readingData.Where(item => item.Esito == "N" && item.RequestId == wo.RequestId && item.MeterSerialNumber == woSetup.Device.SerialNumber).Single();
                                Assert.Equal(OriginValue.RROCampoTelegestore, readingDataN.Origin);

                                var readingDataP = readingData.Where(item => item.Esito == "P" && item.RequestId == wo.RequestId && item.MeterSerialNumber == woSetup.Device.SerialNumber).Single();
                                Assert.Equal(OriginValue.RROCampoTelegestore, readingDataP.Origin);
                            }
                            else
                            {
                                Assert.True(readingData.All(item => item.Esito == "P" && item.RequestId == wo.RequestId && item.MeterSerialNumber == woSetup.Device.SerialNumber && item.Origin == OriginValue.RROCampoTelegestore));
                            }                            
                        }
                        else
                        {
                            Assert.Equal(2, readingData.Where(item => item.Esito == "N" && item.RequestId == wo.RequestId && item.MeterSerialNumber == woSetup.Device.SerialNumber).Count());
                        }
                    }
                    else
                    {
                        repoWorkOrders.UpdateForNotificationOutcome(new InternalSentWorkOrderNotificationOutcomeV1
                        {
                            Id = wo.Id,
                            CommunicationStatus = MdmWorkOrderMacroPhaseStatus.Completed,
                            Result = true,
                            Status = MdmWorkOrderStatus.Completed,
                            EndDate = DateTime.Now,
                            LastEditingDate = DateTime.Now,
                            OutcomeDate = DateTime.Now,
                            OutcomeRawContent = "ORC",
                            SentDate = DateTime.Now,
                            SentRawContent = "SRC",
                        });

                        wo = loadWorkOrder();

                        AssertTrue(wo.Status == MdmWorkOrderStatus.Completed);
                        AssertTrue(wo.CommunicationStatus == MdmWorkOrderMacroPhaseStatus.Completed);
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

    }
}
