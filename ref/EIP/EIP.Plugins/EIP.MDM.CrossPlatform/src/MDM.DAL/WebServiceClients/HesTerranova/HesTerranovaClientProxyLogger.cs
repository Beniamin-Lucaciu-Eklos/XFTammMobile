using HesTerranova;
using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova
{
    public class HesTerranovaClientProxyLogger : HesTerranovaClientProxy
    {
        private enum HesTerranovaClientProxyMethods
        {
            CreaPDR,
            AggiornaDatiPDR,
            DeletePDR,
            ConfiguraPDR,
            ConfiguraPdrMultipli,
            CommandForUnknownDevice,
            SetDriverNamebyDisco,
            ChangeFirmware,
        }

        public HesTerranovaClientProxyLogger(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow)
            : base(new MdmWCFHesMeterKeyClientSettings() { Address = plugin.PrimaryAddress, SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None })
        {
            UnitOfWork = uow;
        }

        public HesTerranovaClientProxyLogger(string address, IMdmUnitOfWork uow)
            : base(new MdmWCFHesMeterKeyClientSettings() { Address = address, SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None })
        {
            UnitOfWork = uow;
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

        public CreaPDR2Response InvokeCreaPDRAndLogTrace(CreaPDR2Request request)
        {
            var method = HesTerranovaClientProxyMethods.CreaPDR;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as CreaPDR2Response;
        }

        public AggiornaDatiPDR2Response InvokeAggiornaDatiPDRAndLogTrace(AggiornaDatiPDR2Request request)
        {
            var method = HesTerranovaClientProxyMethods.AggiornaDatiPDR;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as AggiornaDatiPDR2Response;
        }

        public DeletePDRResponse InvokeDeletePDRAndLogTrace(DeletePDRRequest request)
        {
            var method = HesTerranovaClientProxyMethods.DeletePDR;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as DeletePDRResponse;
        }

        public ConfiguraPDRResponse InvokeConfiguraPDRAndLogTrace(ConfiguraPDRRequest request)
        {
            var method = HesTerranovaClientProxyMethods.ConfiguraPDR;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as ConfiguraPDRResponse;
        }

        public ConfiguraPdrMultipliResponse InvokeConfiguraPdrMultipliAndLogTrace(ConfiguraPdrMultipliRequest request)
        {
            var method = HesTerranovaClientProxyMethods.ConfiguraPdrMultipli;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as ConfiguraPdrMultipliResponse;
        }

        public CommandForUnknownDeviceResponse InvokeCommandForUnknownDeviceAndLogTrace(CommandForUnknownDeviceRequest request)
        {
            var method = HesTerranovaClientProxyMethods.CommandForUnknownDevice;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as CommandForUnknownDeviceResponse;
        }

        public SetDriverNamebyDisco2Response InvokeSetDriverNamebyDiscoAndLogTrace(SetDriverNamebyDisco2Request request)
        {
            var method = HesTerranovaClientProxyMethods.SetDriverNamebyDisco;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, null, request);
            return response as SetDriverNamebyDisco2Response;
        }

        public ChangeFirmwareResponse InvokeChangeFirmwareAndLogTrace(ChangeFirmwareRequest request, string companyId)
        {
            var method = HesTerranovaClientProxyMethods.ChangeFirmware;
            object response = InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, method, companyId, request);
            return response as ChangeFirmwareResponse;
        }

        private object InvokeClientMethodAndLogTraceMessage(out InternalCommunicationsTraceBufferedOutcomeV1 logTraceOutcome, HesTerranovaClientProxyMethods method, string companyId, object request)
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
                logTraceOutcome = UnitOfWork.CommunicationsTraceBuffer.TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem.TerranovaHes, outcome, errorMessage, contentType, url, method.ToString(), companyId, rawRequest, rawResponse);
            }
        }

        private object InvokeClientMethod(HesTerranovaClientProxyMethods method, object request)
        {
            object response;

            switch (method)
            {
                case HesTerranovaClientProxyMethods.CreaPDR:
                    response = Client.CreaPDR2(request as CreaPDR2Request);
                    break;

                case HesTerranovaClientProxyMethods.AggiornaDatiPDR:
                    response = Client.AggiornaDatiPDR2(request as AggiornaDatiPDR2Request);
                    break;

                case HesTerranovaClientProxyMethods.DeletePDR:
                    response = Client.DeletePDR(request as DeletePDRRequest);
                    break;

                case HesTerranovaClientProxyMethods.ConfiguraPDR:
                    response = Client.ConfiguraPDR(request as ConfiguraPDRRequest);
                    break;

                case HesTerranovaClientProxyMethods.ConfiguraPdrMultipli:
                    response = Client.ConfiguraPdrMultipli(request as ConfiguraPdrMultipliRequest);
                    break;
                case HesTerranovaClientProxyMethods.CommandForUnknownDevice:
                    response = Client.CommandForUnknownDevice(request as CommandForUnknownDeviceRequest);
                    break;

                case HesTerranovaClientProxyMethods.SetDriverNamebyDisco:
                    response = Client.SetDriverNamebyDisco2(request as SetDriverNamebyDisco2Request);
                    break;

                case HesTerranovaClientProxyMethods.ChangeFirmware:
                    response = Client.ChangeFirmware(request as ChangeFirmwareRequest);
                    break;

                default:
                    throw new NotImplementedException($"method:\"{method}\" not implemented yet for trace log feature!");
            }

            return response;
        }

        private MdmCommunicationsTraceContentType MapMdmCommunicationsTraceContentType(HesTerranovaClientProxyMethods method)
        {
            switch (method)
            {
                case HesTerranovaClientProxyMethods.CreaPDR:
                    return MdmCommunicationsTraceContentType.MasterfilesDevice;

                case HesTerranovaClientProxyMethods.AggiornaDatiPDR:
                    return MdmCommunicationsTraceContentType.MasterfilesDevice;

                case HesTerranovaClientProxyMethods.DeletePDR:
                    return MdmCommunicationsTraceContentType.MasterfilesDevice;

                case HesTerranovaClientProxyMethods.ConfiguraPDR:
                    return MdmCommunicationsTraceContentType.CommandRequest;

                case HesTerranovaClientProxyMethods.ConfiguraPdrMultipli:
                    return MdmCommunicationsTraceContentType.CommandRequest;

                case HesTerranovaClientProxyMethods.CommandForUnknownDevice:
                    return MdmCommunicationsTraceContentType.CommandRequest;

                case HesTerranovaClientProxyMethods.SetDriverNamebyDisco:
                    return MdmCommunicationsTraceContentType.HesProtocolsEnabled;

                case HesTerranovaClientProxyMethods.ChangeFirmware:
                    return MdmCommunicationsTraceContentType.FirmwareAlignment;

                default:
                    return MdmCommunicationsTraceContentType.Other; // as default
            }
        }
    }
}
