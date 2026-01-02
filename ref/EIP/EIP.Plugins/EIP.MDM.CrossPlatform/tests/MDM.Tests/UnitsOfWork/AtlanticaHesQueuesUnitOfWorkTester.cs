using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork
{
    [Collection(NonParallelCollection)]
    //TODO [CR][TWOBEAT AXE]
    public class AtlanticaQueuesUnitOfWorkTester : MdmNonParallelTester
    {
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbStrategyTestAsync(CancellationToken cancellationToken)
        {
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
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
            //yield return new object[] { 100, 100, CancellationToken.None };
            //yield return new object[] { 1000, 1000, CancellationToken.None };
            //yield return new object[] { 1500, 1500, CancellationToken.None };
            //yield return new object[] { 2000, 2000, CancellationToken.None };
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

        private void ValidateSingleStrategy(AtlanticaQueuesV1UnitOfWork uowQueues, ConcurrentQueue<QueueCommandV1> sendQueue, int cmdCount, int expectedQueueCount)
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

                using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG");

                        string idn = SampleORM.SampleIDN;
                        ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                        ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                        var createdItems = await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.Atlantica, cmdCount, true, cancellationToken, idn);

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

                using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG");

                        string idn = SampleORM.SampleIDN;
                        ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                        ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                        var createdItems = await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.Atlantica, 1, true, cancellationToken, idn);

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

                using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG");

                        string idn = SampleORM.SampleIDN;
                        ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                        ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                        await BuildMassiveDataReadingWorkOrderAsync(uow, cmdCount, true, cancellationToken, MdmHesPluginKind.Atlantica, idn);

                        List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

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

                using (AtlanticaQueuesV1UnitOfWork uow = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFOH", "M_SCMD", "M_CMD");

                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.Atlantica, cmdCount, true, cancellationToken);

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

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbForRemoteMassiveDataReadingWorkOrderAsync(CancellationToken cancellationToken)
        {

            var context = TestContext;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                    string idn = SampleORM.SampleIDN;
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    int maxItems = 1000;

                    await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.Atlantica, idn);

                    List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

                    uowQueues.PopulateSendQueueFromDb(maxItems);

                    AssertTrue(sendQueue.Count == maxItems / 500 + (maxItems % 500));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbForRemoteMassiveDataReadingWorkOrder_WithoutModuleAsync(CancellationToken cancellationToken)
        {

            var context = TestContext;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                    string idn = SampleORM.SampleIDN;

                    int maxItems = 1000;

                    await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.Atlantica, idn);

                    List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

                    uowQueues.PopulateSendQueueFromDb(maxItems);

                    AssertTrue(sendQueue.Count == 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbForRemoteStandardWorkOrderAsync(CancellationToken cancellationToken)
        {

            var context = TestContext;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                    string idn = SampleORM.SampleIDN;
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    int maxItems = 1000;

                    await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.Atlantica, maxItems, true, cancellationToken, idn);

                    List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

                    uowQueues.PopulateSendQueueFromDb(maxItems);

                    AssertTrue(sendQueue.Count == maxItems);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbForRemoteStandardWorkOrder_WithoutModuleAsync(CancellationToken cancellationToken)
        {

            var context = TestContext;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                    string idn = SampleORM.SampleIDN;

                    int maxItems = 5;

                    await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.Atlantica, maxItems, true, cancellationToken, idn);

                    List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

                    uowQueues.PopulateSendQueueFromDb(maxItems);

                    AssertTrue(sendQueue.Count == 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbForWorkForceStandardWorkOrderAsync(CancellationToken cancellationToken)
        {

            var context = TestContext;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                    string idn = SampleORM.SampleIDN;
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);

                    int maxItems = 1000;

                    await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.Atlantica, maxItems, true, cancellationToken, idn, MdmWorkOrderExecutionMode.WorkForce);

                    List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

                    uowQueues.PopulateSendQueueFromDb(maxItems);

                    AssertTrue(sendQueue.Count == maxItems);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task PopulateQueueFromDbForWorkForceStandardWorkOrder_WithoutModuleAsync(CancellationToken cancellationToken)
        {

            var context = TestContext;
            ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "SINFOH");

                    string idn = SampleORM.SampleIDN;
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica1GMeterRemoteManagementSystem);
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);

                    int maxItems = 5;

                    await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.Atlantica, maxItems, true, cancellationToken, idn, MdmWorkOrderExecutionMode.WorkForce);

                    List<StandardHesIntegrationQueueInfo> queueItems = new List<StandardHesIntegrationQueueInfo>();

                    uowQueues.PopulateSendQueueFromDb(maxItems);

                    AssertTrue(sendQueue.Count == 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        private static QueueCommandV1 qc1Ok = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc1Ok" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X", Value = "Y" } } };
        private static QueueCommandV1 qc2Ok = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc2Ok" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X", Value = "Y" } } };
        private static QueueCommandV1 qc1Ko = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc1Ko" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { Status = MdmCommandRequestedStatus.Failed, HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X", Value = "Y" } } };
        private static QueueCommandV1 qc1Undeliverable = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc1Undeliverable" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { } };
        private static QueueCommandV1 qc2Undeliverable = new QueueCommandV1() { Command = new InternalCommandHesV1() { Id = "qc2Undeliverable" }, EnqueuingResponse = new CommandEnqueuingResponseV1() { HesQueueMessage = new QueueTextMessageV1() { CompanyInternalId = "A", QueueName = "X" } } };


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

            using (AtlanticaQueuesV1UnitOfWork uowQueues = new AtlanticaQueuesV1UnitOfWork(TestContext, sendQueue))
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
