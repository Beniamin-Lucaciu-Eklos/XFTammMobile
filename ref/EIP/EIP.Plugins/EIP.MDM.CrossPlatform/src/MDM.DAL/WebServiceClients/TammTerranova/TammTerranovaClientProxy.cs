using HesTerranova;
using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using TammTerranova;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova
{
    public class TammTerranovaClientProxy : MdmWCFHesClientProxy<MDMServiceEventsClient, IMDMServiceEvents, TrnWCFClientSettings>
    {
        public IMDMServiceEvents TammClient => Client;

        public TammTerranovaClientProxy(TrnWCFClientSettings settings)
            : base(settings)
        {
        }

        protected override MDMServiceEventsClient OnCreateClient(TrnWCFClientSettings settings)
        {
            Binding binding;

            if (settings.Address.IsHttps())
            {
                var wsHttpBinding = new WSHttpBinding();
                wsHttpBinding.MaxReceivedMessageSize = 2147483647;
                wsHttpBinding.Security.Mode = SecurityMode.Transport;
                wsHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
                binding = wsHttpBinding;
            }
            else
            {
                var basicHttpBinding = new BasicHttpBinding();
                basicHttpBinding.MaxReceivedMessageSize = 2147483647;
                binding = basicHttpBinding;
            }

            MDMServiceEventsClient client = new MDMServiceEventsClient(binding, new EndpointAddress(settings.Address));
            return client;
        }
    }
}
