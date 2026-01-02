using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    [Collection(NonParallelCollection)]
    public class RabbitMQReceiveAndProcessTest : MdmNonParallelTester
    {
        [Fact(Skip = "Use real RabbitMQ: run it alone and send messages from the RabbitMQ console")]
        public void TestFromQueueToProcessing()
        {
            try
            {
                var context = TestContext;

                var cancellationTokenSource = new CancellationTokenSource();
                var cancellationToken = cancellationTokenSource.Token;
                var maxItemsPerIter = 10;
                var maxIter = 1;
                var thresholdForDequeue = 100u;
                var millisecondsToDisconnect = 60000u;
                string idn;

                var serverAddress = "amqp://10.0.0.12:5672";
                string queueServiceUserName = "usi5";
                string queueServicePassword = "usirab";
                var queueName = "measures/loadprofiles/publishes";
                string virtualHost = "TestVirtual";

                using (var uow = new TestRabbitMQRealServiceUnitOfWork(context))
                {
                    SINFO sinfo = null;
                    try
                    {
                        sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        sinfo = SINFODB.Load(new SINFOKEY() { IDN = SampleORM.SampleIDN }, uow);
                    }
                    idn = sinfo.IDN;
                }

                var queueInfo = new RabbitMQQueueInfo(idn, queueName, serverAddress, virtualHost, queueServiceUserName, queueServicePassword);

                var queueReceiver = Task.Run(async () =>
                {
                    using (IQueueV1UnitOfWork internaluow1 = BuildZeccaQueueV1UnitOfWork(context))
                    {
                        await internaluow1.ProcessQueueAsync(idn, queueInfo, maxItemsPerIter, maxIter, thresholdForDequeue, millisecondsToDisconnect, cancellationToken).ConfigureAwait(false);
                    }
                });

                var taskDelayMs = 5000;
                var maxItemsPerIteration = 100;
                var maxIterations = 1000;
                var messageProcessor = Task.Run(async () =>
                {
                    while (true)
                    {
                        using (IQueueV1UnitOfWork internaluow2 = BuildZeccaQueueV1UnitOfWork(context))
                        {
                            await internaluow2.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken).ConfigureAwait(false);
                        }

                        await Task.Delay(taskDelayMs);
                    }
                });

                Task.WaitAll(queueReceiver);
                Task.WaitAll(messageProcessor);
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Fact(Skip = "Use real RabbitMQ")]
        public async Task TestFromQueueToProcessingWithTestPublish()
        {
            try
            {
                var context = TestContext;

                var cancellationTokenSource = new CancellationTokenSource();
                var cancellationToken = cancellationTokenSource.Token;
                string idn = null;

                var serverAddress = "amqp://10.0.0.12:5672";
                string virtualHost = null;
                string queueServiceUserName = "usi5";
                string queueServicePassword = "usirab";
                var queueNames = new List<string>()
                {
                    StandardHesIntegrationConstants.PublishLoadProfileQueueName,
                    StandardHesIntegrationConstants.ReadingOrderPublishQueueName,
                    StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName
                };
                var queueTasks = new List<Task>();

                using (var uow = new TestRabbitMQRealServiceUnitOfWork(context))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        SINFO sinfo = null;
                        try
                        {
                            sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            sinfo = SINFODB.Load(new SINFOKEY() { IDN = SampleORM.SampleIDN }, uow);
                        }
                        idn = sinfo.IDN;

                        //foreach (string queueName in queueNames)
                        //{
                        //    var queueInfo = new RabbitMQQueueInfo(idn, queueName, serverAddress, queueServiceUserName, queueServicePassword);
                        //    DeleteOldMessages(uow, queueInfo);
                        //}
                    });
                }

                foreach (string queueName in queueNames)
                {
                    var queueInfo = new RabbitMQQueueInfo(idn, queueName, serverAddress, virtualHost, queueServiceUserName, queueServicePassword);

                    queueTasks.Add(Task.Run(async () =>
                    {
                        var maxItemsPerIter = 100;
                        var maxIter = 1;
                        var thresholdForDequeue = 100u;
                        var millisecondsToDisconnect = 5000u;
                        using (IQueueV1UnitOfWork internaluow1 = BuildZeccaQueueV1UnitOfWork(context))
                        {
                            await internaluow1.ProcessQueueAsync(idn, queueInfo, maxItemsPerIter, maxIter, thresholdForDequeue, millisecondsToDisconnect, cancellationToken).ConfigureAwait(false);
                        }
                    }));

                    queueTasks.Add(Task.Run(async () =>
                    {
                        var taskDelayMs = 500;
                        var maxItemsPerIteration = 500;
                        var maxIterations = 1000;
                        var taskIter = 0;
                        while (taskIter < 10)
                        {
                            taskIter++;

                            using (IQueueV1UnitOfWork internaluow2 = BuildZeccaQueueV1UnitOfWork(context))
                            {
                                await internaluow2.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken).ConfigureAwait(false);
                            }

                            await Task.Delay(taskDelayMs);
                        }
                    }));

                    queueTasks.Add(Task.Run(() =>
                    {
                        var nMessages = 1;
                        var sendDelayMs = 50;
                        var taskPublish = Task.Run(async () =>
                        {
                            await RabbitMQTestHelper.PublishMessages(queueInfo, nMessages, sendDelayMs, GetTestMessages(queueInfo.QueueName));
                        });
                    }));
                }
                Task.WaitAll(queueTasks.ToArray());

                _ = 3;
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        private IQueueV1UnitOfWork BuildZeccaQueueV1UnitOfWork(IMdmContext context)
        {
            var uow = DependencyResolverV1.GetQueueV1UnitOfWork(context);
            uow.SetDefaultOperatorDescription("ZECCA");
            uow.SetHesPluginKind(MdmHesPluginKind.Zecca);
            uow.SetExternalSystem(MdmCommunicationsTraceExternalSystem.ZeccaHes);

            return uow;
        }

        //private void DeleteOldMessages(TestRabbitMQUnitOfWorkBase uow, QueueInfo queueInfo)
        //{
        //    var queuePath = uow.GetNormalizedQueuePath(uow.Context.Settings.StorageInfo.PersistentPath.FullPath, queueInfo);
        //    try
        //    {
        //        using (var queue = new PersistentQueue(queuePath))
        //        {
        //            queue.HardDelete(true); // wipe any existing data and start again
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        try
        //        {
        //            var queue = PersistentQueuesV1Repository.Instance.GetQueue(queuePath);
        //            queue.HardDelete(true);
        //        }
        //        catch (Exception ex2)
        //        {
        //        }
        //    }
        //}

        private List<string> GetTestMessages(string queueName)
        {
            var result = new List<string>();

            switch (queueName)
            {
                case StandardHesIntegrationConstants.PublishLoadProfileQueueName:
                    for (int nMsg = 0; nMsg < 40; nMsg++)
                        result.Add($"<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LoadProfilePublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/1.0 LoadProfilePublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:LoadProfiles>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>      <tm:Samples>11{nMsg}|0$112|0$113|0$114|0$115|0$116|0$117|0$118|0$119|0$110|0$121|0$122|0$123|0$124|0$125|0$126|0$127|0$128|0$129|0$130|0$131|0$132|0$133|0$134|0$135|0$136|0$137|0$138|0$139|0$140|0$141|0$142|0$143|0$144|0$145|0$146|0$147|0$148|0$149|0$150|0$151|0$152|0$153|0$154|0$155|0$156|0$157|0$158|0$159|0$160|0$161|0$162|0$163|0$164|0$165|0$166|0$167|0$168|0$169|0$170|0$171|0$172|0$173|0$174|0$175|0$176|0$177|0$178|0$179|0$180|0$181|0$182|0$183|0$184|0$185|0$186|0$187|0$188|0$189|0$190|0$191|0$192|0$193|0$194|0$195|0$196|0$197|0$198|0$199|0$200|0$201|0$202|0$203|0$204|0$205|0$206|0</tm:Samples>    </tm:LoadProfile>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedReactiveInductiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    </tm:LoadProfiles></tm:LoadProfilePublish>");
                    break;
                case StandardHesIntegrationConstants.ReadingOrderPublishQueueName:
                    for (int nMsg = 0; nMsg < 20; nMsg++)
                        result.Add($"<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderPublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"  xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/publishes/1.0 ReadingOrderPublish-1.0.xsd\">  <tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c{nMsg:00}</tm:RequestId>  <tm:Outcome>Success</tm:Outcome>  <tm:ReadingOrderInfo>    <tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode>    <tm:MeterSerialNumber>14T9M5C00000000{nMsg}</tm:MeterSerialNumber>    <tm:ReadingPeriod>LastBillingPeriod</tm:ReadingPeriod>    <tm:ExternalId>REA-01-01</tm:ExternalId>  </tm:ReadingOrderInfo>  <tm:Execution>    <tm:ExecutionMode>Remote</tm:ExecutionMode>    <tm:ExecutionTimestamp>2023-01-01T01:12:00</tm:ExecutionTimestamp>    <tm:Readings>      <tm:Reading>        <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>        <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>        <tm:Values>210$10$20$30$40$50${nMsg}</tm:Values>        <tm:Validity>Valid</tm:Validity>      </tm:Reading>      <tm:Reading>        <tm:Timestamp>2023-01-01T00:00:{nMsg:00}</tm:Timestamp>        <tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity>        <tm:Values>210$10$20$30$40$50$60</tm:Values>        <tm:Validity>Valid</tm:Validity>      </tm:Reading>    </tm:Readings>  </tm:Execution></tm:ReadingOrderPublish>");
                    break;
                case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                    for (int nMsg = 0; nMsg < 5; nMsg++)
                        result.Add($"<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0 LowVoltageNetworkInventoryResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Success</tm:Outcome></tm:LowVoltageNetworkInventoryResponse>");
                    break;
            }

            return result;
        }
    }
}
