using EnelTwoBeatSecureTokenService;
using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatSecurityTokenClientProxyLogger : EnelTwoBeatSecurityTokenClientProxy
    {
        protected enum EnelTwoBeatSecurityTokenClientProxyMethods
        {
            getSecurityToken,
        }

        public EnelTwoBeatSecurityTokenClientProxyLogger(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
            : base(settings)
        {
            UnitOfWork = uow;
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

        public getSecurityTokenResponseData InvokeGetSecurityToken(getSecurityTokenRequestData request)
        {
            var method = EnelTwoBeatSecurityTokenClientProxyMethods.getSecurityToken;
            object response = InvokeClientMethodMethod(method, request);
            return response as getSecurityTokenResponseData;
        }

        private object InvokeClientMethodMethod(EnelTwoBeatSecurityTokenClientProxyMethods method, object request)
        {
            try
            {
                object response = InvokeClientMethod(method, request);
                return response;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Error invoking security token client method {method}: {ex.Message}");
                throw;
            }
        }

        private object InvokeClientMethod(EnelTwoBeatSecurityTokenClientProxyMethods method, object request)
        {
            object response;

            switch (method)
            {
                case EnelTwoBeatSecurityTokenClientProxyMethods.getSecurityToken:
                    response = Client.getSecurityToken(request as getSecurityTokenRequestData);
                    break;

                default:
                    throw new NotImplementedException($"method:\"{method}\" not implemented yet for trace log feature!");
            }

            return response;
        }
    }
}
