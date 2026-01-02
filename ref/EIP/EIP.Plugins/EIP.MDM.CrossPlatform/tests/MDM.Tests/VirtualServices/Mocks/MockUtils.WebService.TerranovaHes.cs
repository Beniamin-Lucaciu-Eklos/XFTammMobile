using HesTerranova;
using Moq;
using Moq.Protected;
using System;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks
{
    public static partial class MockUtils
    {
        public static Mock<CommandV1HesTerranovaRepository> CreateCommandV1HesTerranovaRepositoryMock(InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow, Mock<ISACService> channel)
        {
            var mockSacServiceClient = new Mock<SACServiceClient>();

            mockSacServiceClient.Protected().Setup<HesTerranova.ISACService>("CreateChannel").Returns(() => channel.Object);

            var mockHesTerranovaRepo = new Mock<CommandV1HesTerranovaRepository>(plugin, uow) { CallBase = true };
            mockHesTerranovaRepo.Protected().Setup<SACServiceClient>("OnCreateClient", ItExpr.IsAny<MdmWCFHesMeterKeyClientSettings>()).Returns(() => mockSacServiceClient.Object);
            return mockHesTerranovaRepo;
        }

        public static Mock<HesTerranovaClientProxyLogger> CreateHesTerranovaClientProxyLoggerMock(InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow, Mock<ISACService> channel)
        {
            var mockSacServiceClient = new Mock<SACServiceClient>();
            mockSacServiceClient.Protected().Setup<ISACService>("CreateChannel").Returns(() => channel.Object);

            var mockClientHesTerranova = new Mock<HesTerranovaClientProxyLogger>(plugin, uow) { CallBase = true };
            mockClientHesTerranova.Protected().Setup<SACServiceClient>("OnCreateClient", ItExpr.IsAny<MdmWCFHesMeterKeyClientSettings>()).Returns(() => mockSacServiceClient.Object);
            return mockClientHesTerranova;
        }

        public static Mock<ISACService> CreateChannelISacServiceChangeFirmwareMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.ChangeFirmware(It.IsAny<ChangeFirmwareRequest>())).Returns((ChangeFirmwareRequest request) =>
            {
                var response = new ChangeFirmwareResponse()
                {
                    ChangeFirmwareResult = true
                };
                return response;
            });
            return channelISacService;
        }

        public static Mock<ISACService> CreateChannelISacServiceCreaPDRMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.CreaPDR(It.IsAny<CreaPDRRequest>())).Returns((CreaPDRRequest request) =>
            {
                var response = new CreaPDRResponse()
                {
                    CreaPDRResult = Guid.NewGuid(),
                    message = string.Empty,
                    errorMsg = null,
                };
                return response;
            });
            return channelISacService;
        }

        public static Mock<ISACService> CreateChannelISacServiceAggiornaDatiPDRMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.AggiornaDatiPDR(It.IsAny<AggiornaDatiPDRRequest>())).Returns((AggiornaDatiPDRRequest request) =>
            {
                var response = new AggiornaDatiPDRResponse()
                {
                    AggiornaDatiPDRResult = true,
                    message = string.Empty,
                    errorMsg = null,
                };
                return response;
            });
            return channelISacService;
        }

        public static Mock<ISACService> CreateChannelISacServiceDeletePDRMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.DeletePDR(It.IsAny<DeletePDRRequest>())).Returns((DeletePDRRequest request) =>
            {
                var response = new DeletePDRResponse()
                {
                    DeletePDRResult = true,
                    message = string.Empty,
                };
                return response;
            });
            return channelISacService;
        }

        public static Mock<ISACService> CreateChannelISacServiceConfiguraPDRMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.ConfiguraPDR(It.IsAny<ConfiguraPDRRequest>())).Returns((ConfiguraPDRRequest request) =>
            {
                var response = new ConfiguraPDRResponse()
                {
                    ConfiguraPDRResult = new CommandRequestResult()
                    {
                        TKT = Guid.NewGuid(),
                        error_code = 0,
                        error_description = string.Empty,
                    }
                };
                return response;
            });
            return channelISacService;
        }

        public static Mock<ISACService> CreateChannelISacServiceConfiguraPdrMultipliMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.ConfiguraPdrMultipli(It.IsAny<ConfiguraPdrMultipliRequest>())).Returns((ConfiguraPdrMultipliRequest request) =>
            {
                var response = new ConfiguraPdrMultipliResponse()
                {
                    ConfiguraPdrMultipliResult = new CommandRequestResult[1]
                    {
                        new CommandRequestResult()
                        {
                            TKT = Guid.NewGuid(),
                            error_code = 0,
                            error_description = string.Empty,
                        }
                    },
                };
                return response;
            });
            return channelISacService;
        }

        public static Mock<ISACService> CreateChannelISacServiceCommandForUnknownDeviceMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.CommandForUnknownDevice(It.IsAny<CommandForUnknownDeviceRequest>())).Returns((CommandForUnknownDeviceRequest request) =>
            {
                var response = new CommandForUnknownDeviceResponse()
                {
                    CommandForUnknownDeviceResult = Guid.NewGuid(),
                };
                return response;
            });
            return channelISacService;
        }

        public static Mock<ISACService> CreateChannelISacServiceSetDriverNamebyDiscoMock()
        {
            var channelISacService = new Mock<ISACService>();
            channelISacService.Setup(x => x.SetDriverNamebyDisco(It.IsAny<SetDriverNamebyDiscoRequest>())).Returns((SetDriverNamebyDiscoRequest request) =>
            {
                var response = new SetDriverNamebyDiscoResponse()
                {
                    SetDriverNamebyDiscoResult = new Costruttore[1] { Costruttore.ACTARIS },
                };
                return response;
            });
            return channelISacService;
        }
    }
}
