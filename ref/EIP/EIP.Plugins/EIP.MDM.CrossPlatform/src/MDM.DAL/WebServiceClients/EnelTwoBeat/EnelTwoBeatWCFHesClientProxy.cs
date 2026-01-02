using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security.Tokens;
using System.ServiceModel.Security;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using Terranova.CrossPlatform.Core.Web;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public abstract class EnelTwoBeatWCFHesClientProxy<TClient, TChannel, TSettings> : MdmWCFHesClientProxy<TClient, TChannel, TSettings>
        where TClient : ClientBase<TChannel>, TChannel, new()
        where TChannel : class
        where TSettings : TrnWCFClientSettings
    {
        protected EnelTwoBeatWCFHesClientProxy(TSettings settings)
            : base(settings)
        {
        }

        protected static CustomBinding GetCustomBindingDefault(int iSendTimeout = 3600, int iReceiveTimeout = 3600)
        {
            TimeSpan sendTimeout = new TimeSpan(0, 0, iSendTimeout);
            TimeSpan receiveTimeout = new TimeSpan(0, 0, iReceiveTimeout);

            CustomBinding binding = new CustomBinding();
            binding.ReceiveTimeout = receiveTimeout;
            binding.OpenTimeout = receiveTimeout;
            binding.SendTimeout = sendTimeout;
            binding.CloseTimeout = sendTimeout;
            return binding;
        }

        protected static TextMessageEncodingBindingElement GetTextMessageEncodingBindingElement(bool addReaderQuotas)
        {
            TextMessageEncodingBindingElement tmebe = new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8);

            if (addReaderQuotas)
            {
                tmebe.ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas()
                {
                    MaxDepth = 65536,
                    MaxArrayLength = 65536,
                    MaxBytesPerRead = 65536,
                    MaxStringContentLength = 65536,
                    MaxNameTableCharCount = 65536
                };
            }

            return tmebe;
        }

        protected static HttpTransportBindingElement GetHttpTransportBindingElementDefault()
        {
            HttpTransportBindingElement httptbe = new HttpTransportBindingElement();
            return httptbe;
        }

        protected static HttpTransportBindingElement GetHttpTransportBindingElementCustom()
        {
            HttpTransportBindingElement httptbe = new HttpTransportBindingElement();

            httptbe.ManualAddressing = false;
            httptbe.MaxBufferPoolSize = 524288;
            httptbe.MaxReceivedMessageSize = 65536;
            httptbe.AllowCookies = false;
            httptbe.AuthenticationScheme = System.Net.AuthenticationSchemes.Anonymous;
            httptbe.BypassProxyOnLocal = false;
            httptbe.DecompressionEnabled = true;
            httptbe.HostNameComparisonMode = HostNameComparisonMode.StrongWildcard;
            httptbe.KeepAliveEnabled = true;
            httptbe.MaxBufferSize = 65536;
            httptbe.MaxPendingAccepts = 0;
            //htbe.MessageHandlerFactory = new HttpMessageHandlerFactory();
            httptbe.ProxyAuthenticationScheme = System.Net.AuthenticationSchemes.Anonymous;
            httptbe.TransferMode = TransferMode.Buffered;
            httptbe.UnsafeConnectionNtlmAuthentication = false;
            httptbe.UseDefaultWebProxy = true;
            httptbe.ExtendedProtectionPolicy = new ExtendedProtectionPolicy(PolicyEnforcement.Never);

            httptbe.WebSocketSettings = new WebSocketTransportSettings()
            {
                TransportUsage = WebSocketTransportUsage.Never,
                CreateNotificationOnConnection = false,
                DisablePayloadMasking = false,
                MaxPendingConnections = 0,
            };

            return httptbe;
        }

        protected static HttpsTransportBindingElement GetHttpsTransportBindingElementDefault(bool requireClientCertificate)
        {
            HttpsTransportBindingElement httpstbe = new HttpsTransportBindingElement();

            if (requireClientCertificate)
            {
                httpstbe.RequireClientCertificate = true;
            }

            return httpstbe;
        }

        protected static SymmetricSecurityBindingElement GetSymmetricSecurityBindingElement()
        {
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
            ssbe.SetKeyDerivation(true);
            ssbe.LocalClientSettings.TimestampValidityDuration = new TimeSpan(1, 0, 0);
            ssbe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.Basic128Rsa15;
            return ssbe;
        }

        public static AsymmetricSecurityBindingElement GetAsymmetricSecurityBindingElement()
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
            return asbe;
        }
    }
}