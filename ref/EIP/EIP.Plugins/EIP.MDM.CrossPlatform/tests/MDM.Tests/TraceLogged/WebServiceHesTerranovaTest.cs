using HesTerranova;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.TraceLogged
{
    [Collection(NonParallelCollection)]
    public class WebServiceHesTerranovaTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> WebServiceTerranovaHesMasterfilesDeviceTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.MasterfilesDevice };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.MasterfilesDevice };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.MasterfilesDevice };
        }

        public static IEnumerable<object[]> WebServiceTerranovaHesCommandSentTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CommandRequest };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CommandRequest };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.CommandRequest };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CommandRequest };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CommandRequest };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.CommandRequest };
        }

        public static IEnumerable<object[]> WebServiceTerranovaHesChangeFirmwareTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.FirmwareAlignment };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.FirmwareAlignment };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.FirmwareAlignment };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.FirmwareAlignment };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.FirmwareAlignment };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.FirmwareAlignment };
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesChangeFirmwareTestData))]
        public async Task WebServiceTerranovaHesChangeFirmwareTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceChangeFirmwareMock();
                    var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
                    mockClientHesTerranova.Object.InvokeChangeFirmwareAndLogTrace(new ChangeFirmwareRequest(), SampleORM.SampleIDN);

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.FirmwareAlignment;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "ChangeFirmware");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesMasterfilesDeviceTestData))]
        public async Task WebServiceTerranovaHesCreaPDRTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    // M_PLG
                    InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelISacServiceCreaPDR = MockUtils.CreateChannelISacServiceCreaPDRMock();
                    var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceCreaPDR);
                    mockClientHesTerranova.Object.InvokeCreaPDRAndLogTrace(new CreaPDR2Request());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.MasterfilesDevice;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "CreaPDR");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesMasterfilesDeviceTestData))]
        public async Task WebServiceTerranovaHesAggiornaDatiPDRTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    // M_PLG
                    InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceAggiornaDatiPDRMock();
                    var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
                    mockClientHesTerranova.Object.InvokeAggiornaDatiPDRAndLogTrace(new AggiornaDatiPDR2Request());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.MasterfilesDevice;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "AggiornaDatiPDR");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesMasterfilesDeviceTestData))]
        public async Task WebServiceTerranovaHesDeletePDRTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    // M_PLG
                    InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceDeletePDRMock();
                    var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
                    mockClientHesTerranova.Object.InvokeDeletePDRAndLogTrace(new DeletePDRRequest());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository() { UnitOfWork = uow };
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.MasterfilesDevice;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "DeletePDR");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesCommandSentTestData))]
        public async Task WebServiceTerranovaHesConfiguraPDRTest(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    // M_PLG
                    InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceConfiguraPDRMock();
                    var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
                    mockClientHesTerranova.Object.InvokeConfiguraPDRAndLogTrace(new ConfiguraPDRRequest());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.CommandRequest;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "ConfiguraPDR");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesCommandSentTestData))]
        public async Task WebServiceTerranovaHesConfiguraPdrMultipliTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    // M_PLG
                    InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceConfiguraPdrMultipliMock();
                    var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
                    mockClientHesTerranova.Object.InvokeConfiguraPdrMultipliAndLogTrace(new ConfiguraPdrMultipliRequest());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.CommandRequest;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "ConfiguraPdrMultipli");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesCommandSentTestData))]
        public async Task WebServiceTerranovaHesCommandForUnknownDeviceTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                 {
                     CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                     // M_PLG
                     InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                     //TODO [TRACES]
                     SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                     uow.Traces.ForceReloadFromDatabase(uow);

                     var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceCommandForUnknownDeviceMock();
                     var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
                     mockClientHesTerranova.Object.InvokeCommandForUnknownDeviceAndLogTrace(new CommandForUnknownDeviceRequest());

                     // Load and check "Trace Logging" before save DB
                     var repo = new CommunicationsTraceLoggedV1DbRepository();
                     var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                     var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                     Assert.True(internalCTLoggingItems.Count == 0);

                     // Save on DB         
                     await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                     // Load and check "Trace Logging" after save DB
                     internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                     var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.CommandRequest;

                     if (messaggeLogged)
                     {
                         Assert.True(internalCTLoggingItems.Count == 1);
                         Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                         Assert.True(internalCTLoggingItems[0].Technology == technology);
                         Assert.True(internalCTLoggingItems[0].Direction == direction);
                         Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                         Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                         Assert.True(internalCTLoggingItems[0].Address == "CommandForUnknownDevice");
                     }
                     else
                     {
                         Assert.True(internalCTLoggingItems.Count == 0);
                     }

                     inTransaction.Cancel = true;
                 });
            }
        }

        [Theory, MemberData(nameof(WebServiceTerranovaHesMasterfilesDeviceTestData))]
        public async Task WebServiceTerranovaHesSetDriverNamebyDiscoTestAsync(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PLG", "M_MDMCFG", "M_MDMCOMTRACE");

                    // M_PLG
                    InternalHesPluginMainInfoV1 plugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, "http://localhost/SACService/", null, true, null, null, null, uow);

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var mockChannelISacServiceChangeFirmware = MockUtils.CreateChannelISacServiceSetDriverNamebyDiscoMock();
                    var mockClientHesTerranova = MockUtils.CreateHesTerranovaClientProxyLoggerMock(plugin, uow, mockChannelISacServiceChangeFirmware);
                    mockClientHesTerranova.Object.InvokeSetDriverNamebyDiscoAndLogTrace(new SetDriverNamebyDisco2Request());

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaHes && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.HesProtocolsEnabled;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "SetDriverNamebyDisco");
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
