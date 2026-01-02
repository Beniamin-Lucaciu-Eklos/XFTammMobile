using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMS;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MTM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using TUFramework.Logging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class EnelTwoBeatV1ServiceTest : MdmNonParallelTester
    {
        [Fact(Skip = "Debug only")]
        public void TestSenderQueue()
        {
            try
            {
                var taskMain = Task.Run(async () =>
                {
                    var ecDataProvider = new Model.Common.ECDataProvider();
                    var logger = LoggerManager.GetInstance();

                    var finished = new ManualResetEventSlim(false);

                    var svcSender1 = new EnelTwoBeatQueuesSender1Service(ecDataProvider, logger);
                    svcSender1.Start();

                    string id = Guid.NewGuid().ToString();

                    var taskEnqueue = Task.Run(async () =>
                    {
                        while (!finished.Wait(0))
                        {
                            EnelTwoBeatQueuesSender1Service.EnqueueHesCommand(new QueueCommandV1
                            {
                                Command = new InternalCommandHesV1 { Id = id },
                                EnqueuingResponse = new CommandEnqueuingResponseV1
                                {
                                    HesQueueMessage = new QueueTextMessageV1
                                    {
                                        CompanyInternalId = "CompanyInternalId",
                                        QueueName = "QueueName",
                                        Address = "Address",
                                        Value = "value"
                                    }
                                }

                            });
                            await Task.Delay(1000)
                              .ConfigureAwait(false);
                        }
                    });

                    await Task.Delay(1200000).ConfigureAwait(false);
                    await taskEnqueue.ConfigureAwait(false);


                    finished.Set();
                    svcSender1.UnitOfWork.StopAll();
                });

                taskMain.Wait();
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        [Theory(DisplayName = "EnterRROResponse, EnterCmoResponse (CMO++), EnterCmoResponse (1.1)")]
        [InlineData(JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterRroResponseList xmlns:ns2=\"http://twobeat.enel.com/enterrro/types/1.0\" ns2:requestListIdentifier=\"25109001-55e1-421c-b9f8-59786e194f3c\" ns2:responseStatus=\"OK\"><ns2:enterRroResponse ns2:replyId=\"25109001-55e1-421c-b9f8-59786e194f3c\" ns2:itemId=\"0\" ns2:result=\"FAILED\" ns2:errorCode=\"RR04\" ns2:errorReason=\"GIS not found\"/></ns2:enterRroResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:WorkOrderActivityExecutionRequestReply xmlns:ns2=\"http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd\"><ns2:Header><ns2:MessageID>a92037e53b65fef6</ns2:MessageID>		<ns2:Source>TwoBeat</ns2:Source><ns2:CorrelationID>6bed7c48-e875-4af7-b78d-d950a40da51e</ns2:CorrelationID>		<ns2:Target>ExtSys</ns2:Target><ns2:Verb>Reply</ns2:Verb><ns2:Noun>WorkOrderActivityExecutionRequestReply</ns2:Noun>		<ns2:Revision>1.0</ns2:Revision><ns2:Timestamp>2020-09-21T09:32:55.027+02:00</ns2:Timestamp></ns2:Header><ns2:Reply>		<ns2:Result>KO</ns2:Result><ns2:ResultCode>RE97</ns2:ResultCode><ns2:ErrorDescription>RE97 - Not valid company</ns2:ErrorDescription></ns2:Reply></ns2:WorkOrderActivityExecutionRequestReply>")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterCmoResponseList xmlns:ns2=\"http://twobeat.enel.com/entercmo/types/1.1\" ns2:requestListIdentifier=\"6ba12aa1-06bb-4965-baed-a359ae6a1cf5\" ns2:responseStatus=\"OK\"><ns2:enterCmoResponse ns2:replyId=\"25109001-55e1-421c-b9f8-59786e194f3c\" ns2:itemId=\"0\" ns2:result=\"OK\"/></ns2:enterCmoResponseList>")]
        public void ParseEnterResponse(string queueName, string xmlMessage)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcEnelTwoBeat = BuildIEnelTwoBeatV1Service(uow);

                    string mdmCommandCode = null;

                    switch (queueName)
                    {
                        case JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName:
                            mdmCommandCode = MdmCommandCode.TotalizersReading;
                            break;
                        case JMSEnelTwoBeatContants.EnterCmoResponseQueueName:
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
                        HESTKT = Guid.Parse("25109001-55e1-421c-b9f8-59786e194f3c"),
                        DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(mdmCommandCode),
                    }, uow);

                    List<InternalCommandV1> commandResponseItems = svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1()
                    {
                        QueueName = queueName,
                        Value = xmlMessage
                    });

                    Assert.True(commandResponseItems != null && commandResponseItems.Count > 0);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Theory(DisplayName = "EnterLvn Ok, Enter Lvn Failed, Enter Lvn Error, Enter Viro Ok. No Database, only parsing and Answer/Outcome checking")]
        [InlineData(JMSEnelTwoBeatContants.EnterLvnResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterLvnResponseList to:company=\"edyna\" to:requestListIdentifier=\"25109001-55e1-421c-b9f8-59786e194f3c\" to:responseStatus=\"OK\" xmlns:to=\"http://twobeat.enel.com/enterlvn/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/enterlvn/types/1.1 EnterLVNResponse11.xsd \"><to:enterLvnResponse to:itemId=\"1\" to:operationType=\"InsertLVS\" to:replyId=\"25109001-55e1-421c-b9f8-59786e194f3c\" to:result=\"OK\"/></to:enterLvnResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterLvnResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterLvnResponseList to:company=\"edyna\" to:requestListIdentifier=\"25109001-55e1-421c-b9f8-59786e194f3c\" to:responseStatus=\"OK\" xmlns:to=\"http://twobeat.enel.com/enterlvn/types/1.2\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/enterlvn/types/1.2 EnterLVNResponse12.xsd \"><to:enterLvnResponse to:itemId=\"1\" to:operationType=\"InsertLVS\" to:replyId=\"25109001-55e1-421c-b9f8-59786e194f3c\" to:result=\"OK\"/></to:enterLvnResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterLvnResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterLvnResponseList to:company=\"edyna\" to:informationAboutTheError=\"The submitted XML that does not comply to the XSD (XML Schema)\" to:requestListIdentifier=\"25109001-55e1-421c-b9f8-59786e194f3c\" to:responseStatus=\"ERROR\" xmlns:to=\"http://twobeat.enel.com/enterlvn/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/enterlvn/types/1.1 EnterLVNResponse11.xsd \"></to:enterLvnResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterLvnResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterLvnResponseList to:company=\"edyna\" to:requestListIdentifier=\"\" to:responseStatus=\"FAILED\" xmlns:to=\"http://twobeat.enel.com/enterlvn/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/enterlvn/types/1.1 EnterLVNResponse11.xsd \"> <to:enterLvnResponse to:errorCode=\"EL05\" to:errorReason=\"LVS does not exist. The request from the external system references an LVS that does not exist in the TWOBEAT System.\" to:itemId=\"0\" to:operationType=\"InsertLVS\" to:replyId=\"25109001-55e1-421c-b9f8-59786e194f3c\" to:result=\"FAILED\" /></to:enterLvnResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterViroResponseQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><xs:enterViroResponseList xmlns:xs=\"http://twobeat.enel.com/enterviro/types/1.0\" xs:requestListIdentifier=\"1\" xs:responseStatus=\"OK\" xs:informationAboutTheError=\"\"><xs:enterViroResponse xs:replyId=\"25109001-55e1-421c-b9f8-59786e194f3c\" xs:itemId=\"1\" xs:result=\"OK\"/></xs:enterViroResponseList>")]
        public void ParseEnterResponseForLvnCommand(string queueName, string xmlMessage)
        {
            var commandIdToCheck = "25109001-55e1-421c-b9f8-59786e194f3c";

            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcEnelTwoBeat = BuildIEnelTwoBeatV1Service(uow);

                    List<InternalCommandV1> commandResponseItems = svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = queueName, Value = xmlMessage });

                    Assert.True(commandResponseItems != null && commandResponseItems.Count == 1);

                    switch (queueName)
                    {
                        case JMSEnelTwoBeatContants.EnterLvnResponseQueueName:
                            Assert.Contains(commandIdToCheck, commandResponseItems[0].OutcomeContent.Raw);
                            break;
                        default:
                            Assert.Contains(commandIdToCheck, commandResponseItems[0].RequestAnswerContent.Raw);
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

        [Theory(DisplayName = "PublishRRO1, PublishLoadProfileOnDaylightSavingsStartDay, PublishLoadProfileStandard, PublishLoadProfileOnDaylightSavingsEndDay, PublishViro, PublishCommissioning 1.0 vs 1.1")]
        [InlineData(JMSEnelTwoBeatContants.PublishLpEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"6964195\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-08-31T07:20:28.914+02:00\"><ns2:publishLp ns2:replyId=\"6964195\" ns2:itemId=\"0\" ns2:result=\"FAILED\" ns2:timestamp=\"2020-08-31T00:00:00.000+02:00\" ns2:meterSerialNumber=\"19B4E5MA800004985\" ns2:supplyPointId=\"IT250E60018999\" ns2:readDate=\"2020-08-31T00:00:00.000+02:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"N\" ns2:sampleFrequency=\"15\" ns2:externalErrorCode=\"ERNLP99\" ns2:externalErrorDescription=\"Generic Error\" ns2:recoverable=\"true\"/></ns2:publishLpList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishRroList xmlns:ns2=\"http://twobeat.enel.com/publishrro/types/1.0\" ns2:responseListIdentifier=\"1570814550420\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-10-11T19:22:30.420+02:00\"><ns2:publishRro ns2:replyId=\"7abd05d5-c833-45d1-b3c1-d06da2bb9182\" ns2:itemId=\"1\" ns2:result=\"OK\" ns2:timestamp=\"2019-10-11T19:22:30.419+02:00\" ns2:supplyPointId=\"IT005E00143204\" ns2:status=\"EXE\" ns2:meterSerialNumber=\"08T9M5C2416604050\"><ns2:billingData ns2:dataValidation=\"A\" ns2:billingDate=\"2019-10-09T17:27:16.000+02:00\"><ns2:importedActive ns2:t1=\"814.52\" ns2:t2=\"3655.4\" ns2:t3=\"9364.62\" ns2:t4=\"0.0\" ns2:total=\"13834.54\"/><ns2:importedReactive/><ns2:importedReactiveCapacitive ns2:t1=\"31239.44\" ns2:t2=\"6251.34\" ns2:t3=\"7254.1\" ns2:t4=\"0.0\" ns2:total=\"44744.88\"/><ns2:importedReactiveInductive ns2:t1=\"537.88\" ns2:t2=\"2717.74\" ns2:t3=\"7759.76\" ns2:t4=\"0.0\" ns2:total=\"11015.38\"/><ns2:importedMaxPower ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\"/><ns2:exportedActive ns2:t1=\"355220.26\" ns2:t2=\"74748.4\" ns2:t3=\"81977.98\" ns2:t4=\"0.0\" ns2:total=\"511946.64\"/><ns2:exportedReactive/><ns2:exportedReactiveCapacitive ns2:t1=\"102.74\" ns2:t2=\"112.44\" ns2:t3=\"78.74\" ns2:t4=\"0.0\" ns2:total=\"293.92\"/><ns2:exportedReactiveInductive ns2:t1=\"2063.86\" ns2:t2=\"1378.22\" ns2:t3=\"912.2\" ns2:t4=\"0.0\" ns2:total=\"4354.28\"/><ns2:exportedMaxPower ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\"/></ns2:billingData></ns2:publishRro></ns2:publishRroList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishDCEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishDailyClosureList xmlns:ns2=\"http://twobeat.enel.com/publishdailyclosure/types/1.0\" ns2:responseListIdentifier=\"c0b85f28561bdac4\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-02-10T04:08:38.000+01:00\" >\t<ns2:publishDailyClosure ns2:meterSerialNumber=\"08T9M5C2416606112\" ns2:supplyPointId=\"IT005E00131959\" ns2:itemId=\"1\" ns2:replyId=\"8316\" ns2:result=\"OK\" ns2:readDate=\"2020-02-10T00:33:31.000+01:00\" ns2:energyType=\"D1\" ns2:dataValidation=\"A\" ns2:timestamp=\"2020-02-10T04:08:38.000+01:00\"><ns2:samples ns2:sampleDate=\"2020-02-09T00:00:00.000+01:00\" ns2:sampleValues=\"987260$1223567$0$0$0$0$2210827\" ns2:idpmd=\"113\" ns2:idpmdDate=\"2020-02-09T21:17:13.000+01:00\" ns2:adpmd=\"428$844$0$0$0$0\"/></ns2:publishDailyClosure></ns2:publishDailyClosureList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishLpEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-30T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-30T11:54:04.000+01:00\" ns2:meterSerialNumber=\"04E1E5A2111283676\" ns2:supplyPointId=\"IT250E32462302\" ns2:readDate=\"2020-03-30T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-29T01:00:00.000+02:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|0$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0\"/></ns2:publishLp></ns2:publishLpList>")]
        //Test daylight 31/03
        [InlineData(JMSEnelTwoBeatContants.PublishLpEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.1\" ns2:responseListIdentifier=\"78642\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2025-02-28T10:53:48.742+01:00\"><ns2:publishLp ns2:replyId=\"78642\" ns2:itemId=\"25\" ns2:result=\"OK\" ns2:timestamp=\"2025-02-28T10:53:48.718+01:00\" ns2:meterSerialNumber=\"20R4E5KAA00011769\" ns2:supplyPointId=\"IT002E5383037A\" ns2:readDate=\"2024-06-25T20:35:34.000+02:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\" ns2:meterLastSampleDate=\"2024-06-25T20:36:25.000+02:00\" ns2:complete=\"true\"><ns2:publishLpSamples ns2:sampleDate=\"2024-03-31T00:00:00.000+01:00\" ns2:sampleValues=\"52|0$60|0$54|0$50|0$45|0$94|0$235|0$56|0$49|0$40|0$52|0$49|0$52|0$54|0$60|0$57|0$66|0$55|0$72|0$44|0$32|0$41|0$48|0$38|0$21|0$28|0$40|0$57|0$57|0$47|0$52|0$30|0$44|0$45|0$40|0$32|0$28|0$20|0$35|0$53|0$43|0$41|0$46|0$55|0$54|0$47|0$51|0$40|0$38|0$46|0$39|0$41|0$57|0$56|0$72|0$71|0$55|0$45|0$21|0$38|0$56|0$39|0$41|0$35|0$41|0$47|0$47|0$36|0$34|0$37|0$36|0$33|0$31|0$23|0$25|0$26|0$34|0$29|0$35|0$36|0$37|0$35|0$49|0$45|0$35|0$20|0$23|0$25|0$38|0$39|0$24|0$17|0\"/></ns2:publishLp></ns2:publishLpList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishLpEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-25T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-25T11:54:04.000+01:00\" ns2:meterSerialNumber=\"04E1E5A2111283676\" ns2:supplyPointId=\"IT250E32462302\" ns2:readDate=\"2020-03-25T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-26T01:00:00.000+02:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|0$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0\"/></ns2:publishLp></ns2:publishLpList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishLpEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"564\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-10-26T05:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"564\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-10-26T11:54:04.000+01:00\" ns2:meterSerialNumber=\"04E1E5A2111283676\" ns2:supplyPointId=\"IT250E32462302\" ns2:readDate=\"2020-10-26T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-10-25T00:00:00.000+01:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|1$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0$402|0$451|0$450|0$413|0\"/></ns2:publishLp></ns2:publishLpList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishViroQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishViroList xmlns:ns2=\"http://twobeat.enel.com/publishviro/types/1.0\" ns2:responseListIdentifier=\"528\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2021-03-12T10:25:41.137+01:00\"><ns2:publishViro ns2:itemId=\"0\" ns2:replyId=\"a4a4df50-aa87-45d3-920e-3566158891cf\" ns2:supplyPointId=\"DPLAB0500\" ns2:meterSerialNumber=\"07I1E5P2102017085\" ns2:status=\"EXE\" ns2:readingDate=\"2021-03-12T10:11:09.000+01:00\" ns2:ntvd=\"1\" ns2:result=\"OK\" ns2:timestamp=\"2021-03-12T10:25:41.137+01:00\"><ns2:phaseR ns2:tshv=\"0\" ns2:tavv=\"212\" ns2:tlov=\"1158\" ns2:nshv=\"0\" ns2:navv=\"3\" ns2:nlov=\"4\"><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-09T16:06:55.000+01:00\" ns2:duration=\"21\"/><ns2:voltageInterruptionEvent ns2:type=\"PF\" ns2:dateTime=\"2021-03-10T17:54:53.000+01:00\" ns2:duration=\"1\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:22:43.000+01:00\" ns2:duration=\"64\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:25:02.000+01:00\" ns2:duration=\"127\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:31:18.000+01:00\" ns2:duration=\"315\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:41:46.000+01:00\" ns2:duration=\"297\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:51:43.000+01:00\" ns2:duration=\"266\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T08:02:27.000+01:00\" ns2:duration=\"280\"/></ns2:phaseR><ns2:phaseS ns2:tshv=\"0\" ns2:tavv=\"212\" ns2:tlov=\"1158\" ns2:nshv=\"0\" ns2:navv=\"3\" ns2:nlov=\"4\"><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-09T16:06:55.000+01:00\" ns2:duration=\"21\"/><ns2:voltageInterruptionEvent ns2:type=\"PF\" ns2:dateTime=\"2021-03-10T17:54:53.000+01:00\" ns2:duration=\"1\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:22:43.000+01:00\" ns2:duration=\"64\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:25:02.000+01:00\" ns2:duration=\"127\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:31:18.000+01:00\" ns2:duration=\"315\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:41:46.000+01:00\" ns2:duration=\"297\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:51:43.000+01:00\" ns2:duration=\"266\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T08:02:27.000+01:00\" ns2:duration=\"280\"/></ns2:phaseS><ns2:phaseT ns2:tshv=\"0\" ns2:tavv=\"212\" ns2:tlov=\"1158\" ns2:nshv=\"0\" ns2:navv=\"3\" ns2:nlov=\"4\"><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-09T16:06:55.000+01:00\" ns2:duration=\"21\"/><ns2:voltageInterruptionEvent ns2:type=\"PF\" ns2:dateTime=\"2021-03-10T17:54:53.000+01:00\" ns2:duration=\"1\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:22:43.000+01:00\" ns2:duration=\"64\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:25:02.000+01:00\" ns2:duration=\"127\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:31:18.000+01:00\" ns2:duration=\"315\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:41:46.000+01:00\" ns2:duration=\"297\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T07:51:43.000+01:00\" ns2:duration=\"266\"/><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2021-03-11T08:02:27.000+01:00\" ns2:duration=\"280\"/></ns2:phaseT>	</ns2:publishViro></ns2:publishViroList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"08I4E5Q2104204952\" ns2:supplyPointId=\"00007E06004135\" ns2:commissioningDate=\"2019-08-19T08:46:30.813+02:00\" ns2:meterStatus=\"RAG\" ns2:result=\"OK\" ns2:timestamp=\"2019-08-19T08:46:30.859+02:00\"/></ns2:publishCommissioningList>")]
        [InlineData(JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.1\" ns2:responseListIdentifier=\"4099014054622736\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2021-10-12T18:03:42.736+02:00\"><ns2:publishCommissioning ns2:replyId=\"1\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"21E4E5KE101351879\" ns2:supplyPointId=\"IT024E00437975\" ns2:commissioningDate=\"2021-10-12T18:03:42.715+02:00\" ns2:meterStatus=\"RAG\" ns2:lineOfCommunication=\"S\" ns2:invertedPhaseFlag=\"false\" ns2:sourceOfCommissioning=\"PLC\" ns2:result=\"OK\" ns2:timestamp=\"2021-10-12T18:03:42.736+02:00\"/></ns2:publishCommissioningList>")]
        public void ParsePublishEvent(string queueName, string xmlMessage)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    //TODO [METRICS] ParsePublishEvent Two Beat
                    MdmMetricsFactoryStub metricsFactory = (MdmMetricsFactoryStub)uow.Context.MetricsFactory;

                    var testMetrics = false;
                    if (queueName == JMSEnelTwoBeatContants.PublishLpEventQueueName)
                    {
                        testMetrics = true;
                        metricsFactory.Settings.ProcessingAndExportEnabled = true;
                        metricsFactory.Settings.EnelMeterLoadProfileAcquiredMessagesMetricEnabled = true;
                        metricsFactory.Settings.EnelMeterLoadProfileInsertedItemsMetricEnabled = true;
                    }
                    else if (queueName == JMSEnelTwoBeatContants.PublishDCEventQueueName)
                    {
                        testMetrics = true;
                        metricsFactory.Settings.ProcessingAndExportEnabled = true;
                        metricsFactory.Settings.EnelMeterReadingInsertedItemsMetricEnabled = true;
                    }

                    if (testMetrics)
                    {
                        metricsFactory.ForceReload();
                    }

                    var svcEnelTwoBeat = BuildIEnelTwoBeatV1Service(uow);

                    svcEnelTwoBeat.ParsePublishEvent(new QueueTextMessageV1() { QueueName = queueName, Value = xmlMessage });

                    if (testMetrics)
                    {
                        uow.Metrics.ForceFlush();
                    }

                    if (queueName == JMSEnelTwoBeatContants.PublishLpEventQueueName)
                    {
                        if (xmlMessage.Contains("ERNLP99"))
                        {
                            Assert.Empty(metricsFactory.InMemoryExportedItems);
                        }
                        else
                        {
                            foreach (var metricPoint in metricsFactory.InMemoryExportedItems[0].GetMetricPoints())
                            {
                                Assert.Equal(1, metricPoint.GetSumLong());
                            }
                        }
                    }
                    else if (queueName == JMSEnelTwoBeatContants.PublishDCEventQueueName)
                    {
                        foreach (var metricPoint in metricsFactory.InMemoryExportedItems[0].GetMetricPoints())
                        {
                            Assert.Equal(3, metricPoint.GetSumLong());
                        }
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

        [Theory(DisplayName = "PublishCommissioning_Ok, PublishCommissioning_Failed")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"08I4E5Q2104204952\" ns2:supplyPointId=\"00007E06004135\" ns2:commissioningDate=\"2019-08-19T08:46:30.813+02:00\" ns2:meterStatus=\"RAG\" ns2:result=\"OK\" ns2:timestamp=\"2019-08-19T08:46:30.859+02:00\"/></ns2:publishCommissioningList>")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"08I4E5Q2104204952\" ns2:supplyPointId=\"00007E06004135\" ns2:commissioningDate=\"2019-08-19T08:46:30.813+02:00\" ns2:meterStatus=\"RAG\" ns2:result=\"FAILED\" ns2:errorCode=\"ERX1\" ns2:errorReason=\"Generic error on Publish Commissioning\" ns2:timestamp=\"2019-08-19T08:46:30.859+02:00\"/></ns2:publishCommissioningList>")]
        public void ParsePublishCommissioning(string xmlMessage)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {
                    var svcEnelTwoBeat = BuildIEnelTwoBeatV1Service(uow);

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

                    svcEnelTwoBeat.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage });

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Check all samples Ok and aggregated volume.")]
        public void MILPQComputedColumnsFromPublishLp_AllSamplesOk()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-25T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-25T11:54:04.000+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2020-03-25T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-26T01:00:00.000+02:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|0$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);


            Assert.True(mIlpq.NCO == 96);
            Assert.True(mIlpq.NCE == 0);
            Assert.True(mIlpq.NCK == 0);
            Assert.True(mIlpq.NCG == 0);
            Assert.True(mIlpq.AVOL == 43175);
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Typical load profile for current day, full string. Check that 3 samples are Ok, 93 samples are Null and aggregated volume.")]
        public void M_ILPQComputedColumnsFromPublishLp_LoadProfileForCurrentDay_FullLoadProfile()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-25T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-25T11:54:04.000+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2020-03-25T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-26T01:00:00.000+02:00\" ns2:sampleValues=\"301|0$302|0$303|0$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);

            Assert.True(mIlpq.NCO == 3);
            Assert.True(mIlpq.NCE == 93);
            Assert.True(mIlpq.NCK == 0);
            Assert.True(mIlpq.NCG == 0);
            Assert.True(mIlpq.AVOL == 906);
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Typical load profile for current day, short string (only samples containing a value). Check that 3 samples are Ok, 93 samples are Null and aggregated volume.")]
        public void M_ILPQComputedColumnsFromPublishLp_LoadProfileForCurrentDay_OnlySamplesWithValue()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-25T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-25T11:54:04.000+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2020-03-25T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-26T01:00:00.000+02:00\" ns2:sampleValues=\"301|0$302|0$303|0\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);

            Assert.True(mIlpq.NCO == 3);
            Assert.True(mIlpq.NCE == 93);
            Assert.True(mIlpq.NCK == 0);
            Assert.True(mIlpq.NCG == 0);
            Assert.True(mIlpq.AVOL == 906);
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Partial Load profile for the Daylight savings end day, received in the same day. Check that 100 samples are checked: 3 sample Ok, 97 samples Null.")]
        public void M_ILPQComputedColumnsFromPublishLp_LoadProfileForCurrentDay_DSTEndDay()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-10-27T00:50:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2019-10-27T00:50:31.229+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2019-10-27T04:32:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2019-10-27T00:00:00.000+02:00\" ns2:sampleValues=\"301|0$302|0$303|0$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|$|\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);

            Assert.True(mIlpq.NCO == 3);
            Assert.True(mIlpq.NCE == 97);
            Assert.True(mIlpq.NCK == 0);
            Assert.True(mIlpq.NCG == 0);
            Assert.True(mIlpq.AVOL == 906);
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Check that 3 samples are Null and aggregated volume.")]
        public void M_ILPQComputedColumnsFromPublishLp_SomeSamplesNull()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-25T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-25T11:54:04.000+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2020-03-25T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-26T01:00:00.000+02:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|0$420|0$|$415|0$|$417|0$|$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);

            Assert.True(mIlpq.NCO == 93);
            Assert.True(mIlpq.NCE == 3);
            Assert.True(mIlpq.NCK == 0);
            Assert.True(mIlpq.NCG == 0);
            Assert.True(mIlpq.AVOL == 41917);
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Check that 2 samples are Invalid and aggregated volume.")]
        public void M_ILPQComputedColumnsFromPublishLp_SomeSamplesInvalid()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-25T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-25T11:54:04.000+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2020-03-25T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-26T01:00:00.000+02:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|3$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|3$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);

            Assert.True(mIlpq.NCO == 94);
            Assert.True(mIlpq.NCE == 0);
            Assert.True(mIlpq.NCK == 2);
            Assert.True(mIlpq.NCG == 0);
            Assert.True(mIlpq.AVOL == 43175);
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Load Profile for the Daylight savings end day (100 samples). Check all samples Ok and aggregated volume.")]
        public void M_ILPQComputedColumnsFromPublishLp_DSTEndDay()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-10-28T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2019-10-28T12:26:31.229+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2019-10-28T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2019-10-27T00:00:00.000+02:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|0$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0$325|0$402|0$436|0$471|0\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);

            Assert.True(mIlpq.NCO == 100);
            Assert.True(mIlpq.NCE == 0);
            Assert.True(mIlpq.NCK == 0);
            Assert.True(mIlpq.NCG == 0);
            Assert.True(mIlpq.AVOL == 44809);
        }

        [Fact(DisplayName = "M_ILPQ: test computed columns NCO, NCK, NCE, NCG, AVOL. Start from PublishLP. Load Profile for the Daylight savings end day (100 samples). Check all samples Ok and aggregated volume.")]
        public void MILPQComputedColumnsFromPublishOutageLongerThan1Minute()
        {
            var xmlMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-10-28T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2019-10-28T12:26:31.229+01:00\" ns2:meterSerialNumber=\"0123456789\" ns2:supplyPointId=\"0123456789101112\" ns2:readDate=\"2019-10-28T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2019-10-27T00:00:00.000+02:00\" ns2:sampleValues=\"357|2$420|2$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|0$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0$428|0$417|0$415|0$413|0$325|0$402|0$436|0$471|0\"/></ns2:publishLp></ns2:publishLpList>";

            var mIlpq = ParsePublishLpForMELPQComputedColumnsCheck(xmlMessage);

            Assert.True(mIlpq.NCO == 98);
            Assert.True(mIlpq.NCE == 0);
            Assert.True(mIlpq.NCK == 0);
            Assert.True(mIlpq.NCG == 2);
            Assert.True(mIlpq.AVOL == 44809);
        }

        private M_ILPQ ParsePublishLpForMELPQComputedColumnsCheck(string xmlMessage)
        {
            M_ILPQ mIlpq = null;

            string sampleDateStr = xmlMessage.Substring(xmlMessage.IndexOf("ns2:sampleDate=") + 16, 29);
            DateTime sampleDate = DateTime.Parse(sampleDateStr);

            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                uow.Transactional(inTransaction =>
                {

                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                    var svcEnelTwoBeat = BuildIEnelTwoBeatV1Service(uow);

                    svcEnelTwoBeat.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishLpEventQueueName, Value = xmlMessage });

                    var sinfo = SampleORM.BuildSampleSINFO();
                    var createdSinfo = SINFODB.Create(sinfo, uow);

                    var mseC = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, createdSinfo.IDN, "0123456789");
                    var createdMse = MSEDB.Create(mseC, uow);

                    var ute = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, createdSinfo.IDN);
                    var createdUte = UTEDB.Create(ute, uow);

                    var mmu = SampleORM.BuildSampleMMU(createdUte, createdMse, uow.Context);
                    mmu.DMON = DateTime.Today.AddDays(-100);
                    var createdMmu = MMUDB.Create(mmu, uow);

                    var mms = SampleORM.BuildSampleMMS(createdUte, createdMse, createdMmu, uow.Context);
                    mms.DTIN = DateTime.Today.AddDays(-100);
                    var createdMms = MMSDB.Create(mms, uow);
                    var mtm = SampleORM.BuildSampleMTM(createdUte, uow.Context);
                    mms.DTIN = DateTime.Today.AddDays(-100);
                    var createdMtm = MTMDB.Create(mtm, uow);




                    var repoQuarterHour = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repoBufQuarterHour = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                    var repoExportQuarterHour = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };

                    var svcQuarterHourLoadProfile = new QuarterHourLoadProfileV1Service(repoQuarterHour, repoBufQuarterHour, repoMdmM, repoExportQuarterHour, repoCompanySettings)
                    { UnitOfWork = uow };

                    svcQuarterHourLoadProfile.WorkFlowManager_PerformInsertIntoProcessingTableAsync(100, 1, CancellationToken.None).Wait();
                    svcQuarterHourLoadProfile.WorkFlowManager_PerformPrevalidationBaseAsync(100, 1, CancellationToken.None).Wait();
                    svcQuarterHourLoadProfile.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(100, 1, CancellationToken.None).Wait();

                    mIlpq = M_ILPQDB.Load(new M_ILPQKEY()
                    {
                        IDN = mseC.IDN,
                        KSE = mseC.KSE,
                        DTQ = sampleDate,
                        TYPQ = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import
                    }, uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }

            return mIlpq;
        }

        [Theory()]
        [InlineData(MdmCommandCode.AddSubstationToHes, "290634", null, null, null, "VERONA", "VERONA")]
        [InlineData(MdmCommandCode.UpdateSubstationToHes, "290634", null, null, null, "VERONA", "VERONA")]
        [InlineData(MdmCommandCode.RemoveSubstationFromHes, "290634", null, null, null, "VERONA", "VERONA")]
        [InlineData(MdmCommandCode.AddTransformerToHes, "290634", "290634-TR1", null, null, null, null)]
        [InlineData(MdmCommandCode.RemoveTransformerFromHes, null, "290634-TR1", null, null, null, null)]
        [InlineData(MdmCommandCode.AddSupplyPointToTransformerLinkToHes, null, "290634-TR1", "IT024E00181571", "07I1E5P2102019395", null, null)]
        [InlineData(MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, null, "290634-TR1", "IT024E00181571", "07I1E5P2102019395", null, null)]
        public void EnterLvnRequest(string commandCode, string substationCode, string transformerCode, string supplyPointId, string meterSerialNumber, string geographicalAreaCode, string location)
        {
            var DefaultGeographicalAreaCodeForLvnForMegareti = "VERONA";
            var DefaultLocationForLvnForMegareti = "VERONA";
            var DefaultStreetForLvn = "VIA SIRIA";
            var DefaultHouseNumberForLvn = "96";

            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, meterSerialNumber, supplyPointId, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);

                    string rawContent = null;
                    var requestId = Guid.NewGuid();
                    var geoCode = geographicalAreaCode.IfNullOrWhiteSpace(() => DefaultGeographicalAreaCodeForLvnForMegareti);
                    var loc = location.IfNotNullOrWhiteSpace(() => DefaultLocationForLvnForMegareti);

                    var m_cmd = new M_CMD()
                    {
                        IDN = setupIdn,
                        KCMD = SampleORM.SampleKey6Numbers,
                        TSRC = MdmCommandSource.Standalone,
                        DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(commandCode),
                        FST = MdmCommandStatus.New,
                        DTR = DateTime.Now,
                        HESTKT = requestId,
                        FPY = true,
                    };

                    var m_scmd = new M_SCMD()
                    {
                        IDN = setupIdn,
                        KSCMD = m_cmd.KCMD,
                        KS = MdmServiceKind.Electric,
                        DKEY = m_cmd.DKEY,
                        SRC = MdmErpCode.Tamm,
                        REQID = requestId.ToString(),
                        DTE = DateTime.Now.AddMinutes(90),
                        FST = MdmStandAloneCommandStatus.Created,
                        UCS = SampleORM.SampleUPS,
                        UCD = DateTime.Now.AddMinutes(-1),
                    };

                    switch (commandCode)
                    {
                        case MdmCommandCode.AddSubstationToHes:
                            m_scmd.TTYP = MdmCommandTargetKind.Substation;
                            m_scmd.TID = substationCode;

                            var addLvs = new AddSubstationToHesElectricCommandContentExtendedV1()
                            {
                                GeographicalAreaCode = geoCode,
                                HouseNumber = DefaultHouseNumberForLvn,
                                Location = loc,
                                Street = DefaultStreetForLvn,
                                SubstationCode = substationCode,
                                SubstationDescription = $"{loc} - {substationCode}"
                            };
                            rawContent = addLvs.SerializeAsJson(uow.Context);
                            break;

                        case MdmCommandCode.UpdateSubstationToHes:
                            m_scmd.TTYP = MdmCommandTargetKind.Substation;
                            m_scmd.TID = substationCode;

                            var updLvs = new UpdateSubstationToHesElectricCommandContentExtendedV1()
                            {
                                GeographicalAreaCode = geoCode,
                                HouseNumber = DefaultHouseNumberForLvn,
                                Location = $"{loc} UPD",
                                Street = $"{DefaultStreetForLvn} UPD",
                                SubstationCode = substationCode,
                                SubstationDescription = $"{loc} - {substationCode}"
                            };
                            rawContent = updLvs.SerializeAsJson(uow.Context);
                            break;
                        case MdmCommandCode.RemoveSubstationFromHes:
                            m_scmd.TTYP = MdmCommandTargetKind.Substation;
                            m_scmd.TID = substationCode;

                            var remLvs = new RemoveSubstationFromHesElectricCommandContentExtendedV1()
                            {

                            };
                            rawContent = remLvs.SerializeAsJson(uow.Context);
                            break;

                        case MdmCommandCode.AddTransformerToHes:
                            m_scmd.TTYP = MdmCommandTargetKind.Transformer;
                            m_scmd.TID = transformerCode;

                            var addLvt = new AddTransformerToHesElectricCommandContentExtendedV1()
                            {
                                SubstationExternalId = substationCode,
                                TransformerCode = transformerCode,
                                TransformerTechnology = null
                            };
                            rawContent = addLvt.SerializeAsJson(uow.Context);
                            break;

                        case MdmCommandCode.RemoveTransformerFromHes:
                            m_scmd.TTYP = MdmCommandTargetKind.Transformer;
                            m_scmd.TID = transformerCode;

                            var remLvt = new RemoveTransformerFromHesElectricCommandContentExtendedV1()
                            {

                            };
                            rawContent = remLvt.SerializeAsJson(uow.Context);
                            break;

                        case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                            m_scmd.TTYP = MdmCommandTargetKind.Transformer;
                            m_scmd.TID = transformerCode;

                            m_cmd.KSE = cmdSetup.Mse.KSE;
                            m_scmd.CODUTE = cmdSetup.Ute.CODUTE;
                            m_scmd.KUT = cmdSetup.Ute.KUT;

                            var addSpLvt = new AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1()
                            {

                            };
                            rawContent = addSpLvt.SerializeAsJson(uow.Context);
                            break;

                        case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                            m_scmd.TTYP = MdmCommandTargetKind.Transformer;
                            m_scmd.TID = transformerCode;

                            m_cmd.KSE = cmdSetup.Mse.KSE;
                            m_scmd.CODUTE = cmdSetup.Ute.CODUTE;
                            m_scmd.KUT = cmdSetup.Ute.KUT;

                            var remSpLvt = new RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1()
                            {

                            };
                            rawContent = remSpLvt.SerializeAsJson(uow.Context);
                            break;

                        default:
                            throw new NotImplementedException($"MdmCommandCode {commandCode} not implemented yet! Test failure.");
                    }

                    m_cmd.DAT = rawContent;
                    m_scmd.DAT = rawContent;

                    SampleORM.CreateSampleM_CMD(m_cmd, uow);
                    SampleORM.CreateSampleM_SCMD(m_scmd, uow);

                    var enqueueForhesCmds = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == commandCode);

                    Assert.True(enqueueForhesCmds != null && enqueueForhesCmds.Count() == 1 && !enqueueForhesCmds.ElementAt(0).EnqueuingResponse.HesQueueMessage.Value.IsNullOrWhiteSpace());

                    LoggerManager.GetInstance().WriteAllInfo($"Command {commandCode}: Xml message for BEAT:{Environment.NewLine}{enqueueForhesCmds.ElementAt(0).EnqueuingResponse.HesQueueMessage.Value}");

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
        [InlineData("IT024E00181571", "07I1E5P2102019395")]
        public void EnterViroRequest(string supplyPointId, string meterSerialNumber)
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, null, null, repoEnelTwoBeatXml);

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, meterSerialNumber, supplyPointId, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);
                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatTechnicalDataInterfaceRemoteManagementSystem);

                    string rawContent = null;
                    var requestId = Guid.NewGuid();
                    var commandCode = MdmCommandCode.InterruptionsReading;

                    var m_cmd = new M_CMD()
                    {
                        IDN = setupIdn,
                        KCMD = SampleORM.SampleKey6Numbers,
                        TSRC = MdmCommandSource.Standalone,
                        DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(commandCode),
                        FST = MdmCommandStatus.New,
                        KSE = cmdSetup.Mse.KSE,
                        DTR = DateTime.Now,
                        HESTKT = requestId,
                        FPY = true,
                    };

                    var m_scmd = new M_SCMD()
                    {
                        IDN = setupIdn,
                        KSCMD = m_cmd.KCMD,
                        KS = MdmServiceKind.Electric,
                        DKEY = m_cmd.DKEY,
                        SRC = MdmErpCode.Tamm,
                        CODUTE = supplyPointId,
                        REQID = requestId.ToString(),
                        DTE = DateTime.Now.AddMinutes(90),
                        FST = MdmStandAloneCommandStatus.Created,
                        UCS = SampleORM.SampleUPS,
                        UCD = DateTime.Now.AddMinutes(-1),
                    };

                    m_scmd.TTYP = MdmCommandTargetKind.Meter;
                    m_scmd.TID = meterSerialNumber;

                    var enterViro = new InterruptionsReadingElectricCommandContentExtendedV1()
                    {
                        Period = MdmInterruptionsReadingPeriod.Current
                    };
                    rawContent = enterViro.SerializeAsJson(uow.Context);

                    m_cmd.DAT = rawContent;
                    m_scmd.DAT = rawContent;

                    SampleORM.CreateSampleM_CMD(m_cmd, uow);
                    SampleORM.CreateSampleM_SCMD(m_scmd, uow);

                    var enqueueForhesCmds = serviceWo.EnqueueForHes()?.Where(x => x.Command.Code == commandCode);

                    Assert.True(enqueueForhesCmds != null && enqueueForhesCmds.Count() == 1 && !enqueueForhesCmds.ElementAt(0).EnqueuingResponse.HesQueueMessage.Value.IsNullOrWhiteSpace());

                    LoggerManager.GetInstance().WriteAllInfo($"Command {commandCode}: Xml message for BEAT:{Environment.NewLine}{enqueueForhesCmds.ElementAt(0).EnqueuingResponse.HesQueueMessage.Value}");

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
        [InlineData("EnterLpoInput;EnterLpoOutput;AcquireLPExecution;EnterGisDataInput;EnterGisDataOutput", "EnterLpoInput", true)]
        [InlineData("EnterLpoInput|EnterLpoOutput|AcquireLPExecution|EnterGisDataInput|EnterGisDataOutput", "EnterLpoInput", true)]
        [InlineData("EnterLpoInput,|EnterLpoOutput,|AcquireLPExecution,|EnterGisDataInput,|EnterGisDataOutput,", "EnterLpoInput", true)]
        [InlineData("EnterLpoInput,1|EnterLpoOutput,|AcquireLPExecution,|EnterGisDataInput,|EnterGisDataOutput,", "EnterLpoInput", true)]
        [InlineData("EnterLpoInput,1|EnterLpoOutput,|AcquireLPExecution,|EnterGisDataInput,|EnterGisDataOutput,", "OtherQueue", false)]
        public void IsQueueEnabled(string queueSettings, string queue, bool expected)
        {
            AssertTrue(EnelTwoBeatV1Service.IsQueueEnabled(queue, queueSettings) == expected);
        }
    }
}
