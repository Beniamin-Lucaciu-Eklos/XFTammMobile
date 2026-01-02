using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security.Tokens;
using System.ServiceModel.Security;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using System.Net;

namespace Terranova.EIP.Plugin.MDM.DAL.WebServiceClients
{
    public abstract class MdmWCFHesClientProxy<TClient, TChannel, TSettings> : TrnWCFClientProxy<TClient, TChannel, TSettings>
        where TClient : ClientBase<TChannel>, TChannel, new()
        where TChannel : class
        where TSettings : TrnWCFClientSettings
    {
        private readonly TrnWCFInspectBehavior _inspectBehavior;

        protected MdmWCFHesClientProxy(TSettings settings)
            : base(settings)
        {
            _inspectBehavior = new TrnWCFInspectBehavior();
            Client.Endpoint.EndpointBehaviors.Add(_inspectBehavior);
        }

        public Action<string> OnBeforeSendRequest
        {
            get { return _inspectBehavior.ClientInspector.OnBeforeSendRequest; }
            set { _inspectBehavior.ClientInspector.OnBeforeSendRequest = value; }
        }

        public Action<string> OnAfterReceiveReply
        {
            get { return _inspectBehavior.ClientInspector.OnAfterReceiveReply; }
            set { _inspectBehavior.ClientInspector.OnAfterReceiveReply = value; }
        }

        protected EndpointAddress GetEndpointAddress(string dnsIdentity, Uri uri)
        {
            EndpointAddress endPoint;

            if (dnsIdentity == null || dnsIdentity == string.Empty)
            {
                endPoint = new EndpointAddress(uri);
            }
            else
            {
                var identity = EndpointIdentity.CreateDnsIdentity(dnsIdentity);
                endPoint = new EndpointAddress(uri, identity);
            }

            return endPoint;
        }

        protected Binding GetSymmetricBinding(bool useHttps)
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

        protected EndpointAddress GetEndpointAddress(string address, string dnsIdentity = null)
        {
            var uri = new Uri(address);

            EndpointAddress endPoint;

            if (dnsIdentity.IsNullOrEmpty())
            {
                endPoint = new EndpointAddress(uri);
            }
            else
            {
                var identity = EndpointIdentity.CreateDnsIdentity(dnsIdentity);
                endPoint = new EndpointAddress(uri, identity);
            }

            return endPoint;
        }

        protected static bool IsHttps(string url)
        {
            return url?.ToLowerInvariant().StartsWith("https:") ?? false;
        }
    }
}