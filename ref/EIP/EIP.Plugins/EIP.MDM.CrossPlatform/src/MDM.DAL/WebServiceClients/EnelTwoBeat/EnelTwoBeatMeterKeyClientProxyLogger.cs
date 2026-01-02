using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatMeterKeyClientProxyLogger : EnelTwoBeatMeterKeyClientProxy
    {
        private enum EnelTwoBeatMeterKeyClientProxyMethods
        {
            queryMeterKey,
        }

        public EnelTwoBeatMeterKeyClientProxyLogger(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
            : base(settings)
        {
            UnitOfWork = uow;
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

        public EnelTwoBeatQueryKeyService.queryMeterKeyResponse InvokeQueryMeterKeyAndLogTrace(EnelTwoBeatQueryKeyService.queryMeterKeyRequest request)
        {
            var method = EnelTwoBeatMeterKeyClientProxyMethods.queryMeterKey;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as EnelTwoBeatQueryKeyService.queryMeterKeyResponse;
        }

        private object InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, EnelTwoBeatMeterKeyClientProxyMethods method, string companyId, object request)
        {
            logTraceOutcome = null;
            var outcome = true;
            var errorMessage = string.Empty;
            string rawRequest = null;
            string rawResponse = null;

            try
            {
                OnBeforeSendRequest = message => rawRequest = message;
                OnAfterReceiveReply = message => rawResponse = message;
                                
                object response = InvokeClientMethod(method, request);
                return response;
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
                var contentType = MapMdmCommunicationsTraceContentType(method);
                logTraceOutcome = UnitOfWork.CommunicationsTraceBuffer.TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, outcome, errorMessage, contentType, url, method.ToString(), companyId, rawRequest, rawResponse);
            }
        }

        private object InvokeClientMethod(EnelTwoBeatMeterKeyClientProxyMethods method, object request)
        {
            object response;

            switch (method)
            {
                case EnelTwoBeatMeterKeyClientProxyMethods.queryMeterKey:
                    response = Client.queryMeterKey(request as EnelTwoBeatQueryKeyService.queryMeterKeyRequest);
                    break;

                default:
                    throw new NotImplementedException($"method:\"{method}\" not implemented yet for trace log feature!");
            }

            return response;
        }

        private MdmCommunicationsTraceContentType MapMdmCommunicationsTraceContentType(EnelTwoBeatMeterKeyClientProxyMethods method)
        {
            switch (method)
            {
                case EnelTwoBeatMeterKeyClientProxyMethods.queryMeterKey:
                    return MdmCommunicationsTraceContentType.DeviceKey;

                default:
                    return MdmCommunicationsTraceContentType.Other; // as default
            }
        }
    }
}
