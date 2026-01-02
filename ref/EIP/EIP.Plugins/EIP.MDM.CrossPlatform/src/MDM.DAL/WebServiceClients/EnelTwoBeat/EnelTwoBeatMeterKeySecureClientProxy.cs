using EnelTwoBeatQueryKeyService1_1;
using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.ServiceModel.Security.Tokens;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatMeterKeySecureClientProxy : MdmWCFHesClientProxy<QueryMeterKeyPortTypeClient, QueryMeterKeyPortType, MdmWCFHesMeterKeyClientSettings>
    {
        public MdmCommunicationsTraceExternalSystem ExternalSystem { get; }

        public EnelTwoBeatMeterKeySecureClientProxy(MdmWCFHesMeterKeyClientSettings settings)
            : base(settings)
        {
            ExternalSystem = MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes;
        }

        protected override QueryMeterKeyPortTypeClient OnCreateClient(MdmWCFHesMeterKeyClientSettings settings)
        {
            QueryMeterKeyPortTypeClient client;

            switch (settings.SecurityImplementationKind.GetValueOrDefault(MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken))
            {
                case MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken:
                    client = OnCreateEnelTwoBeatSecureWithTokenClient(settings);
                    break;

                default:
                    throw new TrnNotSupportedException($"Secure Web Service for device keys of kind {settings.SecurityImplementationKind} not implemented yet!");
            }

            return client;
        }

        protected QueryMeterKeyPortTypeClient OnCreateEnelTwoBeatSecureWithTokenClient(MdmWCFHesMeterKeyClientSettings settings)
        {
            Binding binding = GetSymmetricBinding(settings.Address.IsHttps());

            var serviceCertificate = new X509Certificate2(settings.ServiceCertificate, settings.ServicePasswordCertificate);

            var uri = new Uri(settings.Address);
            EndpointAddress baseAddress = GetEndpointAddress(settings.DnsServerIdentity, uri);

            EndpointAddressBuilder builder = new EndpointAddressBuilder(baseAddress);
            var endPoint = builder.ToEndpointAddress();

            QueryMeterKeyPortTypeClient client = new QueryMeterKeyPortTypeClient(binding, endPoint);

            client.ClientCredentials.ServiceCertificate.DefaultCertificate = serviceCertificate;

            client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(settings.ClientCertificate, settings.ClientPasswordCertificate);

            return client;
        }

        private new Binding GetSymmetricBinding(bool useHttps)
        {
            System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            CustomBinding binding = new CustomBinding();

            SymmetricSecurityBindingElement ssbe = new SymmetricSecurityBindingElement();

            ssbe.MessageSecurityVersion = MessageSecurityVersion.WSSecurity11WSTrust13WSSecureConversation13WSSecurityPolicy12BasicSecurityProfile10;

            ssbe.ProtectionTokenParameters = new X509SecurityTokenParameters
            {
                InclusionMode = SecurityTokenInclusionMode.Never,
                RequireDerivedKeys = true,
                X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint,
            };

            ssbe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt;

            ssbe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
            ssbe.EnableUnsecuredResponse = true;
            ssbe.IncludeTimestamp = true;
            ssbe.LocalClientSettings.TimestampValidityDuration = new TimeSpan(1, 0, 0);
            ssbe.SetKeyDerivation(true);
            ssbe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.Basic128Rsa15;

            binding.Elements.Clear();
            binding.Elements.Add(ssbe);
            binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8) { ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas() { MaxDepth = 65536, MaxArrayLength = 65536, MaxBytesPerRead = 65536, MaxStringContentLength = 65536, MaxNameTableCharCount = 65536 } });

            if (useHttps)
                binding.Elements.Add(new HttpsTransportBindingElement());
            else
                binding.Elements.Add(new HttpTransportBindingElement());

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