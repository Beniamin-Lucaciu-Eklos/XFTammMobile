using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public abstract class DeviceSecurityKeysRepositoryE2BMockFactory : IDeviceSecurityKeysRepositoryFactory
    {
        public abstract IDeviceSecurityKeysV1Repository BuildRepository(bool isSecure, MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow);

        public IDeviceSecurityKeysV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            IDeviceSecurityKeysV1Repository result;

            if (plugin == null)
                throw new TrnCriticalException($"{nameof(DeviceSecurityKeysRepositoryE2BMockFactory)}: No plugin provided!");

            if (plugin.Kind != Abstractions.V1.HesPlugins.MdmHesPluginKind.EnelTwoBeat)
                throw new TrnCriticalException($"{nameof(DeviceSecurityKeysRepositoryE2BMockFactory)}: This mock currently supports only EnelTwoBeat");

            var primaryAddress = plugin.DeviceSecurityKeysAddress.IfNullOrWhiteSpace(() => plugin.PrimaryAddress);

            var settings = new MdmWCFHesMeterKeyClientSettings()
            {
                Address = primaryAddress,
                ClientCertificate = plugin.ServiceCertificateRawContent,
                ClientPasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                ServiceCertificate = plugin.ServiceCertificateRawContent,
                ServicePasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                SecurityImplementationKind = plugin.SecurityImplementationKind
            };

            bool isSecure = plugin.SecurityImplementationKind == MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken;
            result = BuildRepository(isSecure, settings, uow);

            return result;
        }
    }

    public class DeviceSecurityKeysRepositoryE2BSuccessMockFactory : DeviceSecurityKeysRepositoryE2BMockFactory
    {
        public override IDeviceSecurityKeysV1Repository BuildRepository(bool isSecure, MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
        {
            return new DeviceSecurityKeysE2BRepositorySuccessMock(isSecure, settings, uow);
        }
    }

    public class DeviceSecurityKeysRepositoryE2BFailureMockFactory : DeviceSecurityKeysRepositoryE2BMockFactory
    {
        public override IDeviceSecurityKeysV1Repository BuildRepository(bool isSecure, MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow)
        {
            return new DeviceSecurityKeysE2BRepositoryFailureMock(isSecure, settings, uow);
        }
    }
}
