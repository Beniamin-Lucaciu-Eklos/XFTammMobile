using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public class DeviceSecurityKeysRepositoryFactory : IDeviceSecurityKeysRepositoryFactory
    {
        public IDeviceSecurityKeysV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            IDeviceSecurityKeysV1Repository result;

            if (plugin == null)
                throw new TrnCriticalException($"{nameof(DeviceSecurityKeysRepositoryFactory)}: No plugin provided!");

            var primaryAddress = plugin.DeviceSecurityKeysAddress.IfNullOrWhiteSpace(() => plugin.PrimaryAddress);

            switch (plugin.Kind)
            {
                case MdmHesPluginKind.Terranova:

                    result = new DeviceSecurityKeysV1TerranovaHesRepository(primaryAddress, uow);
                    break;

                case MdmHesPluginKind.EnelTwoBeat:

                    var settings = new MdmWCFHesMeterKeyClientSettings()
                    {
                        // NOTE: USE THE SERVICE CERTIFICATE FOR BOTH CLIENT AND SERVICE FIELDS OF SETTINGS
                        //       THE CLIENT CERTIFICATE IS USED TO REQUEST THE SECURITY TOKEN
                        Address = primaryAddress,
                        ClientCertificate = plugin.ServiceCertificateRawContent,
                        ClientPasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                        ServiceCertificate = plugin.ServiceCertificateRawContent,
                        ServicePasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                        SecurityImplementationKind = plugin.SecurityImplementationKind,
                        DnsServerIdentity = plugin.ServiceCertificateDnsIdentity
                    };

                    if (plugin.SecurityImplementationKind == MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken)
                    {
                        result = new DeviceSecurityKeysV1EnelTwoBeatHesSecureRepository(settings, uow);
                    }
                    else
                    {
                        result = new DeviceSecurityKeysV1EnelTwoBeatHesRepository(settings, uow);
                    }
                    break;

                default:
                    result = new DeviceSecurityKeysV1TerranovaHesRepository(primaryAddress, uow);
                    break;
            }

            return result;
        }
    }
}
