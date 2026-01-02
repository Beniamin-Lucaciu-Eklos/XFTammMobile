using HesTerranova;
using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova
{
    /* 
        Problema: con 2 o più endpoint il costruttore senza parametri della classe SACServiceClient viene eliminato, la classe HesTerranovaClientProxy non compila dopo aggiornamento reference del SAC
        Soluzione:
        1) Aprire la solution RetiSAC.sln
        2) Aprire il file App.config del progetto SACService.DSL
        3) commentare le due righe sotto:
            <endpoint name="tpSac_SSL" address="" binding="basicHttpBinding" bindingConfiguration="BasicHttpCertificateWithTransport" contract="SACService.DSL.ISACService" />
            <endpoint address="mex" binding="mexHttpsBinding" contract="IMetadataExchange" />
          (cioè tutti gli endpoint di <service name="SACService.DSL.SACService" tranne <endpoint name="tpSac"...)
        4) aggiornare nuovamente le reference del SAC
        
        Riferimento: @gtarsi (#47844)
     */
    public class HesTerranovaClientProxy : MdmWCFHesClientProxy<SACServiceClient, ISACService, MdmWCFHesMeterKeyClientSettings>
    {
        public ISACService HesClient => Client;

        public HesTerranovaClientProxy(MdmWCFHesMeterKeyClientSettings settings)
            : base(settings)
        {
        }

        protected override SACServiceClient OnCreateClient(MdmWCFHesMeterKeyClientSettings settings)
        {
            Binding binding;

            if (settings.Address.IsHttps())
            {
                var wsHttpBinding = new WSHttpBinding();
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

            SACServiceClient client = new SACServiceClient(binding, new EndpointAddress(settings.Address));
            return client;
        }
    }
}
