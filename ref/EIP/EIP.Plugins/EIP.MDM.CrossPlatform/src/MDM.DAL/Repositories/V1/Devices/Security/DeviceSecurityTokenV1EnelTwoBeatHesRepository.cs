using EnelTwoBeatSecureTokenService;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public class DeviceSecurityTokenV1EnelTwoBeatHesRepository : EnelTwoBeatSecurityTokenClientProxyLogger, IDeviceSecurityTokenV1Repository
    {
        public DeviceSecurityTokenV1EnelTwoBeatHesRepository(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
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

        public DeviceSecurityTokenOnHesOutcomeV1 GetToken(string pin)
        {            
            string rawRequest = null;
            string rawResponse = null;
            DeviceSecurityTokenOnHesOutcomeV1 outcome = null;

            try
            {
                OnBeforeSendRequest = message => rawRequest = message;
                OnAfterReceiveReply = message => rawResponse = message;

                getSecurityTokenResponseData tokenResponse = null;

                string mdmRequestId = Guid.NewGuid().ToString(); //.Substring(0, 32);

                var getSecurityTokenRequest = new getSecurityTokenRequestData()
                {
                    user = pin,
                    requestId = mdmRequestId
                };

                bool tokenRequestOutcome = true;
                string errorMessage = null;
                try
                {
                    // tokenResponse = Client.getSecurityToken(getSecurityTokenRequest);
                    tokenResponse = InvokeGetSecurityToken(getSecurityTokenRequest);
                }
                catch (Exception ex)
                {
                    tokenRequestOutcome = false;
                    errorMessage = ex.Message;
                    UnitOfWork.Logger.WriteError(ex);
                    TrnValidation.Against.NotFound(true, () => UnitOfWork.Resources, () => TrnErrorCode.HostNotFound, additionalInformations: () => $"Cannot complete the getSecurityToken request to EnelTwoBeat: {ex.Message}");
                }
                finally
                {
                    var url = Client.Endpoint?.Address?.ToString();
                    var method = EnelTwoBeatSecurityTokenClientProxyMethods.getSecurityToken;
                    var contentType = MapMdmCommunicationsTraceContentType(method);
                    var logTraceOutcome = UnitOfWork.CommunicationsTraceBuffer.TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, tokenRequestOutcome, errorMessage, contentType, url, method.ToString(), null, rawRequest, rawResponse);
                }

                bool hasToken = tokenResponse != null && tokenResponse.responseStatus == getSecurityTokenResponseDataResponseStatus.OK;

                if (hasToken)
                {
                    DeviceSecurityTokenV1HesHelper.LogForCompletedRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, EnelLogTags.WebService);

                    outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForSuccessOutcome(tokenResponse.securityToken, rawRequest, rawResponse);
                    return outcome;
                }
                else
                {
                    string message = $"No token retrieved from {Client.Endpoint?.Address}. Ws Error Code: {tokenResponse?.errorCode}. Ws Error Message: {tokenResponse?.errorMessage}";
                    
                    DeviceSecurityTokenV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, new Exception(message), UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, EnelLogTags.WebService);

                    var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.NoDataRetrieved, Message = message };
                    outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                    return outcome;
                }
            }
            catch (TrnResourceNotFoundException ex)
            {
                DeviceSecurityTokenV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, EnelLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.HostNotFound, Message = ex.Message };
                outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
            catch (Exception ex)
            {
                DeviceSecurityTokenV1HesHelper.LogForFailureRequest(Client.Endpoint?.Address?.ToString(), rawRequest, rawResponse, ex, UnitOfWork.Logger, TammMobileLogTags.SecurityKeys, EnelLogTags.WebService);

                var failureInfo = new FailureInfoV1() { Code = MdmErrorCode.CriticalClientError, Message = ex.Message };
                outcome = DeviceSecurityTokenOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, rawRequest, rawResponse);
                return outcome;
            }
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

        private MdmCommunicationsTraceContentType MapMdmCommunicationsTraceContentType(EnelTwoBeatSecurityTokenClientProxyMethods method)
        {
            switch (method)
            {
                case EnelTwoBeatSecurityTokenClientProxyMethods.getSecurityToken:
                    return MdmCommunicationsTraceContentType.DeviceKey;

                default:
                    return MdmCommunicationsTraceContentType.Other; // as default
            }
        }
    }
}