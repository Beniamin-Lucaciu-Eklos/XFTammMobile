using EnelTwoBeatQueryKeyService1_1;
using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatMeterKeySecureClientProxyLogger : EnelTwoBeatMeterKeySecureClientProxy
    {
        protected enum EnelTwoBeatMeterKeySecureClientProxyMethods
        {
            queryMeterKey,
        }

        public EnelTwoBeatMeterKeySecureClientProxyLogger(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
            : base(settings)
        {
            UnitOfWork = uow;
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

        public queryMeterKeyResponse InvokeQueryMeterKey(queryMeterKeyRequest request)
        {
            var method = EnelTwoBeatMeterKeySecureClientProxyMethods.queryMeterKey;
            object response = InvokeQueryMeterClientMethod(method, request);
            return response as queryMeterKeyResponse;
        }

        private object InvokeQueryMeterClientMethod(EnelTwoBeatMeterKeySecureClientProxyMethods method, object request)
        {
            try
            {
                object response = InvokeClientMethod(method, request);
                return response;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error invoking client method {method}: {ex.Message}");
                throw;
            }
        }

        private object InvokeClientMethod(EnelTwoBeatMeterKeySecureClientProxyMethods method, object request)
        {
            object response;

            switch (method)
            {
                case EnelTwoBeatMeterKeySecureClientProxyMethods.queryMeterKey:
                    response = Client.queryMeterKey(request as queryMeterKeyRequest);
                    break;

                default:
                    throw new NotImplementedException($"method:\"{method}\" not implemented yet for trace log feature!");
            }

            return response;
        }
    }
}
