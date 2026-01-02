using Moq;
using Moq.Protected;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualServices;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.EIP.Plugin.MDM.VirtualServices.Queues;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class QueueVirtualServiceTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData(false, true, false, MdmHesPluginKind.Zecca)]
        [InlineData(false, false, true, MdmHesPluginKind.Zecca)]
        [InlineData(false, true, false, MdmHesPluginKind.IBM)]
        [InlineData(false, false, true, MdmHesPluginKind.IBM)]
        //[InlineData(true, true, false, MdmHesPluginKind.Zecca)] // use Real Rabbit 
        //[InlineData(true, false, true, MdmHesPluginKind.Zecca)] // use Real Rabbit 
        public async Task TestQueueReceiveVirtualServiceAsync(bool enableQueue, bool processQueue, bool processMessage, MdmHesPluginKind hesPluginKind)
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                if (hesPluginKind != MdmHesPluginKind.Zecca && hesPluginKind != MdmHesPluginKind.IBM)
                    Assert.True(false, "Unexpected plugin kind");

                var serverAddress = "amqp://10.0.0.12:5672";
                string queueServiceUserName = "usi5";
                string queueServicePassword = "usirab";
                var queueName = "measures/readings/publishes";
                var idn = "Q.E!";
                var descr = "IDN for VS Tests on queues";
                var serviceName = 
                    MdmHesPluginKind.Zecca == hesPluginKind ? 
                    nameof(ZeccaQueueDCServer1Consumer1Service) : nameof(IBMQueueDCServer1Consumer1Service);
                var managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q => q.QueueName == (enableQueue ? StandardHesIntegrationConstants.PublishReadingsQueueName : StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName)).ToList();
                var primaryServer = true;

                var context = TestContext;
                using (var uowQueue = DependencyResolverV1.GetQueueV1UnitOfWork(context))
                {
                    if (hesPluginKind == MdmHesPluginKind.Zecca)
                    {
                        uowQueue.SetDefaultOperatorDescription(ZeccaQueueDCServiceBase.ZeccaOperatorDescription);
                        uowQueue.SetHesPluginKind(MdmHesPluginKind.Zecca);
                        uowQueue.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);
                    }
                    else
                    {
                        uowQueue.SetDefaultOperatorDescription(IBMQueueDCServiceBase.IBMOperatorDescription);
                        uowQueue.SetHesPluginKind(MdmHesPluginKind.IBM);
                        uowQueue.SetExternalSystem(MdmCommunicationsTraceExternalSystem.IBMHes);
                    }

                    await uowQueue.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uowQueue, "M_PLG", "SINFO");
                        var qb = uowQueue.CreateQueryBuilder();

                        qb.Append(@"INSERT INTO SINFO (IDN, DNE1) 
                                    SELECT @IDN IDN, @DESCR DNE1
                                    FROM DUAL");
                        qb.AddParam("IDN", idn);
                        qb.AddParam("DESCR", descr);
                        qb.Execute();

                        M_PLG mplg = new M_PLG();
                        mplg.IDN = idn;
                        mplg.KPL = qb.NewId(x => x.Idn(mplg.IDN).Sequence("M_PLG").Size(3));
                        var customPars = new InternalHesPluginV1CustomParameters()
                        {
                            QueueSystemUsername = queueServiceUserName,
                            QueueSystemPassword = queueServicePassword
                        };
                        mplg.CUSPARS = customPars.SerializeAsJson(uowQueue.Context);
                        mplg.DPL = "test plugin";
                        mplg.TYP = hesPluginKind;
                        mplg.URL = serverAddress;
                        mplg.EFEAT = $"{queueName},";
                        mplg.EPRT = "CEWE|ACTARIS";
                        M_PLGDB.Create(mplg, uowQueue);

                        if (processQueue)
                            RunQueueTasks(serviceName, managedQueues, primaryServer, uowQueue, true, false, cancellationToken);

                        if (processMessage)
                            RunQueueTasks(serviceName, managedQueues, primaryServer, uowQueue, false, true, cancellationToken);

                        // NOTE: here the transaction is already rolledback by the UOW closed by the tested virtual service

                        inTransaction.Cancel = true;
                        
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException.Message);
            }
        }

        private void RunQueueTasks(string serviceName, List<StandardHesIntegrationQueueInfo> managedQueues, bool primaryServer, IQueueV1UnitOfWork uowQueue, bool queueProcessing, bool messageProcessing, CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultQueueVirtualServiceConfiguration();
            configuration.QueueProcessing.Enabled = queueProcessing;
            configuration.MessageProcessing.Enabled = messageProcessing;

            var mock = CreateVirtualServiceMock(serviceName, managedQueues, primaryServer, uowQueue, configuration, cancellationToken);
            var virtualService = mock.Object;
            virtualService.Start();

            Task.WaitAll(virtualService.ShowVirtualServices);
        }

        private Mock<QueueVirtualService> CreateVirtualServiceMock(string serviceName, List<StandardHesIntegrationQueueInfo> managedQueues, bool primaryServer, IMdmUnitOfWork uow, QueueVirtualServiceConfiguration configuration, CancellationToken? cancellationToken)
        {
            var mock = CreateVirtualServiceMock<QueueVirtualService>(serviceName, uow, cancellationToken);
            mock.Protected().Setup<IVirtualServiceConfiguration>("GetVirtualServiceConfiguration").Returns(configuration);
            mock.Protected().Setup<IMdmUnitOfWork>("BuildQueueV1UnitOfWork").Returns(uow);
            mock.Protected().Setup<List<StandardHesIntegrationQueueInfo>>("GetManagedQueues").Returns(managedQueues);
            mock.SetupGet(x => x.ConnectToPrimaryServer).Returns(primaryServer);

            return mock;
        }

        private Mock<T> CreateVirtualServiceMock<T>(string serviceName, IMdmUnitOfWork uow, CancellationToken? cancellationToken) where T : QueueVirtualService
        {
            if (!cancellationToken.HasValue)
            {
                cancellationToken = CancellationToken.None;
            }
            var mock = new Mock<T>(serviceName, new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager()) { CallBase = true };

            mock.Setup(x => x.Close()).Callback(() =>
            {
            }).Verifiable(); ;

            mock.Protected().Setup<IVirtualServiceLongRunningTask>("BuildVirtualServiceLongRunningTask", ItExpr.IsAny<int>()).Returns((int delay) => new VirtualServiceLongRunningTaskMock(delay, cancellationToken.Value));
            mock.Protected().Setup<IMdmContext>("BuildContext").Returns(() => { throw new Exception("There are UnitOfWork not Mocked"); });
            mock.Protected().Setup<IMdmUnitOfWork>("BuildUnitOfWork").Returns(uow);
            return mock;
        }
    }
}
