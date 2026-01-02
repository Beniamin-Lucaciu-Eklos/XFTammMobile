using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.ServiceModel.Security.Tokens;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.Common;

namespace BEATWSSecure
{

    class Program
    {
        private readonly static string HTTP_HEADER_TOKEN = "tk";

        public static void Main(string[] args)
        {
            try
            {
                ISecuritySettings settings = new DevalSettingsTest();
                //ISecuritySettings settings = new VRetiSettings();
                //ISecuritySettings settings = new EdynaSettings();

                //Console.WriteLine("".Encrypt());

                PrintDecryptedSettings(settings);

                string token = "none";
                Console.WriteLine(">>>>>> Getting the token");
                token = GetToken(settings);
                Console.WriteLine($"Token: {token}");
                Console.WriteLine("################################################################");

                Console.WriteLine(">>>>>> Getting the meter keys");
                var keyResponse = QueryMeterKey(settings, token);
                Console.WriteLine($"Key1: {keyResponse?.encryptedMeterSecurityKey1}");
                Console.WriteLine($"Key2: {keyResponse?.encryptedMeterSecurityKey2}");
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

        private static string GetToken(ISecuritySettings settings)
        {
            var requestData = new GetSecurityTokenService.getSecurityTokenRequestData();
            requestData.user = settings.AccessTokenUserId;
            requestData.requestId = Guid.NewGuid().ToString(); //.Substring(0, 32);

            try
            {
                var client = new GetSecurityTokenService.GetSecurityTokenPortTypeClient();

                client.ClientCredentials.ServiceCertificate.DefaultCertificate = new X509Certificate2(Path.Combine(settings.CertificatePath, settings.TokenRequestServiceCertificateFileName), settings.TokenRequestServiceCertificatePasswordEncrypted.Decrypt());

                client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(Path.Combine(settings.CertificatePath, settings.TokenRequestClientCertificateFileName), settings.TokenRequestClientCertificatePasswordEncrypted.Decrypt());

                //client.Endpoint.Contract.ProtectionLevel = System.Net.Security.ProtectionLevel.None;

                client.Endpoint.Binding = GetAsymmetricBinding4(settings.AccessTokenUrlEncrypted.Decrypt().IsHttps());
                //client.Endpoint.Binding = GetAsymmetricBinding_MancaTimestampInResponse(IsHttps(settings.TokenServiceUrl));
                //GetAsymmetricBinding(IsHttps(settings.TokenServiceUrl));

                PrintCertInfo("Token certificate info:", client.ClientCredentials.ServiceCertificate.DefaultCertificate);

                //var cn = client.ClientCredentials.ServiceCertificate.DefaultCertificate.GetNameInfo(X509NameType.SimpleName, false);

                ////add DNS identity for certificate
                //EndpointIdentity identity = EndpointIdentity.CreateDnsIdentity(cn);
                ////Console.WriteLine($"From: {settings.AccessTokenUrlEncrypted}");
                //client.Endpoint.Address = new EndpointAddress(new Uri(settings.AccessTokenUrlEncrypted.Decrypt()), identity);

                var uri = new Uri(settings.AccessTokenUrlEncrypted.Decrypt());
                client.Endpoint.Address = GetEndpointAddress(settings.ClientCertificateDnsIdentity, uri);

                // remove debug
                var debuggingData = client.Endpoint.EndpointBehaviors.FirstOrDefault((i) => i.GetType().Namespace == "Microsoft.VisualStudio.Diagnostics.ServiceModelSink");
                if (debuggingData != null)
                {
                    client.Endpoint.Behaviors.Remove(debuggingData);
                }

                Console.WriteLine("Sending request");
                var response = client.getSecurityToken(requestData);

                Console.WriteLine($"Response status: {response.responseStatus}");
                Console.WriteLine($"Response error code: {response.errorCode}");
                Console.WriteLine($"Response error msg: {response.errorMessage}");
                Console.WriteLine($"Token length: {response.securityToken?.Length}");

                if (GetSecurityTokenService.getSecurityTokenResponseDataResponseStatus.OK != response.responseStatus)
                {
                    throw new Exception($"Cannot get security token (error code: {response.errorCode}): {response.errorMessage}");
                }

                return response.securityToken;
            }
            catch (Exception ex)
            {
                BEATWSSecureApplication.Current.Logger.WriteError(ex);
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw;
            }
        }

        private static QueryMeterKeyService1_1.queryMeterKeyResponse QueryMeterKey(ISecuritySettings settings, string token)
        {
            var requestData = new QueryMeterKeyService1_1.queryMeterKeyRequest();
            requestData.company = settings.QueryMeterKeyCompany;
            requestData.meterSerialNumber = settings.QueryMeterSerialNumber;
            requestData.requestId = Guid.NewGuid().ToString(); //.Substring(0, 32);

            //Console.WriteLine($"URL: {settings.QueryMeterServiceUrlEncrypted}");

            try
            {
                var client = new QueryMeterKeyService1_1.QueryMeterKeyPortTypeClient();

                var certificate = File.ReadAllBytes(Path.Combine(settings.CertificatePath, settings.QueryMeterServiceCertificateFileName));
                client.ClientCredentials.ServiceCertificate.DefaultCertificate = new X509Certificate2(certificate, settings.QueryMeterServiceCertificatePasswordEncrypted.Decrypt());

                client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(Path.Combine(settings.CertificatePath, settings.QueryMeterClientCertificateFileName), settings.QueryMeterClientCertificatePasswordEncrypted.Decrypt());

                client.Endpoint.Binding = GetSymmetricBinding(settings.QueryMeterServiceUrlEncrypted.Decrypt().IsHttps());

                PrintCertInfo("MeterKey certificate info:", client.ClientCredentials.ServiceCertificate.DefaultCertificate);

                var uri = new Uri(settings.QueryMeterServiceUrlEncrypted.Decrypt());
                EndpointAddress baseAddress = GetEndpointAddress(settings.ServiceCertificateDnsIdentity, uri);

                //var cn = client.ClientCredentials.ServiceCertificate.DefaultCertificate.GetNameInfo(X509NameType.SimpleName, false);

                ////add DNS identity for certificate
                ////EndpointIdentity identity = EndpointIdentity.CreateDnsIdentity(cn);
                //DnsEndpointIdentity identity = new DnsEndpointIdentity(cn);

                //var baseAddress = new EndpointAddress(new Uri(settings.QueryMeterServiceUrlEncrypted.Decrypt()), identity);

                // add the TOKEN header
                EndpointAddressBuilder builder = new EndpointAddressBuilder(baseAddress);
                client.Endpoint.Address = builder.ToEndpointAddress();

                using (new OperationContextScope(client.InnerChannel))
                {
                    // Add a HTTP Header to an outgoing request
                    HttpRequestMessageProperty requestMessage = new HttpRequestMessageProperty();
                    requestMessage.Headers[HTTP_HEADER_TOKEN] = token;
                    OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name]
                       = requestMessage;

                    // remove debug info
                    var debuggingData = client.Endpoint.EndpointBehaviors.FirstOrDefault((i) => i.GetType().Namespace == "Microsoft.VisualStudio.Diagnostics.ServiceModelSink");
                    if (debuggingData != null)
                    {
                        client.Endpoint.Behaviors.Remove(debuggingData);
                    }

                    Console.WriteLine("Sending request");
                    var response = client.queryMeterKey(requestData);

                    Console.WriteLine($"Response error code: {response.errorCode}");
                    Console.WriteLine($"Response error reason: {response.errorReason}");

                    return response;
                }
            }
            catch (Exception ex)
            {
                BEATWSSecureApplication.Current.Logger.WriteError(ex);
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw;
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

        private static Binding GetAsymmetricBinding4(bool useHttps)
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
            //asbe.EndpointSupportingTokenParameters.Signed.Add(new UserNameSecurityTokenParameters());
            asbe.EndpointSupportingTokenParameters.Signed.Add(new X509SecurityTokenParameters());

            asbe.LocalClientSettings.DetectReplays = false;
            //asbe.LocalServiceSettings.DetectReplays = false;

            CustomBinding myBinding = new CustomBinding();
            myBinding.Elements.Add(asbe);
            myBinding.Elements.Add(new TextMessageEncodingBindingElement(MessageVersion.Soap11, Encoding.UTF8));


            if (useHttps)
            {
                HttpsTransportBindingElement httpsBindingElement = new HttpsTransportBindingElement();
                httpsBindingElement.RequireClientCertificate = true;
                myBinding.Elements.Add(httpsBindingElement);
            }
            else
            {
                HttpTransportBindingElement httpBindingElement = new HttpTransportBindingElement();
                myBinding.Elements.Add(httpBindingElement);
            }


            return myBinding;
        }


        private static Binding GetSymmetricBinding(bool useHttps)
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

            return binding;
        }

        private static void PrintDecryptedSettings(ISecuritySettings settings)
        {
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine($"Token WS URL: {settings.AccessTokenUrlEncrypted.Decrypt()}");
            Console.WriteLine($"Service Certificate pwd: {settings.TokenRequestServiceCertificatePasswordEncrypted.Decrypt()}");
            Console.WriteLine($"Client Certificate pwd: {settings.TokenRequestClientCertificatePasswordEncrypted.Decrypt()}");
            Console.WriteLine();
            Console.WriteLine($"Keys WS URL: {settings.QueryMeterServiceUrlEncrypted.Decrypt()}");
            Console.WriteLine($"Service Certificate pwd: {settings.QueryMeterServiceCertificatePasswordEncrypted.Decrypt()}");
            Console.WriteLine($"Service Certificate pwd: {settings.QueryMeterClientCertificatePasswordEncrypted.Decrypt()}");
            Console.WriteLine("------------------------------------------------------------");
        }

        private static void PrintCertInfo(string title, X509Certificate2 certificate)
        {
            Console.WriteLine($"**************** Certificate: {title} ****************");
            var simpleName = certificate.GetNameInfo(X509NameType.SimpleName, false);
            var dnsName = certificate.GetNameInfo(X509NameType.DnsName, false);
            var dnsNameFromAlt = certificate.GetNameInfo(X509NameType.DnsFromAlternativeName, false);
            var urlName = certificate.GetNameInfo(X509NameType.UrlName, false);
            var upnName = certificate.GetNameInfo(X509NameType.UpnName, false);
            var emailName = certificate.GetNameInfo(X509NameType.EmailName, false);
            var subject = certificate.Subject;
            Console.WriteLine($"simpleName: {simpleName}\ndnsName: {dnsName}\ndnsNameFromAlt: {dnsNameFromAlt}\nurlName: {urlName}\nupnName: {upnName}\nemailName: {emailName}\nsubject: {subject}");
            Console.WriteLine("\n");
            foreach (X509Extension extension in certificate.Extensions)
            {
                // Create an AsnEncodedData object using the extensions information.
                AsnEncodedData asndata = new AsnEncodedData(extension.Oid, extension.RawData);
                Console.WriteLine("Extension type: {0}", extension.Oid.FriendlyName);
                Console.WriteLine("Oid value: {0}", asndata.Oid.Value);
                Console.WriteLine("Raw data length: {0} {1}", asndata.RawData.Length, Environment.NewLine);
                Console.WriteLine(asndata.Format(true));
                var altDnsNames = GetAlternativeDnsNames(certificate);
                foreach (var altDnsName in altDnsNames)
                {
                    Console.WriteLine($"Alternative DNS Names: {altDnsName}");
                }
                Console.WriteLine($"******************************************************");
            }
        }

        public static List<string> GetAlternativeDnsNames(X509Certificate2 cert)
        {
            const string SAN_OID = "2.5.29.17";

            var extension = cert.Extensions[SAN_OID];
            if (extension is null)
            {
                return new List<string>();
            }

            // Tag value "2" is defined by:
            //
            //    dNSName                         [2]     IA5String,
            //
            // in: https://datatracker.ietf.org/doc/html/rfc5280#section-4.2.1.6
            var dnsNameTag = new Asn1Tag(TagClass.ContextSpecific, tagValue: 2, isConstructed: false);

            var asnReader = new AsnReader(extension.RawData, AsnEncodingRules.BER);
            var sequenceReader = asnReader.ReadSequence(Asn1Tag.Sequence);

            var resultList = new List<string>();

            while (sequenceReader.HasData)
            {
                var tag = sequenceReader.PeekTag();
                if (tag != dnsNameTag)
                {
                    sequenceReader.ReadEncodedValue();
                    continue;
                }

                var dnsName = sequenceReader.ReadCharacterString(UniversalTagNumber.IA5String, dnsNameTag);
                resultList.Add(dnsName);
            }

            return resultList;
        }
    }

}
