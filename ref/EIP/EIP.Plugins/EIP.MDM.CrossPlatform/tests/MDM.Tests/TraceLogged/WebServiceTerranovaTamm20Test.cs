using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammTerranova;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged.TammTerranova;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.TraceLogged
{
    [Collection(NonParallelCollection)]
    public class WebServiceTerranovaTamm20Test : MdmNonParallelTester
    {
        public static IEnumerable<object[]> WebServiceTerranovaTamm20PushErpReadingsTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Reading };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Reading };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.Reading };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Reading };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Reading };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Reading };
        }

        [Theory, MemberData(nameof(WebServiceTerranovaTamm20PushErpReadingsTestData))]
        public async Task WebServiceTerranovaTamm20PushErpReadingsAsyncTest(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCFG", "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var dtNow = DateTime.Now;
                    var processingDate1 = dtNow.AddDays(-1);
                    SampleORM.CreateSampleM_UREAT(processingDate1, uow);

                    var ureat = M_UREATDB.Search(uow).First();
                    Assert.True(ureat != null);

                    var proxySettings = new RetiAmmProxySettingsV1()
                    {
                        IsTammMobileGasKeyRequestProxyEnabled = true,
                        IsTammMobileWaterKeyRequestProxyEnabled = true,
                        IsTammMobileGasDataProxyEnabled = true,
                        IsTammMobileWaterDataProxyEnabled = true,
                        Url = "http://localhost:9949/MDMServiceEvents.svc"
                    };

                    var scfg = new M_SCFG(ureat.IDN, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                    M_SCFGDB.Create(scfg, uow);

                    var mockChannelIMDMServiceEventsPushErpReadings = MockUtils.CreateChannelIMDMServiceEventsPushErpReadingsMock();
                    var mockClientTammTerranova = MockUtils.CreateTammTerranovaClientProxyLoggerMock(proxySettings, uow, mockChannelIMDMServiceEventsPushErpReadings);
                    mockClientTammTerranova.Object.InvokePushErpReadingsAndLogTrace(new TammRawReading[0]);

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.Reading;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "PushErpReadings");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> WebServiceTerranovaTamm20PushErpHourlyTracesTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.LoadProfile };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.LoadProfile };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.LoadProfile };
        }

        [Theory, MemberData(nameof(WebServiceTerranovaTamm20PushErpHourlyTracesTestData))]
        public async Task WebServiceTerranovaTamm20PushErpHourlyTracesAsyncTest(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCFG", "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var dtNow = DateTime.Now;
                    var processingDate1 = dtNow.AddDays(-1);
                    SampleORM.CreateSampleM_UREAT(processingDate1, uow);

                    var ureat = M_UREATDB.Search(uow).First();
                    Assert.True(ureat != null);

                    var proxySettings = new RetiAmmProxySettingsV1()
                    {
                        IsTammMobileGasKeyRequestProxyEnabled = true,
                        IsTammMobileWaterKeyRequestProxyEnabled = true,
                        IsTammMobileGasDataProxyEnabled = true,
                        IsTammMobileWaterDataProxyEnabled = true,
                        Url = "http://localhost:9949/MDMServiceEvents.svc"
                    };

                    var scfg = new M_SCFG(ureat.IDN, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                    M_SCFGDB.Create(scfg, uow);

                    var mockChannelIMDMServiceEventsPushErpHourlyTraces = MockUtils.CreateChannelIMDMServiceEventsPushErpHourlyTracesMock();
                    var mockClientTammTerranova = MockUtils.CreateTammTerranovaClientProxyLoggerMock(proxySettings, uow, mockChannelIMDMServiceEventsPushErpHourlyTraces);
                    mockClientTammTerranova.Object.InvokePushErpHourlyTracesAndLogTrace(new TammRawHourlyTrace[0]);

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.LoadProfile;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "PushErpHourlyTraces");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> WebServiceTerranovaTamm20PushErpDeviceEventsTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceEvents };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceEvents };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.DeviceEvents };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceEvents };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceEvents };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceEvents };
        }

        [Theory, MemberData(nameof(WebServiceTerranovaTamm20PushErpDeviceEventsTestData))]
        public async Task WebServiceTerranovaTamm20PushErpDeviceEventsAsyncTest(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCFG", "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var dtNow = DateTime.Now;
                    var processingDate1 = dtNow.AddDays(-1);
                    SampleORM.CreateSampleM_UREAT(processingDate1, uow);

                    var ureat = M_UREATDB.Search(uow).First();
                    Assert.True(ureat != null);

                    var proxySettings = new RetiAmmProxySettingsV1()
                    {
                        IsTammMobileGasKeyRequestProxyEnabled = true,
                        IsTammMobileWaterKeyRequestProxyEnabled = true,
                        IsTammMobileGasDataProxyEnabled = true,
                        IsTammMobileWaterDataProxyEnabled = true,
                        Url = "http://localhost:9949/MDMServiceEvents.svc"
                    };

                    var scfg = new M_SCFG(ureat.IDN, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                    M_SCFGDB.Create(scfg, uow);

                    var mockChannelIMDMServiceEventsPushErpDeviceEvents = MockUtils.CreateChannelIMDMServiceEventsPushErpDeviceEventsMock();
                    var mockClientTammTerranova = MockUtils.CreateTammTerranovaClientProxyLoggerMock(proxySettings, uow, mockChannelIMDMServiceEventsPushErpDeviceEvents);
                    mockClientTammTerranova.Object.InvokePushErpDeviceEventsAndLogTrace(new TammRawDeviceEvent[0]);

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.DeviceEvents;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "PushErpDeviceEvents");
                    }
                    else
                    {
                        Assert.True(internalCTLoggingItems.Count == 0);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> WebServiceTerranovaTamm20GetDeviceSecurityKeysTestData()
        {
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, null, null, null };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, null, null, null, null };
            yield return new object[] { null, null, null, null, null };

            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed, MdmCommunicationsTraceContentType.DeviceKey };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };
            yield return new object[] { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.WebService, MdmCommunicationsTraceDirection.Outcoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.DeviceKey };
        }

        [Theory, MemberData(nameof(WebServiceTerranovaTamm20GetDeviceSecurityKeysTestData))]
        public async Task WebServiceTerranovaTamm20GetDeviceSecurityKeysAsyncTest(MdmCommunicationsTraceExternalSystem? externalSystem, MdmCommunicationsTraceTechnology? technology, MdmCommunicationsTraceDirection? direction, MdmCommunicationsTraceCommunicationStatus? communicationStatus, MdmCommunicationsTraceContentType? contentType)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCFG", "M_MDMCFG", "M_MDMCOMTRACE");

                    //TODO [TRACES]
                    SampleDto.CreateSampleTracesSettings(uow, externalSystem, technology, direction, communicationStatus, contentType);
                    uow.Traces.ForceReloadFromDatabase(uow);

                    var proxySettings = new RetiAmmProxySettingsV1()
                    {
                        IsTammMobileGasKeyRequestProxyEnabled = true,
                        IsTammMobileWaterKeyRequestProxyEnabled = true,
                        IsTammMobileGasDataProxyEnabled = true,
                        IsTammMobileWaterDataProxyEnabled = true,
                        Url = "http://localhost:9949/MDMServiceEvents.svc"
                    };

                    var mockChannelIMDMServiceEventsPushErpDeviceEvents = MockUtils.CreateChannelIMDMServiceEventsGetDeviceSecurityKeysMock();
                    var mockClientTammTerranova = MockUtils.CreateTammTerranovaClientProxyLoggerMock(proxySettings, uow, mockChannelIMDMServiceEventsPushErpDeviceEvents);
                    TammTerranovaGetDeviceSecurityKeysRequestV1 request = null;
                    mockClientTammTerranova.Object.InvokeGetDeviceSecurityKeysAndLogTrace(request);

                    // Load and check "Trace Logging" before save DB
                    var repo = new CommunicationsTraceLoggedV1DbRepository();
                    var serviceCTLogging = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
                    var internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());
                    Assert.True(internalCTLoggingItems.Count == 0);

                    // Save on DB         
                    await serviceCTLogging.ProcessBufferedItemsAsync(1, 1, CancellationToken.None).ConfigureAwait(false);

                    // Load and check "Trace Logging" after save DB
                    internalCTLoggingItems = serviceCTLogging.Search(new CommunicationsTraceLoggedV1Filters());

                    var messaggeLogged = externalSystem == MdmCommunicationsTraceExternalSystem.TerranovaRetiAMM && technology == MdmCommunicationsTraceTechnology.WebService && direction == MdmCommunicationsTraceDirection.Outcoming && communicationStatus == MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred && contentType == MdmCommunicationsTraceContentType.DeviceKey;

                    if (messaggeLogged)
                    {
                        Assert.True(internalCTLoggingItems.Count == 1);
                        Assert.True(internalCTLoggingItems[0].ExternalSystem == externalSystem);
                        Assert.True(internalCTLoggingItems[0].Technology == technology);
                        Assert.True(internalCTLoggingItems[0].Direction == direction);
                        Assert.True(internalCTLoggingItems[0].CommunicationStatus == communicationStatus);
                        Assert.True(internalCTLoggingItems[0].ContentType == contentType);
                        Assert.True(internalCTLoggingItems[0].Address == "GetDeviceSecurityKeys");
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
