using System;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.ServiceModel.Security.Tokens;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.EnelTwoBeatQueryKeyService;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatMeterKeyClientProxy : MdmWCFHesClientProxy<QueryMeterKeyPortTypeClient, QueryMeterKeyPortType, MdmWCFHesMeterKeyClientSettings>
    {
        public EnelTwoBeatMeterKeyClientProxy(MdmWCFHesMeterKeyClientSettings settings)
            : base(settings)
        {
        }

        protected override QueryMeterKeyPortTypeClient OnCreateClient(MdmWCFHesMeterKeyClientSettings settings)
        {
            QueryMeterKeyPortTypeClient client;

            switch (settings.SecurityImplementationKind.GetValueOrDefault(MdmHesMeterKeyClientSecurityImplementationKind.None))
            {
                case MdmHesMeterKeyClientSecurityImplementationKind.None:
                    client = OnCreateHttpClient(settings.Address);
                    break;

                case MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecure:
                    client = OnCreateEnelTwoBeatSecureClient(settings);
                    break;

                default:
                    throw new TrnNotSupportedException($"Device keys Web Service security implementation kind {settings.SecurityImplementationKind} not implemented yet!");
            }

            return client;
        }

        private QueryMeterKeyPortTypeClient OnCreateHttpClient(string remoteAddress)
        {
            int iSendTimeout = 3600;
            int iReceiveTimeout = 3600;

            CustomBinding binding = new CustomBinding();
            TimeSpan sendTimeout = new TimeSpan(0, 0, iSendTimeout);
            TimeSpan receiveTimeout = new TimeSpan(0, 0, iReceiveTimeout);
            binding.ReceiveTimeout = receiveTimeout;
            binding.OpenTimeout = receiveTimeout;
            binding.SendTimeout = sendTimeout;
            binding.CloseTimeout = sendTimeout;
            binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap12, System.Text.Encoding.UTF8));
            binding.Elements.Add(new HttpTransportBindingElement()
            {
                ManualAddressing = false,
                MaxBufferPoolSize = 524288,
                MaxReceivedMessageSize = 65536,
                AllowCookies = false,
                AuthenticationScheme = System.Net.AuthenticationSchemes.Anonymous,
                BypassProxyOnLocal = false,
                DecompressionEnabled = true,
                HostNameComparisonMode = HostNameComparisonMode.StrongWildcard,
                KeepAliveEnabled = true,
                MaxBufferSize = 65536,
                MaxPendingAccepts = 0,
                //MessageHandlerFactory = new HttpMessageHandlerFactory(),
                ProxyAuthenticationScheme = System.Net.AuthenticationSchemes.Anonymous,
                TransferMode = TransferMode.Buffered,
                UnsafeConnectionNtlmAuthentication = false,
                UseDefaultWebProxy = true,
                ExtendedProtectionPolicy = new ExtendedProtectionPolicy(PolicyEnforcement.Never),
                WebSocketSettings = new WebSocketTransportSettings()
                {
                    TransportUsage = WebSocketTransportUsage.Never,
                    CreateNotificationOnConnection = false,
                    DisablePayloadMasking = false,
                    MaxPendingConnections = 0,
                }
            });

            EndpointAddress endPoint = new EndpointAddress(new Uri(remoteAddress));

            QueryMeterKeyPortTypeClient client = new QueryMeterKeyPortTypeClient(binding, endPoint);
            return client;
        }

        protected QueryMeterKeyPortTypeClient OnCreateEnelTwoBeatSecureClient(MdmWCFHesMeterKeyClientSettings settings)
        {
            int iSendTimeout = 3600;
            int iReceiveTimeout = 3600;

            CustomBinding binding = new CustomBinding();
            TimeSpan sendTimeout = new TimeSpan(0, 0, iSendTimeout);
            TimeSpan receiveTimeout = new TimeSpan(0, 0, iReceiveTimeout);
            binding.ReceiveTimeout = receiveTimeout;
            binding.OpenTimeout = receiveTimeout;
            binding.SendTimeout = sendTimeout;
            binding.CloseTimeout = sendTimeout;

            var ssbe = new SymmetricSecurityBindingElement()
            {
                MessageSecurityVersion = MessageSecurityVersion.WSSecurity11WSTrust13WSSecureConversation13WSSecurityPolicy12BasicSecurityProfile10,
                ProtectionTokenParameters = new X509SecurityTokenParameters
                {
                    InclusionMode = SecurityTokenInclusionMode.Never,
                    RequireDerivedKeys = true,
                    X509ReferenceStyle = X509KeyIdentifierClauseType.Thumbprint,
                },
                MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncrypt,
                SecurityHeaderLayout = SecurityHeaderLayout.Strict,
                EnableUnsecuredResponse = true,
                IncludeTimestamp = true,
                DefaultAlgorithmSuite = SecurityAlgorithmSuite.Basic128Rsa15
            };
            ssbe.LocalClientSettings.TimestampValidityDuration = new TimeSpan(1, 0, 0);
            ssbe.SetKeyDerivation(true);

            binding.Elements.Clear();
            binding.Elements.Add(ssbe);
            binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8) { ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas() { MaxDepth = 65536, MaxArrayLength = 65536, MaxBytesPerRead = 65536, MaxStringContentLength = 65536, MaxNameTableCharCount = 65536 } });
            binding.Elements.Add(new HttpTransportBindingElement());

            var serviceCertificate = new X509Certificate2(settings.ServiceCertificate, settings.ServicePasswordCertificate);

            var uri = new Uri(settings.Address);
            EndpointAddress endPoint = GetEndpointAddress(settings.DnsServerIdentity, uri);

            //var debuggingData = endPoint.EndpointBehaviors.FirstOrDefault((i) => i.GetType().Namespace == "Microsoft.VisualStudio.Diagnostics.ServiceModelSink");
            //if (debuggingData != null)
            //{
            //    endPoint.Behaviors.Remove(debuggingData);
            //};

            QueryMeterKeyPortTypeClient client = new QueryMeterKeyPortTypeClient(binding, endPoint);

            client.ClientCredentials.ServiceCertificate.DefaultCertificate = serviceCertificate;

            client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(settings.ClientCertificate, settings.ClientPasswordCertificate);

            return client;
        }
    }
}