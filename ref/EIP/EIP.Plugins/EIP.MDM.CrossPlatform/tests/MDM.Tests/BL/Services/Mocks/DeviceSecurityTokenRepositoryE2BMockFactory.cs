using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public abstract class DeviceSecurityTokenRepositoryE2BMockFactory : IDeviceSecurityTokenRepositoryFactory
    {
        public abstract IDeviceSecurityTokenV1Repository BuildRepository(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow);

        public IDeviceSecurityTokenV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            MdmWCFHesMeterKeyClientSettings settings = null;
            if (plugin == null)
                throw new TrnCriticalException($"{nameof(DeviceSecurityTokenRepositoryE2BMockFactory)}: No plugin provided!");

            if (plugin.Kind != Abstractions.V1.HesPlugins.MdmHesPluginKind.EnelTwoBeat)
                throw new TrnNotSupportedException($"{nameof(DeviceSecurityTokenRepositoryE2BMockFactory)}: Security token for {plugin.Kind} is not supported");

            settings = new MdmWCFHesMeterKeyClientSettings()
            {
                Address = plugin.AccessTokenUrl,
                ClientCertificate = plugin.ClientCertificateRawContent,
                ClientPasswordCertificate = uow.Encryptor.Decrypt(plugin.ClientCertificatePassword),
                ServiceCertificate = plugin.ClientCertificateRawContent,
                ServicePasswordCertificate = uow.Encryptor.Decrypt(plugin.ClientCertificatePassword),
                SecurityImplementationKind = plugin.SecurityImplementationKind
            };

            var result = BuildRepository(settings, uow);

            return result;
        }
    }

    public class DeviceSecurityTokenRepositoryE2BSuccessMockFactory : DeviceSecurityTokenRepositoryE2BMockFactory
    {
        public override IDeviceSecurityTokenV1Repository BuildRepository(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
        {
            return new DeviceSecurityTokenE2BRepositorySuccessMock(settings, uow);
        }
    }

    public class DeviceSecurityTokenRepositoryE2BFailureMockFactory : DeviceSecurityTokenRepositoryE2BMockFactory
    {
        public override IDeviceSecurityTokenV1Repository BuildRepository(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
        {
            return new DeviceSecurityTokenE2BRepositoryFailureMock(settings, uow);
        }
    }
}
