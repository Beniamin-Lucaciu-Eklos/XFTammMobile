using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public class DeviceSecurityTokenRepositoryFactory : IDeviceSecurityTokenRepositoryFactory
    {
        public IDeviceSecurityTokenV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            MdmWCFHesMeterKeyClientSettings settings = null;
            if (plugin == null)
                throw new TrnCriticalException($"{nameof(DeviceSecurityTokenRepositoryFactory)}: No plugin provided!");

            if (plugin.Kind != Abstractions.V1.HesPlugins.MdmHesPluginKind.EnelTwoBeat)
                throw new TrnNotSupportedException($"{nameof(DeviceSecurityTokenRepositoryFactory)}: Security token for {plugin.Kind} is not supported");

            settings = new MdmWCFHesMeterKeyClientSettings()
            {
                // NOTE: USE THE CLIENT CERTIFICATE FOR BOTH CLIENT AND SERVICE FIELDS OF SETTINGS
                //       THE SERVICE CERTIFICATE IS USED TO REQUEST THE SECURITY KEYS
                Address = plugin.AccessTokenUrl,
                ClientCertificate = plugin.ClientCertificateRawContent,
                ClientPasswordCertificate = uow.Encryptor.Decrypt(plugin.ClientCertificatePassword),
                ServiceCertificate = plugin.ClientCertificateRawContent,
                ServicePasswordCertificate = uow.Encryptor.Decrypt(plugin.ClientCertificatePassword),
                SecurityImplementationKind = plugin.SecurityImplementationKind,
                DnsServerIdentity = plugin.ClientCertificateDnsIdentity
            };

            var result = new DeviceSecurityTokenV1EnelTwoBeatHesRepository(settings, uow);

            return result;
        }
    }
}
