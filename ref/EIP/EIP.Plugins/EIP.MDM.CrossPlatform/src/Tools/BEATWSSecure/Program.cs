using BEATWSSecure.WSSecurity.Token;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.ServiceModel.Security.Tokens;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Model.Common;

namespace BEATWSSecure
{

    class Program
    {
        public static void Main(string[] args)
        {
            //ICertificateSettings settings = new DevalSettings();
            ICertificateSettings settings = new EdynaSettings();

            try
            {
                var request = new SecureQueryMeterKeyService.queryMeterKeyRequest();
                request.company = settings.CompanyName; // "EDYNA";
                request.meterSerialNumber = settings.SerialNumber; //"19B4E5LA800001973";
                request.requestId = Guid.NewGuid().ToString().Substring(0, 32);

                var client = new SecureQueryMeterKeyService.QueryMeterKeyPortTypeClient();

                //implement security
                client.ClientCredentials.ServiceCertificate.DefaultCertificate = new X509Certificate2(Path.Combine(settings.CERT_PATH, settings.SERVER_CERT), settings.SERVER_CERT_PASSWORD_ENCRYPTED.Decrypt());

                client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(Path.Combine(settings.CERT_PATH, settings.CLI_CERT), settings.TOKEN_CERT_PASSWORD_ENCRYPTED.Decrypt());

                client.Endpoint.Binding = GetCustomBindingOrig();

                var cn = client.ClientCredentials.ServiceCertificate.DefaultCertificate.GetNameInfo(X509NameType.SimpleName, false);
                /*
                //add DNS identity for certificate
                EndpointIdentity identity = EndpointIdentity.CreateDnsIdentity(cn);
                client.Endpoint.Address = new EndpointAddress(new Uri(settings.URL_QUERY_METER_KEY_ENCRYPTED.Decrypt()), identity);
                */

                var uri = new Uri(settings.URL_QUERY_METER_KEY_ENCRYPTED.Decrypt());
                client.Endpoint.Address = GetEndpointAddress(settings.CertificateDnsIdentity, uri);

                // remove debug
                var debuggingData = client.Endpoint.EndpointBehaviors.FirstOrDefault((i) => i.GetType().Namespace == "Microsoft.VisualStudio.Diagnostics.ServiceModelSink");
                if (debuggingData != null)
                {
                    client.Endpoint.Behaviors.Remove(debuggingData);
                }

                var response = client.queryMeterKey(request);
            }
            catch (Exception ex)
            {
                BEATWSSecureApplication.Current.Logger.WriteError(ex);
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"InnerException: {ex.InnerException?.Message}");
            
            }
        }

        private static EndpointAddress GetEndpointAddress(string dnsIdentity, Uri uri)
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

        //VERSIONE CON CREDIT CARD TOKEN
        //public static void Main(string[] args)
        //{
        //    var CERT_PATH = "C:\\temp\\MDM\\Persistent\\WSSecurity";
        //    var SERVER_CERT_PASSWORD = "r0b3rT0m1ch3L5";
        //    var TOKEN_CERT_PASSWORD = "Qu!551tati3s";

        //    try
        //    {
        //        var request = new SecureQueryMeterKeyService.queryMeterKeyRequest();
        //        request.company = "EDYNA";
        //        request.meterSerialNumber = "19B4E5LA800001973";
        //        request.requestId = Guid.NewGuid().ToString();

        //        var client = new SecureQueryMeterKeyService.QueryMeterKeyPortTypeClient();

        //        //implement security
        //        client.ClientCredentials.ServiceCertificate.DefaultCertificate = new X509Certificate2(Path.Combine(CERT_PATH, "TwoBeatWScert.p12"), SERVER_CERT_PASSWORD);

        //        client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(Path.Combine(CERT_PATH, "aaa.p12"), TOKEN_CERT_PASSWORD);

        //        client.Endpoint.Binding = GetCustomBinding1();

        //        CreditCardClientCredentials credentials = new CreditCardClientCredentials(new CreditCardInfo("MDM", "MDM", DateTime.Now.AddDays(30)));

        //        // configure the service certificate on the credentials
        //        credentials.ServiceCertificate.DefaultCertificate = new X509Certificate2(Path.Combine(CERT_PATH, "TwoBeatWScert.p12"), SERVER_CERT_PASSWORD);

        //        // replace ClientCredentials with CreditCardClientCredentials
        //        client.Endpoint.Behaviors.Remove(typeof(ClientCredentials));
        //        client.Endpoint.Behaviors.Add(credentials);

        //        //add DNS identity for certificate
        //        EndpointIdentity identity = EndpointIdentity.CreateDnsIdentity(".");
        //        client.Endpoint.Address = new EndpointAddress(new Uri("http://10.200.8.80:4201/AMMServicesWeb/services/SecureQueryMeterKeyService/"), identity);

        //        var debuggingData = client.Endpoint.EndpointBehaviors.FirstOrDefault((i) => i.GetType().Namespace == "Microsoft.VisualStudio.Diagnostics.ServiceModelSink");
        //        if (debuggingData != null)
        //        {
        //            client.Endpoint.Behaviors.Remove(debuggingData);
        //        }

        //        var response = client.queryMeterKey(request);
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error(ex);
        //    }
        //}

        private static Binding GetCustomBinding1()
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

            ssbe.EndpointSupportingTokenParameters.SignedEncrypted.Add(new CreditCardTokenParameters());

            ssbe.MessageProtectionOrder = MessageProtectionOrder.SignBeforeEncryptAndEncryptSignature;

            ssbe.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
            ssbe.EnableUnsecuredResponse = true;
            ssbe.IncludeTimestamp = true;
            ssbe.LocalClientSettings.TimestampValidityDuration = new TimeSpan(1, 0, 0);
            ssbe.SetKeyDerivation(true);
            ssbe.DefaultAlgorithmSuite = SecurityAlgorithmSuite.Basic128Rsa15;

            binding.Elements.Clear();
            binding.Elements.Add(ssbe);
            binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));
            binding.Elements.Add(new HttpTransportBindingElement());

            return binding;
        }

        private static Binding GetCustomBindingOrig()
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
            binding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));
            binding.Elements.Add(new HttpTransportBindingElement());

            return binding;
        }
    }
}
