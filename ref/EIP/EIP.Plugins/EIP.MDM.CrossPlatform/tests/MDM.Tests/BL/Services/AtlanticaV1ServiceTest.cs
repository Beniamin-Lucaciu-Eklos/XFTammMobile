using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class AtlanticaV1ServiceTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> ParsePublishEvent_Data()
        {
            yield return new object[] { "PublishReading", StandardHesIntegrationConstants.PublishReadingsQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingPublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/readings/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/readings/publishes/1.0 ReadingPublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:Readings>    <tm:Reading      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>      <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>      <tm:Type>Daily</tm:Type>      <tm:Values>210$10$20$30$40$50$60</tm:Values>      <tm:Validity>Valid</tm:Validity>      <tm:Origin>Spontaneous</tm:Origin>    </tm:Reading>    <tm:Reading      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Timestamp>2023-01-01T09:30:15</tm:Timestamp>      <tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity>      <tm:Type>Instantaneous</tm:Type>      <tm:Values>310$10$20$30$40$50$160</tm:Values>      <tm:Validity>Invalid</tm:Validity>    </tm:Reading>  </tm:Readings></tm:ReadingPublish>" };
            yield return new object[] { "LoadProfilePublish", StandardHesIntegrationConstants.PublishLoadProfileQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LoadProfilePublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/measures/loadprofiles/1.0 LoadProfilePublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:LoadProfiles>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    <tm:LoadProfile      tm:SamplingFrequency=\"15\"      tm:SupplyPointCode=\"IT005E00000001\">      <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>      <tm:Date>2023-01-01</tm:Date>      <tm:PhysicalQuantity>ImportedReactiveInductiveEnergy</tm:PhysicalQuantity>      <tm:Samples>110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0$110|0</tm:Samples>    </tm:LoadProfile>    </tm:LoadProfiles></tm:LoadProfilePublish>" };
            yield return new object[] { "PublishCustomerManagementOrder", StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderPublish tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"  xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/publishes/1.0 CustomerManagementOrderPublish-1.0.xsd\">  <tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId>  <tm:Outcome>Success</tm:Outcome>  <tm:WorkOrderInfo>    <tm:WorkOrderCode>Substitution</tm:WorkOrderCode>    <tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode>    <tm:ExternalId>REA-01-01</tm:ExternalId>  </tm:WorkOrderInfo>  <tm:Execution>    <tm:ExecutionMode>WorkForce</tm:ExecutionMode>    <tm:ExecutionTimestamp>2023-01-01T01:12:00</tm:ExecutionTimestamp>    <tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber>    <tm:InstalledMeterType>GISS</tm:InstalledMeterType>    <tm:MeterInstallationDate>2023-01-01T01:08:00</tm:MeterInstallationDate>    <tm:RemovedMeterSerialNumber>14T9M5C0000000001</tm:RemovedMeterSerialNumber>    <tm:MeterRemovalDate>2023-01-01T01:02:00</tm:MeterRemovalDate>    <tm:MeterRemovalCause>Removal cause</tm:MeterRemovalCause>    <tm:Parameters>      <tm:PrimaryElementRatioTransformer>125</tm:PrimaryElementRatioTransformer>      <tm:SecondaryElementRatioTransformer>5</tm:SecondaryElementRatioTransformer>     <tm:DisconnectableSupply>true</tm:DisconnectableSupply>      <tm:ReductionFactor>100</tm:ReductionFactor>      <tm:SupplyStatus>Activated</tm:SupplyStatus>      <tm:BidirectionalSupply>false</tm:BidirectionalSupply>      <tm:Tsen>1</tm:Tsen>      <tm:BillingEndDatePrevious>2023-01-01T00:00:00</tm:BillingEndDatePrevious>      <tm:PLCConcentratorId>1211111</tm:PLCConcentratorId>      <tm:NormalStatusWord>000000000</tm:NormalStatusWord>      <tm:ExtendedStatusWord>100000000</tm:ExtendedStatusWord>      <tm:RemovedMeterNormalStatusWord>000000000</tm:RemovedMeterNormalStatusWord>      <tm:RemovedMeterExtendedStatusWord>11000000000</tm:RemovedMeterExtendedStatusWord>      <tm:HwVersion>1.1.1</tm:HwVersion>      <tm:SwVersion>2.3.4</tm:SwVersion>      <tm:FixedSwVersion>1.4.5</tm:FixedSwVersion>    </tm:Parameters>    <tm:WorkForceInfo>      <tm:OperatorId>24211TG127YUSAYU</tm:OperatorId>      <tm:OperationalUnitId>2144231421</tm:OperationalUnitId>      <tm:AppointmentDate>2023-01-01T11:30:00</tm:AppointmentDate>      <tm:CustomerAttending>true</tm:CustomerAttending>      <tm:OperatorExecutionNotes>Execution Notes</tm:OperatorExecutionNotes>    </tm:WorkForceInfo>    <tm:Measures>      <tm:Readings> <tm:Reading>   <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>   <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>   <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>   <tm:Type>BillingPeriod</tm:Type>   <tm:Values>210$10$20$30$40$50$60</tm:Values>   <tm:Validity>Valid</tm:Validity> </tm:Reading> <tm:Reading>   <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>   <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>   <tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity>   <tm:Type>BillingPeriod</tm:Type>   <tm:Values>210$10$20$30$40$50$60</tm:Values>   <tm:Validity>Valid</tm:Validity> </tm:Reading> <tm:Reading>   <tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber>   <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>   <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>   <tm:Type>BillingPeriod</tm:Type>   <tm:Values>0$0$0$0$0$0$0</tm:Values>   <tm:Validity>Valid</tm:Validity> </tm:Reading> <tm:Reading>   <tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber>   <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>   <tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity>   <tm:Type>BillingPeriod</tm:Type>   <tm:Values>0$0$0$0$0$0$0</tm:Values>   <tm:Validity>Valid</tm:Validity> </tm:Reading>      </tm:Readings>    </tm:Measures>  </tm:Execution></tm:CustomerManagementOrderPublish>" };
            yield return new object[] { "PublishReadingOrder", StandardHesIntegrationConstants.ReadingOrderPublishQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderPublish	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"  xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/publishes/1.0 ReadingOrderPublish-1.0.xsd\">  <tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId>  <tm:Outcome>Success</tm:Outcome>  <tm:ReadingOrderInfo>    <tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode>    <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber>    <tm:ReadingPeriod>LastBillingPeriod</tm:ReadingPeriod>    <tm:ExternalId>REA-01-01</tm:ExternalId>  </tm:ReadingOrderInfo>  <tm:Execution>    <tm:ExecutionMode>Remote</tm:ExecutionMode>    <tm:ExecutionTimestamp>2023-01-01T01:12:00</tm:ExecutionTimestamp>    <tm:Readings>      <tm:Reading>        <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>        <tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity>        <tm:Values>210$10$20$30$40$50$60</tm:Values>        <tm:Validity>Valid</tm:Validity>      </tm:Reading>      <tm:Reading>        <tm:Timestamp>2023-01-01T00:00:00</tm:Timestamp>        <tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity>        <tm:Values>210$10$20$30$40$50$60</tm:Values>        <tm:Validity>Valid</tm:Validity>      </tm:Reading>    </tm:Readings>  </tm:Execution></tm:ReadingOrderPublish>" };
        }

        [Theory, MemberData(nameof(ParsePublishEvent_Data))]
        public void ParsePublishEvent(string testCaseName, string queueName, string xmlMessage)
        {
            using (var uow = new AtlanticaQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                //TODO [METRICS] ParsePublishEvent Atlantica
                MdmMetricsFactoryStub metricsFactory = (MdmMetricsFactoryStub)uow.Context.MetricsFactory;

                uow.Transactional(inTransaction =>
                {
                    var testMetrics = false;
                    if (testCaseName == "LoadProfilePublish")
                    {
                        testMetrics = true;
                        metricsFactory.Settings.ProcessingAndExportEnabled = true;
                        metricsFactory.Settings.EnelMeterLoadProfileInsertedItemsMetricEnabled = true;
                    }
                    else if (testCaseName == "PublishReading")
                    {
                        testMetrics = true;
                        metricsFactory.Settings.ProcessingAndExportEnabled = true;
                        metricsFactory.Settings.EnelMeterReadingInsertedItemsMetricEnabled = true;
                    }
                    else if (testCaseName == "PublishReadingOrder")
                    {
                        testMetrics = true;
                        metricsFactory.Settings.ProcessingAndExportEnabled = false;
                    }

                    if (testMetrics)
                    {
                        metricsFactory.ForceReload();
                    }

                    var svcAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    svcAtlantica.ParsePublish(new QueueTextMessageV1() { QueueName = queueName, Value = xmlMessage });

                    if (testMetrics)
                    {
                        uow.Metrics.ForceFlush();
                    }

                    if (testCaseName == "LoadProfilePublish")
                    {
                        foreach (var metricPoint in metricsFactory.InMemoryExportedItems[0].GetMetricPoints())
                        {
                            Assert.Equal(2, metricPoint.GetSumLong());
                        }
                    }
                    else if (testCaseName == "PublishReading")
                    {
                        foreach (var metricPoint in metricsFactory.InMemoryExportedItems[0].GetMetricPoints())
                        {
                            Assert.Equal(2, metricPoint.GetSumLong());
                        }
                    }
                    else if (testMetrics)
                    {
                        Assert.Empty(metricsFactory.InMemoryExportedItems);
                    }

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        public static IEnumerable<object[]> ParseEnterResponse_Data()
        {
            yield return new object[] { "ReadingOrderResponse Ok", StandardHesIntegrationConstants.ReadingOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"  xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0 ReadingOrderResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Success</tm:Outcome></tm:ReadingOrderResponse>" };
            yield return new object[] { "ReadingOrderResponse Failed", StandardHesIntegrationConstants.ReadingOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"  xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/responses/1.0 ReadingOrderResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>GE01</tm:ErrorCode>  <tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:ReadingOrderResponse>" };
            yield return new object[] { "CustomerManagementOrderResponse Ok", StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"  xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0 CustomerManagementOrderResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Success</tm:Outcome></tm:CustomerManagementOrderResponse>" };
            yield return new object[] { "CustomerManagementOrderResponse Failed", StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"  xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"  xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0 CustomerManagementOrderResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>GE01</tm:ErrorCode>  <tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:CustomerManagementOrderResponse>" };
        }
        [Theory, MemberData(nameof(ParseEnterResponse_Data))]
        public void ParseEnterResponse(string testCaseName, string queueName, string xmlMessage)
        {
            Debug.WriteLine(testCaseName);

            using (var uow = new AtlanticaQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                var hesTkt = "25109001-55e1-421c-b9f8-59786e194f3c";

                uow.Transactional(inTransaction =>
                {
                    var svcAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    string mdmCommandCode = null;

                    switch (queueName)
                    {
                        case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                            mdmCommandCode = MdmCommandCode.TotalizersReading;
                            break;
                        case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                        default:
                            mdmCommandCode = MdmCommandCode.SupplyActivation;
                            break;
                    }

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                    M_PROC m_proc = SampleORM.CreateSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        REQID = "142628"
                    }, uow);

                    SampleORM.CreateSampleM_PROCD(new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        HESTKT = Guid.Parse(hesTkt),
                        DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(mdmCommandCode),
                    }, uow);

                    var commandResponse = svcAtlantica.ParseResponse(new QueueTextMessageV1()
                    {
                        QueueName = queueName,
                        Value = xmlMessage
                    });

                    Assert.True(commandResponse != null);
                    Assert.True(commandResponse.HesTicket.HasValue && commandResponse.HesTicket.Value == Guid.Parse(hesTkt), $"Expected HesTicket {hesTkt}");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        public static IEnumerable<object[]> ParseResponseForOutcomeCommand_Data()
        {
            yield return new object[] { "LowVoltageNetworkInventoryResponse Success", StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0 LowVoltageNetworkInventoryResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Success</tm:Outcome></tm:LowVoltageNetworkInventoryResponse>" };
            yield return new object[] { "LowVoltageNetworkInventoryResponse Failed", StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventoryresponses//1.0 LowVoltageNetworkInventoryResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>GE03</tm:ErrorCode>  <tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:LowVoltageNetworkInventoryResponse>" };
            yield return new object[] { "MeterResponse Success", StandardHesIntegrationConstants.MeterResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:MeterResponse 	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0 MeterResponse-1.0.xsd\">	<tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>	<tm:Outcome>Success</tm:Outcome></tm:MeterResponse>" };
            yield return new object[] { "MeterResponse Failed", StandardHesIntegrationConstants.MeterResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:MeterResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/meters/responses/1.0 MeterResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>GE03</tm:ErrorCode>  <tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:MeterResponse>" };
            yield return new object[] { "SupplyPointRespose Success", StandardHesIntegrationConstants.SupplyPointResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointResponse 	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0 SupplyPointResponse-1.0.xsd\">	<tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>	<tm:Outcome>Success</tm:Outcome></tm:SupplyPointResponse>" };
            yield return new object[] { "SupplyPointRespose Failed", StandardHesIntegrationConstants.SupplyPointResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointResponse 	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/responses/1.0 SupplyPointResponse-1.0.xsd\">	<tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>	<tm:ErrorCode>GE01</tm:ErrorCode>	<tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:SupplyPointResponse>" };
            yield return new object[] { "SupplyPointMeterInventoryResponse Success", StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointMeterInventoryResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0 SupplyPointMeterInventoryResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Success</tm:Outcome></tm:SupplyPointMeterInventoryResponse>" };
            yield return new object[] { "SupplyPointMeterInventoryResponse Failed", StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointMeterInventoryResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/responses/1.0 SupplyPointMeterInventoryResponse-1.0.xsd\">	<tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>	<tm:ErrorCode>GE01</tm:ErrorCode>	<tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:SupplyPointMeterInventoryResponse>" };
            yield return new object[] { "OperatorResponse Success", StandardHesIntegrationConstants.OperatorResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperatorResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0 OperatorResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Success</tm:Outcome></tm:OperatorResponse>" };
            yield return new object[] { "OperatorResponse Failed", StandardHesIntegrationConstants.OperatorResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperatorResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operators/responses/1.0 OperatorResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>GE03</tm:ErrorCode>  <tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:OperatorResponse>" };
            yield return new object[] { "OperationalUnitResponse Success", StandardHesIntegrationConstants.OperationalUnitResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperationalUnitResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0 OperationalUnitResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Success</tm:Outcome></tm:OperationalUnitResponse>" };
            yield return new object[] { "OperationalUnitResponse Failed", StandardHesIntegrationConstants.OperationalUnitResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperationalUnitResponse	tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\"	tm:MessageTimestamp=\"2023-01-01T12:00:00\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/responses/1.0 OperationalUnitResponse-1.0.xsd\">  <tm:RequestId>25109001-55e1-421c-b9f8-59786e194f3c</tm:RequestId>  <tm:Outcome>Failed</tm:Outcome>  <tm:ErrorCode>GE03</tm:ErrorCode>  <tm:ErrorMessage>Item not found</tm:ErrorMessage></tm:OperationalUnitResponse>" };
        }
        [Theory, MemberData(nameof(ParseResponseForOutcomeCommand_Data))]
        public void ParseResponseForOutcomeCommand(string testCaseName, string queueName, string xmlMessage)
        {
            Debug.WriteLine(testCaseName);

            var hesTkt = "25109001-55e1-421c-b9f8-59786e194f3c";

            using (var uow = new AtlanticaQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcAtlantica = BuildAtlanticaV1ServiceInterface(uow);

                    var commandResponse = svcAtlantica.ParseResponse(new QueueTextMessageV1() { QueueName = queueName, Value = xmlMessage });

                    Assert.True(commandResponse != null);

                    switch (queueName)
                    {
                        case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                        case StandardHesIntegrationConstants.MeterResponseQueueName:
                        case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                        case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                        case StandardHesIntegrationConstants.OperatorResponseQueueName:
                        case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                            Assert.Contains(hesTkt, commandResponse.OutcomeContent.Raw);
                            break;
                        default:
                            Assert.Contains(hesTkt, commandResponse.RequestAnswerContent.Raw);
                            break;
                    }

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Theory]
        [InlineData("loadprofiles/publishes,|EnterLpoOutput,|AcquireLPExecution,|", "loadprofiles/publishes", true)]
        [InlineData("loadprofiles/publishes,|readings/publishes,|EnterLpoOutput,|AcquireLPExecution,|", "loadprofiles/publishes", true)]
        [InlineData("EnterLpoInput,1|EnterLpoOutput,|AcquireLPExecution,|EnterGisDataInput,|EnterGisDataOutput,", "OtherQueue", false)]
        public void IsQueueEnabled(string queueSettings, string queue, bool expected)
        {
            AssertTrue(AtlanticaV1Service.IsQueueEnabled(queue, queueSettings) == expected);
        }

        [Theory(DisplayName = "PublishCommissioning_Ok, PublishCommissioning_Failed")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CommissioningPublish	tm:MessageId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\"	tm:MessageTimestamp=\"2019-08-19T08:46:30\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0 CommissioningPublish-1.0.xsd\">  <tm:Outcome>Success</tm:Outcome>  <tm:CommissioningTimestamp>2019-08-19T08:46:30</tm:CommissioningTimestamp>  <tm:SupplyPointCode>00007E06004135</tm:SupplyPointCode>  <tm:MeterSerialNumber>08I4E5Q2104204952</tm:MeterSerialNumber>  <tm:MeterStatus>Reachable</tm:MeterStatus>  <tm:ExecutionTimestamp>2019-08-19T08:46:30</tm:ExecutionTimestamp>  <tm:LinePhase>R</tm:LinePhase>  <tm:InvertedPhase>true</tm:InvertedPhase>  <tm:Source>PLC</tm:Source></tm:CommissioningPublish>")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CommissioningPublish	tm:MessageId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\"	tm:MessageTimestamp=\"2019-08-19T08:46:30\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"	xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/commissioning/publishes/1.0 CommissioningPublish-1.0.xsd\">  <tm:Outcome>Failed</tm:Outcome>  <tm:CommissioningTimestamp>2019-08-19T08:46:30</tm:CommissioningTimestamp>  <tm:SupplyPointCode>00007E06004135</tm:SupplyPointCode>  <tm:MeterSerialNumber>08I4E5Q2104204952</tm:MeterSerialNumber>  <tm:MeterStatus>Reachable</tm:MeterStatus>  <tm:LinePhase>R</tm:LinePhase>  <tm:InvertedPhase>true</tm:InvertedPhase>  <tm:Source>PLC</tm:Source>  <tm:ErrorCode>ERX1</tm:ErrorCode>  <tm:ErrorMessage>Generic error on Publish Commissioning</tm:ErrorMessage></tm:CommissioningPublish>")]
        public void ParsePublishCommissioning(string xmlMessage)
        {
            using (var uow = new AtlanticaQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcHes = BuildAtlanticaV1ServiceInterface(uow);

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                    M_PROC m_proc = SampleORM.CreateSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        REQID = "6548987"
                    }, uow);

                    SampleORM.CreateSampleM_PROCD(new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        HESTKT = Guid.Parse("10f3edca-d77c-47e5-aea9-9bb9cf7a540c"),
                        DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(MdmCommandCode.AddDeviceToHes),
                    }, uow);

                    svcHes.ParsePublish(new QueueTextMessageV1() { QueueName = StandardHesIntegrationConstants.PublishCommissioningQueueName, Value = xmlMessage });

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }
    }
}
