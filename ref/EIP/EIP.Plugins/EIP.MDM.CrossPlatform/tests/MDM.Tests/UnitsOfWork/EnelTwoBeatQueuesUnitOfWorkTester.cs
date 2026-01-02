using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork
{
    [Collection(NonParallelCollection)]
    //TODO [CR][TWOBEAT AXE]
    public class EnelTwoBeatQueuesUnitOfWorkTester : MdmNonParallelTester
    {
        [Fact(Skip = "Needs TwoBeat server")]
        public void TestDefaultQueues()
        {
            string companyInternalId = SampleORM.SampleIDN;
            string requestQueue = JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName;
            string xmlMessage = "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterRroRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"83b1a1ed-d3e0-40be-915e-cb36665216cf\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"4a58ceb8-f92c-4ab7-bc55-9aac6626bb50\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"00007E06026558\" d1p1:meterSerialNumber=\"08I9M5N2102805591\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"cc6498ff-d672-449f-a1ee-b711f2c037af\" d1p1:itemId=\"1\" d1p1:supplyPointId=\"00007E06026452\" d1p1:meterSerialNumber=\"08I4E5Q2104204228\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" />\t<d1p1:enterRroRequest d1p1:requestId=\"3d258033-166c-462f-b45d-037b0fa72771\" d1p1:itemId=\"2\" d1p1:supplyPointId=\"00007E06026473\" d1p1:meterSerialNumber=\"08I4E5Q2104201922\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"52fdc8e5-4ce9-4b83-bc97-b6f4be1ec0bf\" d1p1:itemId=\"3\" d1p1:supplyPointId=\"00007E06027036\" d1p1:meterSerialNumber=\"08I4E5Q2104203657\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"38e9626e-53f0-4f28-9f09-03e28c367417\" d1p1:itemId=\"4\" d1p1:supplyPointId=\"00007E06026254\" d1p1:meterSerialNumber=\"08I4E5Q2104480382\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"f2b0bc8a-9322-49d5-aff8-61dad4ef506e\" d1p1:itemId=\"5\" d1p1:supplyPointId=\"00007E06026951\" d1p1:meterSerialNumber=\"08I4E5Q2104259222\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"63f643fc-3471-4774-9dee-392d72988856\" d1p1:itemId=\"6\" d1p1:supplyPointId=\"00007E06026936\" d1p1:meterSerialNumber=\"08I4E5Q2104259461\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"9ef32531-9c24-4c94-8540-7cea4a439d1a\" d1p1:itemId=\"7\" d1p1:supplyPointId=\"00007E06026755\" d1p1:meterSerialNumber=\"08I4E5Q2104482559\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /></enterRroRequestList>";
            //string responseQueue = JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName;

            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            Task.Run(async () =>
            {
                while (true)
                {
                    sendQueue.Enqueue(new QueueCommandV1()
                    {
                        EnqueuingResponse = new CommandEnqueuingResponseV1()
                        {
                            HesQueueMessage = new QueueTextMessageV1()
                            {
                                Timestamp = DateTime.Now,
                                QueueName = requestQueue,
                                Value = xmlMessage
                            }
                        }
                    });

                    await Task.Delay(10000)
                        .ConfigureAwait(false);
                }
            });

            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            {
                uow.Transactional(async inTransaction =>
                {
                    CompanyV1 sampleCompany = SampleDto.BuildSampleCompanyV1(companyInternalId, uow.Context); ;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = SampleEnelTwoBeat.BuildCommandV1HesEnelTwoBeatRepository(sampleCompany, uow);
                    EnelTwoBeatV1XmlRepository repoXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    uow.StartSending(true);

                    await Task.Delay(1000000)
                        .ConfigureAwait(false);

                    uow.StopAll();

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbStrategyTestAsync(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            {
                await uowQueues.TransactionalAsync(async inTransaction =>
                {
                    int dbCommands = 4100;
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

                    var res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == maxItemsPerIteration);
                    AssertTrue(res.Item2 == false);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == maxItemsPerIteration);
                    AssertTrue(res.Item2 == false);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == maxItemsPerIteration);
                    AssertTrue(res.Item2 == false);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == maxItemsPerIteration);
                    AssertTrue(res.Item2 == false);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 100);
                    AssertTrue(res.Item2 == true);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 0);
                    AssertTrue(res.Item2 == false);
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 1);
                    AssertTrue(res.Item2 == true);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 0);
                    AssertTrue(res.Item2 == false);
                    skipFrom = res.Item2;

                    res = await uowQueues.ApplyPopulateQueueFromDbStrategyAsync(Populate, lastCount, skipFrom, cancellationToken).ConfigureAwait(false);
                    AssertTrue(res.Item1 == 1);
                    AssertTrue(res.Item2 == true);
                    lastCount = res.Item1;
                    skipFrom = res.Item2;


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetPopulateQueueFromDbSingleStrategyTestData()
        {
            yield return new object[] { 1, 1, CancellationToken.None };
            yield return new object[] { 100, 100, CancellationToken.None };
            yield return new object[] { 1000, 1000, CancellationToken.None };
            yield return new object[] { 1500, 1500, CancellationToken.None };
            yield return new object[] { 2000, 2000, CancellationToken.None };
        }

        public static IEnumerable<object[]> GetPopulateQueueFromDbGroupedStrategyTestData()
        {
            yield return new object[] { 1, 1, CancellationToken.None };
            yield return new object[] { 100, 1, CancellationToken.None };
            yield return new object[] { 1000, 2, CancellationToken.None };
            yield return new object[] { 1105, 3, CancellationToken.None };
            yield return new object[] { 1500, 3, CancellationToken.None };
            yield return new object[] { 1605, 4, CancellationToken.None };
            yield return new object[] { 2000, 4, CancellationToken.None };
        }

        private void ValidateSingleStrategy(EnelTwoBeatQueuesV1UnitOfWork uowQueues, ConcurrentQueue<QueueCommandV1> sendQueue, int cmdCount, int expectedQueueCount)
        {
            int enqueued = uowQueues.PopulateSendQueueFromDb(cmdCount);

            AssertTrue(enqueued == cmdCount, $"Expected {cmdCount} Enqueued {enqueued}");
            AssertTrue(sendQueue.Count == expectedQueueCount, $"Expected queue count {expectedQueueCount} Founded {sendQueue.Count}");
            AssertTrue(sendQueue.GroupBy(x => x.Command.Id).Count() == cmdCount, $"Group by condition failed");
        }

        [Theory(), MemberData(nameof(GetPopulateQueueFromDbSingleStrategyTestData))]
        public async Task PopulateQueueFromDbWithStandardWorkOrderAsync(int cmdCount, int expectedQueueCount, CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG");

                        var createdItems = await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, cmdCount, true, cancellationToken);

                        ValidateSingleStrategy(uowQueues, sendQueue, cmdCount, expectedQueueCount);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbWithDuplicatedStandardWorkOrderAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG");

                        var createdItems = await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, 1, true, cancellationToken);

                        ValidateSingleStrategy(uowQueues, sendQueue, 1, 1);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append("update M_PROCD set ptag = null");
                        int rows = qb.Execute();

                        AssertTrue(rows > 0);

                        ValidateSingleStrategy(uowQueues, sendQueue, 1, 1);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetPopulateQueueFromDbGroupedStrategyTestData))]
        public async Task PopulateQueueFromDbWithMassiveDataReadingWorkOrderAsync(int cmdCount, int expectedQueueCount, CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG");

                        await BuildMassiveDataReadingWorkOrderAsync(uow, cmdCount, true, cancellationToken, MdmHesPluginKind.EnelTwoBeat);

                        List<JMSEnelTwoBeatQueueInfo> queueItems = new List<JMSEnelTwoBeatQueueInfo>();

                        uowQueues.PopulateSendQueueFromDb(cmdCount);

                        AssertTrue(sendQueue.Count == expectedQueueCount);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetPopulateQueueFromDbSingleStrategyTestData))]
        public async Task PopulateQueueFromDbWithStandAloneCommandsAsync(int cmdCount, int expectedQueueCount, CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (EnelTwoBeatQueuesV1UnitOfWork uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFOH", "M_SCMD", "M_CMD");

                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.EnelTwoBeat, cmdCount, true, cancellationToken);

                        ValidateSingleStrategy(uow, sendQueue, cmdCount, expectedQueueCount);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetPopulateQueueFromDbSingleStrategyTestData))]
        public async Task PopulateQueueFromDbWithWorkForceOrderAsync(int cmdCount, int expectedQueueCount, CancellationToken cancellationToken)
        {
            _ = cancellationToken;
            try
            {
                var context = TestContext;
                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (EnelTwoBeatQueuesV1UnitOfWork uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_WFO", "M_CMD");

                        BuildWorkForceOrderCommands(uow, MdmHesPluginKind.EnelTwoBeat, cmdCount);

                        List<JMSEnelTwoBeatQueueInfo> queueItems = new List<JMSEnelTwoBeatQueueInfo>();

                        ValidateSingleStrategy(uow, sendQueue, cmdCount, expectedQueueCount);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                        int maxItems = 1000;

                        await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.EnelTwoBeat);
                        BuildWorkForceOrderCommands(uow, MdmHesPluginKind.EnelTwoBeat, maxItems);
                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);
                        await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);

                        List<JMSEnelTwoBeatQueueInfo> queueItems = new List<JMSEnelTwoBeatQueueInfo>();

                        uowQueues.PopulateSendQueueFromDb(maxItems);

                        AssertTrue(sendQueue.Count == 3 * maxItems + (maxItems / 500 + (maxItems % 500)));

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbWithFailedCommandAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

                using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                        int maxItems = 1000;

                        await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.EnelTwoBeat);
                        BuildWorkForceOrderCommands(uow, MdmHesPluginKind.EnelTwoBeat, maxItems);
                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);
                        await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);

                        var procds = M_PROCDDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        var cmdSas = M_CMDDB.Search(MdmCommandSource.Standalone, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        var cmdWfos = M_CMDDB.Search(MdmCommandSource.WorkForceOrder, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                        AssertTrue(procds.Count == maxItems * 2);
                        AssertTrue(cmdSas.Count == maxItems);
                        AssertTrue(cmdWfos.Count == maxItems);

                        var qc = new List<QueueCommandV1>();

                        var workOrderCodeFilter = new TrnStringArrayFilter(MdmWorkOrderCode.DataReading, MdmWorkOrderCode.EndDeviceConfiguration)
                        {
                            Mode = TrnFilterMode.NotEqual
                        };
                        var woSingle = uowQueues.Telemanagement.MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues(maxItems);
                        qc.AddRange(woSingle);

                        var woGrouped = uow.Telemanagement.MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(maxItems);
                        foreach (var group in woGrouped)
                        {
                            if (!group.LinkedCommands.IsNullOrEmpty())
                            {
                                foreach (var cmd in group.LinkedCommands)
                                {
                                    qc.Add(new QueueCommandV1()
                                    {
                                        Command = cmd,
                                        EnqueuingResponse = group.EnqueuingResponse,
                                    });
                                }
                            }
                        }

                        var sas = uow.Telemanagement.MarkAndBuildSingleSendStrategyStandAloneCommandsForEnelTwoBeat(maxItems, CommandTargetTechnology.Queue);
                        qc.AddRange(sas);

                        var wos = uow.Telemanagement.MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat(maxItems);
                        qc.AddRange(wos);

                        var fi = new CommandFailureInfoV1() { Code = MdmErrorCode.WrongParameter, Message = "Error Message" };

                        qc.ForEach(x =>
                        {
                            x.EnqueuingResponse.Status = MdmCommandRequestedStatus.Failed;
                            x.EnqueuingResponse.FailureInfo = fi;
                        });

                        uowQueues.BulkUpdateForUndeliverableCommandsIfAllowed(qc);

                        procds = M_PROCDDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        cmdSas = M_CMDDB.Search(MdmCommandSource.Standalone, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        cmdWfos = M_CMDDB.Search(MdmCommandSource.WorkForceOrder, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                        AssertTrue(procds.Count == maxItems * 2);
                        AssertTrue(cmdSas.Count == maxItems);
                        AssertTrue(cmdWfos.Count == maxItems);

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems * 2);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }


        private static QueueCommandV1 qc1Ok = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc1Ok" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X", Value = "Y" } } };
        private static QueueCommandV1 qc2Ok = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc2Ok" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X", Value = "Y" } } };
        private static QueueCommandV1 qc1Ko = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc1Ko" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = MdmCommandRequestedStatus.Failed, HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X", Value = "Y" } } };
        private static QueueCommandV1 qc1Undeliverable = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc1Undeliverable" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = MdmCommandRequestedStatus.Failed, } };
        private static QueueCommandV1 qc2Undeliverable = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc2Undeliverable" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = MdmCommandRequestedStatus.Failed, HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X" } } };


        public static IEnumerable<object[]> GetEnqueueIfNeededTestData()
        {
            yield return new object[] { new QueueCommandV1[] { }, new string[] { }, new string[] { }, new string[] { } };
            yield return new object[] { new QueueCommandV1[] { qc1Ok }, new string[] { qc1Ok.Command.Id }, new string[] { qc1Ok.Command.Id }, new string[] { } };
            yield return new object[] { new QueueCommandV1[] { qc1Ok, qc1Ok }, new string[] { qc1Ok.Command.Id }, new string[] { qc1Ok.Command.Id }, new string[] { } };
            yield return new object[] { new QueueCommandV1[] { qc1Ko }, new string[] { }, new string[] { }, new string[] { qc1Ko.Command.Id } };
            yield return new object[] { new QueueCommandV1[] { qc1Ok, qc1Ko }, new string[] { qc1Ok.Command.Id }, new string[] { qc1Ok.Command.Id }, new string[] { qc1Ko.Command.Id } };
            yield return new object[] { new QueueCommandV1[] { qc1Ok, qc2Ok, qc1Ko }, new string[] { qc1Ok.Command.Id, qc2Ok.Command.Id }, new string[] { qc1Ok.Command.Id, qc2Ok.Command.Id }, new string[] { qc1Ko.Command.Id } };
            yield return new object[] { new QueueCommandV1[] { qc1Undeliverable, qc2Undeliverable }, new string[] { }, new string[] { }, new string[] { } };
            yield return new object[] { new QueueCommandV1[] { qc1Ok, qc1Ko, qc2Ok, qc1Ok, qc2Ok, qc1Ko, qc1Undeliverable, qc2Undeliverable }, new string[] { qc1Ok.Command.Id, qc2Ok.Command.Id }, new string[] { qc1Ok.Command.Id, qc2Ok.Command.Id }, new string[] { qc1Ko.Command.Id, qc1Ko.Command.Id } };
        }

        [Theory(), MemberData(nameof(GetEnqueueIfNeededTestData))]
        public void EnqueueIfNeeded(IEnumerable<QueueCommandV1> queueCommands, IEnumerable<string> expectedSendQueueCmdId, IEnumerable<string> expectedEnqueuedCmdId, IEnumerable<string> expectedFailedCmdId)
        {
            var context = TestContext;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
            {
                var outcome = uowQueues.EnqueueIfNeeded(queueCommands.ToList());

                AssertTrue(sendQueue.Count == expectedSendQueueCmdId.Count(), $"Expected {expectedSendQueueCmdId.Count()}  Send queue count {sendQueue.Count}");
                foreach (var item in expectedSendQueueCmdId)
                    AssertTrue(sendQueue.Any(x => x.Command.Id == item), $"Command id {item} not found in send queue");

                AssertTrue(outcome.Item1.Count == expectedEnqueuedCmdId.Count(), $"Expected {expectedEnqueuedCmdId.Count()}  Enqueued {outcome.Item1.Count}");
                foreach (var item in expectedEnqueuedCmdId)
                    AssertTrue(outcome.Item1.Any(x => x.Command.Id == item), $"Command id {item} not found in enqueued list");

                AssertTrue(outcome.Item2.Count == expectedFailedCmdId.Count(), $"Expected {expectedFailedCmdId.Count()}  Failed {outcome.Item2.Count}");
                foreach (var item in expectedFailedCmdId)
                    AssertTrue(outcome.Item2.Any(x => x.Command.Id == item), $"Command id {item} not found in failed list");
            };
        }
    }
}
