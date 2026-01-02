using HesTerranova;
using jmsClient;
using Moq;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.EIP.Plugin.MDM.VirtualServices.DC.Atlantica;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.TraceLogged
{
    [Collection(NonParallelCollection)]
    public class FunctionalTest : MdmNonParallelTester
    {
        // [After the test]
        // - execute run select * from M_MDMCOMTRACE and check the number of records, the number must be at least 1
        // - run the Build.AddDatabase.cmd file
        [Fact(Skip = "Just for debug")]
        //[Fact]
        public void FunctionalTestWith3Threads()
        {
            InitializeTest();

            var threadQueueWithAtlanticaServiceReceiver = new Thread(new ThreadStart(AtlanticaServiceReceiver));
            var threadWebServiceWithWebServiceHesTerranovaChangeFirmwareMocked = new Thread(new ThreadStart(WebServiceHesTerranovaChangeFirmwareMocked));
            var threadMdmCoreOperationsVirtualServiceProcessBufferedCommunicationsTrace = new Thread(MdmCoreOperationsVirtualServiceMockedProcessBufferedCommunicationsTrace);

            threadQueueWithAtlanticaServiceReceiver.Start();
            threadWebServiceWithWebServiceHesTerranovaChangeFirmwareMocked.Start();

            var dateNow = DateTime.Now;
            Thread.Sleep(10000);

            threadMdmCoreOperationsVirtualServiceProcessBufferedCommunicationsTrace.Start();

            Thread.Sleep(10000);

            CheckTest(dateNow);
        }

        private void InitializeTest()
        {
            var uow = new DeviceFirmwareV1UnitOfWork(TestContext);
            CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

            //TODO [TRACES]
            SampleDto.CreateSampleTracesAllEnabledSettings(uow);
            uow.Traces.ForceReloadFromDatabase(uow);
        }

        private void AtlanticaServiceReceiver()
        {
            var uow = new AtlanticaQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());

            // parameter
            var url = "t3://jms_svil.asmterni.it:7003";
            var connectionFactory = "ConnectionFactory";
            var queueName = "measures/readings/publishes";
            var xmlMessage = "<xml>DUMMY XML CONTENT Test#1</xml>";

            // Tool: jmsClient
            jmsManager.CreateConnection(url, connectionFactory);
            jmsManager.CreateQueues(queueName, null, null);
            jmsManager.SendRequest(xmlMessage);

            // M_PLG for IDN 0010
            SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Atlantica, "0010", url, null, true, null, connectionFactory, queueName, uow);

            var provider = new Model.Common.ECDataProvider();
            var logger = TUFramework.Logging.LoggerManager.GetInstance();

            var svcAtlanticaReceiver = new AtlanticaQueueDC1Service(provider, logger);
            svcAtlanticaReceiver.Inject(new Lazy<AtlanticaQueuesV1UnitOfWork>(() => uow));
            svcAtlanticaReceiver.Start();
        }

        private void WebServiceHesTerranovaChangeFirmwareMocked()
        {
            var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);
            // M_PLG
            var plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

            var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceChangeFirmwareMock();
            var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
            mockClientHesTerranova.Object.InvokeChangeFirmwareAndLogTrace(new ChangeFirmwareRequest(), SampleORM.SampleIDN);
        }

        private void MdmCoreOperationsVirtualServiceMockedProcessBufferedCommunicationsTrace()
        {
            var uowCommunicationsTraceLogged = DependencyResolverV1.GetCommunicationsTraceLoggedV1UnitOfWork(TestContext);
            var uowEventTrigger = DependencyResolverV1.GetEventTriggerV1UnitOfWork(uowCommunicationsTraceLogged);
            var uowWorkOrder = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowEventTrigger);

            var configuration = (MdmCoreOperationsVirtualServiceConfiguration)((IVirtualServiceConfiguration)"{}".TryDeserializeJson<MdmCoreOperationsVirtualServiceConfiguration>(uowCommunicationsTraceLogged.Context)).GetDefault();
            configuration.UnmarkForCleanup.Enabled = false;
            configuration.CommunicationsTraceLoggedCleanUp.Enabled = false;
            CancellationToken cancellationToken = CancellationToken.None;

            var mock = MockUtils.CreateVirtualServiceMock<MdmCoreOperationsVirtualService
                    , MdmCoreOperationsVirtualServiceConfiguration>(uowCommunicationsTraceLogged, configuration, cancellationToken);
            mock.Setup(x => x.BuildWorkOrderV1ServiceV1UnitOfWork()).Returns(uowWorkOrder);
            mock.Setup(x => x.BuildEventTriggerV1UnitOfWork()).Returns(uowEventTrigger);
            mock.Setup(x => x.BuildCommunicationsTraceLoggedV1UnitOfWork()).Returns(uowCommunicationsTraceLogged);
            mock.Setup(x => x.StartTaskForUnmarkForCleanupData(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
            mock.Setup(x => x.StartTaskForCommunicationsTraceLoggedCleanUp(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });

            var virtualService = mock.Object;
            virtualService.Start();
        }

        private void CheckTest(DateTime dateNow)
        {
            // Load and check
            var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);
            var repo = new CommunicationsTraceLoggedV1DbRepository();
            var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
            var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

            Assert.True(internalCTLoggingItems.Exists(x =>
                x.Technology == MdmCommunicationsTraceTechnology.Queue
                && x.ExternalSystem == MdmCommunicationsTraceExternalSystem.AtlanticaHes
                && x.Address == "measures/readings/publishes"
                && x.CreationTimestamp >= dateNow));

            Assert.True(internalCTLoggingItems.Exists(x =>
                x.Technology == MdmCommunicationsTraceTechnology.WebService
                && x.ExternalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes
                && x.Address == "ChangeFirmware"
                && x.CreationTimestamp >= dateNow));
        }

        // [Before the test]
        // - add code Thread.Sleep(800); into SaveTracesBuffered method (CommunicationsTraceLoggedV1Service.cs) after iterationCount++;
        // [After the test]
        // - execute run select * from M_MDMCOMTRACE and check the number of records, the number must be at least 1
        // - run the Build.AddDatabase.cmd file
        [Fact(Skip = "Just for debug")]
        //[Fact]
        public async Task FunctionalTestWithCancellationTokenSourceAsync()
        {
            InitializeTest();

            // parameter
            var url = "t3://jms_svil.asmterni.it:7003";
            var queueName = "measures/readings/publishes";
            var xmlMessage = "<xml>DUMMY XML CONTENT Test#1</xml>";

            var uow = new AtlanticaQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());

            var svcAtlantica = BuildAtlanticaV1Service(uow);

            var message = new QueueTextMessageV1()
            {
                QueueName = queueName,
                Value = xmlMessage,
                Timestamp = DateTime.Now,
                Address = $"{url}{TrnSeparators.ValuesSeparator}{queueName}",
            };

            svcAtlantica.OnPublishEventMessage(message);
            svcAtlantica.OnPublishEventMessage(message);
            svcAtlantica.OnPublishEventMessage(message);
            svcAtlantica.OnPublishEventMessage(message);
            svcAtlantica.OnPublishEventMessage(message);

            var repo = new CommunicationsTraceLoggedV1DbRepository();
            var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
            var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
            Assert.True(internalCTLoggingItems.Count == 0);

            // Signal cancellation after 2 seconds
            var cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(2));

            // Save on DB         
            await serviceCTLogging.ProcessBufferedItemsAsync(1000, 1, cts.Token).ConfigureAwait(false);
        }
    }
}
