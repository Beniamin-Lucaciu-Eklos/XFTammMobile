using System;
using TammTerranova;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged.TammTerranova;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova
{
    public class TammTerranovaClientProxyLogger : TammTerranovaClientProxy
    {
        private enum TammTerranovaClientProxyMethods
        {
            PushErpReadings,
            PushErpHourlyTraces,
            PushErpDeviceEvents,
            GetDeviceSecurityKeys,
        }

        public TammTerranovaClientProxyLogger(RetiAmmProxySettingsV1 proxySettings, IMdmUnitOfWork uow)
            : base(new TrnWCFClientSettings() { Address = proxySettings.Url })
        {
            UnitOfWork = uow;
        }

        public TammTerranovaClientProxyLogger(string address, IMdmUnitOfWork uow)
            : base(new TrnWCFClientSettings() { Address = address })
        {
            UnitOfWork = uow;
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

        public TammUploadOutcome[] InvokePushErpReadingsAndLogTrace(TammRawReading[] request)
        {
            var method = TammTerranovaClientProxyMethods.PushErpReadings;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as TammUploadOutcome[];
        }

        public TammUploadOutcome[] InvokePushErpHourlyTracesAndLogTrace(TammRawHourlyTrace[] request)
        {
            var method = TammTerranovaClientProxyMethods.PushErpHourlyTraces;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as TammUploadOutcome[];
        }

        public TammUploadOutcome[] InvokePushErpDeviceEventsAndLogTrace(TammRawDeviceEvent[] request)
        {
            var method = TammTerranovaClientProxyMethods.PushErpDeviceEvents;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as TammUploadOutcome[];
        }

        public virtual TammDeviceSecurityKey[] InvokeGetDeviceSecurityKeysAndLogTrace(TammTerranovaGetDeviceSecurityKeysRequestV1 request)
        {
            var method = TammTerranovaClientProxyMethods.GetDeviceSecurityKeys;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as TammDeviceSecurityKey[];
        }

        private object InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, TammTerranovaClientProxyMethods method, string companyId, object request)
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
                logTraceOutcome = UnitOfWork.CommunicationsTraceBuffer.TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, outcome, errorMessage, contentType, url, method.ToString(), companyId, rawRequest, rawResponse);
            }
        }

        private object InvokeClientMethod(TammTerranovaClientProxyMethods method, object request)
        {
            object response;

            switch (method)
            {
                case TammTerranovaClientProxyMethods.PushErpReadings:
                    response = Client.PushErpReadings(request as TammRawReading[]);
                    break;

                case TammTerranovaClientProxyMethods.PushErpHourlyTraces:
                    response = Client.PushErpHourlyTraces(request as TammRawHourlyTrace[]);
                    break;

                case TammTerranovaClientProxyMethods.PushErpDeviceEvents:
                    response = Client.PushErpDeviceEvents(request as TammRawDeviceEvent[]);
                    break;

                case TammTerranovaClientProxyMethods.GetDeviceSecurityKeys:
                    var requestGetDeviceSecurityKeys = request as TammTerranovaGetDeviceSecurityKeysRequestV1;
                    response = Client.GetDeviceSecurityKeys(requestGetDeviceSecurityKeys?.ExternalCompanyId, requestGetDeviceSecurityKeys?.RemoteReadingId, requestGetDeviceSecurityKeys?.DriverName, requestGetDeviceSecurityKeys?.ProfileId);
                    break;

                default:
                    throw new NotImplementedException($"method:\"{method}\" not implemented yet for trace log feature!");
            }

            return response;
        }

        private MdmCommunicationsTraceContentType MapMdmCommunicationsTraceContentType(TammTerranovaClientProxyMethods method)
        {
            switch (method)
            {
                case TammTerranovaClientProxyMethods.PushErpReadings:
                    return MdmCommunicationsTraceContentType.Reading;

                case TammTerranovaClientProxyMethods.PushErpHourlyTraces:
                    return MdmCommunicationsTraceContentType.LoadProfile;

                case TammTerranovaClientProxyMethods.PushErpDeviceEvents:
                    return MdmCommunicationsTraceContentType.DeviceEvents;

                case TammTerranovaClientProxyMethods.GetDeviceSecurityKeys:
                    return MdmCommunicationsTraceContentType.DeviceKey;

                default:
                    return MdmCommunicationsTraceContentType.Other; // as default
            }
        }
    }
}
