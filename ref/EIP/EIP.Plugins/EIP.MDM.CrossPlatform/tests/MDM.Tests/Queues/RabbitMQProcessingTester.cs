using DiskQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_EPROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Commissioning;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Measures.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.Tamm.Abstractions.Devices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Queues
{
    [Collection(NonParallelCollection)]
    public class RabbitMQProcessingTester : MdmNonParallelTester
    {
        private const string BadMessagePrefix = "This is not an XML!";

        private string GetBadMessage(int idx)
        {
            return $"{BadMessagePrefix} Message n. {idx}";
        }

        [Theory]
        //[InlineData(true, MdmHesPluginKind.Zecca)]
        [InlineData(false, MdmHesPluginKind.Zecca)]
        [InlineData(false, MdmHesPluginKind.IBM)]
        public async Task TestProcessingBadMessages(bool useFileSystem, MdmHesPluginKind hesPluginKind)
        {
            var nMessages = (int)MdmTracesInternalCommunicationsSettings.DefaultMaxBufferSize;
            var maxItemsPerIteration = 1000;
            var maxIterations = nMessages / maxItemsPerIteration + 1;
            var notUsedInterval = 3600;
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
                using (uow = useFileSystem ? new TestRabbitMQCustomQueueUnitOfWork(context, notUsedInterval, hesPluginKind, nMessages) : new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem, nMessages))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_MDMCOMTRACE");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());
                        string otherIdn = "ABZ9";

                        var serverAddress = "amqp://fake.address2.com";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";
                        string queueName = StandardHesIntegrationConstants.PublishLoadProfileQueueName;

                        var enabledFeatures = $"{sinfo.IDN}/{StandardHesIntegrationConstants.PublishReadingsQueueName},|{StandardHesIntegrationConstants.MeterResponseQueueName},|{otherIdn}/{queueName},|{sinfo.IDN}/{queueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(hesPluginKind, serverAddress, null, context, sinfo.IDN, true, null, primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q => q.QueueName == queueName).ToList();
                        var enabledQueues = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues);

                        var queueInfo = uow.SearchEnabledQueuesForAddress(true, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        var msgRepo = uow.DequeuedMsg;
                        var workingPath = useFileSystem ? uow.Context.Settings.StorageInfo.PersistentPath.FullPath : string.Empty;
                        var queuePath = msgRepo.GetNormalizedQueuePath(workingPath, queueInfo);

                        if (useFileSystem)
                            ClearDiskQueue(queuePath);

                        var technology = MdmCommunicationsTraceTechnology.Queue;
                        var direction = MdmCommunicationsTraceDirection.Incoming;
                        var communicationStatus = MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed;
                        var contentType = MdmCommunicationsTraceContentType.LoadProfile;
                        var communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish;
                        SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType, communicationType);
                        uow.Traces.ForceReloadFromDatabase(uow);

                        var repoTrace = new CommunicationsTraceLoggedV1DbRepository() { UnitOfWork = uow };
                        var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repoTrace) { UnitOfWork = uow };
                        var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                        Assert.True(internalCTLoggingItems.Count == 0);

                        for (int idx = 1; idx <= nMessages; idx++)
                            msgRepo.StoreMessage(queuePath, GetBadMessage(idx));

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;
                        await uow.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                        var nMsgToProcess = msgRepo.CountMessages(queuePath);
                        Assert.True(0 == nMsgToProcess, $"Remaining {nMsgToProcess} msg to process");

                        // Save trace on DB
                        await serviceCTLogging.ProcessBufferedItemsAsync(nMessages, 1, CancellationToken.None).ConfigureAwait(false);

                        // Load and check "Trace Logging" after save DB
                        internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                        Assert.True(internalCTLoggingItems.Count == nMessages, $"Logging items {internalCTLoggingItems.Count} != {nMessages}");
                        for (int idx = 1; idx <= nMessages; idx++)
                        {
                            var expectedRaw = GetBadMessage(idx);
                            var trace = internalCTLoggingItems.Where(x => x.RawValue == expectedRaw).Single();

                            Assert.True(trace.ExternalSystem == externalSystem, $"Bad externalSystem: {trace.ExternalSystem} != {externalSystem} on item {idx}");
                            Assert.True(trace.Technology == technology, $"Bad Technology: {trace.Technology} != {technology} on item {idx}");
                            Assert.True(trace.Direction == direction, $"Bad Direction: {trace.Direction} != {direction} on item {idx}");
                            Assert.True(trace.CommunicationStatus == communicationStatus, $"Bad CommunicationStatus: {trace.CommunicationStatus} != {communicationStatus} on item {idx}");
                            Assert.True(trace.ContentType == contentType, $"Bad ContentType: {trace.ContentType} != {contentType} on item {idx}");
                            Assert.True(trace.CommunicationType == communicationType, $"Bad CommunicationType: {trace.CommunicationType} != {communicationType} on item {idx}");
                            Assert.True(trace.Address == queueName, $"Bad Address: {trace.Address} != {queueName} on item {idx}");
                        }

                        // clear files in case of test errors
                        if (useFileSystem)
                            ClearDiskQueue(queuePath);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
            finally
            {
                if (useFileSystem)
                    PersistentQueuesV1Repository.Instance.DisposeAll();
            }
        }

        public static IEnumerable<object[]> QueueMessageProcessingTestData()
        {
            foreach (var data in QueueProcessingTestData.ParsePublishEvent_Data(false))
                yield return data;

            foreach (var data in QueueProcessingTestData.ParsePublishCommissioning_Data(false))
                yield return data;

            foreach (var data in QueueProcessingTestData.ParseEnterResponse_Data(false))
                yield return data;

            foreach (var data in QueueProcessingTestData.ParseResponseForOutcomeCommand_Data(false))
                yield return data;
        }

        [Theory, MemberData(nameof(QueueMessageProcessingTestData))]
        public async Task TestProcessingMessages(MdmHesPluginKind hesPluginKind, string testCase, bool useFileSystem, string queueName, string messageXmlContent)
        {
            var maxItemsPerIteration = 10;
            var maxIterations = 1000;
            var notUsedInterval = 3600;
            try
            {
                var externalSystem = MdmCommunicationsTraceExternalSystem.Unknown;
                if (MdmHesPluginKind.Zecca == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.ZeccaHes;
                else if (MdmHesPluginKind.IBM == hesPluginKind)
                    externalSystem = MdmCommunicationsTraceExternalSystem.IBMHes;
                else
                    Assert.True(false, $"Unexpected Hes plugin kind: {hesPluginKind}");

                var context = TestContext;
                TestRabbitMQUnitOfWorkBase uow;
                using (uow = useFileSystem ? new TestRabbitMQCustomQueueUnitOfWork(context, notUsedInterval, hesPluginKind) : new TestRabbitMQFakeQueueNoFilesystemUnitOfWork(context, notUsedInterval, hesPluginKind, externalSystem))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "M_PLG", "M_EREA", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_EDED", "M_ELPQ");
                        var sinfo = SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO());

                        var serverAddress = "amqp://fake.address2.com";
                        string queueServiceUserName = "user001";
                        string queueServicePassword = "abdefg";
                        bool primaryServer = true;

                        var enabledFeatures = $"{queueName}";
                        SampleORM.CreateSampleM_PLG(uow, SampleORM.BuildSampleM_PLG(hesPluginKind, serverAddress, null, context, sinfo.IDN, primaryServer, null, primaryAddressFeatures: enabledFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: uow.Encryptor.Encrypt(queueServicePassword)));

                        PrepareDBData(testCase, sinfo.IDN, uow);

                        var testMetrics = false;
                        MdmMetricsFactoryStub metricsFactory = (MdmMetricsFactoryStub)uow.Context.MetricsFactory;
                        if (testCase == "PublishReading")
                        {
                            testMetrics = true;
                            metricsFactory.Settings.ProcessingAndExportEnabled = true;
                            metricsFactory.Settings.EnelMeterReadingInsertedItemsMetricEnabled = true;
                        }

                        if (testMetrics)
                        {
                            metricsFactory.ForceReload();
                        }

                        List<StandardHesIntegrationQueueInfo> managedQueues = StandardHesIntegrationConstants.QueueInfos.Where(q => q.QueueName == queueName).ToList();
                        var enabledQueues = uow.SearchEnabledQueuesForAddress(primaryServer, sinfo.GetId(context.Encryptor), managedQueues);

                        var queueInfo = uow.SearchEnabledQueuesForAddress(primaryServer, sinfo.GetId(context.Encryptor), managedQueues).EnabledQueues.First();

                        var msgRepo = uow.DequeuedMsg;
                        var workingPath = useFileSystem ? uow.Context.Settings.StorageInfo.PersistentPath.FullPath : string.Empty;
                        var queuePath = msgRepo.GetNormalizedQueuePath(workingPath, queueInfo);

                        if (useFileSystem)
                            ClearDiskQueue(queuePath);

                        msgRepo.StoreMessage(queuePath, messageXmlContent);

                        var cancellationTokenSource = new CancellationTokenSource();
                        var cancellationToken = cancellationTokenSource.Token;
                        await uow.ProcessMessagesAsync(queueInfo, maxItemsPerIteration, maxIterations, cancellationToken);

                        var nMsgToProcess = msgRepo.CountMessages(queuePath);
                        Assert.Equal(0, nMsgToProcess);

                        if (testMetrics)
                        {
                            uow.Metrics.ForceFlush();

                            if (testCase == "PublishReading")
                            {
                                foreach (var metricPoint in metricsFactory.InMemoryExportedItems[0].GetMetricPoints())
                                {
                                    Assert.Equal(2, metricPoint.GetSumLong());
                                }
                            }
                        }

                        CheckTestResult(testCase, messageXmlContent, uow, uow.DefaultOperatorDescription);

                        // clear files in case of test errors
                        if (useFileSystem)
                            ClearDiskQueue(queuePath);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void PrepareDBData(string testCase, string idn, IMdmUnitOfWork uow)
        {
            string hesTkt;
            string mdmCommandCode;
            M_PROC m_proc;
            switch (testCase)
            {
                case "PublishCustomerManagementOrder":
                    hesTkt = "9b1caeec-0a17-4568-ad2a-21fbb5001c50";
                    mdmCommandCode = MdmCommandCode.SupplyActivation;
                    m_proc = SampleORM.CreateSampleM_PROC(new M_PROC()
                    {
                        IDN = idn,
                        REQID = "142628"
                    }, uow);

                    SampleORM.CreateSampleM_PROCD(new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        HESTKT = Guid.Parse(hesTkt),
                        DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(mdmCommandCode),
                    }, uow);
                    break;
                case "PublishCommissioning Ok":
                case "PublishCommissioning Failed":
                    hesTkt = "10f3edca-d77c-47e5-aea9-9bb9cf7a540c";
                    mdmCommandCode = MdmCommandCode.SupplyActivation;
                    m_proc = SampleORM.CreateSampleM_PROC(new M_PROC()
                    {
                        IDN = idn,
                        REQID = "142628"
                    }, uow);

                    SampleORM.CreateSampleM_PROCD(new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        HESTKT = Guid.Parse(hesTkt),
                        DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(mdmCommandCode),
                    }, uow);
                    break;
                case "ReadingOrderResponse Failed":
                case "CustomerManagementOrderResponse Ok":
                case "CustomerManagementOrderResponse Failed":
                case "LowVoltageNetworkInventoryResponse Success":
                case "LowVoltageNetworkInventoryResponse Failed":
                case "MeterResponse Success":
                case "MeterResponse Failed":
                case "SupplyPointRespose Success":
                case "SupplyPointRespose Failed":
                case "SupplyPointMeterInventoryResponse Success":
                case "SupplyPointMeterInventoryResponse Failed":
                case "OperatorResponse Success":
                case "OperatorResponse Failed":
                case "OperationalUnitResponse Success":
                case "OperationalUnitResponse Failed":
                    hesTkt = "25109001-55e1-421c-b9f8-59786e194f3c";
                    mdmCommandCode = MdmCommandCode.SupplyActivation;
                    m_proc = SampleORM.CreateSampleM_PROC(new M_PROC()
                    {
                        IDN = idn,
                        REQID = "142628"
                    }, uow);

                    SampleORM.CreateSampleM_PROCD(new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        HESTKT = Guid.Parse(hesTkt),
                        DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(mdmCommandCode),
                    }, uow);
                    break;

                default:
                    break;
            }
        }

        private void CheckTestResult(string testCase, string messageXmlContent, IMdmUnitOfWork uow, string defaultOperatorDescription)
        {
            var qb = uow.CreateQueryBuilder();
            M_PROCD mprocd;
            M_PROCLOG mproclog;
            M_EDED meded;
            switch (testCase)
            {
                case "PublishReading":
                    ReadingPublish publishReadings = messageXmlContent.DeserializeXml<ReadingPublish>();
                    Assert.Equal(2, publishReadings.Readings.Length);
                    qb.AppendSelectQuery<M_EREA>();
                    var mereas = qb.Search<M_EREA>();
                    Assert.Equal(2, mereas.Count);

                    var merea = mereas.Where(r => r.FVAL == MdmReadingValidity.Ok).Single();
                    var expectedPublishRead = publishReadings.Readings.Where(x => x.Validity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ValidityType.Valid).Single();
                    Assert.Equal(expectedPublishRead.MeterSerialNumber, merea.CODMSE);
                    Assert.Equal(MdmConstants.DefaultRemoteReadingId, merea.IDTLT);
                    Assert.Equal(expectedPublishRead.Timestamp.ToString("yyyyMMddHHmm"), merea.DTCL.ToString("yyyyMMddHHmm"));
                    Assert.Equal(MdmReadingMeasureType.Tot_EnActive_Wit, merea.TYPL);
                    Assert.Equal(expectedPublishRead.Type == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ReadingType.Daily ? MdmReadingType.Daily : (expectedPublishRead.Type == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ReadingType.Instantaneous ? MdmReadingType.Instantaneous : MdmReadingType.BillingPeriod), merea.TLE);
                    Assert.Equal(MdmReadingOrigin.Spontaneous, merea.TSRC);
                    Assert.Equal(expectedPublishRead.Validity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ValidityType.Valid ? MdmReadingValidity.Ok : (expectedPublishRead.Validity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ValidityType.Invalid ? MdmReadingValidity.Invalid : MdmReadingValidity.Null), merea.FVAL);
                    Assert.Equal(MdmExternalDataSource.Hes, merea.RSRC);
                    Assert.Equal(expectedPublishRead.Values, $"{merea.VTOT}${merea.VR1}${merea.VR2}${merea.VR3}${merea.VR4}${merea.VR5}${merea.VR6}");
                    Assert.Null(merea.REQID);

                    merea = mereas.Where(r => r.FVAL == MdmReadingValidity.Invalid).Single();
                    expectedPublishRead = publishReadings.Readings.Where(x => x.Validity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ValidityType.Invalid).Single();
                    Assert.Equal(expectedPublishRead.MeterSerialNumber, merea.CODMSE);
                    Assert.Equal(MdmConstants.DefaultRemoteReadingId, merea.IDTLT);
                    Assert.Equal(expectedPublishRead.Timestamp.ToString("yyyyMMddHHmm"), merea.DTCL.ToString("yyyyMMddHHmm"));
                    Assert.Equal(MdmReadingMeasureType.Tot_EnActive_Exc, merea.TYPL);
                    Assert.Equal(expectedPublishRead.Type == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ReadingType.Daily ? MdmReadingType.Daily : (expectedPublishRead.Type == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ReadingType.Instantaneous ? MdmReadingType.Instantaneous : MdmReadingType.BillingPeriod), merea.TLE);
                    Assert.Equal(MdmReadingOrigin.Spontaneous, merea.TSRC);
                    Assert.Equal(expectedPublishRead.Validity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ValidityType.Valid ? MdmReadingValidity.Ok : (expectedPublishRead.Validity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings.ValidityType.Invalid ? MdmReadingValidity.Invalid : MdmReadingValidity.Null), merea.FVAL);
                    Assert.Equal(MdmExternalDataSource.Hes, merea.RSRC);
                    Assert.Equal(expectedPublishRead.Values, $"{merea.VTOT}${merea.VR1}${merea.VR2}${merea.VR3}${merea.VR4}${merea.VR5}${merea.VR6}");
                    Assert.Null(merea.REQID);
                    break;
                case "LoadProfilePublish":
                    var loadProfilePublishItems = messageXmlContent.DeserializeXml<LoadProfilePublish>();
                    qb.AppendSelectQuery<M_ELPQ>();
                    var melpqs = qb.Search<M_ELPQ>();
                    Assert.Equal(2, melpqs.Count);

                    var melpq = melpqs.Where(x => x.TYPQ == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import).Single();
                    var expectedPubLP = loadProfilePublishItems.LoadProfiles.Where(x => x.PhysicalQuantity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ImportedActiveEnergy).Single();
                    Assert.Equal(expectedPubLP.MeterSerialNumber, melpq.CODMSE);
                    Assert.Equal("#", melpq.IDTLT);
                    Assert.Equal(expectedPubLP.Date.ToString("yyyyMMddHHmm"), melpq.DTQ.ToString("yyyyMMddHHmm"));
                    Assert.Equal(MdmExternalDataSource.Hes, melpq.RSRC);
                    Assert.Equal(TrnTimeZone.WestEuropeStandardTime, melpq.TMZ);
                    Assert.Equal(expectedPubLP.Samples, GetSamplesString(melpq));

                    expectedPubLP = loadProfilePublishItems.LoadProfiles.Where(x => x.PhysicalQuantity == MDM.DAL.Queues.StandardIntegration.Electric.Measures.LoadProfiles.PhysicalQuantityType.ImportedReactiveInductiveEnergy).Single();
                    melpq = melpqs.Where(x => x.TYPQ == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import).Single();
                    Assert.Equal(expectedPubLP.MeterSerialNumber, melpq.CODMSE);
                    Assert.Equal("#", melpq.IDTLT);
                    Assert.Equal(expectedPubLP.Date.ToString("yyyyMMddHHmm"), melpq.DTQ.ToString("yyyyMMddHHmm"));
                    Assert.Equal(MdmExternalDataSource.Hes, melpq.RSRC);
                    Assert.Equal(TrnTimeZone.WestEuropeStandardTime, melpq.TMZ);
                    Assert.Equal(expectedPubLP.Samples, GetSamplesString(melpq));
                    break;
                case "PublishCommissioning Ok":
                    var expectedPubCommiss = messageXmlContent.DeserializeXml<CommissioningPublish>();
                    qb.AppendSelectQuery<M_PROCLOG>();
                    mproclog = qb.Search<M_PROCLOG>().Single();
                    Assert.Equal(MdmWorkOrderActivityOutcome.Ok, mproclog.FST);
                    Assert.Equal(MdmWorkOrderPhaseKind.CommissioningInfoReceived, mproclog.PHS);
                    Assert.Equal("NA", mproclog.DKEY);
                    Assert.Equal(expectedPubCommiss.ExecutionTimestamp.ToString("yyyyMMddHHmmss"), mproclog.DTS.ToString("yyyyMMddHHmmss"));
                    Assert.Equal("H", mproclog.SRC);
                    Assert.Equal("M", mproclog.TRG);
                    Assert.True(mproclog.FSTD.IsNullOrEmpty());
                    Assert.Equal(defaultOperatorDescription, mproclog.UCS);

                    var expectedDevData = messageXmlContent.DeserializeXml<CommissioningPublish>();
                    qb.AppendSelectQuery<M_EDED>();
                    meded = qb.Search<M_EDED>().Single();
                    Assert.Equal("REACHST", meded.CODE);
                    Assert.Equal(expectedDevData.MeterSerialNumber, meded.CODMSE);
                    Assert.Equal(ORMConstants.Key6DigitsForUnmappedItems, meded.IDTLT);
                    Assert.Equal(expectedDevData.ExecutionTimestamp.ToString("yyyyMMddHHmmss"), meded.DTA.ToString("yyyyMMddHHmmss"));
                    Assert.Equal(MdmDeviceDataStorageKind.Changes, meded.TSTORE);
                    Assert.Equal(expectedDevData.MessageTimestamp.ToString("yyyyMMddHHmmss"), meded.DTC?.ToString("yyyyMMddHHmmss"));
                    Assert.Equal(MdmExternalDataSource.Hes, meded.RSRC);
                    Assert.Equal(MdmDataSourceKind.Read, meded.TSRC);
                    Assert.Equal(MdmDeviceDataCategory.DeviceDiagnostics, meded.CAT);
                    Assert.StartsWith($"RAG,{expectedDevData.MessageTimestamp.ToString("yyyyMMddHHmmss")},", meded.VAL);
                    Assert.True(meded.UOM.IsNullOrEmpty());
                    break;
                case "PublishCommissioning Failed":
                    qb.AppendSelectQuery<M_PROCLOG>();
                    mproclog = qb.Search<M_PROCLOG>().Single();
                    var expectedFailedPubCommiss = messageXmlContent.DeserializeXml<CommissioningPublish>();
                    Assert.Equal(MdmWorkOrderActivityOutcome.Failed, mproclog.FST);
                    Assert.Contains(expectedFailedPubCommiss.ErrorCode, mproclog.FSTD);
                    Assert.Contains(expectedFailedPubCommiss.ErrorMessage, mproclog.FSTD);
                    Assert.Equal(defaultOperatorDescription, mproclog.UCS);

                    qb.AppendSelectQuery<M_EDED>();
                    var mededs = qb.Search<M_EDED>();
                    Assert.Empty(mededs);
                    break;
                case "PublishCustomerManagementOrder":
                    qb.AppendSelectQuery<M_PROCD>();
                    mprocd = qb.Search<M_PROCD>().Single();
                    Assert.Equal(MdmCommandStatus.Received, mprocd.FST);
                    Assert.Contains("CustomerManagementOrderPublish", mprocd.DATOR);
                    //CustomerManagementOrderPublish publish = messageXmlContent.DeserializeXml<CustomerManagementOrderPublish>();
                    Assert.Equal("SupplyActivation", mprocd.DKEY);
                    Assert.Equal("9b1caeec-0a17-4568-ad2a-21fbb5001c50", mprocd.HESTKT.ToString());
                    break;
                case "LowVoltageNetworkInventoryResponse Success":
                case "LowVoltageNetworkInventoryResponse Failed":
                case "MeterResponse Success":
                case "MeterResponse Failed":
                case "SupplyPointRespose Success":
                case "SupplyPointRespose Failed":
                case "SupplyPointMeterInventoryResponse Success":
                case "SupplyPointMeterInventoryResponse Failed":
                case "OperatorResponse Success":
                case "OperatorResponse Failed":
                case "OperationalUnitResponse Success":
                case "OperationalUnitResponse Failed":
                    qb.AppendSelectQuery<M_PROCD>();
                    mprocd = qb.Search<M_PROCD>().Single();
                    Assert.Equal(MdmCommandStatus.Received, mprocd.FST);
                    break;
                case "PublishReadingOrder":
                    ReadingOrderPublish publishRRO = messageXmlContent.DeserializeXml<ReadingOrderPublish>();
                    var hesTkt = publishRRO.RequestId; // "9b1caeec-0a17-4568-ad2a-21fbb5001c50";
                    qb.AppendSelectQuery<M_EPROCD>();
                    var meprocd = qb.Search<M_EPROCD>().Single();
                    Assert.Equal(hesTkt, meprocd.HESTKT.ToString());
                    Assert.Contains("ReadingOrderPublish", meprocd.DATOR);
                    break;
                case "ReadingOrderResponse Ok":
                    break;
                case "ReadingOrderResponse Failed":
                    qb.AppendSelectQuery<M_PROCD>();
                    mprocd = qb.Search<M_PROCD>().Single();
                    Assert.Equal(MdmCommandStatus.Failed, mprocd.FST);
                    break;
                case "CustomerManagementOrderResponse Ok":
                    qb.AppendSelectQuery<M_PROCD>();
                    mprocd = qb.Search<M_PROCD>().Single();
                    Assert.Equal(MdmCommandStatus.Pending, mprocd.FST);
                    Assert.Contains("StandardXmlHesIntegrationCustomerManagementOrderResponse", mprocd.DATAR);
                    Assert.Contains("CustomerManagementOrderResponse", mprocd.DATAR);
                    break;
                case "CustomerManagementOrderResponse Failed":
                    qb.AppendSelectQuery<M_PROCD>();
                    mprocd = qb.Search<M_PROCD>().Single();
                    Assert.Equal(MdmCommandStatus.Failed, mprocd.FST);
                    break;
                default:
                    Assert.True(false, $"Unexpected test case {testCase}");
                    break;
            }
        }

        private string GetSamplesString(M_ELPQ melpq)
        {
            string result =
             @$"{melpq.H0015}|{melpq.C0015.GetDbValue()}${melpq.H0030}|{melpq.C0030.GetDbValue()}${melpq.H0045}|{melpq.C0045.GetDbValue()}${melpq.H0100}|{melpq.C0100.GetDbValue()}${melpq.H0115}|{melpq.C0115.GetDbValue()}${melpq.H0130}|{melpq.C0130.GetDbValue()}${melpq.H0145}|{melpq.C0145.GetDbValue()}${melpq.H0200}|{melpq.C0200.GetDbValue()}${melpq.H0215}|{melpq.C0215.GetDbValue()}${melpq.H0230}|{melpq.C0230.GetDbValue()}${melpq.H0245}|{melpq.C0245.GetDbValue()}${melpq.H0300}|{melpq.C0300.GetDbValue()}${melpq.H0315}|{melpq.C0315.GetDbValue()}${melpq.H0330}|{melpq.C0330.GetDbValue()}${melpq.H0345}|{melpq.C0345.GetDbValue()}${melpq.H0400}|{melpq.C0400.GetDbValue()}${melpq.H0415}|{melpq.C0415.GetDbValue()}${melpq.H0430}|{melpq.C0430.GetDbValue()}${melpq.H0445}|{melpq.C0445.GetDbValue()}${melpq.H0500}|{melpq.C0500.GetDbValue()}${melpq.H0515}|{melpq.C0515.GetDbValue()}${melpq.H0530}|{melpq.C0530.GetDbValue()}${melpq.H0545}|{melpq.C0545.GetDbValue()}${melpq.H0600}|{melpq.C0600.GetDbValue()}${melpq.H0615}|{melpq.C0615.GetDbValue()}${melpq.H0630}|{melpq.C0630.GetDbValue()}${melpq.H0645}|{melpq.C0645.GetDbValue()}${melpq.H0700}|{melpq.C0700.GetDbValue()}${melpq.H0715}|{melpq.C0715.GetDbValue()}${melpq.H0730}|{melpq.C0730.GetDbValue()}${melpq.H0745}|{melpq.C0745.GetDbValue()}${melpq.H0800}|{melpq.C0800.GetDbValue()}${melpq.H0815}|{melpq.C0815.GetDbValue()}${melpq.H0830}|{melpq.C0830.GetDbValue()}${melpq.H0845}|{melpq.C0845.GetDbValue()}${melpq.H0900}|{melpq.C0900.GetDbValue()}${melpq.H0915}|{melpq.C0915.GetDbValue()}${melpq.H0930}|{melpq.C0930.GetDbValue()}${melpq.H0945}|{melpq.C0945.GetDbValue()}${melpq.H1000}|{melpq.C1000.GetDbValue()}${melpq.H1015}|{melpq.C1015.GetDbValue()}${melpq.H1030}|{melpq.C1030.GetDbValue()}${melpq.H1045}|{melpq.C1045.GetDbValue()}${melpq.H1100}|{melpq.C1100.GetDbValue()}${melpq.H1115}|{melpq.C1115.GetDbValue()}${melpq.H1130}|{melpq.C1130.GetDbValue()}${melpq.H1145}|{melpq.C1145.GetDbValue()}${melpq.H1200}|{melpq.C1200.GetDbValue()}${melpq.H1215}|{melpq.C1215.GetDbValue()}${melpq.H1230}|{melpq.C1230.GetDbValue()}${melpq.H1245}|{melpq.C1245.GetDbValue()}${melpq.H1300}|{melpq.C1300.GetDbValue()}${melpq.H1315}|{melpq.C1315.GetDbValue()}${melpq.H1330}|{melpq.C1330.GetDbValue()}${melpq.H1345}|{melpq.C1345.GetDbValue()}${melpq.H1400}|{melpq.C1400.GetDbValue()}${melpq.H1415}|{melpq.C1415.GetDbValue()}${melpq.H1430}|{melpq.C1430.GetDbValue()}${melpq.H1445}|{melpq.C1445.GetDbValue()}${melpq.H1500}|{melpq.C1500.GetDbValue()}${melpq.H1515}|{melpq.C1515.GetDbValue()}${melpq.H1530}|{melpq.C1530.GetDbValue()}${melpq.H1545}|{melpq.C1545.GetDbValue()}${melpq.H1600}|{melpq.C1600.GetDbValue()}${melpq.H1615}|{melpq.C1615.GetDbValue()}${melpq.H1630}|{melpq.C1630.GetDbValue()}${melpq.H1645}|{melpq.C1645.GetDbValue()}${melpq.H1700}|{melpq.C1700.GetDbValue()}${melpq.H1715}|{melpq.C1715.GetDbValue()}${melpq.H1730}|{melpq.C1730.GetDbValue()}${melpq.H1745}|{melpq.C1745.GetDbValue()}${melpq.H1800}|{melpq.C1800.GetDbValue()}${melpq.H1815}|{melpq.C1815.GetDbValue()}${melpq.H1830}|{melpq.C1830.GetDbValue()}${melpq.H1845}|{melpq.C1845.GetDbValue()}${melpq.H1900}|{melpq.C1900.GetDbValue()}${melpq.H1915}|{melpq.C1915.GetDbValue()}${melpq.H1930}|{melpq.C1930.GetDbValue()}${melpq.H1945}|{melpq.C1945.GetDbValue()}${melpq.H2000}|{melpq.C2000.GetDbValue()}${melpq.H2015}|{melpq.C2015.GetDbValue()}${melpq.H2030}|{melpq.C2030.GetDbValue()}${melpq.H2045}|{melpq.C2045.GetDbValue()}${melpq.H2100}|{melpq.C2100.GetDbValue()}${melpq.H2115}|{melpq.C2115.GetDbValue()}${melpq.H2130}|{melpq.C2130.GetDbValue()}${melpq.H2145}|{melpq.C2145.GetDbValue()}${melpq.H2200}|{melpq.C2200.GetDbValue()}${melpq.H2215}|{melpq.C2215.GetDbValue()}${melpq.H2230}|{melpq.C2230.GetDbValue()}${melpq.H2245}|{melpq.C2245.GetDbValue()}${melpq.H2300}|{melpq.C2300.GetDbValue()}${melpq.H2315}|{melpq.C2315.GetDbValue()}${melpq.H2330}|{melpq.C2330.GetDbValue()}${melpq.H2345}|{melpq.C2345.GetDbValue()}${melpq.H2400}|{melpq.C2400.GetDbValue()}";

            return result;
        }

        private void ClearDiskQueue(string queuePath)
        {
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
            }
        }
    }
}
