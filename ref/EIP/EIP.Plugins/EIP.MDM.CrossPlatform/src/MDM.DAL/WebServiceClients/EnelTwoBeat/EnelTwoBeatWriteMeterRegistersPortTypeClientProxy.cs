using System;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients.EnelTwoBeat;
using WriteMeterRegistersService1_0;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat
{
    public class EnelTwoBeatWriteMeterRegistersPortTypeClientProxy : EnelTwoBeatWCFHesClientProxy<WriteMeterRegistersPortTypeClient, WriteMeterRegistersPortType, EnelTwoBeatWCFWriteMeterRegistersSettings>
    {
        public EnelTwoBeatWriteMeterRegistersPortTypeClientProxy(EnelTwoBeatWCFWriteMeterRegistersSettings settings)
            : base(settings)
        {
        }

        protected override WriteMeterRegistersPortTypeClient OnCreateClient(EnelTwoBeatWCFWriteMeterRegistersSettings baseSettings)
        {
            WriteMeterRegistersPortTypeClient client;

            switch (baseSettings.SecurityImplementationKind.GetValueOrDefault(MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken))
            {
                case MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken:
                    {
                        var completeSettings = baseSettings.Acquire();
                        if (completeSettings.Address.IsNullOrEmpty())
                            throw new Exception("Base WS Url not configured for WriteMeterRegisters");

                        if (!completeSettings.Address.EndsWith("/"))
                            completeSettings.Address += "/";

                        completeSettings.Address += "AMMServicesWeb/services/WriteMeterRegistersService1.0";

                        client = CreateEnelTwoBeatSecureWithTokenClient(completeSettings);
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"Secure Web Service for write meter registers of kind {baseSettings.SecurityImplementationKind} not implemented yet");
            }

            return client;
        }

        private WriteMeterRegistersPortTypeClient CreateEnelTwoBeatSecureWithTokenClient(EnelTwoBeatWCFWriteMeterRegistersSettings settings)
        {
            Binding binding = GetSymmetricBinding(IsHttps(settings.Address));

            var serviceCertificate = new X509Certificate2(settings.ServiceCertificate, settings.ServicePasswordCertificate);

            var uri = new Uri(settings.Address);
            EndpointAddress baseAddress = GetEndpointAddress(settings.DnsServerIdentity, uri);

            EndpointAddressBuilder builder = new EndpointAddressBuilder(baseAddress);
            var endPoint = builder.ToEndpointAddress();

            WriteMeterRegistersPortTypeClient client = new WriteMeterRegistersPortTypeClient(binding, endPoint);

            client.ClientCredentials.ServiceCertificate.DefaultCertificate = serviceCertificate;

            client.ClientCredentials.ClientCertificate.Certificate = new X509Certificate2(settings.ClientCertificate, settings.ClientPasswordCertificate);

            return client;
        }
    }
}