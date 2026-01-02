using BEATWSWriteMeterRegisters.messageData;
using BEATWSWriteMeterRegisters.WriteMeterRegisters;
using System;
using System.Net;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.ServiceModel.Security.Tokens;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.Common;

namespace BEATWSWriteMeterRegisters
{
    internal class Program
    {
        private const string HTTP_HEADER_TOKEN = "tk";

        static void Main(string[] args)
        {
            try
            {
                string token = "none";
                var settings = new VRetiSettings();

                SetConfiguration(settings);

                Console.WriteLine("Press Enter to continue");
                Console.ReadLine();

                Console.WriteLine(">>>>>> Getting the token");
                token = GetToken(settings);
                Console.WriteLine($"Token: {token}");
                Console.WriteLine("################################################################");

                Console.WriteLine(">>>>>> Writing the meter regiters");
                var writeResponse = WriteRegisters(settings, token);
                Console.WriteLine($"Result: {writeResponse?.Reply?.Result}");
                Console.WriteLine($"Error: [{writeResponse?.Reply?.Error?.code}] {writeResponse?.Reply?.Error?.reason}");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"InnerException: {ex.InnerException?.Message}");
            }
        }

        private static void SetConfiguration(VRetiSettings settings)
        {
            Console.WriteLine($"Insert the WriteMeterRegistersService URL or Enter for default [{settings.WriteMeterRegistersServiceUrl}]:");
            var serviceUrl = Console.ReadLine();
            if (serviceUrl != null && serviceUrl.Length > 0)
                settings.WriteMeterRegistersServiceUrl = serviceUrl;
            
            Console.WriteLine("Insert the AccessTokenUserId or Enter for default:");
            var userId = Console.ReadLine();
            if (userId != null && userId.Length > 0)
                settings.AccessTokenUserId = userId;

            Console.WriteLine($"Enter the Message Id or Enter for default [{settings.MessageId}]:");
            var messageId = Console.ReadLine();
            if (messageId != null && messageId.Length > 0)
                settings.MessageId = messageId;

            Console.WriteLine($"Enter the Meter Serial or Enter for default [{settings.MeterSerialNumber}]:");
            var serial = Console.ReadLine();
            if (serial != null && serial.Length > 0)
                settings.MeterSerialNumber = serial;

            Console.WriteLine($"Enter the Supply Point Code or Enter for default [{settings.SupplyPointCode}]:");
            var supplyPoint = Console.ReadLine();
            if (supplyPoint != null && supplyPoint.Length > 0)
                settings.SupplyPointCode = supplyPoint;

            Console.WriteLine($"Enter U for Unpair command or Enter for default [{settings.ConfigurationCode}]:");
            var configurationCode = Console.ReadLine();
            if (configurationCode != null && configurationCode == "U")
                settings.ConfigurationCode = MdmEndDeviceConfigurationCode.Unpair;

            Console.WriteLine();
            Console.WriteLine("Configuration:");
            Console.WriteLine($"WriteMeterRegistersService URL: {settings.WriteMeterRegistersServiceUrl}");
            Console.WriteLine($"Message ID: {settings.MessageId}");
            Console.WriteLine($"Serial: {settings.MeterSerialNumber}");
            Console.WriteLine($"Supply Point: {settings.SupplyPointCode}");
            Console.WriteLine($"Configuration code: {settings.ConfigurationCode}");
            Console.WriteLine();
        }

