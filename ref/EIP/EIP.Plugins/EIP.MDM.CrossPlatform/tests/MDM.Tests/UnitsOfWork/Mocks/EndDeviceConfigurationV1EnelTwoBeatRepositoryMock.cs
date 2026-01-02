using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients.EnelTwoBeat;
using WriteMeterRegistersService1_0;

namespace Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork.Mocks
{
    internal class EndDeviceConfigurationV1EnelTwoBeatRepositoryMock : EndDeviceConfigurationV1EnelTwoBeatRepository
    {
        private const string HTTP_HEADER_PARAM_NAME_TOKEN = "tk";

        private bool _failWS;
        private bool _failToken;
        private bool _failWriteRegister;

        public EndDeviceConfigurationV1EnelTwoBeatRepositoryMock(EnelTwoBeatWCFWriteMeterRegistersSettings settings, IMdmUnitOfWork uow, bool failWS = false, bool failToken = false, bool failWriteRegister = false)
            : base(settings, uow)
        {
            _failToken = failToken;
            _failWS = failWS;
            _failWriteRegister = failWriteRegister;
        }

        public override EndDeviceConfigurationWriteMeterRegistersOutcomeV1 WriteMeterRegisters(string messageToSend, string userId, DeviceSecurityKeysSearchParameters securityParameters)
        {
            string rawRequest = messageToSend;
            string rawResponse;
            if (_failWriteRegister)
                rawResponse = "<?xml version=\"1.0\" encoding=\"utf-8\"?><WriteMeterRegistersResponseData xmlns:tm=\"http://twobeat.enel.com/writemeterregisters/types/1.0\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/writemeterregisters/types/1.0 WriteMeterRegistersRequest1.0.xsd\"><tm:Header><tm:Verb>reply</tm:Verb><tm:Noun>EndDeviceControl</tm:Noun><tm:Source>EnelTB</tm:Source><tm:CorrelationID>testCorrelationID</tm:CorrelationID><tm:MessageID>testMessageID</tm:MessageID><tm:User><tm:userID>testUserID</tm:userID><tm:Organisation /></tm:User></tm:Header><tm:Reply><tm:ID>testReplyID</tm:ID><tm:Result>FAILED</tm:Result><tm:Timestamp>2024-03-11T13:08:00.00</tm:Timestamp><tm:Error><tm:code>testErrCode</tm:code><tm:reason>testErrReason</tm:reason></tm:Error></tm:Reply></WriteMeterRegistersResponseData>";
            else
                rawResponse = "<?xml version=\"1.0\" encoding=\"utf-8\"?><WriteMeterRegistersResponseData xmlns:tm=\"http://twobeat.enel.com/writemeterregisters/types/1.0\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://twobeat.enel.com/writemeterregisters/types/1.0 WriteMeterRegistersRequest1.0.xsd\"><tm:Header><tm:Verb>reply</tm:Verb><tm:Noun>EndDeviceControl</tm:Noun><tm:Source>EnelTB</tm:Source><tm:CorrelationID>testCorrelationID</tm:CorrelationID><tm:MessageID>testMessageID</tm:MessageID><tm:User><tm:userID>testUserID</tm:userID><tm:Organisation /></tm:User></tm:Header><tm:Reply><tm:ID>testReplyID</tm:ID><tm:Result>OK</tm:Result><tm:Timestamp>2024-03-11T15:05:00.00</tm:Timestamp></tm:Reply></WriteMeterRegistersResponseData>";

            try
            {
                var requestData = messageToSend.DeserializeXml<WriteMeterRegistersRequestData>();
                var responseData = rawResponse.DeserializeXml<WriteMeterRegistersResponseData>();

                OnBeforeSendRequest = message => rawRequest = message;
                OnAfterReceiveReply = message => rawResponse = message;

                WriteMeterRegistersResponseData hesResponse = null;
                string hesResponseBody = null;

                try
                {
                    using (new OperationContextScope(Client.InnerChannel))
                    {
                        // Add the token to the HTTP Header
                        HttpRequestMessageProperty requestMessage = new HttpRequestMessageProperty();

                        requestMessage.Headers[HTTP_HEADER_PARAM_NAME_TOKEN] = securityParameters?.GetTokenOutcome?.Token ?? string.Empty;

                        OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name]
                           = requestMessage;

                        try
                        {
                            if (_failWS)
                                throw new Exception("Testing WS failure");

                            hesResponse = responseData;

                            hesResponseBody = hesResponse?.SerializeAsXml(Encoding.UTF8);

                            //hesResponse = new WriteMeterRegistersResponseData()
                            //{
                            //    Header = new HeaderResponseType()
                            //    {
                            //        CorrelationID = "corrId",
                            //        MessageID = "msgId",
                            //        Noun = HeaderResponseTypeNoun.EndDeviceControl,
                            //        Source = "enelTB",
                            //        User = new UserType() { 
                            //            userID = "usrId", 
                            //            Organisation = new OrganisationType { mRID = "orgRID" } 
                            //        },
                            //        Verb = HeaderResponseTypeVerb.reply
                            //    },
                            //    Reply = new ReplyType()
                            //    {
                            //        Error = _failWS ? new ErrorType() { 
                            //            code = "testErrCode", 
                            //            reason = "mocked WS client" 
                            //        } : null,
                            //        ID = "testId",
                            //        Result = _failWS ? ReplyTypeResult.FAILED : ReplyTypeResult.OK,
                            //        Timestamp = DateTime.Now,
                            //    }
                            //};
                        }
                        finally
                        {
                            var url = Client.Endpoint?.Address?.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound, additionalInformations: () => $"Cannot complete the WriteMeterRegisters request to EnelTwoBeat: {ex.Message}");
                }

                bool hasWritten = hesResponse != null && hesResponse.Reply != null && hesResponse.Reply.Result == ReplyTypeResult.OK;

                EndDeviceConfigurationWriteMeterRegistersV1HesHelper.LogForCompletedRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, hasWritten, UnitOfWork.Logger, Enel2BeatHesLogTags.WriteMeterRegisters, EnelLogTags.WebService);

                if (hasWritten)
                {
                    var outcome = EndDeviceConfigurationWriteMeterRegistersOutcomeV1.BuildForSuccessOutcome(hesResponseBody, rawRequest, rawResponse);
                    return outcome;
                }
                else
                {
                    string message = $"Cannot complete a write meter registers from {Client.Endpoint?.Address}. Ws Error Code: {hesResponse?.Reply?.Error?.code}. Ws Error Message: {hesResponse?.Reply?.Error?.reason}";
                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.RejectedRequest, Message = message };
                    var outcome = EndDeviceConfigurationWriteMeterRegistersOutcomeV1.BuildForFailedOutcome(hesResponseBody, failureInfo, rawRequest, rawResponse);
                    return outcome;
                }
            }
            catch (TrnResourceNotFoundException ex)
            {
                EndDeviceConfigurationWriteMeterRegistersV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, Enel2BeatHesLogTags.WriteMeterRegisters, EnelLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = TrnErrorCode.HostNotFound, Message = ex.Message };
                var outcome = EndDeviceConfigurationWriteMeterRegistersOutcomeV1.BuildForFailedOutcome(null, failureInfo, rawRequest, rawResponse);
                return outcome;
            }
            catch (Exception ex)
            {
                EndDeviceConfigurationWriteMeterRegistersV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, Enel2BeatHesLogTags.WriteMeterRegisters, EnelLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = TrnErrorCode.CriticalClientError, Message = ex.Message };
                var outcome = EndDeviceConfigurationWriteMeterRegistersOutcomeV1.BuildForFailedOutcome(null, failureInfo, rawRequest, rawResponse);
                return outcome;
            }
        }
    }
}
