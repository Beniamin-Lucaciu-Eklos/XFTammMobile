using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients.EnelTwoBeat;
using WriteMeterRegistersService1_0;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration
{
    public class EndDeviceConfigurationV1EnelTwoBeatRepository : EnelTwoBeatWriteMeterRegistersPortTypeClientProxyLogger, IEndDeviceConfigurationV1Repository
    {
        private readonly static string HTTP_HEADER_PARAM_NAME_TOKEN = "tk";

        public EndDeviceConfigurationV1EnelTwoBeatRepository(EnelTwoBeatWCFWriteMeterRegistersSettings settings, IMdmUnitOfWork uow)
            : base(settings, uow)
        {
            // UnitOfWork = uow;
        }

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            Use(dependency.Value);
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            UnitOfWork = dependency;
        }

        public virtual EndDeviceConfigurationWriteMeterRegistersOutcomeV1 WriteMeterRegisters(string messageToSend, string userId, DeviceSecurityKeysSearchParameters securityParameters)
        {
            string rawRequest = null;
            string rawResponse = null;

            try
            {
                var requestData = messageToSend.DeserializeXml<WriteMeterRegistersRequestData>();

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

                        bool outcome = true;
                        string errorMessage = null;
                        try
                        {
                            hesResponse = InvokeWriteMeterRegisters(requestData);

                            hesResponseBody = hesResponse?.SerializeAsXml(Encoding.UTF8);
                        }
                        catch (Exception ex)
                        {
                            outcome = false;
                            errorMessage = ex.Message;
                            throw;
                        }
                        finally
                        {
                            var url = Client.Endpoint?.Address?.ToString();
                            var method = EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods.WriteMeterRegisters;
                            var contentType = MapMdmCommunicationsTraceContentType(method);
                            var logTraceOutcome = UnitOfWork.CommunicationsTraceBuffer.TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, outcome, errorMessage, contentType, url, method.ToString(), null, rawRequest, rawResponse);

                            UnitOfWork.Logger.WriteInfo($"WriteMeterRegisters HesResponse: {hesResponseBody}");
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
                    string message = $"WriteMeterRegisters WS Error Code: {hesResponse?.Reply?.Error?.code}. Msg: {hesResponse?.Reply?.Error?.reason}";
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

        public string GetMeterSerialNumber(EndDeviceConfigurationV1Filters filters)
        {
            filters = filters ?? new EndDeviceConfigurationV1Filters();

            string deviceSerialNumber = filters.DeviceSerialNumber.IsApplicable() && filters.DeviceSerialNumber.Mode == TrnFilterMode.Equal ? filters.DeviceSerialNumber.Value : null;

            return deviceSerialNumber;
        }

        public string GetSupplyPointCode(EndDeviceConfigurationV1Filters filters)
        {
            filters = filters ?? new EndDeviceConfigurationV1Filters();

            string supplyPointCode = filters.SupplyPointCode.IsApplicable() && filters.SupplyPointCode.Mode == TrnFilterMode.Equal ? filters.SupplyPointCode.Value : null;

            return supplyPointCode;
        }

        public void Setup(IMdmUnitOfWork parent)
        {
            UnitOfWork = parent ?? throw new ArgumentNullException(nameof(parent));
        }

        // public IMdmUnitOfWork UnitOfWork { get; set; }

        ITrnUnitOfWork ITrnRepository.UnitOfWork => UnitOfWork;

        public void CheckResourceAuthorization(string id)
        {
            throw new NotImplementedException();
        }

        public void CheckResourceAuthorization(IEnumerable<string> idItems)
        {
            throw new NotImplementedException();
        }

        public string ExtractCode(string id, ITrnTextEncryptor encryptor)
        {
            string code = TrnModelKey.ExtractCode(id, encryptor);
            return code;
        }

        private MdmCommunicationsTraceContentType MapMdmCommunicationsTraceContentType(EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods method)
        {
            switch (method)
            {
                case EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods.WriteMeterRegisters:
                    return MdmCommunicationsTraceContentType.MasterfilesDevice;

                default:
                    return MdmCommunicationsTraceContentType.Other; // as default
            }
        }
    }
}
