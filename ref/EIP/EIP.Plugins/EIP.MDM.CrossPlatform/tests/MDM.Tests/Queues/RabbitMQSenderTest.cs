using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    [Collection(NonParallelCollection)]
    public class RabbitMQSenderTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.Zecca, false)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.Zecca, true)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.MeterRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.OperatorRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.OperationalUnitRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.ReadingOrderRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.UnplannedOrderResponseQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.IBM, false)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.IBM, true)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.MeterRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.OperatorRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.OperationalUnitRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.ReadingOrderRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.UnplannedOrderResponseQueueName, MdmHesPluginKind.IBM)]
        public async Task TestSendToFakeQueue(string queueName, MdmHesPluginKind hesPluginKind, bool sendFail = false)
        {
            try
            {
                var context = TestContext;

                var messageIntervalMsec = 999999;
                var nMessagesToPublish = 0;
                TestQueueRepository queueRepo = null;
                Func<int, int, IMdmUnitOfWork, IQueueV1Repository> getQueueRepository = (msgInterval, nMsgs, uow) =>
                {
                    queueRepo = new TestQueueRepository(msgInterval, nMsgs, sendFail) { UnitOfWork = uow };
                    return queueRepo;
                };

                using (var uow = new TestRabbitMQCustomQueueUnitOfWork(context, messageIntervalMsec, hesPluginKind, nMessagesToPublish, getQueueRepository))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_PROCD", "M_PROC", "M_PROCACT", "M_PROCACTH");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = "amqp://fake.address.com:";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";

                        var healthFactoryStub = MdmHealthFactoryStub.Instance;
                        healthFactoryStub.TaskDelayThresholdDeltaSec = 10;

                        var enabledFeatures = $"{sinfo.IDN}/{queueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.MeterResponseQueueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(hesPluginKind, serverAddress, null, context, sinfo.IDN, true, "CEWE|ACTARIS", primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                        q.QueueName == queueName).ToList();
                        var queueInfo = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        var mproc = SampleORM.BuildSampleM_PROC();
                        mproc.IDN = SampleORM.SampleIDN;
                        mproc.KPROC = "999999";
                        SampleORM.CreateSampleM_PROC(mproc, uow); 
                        
                        var qb = uow.CreateQueryBuilder();

                        long firstProcactId = -1;
                        for (var procdIdx = 0; procdIdx < 10; procdIdx++)
                        {
                            var mprocd = SampleORM.BuildSampleM_PROCD();
                            mprocd.IDN = mproc.IDN;
                            mprocd.KPROC = mproc.KPROC;
                            mprocd.DKEY = $"{procdIdx}";
                            SampleORM.CreateSampleM_PROCD(mprocd, uow);

                            var mprocact = new M_PROCACT()
                            {
                                TYPA = MdmWorkOrderAction.HesUnplannedOrderResponse,
                                UCD = DateTime.Now
                            };
                            qb.Append("insert into M_PROCACT (TYPA, UCD) values (@TYPA, @UCD)");
                            qb.AddParams(mprocact);
                            qb.Execute();

                            if (firstProcactId < 0)
                            {
                                qb.AppendSelectQuery<M_PROCACT>();
                                firstProcactId = qb.Search<M_PROCACT>().First().ID;
                            }
                        }

                        uow.SetFirstProcactId(firstProcactId);

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;

                        await uow.ProcessQueueAsync(mproc.IDN, queueInfo, 100, 100, 0, 0, cancellationToken);

                        if (hesPluginKind == MdmHesPluginKind.Zecca)
                            Assert.True(uow.Health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.ZeccaConnectorServiceName));
                        else if (hesPluginKind == MdmHesPluginKind.IBM)
                            Assert.True(uow.Health.HealthInfo.IsHealthOk(MdmHealthServiceKeys.IBMConnectorServiceName));

                        if (sendFail)
                        {
                            Assert.Empty(queueRepo.SentMessages);
                            qb.AppendSelectQuery<M_PROCD>();
                        }
                        else
                        {
                            Assert.Equal(uow.GetTotNonFailedMessages(), queueRepo.SentMessages.Count);
                            var nonFailedMsgs = uow.GetNonFailedMessages();
                            foreach (var msg in nonFailedMsgs)
                            {
                                Assert.Single(queueRepo.SentMessages.Where(x => x == msg));
                            }

                            qb.AppendSelectQuery<M_PROCD>();
                            var mprocds = qb.Search<M_PROCD>();
                            Assert.Single(mprocds.Where(x => x.FST == MdmCommandStatus.Failed && !x.FSTD.IsNullOrWhiteSpace()));
                            Assert.Equal(nonFailedMsgs.Count(), mprocds.Where(x => x.FST == MdmCommandStatus.Pending && x.FSTD.IsNullOrWhiteSpace()).Count());

                            qb.Append($@"select count(*) from M_PROCACTH");
                            Assert.True(qb.QuerySingle<int>() == 1, "Record not inserted in M_PROCACTH");
                        }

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
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.Zecca, false)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.Zecca, true)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.MeterRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.OperatorRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.OperationalUnitRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.ReadingOrderRequestQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.UnplannedOrderResponseQueueName, MdmHesPluginKind.Zecca)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.IBM, false)]
        [InlineData(StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName, MdmHesPluginKind.IBM, true)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.MeterRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.OperatorRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.OperationalUnitRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.ReadingOrderRequestQueueName, MdmHesPluginKind.IBM)]
        [InlineData(StandardHesIntegrationConstants.UnplannedOrderResponseQueueName, MdmHesPluginKind.IBM)]
        public async Task TestMarkAndBuildCommandsOnRabbitMQ(string queueName, MdmHesPluginKind hesPluginKind, bool sendFail = false)
        {
            try
            {
                var context = TestContext;

                var messageIntervalMsec = 999999;
                var nMessagesToPublish = 0;
                TestQueueRepository queueRepo = null;
                Func<int, int, IMdmUnitOfWork, IQueueV1Repository> getQueueRepository = (msgInterval, nMsgs, uow) =>
                {
                    queueRepo = new TestQueueRepository(msgInterval, nMsgs, sendFail) { UnitOfWork = uow };
                    return queueRepo;
                };

                using (var uow = new TestRabbitMQCustomQueueUnitOfWork(context, messageIntervalMsec, hesPluginKind, nMessagesToPublish, getQueueRepository, fakeTelemanagement: false))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_PROCD", "M_PROC", "M_PROCACT", "M_PROCACTH");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = "amqp://fake.address.com:";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";

                        var enabledFeatures = $"{sinfo.IDN}/{queueName},|{sinfo.IDN}/{StandardHesIntegrationConstants.MeterResponseQueueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(hesPluginKind, serverAddress, null, context, sinfo.IDN, true, "CEWE|ACTARIS", primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                        q.QueueName == queueName).ToList();
                        var queueInfo = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        var mproc = SampleORM.BuildSampleM_PROC();
                        mproc.IDN = SampleORM.SampleIDN;
                        mproc.KPROC = "999999";
                        SampleORM.CreateSampleM_PROC(mproc, uow);

                        var qb = uow.CreateQueryBuilder();

                        long firstProcactId = -1;
                        for (var procdIdx = 0; procdIdx < 10; procdIdx++)
                        {
                            var mprocd = SampleORM.BuildSampleM_PROCD();
                            mprocd.IDN = mproc.IDN;
                            mprocd.KPROC = mproc.KPROC;
                            mprocd.DKEY = $"{procdIdx}";
                            SampleORM.CreateSampleM_PROCD(mprocd, uow);

                            var mprocact = new M_PROCACT()
                            {
                                TYPA = MdmWorkOrderAction.HesUnplannedOrderResponse,
                                UCD = DateTime.Now
                            };
                            qb.Append("insert into M_PROCACT (TYPA, UCD) values (@TYPA, @UCD)");
                            qb.AddParams(mprocact);
                            qb.Execute();

                            if (firstProcactId < 0)
                            {
                                qb.AppendSelectQuery<M_PROCACT>();
                                firstProcactId = qb.Search<M_PROCACT>().First().ID;
                            }
                        }

                        //uow.SetFirstProcactId(firstProcactId);

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;

                        await uow.ProcessQueueAsync(mproc.IDN, queueInfo, 100, 100, 0, 0, cancellationToken);

                        // just check that there are no exceptions on MarkAndBuildCommands 

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Fact(Skip = "Real RabbitMQ used")]
        public async Task TestSendToRealQueue()
        {
            try
            {
                var context = TestContext;

                var serverAddress = "amqp://10.0.0.12:5672";
                string queueServiceUserName = "usi5";
                string queueServicePassword = "usirab";
                var queueName = StandardHesIntegrationConstants.MeterRequestQueueName;

                var nNonGroupedMessages = 50;
                var messageIntervalMsec = 999999;
                var nMessagesToPublish = 0;

                Func<int, int, IMdmUnitOfWork, IQueueV1Repository> getQueueRepository = (msgInterval, nMsgs, uow) =>
                {
                    var queueRepo = new RabbitMQQueueRepository() { UnitOfWork = uow };
                    return queueRepo;
                };

                using (var uow = new TestRabbitMQCustomQueueUnitOfWork(context, messageIntervalMsec, MdmHesPluginKind.Zecca, nMessagesToPublish, getQueueRepository, nNonGroupedMessagesToBuild: nNonGroupedMessages))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_PROCD", "M_PROC", "M_PROCACT", "M_PROCACTH");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var enabledFeatures = $"{sinfo.IDN}/{queueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Zecca, serverAddress, null, context, sinfo.IDN, true, "CEWE|ACTARIS", primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q =>
                        q.QueueName == queueName).ToList();
                        var queueInfo = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        if (queueInfo is not RabbitMQQueueInfo)
                            Assert.True(false, "Unexpected queue info type");

                        var rabbitQueueInfo = (RabbitMQQueueInfo)queueInfo;

                        var mproc = SampleORM.BuildSampleM_PROC();
                        mproc.IDN = SampleORM.SampleIDN;
                        mproc.KPROC = "999999";
                        SampleORM.CreateSampleM_PROC(mproc, uow);

                        var qb = uow.CreateQueryBuilder();

                        long firstProcactId = -1;
                        for (var procdIdx = 0; procdIdx < 10; procdIdx++)
                        {
                            var mprocd = SampleORM.BuildSampleM_PROCD();
                            mprocd.IDN = mproc.IDN;
                            mprocd.KPROC = mproc.KPROC;
                            mprocd.DKEY = $"{procdIdx}";
                            SampleORM.CreateSampleM_PROCD(mprocd, uow);

                            var mprocact = new M_PROCACT()
                            {
                                TYPA = MdmWorkOrderAction.HesUnplannedOrderResponse,
                                UCD = DateTime.Now
                            };
                            qb.Append("insert into M_PROCACT (TYPA, UCD) values (@TYPA, @UCD)");
                            qb.AddParams(mprocact);
                            qb.Execute();

                            if (firstProcactId < 0)
                            {
                                qb.AppendSelectQuery<M_PROCACT>();
                                firstProcactId = qb.Search<M_PROCACT>().First().ID;
                            }
                        }

                        uow.SetFirstProcactId(firstProcactId);

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;

                        await uow.ProcessQueueAsync(mproc.IDN, queueInfo, 100, 100, 0, 0, cancellationToken);

                        var expectedMsgs = uow.GetNonFailedMessages();
                        await Task.Run(() =>
                        {
                            RabbitMQTestHelper.ReceiveMessages(rabbitQueueInfo, expectedMsgs);
                        });

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
