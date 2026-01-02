using HesTerranova;
using Moq;
using Moq.Protected;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public class DeviceSecurityKeysRepositoryMockGetterFactory : IDeviceSecurityKeysRepositoryFactory
    {
        public IDeviceSecurityKeysV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            var channelISacService = new Mock<ISACService>();

            channelISacService.Setup(tt => tt.GetKeys(It.IsAny<GetKeysRequest>())).Returns((GetKeysRequest request) =>
            {
                var response = new GetKeysResponse()
                {
                    GetKeysResult = new PROPE[] {

                            new PROPE
                            {
                                IDTLT = "03141418",
                                KEY_BROADCAST = "1905",
                                KEY_INSTALLER = "1902",
                                KEY_GARANTE = "1904",
                                KEY_MANAGEMENT = "1901",
                                KEY_NETWORK = "1903",
                                PROF = 0,
                                USN0 = 01,
                                PSW0 = "pswd;;;01",
                                USN1 = 01,
                                PSW1 = "pswd;;;01"
                            }
                        }
                };

                return response;
            });

            var settings = new MdmWCFHesMeterKeyClientSettings()
            {
                Address = plugin.DeviceSecurityKeysAddress.IfNullOrWhiteSpace(() => plugin.PrimaryAddress),
                ClientCertificate = plugin.ClientCertificateRawContent,
                ClientPasswordCertificate = uow.Encryptor.Decrypt(plugin.ClientCertificatePassword),
                ServiceCertificate = plugin.ServiceCertificateRawContent,
                ServicePasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                SecurityImplementationKind = plugin.SecurityImplementationKind
            };

            var mockHesTerranovaRepo = SecurityKeysMockFactoryUtils.CreateCommandV1HesTerranovaRepositoryMock(settings, uow, channelISacService);

            return mockHesTerranovaRepo.Object;
        }
    }

    public abstract class DeviceSecurityKeysRepositoryMockSetterFactory : IDeviceSecurityKeysRepositoryFactory
    {
        public abstract bool GetOperationResult();

        public IDeviceSecurityKeysV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow)
        {
            var channelISacService = new Mock<ISACService>();

            channelISacService.Setup(tt => tt.SetKeys(It.IsAny<SetKeysRequest>())).Returns((SetKeysRequest request) =>
            {
                var response = new SetKeysResponse
                {
                    SetKeysResult = GetOperationResult()
                };

                return response;
            });

            var settings = new MdmWCFHesMeterKeyClientSettings()
            {
                Address = plugin.DeviceSecurityKeysAddress.IfNullOrWhiteSpace(() => plugin.PrimaryAddress),
                ClientCertificate = plugin.ClientCertificateRawContent,
                ClientPasswordCertificate = uow.Encryptor.Decrypt(plugin.ClientCertificatePassword),
                ServiceCertificate = plugin.ServiceCertificateRawContent,
                ServicePasswordCertificate = uow.Encryptor.Decrypt(plugin.ServiceCertificatePassword),
                SecurityImplementationKind = plugin.SecurityImplementationKind
            };

            var mockHesTerranovaRepo = SecurityKeysMockFactoryUtils.CreateCommandV1HesTerranovaRepositoryMock(settings, uow, channelISacService);

            return mockHesTerranovaRepo.Object;
        }
    }

    public class DeviceSecurityKeysRepositoryMockSuccessSetterFactory : DeviceSecurityKeysRepositoryMockSetterFactory
    {
        public override bool GetOperationResult()
        {
            return true;
        }
    }

    public class DeviceSecurityKeysRepositoryMockFailureSetterFactory : DeviceSecurityKeysRepositoryMockSetterFactory
    {
        public override bool GetOperationResult()
        {
            return false;
        }
    }

    public static class SecurityKeysMockFactoryUtils
    {
        public static Mock<DeviceSecurityKeysV1TerranovaHesRepository> CreateCommandV1HesTerranovaRepositoryMock(MdmWCFHesMeterKeyClientSettings settings, IMdmUnitOfWork uow, Mock<ISACService> channel)
        {
            var mockSacServiceClient = new Mock<SACServiceClient>();
            mockSacServiceClient.Protected().Setup<ISACService>("CreateChannel").Returns(() => channel.Object);

            var mockHesTerranovaRepo = new Mock<DeviceSecurityKeysV1TerranovaHesRepository>(settings.Address, uow) { CallBase = true };
            mockHesTerranovaRepo.Protected().Setup<SACServiceClient>("OnCreateClient", ItExpr.IsAny<MdmWCFHesMeterKeyClientSettings>()).Returns(() => mockSacServiceClient.Object);

            return mockHesTerranovaRepo;
        }
    }
}
