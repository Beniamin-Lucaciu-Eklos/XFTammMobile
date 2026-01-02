using EnelTwoBeatQueryKeyService1_1;
using EnelTwoBeatSecureTokenService;
using Moq;
using Moq.Protected;
using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.WebServiceClients.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.WebServiceClients;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks
{
    public static partial class MockUtils
    {
        public static Mock<EnelTwoBeatSecurityTokenClientProxyLogger> CreateEnelTwoBeatSecurityTokenClientProxyLoggerMock(ITrnUnitOfWork uow, Mock<GetSecurityTokenPortType> mockChannelGetSecurityTokenPortTypeGetSecurityToken)
        {
            Binding binding = new CustomBinding();
            var uri = new Uri("https://localhost");
            EndpointAddress endPoint = new EndpointAddress(uri);
            var mockGetSecurityTokenPortTypeClient = new Mock<GetSecurityTokenPortTypeClient>(binding, endPoint);
            mockGetSecurityTokenPortTypeClient.Protected().Setup<GetSecurityTokenPortType>("CreateChannel").Returns(() => mockChannelGetSecurityTokenPortTypeGetSecurityToken.Object);

            var mockClientEnelTwoBeatSecurityToken = new Mock<EnelTwoBeatSecurityTokenClientProxyLogger>(new MdmWCFHesMeterKeyClientSettings(), uow) { CallBase = true };
            mockClientEnelTwoBeatSecurityToken.Protected().Setup<GetSecurityTokenPortTypeClient>("OnCreateClient", ItExpr.IsAny<MdmWCFHesMeterKeyClientSettings>()).Returns(() => mockGetSecurityTokenPortTypeClient.Object);
            return mockClientEnelTwoBeatSecurityToken;
        }

        public static Mock<EnelTwoBeatMeterKeyClientProxyLogger> CreateEnelTwoBeatMeterKeyClientProxyLoggerMock(ITrnUnitOfWork uow, Mock<MDM.DAL.EnelTwoBeatQueryKeyService.QueryMeterKeyPortType> channelQueryMeterKeyPortType)
        {
            Binding binding = new CustomBinding();
            var uri = new Uri("https://localhost");
            EndpointAddress endPoint = new EndpointAddress(uri);
            var mockQueryMeterKeyPortTypeClient = new Mock<MDM.DAL.EnelTwoBeatQueryKeyService.QueryMeterKeyPortTypeClient>(binding, endPoint);
            mockQueryMeterKeyPortTypeClient.Protected().Setup<MDM.DAL.EnelTwoBeatQueryKeyService.QueryMeterKeyPortType>("CreateChannel").Returns(() => channelQueryMeterKeyPortType.Object);

            var mockClientEnelTwoBeatMeterKey = new Mock<EnelTwoBeatMeterKeyClientProxyLogger>(new MdmWCFHesMeterKeyClientSettings(), uow) { CallBase = true };
            mockClientEnelTwoBeatMeterKey.Protected().Setup<MDM.DAL.EnelTwoBeatQueryKeyService.QueryMeterKeyPortTypeClient>("OnCreateClient", ItExpr.IsAny<MdmWCFHesMeterKeyClientSettings>()).Returns(() => mockQueryMeterKeyPortTypeClient.Object);
            return mockClientEnelTwoBeatMeterKey;
        }

        public static Mock<EnelTwoBeatMeterKeySecureClientProxyLogger> CreateEnelTwoBeatMeterKeySecureClientProxyLoggerMock(ITrnUnitOfWork uow, Mock<QueryMeterKeyPortType> mockChannelQueryMeterKeyPortTypeQueryMeterKey)
        {
            Binding binding = new CustomBinding();
            var uri = new Uri("https://localhost");
            EndpointAddress endPoint = new EndpointAddress(uri);
            var mockQueryMeterKeyPortTypeClient = new Mock<QueryMeterKeyPortTypeClient>(binding, endPoint);
            mockQueryMeterKeyPortTypeClient.Protected().Setup<QueryMeterKeyPortType>("CreateChannel").Returns(() => mockChannelQueryMeterKeyPortTypeQueryMeterKey.Object);

            var mockClientEnelTwoBeatMeterKey = new Mock<EnelTwoBeatMeterKeySecureClientProxyLogger>(new MdmWCFHesMeterKeyClientSettings(), uow) { CallBase = true };
            mockClientEnelTwoBeatMeterKey.Protected().Setup<QueryMeterKeyPortTypeClient>("OnCreateClient", ItExpr.IsAny<MdmWCFHesMeterKeyClientSettings>()).Returns(() => mockQueryMeterKeyPortTypeClient.Object);
            return mockClientEnelTwoBeatMeterKey;
        }

        public static Mock<GetSecurityTokenPortType> CreateChannelGetSecurityTokenPortTypeGetSecurityTokenMock()
        {
            var channelGetSecurityTokenPortType = new Mock<GetSecurityTokenPortType>();
            channelGetSecurityTokenPortType.Setup(x => x.getSecurityToken(It.IsAny<getSecurityTokenRequest>())).Returns((getSecurityTokenRequest request) =>
            {
                var response = new getSecurityTokenResponse()
                {
                    getSecurityTokenResponseData = new getSecurityTokenResponseData()
                    {
                        requestId = "000001",
                        responseStatus = getSecurityTokenResponseDataResponseStatus.OK,
                        errorCode = string.Empty,
                        errorMessage = string.Empty,
                        securityToken = SampleStorage.SampleGuid1.ToString(),
                    }
                };
                return response;
            });
            return channelGetSecurityTokenPortType;
        }

        public static Mock<MDM.DAL.EnelTwoBeatQueryKeyService.QueryMeterKeyPortType> CreateChannelEnelTwoBeatQueryKeyServiceQueryMeterKeyPortTypeQueryMeterKeyMock()
        {
            var channelQueryMeterKeyPortType = new Mock<MDM.DAL.EnelTwoBeatQueryKeyService.QueryMeterKeyPortType>();
            channelQueryMeterKeyPortType.Setup(x => x.queryMeterKey(It.IsAny<MDM.DAL.EnelTwoBeatQueryKeyService.queryMeterKeyRequest1>())).Returns((MDM.DAL.EnelTwoBeatQueryKeyService.queryMeterKeyRequest1 request) =>
            {

                var response = new MDM.DAL.EnelTwoBeatQueryKeyService.queryMeterKeyResponse()
                {
                    replyId = "00001",
                    result = MDM.DAL.EnelTwoBeatQueryKeyService.queryMeterKeyResponseResult.OK,
                    errorCode = string.Empty,
                    errorReason = string.Empty,
                    company = SampleStorage.SampleORM.SampleDNE1,
                    encryptedMeterSerialNumber = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityKey = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityKey2 = SampleStorage.SampleGuid1.ToString(),
                    meterSerialNumber = SampleStorage.SampleORM.SampleCODMSE,
                };

                var response1 = new MDM.DAL.EnelTwoBeatQueryKeyService.queryMeterKeyResponse1(response);
                return response1;
            });
            return channelQueryMeterKeyPortType;
        }

        public static Mock<QueryMeterKeyPortType> CreateChannelEnelTwoBeatQueryKeyService1_1QueryMeterKeyPortTypeQueryMeterKeyMock()
        {
            var channelQueryMeterKeyPortType = new Mock<QueryMeterKeyPortType>();
            channelQueryMeterKeyPortType.Setup(x => x.queryMeterKey(It.IsAny<queryMeterKeyRequest1>())).Returns((queryMeterKeyRequest1 request) =>
            {

                var response = new queryMeterKeyResponse()
                {
                    replyId = "00001",
                    result = queryMeterKeyResponseResult.OK,
                    errorCode = string.Empty,
                    errorReason = string.Empty,
                    company = SampleStorage.SampleORM.SampleDNE1,
                    encryptedMeterSerialNumber = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityKey1 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityKey2 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityKeyRf1 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityKeyRf2 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityApk1 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityApk2 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityApk3 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityApk4 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityNfc1 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityNfc2 = SampleStorage.SampleGuid1.ToString(),
                    encryptedMeterSecurityNfc3 = SampleStorage.SampleGuid1.ToString(),
                    timestamp = DateTime.Now,
                    timestampSpecified = true,
                };

                var response1 = new queryMeterKeyResponse1(response);
                return response1;
            });
            return channelQueryMeterKeyPortType;
        }
    }
}
