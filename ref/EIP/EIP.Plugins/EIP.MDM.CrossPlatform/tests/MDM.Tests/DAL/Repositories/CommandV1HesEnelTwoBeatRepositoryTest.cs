using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.JMS;
using Terranova.EIP.Plugin.MDM.DAL.JMS.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using WebLogic.Messaging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    //TODO [CR][TWOBEAT AXE]
    public class CommandV1HesEnelTwoBeatRepositoryTest : MdmNonParallelTester
    {
        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "IT005E00053283", "08T9M5C2416604029", MdmWorkOrderCode.AccountTransfer)]
        public void CommandV1HesEnelTwoBeatRepository_CMO_EnterRequestAndResponse(string companyInternalId, string supplyPointCode, string meterSerialNumber, string workOrderCode)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    string requestQueue = JMSEnelTwoBeatContants.EnterCmoRequestQueueName;
                    string responseQueue = JMSEnelTwoBeatContants.EnterCmoResponseQueueName;

                    switch (workOrderCode)
                    {
                        case MdmWorkOrderCode.ContractDataVariations:
                            var vdc = SampleEnelTwoBeat.BuildWorkOrder_ContractDataVariationsElectric();
                            jsonRawContent = vdc.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.AccountTransfer:
                            var vol = SampleEnelTwoBeat.BuildWorkOrder_AccountTransferElectric();
                            jsonRawContent = vol.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.DeviceReprogramming:
                            var rip = SampleEnelTwoBeat.BuildWorkOrder_DeviceReprogrammingElectric_Generic(uow.Context);
                            jsonRawContent = rip.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyActivation:
                            var att = SampleEnelTwoBeat.BuildWorkOrder_SupplyActivationElectric();
                            jsonRawContent = att.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyDisconnection:
                            var dis = SampleEnelTwoBeat.BuildWorkOrder_SupplyDisconnectionElectric();
                            jsonRawContent = dis.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyReductionForArrearage:
                            var rpm = SampleEnelTwoBeat.BuildWorkOrder_SupplyReductionForArrearageElectric();
                            jsonRawContent = rpm.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                            var dpm = SampleEnelTwoBeat.BuildWorkOrder_SupplyDisconnectionForArrearageElectric();
                            jsonRawContent = dpm.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyActivationPostArrearage:
                            var apm = SampleEnelTwoBeat.BuildWorkOrder_SupplyActivationPostArrearageElectric();
                            jsonRawContent = apm.SerializeAsJson(uow.Context);
                            break;
                        default:
                            Assert.True(false, $"MdmWorkOrderCode {workOrderCode} cannot be tested yet!");
                            break;
                    }

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CMO_EnterRequestAndResponse: parsing JSON for \"{workOrderCode}\": {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(supplyPointCode, meterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, workOrderCode, workOrderCode, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    jmsConnectionManager.Send(sampleCompany.InternalId, requestQueue, command.RequestContent.Raw);
                    
                    Assert.False(command.Status == MdmCommandStatus.Failed, "Request could not be delivered to Hes");

                    int responseQueueSearchAttempts = 1;

                    while (responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, responseQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            responseQueueSearchAttempts++;
                            continue;
                        }

                        InternalCommandV1 resp = repoXml.ParseEnterResponse(responseQueue, msg.Text).FirstOrDefault();

                        if (resp != null && resp.HesTicket.Equals(command.HesTicket))
                        {
                            uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CMO_EnterRequestAndResponse: received Xml response with CorrelationId: {msg.JMSCorrelationID}:{Environment.NewLine}{msg.Text}");

                            break;
                        }
                    }

                    Assert.True(responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS, $"No Response has been received from Hes after {SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT * responseQueueSearchAttempts} seconds");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "43a3a52e-e5e0-40c2-92f2-a7e1912940dc")]
        public void CommandV1HesEnelTwoBeatRepository_CMO_SearchForAcquire(string companyInternalId, string requestId)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    string publishQueue = JMSEnelTwoBeatContants.EnterCmoResponseQueueName;

                    int publishQueueSearchAttempts = 1;

                    while (publishQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, publishQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            publishQueueSearchAttempts++;
                            continue;
                        }

                        uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CMO_SearchForAcquire: received from {publishQueue}: {msg.Text}");

                        InternalCommandV1 publish = repoXml.ParsePublishCmoForInternalCommands(msg.Text).FirstOrDefault();

                        if (publish != null && publish.WorkOrder.RequestId == requestId)
                        {
                            uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CMO_SearchForAcquire: received Xml publish with CorrelationId: {msg.JMSCorrelationID}:{Environment.NewLine}{msg.Text}");

                            break;
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "IT250E32462302", "04E1E5A2111283676")]
        public void CommandV1HesEnelTwoBeatRepository_EnterRequest_Meter_Install(string companyInternalId, string supplyPointCode, string meterSerialNumber)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    string requestQueue = JMSEnelTwoBeatContants.EnterMeterRequestQueueName;
                    string responseQueue = JMSEnelTwoBeatContants.EnterMeterResponseQueueName;

                    AddDeviceToHesElectricCommandContentExtendedV1 insReq = new AddDeviceToHesElectricCommandContentExtendedV1()
                    {
                        DeviceSerialNumber = meterSerialNumber,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        TariffCode = TariffCode.EDYM3FM.ToString(),
                        CalendarCode = SampleEnelTwoBeat.DefaultCalendarCode,
                    };

                    string insReqJson = insReq.SerializeAsJson(uow.Context);

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(supplyPointCode, meterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.Installation, MdmCommandCode.AddDeviceToHes, insReqJson);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    jmsConnectionManager.Send(sampleCompany.InternalId, requestQueue, command.RequestContent.Raw);

                    Assert.False(command.Status == MdmCommandStatus.Failed, "Request could not be delivered to Hes");

                    int responseQueueSearchAttempts = 1;

                    while (responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, responseQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            responseQueueSearchAttempts++;
                            continue;
                        }

                        InternalCommandV1 resp = repoXml.ParseEnterResponse(responseQueue, msg.Text).FirstOrDefault();

                        if (resp != null && resp.HesTicket.Equals(command.HesTicket))
                            break;
                    }

                    Assert.True(responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS, $"No Response has been received from Hes after {SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT * responseQueueSearchAttempts} seconds");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "IT250E32462302", "04E1E5A2111283676")]
        public void CommandV1HesEnelTwoBeatRepository_EnterRequest_Meter_Update(string companyInternalId, string supplyPointCode, string meterSerialNumber)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    string requestQueue = JMSEnelTwoBeatContants.EnterMeterRequestQueueName;
                    string responseQueue = JMSEnelTwoBeatContants.EnterMeterResponseQueueName;

                    UpdateDeviceToHesElectricCommandContentExtendedV1 updReq = new UpdateDeviceToHesElectricCommandContentExtendedV1()
                    {
                        StatusWord = "0000001100100000",
                        ExtendedStatusWord = "0000000000000010",
                        HwVersion = "S17213",
                        SwVersion = "37",
                        DisconnectableSupply = true,
                        BidirectionalSupply = true,
                        ReadingDay = 31,
                        ReadingMonth = 1,
                        ReadingRecurrence = 1,
                        TariffCode = TariffCode.EDYM3FM.ToString(),
                        CalendarCode = SampleEnelTwoBeat.DefaultCalendarCode,
                    };

                    string updReqJson = updReq.SerializeAsJson(uow.Context);

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(supplyPointCode, meterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.AccountTransfer, MdmCommandCode.UpdateDeviceToHes, updReqJson);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    jmsConnectionManager.Send(sampleCompany.InternalId, requestQueue, command.RequestContent.Raw);

                    Assert.False(command.Status == MdmCommandStatus.Failed, "Request could not be delivered to Hes");

                    int responseQueueSearchAttempts = 1;

                    while (responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, responseQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            responseQueueSearchAttempts++;
                            continue;
                        }

                        InternalCommandV1 resp = repoXml.ParseEnterResponse(responseQueue, msg.Text).FirstOrDefault();

                        if (resp != null && resp.HesTicket.Equals(command.HesTicket))
                            break;
                    }

                    Assert.True(responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS, $"No Response has been received from Hes after {SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT * responseQueueSearchAttempts} seconds");

                    inTransaction.Cancel = true;
                });
            }
        }

        /*
            rif: "I: Edyna - Deploy CMO ed LP in UAT" of 17/07/2019 10:51

            su questi CE si possono testare RRO e LoadProfile, non CMO
            IT005E00053283	08T9M5C2416604029
            IT005E00143204	08T9M5C2416604050
            IT005E00027718	10T4E5A7414279290
            IT005E00053283P	11T9M5C2416610156
            IT250E60008358	14T9M5C2416612652
        */
        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "IT005E00053283", "08T9M5C2416604029")]
        public void CommandV1HesEnelTwoBeatRepository_RRO_EnterRequestAndResponse(string companyInternalId, string supplyPointCode, string meterSerialNumber)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    string requestQueue = JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName;
                    string responseQueue = JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName;

                    var dataReading = SampleEnelTwoBeat.BuildWorkOrder_DataReading(MdmDataReadingCode.Totalizers, DateTime.Now.AddDays(-10), DateTime.Now.AddDays(10));
                    jsonRawContent = dataReading.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_RRO_EnterRequestAndResponse: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(supplyPointCode, meterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.DataReading, MdmCommandCode.TotalizersReading, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    jmsConnectionManager.Send(sampleCompany.InternalId, requestQueue, command.RequestContent.Raw);

                    Assert.False(command.Status == MdmCommandStatus.Failed, "Request could not be delivered to Hes");

                    int responseQueueSearchAttempts = 3;

                    while (responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, responseQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            responseQueueSearchAttempts++;
                            continue;
                        }

                        uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_RRO_EnterRequestAndResponse: received from {responseQueue}: {msg.Text}");

                        InternalCommandV1 resp = repoXml.ParseEnterResponse(responseQueue, msg.Text).FirstOrDefault();

                        if (resp != null && resp.HesTicket == command.HesTicket)
                        {
                            uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_RRO_EnterRequestAndResponse: received Xml response with CorrelationId: {msg.JMSCorrelationID}:{Environment.NewLine}{msg.Text}");

                            break;
                        }
                    }

                    Assert.True(responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS, $"No Response has been received from Hes after {SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT * responseQueueSearchAttempts} seconds");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "43a3a52e-e5e0-40c2-92f2-a7e1912940dc")]
        public void CommandV1HesEnelTwoBeatRepository_RRO_SearchForAcquire(string companyInternalId, string requestId)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    int publishQueueSearchAttempts = 1;

                    string publishQueue = JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName;

                    while (publishQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, publishQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            publishQueueSearchAttempts++;
                            continue;
                        }

                        uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_RRO_SearchForAcquire: received from {publishQueue}: {msg.Text}");

                        InternalReadingRawDataV1 publishRro = repoXml.ParsePublishRroForReadings(msg.Text).FirstOrDefault();

                        if (publishRro != null && publishRro.Id == requestId)
                        {
                            uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_RRO_SearchForAcquire: received Xml publish with CorrelationId: {msg.JMSCorrelationID}:{Environment.NewLine}{msg.Text}");
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "IT005E00053283P", "11T9M5C2416610156")]
        public void CommandV1HesEnelTwoBeatRepository_LoadProfile_EnterRequestAndResponse(string companyInternalId, string supplyPointCode, string meterSerialNumber)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    var jsonRawContent = new MeasurementReprogrammingElectricCommandContentV1()
                    {
                        Kind = new List<MdmMeasurementReprogrammingKind>() { MdmMeasurementReprogrammingKind.LoadProfile },
                        LoadProfileReprogramming = SampleEnelTwoBeat.BuildWorkOrder_LoadProfileReprogramming(DateTime.Now.AddDays(-10), null)
                    }.SerializeAsJson(uow.Context);

                    string requestQueue = JMSEnelTwoBeatContants.EnterLpRequestQueueName;
                    string responseQueue = JMSEnelTwoBeatContants.EnterLpResponseQueueName;

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_LoadProfile_EnterRequestAndResponse: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 request = SampleEnelTwoBeat.BuildInternalCommandHes(supplyPointCode, meterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.HesUpdate, MdmCommandCode.MeasurementReprogramming, jsonRawContent);

                    // ref: "RE: Load Profiles: nessun messaggio su jms/foreign/EnterLpoOutputQueue" of 24/07/2019 12:14
                    // "Puoi continuare i test inserendo nel campo requestListIdentifier solo valori numerici."
                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(request, null);

                    jmsConnectionManager.Send(sampleCompany.InternalId, requestQueue, queueCommand.Command.RequestContent.Raw);

                    Assert.False(queueCommand.Command.Status == MdmCommandStatus.Failed, "Request could not be delivered to Hes");

                    int responseQueueSearchAttempts = 1;

                    while (responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, responseQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            responseQueueSearchAttempts++;
                            continue;
                        }

                        uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_LoadProfile_EnterRequestAndResponse: received from {responseQueue}: {msg.Text}");

                        InternalCommandV1 resp = repoXml.ParseEnterResponse(responseQueue, msg.Text).FirstOrDefault();

                        if (resp != null && resp.HesTicket.Equals(queueCommand.Command.HesTicket))
                        {
                            uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_LoadProfile_EnterRequestAndResponse: received Xml response with CorrelationId: {msg.JMSCorrelationID}:{Environment.NewLine}{msg.Text}");

                            break;
                        }
                    }

                    Assert.True(responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS, $"No Response has been received from Hes after {SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT * responseQueueSearchAttempts} seconds");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("00D4", "43a3a52e-e5e0-40c2-92f2-a7e1912940dc")]
        public void CommandV1HesEnelTwoBeatRepository_LoadProfile_SearchForAcquire(string companyInternalId, string requestId)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    int publishQueueSearchAttempts = 1;

                    string publishQueue = JMSEnelTwoBeatContants.PublishLpEventQueueName;

                    while (publishQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, publishQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            publishQueueSearchAttempts++;
                            continue;
                        }

                        uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_LoadProfile_SearchForAcquire: received from {publishQueue}: {msg.Text}");

                        InternalQuarterHourLoadProfileRawDataV1 publishLp = repoXml.ParsePublishLoadProfile(msg.Text).FirstOrDefault();

                        if (publishLp != null && publishLp.ExternalId == requestId)
                        {
                            uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_LoadProfile_SearchForAcquire: received Xml publish with CorrelationId: {msg.JMSCorrelationID}:{Environment.NewLine}{msg.Text}");

                            break;
                        }
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_OK\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_OK\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-30T22:00:00Z\" d1p1:startDate=\"2019-09-01T11:00:00Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)]
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RR01_missing_supplyPointId\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RR01_missing_supplyPointId\" d1p1:itemId=\"0\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-25T22:00:00Z\" d1p1:startDate=\"2019-09-11T11:00:00Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)] // No response was received!
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RR01_wrong_supplyPointId\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RR01_wrong_supplyPointId\" d1p1:supplyPointId=\"IT005E00143204IT005E00143204IT005E00143204\" d1p1:itemId=\"0\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-25T22:00:00Z\" d1p1:startDate=\"2019-09-11T11:00:00Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)] // No response was received!
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RR01_wrong_meterSerialNumber\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RR01_wrong_meterSerialNumber\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:itemId=\"0\" d1p1:meterSerialNumber=\"08T9M5C241660405008T9M5C241660405008T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-25T22:00:00Z\" d1p1:startDate=\"2019-09-11T11:00:00Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)] // Response received, but RR04 !!!
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RR01_missing_meterSerialNumber\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RR01_missing_meterSerialNumber\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:itemId=\"0\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-25T22:00:00Z\" d1p1:startDate=\"2019-09-11T11:00:00Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)] // No response was received!
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RR02_duplicated\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RR02_duplicated\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:itemId=\"0\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-25T22:00:00Z\" d1p1:startDate=\"2019-09-11T11:00:00Z\"/> <d1p1:enterRroRequest d1p1:requestId=\"test_RR02_duplicated\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:itemId=\"0\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-25T22:00:00Z\" d1p1:startDate=\"2019-09-11T11:00:00Z\"/></enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)]
        [InlineData("0001", JMSEnelTwoBeatContants.EnterLpRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterLpRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"test_Lp_RM00_3\" xmlns:d1p1=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" xmlns=\"http://twobeat.enel.com/enterloadprofile/types/1.0\">\t<d1p1:enterLpRequest d1p1:requestId=\"test_Lp_RM00_3\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00053283P\" d1p1:startDate=\"1024-01-12T22:00:00Z\" d1p1:endDate=\"1024-02-17T22:00:00Z\"><d1p1:energyType d1p1:type=\"A1\" /></d1p1:enterLpRequest></enterLpRequestList>", JMSEnelTwoBeatContants.EnterLpResponseQueueName)]
        [InlineData("0001", JMSEnelTwoBeatContants.EnterLpRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterLpRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"test_Lp_RM00_4\" xmlns:d1p1=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" xmlns=\"http://twobeat.enel.com/enterloadprofile/types/1.0\">\t<d1p1:enterLpRequest d1p1:requestId=\"test_Lp_RM00_4\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00053283P\" d1p1:startDate=\"3050-01-12T22:00:00Z\" d1p1:endDate=\"1024-02-17T22:00:00Z\"><d1p1:energyType d1p1:type=\"A1\" /></d1p1:enterLpRequest></enterLpRequestList>", JMSEnelTwoBeatContants.EnterLpResponseQueueName)]
        [InlineData("0001", JMSEnelTwoBeatContants.EnterLpRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterLpRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"test_Lp_RM00_1\" xmlns:d1p1=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" xmlns=\"http://twobeat.enel.com/enterloadprofile/types/1.0\">\t<d1p1:enterLpRequest d1p1:requestId=\"test_Lp_RM00_1\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00053283P\" d1p1:startDate=\"2019-09-30T22:00:00Z\" d1p1:endDate=\"2019-02-01T22:00:00Z\"><d1p1:energyType d1p1:type=\"A1\" /></d1p1:enterLpRequest></enterLpRequestList>", JMSEnelTwoBeatContants.EnterLpResponseQueueName)] // Received Ok, expected error
        [InlineData("0001", JMSEnelTwoBeatContants.EnterLpRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterLpRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"test_Lp_RM12_1\" xmlns:d1p1=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" xmlns=\"http://twobeat.enel.com/enterloadprofile/types/1.0\">\t<d1p1:enterLpRequest d1p1:requestId=\"test_Lp_RM12_1\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"GZ005E00053283P\" d1p1:startDate=\"2019-09-30T22:00:00Z\" d1p1:endDate=\"2019-02-01T22:00:00Z\"><d1p1:energyType d1p1:type=\"A1\" /></d1p1:enterLpRequest></enterLpRequestList>", JMSEnelTwoBeatContants.EnterLpResponseQueueName)] // Received response: <?xml version="1.0" encoding="UTF-8" standalone="yes"?><ns2:enterLpResponseList xmlns:ns2="http://twobeat.enel.com/enterloadprofile/types/1.0" ns2:requestListIdentifier="test_Lp_RM12_1" ns2:responseStatus="OK" ns2:informationAboutTheError=""><ns2:enterLpResponse ns2:replyId="0" ns2:itemId="0" ns2:result="FAILED" ns2:errorCode="RM12" ns2:errorReason="Supply Point unknown or not managed by Two Beat"/></ns2:enterLpResponseList>
        [InlineData("0001", JMSEnelTwoBeatContants.EnterLpRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterLpRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"test_Lp_RM97_1\" xmlns:d1p1=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" xmlns=\"http://twobeat.enel.com/enterloadprofile/types/1.0\">\t<d1p1:enterLpRequest d1p1:requestId=\"test_Lp_RM97_1\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00053283P\" d1p1:startDate=\"2019-09-30T22:00:00Z\" d1p1:endDate=\"2019-02-01T22:00:00Z\"><d1p1:energyType d1p1:type=\"A1\" d1p1:company=\"TerranovaSoftware\"/></d1p1:enterLpRequest></enterLpRequestList>", JMSEnelTwoBeatContants.EnterLpResponseQueueName)] // No response was received!
        [InlineData("0001", JMSEnelTwoBeatContants.EnterLpRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterLpRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"test_Lp_RM00_2\" xmlns:d1p1=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" xmlns=\"http://twobeat.enel.com/enterloadprofile/types/1.0\">\t<d1p1:enterLpRequest d1p1:requestId=\"test_Lp_RM00_2\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00053283P\" d1p1:startDate=\"2019-09-01T22:00:00Z\" d1p1:endDate=\"2019-09-10T22:00:00Z\"><d1p1:energyType d1p1:type=\"XXX\"/></d1p1:enterLpRequest></enterLpRequestList>", JMSEnelTwoBeatContants.EnterLpResponseQueueName)] // No response was received!
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RRO_ReadingType1_1\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RRO_ReadingType1_1\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"1\" d1p1:endDate=\"2019-08-15T22:00:00Z\" d1p1:startDate=\"2019-09-10T11:00:00Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)]
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RRO_ReadingTypeC_1\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RRO_ReadingTypeC_2\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-24T12:00:01Z\" d1p1:startDate=\"2019-09-24T12:00:00Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)]
        [InlineData("0001", JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?>  <enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"test_RRO_ReadingTypeC_3\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"test_RRO_ReadingTypeC_3\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT005E00143204\" d1p1:meterSerialNumber=\"08T9M5C2416604050\" d1p1:readingPeriod=\"C\" d1p1:endDate=\"2019-09-24T23:59:59Z\" d1p1:startDate=\"2019-09-25T00:00:01Z\"/> </enterRroRequestList>", JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName)]
        public void CommandV1HesEnelTwoBeatRepository_CustomXml_EnterRequestAndResponse(string companyInternalId, string requestQueue, string xmlMessage, string responseQueue)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    jmsConnectionManager.Send(sampleCompany.InternalId, requestQueue, xmlMessage);

                    int responseQueueSearchAttempts = 1;

                    while (responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, responseQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            responseQueueSearchAttempts++;
                            continue;
                        }

                        uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CustomXml_EnterRequestAndResponse: received from {responseQueue}: {msg.Text}");

                        break;
                    }

                    if (responseQueueSearchAttempts >= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        uow.Logger.WriteWarning($"No Response has been received from Hes after {SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT * responseQueueSearchAttempts} seconds");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }


        //TODO: [CR] [TESTCASE]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", MdmDataReadingCode.Totalizers, MdmDataReadingFilterMode.Billing, null, null, null, MdmDataReadingBillingPeriod.Last, MdmElectricReadingSign.Input, null, TestName = "BEAT_Xml_RRO_Validation: Totalizers with Billing Criteria")]
        [Theory]
        [ClassData(typeof(EnterRroRequestTheoryData))]
        public void CommandV1HesEnelTwoBeatRepository_RRO_EnterRequest(EnterRroRequestSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    WorkOrderDataReadingElectricContentV1 dre = new WorkOrderDataReadingElectricContentV1()
                    {
                        Code = sampleData.Code,
                        Criteria = sampleData.Criteria,
                        FromPeriod = sampleData.FromPeriod,
                        ToPeriod = sampleData.ToPeriod,
                        Day = sampleData.Day,
                        BillingPeriod = sampleData.BillingPeriod,
                        Sign = sampleData.Sign,
                        NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                    };
                    jsonRawContent = dre.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_RRO_EnterRequest: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.SupplyPointCode, sampleData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.DataReading, MdmCommandCode.TotalizersReading, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    Assert.True(command.Status == MdmCommandStatus.New, "Request could not be delivered to Hes");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [ClassData(typeof(EnterCmoRequestTheoryData))]
        public void CommandV1HesEnelTwoBeatRepository_CMO_EnterRequest(EnterCmoRequestSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    switch (sampleData.WorkOrderCode)
                    {
                        case MdmWorkOrderCode.ContractDataVariations:
                            var vdc = new WorkOrderContractDataVariationsElectricContentV1()
                            {
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                CalendarCode = sampleData.CalendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                            };
                            jsonRawContent = vdc.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.AccountTransfer:
                            var vol = new WorkOrderAccountTransferElectricContentV1()
                            {
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                            };
                            jsonRawContent = vol.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.DeviceReprogramming:
                            switch (sampleData.CommandCode)
                            {
                                case MdmCommandCode.DeviceDisplayReprogramming:
                                    var rcd = new DeviceDisplayReprogrammingElectricCommandContentExtendedV1()
                                    {
                                        CompanyCode = sampleData.CompanyInternalId,
                                        PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                        SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                        EngagedPowerT1 = sampleData.EngagedPowerT1,
                                        EngagedPowerT2 = sampleData.EngagedPowerT2,
                                        EngagedPowerT3 = sampleData.EngagedPowerT3,
                                        EngagedPowerT4 = sampleData.EngagedPowerT4,
                                        EngagedPowerT5 = sampleData.EngagedPowerT5,
                                        EngagedPowerT6 = sampleData.EngagedPowerT6,
                                        AvailablePowerT1 = sampleData.AvailablePowerT1,
                                        AvailablePowerT2 = sampleData.AvailablePowerT2,
                                        AvailablePowerT3 = sampleData.AvailablePowerT3,
                                        AvailablePowerT4 = sampleData.AvailablePowerT4,
                                        AvailablePowerT5 = sampleData.AvailablePowerT5,
                                        AvailablePowerT6 = sampleData.AvailablePowerT6,
                                        MaximumProducedPower = sampleData.MaximumProducedPower,
                                        DisconnectableSupply = sampleData.DisconnectableSupply,
                                        TariffCode = sampleData.TariffCode,
                                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                        CalendarCode = sampleData.CalendarCode,
                                        ReadingDay = sampleData.ReadingDay,
                                        ReadingMonth = sampleData.ReadingMonth,
                                        ReadingRecurrence = sampleData.ReadingRecurrence,
                                        BidirectionalSupply = sampleData.BidirectionalSupply,
                                        ReductionFactor = sampleData.ReductionFactor,
                                        SupplyStatus = sampleData.SupplyStatus,
                                        //NumberOfTokenValidityDays = sampleData.numberOfTokenValidityDays,
                                        DeviceDisplayLanguage = sampleData.DeviceDisplayLanguage,
                                        DeviceDisplayCode = sampleData.DeviceDisplayCode,
                                    };
                                    jsonRawContent = rcd.SerializeAsJson(uow.Context);
                                    break;

                                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                                    var rcl = new DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1()
                                    {
                                        CompanyCode = sampleData.CompanyInternalId,
                                        PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                        SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                        EngagedPowerT1 = sampleData.EngagedPowerT1,
                                        EngagedPowerT2 = sampleData.EngagedPowerT2,
                                        EngagedPowerT3 = sampleData.EngagedPowerT3,
                                        EngagedPowerT4 = sampleData.EngagedPowerT4,
                                        EngagedPowerT5 = sampleData.EngagedPowerT5,
                                        EngagedPowerT6 = sampleData.EngagedPowerT6,
                                        AvailablePowerT1 = sampleData.AvailablePowerT1,
                                        AvailablePowerT2 = sampleData.AvailablePowerT2,
                                        AvailablePowerT3 = sampleData.AvailablePowerT3,
                                        AvailablePowerT4 = sampleData.AvailablePowerT4,
                                        AvailablePowerT5 = sampleData.AvailablePowerT5,
                                        AvailablePowerT6 = sampleData.AvailablePowerT6,
                                        MaximumProducedPower = sampleData.MaximumProducedPower,
                                        DisconnectableSupply = sampleData.DisconnectableSupply,
                                        TariffCode = sampleData.TariffCode,
                                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                        CalendarCode = sampleData.CalendarCode,
                                        ReadingDay = sampleData.ReadingDay,
                                        ReadingMonth = sampleData.ReadingMonth,
                                        ReadingRecurrence = sampleData.ReadingRecurrence,
                                        BidirectionalSupply = sampleData.BidirectionalSupply,
                                        ReductionFactor = sampleData.ReductionFactor,
                                        SupplyStatus = sampleData.SupplyStatus,
                                        //NumberOfTokenValidityDays = sampleData.numberOfTokenValidityDays,
                                        DeviceDisplayLanguage = sampleData.DeviceDisplayLanguage,
                                    };
                                    jsonRawContent = rcl.SerializeAsJson(uow.Context);
                                    break;

                                case MdmCommandCode.DeviceReprogramming:
                                default:
                                    DeviceReprogrammingElectricCommandContentV1 cmd = new DeviceReprogrammingElectricCommandContentV1()
                                    {
                                        PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                        SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                        EngagedPowerT1 = sampleData.EngagedPowerT1,
                                        EngagedPowerT2 = sampleData.EngagedPowerT2,
                                        EngagedPowerT3 = sampleData.EngagedPowerT3,
                                        EngagedPowerT4 = sampleData.EngagedPowerT4,
                                        EngagedPowerT5 = sampleData.EngagedPowerT5,
                                        EngagedPowerT6 = sampleData.EngagedPowerT6,
                                        AvailablePowerT1 = sampleData.AvailablePowerT1,
                                        AvailablePowerT2 = sampleData.AvailablePowerT2,
                                        AvailablePowerT3 = sampleData.AvailablePowerT3,
                                        AvailablePowerT4 = sampleData.AvailablePowerT4,
                                        AvailablePowerT5 = sampleData.AvailablePowerT5,
                                        AvailablePowerT6 = sampleData.AvailablePowerT6,
                                        MaximumProducedPower = sampleData.MaximumProducedPower,
                                        DisconnectableSupply = sampleData.DisconnectableSupply,
                                        TariffCode = sampleData.TariffCode,
                                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                        CalendarCode = sampleData.CalendarCode,
                                        ReadingDay = sampleData.ReadingDay,
                                        ReadingMonth = sampleData.ReadingMonth,
                                        ReadingRecurrence = sampleData.ReadingRecurrence,
                                        BidirectionalSupply = sampleData.BidirectionalSupply,
                                        ReductionFactor = sampleData.ReductionFactor,
                                        SupplyStatus = sampleData.SupplyStatus,
                                        //NumberOfTokenValidityDays = sampleData.numberOfTokenValidityDays,
                                    };
                                    jsonRawContent = cmd.SerializeAsJson(uow.Context);
                                    break;
                            }
                            break;
                        case MdmWorkOrderCode.SupplyActivation:
                            var att = new WorkOrderSupplyActivationElectricContentV1()
                            {
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                CalendarCode = sampleData.CalendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                            };
                            jsonRawContent = att.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyDisconnection:
                            var dis = new WorkOrderSupplyDisconnectionElectricContentV1()
                            {
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                            };
                            jsonRawContent = dis.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyReductionForArrearage:
                            var rpm = new WorkOrderSupplyReductionForArrearageElectricContentV1()
                            {
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                ReductionFactor = sampleData.ReductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                            };
                            jsonRawContent = rpm.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                            var dpm = new WorkOrderSupplyDisconnectionForArrearageElectricContentV1()
                            {
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                            };
                            jsonRawContent = dpm.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyActivationPostArrearage:
                            var apm = new WorkOrderSupplyActivationPostArrearageElectricContentV1()
                            {
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                            };
                            jsonRawContent = apm.SerializeAsJson(uow.Context);
                            break;
                        default:
                            Assert.True(false, $"MdmWorkOrderCode {sampleData.WorkOrderCode} cannot be tested yet!");
                            break;
                    }

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CMO_EnterRequest: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.SupplyPointCode, sampleData.MeterSerialNumber, (DateTime?)sampleData.WorkOrderStartDate, sampleData.WorkOrderDueDate, MdmServiceKind.Electric, sampleData.WorkOrderCode, sampleData.CommandCode ?? sampleData.WorkOrderCode, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    inTransaction.Cancel = true;
                }));

                Assert.Equal(outcomeType, sampleData.ExpectedType);
            }
        }

        [Theory]
        [ClassData(typeof(EnterCmoRequestTheoryData2G))]
        public void CommandV1HesEnelTwoBeatRepository_CMO_EnterRequest_2G(EnterCmoRequestSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    switch (sampleData.WorkOrderCode)
                    {
                        case MdmWorkOrderCode.ContractDataVariations:
                            var vdc = new WorkOrderContractDataVariationsElectricContentExtendedV1()
                            {
                                CompanyCode = sampleData.CompanyInternalId,
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                CalendarCode = sampleData.CalendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                            };
                            jsonRawContent = vdc.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.AccountTransfer:
                            var vol = new WorkOrderAccountTransferElectricContentExtendedV1()
                            {
                                CompanyCode = sampleData.CompanyInternalId,
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                            };
                            jsonRawContent = vol.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.DeviceReprogramming:
                            switch (sampleData.CommandCode)
                            {
                                case MdmCommandCode.DeviceDisplayReprogramming:
                                    var rcd = new DeviceDisplayReprogrammingElectricCommandContentExtendedV1()
                                    {
                                        CompanyCode = sampleData.CompanyInternalId,
                                        PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                        SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                        EngagedPowerT1 = sampleData.EngagedPowerT1,
                                        EngagedPowerT2 = sampleData.EngagedPowerT2,
                                        EngagedPowerT3 = sampleData.EngagedPowerT3,
                                        EngagedPowerT4 = sampleData.EngagedPowerT4,
                                        EngagedPowerT5 = sampleData.EngagedPowerT5,
                                        EngagedPowerT6 = sampleData.EngagedPowerT6,
                                        AvailablePowerT1 = sampleData.AvailablePowerT1,
                                        AvailablePowerT2 = sampleData.AvailablePowerT2,
                                        AvailablePowerT3 = sampleData.AvailablePowerT3,
                                        AvailablePowerT4 = sampleData.AvailablePowerT4,
                                        AvailablePowerT5 = sampleData.AvailablePowerT5,
                                        AvailablePowerT6 = sampleData.AvailablePowerT6,
                                        MaximumProducedPower = sampleData.MaximumProducedPower,
                                        DisconnectableSupply = sampleData.DisconnectableSupply,
                                        TariffCode = sampleData.TariffCode,
                                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                        CalendarCode = sampleData.CalendarCode,
                                        ReadingDay = sampleData.ReadingDay,
                                        ReadingMonth = sampleData.ReadingMonth,
                                        ReadingRecurrence = sampleData.ReadingRecurrence,
                                        BidirectionalSupply = sampleData.BidirectionalSupply,
                                        ReductionFactor = sampleData.ReductionFactor,
                                        SupplyStatus = sampleData.SupplyStatus,
                                        //NumberOfTokenValidityDays = sampleData.numberOfTokenValidityDays,
                                        DeviceDisplayLanguage = sampleData.DeviceDisplayLanguage,
                                        DeviceDisplayCode = sampleData.DeviceDisplayCode,
                                        DeviceDisplayCustomerCode = sampleData.DeviceDisplayCustomerCode,
                                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                                    };
                                    jsonRawContent = rcd.SerializeAsJson(uow.Context);
                                    break;

                                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                                    var rcl = new DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1()
                                    {
                                        CompanyCode = sampleData.CompanyInternalId,
                                        PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                        SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                        EngagedPowerT1 = sampleData.EngagedPowerT1,
                                        EngagedPowerT2 = sampleData.EngagedPowerT2,
                                        EngagedPowerT3 = sampleData.EngagedPowerT3,
                                        EngagedPowerT4 = sampleData.EngagedPowerT4,
                                        EngagedPowerT5 = sampleData.EngagedPowerT5,
                                        EngagedPowerT6 = sampleData.EngagedPowerT6,
                                        AvailablePowerT1 = sampleData.AvailablePowerT1,
                                        AvailablePowerT2 = sampleData.AvailablePowerT2,
                                        AvailablePowerT3 = sampleData.AvailablePowerT3,
                                        AvailablePowerT4 = sampleData.AvailablePowerT4,
                                        AvailablePowerT5 = sampleData.AvailablePowerT5,
                                        AvailablePowerT6 = sampleData.AvailablePowerT6,
                                        MaximumProducedPower = sampleData.MaximumProducedPower,
                                        DisconnectableSupply = sampleData.DisconnectableSupply,
                                        TariffCode = sampleData.TariffCode,
                                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                        CalendarCode = sampleData.CalendarCode,
                                        ReadingDay = sampleData.ReadingDay,
                                        ReadingMonth = sampleData.ReadingMonth,
                                        ReadingRecurrence = sampleData.ReadingRecurrence,
                                        BidirectionalSupply = sampleData.BidirectionalSupply,
                                        ReductionFactor = sampleData.ReductionFactor,
                                        SupplyStatus = sampleData.SupplyStatus,
                                        //NumberOfTokenValidityDays = sampleData.numberOfTokenValidityDays,
                                        DeviceDisplayLanguage = sampleData.DeviceDisplayLanguage,
                                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                                    };
                                    jsonRawContent = rcl.SerializeAsJson(uow.Context);
                                    break;
                                case MdmCommandCode.DeviceReprogramming:
                                default:
                                    var rip = new DeviceReprogrammingElectricCommandContentExtendedV1()
                                    {
                                        CompanyCode = sampleData.CompanyInternalId,
                                        PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                        SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                        EngagedPowerT1 = sampleData.EngagedPowerT1,
                                        EngagedPowerT2 = sampleData.EngagedPowerT2,
                                        EngagedPowerT3 = sampleData.EngagedPowerT3,
                                        EngagedPowerT4 = sampleData.EngagedPowerT4,
                                        EngagedPowerT5 = sampleData.EngagedPowerT5,
                                        EngagedPowerT6 = sampleData.EngagedPowerT6,
                                        AvailablePowerT1 = sampleData.AvailablePowerT1,
                                        AvailablePowerT2 = sampleData.AvailablePowerT2,
                                        AvailablePowerT3 = sampleData.AvailablePowerT3,
                                        AvailablePowerT4 = sampleData.AvailablePowerT4,
                                        AvailablePowerT5 = sampleData.AvailablePowerT5,
                                        AvailablePowerT6 = sampleData.AvailablePowerT6,
                                        MaximumProducedPower = sampleData.MaximumProducedPower,
                                        DisconnectableSupply = sampleData.DisconnectableSupply,
                                        TariffCode = sampleData.TariffCode,
                                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                        CalendarCode = sampleData.CalendarCode,
                                        ReadingDay = sampleData.ReadingDay,
                                        ReadingMonth = sampleData.ReadingMonth,
                                        ReadingRecurrence = sampleData.ReadingRecurrence,
                                        BidirectionalSupply = sampleData.BidirectionalSupply,
                                        ReductionFactor = sampleData.ReductionFactor,
                                        SupplyStatus = sampleData.SupplyStatus,
                                        //NumberOfTokenValidityDays = sampleData.numberOfTokenValidityDays,
                                        ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                                    };
                                    jsonRawContent = rip.SerializeAsJson(uow.Context);
                                    break;
                            }
                            break;
                        case MdmWorkOrderCode.SupplyActivation:
                            var att = new WorkOrderSupplyActivationElectricContentExtendedV1()
                            {
                                CompanyCode = sampleData.CompanyInternalId,
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                                CalendarCode = sampleData.CalendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                            };
                            jsonRawContent = att.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyDisconnection:
                            var dis = new WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1()
                            {
                                CompanyCode = sampleData.CompanyInternalId,
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                            };
                            jsonRawContent = dis.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyReductionForArrearage:
                            var rpm = new WorkOrderSupplyReductionForArrearageElectricContentExtendedV1()
                            {
                                CompanyCode = sampleData.CompanyInternalId,
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                ReductionFactor = sampleData.ReductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                            };
                            jsonRawContent = rpm.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                            var dpm = new WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1()
                            {
                                CompanyCode = sampleData.CompanyInternalId,
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                            };
                            jsonRawContent = dpm.SerializeAsJson(uow.Context);
                            break;
                        case MdmWorkOrderCode.SupplyActivationPostArrearage:
                            var apm = new WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1()
                            {
                                CompanyCode = sampleData.CompanyInternalId,
                                PrimaryElementRatioTransformer = sampleData.PrimaryElementRatioTransformer,
                                SecondaryElementRatioTransformer = sampleData.SecondaryElementRatioTransformer,
                                EngagedPowerT1 = sampleData.EngagedPowerT1,
                                EngagedPowerT2 = sampleData.EngagedPowerT2,
                                EngagedPowerT3 = sampleData.EngagedPowerT3,
                                EngagedPowerT4 = sampleData.EngagedPowerT4,
                                EngagedPowerT5 = sampleData.EngagedPowerT5,
                                EngagedPowerT6 = sampleData.EngagedPowerT6,
                                AvailablePowerT1 = sampleData.AvailablePowerT1,
                                AvailablePowerT2 = sampleData.AvailablePowerT2,
                                AvailablePowerT3 = sampleData.AvailablePowerT3,
                                AvailablePowerT4 = sampleData.AvailablePowerT4,
                                AvailablePowerT5 = sampleData.AvailablePowerT5,
                                AvailablePowerT6 = sampleData.AvailablePowerT6,
                                MaximumProducedPower = sampleData.MaximumProducedPower,
                                DisconnectableSupply = sampleData.DisconnectableSupply,
                                TariffCode = sampleData.TariffCode,
                                //LoadProfileSamplingFrequency = sampleData.loadProfileSamplingFrequency,
                                //CalendarCode = sampleData.calendarCode,
                                ReadingDay = sampleData.ReadingDay,
                                ReadingMonth = sampleData.ReadingMonth,
                                ReadingRecurrence = sampleData.ReadingRecurrence,
                                BidirectionalSupply = sampleData.BidirectionalSupply,
                                //ReductionFactor = sampleData.reductionFactor,
                                //SupplyStatus = sampleData.supplyStatus,
                                NumberOfTokenValidityDays = sampleData.NumberOfTokenValidityDays,
                                //NotificationLanguage = sampleData.notificationLanguage
                                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice,
                            };
                            jsonRawContent = apm.SerializeAsJson(uow.Context);
                            break;
                        default:
                            Assert.True(false, $"MdmWorkOrderCode {sampleData.WorkOrderCode} cannot be tested yet!");
                            break;
                    }

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CMO_EnterRequest: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.SupplyPointCode, sampleData.MeterSerialNumber, (DateTime?)sampleData.WorkOrderStartDate, sampleData.WorkOrderDueDate, MdmServiceKind.Electric, sampleData.WorkOrderCode, sampleData.CommandCode ?? sampleData.WorkOrderCode, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    inTransaction.Cancel = true;
                }));

                Assert.Equal(outcomeType, sampleData.ExpectedType);
            }
        }

        //TODO: [CR] [TESTCASE]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "a81022d939d7", "EDYB3FM", "0000000011000000", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, "21008OLT", "2019-12-31T23:59:59", typeof(InternalCommandHesV1), TestName = "InstallMeter_EnterRequest: Ok parameters")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "a81022d939d7", "EDYB3FM", "1111", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, "21008OLT", "2019-12-31T23:59:59", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "InstallMeter_EnterRequest: Ko, different StatusWord")]      
        [Theory]
        [ClassData(typeof(EnterMeterInstallRequestForEnelTwoBeatTheoryData))]
        public void CommandV1HesEnelTwoBeatRepository_InstallMeter_EnterRequest(EnterMeterInstallRequestSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    AddDeviceToHesElectricCommandContentExtendedV1 addDevHes = new AddDeviceToHesElectricCommandContentExtendedV1()
                    {
                        BidirectionalSupply = sampleData.BidirectionalSupply,
                        CalendarCode = sampleData.CalendarCode,
                        DeviceId = sampleData.DeviceId,
                        DeviceSerialNumber = sampleData.MeterSerialNumber,
                        DisconnectableSupply = sampleData.DisconnectableSupply,
                        ExtendedStatusWord = sampleData.ExtendedStatusWord,
                        FixedSwVersion = sampleData.FixedSwVersion,
                        SwVersion2 = sampleData.SwVersion2,
                        GeographicalAreaCode = sampleData.GeographicalAreaCode,
                        HwVersion = sampleData.HwVersion,
                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                        ReadingDay = sampleData.ReadingDay,
                        ReadingMonth = sampleData.ReadingMonth,
                        ReadingRecurrence = sampleData.ReadingRecurrence,
                        StatusWord = sampleData.StatusWord,
                        SwVersion = sampleData.SwVersion,
                        TariffCode = sampleData.TariffCode,
                        WorkForceExecutionTimestamp = sampleData.WorkForceExecutionTimestamp
                    };
                    jsonRawContent = addDevHes.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_InstallMeter_EnterRequest: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.SupplyPointCode, sampleData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.HesUpdate, MdmCommandCode.AddDeviceToHes, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    inTransaction.Cancel = true;
                });

                Assert.Equal(outcomeType, sampleData.ExpectedType);
            }
        }

        public static IEnumerable<object[]> BuildEnterMeterInstall13TestData()
        {
            yield return new object[] {
            new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5C2416604029", //GISS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    SwVersion2 = "30",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "4Q",
                })};
            yield return new object[] { new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5N2416604029",//GISS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "4N",
                }
            )};
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Q2416604029",//GISM
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5A2416604029",//GISM
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5P2416604029",//GIST
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "2N",
                }
            ) };
            yield return new object[] { new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5B2416604029",//GIST
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "1Q",
                }
            )};
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5K2416604029",//GEMIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5L2416604029",//GEMIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] { new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5M2416604029",//GETIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "3N",
                }
            )};
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5X2416604029",//GETIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "3C",
                }
            ) };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5J2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "3N",
                }
            ) };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "3C",
                }
            ) };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = null,
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "3C",
                }
            ), null, null };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = null,
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "3C",
                }
            ), "1111000011110000", "1010101010101010" };
            yield return new object[] {new EnterMeterInstallData(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000111100001111",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData()
                {
                    Technology = installMeterRequestTechnology1_3.ST,
                    InstallationType = "3C",
                }
            ), "1111000011110000", "1010101010101010" };
        }


        [Theory, MemberData(nameof(BuildEnterMeterInstall13TestData))]
        public void CommandV1HesEnelTwoBeatRepository_InstallMeter_EnterRequest13(EnterMeterInstallData sampleData, string extendedWord2 = null, string extendedWord3 = null)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.requestData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    AddDeviceToHesElectricCommandContentExtendedV1 addDevHes = new AddDeviceToHesElectricCommandContentExtendedV1()
                    {
                        BidirectionalSupply = sampleData.requestData.BidirectionalSupply,
                        CalendarCode = sampleData.requestData.CalendarCode,
                        DeviceId = sampleData.requestData.DeviceId,
                        DeviceSerialNumber = sampleData.requestData.MeterSerialNumber,
                        DisconnectableSupply = sampleData.requestData.DisconnectableSupply,
                        ExtendedStatusWord = sampleData.requestData.ExtendedStatusWord,
                        ExtendedStatusWord2 = extendedWord2,
                        ExtendedStatusWord3 = extendedWord3,
                        FixedSwVersion = sampleData.requestData.FixedSwVersion,
                        GeographicalAreaCode = sampleData.requestData.GeographicalAreaCode,
                        HwVersion = sampleData.requestData.HwVersion,
                        LoadProfileSamplingFrequency = sampleData.requestData.LoadProfileSamplingFrequency,
                        ReadingDay = sampleData.requestData.ReadingDay,
                        ReadingMonth = sampleData.requestData.ReadingMonth,
                        ReadingRecurrence = sampleData.requestData.ReadingRecurrence,
                        StatusWord = sampleData.requestData.StatusWord,
                        SwVersion = sampleData.requestData.SwVersion,
                        SwVersion2 = sampleData.requestData.SwVersion2,
                        TariffCode = sampleData.requestData.TariffCode,
                        WorkForceExecutionTimestamp = sampleData.requestData.WorkForceExecutionTimestamp,
                        NetworkConnectionKind = sampleData.requestData.NetworkConnection,
                        NetworkVoltageKind = sampleData.requestData.NetworkVoltage,
                    };
                    jsonRawContent = addDevHes.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_InstallMeter_EnterRequest13: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.requestData.SupplyPointCode, sampleData.requestData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.HesUpdate, MdmCommandCode.AddDeviceToHes, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, $"{JMSEnelTwoBeatContants.EnterMeterRequestQueueName}{TrnSeparators.PropertiesSeparator}{EnelTwoBeatQueueKind.EnterMeterRequest_1_3.GetDbValue()}");

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    Assert.Equal(outcomeType, sampleData.requestData.ExpectedType);

                    var xml = queueCommand.EnqueuingResponse.RequestContent.Raw.DeserializeXml<installMeterRequest1_3>();

                    Assert.True(xml.installationType == sampleData.checkData.InstallationType, $"Serial number: {sampleData.requestData.MeterSerialNumber} - Expected installation type: {sampleData.checkData.InstallationType} - Generated value {xml.installationType}");
                    Assert.True(xml.technology == sampleData.checkData.Technology, $"Serial number: {sampleData.requestData.MeterSerialNumber} - Expected technology: {sampleData.checkData.Technology} - Generated value {xml.technology}");

                    var extendedWord = $"{sampleData.requestData.ExtendedStatusWord}{extendedWord2}{extendedWord3}";
                    if (extendedWord.IsNullOrEmpty())
                        Assert.Null(xml.extendedStatusWord);
                    else
                        Assert.Equal(extendedWord, xml.extendedStatusWord);

                    inTransaction.Cancel = true;
                });

            }
        }

        public static IEnumerable<object[]> BuildEnterMeterInstall14TestData()
        {
            yield return new object[] {
            new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5C2416604029", //GISS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    SwVersion2 = "30",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "4Q",
                })};
            yield return new object[] { new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5N2416604029",//GISS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "4N",
                }
            )};
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Q2416604029",//GISM
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5A2416604029",//GISM
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5P2416604029",//GIST
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "2N",
                }
            ) };
            yield return new object[] { new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5B2416604029",//GIST
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "1Q",
                }
            )};
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5K2416604029",//GEMIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5L2416604029",//GEMIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = null,
                }
            ) };
            yield return new object[] { new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5M2416604029",//GETIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "3N",
                }
            )};
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5X2416604029",//GETIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "3C",
                }
            ) };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5J2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "3N",
                }
            ) };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000000000000000",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "3C",
                }
            ) };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = null,
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "3C",
                }
            ), null, null };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = null,
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "3C",
                }
            ), "1111000011110000", "1010101010101010" };
            yield return new object[] {new EnterMeterInstallData1_4(
                new EnterMeterInstallRequestSampleData()
                {
                    CompanyInternalId = "00D4",
                    SupplyPointCode = "IT005E00053283",
                    MeterSerialNumber = "08T9M5Y2416604029",//GESIS
                    DeviceId = "a81022d939d7",
                    TariffCode = "EDYB3FM",
                    StatusWord = "0000000011000000",
                    ExtendedStatusWord = "0000111100001111",
                    HwVersion = "M21233",
                    SwVersion = "62",
                    FixedSwVersion = "03",
                    LoadProfileSamplingFrequency = 15u,
                    CalendarCode = "it_cal",
                    DisconnectableSupply = true,
                    ReadingDay = 31u,
                    ReadingMonth = 1u,
                    ReadingRecurrence = 1u,
                    BidirectionalSupply = true,
                    GeographicalAreaCode = "21008OLT",
                    WorkForceExecutionTimestamp = EnterMeterInstallRequestSampleData.DefaultWorkForceExecutionTimestamp,
                    NetworkConnection = MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged,
                    NetworkVoltage = null,
                    ExpectedType = typeof(InternalCommandHesV1)
                },
                new EnterMeterInstallCheckData1_4()
                {
                    Technology = installMeterRequestTechnology1_4.ST,
                    InstallationType = "3C",
                }
            ), "1111000011110000", "1010101010101010" };
        }

        [Theory, MemberData(nameof(BuildEnterMeterInstall14TestData))]
        public void CommandV1HesEnelTwoBeatRepository_InstallMeter_EnterRequest14(EnterMeterInstallData1_4 sampleData, string extendedWord2 = null, string extendedWord3 = null)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.requestData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    AddDeviceToHesElectricCommandContentExtendedV1 addDevHes = new AddDeviceToHesElectricCommandContentExtendedV1()
                    {
                        BidirectionalSupply = sampleData.requestData.BidirectionalSupply,
                        CalendarCode = sampleData.requestData.CalendarCode,
                        DeviceId = sampleData.requestData.DeviceId,
                        DeviceSerialNumber = sampleData.requestData.MeterSerialNumber,
                        DisconnectableSupply = sampleData.requestData.DisconnectableSupply,
                        ExtendedStatusWord = sampleData.requestData.ExtendedStatusWord,
                        ExtendedStatusWord2 = extendedWord2,
                        ExtendedStatusWord3 = extendedWord3,
                        FixedSwVersion = sampleData.requestData.FixedSwVersion,
                        GeographicalAreaCode = sampleData.requestData.GeographicalAreaCode,
                        HwVersion = sampleData.requestData.HwVersion,
                        LoadProfileSamplingFrequency = sampleData.requestData.LoadProfileSamplingFrequency,
                        ReadingDay = sampleData.requestData.ReadingDay,
                        ReadingMonth = sampleData.requestData.ReadingMonth,
                        ReadingRecurrence = sampleData.requestData.ReadingRecurrence,
                        StatusWord = sampleData.requestData.StatusWord,
                        SwVersion = sampleData.requestData.SwVersion,
                        SwVersion2 = sampleData.requestData.SwVersion2,
                        TariffCode = sampleData.requestData.TariffCode,
                        WorkForceExecutionTimestamp = sampleData.requestData.WorkForceExecutionTimestamp,
                        NetworkConnectionKind = sampleData.requestData.NetworkConnection,
                        NetworkVoltageKind = sampleData.requestData.NetworkVoltage,
                    };
                    jsonRawContent = addDevHes.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_InstallMeter_EnterRequest14: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.requestData.SupplyPointCode, sampleData.requestData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.HesUpdate, MdmCommandCode.AddDeviceToHes, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, $"{JMSEnelTwoBeatContants.EnterMeterRequestQueueName}{TrnSeparators.PropertiesSeparator}{EnelTwoBeatQueueKind.EnterMeterRequest_1_4.GetDbValue()}");

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    Assert.Equal(outcomeType, sampleData.requestData.ExpectedType);

                    var xml = queueCommand.EnqueuingResponse.RequestContent.Raw.DeserializeXml<installMeterRequest1_4>();

                    Assert.True(xml.installationType == sampleData.checkData.InstallationType, $"Serial number: {sampleData.requestData.MeterSerialNumber} - Expected installation type: {sampleData.checkData.InstallationType} - Generated value {xml.installationType}");
                    Assert.True(xml.technology == sampleData.checkData.Technology, $"Serial number: {sampleData.requestData.MeterSerialNumber} - Expected technology: {sampleData.checkData.Technology} - Generated value {xml.technology}");

                    var extendedWord = $"{sampleData.requestData.ExtendedStatusWord}{extendedWord2}{extendedWord3}";
                    if (extendedWord.IsNullOrEmpty())
                        Assert.Null(xml.extendedStatusWord);
                    else
                        Assert.Equal(extendedWord, xml.extendedStatusWord);

                    inTransaction.Cancel = true;
                });

            }
        }

        //TODO: [CR] [TESTCASE]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "EDYB3FM", "0000000011000000", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, "2019-12-31T23:59:59", typeof(InternalCommandHesV1), TestName = "UpdateMeter_EnterRequest: Ok parameters")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "EDYB3FM", "1111", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, "2019-12-31T23:59:59", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "UpdateMeter_EnterRequest: Ko parameters")]
        //[TestCase("00D4", "IT005E00053283", null, "EDYB3FM", "0000000011000000", "0000000000000000", "M21233", "62", "03", 15u, "it_cal", true, 31u, 1u, 1u, true, "2019-12-31T23:59:59", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "UpdateMeter_EnterRequest: missing SerialNumber")]
        [Theory]
        [ClassData(typeof(EnterMeterUpdateRequestTheoryData))]
        public void CommandV1HesEnelTwoBeatRepository_UpdateMeter_EnterRequest(EnterMeterUpdateRequestSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    UpdateDeviceToHesElectricCommandContentExtendedV1 updDevHes = new UpdateDeviceToHesElectricCommandContentExtendedV1()
                    {
                        BidirectionalSupply = sampleData.BidirectionalSupply,
                        CalendarCode = sampleData.CalendarCode,
                        DisconnectableSupply = sampleData.DisconnectableSupply,
                        ExtendedStatusWord = sampleData.ExtendedStatusWord,
                        ExtendedStatusWord2 = sampleData.ExtendedStatusWord2,
                        ExtendedStatusWord3 = sampleData.ExtendedStatusWord3,
                        FixedSwVersion = sampleData.FixedSwVersion,
                        HwVersion = sampleData.HwVersion,
                        LoadProfileSamplingFrequency = sampleData.LoadProfileSamplingFrequency,
                        ReadingDay = sampleData.ReadingDay,
                        ReadingMonth = sampleData.ReadingMonth,
                        ReadingRecurrence = sampleData.ReadingRecurrence,
                        StatusWord = sampleData.StatusWord,
                        SwVersion = sampleData.SwVersion,
                        TariffCode = sampleData.TariffCode,
                        WorkForceExecutionTimestamp = sampleData.WorkForceExecutionTimestamp
                    };
                    jsonRawContent = updDevHes.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_UpdateMeter_EnterRequest: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.SupplyPointCode, sampleData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.HesUpdate, MdmCommandCode.UpdateDeviceToHes, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    inTransaction.Cancel = true;
                });

                Assert.Equal(outcomeType, sampleData.ExpectedType);
            }
        }

        //TODO: [CR] [TESTCASE]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", typeof(InternalCommandHesV1), TestName = "RemoveMeter_EnterRequest: Ok parameters")]
        //[TestCase("00D4", "IT005E00053283", null, typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "RemoveMeter_EnterRequest: missing SerialNumber")]
        //[TestCase("00D4", "S_IT005E00053283", "08T9M5C2416604029", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "RemoveMeter_EnterRequest: wrong SupplyPoint")]
        //[TestCase("00D4", null, "08T9M5C2416604029", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "BEAT_Xml_EnterMeterRemove_Validation: missing SupplyPoint")]
        [Theory]
        [ClassData(typeof(EnterMeterRemoveRequestTheoryData))]
        public void CommandV1HesEnelTwoBeatRepository_RemoveMeter_EnterRequest(EnterMeterRemoveRequestSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    RemoveDeviceFromHesElectricCommandContentExtendedV1 remDevHes = new RemoveDeviceFromHesElectricCommandContentExtendedV1()
                    {
                        DeviceSerialNumber = sampleData.MeterSerialNumber
                    };
                    jsonRawContent = remDevHes.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_RemoveMeter_EnterRequest: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.SupplyPointCode, sampleData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.HesUpdate, MdmCommandCode.RemoveDeviceFromHes, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    Assert.True(command.Status == MdmCommandStatus.New, "Request could not be delivered to Hes");

                    inTransaction.Cancel = true;
                });

                Assert.Equal(outcomeType, sampleData.ExpectedType);
            }
        }


        //TODO: [CR] [TESTCASE]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation with 2 Measure types: Ok")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", null, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation: missing Measures", Description = "Intentionally failing, need to change CommandV1HesEnelTwoBeatRepository")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export }, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveExport: Ok")]
        //[TestCase("00D4", "S_IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export }, "2024-03-14T00:00:00", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveExport: Ko, wrong SupplyPoint")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveImport: Ok")]
        //[TestCase("00D4", "S_IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import }, "2024-03-14T00:00:00", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyInductiveImport: Ko, wrong SupplyPoint")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export }, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveExport: Ok")]
        //[TestCase("00D4", "S_IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export }, "2024-03-14T00:00:00", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveExport: Ko, wrong SupplyPoint")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import }, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveImport: Ok")]
        //[TestCase("00D4", "S_IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import }, "2024-03-14T00:00:00", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "BEAT_Xml_LoadProfile_Validation with ReactiveEnergyCapacitiveImport: Ko, wrong SupplyPoint")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export }, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyExport: Ok")]
        //[TestCase("00D4", "S_IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export }, "2024-03-14T00:00:00", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyExport: Ko, wrong SupplyPoint")]
        //[TestCase("00D4", "IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import }, "2024-03-14T00:00:00", typeof(InternalCommandHesV1), TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyImport: Ok")]
        //[TestCase("00D4", "S_IT005E00053283", "08T9M5C2416604029", "2019-10-01T00:00:00", new MdmQuarterHourLoadProfileMeasureType[] { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import }, "2024-03-14T00:00:00", typeof(System.Xml.Schema.XmlSchemaValidationException), TestName = "BEAT_Xml_LoadProfile_Validation with ActiveEnergyImport: Ko, wrong supplyPoint")]
        //[Theory(Skip = "Don't run automatically, need interaction with TwoBeat JMS server")]
        [Theory]
        [ClassData(typeof(EnterLpRequestTheoryData))]
        public void CommandV1HesEnelTwoBeatRepository_LoadProfile_EnterRequest(EnterLpRequestSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

                    LoadProfileReprogrammingElectricCommandContentV1 lp = new LoadProfileReprogrammingElectricCommandContentV1()
                    {
                        StartDate = sampleData.StartDate,
                        EndDate = sampleData.EndDate,
                        Measures = sampleData.Measures?.ToList()
                    };
                    jsonRawContent = lp.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_LoadProfile_EnterRequest: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleEnelTwoBeat.BuildInternalCommandHes(sampleData.SupplyPointCode, sampleData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.LoadProfileReprogramming, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandEnelTwoBeat.Enqueue(command, null);

                    try
                    {
                        EnelTwoBeatV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    inTransaction.Cancel = true;
                });

                Assert.Equal(outcomeType, sampleData.ExpectedType);
            }
        }

        [Theory(Skip = "For debug use only"), InlineData(new object[] { null, null, null, null })]
        public void TestRequestAndResponse(string companyInternalId, string requestQueue, string xmlMessage, string responseQueue)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = null;
                    EnelTwoBeatV1XmlRepository repoXml = null;
                    JmsConnectionManagerAx jmsConnectionManager = null;

                    SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, ref jmsConnectionManager, uow);

                    jmsConnectionManager.Send(sampleCompany.InternalId, requestQueue, xmlMessage);

                    int responseQueueSearchAttempts = 1;

                    while (responseQueueSearchAttempts <= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        ITextMessage msg = (ITextMessage)jmsConnectionManager.Receive(sampleCompany.InternalId, responseQueue, SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT);

                        if (msg == null || msg.Text.IsNullOrWhiteSpace())
                        {
                            responseQueueSearchAttempts++;
                            continue;
                        }

                        uow.Logger.WriteInfo($"CommandV1HesEnelTwoBeatRepository_CustomXml_EnterRequestAndResponse: received from {responseQueue}: {msg.Text}");

                        break;
                    }

                    if (responseQueueSearchAttempts >= SampleEnelTwoBeat.MAX_QUEUE_SEARCH_ATTEMPTS)
                    {
                        uow.Logger.WriteWarning($"No Response has been received from Hes after {SampleEnelTwoBeat.MAX_QUEUE_RECEIVE_TIMEOUT * responseQueueSearchAttempts} seconds");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        private void SetupTestEnvironment(string companyInternalId, ref CompanyV1 sampleCompany, ref CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat, ref EnelTwoBeatV1XmlRepository repoXml, ref JmsConnectionManagerAx jmsConnectionManager, IMdmUnitOfWork uow)
        {
            SetupTestEnvironment(companyInternalId, ref sampleCompany, ref repoCommandEnelTwoBeat, ref repoXml, uow);

            jmsConnectionManager = new JmsConnectionManagerAx(uow.Logger, uow.CommunicationsTraceBuffer, Abstractions.V1.CommunicationsTraceLogged.MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes);

            jmsConnectionManager.AddConnection(sampleCompany.InternalId, new JmsConnectionInfoAx(jmsConnectionManager.CreateOrGetContext, SampleEnelTwoBeat.SERVER_URL_2BUR, SampleEnelTwoBeat.CONN_FACTORY_2BCF));
        }

        private void SetupTestEnvironment(string companyInternalId, ref CompanyV1 sampleCompany, ref CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat, ref EnelTwoBeatV1XmlRepository repoXml, IMdmUnitOfWork uow)
        {
            sampleCompany = SampleDto.BuildSampleCompanyV1(companyInternalId, uow.Context);

            repoCommandEnelTwoBeat = SampleEnelTwoBeat.BuildCommandV1HesEnelTwoBeatRepository(sampleCompany, uow);

            repoXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
        }
    }
}