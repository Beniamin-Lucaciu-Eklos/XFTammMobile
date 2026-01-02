using DiskQueue;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    [Collection(NonParallelCollection)]
    public class RabbitMQReceiverTester : MdmNonParallelTester
    {
        [Fact]
        public void TestGetCompanyIdFromExtendedQueueName()
        {
            string queueName = null;
            var companyInternalId = StandardHesIntegrationConstants.GetCompanyIdPrefix(queueName);
            Assert.Null(companyInternalId);

            queueName = string.Empty;
            companyInternalId = StandardHesIntegrationConstants.GetCompanyIdPrefix(queueName);
            Assert.Null(companyInternalId);

            queueName = StandardHesIntegrationConstants.PublishLoadProfileQueueName;
            companyInternalId = StandardHesIntegrationConstants.GetCompanyIdPrefix(queueName);
            Assert.Null(companyInternalId);

            queueName = $"ABCD{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";
            companyInternalId = StandardHesIntegrationConstants.GetCompanyIdPrefix(queueName);
            Assert.Null(companyInternalId);

            queueName = $"/{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";
            companyInternalId = StandardHesIntegrationConstants.GetCompanyIdPrefix(queueName);
            Assert.Null(companyInternalId);

            queueName = $"ABCD/{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";
            companyInternalId = StandardHesIntegrationConstants.GetCompanyIdPrefix(queueName);
            Assert.Equal("ABCD", companyInternalId);

            queueName = $"AA/R/{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";
            companyInternalId = StandardHesIntegrationConstants.GetCompanyIdPrefix(queueName);
            Assert.Equal("AA/R", companyInternalId);
        }

        [Theory]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public void TestQueueType(MdmHesPluginKind hesPluginKind)
        {
            try
            {
                MdmCommunicationsTraceExternalSystem externalSystem = MdmCommunicationsTraceExternalSystem.Unknown;
                if (MdmHesPluginKind.Zecca == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.ZeccaHes;
                else if (MdmHesPluginKind.IBM == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.IBMHes;
                else
                    Assert.True(false, $"Unexpected Hes Plugin Kind: {hesPluginKind}");

                var context = TestContext;
                TestRabbitMQUnitOfWorkBase uow;
                using (uow = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, 100, hesPluginKind, externalSystem, 0))
                {
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.SupplyPointRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.MeterRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.OperatorRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.OperationalUnitRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.ReadingOrderRequestQueueName));
                    Assert.False(uow.IsListenerQueue(StandardHesIntegrationConstants.UnplannedOrderResponseQueueName));

                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.PublishLoadProfileQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.PublishReadingsQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.PublishCommissioningQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.SupplyPointResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.MeterResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.OperatorResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.OperationalUnitResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.ReadingOrderResponseQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.ReadingOrderPublishQueueName));
                    Assert.True(uow.IsListenerQueue(StandardHesIntegrationConstants.UnplannedOrderRequestQueueName));
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory]
        [InlineData(true, MdmHesPluginKind.Zecca)]
        [InlineData(false, MdmHesPluginKind.Zecca)]
        [InlineData(true, MdmHesPluginKind.IBM)]
        [InlineData(false, MdmHesPluginKind.IBM)]
        public void TestSearchEnabledQueues(bool usePrimaryServer, MdmHesPluginKind hesPluginKind)
        {
            var messageIntervalMsec = 1000;
            var nMessages = 1;
            try
            {
                var context = TestContext;
                using (var uow = new TestRabbitMQCustomQueueUnitOfWork(context, messageIntervalMsec, hesPluginKind, nMessages))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG");

                        var idn = SampleORM.SampleIDN;
                        var company = SampleDto.CreateSampleCompany(idn, uow);

                        uow.Context.User.CompanyIdItems.Add(company.Id);
                        uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                        var serverAddress = "amqp://fake.address.com/rabbitmq";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";

                        var enabledFeatures = $"{StandardHesIntegrationConstants.PublishReadingsQueueName},|{idn}/{StandardHesIntegrationConstants.MeterResponseQueueName},|{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";

                        var primaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC MQ",
                            Kind = hesPluginKind.Wrap(),
                            PrimaryAddress = usePrimaryServer ? serverAddress : "na",
                            SecondaryAddress = usePrimaryServer ? "na" : serverAddress,
                            PrimaryAddressFeatures = usePrimaryServer ? enabledFeatures : "none",
                            SecondaryAddressFeatures = "none",
                            QueueSystemVirtualHost = "testVH",
                            QueueSystemUsername = usePrimaryServer ? queueServiceUserName : "nouser",
                            QueueSystemPassword = usePrimaryServer ? queueServicePassword : "nopwd",
                        };
                        var secondaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC MQ",
                            Kind = hesPluginKind.Wrap(),
                            PrimaryAddress = usePrimaryServer ? serverAddress : "na",
                            SecondaryAddress = usePrimaryServer ? "na" : serverAddress,
                            PrimaryAddressFeatures = usePrimaryServer ? enabledFeatures : "none",
                            SecondaryAddressFeatures = usePrimaryServer ? "none" : enabledFeatures,
                            QueueSystemUsername = usePrimaryServer ? "nouser" : queueServiceUserName,
                            QueueSystemPassword = usePrimaryServer ? "nopwd" : queueServicePassword,
                        };
                        var hesCfg = new HesPluginCompanySettingsV1()
                        {
                            Company = company,
                            IsPrimaryHesPluginEnabled = true,
                            PrimaryHesPlugin = primaryHesPlugin,
                            SecondaryHesPlugin = usePrimaryServer ? null : secondaryHesPlugin,
                            IsSecondaryHesPluginEnabled = !usePrimaryServer,
                        };

                        var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                        var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

                        IHesPluginV1Service pluginService = new HesPluginV1Service(repoPlugin, repoEventTrigger)
                        { UnitOfWork = uow };

                        pluginService.UpdateForApi(hesCfg);

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                        q.QueueName == StandardHesIntegrationConstants.MeterResponseQueueName ||
                        q.QueueName == StandardHesIntegrationConstants.PublishLoadProfileQueueName ||
                        q.QueueName == StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName).ToList();
                        var enabledQueues = uow.SearchEnabledQueuesForAddress(usePrimaryServer, (new SINFOKEY() { IDN = idn }).GetId(context.Encryptor), managedQueues);

                        Assert.Equal(2, enabledQueues.EnabledQueues.Count);
                        var enabledQueue = enabledQueues.EnabledQueues.Where(x => x.QueueName == managedQueues.ElementAt(0).QueueName && x.ServerAddress == serverAddress).First();
                        if (enabledQueue is RabbitMQQueueInfo rabbitQueueInfo0)
                        {
                            Assert.True(rabbitQueueInfo0.QueueServiceUserName == queueServiceUserName && rabbitQueueInfo0.QueueServicePassword == queueServicePassword);
                        }
                        else
                            Assert.True(false, "Wrong queue info type");

                        enabledQueue = enabledQueues.EnabledQueues.Where(x => x.QueueName.Contains(managedQueues.ElementAt(1).QueueName) && x.ServerAddress == serverAddress).First();
                        if (enabledQueue is RabbitMQQueueInfo rabbitQueueInfo1)
                        {
                            Assert.True(rabbitQueueInfo1.QueueServiceUserName == queueServiceUserName && rabbitQueueInfo1.QueueServicePassword == queueServicePassword);
                        }
                        else
                            Assert.True(false, "Wrong queue info type");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory /*(Skip = "Test the test implementation of dequeued repo")*/]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public void TestFakeRepo(MdmHesPluginKind hesPluginKind)
        {
            var messageIntervalMsec = 20;
            var nMessages = 5;
            try
            {
                MdmCommunicationsTraceExternalSystem externalSystem = MdmCommunicationsTraceExternalSystem.Unknown;
                if (MdmHesPluginKind.Zecca == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.ZeccaHes;
                else if (MdmHesPluginKind.IBM == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.IBMHes;
                else
                    Assert.True(false, $"Unexpected Hes Plugin Kind: {hesPluginKind}");

                var context = TestContext;
                using (var uow = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, messageIntervalMsec, hesPluginKind, externalSystem, nMessages))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = "amqp://fake.address.com:";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";

                        var enabledFeatures = $"{sinfo.IDN}/{StandardHesIntegrationConstants.PublishReadingsQueueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.MeterResponseQueueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(hesPluginKind, serverAddress, null, context, sinfo.IDN, true, "CEWE|ACTARIS", primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                        q.QueueName == StandardHesIntegrationConstants.PublishLoadProfileQueueName).ToList();
                        var queueInfo = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        string processedMessage = null;
                        Func<QueueInfo, string, int> testProcessor = (qInfo, content) => { processedMessage = content; return 1; };
                        var msgRepo = uow.DequeuedMsg;
                        var path = msgRepo.GetNormalizedQueuePath(string.Empty, queueInfo);
                        var nProcessedItems = msgRepo.ReadAndProcessMessageItems(queueInfo, testProcessor);
                        Assert.Null(nProcessedItems);

                        msgRepo.StoreMessage(path, "msg1");
                        nProcessedItems = msgRepo.ReadAndProcessMessageItems(queueInfo, testProcessor);
                        Assert.Equal(1, nProcessedItems);
                        Assert.Equal("msg1", processedMessage);
                        processedMessage = null;
                        nProcessedItems = msgRepo.ReadAndProcessMessageItems(queueInfo, testProcessor);
                        Assert.Null(nProcessedItems);

                        msgRepo.StoreMessage(path, "msg1");
                        msgRepo.StoreMessage(path, "msg2");
                        nProcessedItems = msgRepo.ReadAndProcessMessageItems(queueInfo, testProcessor);
                        Assert.Equal(1, nProcessedItems);
                        Assert.True(processedMessage == "msg1" || processedMessage == "msg2");
                        processedMessage = null;
                        nProcessedItems = msgRepo.ReadAndProcessMessageItems(queueInfo, testProcessor);
                        Assert.Equal(1, nProcessedItems);
                        Assert.True(processedMessage == "msg1" || processedMessage == "msg2");
                        processedMessage = null;

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestReceiveFromTestQueueInMemory(MdmHesPluginKind hesPluginKind)
        {
            var messageIntervalMsec = 20;
            var nMessages = 5;
            try
            {
                MdmCommunicationsTraceExternalSystem externalSystem = MdmCommunicationsTraceExternalSystem.Unknown;
                if (MdmHesPluginKind.Zecca == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.ZeccaHes;
                else if (MdmHesPluginKind.IBM == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.IBMHes;
                else
                    Assert.True(false, $"Unexpected Hes Plugin Kind: {hesPluginKind}");

                var context = TestContext;
                using (var uow = new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, messageIntervalMsec, hesPluginKind, externalSystem, nMessages))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_MDMCOMTRACE");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = "amqp://fake.address.com:";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";

                        var healthFactoryStub = MdmHealthFactoryStub.Instance;
                        healthFactoryStub.TaskDelayThresholdDeltaSec = 10;

                        var technology = MdmCommunicationsTraceTechnology.Queue;
                        var direction = MdmCommunicationsTraceDirection.Incoming;
                        var communicationStatus = MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred;
                        var contentType = MdmCommunicationsTraceContentType.LoadProfile;
                        var communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish;
                        SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType, communicationType);
                        uow.Traces.ForceReloadFromDatabase(uow);

                        var repoTrace = new CommunicationsTraceLoggedV1DbRepository() { UnitOfWork = uow };
                        var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repoTrace) { UnitOfWork = uow };
                        var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                        Assert.True(internalCTLoggingItems.Count == 0);

                        var enabledFeatures = $"{sinfo.IDN}/{StandardHesIntegrationConstants.PublishReadingsQueueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.MeterResponseQueueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(hesPluginKind, serverAddress, null, context, sinfo.IDN, true, "CEWE|ACTARIS", primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                        q.QueueName == StandardHesIntegrationConstants.PublishLoadProfileQueueName).ToList();
                        var queueInfo = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;
                        var maxItemsPerIter = nMessages * 2;
                        var maxIter = 1; // NOTE: iter=1 otherwise at each iteration the subscribe to the test repo starts the sending of a new message set of nMessages
                        var thresholdForDequeue = 100u;
                        var millisecondsToDisconnect = 200u;
                        await uow.ProcessQueueAsync(sinfo.IDN, queueInfo, maxItemsPerIter, maxIter, thresholdForDequeue, millisecondsToDisconnect, cancellationToken);

                        if (hesPluginKind == MdmHesPluginKind.Zecca)
                            Assert.True(uow.Health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.ZeccaConnectorServiceName));
                        else if (hesPluginKind == MdmHesPluginKind.IBM)
                            Assert.True(uow.Health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.IBMConnectorServiceName));

                        // Save trace on DB
                        await serviceCTLogging.ProcessBufferedItemsAsync(1000, 1, CancellationToken.None).ConfigureAwait(false);

                        internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                        Assert.True(internalCTLoggingItems.Count == nMessages);

                        CheckSavedMessages(queueInfo, nMessages, uow.DequeuedMsg, uow);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory/*(Skip = "Using filesystem could prevent concurrent tests: using a unique queue name")*/]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public async Task TestReceiveFromTestQueueInFileSystem(MdmHesPluginKind hesPluginKind)
        {
            var messageIntervalMsec = 20;
            var nMessages = 5;
            try
            {
                MdmCommunicationsTraceExternalSystem externalSystem = MdmCommunicationsTraceExternalSystem.Unknown;
                if (MdmHesPluginKind.Zecca == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.ZeccaHes;
                else if (MdmHesPluginKind.IBM == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.IBMHes;
                else
                    Assert.True(false, $"Unexpected Hes Plugin Kind: {hesPluginKind}");

                Assert.NotEqual(MdmCommunicationsTraceExternalSystem.Unknown, externalSystem);

                var context = TestContext;
                using (var uow = new TestRabbitMQCustomQueueUnitOfWork(context, messageIntervalMsec, hesPluginKind, nMessages))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = $"amqp://fake.{nameof(TestReceiveFromTestQueueInFileSystem)}.com:";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";

                        var enabledFeatures = $"{sinfo.IDN}/{StandardHesIntegrationConstants.PublishReadingsQueueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.MeterResponseQueueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.PublishLoadProfileQueueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(hesPluginKind, serverAddress, null, context, sinfo.IDN, true, "CEWE|ACTARIS", primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                        q.QueueName == StandardHesIntegrationConstants.PublishLoadProfileQueueName).ToList();
                        var queueInfo = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        DeleteOldMessages(uow, queueInfo);

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;
                        var maxItemsPerIter = nMessages * 2;
                        var maxIter = 1; // NOTE: iter=1 otherwise at each iteration the subscribe to the test repo starts the sending of a new message set of nMessages
                        var thresholdForDequeue = 100u;
                        var millisecondsToDisconnect = 200u;
                        await uow.ProcessQueueAsync(sinfo.IDN, queueInfo, maxItemsPerIter, maxIter, thresholdForDequeue, millisecondsToDisconnect, cancellationToken);

                        CheckSavedMessagesInDiskQueue(queueInfo, nMessages, uow);

                        DeleteOldMessages(uow, queueInfo);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Fact(Skip = "Use RabbitMQ service")]
        public async Task TestReceiveFromRabbitMQ()
        {
            // Test manuali eseguiti:
            // x INVIO N MESSAGGI PERSISTENTI PRIMA DELL'AVVIO DEL METODO
            //   -> ALL'AVVIO, N MSG SALVATI SU FILE
            // x INVIO N < MAXITER MESSAGGI DA INTERFACCIA WEB ENTRO IL TEMPO IMPOSTATO E ATTESA TEMPO DI DISCONNESSIONE
            //   -> N MSG SALVATI SU FILE, DOPO I SECONDI IMPOSTATI DI NON ARRIVO IL METODO TERMINA
            // x INVIO N >= MAXITER MESSAGGI DA INTERFACCIA WEB ENTRO IL TEMPO IMPOSTATO
            //   -> AL SALVATAGGIO DEL MSG NUMERO MAXITER IL METODO TERMINA

            try
            {
                var context = TestContext;
                using (var uow = new TestRabbitMQRealServiceUnitOfWork(context))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = "amqp://10.0.0.12:5672";
                        string virtualHost = null;
                        string queueServiceUserName = "usi5";
                        string queueServicePassword = "usirab";
                        var queueName = "measures/readings/publishes";

                        var queueInfo = new RabbitMQQueueInfo(sinfo.IDN, queueName, serverAddress, virtualHost, queueServiceUserName, queueServicePassword);

                        DeleteOldMessages(uow, queueInfo);

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;
                        var maxItemsPerIter = 10;
                        var maxIter = 1;
                        var thresholdForDequeue = 100u;
                        var millisecondsToDisconnect = 30000u;
                        await uow.ProcessQueueAsync(sinfo.IDN, queueInfo, maxItemsPerIter, maxIter, thresholdForDequeue, millisecondsToDisconnect, cancellationToken);

                        // NOTE: MANUAL TEST VERIFICATIONS

                        DeleteOldMessages(uow, queueInfo);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Fact(Skip = "Use RabbitMQ service")]
        public async Task TestReceiveFromRabbitMQWithTestPublish()
        {
            // Test manuali eseguiti:
            // x INVIO DI MSG CON CARTELLA SU FILESYSTEM GIA' PIENA (OLTRE SOGLIA CONFIGURATA)
            //   -> IL METODO ESCE SUBITO
            // x INVIO DI 200 MESSAGGI, 1 OGNI 50ms, PRIMA CON 1 ITERAZIONE E POI CON 2 ITERAZIONI CON MAXITER 110
            //   -> SALVATAGGIO DI TUTTI I FILES
            // x INVIO DI 500 MESSAGGI

            try
            {
                var context = TestContext;
                using (var uow = new TestRabbitMQRealServiceUnitOfWork(context))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = "amqp://10.0.0.12:5672";
                        string virtualHost = null;
                        string queueServiceUserName = "usi5";
                        string queueServicePassword = "usirab";
                        var queueName = "measures/readings/publishes";

                        var queueInfo = new RabbitMQQueueInfo(sinfo.IDN, queueName, serverAddress, virtualHost, queueServiceUserName, queueServicePassword);

                        DeleteOldMessages(uow, queueInfo);

                        var nMessages = 500;
                        var sendDelayMs = 50;
                        var taskPublish = Task.Run(async () =>
                        {
                            await RabbitMQTestHelper.PublishMessages(queueInfo, nMessages, sendDelayMs);
                        });

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;
                        var maxItemsPerIter = 260;
                        var maxIter = 3;
                        var thresholdForDequeue = 500u;
                        var millisecondsToDisconnect = 5000u;
                        await uow.ProcessQueueAsync(sinfo.IDN, queueInfo, maxItemsPerIter, maxIter, thresholdForDequeue, millisecondsToDisconnect, cancellationToken);

                        taskPublish.Wait();

                        // NOTE: MANUAL TEST VERIFICATIONS

                        CheckSavedMessagesInDiskQueue(queueInfo, nMessages, uow);

                        DeleteOldMessages(uow, queueInfo);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void CheckSavedMessagesInDiskQueue(QueueInfo queueInfo, int nMessages, TestRabbitMQUnitOfWorkBase uow)
        {
            var queuePath = uow.GetNormalizedQueuePath(uow.Context.Settings.StorageInfo.PersistentPath.FullPath, queueInfo);
            Assert.True(Directory.Exists(queuePath));

            var msgContents = new List<string>();
            var queue = PersistentQueuesV1Repository.Instance.GetQueue(queuePath);
            while (true)
            {
                using (var session = queue.OpenSession())
                {
                    var data = session.Dequeue();
                    if (data == null)
                        break;

                    msgContents.Add(Encoding.UTF8.GetString(data));

                    session.Flush();
                }
            }

            List<string> expectedContents = new();
            for (int idx = 1; idx <= nMessages; idx++)
                expectedContents.Add($"{TestQueueRepository.MessagePrefix}{idx}");

            foreach (var content in msgContents)
            {
                Assert.Contains(content, expectedContents);
            }
        }

        private void CheckSavedMessages(QueueInfo queueInfo, int nMessages, IDequeuedMessagesV1Repository dequeuedRepo, TestRabbitMQUnitOfWorkBase uow)
        {
            var queuePath = uow.GetNormalizedQueuePath(uow.Context.Settings.StorageInfo.PersistentPath.FullPath, queueInfo);
            Assert.Equal(nMessages, dequeuedRepo.CountMessages(queuePath));

            List<string> expectedContents = new();
            for (int idx = 1; idx <= nMessages; idx++)
                expectedContents.Add($"{TestQueueRepository.MessagePrefix}{idx}");

            for (int idx = 0; idx < nMessages; idx++)
            {
                string procMsg = null;
                var msgs = dequeuedRepo.ReadAndProcessMessageItems(queueInfo, (qi, content) => { procMsg = content; return 1; });
                Assert.Contains(procMsg, expectedContents);
            }
        }

        private void DeleteOldMessages(TestRabbitMQUnitOfWorkBase uow, QueueInfo queueInfo)
        {
            var queuePath = uow.GetNormalizedQueuePath(uow.Context.Settings.StorageInfo.PersistentPath.FullPath, queueInfo);
            try
            {
                using (var queue = new PersistentQueue(queuePath))
                {
                    queue.HardDelete(true); // wipe any existing data and start again
                }
            }
            catch (Exception ex)
            {
                _ = ex;

                try
                {
                    var queue = PersistentQueuesV1Repository.Instance.GetQueue(queuePath);
                    queue.HardDelete(true);
                }
                catch (Exception ex2)
                {
                    _ = ex2;
                }
            }
        }
    }
}