using Terranova.CrossPlatform.Core.Abstractions;
using EnelTwoBeatSecureTokenService;
using System;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.ServiceModel.Security.Tokens;
using System.Text;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatSecurityTokenClientProxy : MdmWCFHesClientProxy<GetSecurityTokenPortTypeClient, GetSecurityTokenPortType, MdmWCFHesMeterKeyClientSettings>
    {
        public EnelTwoBeatSecurityTokenClientProxy(MdmWCFHesMeterKeyClientSettings settings)
            : base(settings)
        {
        }

        protected override GetSecurityTokenPortTypeClient OnCreateClient(MdmWCFHesMeterKeyClientSettings settings)
        {
            GetSecurityTokenPortTypeClient client;

            client = OnCreateEnelTwoBeatSecurityTokenClient(settings);

            return client;
        }

        protected GetSecurityTokenPortTypeClient OnCreateEnelTwoBeatSecurityTokenClient(MdmWCFHesMeterKeyClientSettings settings)
        {
            Binding binding = GetAsymmetricBinding(settings.Address.IsHttps());
            
            var serviceCertificate = new X509Certificate2(settings.ServiceCertificate, settings.ServicePasswordCertificate);

            var uri = new Uri(settings.Address);
            EndpointAddress endPoint = GetEndpointAddress(settings.DnsServerIdentity, uri);

            var client = new GetSecurityTokenPortTypeClient(binding, endPoint);

            client.ClientCredentials.ServiceCertificate.DefaultCertificate = serviceCertificate;

            client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(settings.ClientCertificate, settings.ClientPasswordCertificate);

            return client;
        }

        private static Binding GetAsymmetricBinding(bool useHttps)
        {
            AsymmetricSecurityBindingElement asbe = new AsymmetricSecurityBindingElement();
            asbe.MessageSecurityVersion = MessageSecurityVersion.WSSecurity11WSTrustFebruary2005WSSecureConversationFebruary2005WSSecurityPolicy11BasicSecurityProfile10;

            asbe.InitiatorTokenParameters = new X509SecurityTokenParameters
            {
                InclusionMode = SecurityTokenInclusionMode.Never,
                X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint
            };
            asbe.RecipientTokenParameters = new X509SecurityTokenParameters
            {
                InclusionMode = SecurityTokenInclusionMode.Never,
                X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint,
            };
            asbe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt;

            asbe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
            asbe.EnableUnsecuredResponse = true;
            asbe.IncludeTimestamp = false;
            asbe.SetKeyDerivation(false);
            asbe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.TripleDesRsa15;
            asbe.EndpointSupportingTokenParameters.Signed.Add(new X509SecurityTokenParameters());

            asbe.LocalClientSettings.DetectReplays = false;

            CustomBinding binding = new CustomBinding();
            binding.Elements.Add(asbe);
            binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));

            if (useHttps)
            {
                HttpsTransportBindingElement httpsBindingElement = new HttpsTransportBindingElement();
                httpsBindingElement.RequireClientCertificate = true;
                binding.Elements.Add(httpsBindingElement);
            }
            else
            {
                HttpTransportBindingElement httpBindingElement = new HttpTransportBindingElement();
                binding.Elements.Add(httpBindingElement);
            }

            //TODO: check if these timeout are too high
            int iSendTimeout = 3600;
            int iReceiveTimeout = 3600;
            TimeSpan sendTimeout = new TimeSpan(0, 0, iSendTimeout);
            TimeSpan receiveTimeout = new TimeSpan(0, 0, iReceiveTimeout);
            binding.ReceiveTimeout = receiveTimeout;
            binding.OpenTimeout = receiveTimeout;
            binding.SendTimeout = sendTimeout;
            binding.CloseTimeout = sendTimeout;

            return binding;
        }
    }
}
