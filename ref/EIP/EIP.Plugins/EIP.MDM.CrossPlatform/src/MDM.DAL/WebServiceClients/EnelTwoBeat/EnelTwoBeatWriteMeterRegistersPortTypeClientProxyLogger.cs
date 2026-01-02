using System;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients.EnelTwoBeat;
using WriteMeterRegistersService1_0;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatWriteMeterRegistersPortTypeClientProxyLogger : EnelTwoBeatWriteMeterRegistersPortTypeClientProxy
    {
        protected enum EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods
        {
            WriteMeterRegisters,
        }

        public EnelTwoBeatWriteMeterRegistersPortTypeClientProxyLogger(EnelTwoBeatWCFWriteMeterRegistersSettings settings, IMdmUnitOfWork uow)
            : base(settings)
        {
            UnitOfWork = uow;
        }

        public IMdmUnitOfWork UnitOfWork { get; set; }

        public WriteMeterRegistersResponseData InvokeWriteMeterRegisters(WriteMeterRegistersRequestData request)
        {
            var method = EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods.WriteMeterRegisters;
            object response = InvokeClientMethodAndGetResponse(method, request);
            return response as WriteMeterRegistersResponseData;
        }

        private object InvokeClientMethodAndGetResponse(EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods method, object request)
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

        private object InvokeClientMethod(EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods method, object request)
        {
            object response;

            switch (method)
            {
                case EnelTwoBeatWriteMeterRegistersPortTypeClientProxyMethods.WriteMeterRegisters:
                    response = Client.WriteMeterRegisters(request as WriteMeterRegistersRequestData);
                    break;

                default:
                    throw new NotImplementedException($"method:\"{method}\" not implemented yet for trace log feature!");
            }

            return response;
        }
    }
}
