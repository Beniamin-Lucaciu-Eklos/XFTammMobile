using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.JMS;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.TraceLogged
{
    [Collection(NonParallelCollection)]
    public class QueueEnelTwoBeatTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> QueueEnelTwoBeatHesPublishTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Reading, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Reading, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, null, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, null, null, null, null, null };
            yield return new object[] { null, null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Reading, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Other, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Reading, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Reading, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Reading, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.AtlanticaHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Reading, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish };
        }

        [Theory, MemberData(nameof(QueueEnelTwoBeatHesPublishTestData))]
        public async Task EnelTwoBeatQueueReceiverOnPublishEventMessageTest(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType, MdmCommunicationsTraceCommunicationTypeForQueueTechnology? communicationType)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(async inTransaction =>
                {
                    // parameter
                    var url = "t3://jms_svil.asmterni.it:7003";
                    var queueName = "measures/readings/publishes";
                    var xmlMessage = "<xml>DUMMY XML CONTENT Test#1</xml>";

                    CleanUpDbTables(uow, "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType, communicationType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var svcEnelTwoBeat = BuildEnelTwoBeatV1Service(uow);

                    var message = new QueueTextMessageV1()
                    {
                        QueueName = queueName,
                        Value = xmlMessage,
                        Timestamp = DateTime.Now,
                        Address = $"{url}{TrnSeparators.ValuesSeparator}{queueName}",
                    };

                    svcEnelTwoBeat.OnPublishEventMessage(message);

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes && technology == MdmCommunicationsTraceTechnology.Queue && direction == MdmCommunicationsTraceDirection.Incoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed && contentType == MdmCommunicationsTraceContentType.Reading && communicationType == MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].CommunicationType == communicationType);
                        Assert.True(internalCTLoggingItems[0].Address == "measures/readings/publishes");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> QueueEnelTwoBeatRequestTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CustomerManagementOrder, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CustomerManagementOrder, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, null, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, null, null, null, null, null };
            yield return new object[] { null, null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.AtlanticaHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CustomerManagementOrder, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CustomerManagementOrder, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CustomerManagementOrder, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.CustomerManagementOrder, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Other, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CustomerManagementOrder, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish };
        }

        [Theory, MemberData(nameof(QueueEnelTwoBeatRequestTestData))]
        public async Task EnelTwoBeatQueueSenderSendTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType, MdmCommunicationsTraceCommunicationTypeForQueueTechnology? communicationType)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType, communicationType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    /* TODO: is ENEL? */
                    var url = "t3://jms_svil.asmterni.it:7003";
                    /* TODO: is ENEL? */
                    var connectionFactory = "ConnectionFactory";
                    /* TODO: is ENEL? */
                    var queueName = "workorders/customermanagementorders/requests";
                    /* TODO: is ENEL? */
                    var xmlMessage = "<?xml version=\"1.0\" encoding=\"utf-8\"?><CustomerManagementOrderRequest xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:RequestId=\"628ecac3-6c23-4d80-a2c4-7f78968c6bb4\" d1p1:RequestTimestamp=\"2023-10-03T09:00:38\" d1p1:Action=\"Create\" xmlns:d1p1=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0\" xmlns=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0\"><d1p1:Create><d1p1:WorkOrderCode>DeviceReprogramming</d1p1:WorkOrderCode><d1p1:SupplyPointCode>CODUTETEST000</d1p1:SupplyPointCode><d1p1:ExecutionMode>Remote</d1p1:ExecutionMode><d1p1:StartDate>2023-06-21T14:59:15</d1p1:StartDate><d1p1:DueDate>2023-07-06T08:59:15</d1p1:DueDate><d1p1:DeviceReprogramming><d1p1:MeterSerialNumber>03141418</d1p1:MeterSerialNumber><d1p1:DisconnectableSupply>false</d1p1:DisconnectableSupply><d1p1:ReductionFactor>15</d1p1:ReductionFactor><d1p1:SupplyStatus>Activated</d1p1:SupplyStatus><d1p1:BidirectionalSupply>false</d1p1:BidirectionalSupply><d1p1:Powers><d1p1:EngagedPowerT1>0.001</d1p1:EngagedPowerT1><d1p1:EngagedPowerT2>0.001</d1p1:EngagedPowerT2><d1p1:EngagedPowerT3>0.001</d1p1:EngagedPowerT3><d1p1:EngagedPowerT4>0.001</d1p1:EngagedPowerT4><d1p1:EngagedPowerT5>0.001</d1p1:EngagedPowerT5><d1p1:EngagedPowerT6>0.001</d1p1:EngagedPowerT6><d1p1:AvailablePowerT1>0.001</d1p1:AvailablePowerT1><d1p1:AvailablePowerT2>0.001</d1p1:AvailablePowerT2><d1p1:AvailablePowerT3>0.001</d1p1:AvailablePowerT3><d1p1:AvailablePowerT4>0.001</d1p1:AvailablePowerT4><d1p1:AvailablePowerT5>0.001</d1p1:AvailablePowerT5><d1p1:AvailablePowerT6>0.001</d1p1:AvailablePowerT6></d1p1:Powers><d1p1:Tariffs><d1p1:TariffCode>EDYM3FM</d1p1:TariffCode></d1p1:Tariffs><d1p1:PegiCode>ND</d1p1:PegiCode><d1p1:Tsen>1</d1p1:Tsen><d1p1:CalendarCode>it_cal</d1p1:CalendarCode><d1p1:ReadingDay>31</d1p1:ReadingDay><d1p1:ReadingMonth>1</d1p1:ReadingMonth><d1p1:ReadingRecurrence>1</d1p1:ReadingRecurrence><d1p1:SupplyStartDate>2001-01-01T00:00:00</d1p1:SupplyStartDate><d1p1:SupplyEndDate>2099-12-31T00:00:00</d1p1:SupplyEndDate><d1p1:BillingStartDate>2023-06-01T00:00:00</d1p1:BillingStartDate><d1p1:BillingPeriodicity>1</d1p1:BillingPeriodicity><d1p1:DeviceDisplay><d1p1:MessageMode>Visualization</d1p1:MessageMode></d1p1:DeviceDisplay></d1p1:DeviceReprogramming></d1p1:Create></CustomerManagementOrderRequest>";

                    JmsConnectionManagerAx jmsConnectionManager = new JmsConnectionManagerAx(uow.Logger, uow.CommunicationsTraceBuffer, MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes);

                    jmsConnectionManager.AddConnection(SampleORM.SampleIDN, new JmsConnectionInfoAx(jmsConnectionManager.CreateOrGetContext, url, connectionFactory));

                    jmsConnectionManager.Send(SampleORM.SampleIDN, queueName, xmlMessage);

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes && technology == MdmCommunicationsTraceTechnology.Queue && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.CustomerManagementOrder && communicationType == MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].CommunicationType == communicationType);
                        Assert.True(internalCTLoggingItems[0].Address == "workorders/customermanagementorders/requests");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
