using System.Security.Cryptography;
using System;
using System.Security.Cryptography.X509Certificates;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Tests.UnitsOfWork.Mocks;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration
{
    public class EndDeviceConfigurationRepositoryFactoryMock : IEndDeviceConfigurationRepositoryFactory
    {
        private bool _failWS;
        private bool _failWriteRegister;

        public EndDeviceConfigurationRepositoryFactoryMock(bool failWS, bool failWriteRegister)
        {
            _failWS = failWS;
            _failWriteRegister = failWriteRegister;
        }

        public IEndDeviceConfigurationV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            IEndDeviceConfigurationV1Repository result;

            if (plugin == null)
                throw new TrnCriticalException($"{nameof(EndDeviceConfigurationRepositoryFactoryMock)}: No plugin provided to Create");

            var wsAddress = plugin?.WSUrl;
            if (wsAddress.IsNullOrEmpty())
                throw new TrnCriticalException($"{nameof(EndDeviceConfigurationRepositoryFactoryMock)}: end user device configuration URL not configured");

            switch (plugin.Kind)
            {
                case MdmHesPluginKind.EnelTwoBeat:

                    var fakeCertificate = CreateCertificate();
                    var settings = new EnelTwoBeatWCFWriteMeterRegistersSettings()
                    {
                        // NOTE: USE THE SERVICE CERTIFICATE FOR BOTH CLIENT AND SERVICE FIELDS OF SETTINGS
                        //       THE CLIENT CERTIFICATE IS USED TO REQUEST THE SECURITY TOKEN
                        Address = wsAddress,
                        ClientCertificate = fakeCertificate,
                        ClientPasswordCertificate = "fakepwd",
                        ServiceCertificate = fakeCertificate,
                        ServicePasswordCertificate = "fakepwd",
                        DnsServerIdentity = plugin.ServiceCertificateDnsIdentity,

                        SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken,
                    };

                    result = new EndDeviceConfigurationV1EnelTwoBeatRepositoryMock(settings, uow, failWS: _failWS, failWriteRegister: _failWriteRegister);
                    break;

                default:
                    throw new TrnCriticalException($"{nameof(EndDeviceConfigurationRepositoryFactory)}: End Device Configuration not available for plugin kind {plugin.Kind}");
            }

            return result;
        }

        private byte[] CreateCertificate()
        {
            var ecdsa = ECDsa.Create(); // generate asymmetric key pair
            var req = new CertificateRequest("cn=foobar", ecdsa, HashAlgorithmName.SHA256);
            var cert = req.CreateSelfSigned(DateTimeOffset.Now, DateTimeOffset.Now.AddYears(5));

            return cert.RawData;

        }
    }
}
