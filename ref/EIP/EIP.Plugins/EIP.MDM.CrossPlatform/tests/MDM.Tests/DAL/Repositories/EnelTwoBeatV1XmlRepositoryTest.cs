using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnelTwoBeatV1XmlRepositoryTest : MdmParallelTester
    {
        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCmoList xmlns:ns2=\"http://twobeat.enel.com/publishcmo/types/1.0\" ns2:responseListIdentifier=\"8f426a11-9a08-4beb-be3e-ff81896b0762\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-05T15:45:15.456+02:00\"><ns2:publishCmo ns2:replyId=\"100a-asdf-1234-adsf-0100\" ns2:itemId=\"1\" ns2:result=\"OK\" ns2:timestamp=\"2019-08-05T15:44:30.000+02:00\" ns2:workOrderTypeCode=\"ATT\" ns2:supplyPointId=\"IT000E00000006\" ns2:status=\"EXE\" ns2:normalStatusWord=\"1000010011001001\" ns2:extendedStatusWord=\"0100000000000000\" ns2:executionDate=\"2019-08-05T15:44:30.000+02:00\" ns2:executionStatus=\"O\" ns2:meterSerialNumber=\"17T4E5A2414236075\" ns2:partialProgramming=\"false\"><ns2:billingData ns2:billingDate=\"2019-08-05T15:38:37.000+02:00\"><ns2:importedActive ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\" ns2:total=\"0.0\"/><ns2:importedReactive/><ns2:importedReactiveCapacitive/><ns2:importedReactiveInductive ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\" ns2:total=\"0.0\"/><ns2:importedMaxPower ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\"/></ns2:billingData></ns2:publishCmo></ns2:publishCmoList>")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:publishCmoList to:company=\"Enel\" to:currentDate=\"2001-12-31T12:00:00\" to:numberOfRecords=\"1\" to:responseListIdentifier=\"\" xmlns:to=\"http://twobeat.enel.com/publishcmo/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/publishcmo/types/1.1 PublishCMO1.1.xsd \"> <to:publishCmo to:executionDate=\"2001-12-31T12:00:00\" to:executionStatus=\"O\" to:extendedStatusWord=\"000000000000000000100000000000000000000000000001\" to:itemId=\"10\" to:meterSerialNumber=\"UAAEEDN09200000070\" to:normalStatusWord=\"1000000011000000\" to:partialProgramming=\"false\" to:replyId=\"CIT_02_0003\" to:result=\"OK\" to:status=\"EXE\" to:supplyPointId=\"860412000046\" to:timestamp=\"2019-03-21T12:00:00\" to:workOrderTypeCode=\"905\"> <to:billingData to:billingDate=\"2001-12-31T12:00:00\"> <to:importedActive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedReactive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedReactiveCapacitive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedReactiveInductive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedMaxPower to:max=\"0.0\" to:maxDate=\"2001-12-31T12:00:00\" to:t1=\"0.0\" to:t1Date=\"2001-12-31T12:00:00\" to:t2=\"0.0\" to:t2Date=\"2001-12-31T12:00:00\" to:t3=\"0.0\" to:t3Date=\"2001-12-31T12:00:00\" to:t4=\"0.0\" to:t4Date=\"2001-12-31T12:00:00\" to:t5=\"0.0\" to:t5Date=\"2001-12-31T12:00:00\" to:t6=\"0.0\" to:t6Date=\"2001-12-31T12:00:00\" /> <to:exportedActive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedReactive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedReactiveCapacitive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedReactiveInductive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedMaxPower to:max=\"0.0\" to:maxDate=\"2001-12-31T12:00:00\" to:t1=\"0.0\" to:t1Date=\"2001-12-31T12:00:00\" to:t2=\"0.0\" to:t2Date=\"2001-12-31T12:00:00\" to:t3=\"0.0\" to:t3Date=\"2001-12-31T12:00:00\" to:t4=\"0.0\" to:t4Date=\"2001-12-31T12:00:00\" to:t5=\"0.0\" to:t5Date=\"2001-12-31T12:00:00\" to:t6=\"0.0\" to:t6Date=\"2001-12-31T12:00:00\" /> </to:billingData> </to:publishCmo> </to:publishCmoList>")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?> <to:publishCmoList to:company=\"Enel\" to:currentDate=\"2001-12-31T12:00:00\" to:numberOfRecords=\"1\" to:responseListIdentifier=\"\" xmlns:to=\"http://twobeat.enel.com/publishcmo/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/publishcmo/types/1.1 PublishCMO1.1.xsd \"> <to:publishCmo to:executionDate=\"2001-12-31T12:00:00\" to:executionStatus=\"O\" to:extendedStatusWord=\"000000000000000000100000000000000000000000000001\" to:itemId=\"10\" to:meterSerialNumber=\"UAAEEDN09200000070\" to:normalStatusWord=\"1000000011000000\" to:partialProgramming=\"false\" to:replyId=\"CIT_02_0003\" to:result=\"OK\" to:status=\"ERR\" to:errorCode=\"CM99\"		 to:supplyPointId=\"860412000046\" to:timestamp=\"2019-03-21T12:00:00\" to:workOrderTypeCode=\"905\">		 </to:publishCmo> </to:publishCmoList>")]
        public void EnelTwoBeatXml_ParsePublishCmo(string publishCmo)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository();

                    List<InternalCommandV1> outcome = repo.ParsePublishCmoForInternalCommands(publishCmo);

                    Assert.True(outcome.Count == 1);
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:publishCmoList to:company=\"Enel\" to:currentDate=\"2001-12-31T12:00:00\" to:numberOfRecords=\"1\" to:responseListIdentifier=\"\" xmlns:to=\"http://twobeat.enel.com/publishcmo/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/publishcmo/types/1.1 PublishCMO1.1.xsd \"> <to:publishCmo to:executionDate=\"2001-12-31T12:00:00\" to:executionStatus=\"O\" to:extendedStatusWord=\"000000000000000000100000000000000000000000000001\" to:itemId=\"10\" to:meterSerialNumber=\"UAAEEDN09200000070\" to:normalStatusWord=\"1000000011000000\" to:partialProgramming=\"false\" to:replyId=\"CIT_02_0003\" to:result=\"OK\" to:status=\"EXE\" to:supplyPointId=\"860412000046\" to:timestamp=\"2019-03-21T12:00:00\" to:workOrderTypeCode=\"905\"> <to:billingData to:billingDate=\"2001-12-31T12:00:00\"> <to:importedActive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedReactive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedReactiveCapacitive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedReactiveInductive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:importedMaxPower to:max=\"0.0\" to:maxDate=\"2001-12-31T12:00:00\" to:t1=\"0.0\" to:t1Date=\"2001-12-31T12:00:00\" to:t2=\"0.0\" to:t2Date=\"2001-12-31T12:00:00\" to:t3=\"0.0\" to:t3Date=\"2001-12-31T12:00:00\" to:t4=\"0.0\" to:t4Date=\"2001-12-31T12:00:00\" to:t5=\"0.0\" to:t5Date=\"2001-12-31T12:00:00\" to:t6=\"0.0\" to:t6Date=\"2001-12-31T12:00:00\" /> <to:exportedActive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedReactive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedReactiveCapacitive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedReactiveInductive to:t1=\"0.0\" to:t2=\"0.0\" to:t3=\"0.0\" to:t4=\"0.0\" to:t5=\"0.0\" to:t6=\"0.0\" to:total=\"0.0\" /> <to:exportedMaxPower to:max=\"0.0\" to:maxDate=\"2001-12-31T12:00:00\" to:t1=\"0.0\" to:t1Date=\"2001-12-31T12:00:00\" to:t2=\"0.0\" to:t2Date=\"2001-12-31T12:00:00\" to:t3=\"0.0\" to:t3Date=\"2001-12-31T12:00:00\" to:t4=\"0.0\" to:t4Date=\"2001-12-31T12:00:00\" to:t5=\"0.0\" to:t5Date=\"2001-12-31T12:00:00\" to:t6=\"0.0\" to:t6Date=\"2001-12-31T12:00:00\" /> </to:billingData> </to:publishCmo> </to:publishCmoList>")]
        public void EnelTwoBeatXml_ParsePublishCmoForReadingFilled(string publishCmo)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository();

                    List<InternalReadingRawDataV1> internalReadings = repo.ParsePublishCmoForReadings(publishCmo, false);

                    Assert.Equal(8, internalReadings.Count);
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?> <to:publishCmoList to:company=\"Enel\" to:currentDate=\"2001-12-31T12:00:00\" to:numberOfRecords=\"1\" to:responseListIdentifier=\"\" xmlns:to=\"http://twobeat.enel.com/publishcmo/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/publishcmo/types/1.1 PublishCMO1.1.xsd \"> <to:publishCmo to:executionDate=\"2001-12-31T12:00:00\" to:executionStatus=\"O\" to:extendedStatusWord=\"000000000000000000100000000000000000000000000001\" to:itemId=\"10\" to:meterSerialNumber=\"UAAEEDN09200000070\" to:normalStatusWord=\"1000000011000000\" to:partialProgramming=\"false\" to:replyId=\"CIT_02_0003\" to:result=\"OK\" to:status=\"ERR\" to:errorCode=\"CM99\"		 to:supplyPointId=\"860412000046\" to:timestamp=\"2019-03-21T12:00:00\" to:workOrderTypeCode=\"905\">		 </to:publishCmo> </to:publishCmoList>")]
        public void EnelTwoBeatXml_ParsePublishCmoForReadingEmpty(string publishCmo)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository();

                    List<InternalReadingRawDataV1> internalReadings = repo.ParsePublishCmoForReadings(publishCmo, false);

                    Assert.Empty(internalReadings);
                });
            }
        }

        [Theory]
        [InlineData(JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterRroResponseList xmlns:ns2=\"http://twobeat.enel.com/enterrro/types/1.0\" ns2:requestListIdentifier=\"43a3a52e-e5e0-40c2-92f2-a7e1912940dc\" ns2:responseStatus=\"OK\"><ns2:enterRroResponse ns2:replyId=\"43a3a52e-e5e0-40c2-92f2-a7e1912940dc\" ns2:itemId=\"0\" ns2:result=\"OK\"/></ns2:enterRroResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterLpResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterLpResponseList xmlns:ns2=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" ns2:requestListIdentifier=\"bdb2c7c2-9ead-476f-bae9-11f55e74de84\" ns2:responseStatus=\"OK\" ns2:informationAboutTheError=\"\"><ns2:enterLpResponse ns2:replyId=\"0\" ns2:itemId=\"0\" ns2:result=\"OK\"/></ns2:enterLpResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:WorkOrderActivityExecutionRequestReply xmlns:ns2=\"http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd\"><ns2:Header><ns2:MessageID>a92037e53b65fef6</ns2:MessageID>		<ns2:Source>TwoBeat</ns2:Source><ns2:CorrelationID>4f20ee98-88e6-4952-9500-5ad4053aa5bd</ns2:CorrelationID>		<ns2:Target>ExtSys</ns2:Target><ns2:Verb>Reply</ns2:Verb><ns2:Noun>WorkOrderActivityExecutionRequestReply</ns2:Noun>		<ns2:Revision>1.0</ns2:Revision><ns2:Timestamp>2020-09-21T09:32:55.027+02:00</ns2:Timestamp></ns2:Header><ns2:Reply>		<ns2:Result>KO</ns2:Result><ns2:ResultCode>RE97</ns2:ResultCode><ns2:ErrorDescription>RE97 - Not valid company</ns2:ErrorDescription></ns2:Reply></ns2:WorkOrderActivityExecutionRequestReply>")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:WorkOrderActivityExecutionRequestReply xmlns:ns2=\"http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityExecutionRequestReply.xsd\"><ns2:Header><ns2:MessageID>b7305144ca073c2a</ns2:MessageID><ns2:Source>TwoBeat</ns2:Source><ns2:CorrelationID>72e998f2-0946-442d-907f-9de53e175251</ns2:CorrelationID><ns2:Target>WorkBeat</ns2:Target><ns2:Verb>Reply</ns2:Verb><ns2:Noun>WorkOrderActivityExecutionRequestReply</ns2:Noun><ns2:Revision>1.0</ns2:Revision><ns2:Timestamp>2021-06-09T15:47:20.276+02:00</ns2:Timestamp></ns2:Header><ns2:Reply><ns2:Result>OK</ns2:Result></ns2:Reply><ns2:Payload><ns2:WorkOrderActivityExecutionRequestReply><ns2:RequestId>72e998f2-0946-442d-907f-9de53e175251</ns2:RequestId><ns2:WorkOrder><ns2:ActivityId>A00010727383_1623226422809_0119</ns2:ActivityId><ns2:ResultCode>OK</ns2:ResultCode></ns2:WorkOrder></ns2:WorkOrderActivityExecutionRequestReply></ns2:Payload></ns2:WorkOrderActivityExecutionRequestReply>")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:WorkOrderActivityCancellationRequestReply xmlns:ns2=\"http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityCancellationRequestReply.xsd\"><ns2:Header><ns2:MessageID>ecd75b91eeaab7f1</ns2:MessageID><ns2:Source>TwoBeat</ns2:Source><ns2:CorrelationID>ce358cc8-dca1-41af-8bc9-544290178b21</ns2:CorrelationID><ns2:Target>ExtSys</ns2:Target><ns2:Verb>Reply</ns2:Verb><ns2:Noun>WorkOrderActivityCancellationRequestReply</ns2:Noun><ns2:Revision>1.0</ns2:Revision><ns2:Timestamp>2021-10-19T10:43:02.486+02:00</ns2:Timestamp><ns2:User><ns2:Organization>edyna</ns2:Organization></ns2:User></ns2:Header><ns2:Reply><ns2:Result>OK</ns2:Result></ns2:Reply><ns2:Payload><ns2:WorkOrderActivityCancellationRequestReply><ns2:RequestId>ce358cc8-dca1-41af-8bc9-544290178b21</ns2:RequestId><ns2:WorkOrder><ns2:ActivityId>ce358cc8-dca1-41af-8bc9-544290178b21</ns2:ActivityId><ns2:ResultCode>KO</ns2:ResultCode><ns2:ResultDescription>Work Order Id Code not found</ns2:ResultDescription></ns2:WorkOrder><ns2:Error><ns2:ErrorCode>RC02</ns2:ErrorCode><ns2:ErrorDescription>Work Order Id Code not found</ns2:ErrorDescription></ns2:Error></ns2:WorkOrderActivityCancellationRequestReply></ns2:Payload></ns2:WorkOrderActivityCancellationRequestReply>")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:WorkOrderActivityCancellationRequestReply xmlns:ns2=\"http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityCancellationRequestReply.xsd\"><ns2:Header><ns2:MessageID>86042695420abe06</ns2:MessageID><ns2:Source>TwoBeat</ns2:Source><ns2:CorrelationID>9795eb3f-2914-f7a5-88dd-4d5643927ff3</ns2:CorrelationID><ns2:Target>ExtSys</ns2:Target><ns2:Verb>Reply</ns2:Verb><ns2:Noun>WorkOrderActivityCancellationRequestReply</ns2:Noun><ns2:Revision>1.0</ns2:Revision><ns2:Timestamp>2021-10-19T11:17:19.144+02:00</ns2:Timestamp><ns2:User><ns2:Organization>edyna</ns2:Organization></ns2:User></ns2:Header><ns2:Reply><ns2:Result>OK</ns2:Result></ns2:Reply><ns2:Payload><ns2:WorkOrderActivityCancellationRequestReply><ns2:RequestId>736a0563-d771-4eeb-8a29-b4b8d954a1e9</ns2:RequestId><ns2:WorkOrder><ns2:ActivityId>736a0563-d771-4eeb-8a29-b4b8d954a1e9</ns2:ActivityId><ns2:ResultCode>OK</ns2:ResultCode></ns2:WorkOrder></ns2:WorkOrderActivityCancellationRequestReply></ns2:Payload></ns2:WorkOrderActivityCancellationRequestReply>")]
        [InlineData(JMSEnelTwoBeatContants.EnterVvroResponseQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><ns:enterVvroResponseList xmlns:ns=\"http://twobeat.enel.com/entervvro/types/1.1\" ns:requestListIdentifier=\"1\" ns:responseStatus=\"OK\" ns:informationAboutTheError=\"\" ns:company=\"DEVAL\"><ns:enterVvroResponse ns:replyId=\"925db074-319f-4c51-9727-610026e0e28e\" ns:result=\"OK\"/></ns:enterVvroResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterVvroResponseQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><ns:enterVvroResponseList xmlns:ns=\"http://twobeat.enel.com/entervvro/types/1.2\" ns:requestListIdentifier=\"1\" ns:responseStatus=\"OK\" ns:informationAboutTheError=\"\" ns:company=\"DEVAL\"><ns:enterVvroResponse ns:replyId=\"925db074-319f-4c51-9727-610026e0e28e\" ns:result=\"OK\"/></ns:enterVvroResponseList>")]
        [InlineData(JMSEnelTwoBeatContants.EnterVvroResponseQueueName, "<?xml version=\"1.0\" encoding=\"utf-8\"?><ns:enterVvroResponseList xmlns:ns=\"http://twobeat.enel.com/entervvro/types/1.0\" ns:requestListIdentifier=\"1\" ns:responseStatus=\"OK\" ns:informationAboutTheError=\"\" ns:company=\"DEVAL\">  <ns:enterVvroResponse ns:replyId=\"925db074-319f-4c51-9727-610026e0e28e\" ns:result=\"OK\"/></ns:enterVvroResponseList>")]
        public void EnelTwoBeatXml_ParseEnterResponse(string queueName, string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository();

                    List<InternalCommandV1> enterResponses = repo.ParseEnterResponse(queueName, xmlMessage);

                    Assert.True(enterResponses != null && enterResponses.Count == 1);
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?><publishRroList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:responseListIdentifier=\"1573431342754\" d1p1:numberOfRecords=\"1\" d1p1:currentDate=\"2019-11-11T01:15:42.753+01:00\" xmlns:d1p1=\"http://twobeat.enel.com/publishrro/types/1.0\" xmlns=\"http://twobeat.enel.com/publishrro/types/1.0\"> <d1p1:publishRro d1p1:replyId=\"97bb3001-8b93-4f85-88b4-aed52ec18d27\" d1p1:itemId=\"1\" d1p1:result=\"OK\" d1p1:timestamp=\"2019-11-11T01:15:42.753+01:00\" d1p1:supplyPointId=\"IT250E31524010\" d1p1:status=\"EXE\" d1p1:meterSerialNumber=\"04E1E5A2100284163\">  <d1p1:billingData d1p1:dataValidation=\"A\" d1p1:billingDate=\"2019-11-01T00:00:00+01:00\"><d1p1:importedActive d1p1:t1=\"4217.042\" d1p1:t2=\"4125.816\" d1p1:t3=\"12041.503\" d1p1:t4=\"0\" d1p1:total=\"20384.361\" /><d1p1:importedReactive /><d1p1:importedReactiveCapacitive /><d1p1:importedReactiveInductive d1p1:t1=\"1149.8\" d1p1:t2=\"824.142\" d1p1:t3=\"3021.809\" d1p1:t4=\"0\" d1p1:total=\"4995.751\" /><d1p1:importedMaxPower d1p1:t1=\"2.772\" d1p1:t2=\"1.952\" d1p1:t3=\"2.468\" d1p1:t4=\"0\" /><d1p1:exportedActive /><d1p1:exportedReactive /><d1p1:exportedReactiveCapacitive /><d1p1:exportedReactiveInductive /><d1p1:exportedMaxPower /></d1p1:billingData></d1p1:publishRro></publishRroList>")]
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<publishRroList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:responseListIdentifier=\"1571499457196\" d1p1:numberOfRecords=\"1\" d1p1:currentDate=\"2019-10-19T17:37:37.196+02:00\" xmlns:d1p1=\"http://twobeat.enel.com/publishrro/types/1.0\" xmlns=\"http://twobeat.enel.com/publishrro/types/1.0\">\r\n\t<d1p1:publishRro d1p1:replyId=\"91f5b2bd-85b2-411c-8a3b-1c872fa33f32\" d1p1:itemId=\"1\" d1p1:result=\"OK\" d1p1:errorCode=\"MA06\" d1p1:timestamp=\"2019-10-19T17:37:37.188+02:00\" d1p1:supplyPointId=\"IT005E00064766\" d1p1:status=\"ERR\" d1p1:meterSerialNumber=\"08T4E5A2414093934\" />\r\n</publishRroList>")]
        public void EnelTwoBeatXml_ParsePublishRro(string publishRro)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository();

                List<InternalCommandV1> commands = repo.ParsePublishRroForInternalCommands(publishRro);

                List<InternalReadingRawDataV1> readings = repo.ParsePublishRroForReadings(publishRro);

                Assert.True(commands.Count == 1);

                Assert.True(readings.Where(x => x.Origin != MdmReadingOrigin.DataReading || x.ReadingType != MdmReadingType.BillingPeriod)?.Count() == 0);
            }
        }

        [Theory]
        [InlineData("3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$1|2$3|0$3|0$3|0$3|0$3|0$3|0$4|0$2|1$3|0$3|0$3|0$3|0$2|1$2|2$3|0$3|0$3|0$2|2$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0$3|0$3|0$3|0$4|0$3|0$3|0$3|0")]
        public void EnelTwoBeatXml_ParseLoadProfileSample(string loadProfileSample)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                StringBuilder computed = new StringBuilder();

                int hour = 0;
                int sampleNum = 0;

                string[] samples = loadProfileSample.Split(new char[] { '$' });
                foreach (string sample in samples)
                {
                    computed.Append($"Hour {hour} - Minute {sampleNum}: ");

                    List<string> valueAndValidity = sample.Split(new char[] { '|' }).ToList();
                    if (valueAndValidity.Count < 2)
                    {
                        computed.Append($"NO SAMPLE");
                    }
                    else
                    {
                        computed.Append($"Value: {valueAndValidity[0]} - Validity: {EnelTwoBeatV1XmlMappingHelper.MapLpSampleValidity(valueAndValidity[1])} ({valueAndValidity[1]})");
                    }

                    sampleNum += 15;
                    if (sampleNum == 75)
                    {
                        hour++;
                        sampleNum = 15;
                    }

                    computed.Append(Environment.NewLine);
                }

                uow.Logger.WriteDebug($"Parsing sample:{Environment.NewLine}{loadProfileSample}");
                uow.Logger.WriteDebug($"Computed sample result:{Environment.NewLine}{computed.ToString()}");
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"08I4E5Q2104204952\" ns2:supplyPointId=\"00007E06004135\" ns2:commissioningDate=\"2019-08-19T08:46:30.813+02:00\" ns2:meterStatus=\"RAG\" ns2:result=\"OK\" ns2:timestamp=\"2019-08-19T08:46:30.859+02:00\"/></ns2:publishCommissioningList>")]
        public void ParsePublishCommissioning(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    var commissioningItems = repo.ParsePublishCommissioningForDeviceData(xmlMessage);

                    Assert.True(commissioningItems.Count == 1);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "ParseDailyClosure")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishDailyClosureList xmlns:ns2=\"http://twobeat.enel.com/publishdailyclosure/types/1.0\" ns2:responseListIdentifier=\"c0b85f28561bdac4\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-02-10T04:08:38.000+01:00\" >\t<ns2:publishDailyClosure ns2:meterSerialNumber=\"08T9M5C2416606112\" ns2:supplyPointId=\"IT005E00131959\" ns2:itemId=\"1\" ns2:replyId=\"8316\" ns2:result=\"OK\" ns2:readDate=\"2020-02-10T00:33:31.000+01:00\" ns2:energyType=\"D1\" ns2:dataValidation=\"A\" ns2:timestamp=\"2020-02-10T04:08:38.000+01:00\"><ns2:samples ns2:sampleDate=\"2020-02-09T00:00:00.000+01:00\" ns2:sampleValues=\"987260$1223567$0$0$0$0$2210827\" ns2:idpmd=\"113\" ns2:idpmdDate=\"2020-02-09T21:17:13.000+01:00\" ns2:adpmd=\"428$844$0$0$0$0\"/></ns2:publishDailyClosure></ns2:publishDailyClosureList>")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishDailyClosureList xmlns:ns2=\"http://twobeat.enel.com/publishdailyclosure/types/1.0\" ns2:responseListIdentifier=\"86148bbee64dff21\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-09-03T09:05:48.788+02:00\"><ns2:publishDailyClosure ns2:meterSerialNumber=\"19B4E5LA800001973\" ns2:supplyPointId=\"IT250T99990002\" ns2:itemId=\"1\" ns2:replyId=\"533\" ns2:result=\"OK\" ns2:readDate=\"2020-09-03T00:12:49.000+02:00\" ns2:energyType=\"D1\" ns2:dataValidation=\"P\" ns2:timestamp=\"2020-09-03T09:05:48.788+02:00\"><ns2:samples ns2:sampleDate=\"2020-09-02T00:00:00.000+02:00\" ns2:sampleValues=\"3028$2787$85$156$0$0$0\"/></ns2:publishDailyClosure></ns2:publishDailyClosureList>")]
        public void ParsePublishDailyClosure(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<InternalReadingRawDataV1> readings = repo.ParsePublishDailyClosureForReadings(xmlMessage);

                    Assert.True(readings.Count > 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoRequestQueueName, "EnterLpoInput|,EnterCmoInput|CMO_REQ_++,EnterCmoOutput|")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoRequestQueueName, "EnterLpoInput|,EnterLpoOutput|,AcquireLPExecution|,EnterGisDataInput|,EnterGisDataOutput|,AcquireCommissioningExecution|,EnterRROInput|,EnterRROOutput|,AcquireRemoteReadingOrder|,EnterCmoInput|,EnterCmoOutput|,AcquireCmoDataEvent|,PublishDCStandardOutput|,")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoRequestQueueName, "EnterLpoInput|,EnterLpoOutput|,AcquireLPExecution|,EnterGisDataInput|,EnterGisDataOutput|,AcquireCommissioningExecution|,EnterRROInput|,EnterRROOutput|,AcquireRemoteReadingOrder|,EnterCmoInput|,EnterCmoOutput|,AcquireCmoDataEvent|,PublishDCStandardOutput|")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoRequestQueueName, "")]
        [InlineData(JMSEnelTwoBeatContants.EnterCmoRequestQueueName, "EnterLpoInput|,EnterCmoInput|CMO_REQ_11,EnterCmoOutput|")]
        public void GetXmlMessageVersionForCompanyOfDefault(string queueName, string serverFeaturesRaw)
        {
            var messageVersion = EnelTwoBeatV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, serverFeaturesRaw);
            Assert.True(messageVersion != EnelTwoBeatQueueKind.Unknown);
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?><publishVvroList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:responseListIdentifier=\"f942befa-c5b9-4b2b-a4d3-f3d04dd34e8d\" d1p1:numberOfRecords=\"1\" d1p1:company=\"DEVAL\" d1p1:currentDate=\"2023-10-17T18:12:40.556+02:00\" xmlns:d1p1=\"http://twobeat.enel.com/publishvvro/types/1.0\" xmlns=\"http://twobeat.enel.com/publishvvro/types/1.0\"><d1p1:publishVvro d1p1:replyId=\"f942befa-c5b9-4b2b-a4d3-f3d04dd34e8d\" d1p1:supplyPointId=\"IT009E00100000\" d1p1:meterSerialNumber=\"17E4E5B2100001507\" d1p1:status=\"EXE\" d1p1:result=\"OK\" d1p1:readingDate=\"2023-10-17T18:02:33+02:00\" d1p1:period=\"1\" d1p1:startPeriodDate=\"2023-10-09T00:00:00+02:00\" d1p1:endPeriodDate=\"2023-10-15T23:59:59+02:00\" d1p1:invertedPhaseFlag=\"false\" d1p1:timestamp=\"2023-10-17T18:12:40.556+02:00\">	<d1p1:phaseR d1p1:vtOk=\"100\" d1p1:vtKo=\"101\" d1p1:vMin=\"102\" d1p1:vMax=\"103\"/><d1p1:phaseS d1p1:vtOk=\"200\" d1p1:vtKo=\"201\" d1p1:vMin=\"202\" d1p1:vMax=\"203\"/><d1p1:phaseT d1p1:vtOk=\"300\" d1p1:vtKo=\"301\"  d1p1:vMax=\"303\"/></d1p1:publishVvro></publishVvroList>")] //d1p1:vMin=\"302\" removed because want to test null value mapping
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?><publishVvroList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:responseListIdentifier=\"f942befa-c5b9-4b2b-a4d3-f3d04dd34e8d\" d1p1:numberOfRecords=\"1\" d1p1:company=\"DEVAL\" d1p1:currentDate=\"2023-10-17T18:12:40.556+02:00\" xmlns:d1p1=\"http://twobeat.enel.com/publishvvro/types/1.1\" xmlns=\"http://twobeat.enel.com/publishvvro/types/1.1\"><d1p1:publishVvro d1p1:replyId=\"f942befa-c5b9-4b2b-a4d3-f3d04dd34e8d\" d1p1:supplyPointId=\"IT009E00100000\" d1p1:meterSerialNumber=\"17E4E5B2100001507\" d1p1:status=\"EXE\" d1p1:result=\"OK\" d1p1:readingDate=\"2023-10-17T18:02:33+02:00\" d1p1:period=\"1\" d1p1:startPeriodDate=\"2023-10-09T00:00:00+02:00\" d1p1:endPeriodDate=\"2023-10-15T23:59:59+02:00\" d1p1:invertedPhaseFlag=\"false\" d1p1:timestamp=\"2023-10-17T18:12:40.556+02:00\">	<d1p1:phaseR d1p1:vtOk=\"100\" d1p1:vtKo=\"101\" d1p1:vMin=\"102\" d1p1:vMax=\"103\"/><d1p1:phaseS d1p1:vtOk=\"200\" d1p1:vtKo=\"201\" d1p1:vMin=\"202\" d1p1:vMax=\"203\"/><d1p1:phaseT d1p1:vtOk=\"300\" d1p1:vtKo=\"301\"  d1p1:vMax=\"303\"/></d1p1:publishVvro></publishVvroList>")] //d1p1:vMin=\"302\" removed because want to test null value mapping
        public void ParsePublishVvro(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<ElectricVoltageVariationRawDataV1> voltageVariations = repo.ParsePublishVvroForVoltageVariations(xmlMessage);

                    Assert.Equal(3, voltageVariations.Count);

                    Assert.NotNull(voltageVariations.Where(x => x.Phase == MdmElectricPowerPhase.L1));
                    var phaseL1 = voltageVariations.Where(x => x.Phase == MdmElectricPowerPhase.L1).FirstOrDefault();
                    Assert.Equal(100, phaseL1.NumberOfVoltageVariationsWithinTheLimit);
                    Assert.Equal(101, phaseL1.NumberOfVoltageVariationsOutOfTheLimit);
                    Assert.Equal(102, phaseL1.MinVoltage);
                    Assert.Equal(103, phaseL1.MaxVoltage);

                    Assert.NotNull(voltageVariations.Where(x => x.Phase == MdmElectricPowerPhase.L2));
                    var phaseL2 = voltageVariations.Where(x => x.Phase == MdmElectricPowerPhase.L2).FirstOrDefault();
                    Assert.Equal(200, phaseL2.NumberOfVoltageVariationsWithinTheLimit);
                    Assert.Equal(201, phaseL2.NumberOfVoltageVariationsOutOfTheLimit);
                    Assert.Equal(202, phaseL2.MinVoltage);
                    Assert.Equal(203, phaseL2.MaxVoltage);

                    Assert.NotNull(voltageVariations.Where(x => x.Phase == MdmElectricPowerPhase.L3));
                    var phaseL3 = voltageVariations.Where(x => x.Phase == MdmElectricPowerPhase.L3).FirstOrDefault();
                    Assert.Equal(300, phaseL3.NumberOfVoltageVariationsWithinTheLimit);
                    Assert.Equal(301, phaseL3.NumberOfVoltageVariationsOutOfTheLimit);
                    Assert.Null(phaseL3.MinVoltage);
                    Assert.Equal(303, phaseL3.MaxVoltage);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?> <to:publishViroList xmlns=\"http://twobeat.enel.com/publishviro/types/1.1\" xsi:schemaLocation=\"http://twobeat.enel.com/publishviro/types/1.0 schema.xsd\"   xmlns:to=\"http://twobeat.enel.com/publishviro/types/1.1\"   to:responseListIdentifier=\"string\"   to:numberOfRecords=\"-4398\"   to:currentDate=\"1987-05-16T09:44:27.30\"   to:company=\"8\"   xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">   <to:publishViro to:itemId=\"-4558\" to:replyId=\"d515eeaf-d55f-4cb1-99e5-8a987398c21b\" to:supplyPointId=\"11_EQTZ881\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"1980-05-23T12:43:58.79\" to:ntvd=\"4585\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1997-03-14T02:15:56.75\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"4119\" to:tavv=\"3175\" to:tlov=\"1276\" to:nshv=\"369\" to:navv=\"3918\" to:nlov=\"-4571\" />     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"2987\" to:tavv=\"-2693\" to:tlov=\"3237\" to:nshv=\"-3762\" to:navv=\"-4105\" to:nlov=\"1699\" />     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-1189\" to:tavv=\"3674\" to:tlov=\"2685\" to:nshv=\"1505\" to:navv=\"-3006\" to:nlov=\"2556\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1989-02-05T09:52:49.39\" to:duration=\"2519\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2000-09-10T14:32:43.22\" to:duration=\"-1842\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"-1279\" to:replyId=\"e8c8728c-3535-4c93-a43e-e6e13785244f\" to:supplyPointId=\"I\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"1978-08-01T00:38:49.95\" to:ntvd=\"-1997\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1972-06-20T12:46:19.04\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"-3994\" to:tavv=\"-458\" to:tlov=\"4678\" to:nshv=\"2576\" to:navv=\"-390\" to:nlov=\"-2521\" />     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"2748\" to:tavv=\"4236\" to:tlov=\"-176\" to:nshv=\"-3941\" to:navv=\"-3496\" to:nlov=\"4818\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1994-06-03T07:40:34.21\" to:duration=\"-3049\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1973-09-01T13:27:47.46\" to:duration=\"2247\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1983-07-12T08:54:31.35\" to:duration=\"-3568\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"1065\" to:tavv=\"-1495\" to:tlov=\"2863\" to:nshv=\"3002\" to:navv=\"-1686\" to:nlov=\"3464\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1976-04-06T05:03:02.97\" to:duration=\"-4439\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1981-06-20T15:25:19.25\" to:duration=\"-3336\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1976-07-16T23:31:26.23\" to:duration=\"886\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1983-12-19T16:03:55.44\" to:duration=\"901\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"-4147\" to:replyId=\"4c5939d7-9a82-41c9-b3f6-40e30bcb5780\" to:supplyPointId=\"M\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"2003-04-28T22:28:32.16\" to:ntvd=\"1615\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1993-03-22T17:00:27.96\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"205\" to:tavv=\"-861\" to:tlov=\"2567\" to:nshv=\"-3044\" to:navv=\"3356\" to:nlov=\"4552\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2010-08-03T22:36:47.94\" to:duration=\"1185\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2010-05-15T01:47:36.96\" to:duration=\"-778\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1987-04-25T08:13:19.34\" to:duration=\"-1018\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1996-10-03T12:22:18.81\" to:duration=\"-450\" />     </to:phaseR>     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"-2865\" to:tavv=\"-3300\" to:tlov=\"4519\" to:nshv=\"-4352\" to:navv=\"3457\" to:nlov=\"3166\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1993-08-05T05:24:22.82\" to:duration=\"666\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1993-05-22T14:12:32.40\" to:duration=\"3439\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1984-01-06T05:19:53.56\" to:duration=\"-2913\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-2682\" to:tavv=\"-4672\" to:tlov=\"277\" to:nshv=\"-1660\" to:navv=\"759\" to:nlov=\"-3175\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1997-09-05T13:44:51.98\" to:duration=\"-1709\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2000-12-12T15:00:45.60\" to:duration=\"2542\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1982-04-08T15:12:57.42\" to:duration=\"-1652\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"4433\" to:replyId=\"243cd30c-28eb-4495-8537-5a6603a80203\" to:supplyPointId=\"14394O\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"2006-10-07T15:19:07.87\" to:ntvd=\"-288\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1990-12-02T06:27:10.67\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"-1328\" to:tavv=\"-456\" to:tlov=\"-1924\" to:nshv=\"-131\" to:navv=\"3872\" to:nlov=\"4510\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1994-06-22T21:10:19.35\" to:duration=\"-2982\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1999-11-12T21:57:18.06\" to:duration=\"-571\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1984-06-13T18:29:55.33\" to:duration=\"-935\" />     </to:phaseR>     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"2392\" to:tavv=\"2781\" to:tlov=\"-1296\" to:nshv=\"-768\" to:navv=\"-3603\" to:nlov=\"3720\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1971-11-28T02:58:03.90\" to:duration=\"2486\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1992-06-28T10:26:38.41\" to:duration=\"-2287\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2005-12-24T13:45:02.84\" to:duration=\"-374\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-279\" to:tavv=\"-2131\" to:tlov=\"-4565\" to:nshv=\"-2451\" to:navv=\"1231\" to:nlov=\"-666\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1987-06-21T13:10:03.95\" to:duration=\"2761\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1986-05-21T00:52:42.98\" to:duration=\"2346\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"-427\" to:replyId=\"992eff8e-b1cd-41f3-8c46-5cf9b22d5f16\" to:supplyPointId=\"FHK\" to:meterSerialNumber=\"string\" to:status=\"EXE\" to:result=\"OK\" to:readingDate=\"2019-01-06T02:54:42.98\" to:startPeriodDate=\"1987-05-16T09:44:27.30\" to:endPeriodDate=\"1987-05-16T09:44:27.30\" to:ntvd=\"-1260\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"2010-04-09T03:30:30.46\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"3884\" to:tavv=\"1367\" to:tlov=\"4607\" to:nshv=\"-1730\" to:navv=\"-1069\" to:nlov=\"-4083\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2015-01-16T12:09:20.30\" to:duration=\"155\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2017-12-28T08:08:56.29\" to:duration=\"1588\" />     </to:phaseR>     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"1986\" to:tavv=\"-3243\" to:tlov=\"3094\" to:nshv=\"669\" to:navv=\"-4324\" to:nlov=\"4745\" >       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2014-09-24T18:28:28.76\" to:duration=\"-662\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-3304\" to:tavv=\"3043\" to:tlov=\"-2972\" to:nshv=\"4847\" to:navv=\"636\" to:nlov=\"-361\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1995-01-01T17:08:34.81\" to:duration=\"2311\" />     </to:phaseT>   </to:publishViro> </to:publishViroList> ")]
        public void ParsePublishViro(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<InternalCommandV1> internalCommands = repo.ParsePublishViroForInternalCommands(xmlMessage);

                    Assert.Equal(5, internalCommands.Count);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishViroList xmlns:ns2=\"http://twobeat.enel.com/publishviro/types/1.1\" ns2:responseListIdentifier=\"1006009\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2023-10-24T16:53:41.181+02:00\" ns2:company=\"Enel\"><ns2:publishViro ns2:itemId=\"0\" ns2:replyId=\"1bf28ed2-8be2-4826-9d48-31858b8cb4d7\" ns2:supplyPointId=\"IT250E31524010\" ns2:meterSerialNumber=\"04E1E5A2100284163\" ns2:status=\"EXE\" ns2:readingDate=\"2023-10-24T16:48:07.000+02:00\" ns2:startPeriodDate=\"2023-10-01T00:00:00.000+02:00\" ns2:endPeriodDate=\"2023-10-24T16:48:07.000+02:00\" ns2:ntvd=\"0\" ns2:result=\"OK\" ns2:timestamp=\"2023-10-24T16:53:41.181+02:00\"><ns2:phaseS ns2:phase=\"S\" ns2:invertedPhaseFlag=\"false\" ns2:tshv=\"0\" ns2:tavv=\"0\" ns2:tlov=\"6968\" ns2:nshv=\"0\" ns2:navv=\"0\" ns2:nlov=\"1\"><ns2:voltageInterruptionEvent ns2:type=\"VI\" ns2:dateTime=\"2023-10-11T08:33:05.000+02:00\" ns2:duration=\"6968\"/></ns2:phaseS></ns2:publishViro></ns2:publishViroList>")]
        public void ParsePublishViroForTest(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<Abstractions.V1.Interruptions.ElectricInterruptionRawDataV1> rawData = repo.ParsePublishViroForInterruptions(xmlMessage);

                    Assert.Single(rawData);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?> <to:publishViroList xmlns=\"http://twobeat.enel.com/publishviro/types/1.1\" xsi:schemaLocation=\"http://twobeat.enel.com/publishviro/types/1.0 schema.xsd\"   xmlns:to=\"http://twobeat.enel.com/publishviro/types/1.1\"   to:responseListIdentifier=\"string\"   to:numberOfRecords=\"-4398\"   to:currentDate=\"1987-05-16T09:44:27.30\"   to:company=\"8\"   xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">   <to:publishViro to:itemId=\"-4558\" to:replyId=\"d515eeaf-d55f-4cb1-99e5-8a987398c21b\" to:supplyPointId=\"11_EQTZ881\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"1980-05-23T12:43:58.79\" to:ntvd=\"4585\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1997-03-14T02:15:56.75\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"4119\" to:tavv=\"3175\" to:tlov=\"1276\" to:nshv=\"369\" to:navv=\"3918\" to:nlov=\"-4571\" />     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"2987\" to:tavv=\"-2693\" to:tlov=\"3237\" to:nshv=\"-3762\" to:navv=\"-4105\" to:nlov=\"1699\" />     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-1189\" to:tavv=\"3674\" to:tlov=\"2685\" to:nshv=\"1505\" to:navv=\"-3006\" to:nlov=\"2556\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1989-02-05T09:52:49.39\" to:duration=\"2519\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2000-09-10T14:32:43.22\" to:duration=\"-1842\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"-1279\" to:replyId=\"e8c8728c-3535-4c93-a43e-e6e13785244f\" to:supplyPointId=\"I\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"1978-08-01T00:38:49.95\" to:ntvd=\"-1997\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1972-06-20T12:46:19.04\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"-3994\" to:tavv=\"-458\" to:tlov=\"4678\" to:nshv=\"2576\" to:navv=\"-390\" to:nlov=\"-2521\" />     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"2748\" to:tavv=\"4236\" to:tlov=\"-176\" to:nshv=\"-3941\" to:navv=\"-3496\" to:nlov=\"4818\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1994-06-03T07:40:34.21\" to:duration=\"-3049\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1973-09-01T13:27:47.46\" to:duration=\"2247\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1983-07-12T08:54:31.35\" to:duration=\"-3568\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"1065\" to:tavv=\"-1495\" to:tlov=\"2863\" to:nshv=\"3002\" to:navv=\"-1686\" to:nlov=\"3464\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1976-04-06T05:03:02.97\" to:duration=\"-4439\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1981-06-20T15:25:19.25\" to:duration=\"-3336\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1976-07-16T23:31:26.23\" to:duration=\"886\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1983-12-19T16:03:55.44\" to:duration=\"901\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"-4147\" to:replyId=\"4c5939d7-9a82-41c9-b3f6-40e30bcb5780\" to:supplyPointId=\"M\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"2003-04-28T22:28:32.16\" to:ntvd=\"1615\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1993-03-22T17:00:27.96\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"205\" to:tavv=\"-861\" to:tlov=\"2567\" to:nshv=\"-3044\" to:navv=\"3356\" to:nlov=\"4552\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2010-08-03T22:36:47.94\" to:duration=\"1185\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2010-05-15T01:47:36.96\" to:duration=\"-778\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1987-04-25T08:13:19.34\" to:duration=\"-1018\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1996-10-03T12:22:18.81\" to:duration=\"-450\" />     </to:phaseR>     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"-2865\" to:tavv=\"-3300\" to:tlov=\"4519\" to:nshv=\"-4352\" to:navv=\"3457\" to:nlov=\"3166\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1993-08-05T05:24:22.82\" to:duration=\"666\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1993-05-22T14:12:32.40\" to:duration=\"3439\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1984-01-06T05:19:53.56\" to:duration=\"-2913\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-2682\" to:tavv=\"-4672\" to:tlov=\"277\" to:nshv=\"-1660\" to:navv=\"759\" to:nlov=\"-3175\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1997-09-05T13:44:51.98\" to:duration=\"-1709\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2000-12-12T15:00:45.60\" to:duration=\"2542\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1982-04-08T15:12:57.42\" to:duration=\"-1652\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"4433\" to:replyId=\"243cd30c-28eb-4495-8537-5a6603a80203\" to:supplyPointId=\"14394O\" to:meterSerialNumber=\"string\" to:status=\"ERR\" to:result=\"FAILED\" to:readingDate=\"2006-10-07T15:19:07.87\" to:ntvd=\"-288\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"1990-12-02T06:27:10.67\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"-1328\" to:tavv=\"-456\" to:tlov=\"-1924\" to:nshv=\"-131\" to:navv=\"3872\" to:nlov=\"4510\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1994-06-22T21:10:19.35\" to:duration=\"-2982\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1999-11-12T21:57:18.06\" to:duration=\"-571\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1984-06-13T18:29:55.33\" to:duration=\"-935\" />     </to:phaseR>     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"2392\" to:tavv=\"2781\" to:tlov=\"-1296\" to:nshv=\"-768\" to:navv=\"-3603\" to:nlov=\"3720\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1971-11-28T02:58:03.90\" to:duration=\"2486\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1992-06-28T10:26:38.41\" to:duration=\"-2287\" />       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2005-12-24T13:45:02.84\" to:duration=\"-374\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-279\" to:tavv=\"-2131\" to:tlov=\"-4565\" to:nshv=\"-2451\" to:navv=\"1231\" to:nlov=\"-666\">       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"1987-06-21T13:10:03.95\" to:duration=\"2761\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1986-05-21T00:52:42.98\" to:duration=\"2346\" />     </to:phaseT>   </to:publishViro>   <to:publishViro to:itemId=\"-427\" to:replyId=\"992eff8e-b1cd-41f3-8c46-5cf9b22d5f16\" to:supplyPointId=\"FHK\" to:meterSerialNumber=\"string\" to:status=\"EXE\" to:result=\"OK\" to:readingDate=\"2019-01-06T02:54:42.98\" to:startPeriodDate=\"1987-05-16T09:44:27.30\" to:endPeriodDate=\"1987-05-16T09:44:27.30\" to:ntvd=\"-1260\" to:errorCode=\"ABCD\" to:errorReason=\"ABCD\" to:timestamp=\"2010-04-09T03:30:30.46\">     <to:phaseR to:phase=\"R\" to:invertedPhaseFlag=\"false\" to:tshv=\"3884\" to:tavv=\"1367\" to:tlov=\"4607\" to:nshv=\"-1730\" to:navv=\"-1069\" to:nlov=\"-4083\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2015-01-16T12:09:20.30\" to:duration=\"155\" />       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"2017-12-28T08:08:56.29\" to:duration=\"1588\" />     </to:phaseR>     <to:phaseS to:phase=\"S\" to:invertedPhaseFlag=\"false\" to:tshv=\"1986\" to:tavv=\"-3243\" to:tlov=\"3094\" to:nshv=\"669\" to:navv=\"-4324\" to:nlov=\"4745\" >       <to:voltageInterruptionEvent to:type=\"VI\" to:dateTime=\"2014-09-24T18:28:28.76\" to:duration=\"-662\" />     </to:phaseS>     <to:phaseT to:phase=\"T\" to:invertedPhaseFlag=\"false\" to:tshv=\"-3304\" to:tavv=\"3043\" to:tlov=\"-2972\" to:nshv=\"4847\" to:navv=\"636\" to:nlov=\"-361\">       <to:voltageInterruptionEvent to:type=\"PF\" to:dateTime=\"1995-01-01T17:08:34.81\" to:duration=\"2311\" />     </to:phaseT>   </to:publishViro> </to:publishViroList> ")]
        public void ParsePublishViroForInterruptions(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<Abstractions.V1.Interruptions.ElectricInterruptionRawDataV1> rawData = repo.ParsePublishViroForInterruptions(xmlMessage);

                    Assert.Equal(31, rawData.Count);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?> <to:publishLpList  to:currentDate=\"2001-12-31T12:00:00\"  to:numberOfRecords=\"1\" to:responseListIdentifier=\"10\" xmlns:to=\"http://twobeat.enel.com/publishloadprofile/types/1.1\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/publishloadprofile/types/1.1 PublishLP1.1.xsd \"> <to:publishLp  to:dataValidation=\"N\"  to:energyType=\"R1\" to:itemId=\"10\" to:meterLastSampleDate=\"2009-12-31T12:00:00\"  to:meterSerialNumber=\"UAAEEDN09200000069\" to:readDate=\"2014-12-31T12:00:00\"  to:recoverable=\"false\"  to:complete=\"false\"  to:replyId=\"10\" to:result=\"OK\"  to:sampleFrequency=\"30\"  to:ssSnapshot=\"3\" to:supplyPointId=\"86041601B170\"  to:timestamp=\"2001-12-31T12:00:00\"> <to:publishLpSamples to:sampleDate=\"2002-12-31T12:00:00\"  to:sampleValues=\"916|0$1050|0$375|0$229|0$217|0$206|0$216|0$205|0$204|0$211|0$248|0$469|0$799|0$279|0$213|0$229|0$302|0$697|0$694|0$666|0$1375|0$205|0$205|0$695|0\" /> </to:publishLp> </to:publishLpList>")]
        public void ParsePublishLoadProfile(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<Abstractions.V1.QuarterHour.InternalQuarterHourLoadProfileRawDataV1> rawData = repo.ParsePublishLoadProfile(xmlMessage);

                    Assert.Single(rawData);

                    Assert.All(rawData[0].Checks, ck => Assert.Equal(MdmLoadProfileValidityRawData.Ok, ck));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?> <to:enterMeterResponse  to:replyId=\"cbffaf6d-c655-4dc3-9be4-5e1bb3262e94\" to:result=\"OK\" xmlns:to=\"http://twobeat.enel.com/entermeter/types/1.3\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/entermeter/types/1.3 EnterMeterResponse1.3.xsd \"></to:enterMeterResponse>")]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><to:enterMeterResponse to:replyId=\"10\" to:result=\"OK\" xmlns:to=\"http://twobeat.enel.com/entermeter/types/1.4\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/entermeter/types/1.4 EnterMeterResponse1.4.xsd \"></to:enterMeterResponse>")]
        public void ParseEnterMeterResponseCompleted(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<InternalCommandV1> internalCommands = repo.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlMessage);

                    Assert.Single(internalCommands);
                    Assert.Equal(MdmCommandStatus.Completed, internalCommands[0].Status);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?> <to:enterMeterResponse  to:errorReason=\"The submitted XML that does not comply to the XSD (XML Schema)\"  to:replyId=\"d8318891-a9e8-4c0c-9530-958db9d4cb4e\"  to:result=\"ERROR\" xmlns:to=\"http://twobeat.enel.com/entermeter/types/1.3\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/entermeter/types/1.3 EnterMeterResponse1.3.xsd \"></to:enterMeterResponse>")]
        public void ParseEnterMeterResponseError(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<InternalCommandV1> internalCommands = repo.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlMessage);

                    Assert.Single(internalCommands);
                    Assert.Equal(MdmCommandStatus.Failed, internalCommands[0].Status);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?> <to:enterMeterResponse  to:errorCode=\"GE09\"  to:errorReason=\"Entered Data obsolete\"  to:replyId=\"49190a21-cdbe-420b-8e18-ce4e985a7430\"  to:result=\"FAILED\" xmlns:to=\"http://twobeat.enel.com/entermeter/types/1.3\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/entermeter/types/1.3 EnterMeterResponse1.3.xsd \"></to:enterMeterResponse>")]
        public void ParseEnterMeterResponseFailed(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<InternalCommandV1> internalCommands = repo.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlMessage);

                    Assert.Single(internalCommands);
                    Assert.Equal(MdmCommandStatus.Failed, internalCommands[0].Status);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"791\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-03-30T12:26:31.229+01:00\">    <ns2:publishLp ns2:replyId=\"791\" ns2:itemId=\"27\" ns2:result=\"OK\" ns2:timestamp=\"2020-03-30T11:54:04.000+01:00\" ns2:meterSerialNumber=\"04E1E5A2111283676\" ns2:supplyPointId=\"IT250E32462302\" ns2:readDate=\"2020-03-30T11:54:04.000+01:00\" ns2:energyType=\"A1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2020-03-29T01:00:00.000+02:00\" ns2:sampleValues=\"357|0$420|0$421|0$429|0$435|0$419|0$419|0$419|0$419|0$433|0$428|0$419|0$417|0$415|0$420|0$429|0$415|0$417|0$417|0$412|0$428|0$424|0$409|0$406|0$400|0$404|0$411|0$403|0$392|0$391|0$413|0$410|0$431|0$421|0$421|0$419|0$426|0$442|0$439|0$456|0$454|0$456|0$476|0$488|0$499|0$493|0$471|0$487|0$492|0$484|0$476|0$481|0$482|0$490|0$494|0$477|0$481|0$484|0$245|0$167|0$483|0$669|0$537|0$525|0$519|0$549|0$504|0$500|0$504|0$523|0$577|0$602|0$589|0$586|0$585|0$570|0$477|0$452|0$451|0$451|0$433|0$439|0$428|0$421|0$419|0$415|0$427|0$425|0$414|0$414|0$413|0$418|0\"/></ns2:publishLp></ns2:publishLpList>")]
        public void TestReceivingdateLoadProfile(string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    EnelTwoBeatV1XmlRepository repo = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };

                    List<Abstractions.V1.QuarterHour.InternalQuarterHourLoadProfileRawDataV1> rawData = repo.ParsePublishLoadProfile(xmlMessage);

                    Assert.True(rawData[0].ReceivingDate > DateTime.MinValue);

                    var quarter = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(rawData[0], uow.Context);

                    Assert.True(rawData[0].ReceivingDate == quarter.DTE);

                    rawData[0].ReceivingDate = DateTime.MinValue;
                    quarter = QuarterHourLoadProfileRawDataV1MappingHelper.MapInternalQuarterHourLoadProfileRawDataV1(rawData[0], uow.Context);

                    Assert.True(quarter.DTE != DateTime.MinValue);


                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory]
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?><enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"6caf18c0-bafd-4306-9738-369eb4af555a\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\">  <d1p1:enterRroRequest d1p1:requestId=\"cd2a8e8c-4709-42bf-a17a-f06539d59b41\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT017E90000\" d1p1:meterSerialNumber=\"08T4E5A7414010\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"c4cd5fad-7127-4e06-b265-b3f5943ff8aa\" d1p1:itemId=\"1\" d1p1:supplyPointId=\"IT017E90001\" d1p1:meterSerialNumber=\"08T4E5A7414011\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"9456f2c8-642f-4066-be9b-54234098779b\" d1p1:itemId=\"2\" d1p1:supplyPointId=\"IT017E90002\" d1p1:meterSerialNumber=\"08T4E5A7414012\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"124b3c71-26bf-4697-af9a-324415d7de9c\" d1p1:itemId=\"3\" d1p1:supplyPointId=\"IT017E90003\" d1p1:meterSerialNumber=\"08T4E5A7414013\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"a9d75fff-c403-488a-8a4d-36b71ab9ad5d\" d1p1:itemId=\"4\" d1p1:supplyPointId=\"IT017E90004\" d1p1:meterSerialNumber=\"08T4E5A7414014\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"fe03c02e-0220-49e4-85cb-1057c459dc58\" d1p1:itemId=\"5\" d1p1:supplyPointId=\"IT017E90005\" d1p1:meterSerialNumber=\"08T4E5A7414015\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"5e10371c-5c7b-41e3-84b5-797f46b7dc5d\" d1p1:itemId=\"6\" d1p1:supplyPointId=\"IT017E90006\" d1p1:meterSerialNumber=\"08T4E5A7414016\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"4876ca02-7aaf-4073-aa91-108dd901bdf6\" d1p1:itemId=\"7\" d1p1:supplyPointId=\"IT017E90007\" d1p1:meterSerialNumber=\"08T4E5A7414017\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"81f64a85-617b-4f0b-ab40-e15231c11ced\" d1p1:itemId=\"8\" d1p1:supplyPointId=\"IT017E90008\" d1p1:meterSerialNumber=\"08T4E5A7414018\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"c150c3c2-274b-4f21-a3c9-bf6bf2ef007e\" d1p1:itemId=\"9\" d1p1:supplyPointId=\"IT017E90009\" d1p1:meterSerialNumber=\"08T4E5A7414019\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" /></enterRroRequestList>", "c4cd5fad-7127-4e06-b265-b3f5943ff8aa", true)]
        [InlineData("<?xml version=\"1.0\" encoding=\"utf-8\"?><enterRroRequestList xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:requestListIdentifier=\"6caf18c0-bafd-4306-9738-369eb4af555a\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\">  <d1p1:enterRroRequest d1p1:requestId=\"cd2a8e8c-4709-42bf-a17a-f06539d59b41\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"IT017E90000\" d1p1:meterSerialNumber=\"08T4E5A7414010\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"c4cd5fad-7127-4e06-b265-b3f5943ff8aa\" d1p1:itemId=\"1\" d1p1:supplyPointId=\"IT017E90001\" d1p1:meterSerialNumber=\"08T4E5A7414011\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"9456f2c8-642f-4066-be9b-54234098779b\" d1p1:itemId=\"2\" d1p1:supplyPointId=\"IT017E90002\" d1p1:meterSerialNumber=\"08T4E5A7414012\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"124b3c71-26bf-4697-af9a-324415d7de9c\" d1p1:itemId=\"3\" d1p1:supplyPointId=\"IT017E90003\" d1p1:meterSerialNumber=\"08T4E5A7414013\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"a9d75fff-c403-488a-8a4d-36b71ab9ad5d\" d1p1:itemId=\"4\" d1p1:supplyPointId=\"IT017E90004\" d1p1:meterSerialNumber=\"08T4E5A7414014\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"fe03c02e-0220-49e4-85cb-1057c459dc58\" d1p1:itemId=\"5\" d1p1:supplyPointId=\"IT017E90005\" d1p1:meterSerialNumber=\"08T4E5A7414015\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"5e10371c-5c7b-41e3-84b5-797f46b7dc5d\" d1p1:itemId=\"6\" d1p1:supplyPointId=\"IT017E90006\" d1p1:meterSerialNumber=\"08T4E5A7414016\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"4876ca02-7aaf-4073-aa91-108dd901bdf6\" d1p1:itemId=\"7\" d1p1:supplyPointId=\"IT017E90007\" d1p1:meterSerialNumber=\"08T4E5A7414017\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"81f64a85-617b-4f0b-ab40-e15231c11ced\" d1p1:itemId=\"8\" d1p1:supplyPointId=\"IT017E90008\" d1p1:meterSerialNumber=\"08T4E5A7414018\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" />  <d1p1:enterRroRequest d1p1:requestId=\"c150c3c2-274b-4f21-a3c9-bf6bf2ef007e\" d1p1:itemId=\"9\" d1p1:supplyPointId=\"IT017E90009\" d1p1:meterSerialNumber=\"08T4E5A7414019\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2022-09-16T17:06:30\" d1p1:startDate=\"2022-09-14T17:06:30\" /></enterRroRequestList>", "notfoundid", false)]
        [InlineData(null, "requestid", false)]
        [InlineData(null, null, false)]
        [InlineData("unformattedxml", null, false)]
        public void TestExtractXmlenterRroRequestListWithSingleRequestFromXmlMessage(string xmlMessage, string requestId, bool hasRequestId)
        {
            var xmlWithRequestId = EnelTwoBeatV1XmlMappingHelper.ExtractSingleRequestFromRRORequestGrouped(xmlMessage, requestId, TestContext);
            if (hasRequestId)
            {
                AssertTrue(!xmlWithRequestId.IsNullOrEmpty() && xmlWithRequestId.Contains(requestId));
                var rroReqList = xmlWithRequestId.DeserializeXml<enterRroRequestList>();
                Assert.Single(rroReqList.enterRroRequest);
            }
            else
            {
                AssertTrue(xmlWithRequestId.IsNullOrEmpty());
            }
        }
    }
}