        private static WriteMeterRegistersResponseData WriteRegisters(ISecuritySettings settings, string token)
        {

            if (settings.ConfigurationCode == MdmEndDeviceConfigurationCode.Unpair)
            {

            }

            var endDeviceConfiguration = new WorkOrderEndDeviceConfigurationElectricContentExtendedV1()
            {
                Code = MdmEndDeviceConfigurationCode.Pair,
                ProfileCode = MdmEndDeviceConfigurationProfileCode.ECD_P1,
                Configurations = new List<EndDeviceConfigurationV1> {
                    new EndDeviceConfigurationV1() { 
                        Kind = MdmEndDeviceConfigurationKind.InitializationKey,
                        RawValue = "testInitKey"
                    },
                    new EndDeviceConfigurationV1() {
                        Kind = MdmEndDeviceConfigurationKind.ManagementKey,
                        RawValue = "testMgmtKey"
                    },
                    new EndDeviceConfigurationV1() {
                        Kind = MdmEndDeviceConfigurationKind.SystemTitle,
                        RawValue = "TestTitle"
                    },
                    new EndDeviceConfigurationV1() {
                        Kind = MdmEndDeviceConfigurationKind.MacAddress,
                        RawValue = "10-AE-23-AA-E6-5B"
                    },
                },
                CompanyCode = "testCompany",
                UserId = settings.AccessTokenUserId
            };

            var requestData = BuildWriteMeterRegistersRequestData(settings.MessageId, settings.MeterSerialNumber, settings.SupplyPointCode, endDeviceConfiguration);

            try
            {
                var client = new WriteMeterRegistersPortTypeClient();

                var certificate = File.ReadAllBytes(Path.Combine(settings.CertificatePath, settings.WriteMeterRegistersServiceCertificateFileName));
                client.ClientCredentials.ServiceCertificate.DefaultCertificate = new X509Certificate2(certificate, settings.WriteMeterRegistersServiceCertificatePasswordEncrypted.Decrypt());

                client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(Path.Combine(settings.CertificatePath, settings.WriteMeterRegistersClientCertificateFileName), settings.WriteMeterRegistersClientCertificatePasswordEncrypted.Decrypt());

                client.Endpoint.Binding = GetSymmetricBinding(IsHttps(settings.WriteMeterRegistersServiceUrl));

                PrintCertInfo("MeterKey certificate info:", client.ClientCredentials.ServiceCertificate.DefaultCertificate);

                var uri = new Uri(settings.WriteMeterRegistersServiceUrl);
                EndpointAddress baseAddress = GetEndpointAddress(settings.ServiceCertificateDnsIdentity, uri);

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
                    var response = client.WriteMeterRegisters(requestData);

                    Console.WriteLine($"Response error code: {response?.Reply?.Error?.code}");
                    Console.WriteLine($"Response error reason: {response?.Reply?.Error?.reason}");

                    return response;
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw;
            }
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

        private static WriteMeterRegistersRequestData BuildWriteMeterRegistersRequestData(string messageId, string meterSerialNumber, string supplyPointCode, WorkOrderEndDeviceConfigurationElectricContentExtendedV1 endDeviceConfiguration)
        {
            var source = "@AMM";
            string correlationId = Guid.NewGuid().ToString();
            string requestId = "001";

            EndDeviceControlTypeType[] endDeviceControlTypeTypes = null;
            if (endDeviceConfiguration.Code == MdmEndDeviceConfigurationCode.Unpair)
            {
                // Add a fake parameter because it is mandatory also for the association removal
                endDeviceControlTypeTypes = new EndDeviceControlTypeType[1]
                {
                    new EndDeviceControlTypeType()
                    {
                        mRID = "Fake_Parameter",
                        name = "00"
                    }
                };
            }
            else
            {
                var systemTitle = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.SystemTitle);
                var macAddress = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.MacAddress);
                var managementKey = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.ManagementKey);
                var initializationKey = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.InitializationKey);

                endDeviceControlTypeTypes = new EndDeviceControlTypeType[]
                {
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.SystemTitleRegistryName,
                        name = systemTitle?.RawValue
                    },
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.MacAddressRegistryName,
                        name = macAddress?.RawValue
                    },
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.ManagementKeyRegistryName,
                        name = managementKey?.RawValue
                    },
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.InitializationKeyRegistryName,
                        name = initializationKey?.RawValue
                    }
                };
            }

            var writeMeterRegistersRequest = new WriteMeterRegistersRequestData()
            {
                Header = new HeaderRequestType()
                {
                    Verb = HeaderRequestTypeVerb.get,
                    Noun = HeaderRequestTypeNoun.EndDeviceControl,
                    User = new UserType()
                    {
                        userID = endDeviceConfiguration.UserId,
                        // OPTIONAL:
                        Organisation = new OrganisationType()
                        {
                            mRID = "testOrganisation"
                        }
                    },

                    Source = source,
                    CorrelationID = correlationId,
                    MessageID = messageId,

                },
                Request = new RequestType()
                {
                    ID = requestId,
                },
                Payload = new PayloadRequestType()
                {
                    EndDeviceControl = new EndDeviceControlType()
                    {
                        mRID = endDeviceConfiguration.ProfileCode,

                        EndDevices = new EndDevicesType()
                        {
                            mRID = meterSerialNumber,
                        },
                        UsagePoint = new UsagePointType()
                        {
                            mRID = supplyPointCode,
                        },
                        EndDeviceControlType1 = endDeviceControlTypeTypes
                    },
                }
            };

            return writeMeterRegistersRequest;
        }

        private static string GetToken(ISecuritySettings settings)
        {
            var requestData = new GetSecurityToken.getSecurityTokenRequestData();
            requestData.user = settings.AccessTokenUserId;
            requestData.requestId = Guid.NewGuid().ToString(); //.Substring(0, 32);

            try
            {
                var client = new GetSecurityToken.GetSecurityTokenPortTypeClient();

                client.ClientCredentials.ServiceCertificate.DefaultCertificate = new X509Certificate2(Path.Combine(settings.CertificatePath, settings.TokenRequestServiceCertificateFileName), settings.TokenRequestServiceCertificatePasswordEncrypted.Decrypt());

                client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(Path.Combine(settings.CertificatePath, settings.TokenRequestClientCertificateFileName), settings.TokenRequestClientCertificatePasswordEncrypted.Decrypt());

                client.Endpoint.Binding = GetAsymmetricBinding4(IsHttps(settings.AccessTokenUrl));

                PrintCertInfo("Token certificate info:", client.ClientCredentials.ServiceCertificate.DefaultCertificate);

                var uri = new Uri(settings.AccessTokenUrl);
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

                if (GetSecurityToken.getSecurityTokenResponseDataResponseStatus.OK != response.responseStatus)
                {
                    throw new Exception($"Cannot get security token (error code: {response.errorCode}): {response.errorMessage}");
                }

                return response.securityToken;
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw;
            }
        }

        private static bool IsHttps(string url)
        {
            return url?.ToLowerInvariant().StartsWith("https:") ?? false;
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

    }
}
