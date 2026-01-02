using EnelTwoBeatQueryKeyService1_1;
using EnelTwoBeatSecureTokenService;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.TraceLogged
{
    [Collection(NonParallelCollection)]
    public class WebServiceEnelTwoBeatTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> WebServiceEnelTwoBeatHesTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Other };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.DeviceKey };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };
        }

        [Theory, MemberData(nameof(WebServiceEnelTwoBeatHesTestData))]
        public async Task WebServiceEnelTwoBeatGetSecurityTokenTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.DeviceKey;

                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelGetSecurityTokenPortTypeGetSecurityToken = MockUtils.CreateChannelGetSecurityTokenPortTypeGetSecurityTokenMock();
                    var mockClientEnelTwoBeatSecurityToken = MockUtils.CreateEnelTwoBeatSecurityTokenClientProxyLoggerMock(uow, mockChannelGetSecurityTokenPortTypeGetSecurityToken);
                    mockClientEnelTwoBeatSecurityToken.Object.InvokeGetSecurityToken(new getSecurityTokenRequestData());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "getSecurityToken");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(WebServiceEnelTwoBeatHesTestData))]
        public async Task WebServiceEnelTwoBeatQueryMeterKeyTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                 {
                     CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                     //TODO [TRACES]
                     SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                     uow.Traces.ForceReloadFromDatabase(uow);

                     var mockChannelQueryMeterKeyPortTypeQueryMeterKey = MockUtils.CreateChannelEnelTwoBeatQueryKeyServiceQueryMeterKeyPortTypeQueryMeterKeyMock();
                     var mockClientEnelTwoBeatMeterKey = MockUtils.CreateEnelTwoBeatMeterKeyClientProxyLoggerMock(uow, mockChannelQueryMeterKeyPortTypeQueryMeterKey);
                     mockClientEnelTwoBeatMeterKey.Object.InvokeQueryMeterKeyAndLogTrace(new MDM.DAL.EnelTwoBeatQueryKeyService.queryMeterKeyRequest());

                     // Load and check "Trace Logging" before save DB
                     var repo = new CommunicationsTraceLoggedV1DbRepository();
                     var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                     var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                     Assert.True(internalCTLoggingItems.Count == 0);

                     // Save on DB         
                     await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                     // Load and check "Trace Logging" after save DB
                     internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                     var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.DeviceKey;

                     if (messaggeLogged)
                     {
                         Assert.True(internalCTLoggingItems.Count == 1);
                         Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                         Assert.True(internalCTLoggingItems[0].Technology == technology);
                         Assert.True(internalCTLoggingItems[0].Direction == direction);
                         Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                         Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                         Assert.True(internalCTLoggingItems[0].Address == "queryMeterKey");
                     }
                     else
                     {
                         Assert.True(internalCTLoggingItems.Count == 0);
                     }

                     inTransaction.Cancel = true;
                 });
            }
        }

        [Theory, MemberData(nameof(WebServiceEnelTwoBeatHesTestData))]
        public async Task WebServiceEnelTwoBeatSecureQueryMeterKeyTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelQueryMeterKeyPortTypeQueryMeterKey = MockUtils.CreateChannelEnelTwoBeatQueryKeyService1_1QueryMeterKeyPortTypeQueryMeterKeyMock();
                    var mockClientEnelTwoBeatMeterKey = MockUtils.CreateEnelTwoBeatMeterKeySecureClientProxyLoggerMock(uow, mockChannelQueryMeterKeyPortTypeQueryMeterKey);

                    mockClientEnelTwoBeatMeterKey.Object.InvokeQueryMeterKey(new queryMeterKeyRequest());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.DeviceKey;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "queryMeterKey");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
