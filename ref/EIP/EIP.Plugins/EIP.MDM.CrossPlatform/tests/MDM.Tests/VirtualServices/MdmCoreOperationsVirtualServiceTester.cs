using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class MdmCoreOperationsVirtualServiceTester : MdmNonParallelTester
    {
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task UnmarkTestAsync(CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMdmCoreOperationsVirtualServiceConfiguration(true, false, false, false, false);

            using (var uowEventTrigger = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
            using (var uowWorkOrder = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowEventTrigger))
            using (var uowCommunicationsTraceLogged = DependencyResolverV1.GetCommunicationsTraceLoggedV1UnitOfWork(uowWorkOrder))
            {
                await uowEventTrigger.TransactionalAsync(inTransaction =>
                {
                    CleanUpDbTables(uowEventTrigger, "M_CMD", "M_PROCD", "M_TRIG");

                    M_CMD cmd = new M_CMD();
                    cmd.IDN = "0000";
                    cmd.KCMD = "0000";
                    cmd.DKEY = "0000";
                    cmd.TSRC = Abstractions.MdmCommandSource.Standalone;
                    cmd.FST = Abstractions.MdmCommandStatus.New;
                    cmd.PTAG = "20220101000000000";
                    M_CMDDB.Create(cmd, uowEventTrigger);
                    M_CMDDB.Update(cmd, uowEventTrigger);

                    M_PROCD proc = new M_PROCD();
                    proc.IDN = "0000";
                    proc.KPROC = "0000";
                    proc.DKEY = "0000";
                    proc.PTAG = "20220101000000000";
                    M_PROCDDB.Create(proc, uowEventTrigger);
                    M_PROCDDB.Update(proc, uowEventTrigger);

                    M_TRIG trig = new M_TRIG();
                    trig.IDN = "0000";
                    trig.ID = 0;
                    trig.PTAG = 220100000000000;
                    trig.KSRC = "0000";
                    trig.TSRC = "MSE";
                    trig.TACT = "A";
                    trig.TYPT = "A";
                    trig.DTT = DateTime.Now;
                    trig.FST = Abstractions.MdmEventTriggerStatus.New;
                    M_TRIGDB.BulkInsert(new List<M_TRIG>() { trig }, uowEventTrigger);

                    var qb = uowEventTrigger.CreateQueryBuilder();
                    qb.AddLine("select * from M_PROCD where PTAG IS NULL");
                    AssertTrue(qb.Search<M_PROCD>().Count == 0);

                    qb = uowEventTrigger.CreateQueryBuilder();
                    qb.AddLine("select * from M_TRIG where PTAG IS NULL");
                    AssertTrue(qb.Search<M_TRIG>().Count == 0);

                    qb = uowEventTrigger.CreateQueryBuilder();
                    qb.AddLine("select * from M_CMD where PTAG IS NULL");
                    AssertTrue(qb.Search<M_CMD>().Count == 0);

                    var triggerUowForVS = new EventTriggerV1UnitOfWork(uowEventTrigger);
                    var mock = MockUtils.CreateVirtualServiceMock<MdmCoreOperationsVirtualService
                            , MdmCoreOperationsVirtualServiceConfiguration>(triggerUowForVS, configuration, cancellationToken);
                    var woUow = new WorkOrderV1UnitOfWork(uowWorkOrder);
                    mock.Setup(x => x.BuildWorkOrderV1ServiceV1UnitOfWork()).Returns(woUow);
                    mock.Setup(x => x.BuildEventTriggerV1UnitOfWork()).Returns(triggerUowForVS);
                    var commUow = new CommunicationsTraceLoggedV1UnitOfWork(uowCommunicationsTraceLogged);
                    mock.Setup(x => x.BuildCommunicationsTraceLoggedV1UnitOfWork()).Returns(commUow);
                    mock.Setup(x => x.StartTaskForCommunicationsTraceLoggedCleanUp(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForProcessBufferedCommunicationsTrace(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForReloadPluginConfiguration(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForSendMetaMetrics(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForMetricsExporterRecreate(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForAddZeroToMetrics(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });

                    var virtualService = mock.Object;
                    virtualService.Start();

                    Task.WaitAll(virtualService.ShowVirtualServices);
                    inTransaction.Cancel = true;

                    qb = uowEventTrigger.CreateQueryBuilder();
                    qb.AddLine("select * from M_PROCD where PTAG IS NULL");
                    AssertTrue(qb.Search<M_PROCD>().Count == 1);

                    qb = uowEventTrigger.CreateQueryBuilder();
                    qb.AddLine("select * from M_TRIG where PTAG IS NULL");
                    AssertTrue(qb.Search<M_TRIG>().Count == 1);

                    qb = uowEventTrigger.CreateQueryBuilder();
                    qb.AddLine("select * from M_CMD where PTAG IS NULL");
                    AssertTrue(qb.Search<M_CMD>().Count == 1);

                    return Task.CompletedTask;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ProcessBufferedCommunicationsTraceTestAsync(CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMdmCoreOperationsVirtualServiceConfiguration(false, true, false, false, false);

            using (var uowCommunicationsTraceLogged = DependencyResolverV1.GetCommunicationsTraceLoggedV1UnitOfWork(TestContext))
            using (var uowEventTrigger = DependencyResolverV1.GetEventTriggerV1UnitOfWork(uowCommunicationsTraceLogged))
            using (var uowWorkOrder = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowEventTrigger))
            {
                await uowCommunicationsTraceLogged.TransactionalAsync(inTransaction =>
                {
                    CleanUpDbTables(uowCommunicationsTraceLogged, "M_MDMCOMTRACE");
                    uowCommunicationsTraceLogged.Traces.ForceReloadFromDatabase(uowCommunicationsTraceLogged);

                    var qb = uowCommunicationsTraceLogged.CreateQueryBuilder();

                    qb = uowCommunicationsTraceLogged.CreateQueryBuilder();
                    qb.AddLine("select * from M_MDMCOMTRACE");
                    AssertTrue(qb.Search<M_MDMCOMTRACE>().Count == 0);

                    // parameter
                    var url = "t3://jms_svil.asmterni.it:7003";
                    var queueName = "measures/readings/publishes";
                    var xmlMessage = "<xml>DUMMY XML CONTENT Test#1</xml>";

                    CleanUpDbTables(uowCommunicationsTraceLogged, "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesAllEnabledSettings(uowCommunicationsTraceLogged, MdmConstants.AllHostsId);
                    uowCommunicationsTraceLogged.Traces.ForceReloadFromDatabase(uowCommunicationsTraceLogged);

                    var message = new QueueTextMessageV1()
                    {
                        QueueName = queueName,
                        Value = xmlMessage,
                        Timestamp = DateTime.Now,
                        Address = $"{url}{TrnSeparators.ValuesSeparator}{queueName}",
                    };

                    // Publish and Enqueue
                    // TODO: using Atlantica Service
                    //var svcAtlantica = BuildAtlanticaV1Service(uowCommunicationsTraceLogged);
                    //svcAtlantica.OnPublishEventMessage(message);
                    uowCommunicationsTraceLogged.CommunicationsTraceBuffer.TracePublishQueueReceivedMessage(message, QueueMessageConsumeResult.Consumed, string.Empty, MdmCommunicationsTraceExternalSystem.AtlanticaHes);

                    var uowCommForVS = new CommunicationsTraceLoggedV1UnitOfWork(uowCommunicationsTraceLogged);
                    var mock = MockUtils.CreateVirtualServiceMock<MdmCoreOperationsVirtualService
                            , MdmCoreOperationsVirtualServiceConfiguration>(uowCommForVS, configuration, cancellationToken);
                    var woUow = new WorkOrderV1UnitOfWork(uowWorkOrder);
                    mock.Setup(x => x.BuildWorkOrderV1ServiceV1UnitOfWork()).Returns(woUow);
                    var triggerUow = new EventTriggerV1UnitOfWork(uowEventTrigger);
                    mock.Setup(x => x.BuildEventTriggerV1UnitOfWork()).Returns(triggerUow);
                    mock.Setup(x => x.BuildCommunicationsTraceLoggedV1UnitOfWork()).Returns(uowCommForVS);
                    mock.Setup(x => x.StartTaskForUnmarkForCleanupData(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForCommunicationsTraceLoggedCleanUp(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForAddZeroToMetrics(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });

                    var virtualService = mock.Object;
                    virtualService.Start();

                    Task.WaitAll(virtualService.ShowVirtualServices);
                    inTransaction.Cancel = true;

                    qb = uowCommunicationsTraceLogged.CreateQueryBuilder();
                    qb.AddLine("select * from M_MDMCOMTRACE");
                    AssertTrue(qb.Search<M_MDMCOMTRACE>().Count == 1);

                    return Task.CompletedTask;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TraceBufferCleanUpTestAsync(CancellationToken cancellationToken)
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultMdmCoreOperationsVirtualServiceConfiguration(false, false, true, false, false);

            using (var uowCommunicationsTraceLogged = DependencyResolverV1.GetCommunicationsTraceLoggedV1UnitOfWork(TestContext))
            using (var uowEventTrigger = DependencyResolverV1.GetEventTriggerV1UnitOfWork(uowCommunicationsTraceLogged))
            using (var uowWorkOrder = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowEventTrigger))
            {
                await uowCommunicationsTraceLogged.TransactionalAsync(inTransaction =>
                {
                    CleanUpDbTables(uowCommunicationsTraceLogged, "M_MDMCOMTRACE");

                    var offset = 100;
                    var mdmComTrace = new M_MDMCOMTRACE()
                    {
                        IDN = SampleORM.SampleIDN,
                        DTC = DateTime.Now.AddDays(-offset),
                        EXTS = MdmCommunicationsTraceExternalSystem.AtlanticaHes,
                        TECH = MdmCommunicationsTraceTechnology.Queue,
                        CVAL = "<?xml version =\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\"	tm:CompanyCode=\"0001\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0 CustomerManagementOrderResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:CustomerManagementOrderResponse>",
                        DIR = MdmCommunicationsTraceDirection.Outcoming,
                        FST = MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred,
                        FSTD = string.Empty,
                        CTYP = MdmCommunicationsTraceContentType.CustomerManagementOrder,
                        QTYP = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response,
                        URL = "workorders/customermanagementorders/responses/1.0",
                        ADDR = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        DAT = "Request Header: {mde: MDM Accept: application / json Expect: 100 -continue Host: 172.31.60.54:8081}",
                        UCD = DateTime.Now.AddDays(-offset),
                    };
                    M_MDMCOMTRACEDB.BulkCreate(new List<M_MDMCOMTRACE>() { mdmComTrace }, uowCommunicationsTraceLogged);

                    var qb = uowCommunicationsTraceLogged.CreateQueryBuilder();

                    qb = uowCommunicationsTraceLogged.CreateQueryBuilder();
                    qb.AddLine("select * from M_MDMCOMTRACE");
                    AssertTrue(qb.Search<M_MDMCOMTRACE>().Count == 1);

                    var commUowForVS = new CommunicationsTraceLoggedV1UnitOfWork(uowCommunicationsTraceLogged);
                    var mock = MockUtils.CreateVirtualServiceMock<MdmCoreOperationsVirtualService
                            , MdmCoreOperationsVirtualServiceConfiguration>(commUowForVS, configuration, cancellationToken);
                    var woUow = new WorkOrderV1UnitOfWork(uowWorkOrder);
                    mock.Setup(x => x.BuildWorkOrderV1ServiceV1UnitOfWork()).Returns(woUow);
                    var eventUow = new EventTriggerV1UnitOfWork(uowEventTrigger);
                    mock.Setup(x => x.BuildEventTriggerV1UnitOfWork()).Returns(eventUow);
                    mock.Setup(x => x.BuildCommunicationsTraceLoggedV1UnitOfWork()).Returns(commUowForVS);
                    mock.Setup(x => x.StartTaskForUnmarkForCleanupData(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForProcessBufferedCommunicationsTrace(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForReloadPluginConfiguration(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForSendMetaMetrics(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForMetricsExporterRecreate(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });
                    mock.Setup(x => x.StartTaskForAddZeroToMetrics(It.IsAny<MdmCoreOperationsVirtualServiceConfiguration>())).Callback((MdmCoreOperationsVirtualServiceConfiguration config) => { return; });

                    var virtualService = mock.Object;
                    virtualService.Start();

                    Task.WaitAll(virtualService.ShowVirtualServices);
                    inTransaction.Cancel = true;

                    qb = uowCommunicationsTraceLogged.CreateQueryBuilder();
                    qb.AddLine("select * from M_MDMCOMTRACE");
                    AssertTrue(qb.Search<M_MDMCOMTRACE>().Count == 0);

                    return Task.CompletedTask;
                });
            }
        }
    }
}
