using Moq;
using Moq.Protected;
using System.Collections.Generic;
using TammTerranova;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.Terranova;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks
{
    public static partial class MockUtils
    {
        public static Mock<TerranovaRetiAMMV1Repository> CreateTerranovaTammIntegrationV1RepositoryMock(RetiAmmProxySettingsV1 proxySettings, ITrnUnitOfWork uow, Mock<IMDMServiceEvents> channel)
        {
            var mockMDMServiceEventsClient = new Mock<MDMServiceEventsClient>();
            mockMDMServiceEventsClient.Protected().Setup<IMDMServiceEvents>("CreateChannel").Returns(() => channel.Object);

            var mockTerranovaTammIntegrationRepo = new Mock<TerranovaRetiAMMV1Repository>(proxySettings, uow) { CallBase = true };
            mockTerranovaTammIntegrationRepo.Protected().Setup<MDMServiceEventsClient>("OnCreateClient", ItExpr.IsAny<TrnWCFClientSettings>()).Returns(() => mockMDMServiceEventsClient.Object);
            return mockTerranovaTammIntegrationRepo;
        }

        public static Mock<TammTerranovaClientProxyLogger> CreateTammTerranovaClientProxyLoggerMock(RetiAmmProxySettingsV1 proxySettings, ITrnUnitOfWork uow, Mock<IMDMServiceEvents> channel)
        {
            var mockMDMServiceEventsClient = new Mock<MDMServiceEventsClient>();
            mockMDMServiceEventsClient.Protected().Setup<IMDMServiceEvents>("CreateChannel").Returns(() => channel.Object);

            var mockClientTammTerranova = new Mock<TammTerranovaClientProxyLogger>(proxySettings, uow) { CallBase = true };
            mockClientTammTerranova.Protected().Setup<MDMServiceEventsClient>("OnCreateClient", ItExpr.IsAny<TrnWCFClientSettings>()).Returns(() => mockMDMServiceEventsClient.Object);
            return mockClientTammTerranova;
        }

        public static Mock<IMDMServiceEvents> CreateChannelIMDMServiceEventsPushErpReadingsMock(bool outcomeSending = true, bool outcomeForAllData = true)
        {
            var channelISacService = new Mock<IMDMServiceEvents>();
            channelISacService.Setup(x => x.PushErpReadings(It.IsAny<TammRawReading[]>())).Returns((TammRawReading[] request) =>
            {
                var response = new List<TammUploadOutcome>();

                if (request != null)
                {
                    int count = 0;

                    foreach (var reading in request)
                    {
                        count++;
                        bool outcome;

                        if (outcomeSending && outcomeForAllData)
                        {
                            outcome = true;
                        }
                        else if (!outcomeSending && outcomeForAllData)
                        {
                            outcome = false;
                        }
                        else if (outcomeSending && !outcomeForAllData)
                        {
                            outcome = count % 2 == 0;
                        }
                        else if (!outcomeSending && !outcomeForAllData)
                        {
                            outcome = count % 2 == 1;
                        }
                        else
                        {
                            outcome = true;
                        }

                        response.Add(new TammUploadOutcome()
                        {
                            Id = reading.Id,
                            Outcome = outcome,
                        });
                    }
                }

                return response.ToArray();
            });
            return channelISacService;
        }

        public static Mock<IMDMServiceEvents> CreateChannelIMDMServiceEventsPushErpHourlyTracesMock(bool outcomeSending = true, bool outcomeForAllData = true)
        {
            var channelISacService = new Mock<IMDMServiceEvents>();
            channelISacService.Setup(x => x.PushErpHourlyTraces(It.IsAny<TammRawHourlyTrace[]>())).Returns((TammRawHourlyTrace[] request) =>
            {
                var response = new List<TammUploadOutcome>();

                if (request != null)
                {
                    int count = 0;

                    foreach (var hourlyTrace in request)
                    {
                        count++;
                        bool outcome;

                        if (outcomeSending && outcomeForAllData)
                        {
                            outcome = true;
                        }
                        else if (!outcomeSending && outcomeForAllData)
                        {
                            outcome = false;
                        }
                        else if (outcomeSending && !outcomeForAllData)
                        {
                            outcome = count % 2 == 0;
                        }
                        else if (!outcomeSending && !outcomeForAllData)
                        {
                            outcome = count % 2 == 1;
                        }
                        else
                        {
                            outcome = true;
                        }

                        response.Add(new TammUploadOutcome()
                        {
                            Id = hourlyTrace.Id,
                            Outcome = outcome,
                        });
                    }
                }

                return response.ToArray();
            });
            return channelISacService;
        }

        public static Mock<IMDMServiceEvents> CreateChannelIMDMServiceEventsPushErpDeviceEventsMock(bool outcomeSending = true, bool outcomeForAllData = true)
        {
            var channelISacService = new Mock<IMDMServiceEvents>();
            channelISacService.Setup(x => x.PushErpDeviceEvents(It.IsAny<TammRawDeviceEvent[]>())).Returns((TammRawDeviceEvent[] request) =>
            {
                var response = new List<TammUploadOutcome>();

                if (request != null)
                {
                    int count = 0;

                    foreach (var deviceEvent in request)
                    {
                        count++;
                        bool outcome;

                        if (outcomeSending && outcomeForAllData)
                        {
                            outcome = true;
                        }
                        else if (!outcomeSending && outcomeForAllData)
                        {
                            outcome = false;
                        }
                        else if (outcomeSending && !outcomeForAllData)
                        {
                            outcome = count % 2 == 0;
                        }
                        else if (!outcomeSending && !outcomeForAllData)
                        {
                            outcome = count % 2 == 1;
                        }
                        else
                        {
                            outcome = true;
                        }

                        response.Add(new TammUploadOutcome()
                        {
                            Id = deviceEvent.Id,
                            Outcome = outcome,
                        });
                    }
                }

                return response.ToArray();
            });
            return channelISacService;
        }

        public static Mock<IMDMServiceEvents> CreateChannelIMDMServiceEventsGetDeviceSecurityKeysMock()
        {
            var channelISacService = new Mock<IMDMServiceEvents>();
            channelISacService.Setup(x => x.GetDeviceSecurityKeys(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns((string externalCompanyId, string remoteReadingId, string driverName, string profileId) =>
            {
                var response = new List<TammDeviceSecurityKey>();
                return response.ToArray();
            });
            return channelISacService;
        }
    }
}
