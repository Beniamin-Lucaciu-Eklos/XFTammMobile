using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration
{
    public class EndDeviceConfigurationRepositoryFactory : IEndDeviceConfigurationRepositoryFactory
    {
        public IEndDeviceConfigurationV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            IEndDeviceConfigurationV1Repository result;

            if (plugin == null)
                throw new TrnCriticalException($"{nameof(EndDeviceConfigurationRepositoryFactory)}: No plugin provided to Create");

            var wsAddress = plugin?.WSUrl;
            if (wsAddress.IsNullOrEmpty())
                throw new TrnCriticalException($"{nameof(EndDeviceConfigurationRepositoryFactory)}: end user device configuration URL not configured");

            switch (plugin.Kind)
            {
                case MdmHesPluginKind.EnelTwoBeat:

                    var settings = new EnelTwoBeatWCFWriteMeterRegistersSettings()
                    {
                        // NOTE: USE THE SERVICE CERTIFICATE FOR BOTH CLIENT AND SERVICE FIELDS OF SETTINGS
                        //       THE CLIENT CERTIFICATE IS USED TO REQUEST THE SECURITY TOKEN
                        Address = wsAddress,
                        ClientCertificate = plugin.ServiceCertificateRawContent,
                        ClientPasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                        ServiceCertificate = plugin.ServiceCertificateRawContent,
                        ServicePasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                        DnsServerIdentity = plugin.ServiceCertificateDnsIdentity,

                        SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken,
                    };
                    
                    result = new EndDeviceConfigurationV1EnelTwoBeatRepository(settings, uow);
                    break;

                default:
                    throw new TrnCriticalException($"{nameof(EndDeviceConfigurationRepositoryFactory)}: End Device Configuration not available for plugin kind {plugin.Kind}");
            }

            return result;
        }
    }
}
