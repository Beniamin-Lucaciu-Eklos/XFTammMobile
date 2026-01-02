using HesTerranova;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceCommunicationSessionStatisticsServiceTest : MdmNonParallelTester
    {
        [Theory(Skip = "It's ignored because, only test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void DeviceCommunicationSessionStatisticsService_TestMultiCore(CancellationToken cancellationToken)
        {
            Stopwatch performance = new Stopwatch();
            performance.Start();

            List<Task> tasks = new List<Task>();

            for (int i = 0; i < 1; i++)
            {
                int ord = i;
                Task t = Task.Run(async () =>
                {
                    await StartAsyncProcessAsync(cancellationToken)
                        .ConfigureAwait(false);
                });
                tasks.Add(t);
            }

            Task.WaitAll(tasks.ToArray(), cancellationToken);

            performance.Stop();

            var timeImport = string.Format("{0}:{1}:{2} ", performance.Elapsed.Hours, performance.Elapsed.Minutes, performance.Elapsed.Seconds);
        }

        private async Task StartAsyncProcessAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory) { UnitOfWork = uow };

                    await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        private DeviceCommunicationSessionStatisticsV1Service BuildDeviceCommunicationSessionStatisticsV1Service(MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            DeviceCommunicationSessionStatisticsV1Service service = null;
            try
            {
                var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                var hesFactory = new HesCommandFactoryV1();

                service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory) { UnitOfWork = uow };
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

            return service;
        }

        [Theory(Skip = "It's ignored because, only test performance"), MemberData(nameof(GetCancellationTokenNone))]
        public void DeviceCommunicationSessionStatisticsService_PopolateDB(CancellationToken cancellationToken)
        {
            try
            {
                List<MSEEx> mseItems;
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = SampleORM.SampleIDN };

                    mseItems = MSEDB.SearchforWarehouseDevice(MdmServiceKind.Electric, null, new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, uow.Encryptor), null, null, null, null, null, null, 20, uow);
                }

                List<Task> tasks = new List<Task>();

                List<List<MSEEx>> split = new List<List<MSEEx>>();

                int maxitemperthread = mseItems.Count / 1;

                while (mseItems.Count > 0)
                {
                    var toAdd = new List<MSEEx>(mseItems.Take(maxitemperthread));
                    split.Add(toAdd);
                    mseItems.RemoveRange(0, toAdd.Count);
                }

                for (int e = 0; e < split.Count; e++)
                {
                    var value = split[e];
                    Task t = Task.Run(() =>
                    {
                        using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                        {
                            var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                            var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                            var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                            var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                            var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                            var hesFactory = new HesCommandFactoryV1();

                            var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory) { UnitOfWork = uow };
                            var dataSet = new List<DeviceCommunicationSessionStatisticsRawDataV1>();
                            foreach (var item in value)
                            {
                                for (int i = 0; i < 3; i++)
                                {
                                    var device = new DeviceCommunicationSessionStatisticsRawDataV1();
                                    device.Source = item.CODMSE ?? item.IDTLT;
                                    device.Date = DateTime.Now.AddHours((-1 * i));
                                    device.DurationSecs = 4;
                                    device.Id = "val " + i;
                                    device.LastHesStrategyStep = HesStrategyStepKind.Configuration;
                                    device.Mode = MdmDeviceCommunicationMode.Primary;
                                    device.ReceivedBytesCount = 2;
                                    device.ReceivedPacketsCount = 4;
                                    device.Result = MdmDeviceCommunicationResult.Success;
                                    device.SentBytesCount = 7;
                                    device.SentPacketsCount = 0;
                                    dataSet.Add(device);
                                }
                            }
                            for (int i = 0; i < 5; i++)
                            {
                                var device = new DeviceCommunicationSessionStatisticsRawDataV1();
                                device.Source = "TEST0" + i;
                                device.Date = DateTime.Now.AddHours((-1 * i));
                                device.DurationSecs = 4;
                                device.FailReason = MdmDeviceCommunicationFailReason.HostDisconnected;
                                device.Id = "val " + i;
                                device.LastHesStrategyStep = HesStrategyStepKind.Configuration;
                                device.Mode = MdmDeviceCommunicationMode.Primary;
                                device.ReceivedBytesCount = 2;
                                device.ReceivedPacketsCount = 4;
                                device.Result = MdmDeviceCommunicationResult.PartialSuccess;
                                device.SentBytesCount = 7;
                                device.SentPacketsCount = 0;
                                dataSet.Add(device);
                            }

                            service.CreateForDataSet(dataSet, new TrnDataItemOutcomeSettings() { });
                        }
                    });
                    tasks.Add(t);
                }

                Task.WaitAll(tasks.ToArray(), cancellationToken);
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Fact(Skip = "For debug use only")]
        public void DeviceCommunicationSessionStatisticsServiceTest_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    var result = service.SearchExtendedForApi(new DeviceCommunicationSessionStatisticsV1Constraints() { }, new DeviceCommunicationSessionStatisticsExtendedV1Filters() { DeviceService = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Gas), Mode = new TrnEnumArrayFilter<MdmDeviceCommunicationMode>(MdmDeviceCommunicationMode.Async) }, new WebApi.Query.V1.TrnSearchSettingsV1());
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact]
        public void DeviceCommunicationSessionStatisticsServiceTest_EnqueueUpdateLoadSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_PLG", "M_COMDT");

                        string testCompanyId = uow.Context.User.CompanyIdItems.FirstOrDefault();
                        SINFOKEY testCompanyKey = SINFOKEY.FromId<SINFOKEY>(testCompanyId, TestContext.Encryptor);

                        Assert.NotNull(testCompanyId);

                        // First Hes Plugin
                        Abstractions.V1.HesPlugin.HesPluginV1 hesPlugin1 = new Abstractions.V1.HesPlugin.HesPluginV1()
                        {
                            Description = "Sample HES Description",
                            Kind = MdmHesPluginKind.Terranova.Wrap(TestContext),
                            SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None.Wrap(TestContext),
                            PrimaryAddress = "HesMocked" // http://172.31.60.70/SACService/"
                        };
                        Abstractions.V1.HesPlugin.InternalHesPluginV1 internalHesPlugin1 = new Abstractions.V1.HesPlugin.InternalHesPluginV1(testCompanyId, hesPlugin1, true);
                        Abstractions.V1.HesPlugin.InternalHesPluginV1 createdPlugin1 = repoPlugin.Create(internalHesPlugin1);

                        var clientWebRequest1 = new DeviceCommunicationTestRequestV1()
                        {
                            CompanyId = testCompanyId,
                            HesPluginId = createdPlugin1.Id,
                            HesProtocolCode = "ISKRA_IEC62056",
                            RemoteReadingId = "12345678",
                            Mode = MdmOutboundCallCommunicationMode.GPRS.Wrap(TestContext),
                            DeviceNetworkAddress = "192.168.0.111:2222",
                            DevicePhoneNumber = null,
                            DeviceSecurityKey = "xyz",
                            ApplyDeviceClockSynchronizationStrategy = true
                        };

                        DeviceCommunicationSessionStatisticsTestV1Constraints constraintsTamm = new()
                        {
                            Service = MdmServiceKind.Electric,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        var reqResult1 = service.EnqueueForApi(constraintsTamm, clientWebRequest1);
                        // check that the M_COMDT record was created
                        string idCommTest1 = reqResult1?.Data?.Id;
                        M_COMDTKEY mcomdtEnqueued1Key = M_COMDTKEY.FromId<M_COMDTKEY>(idCommTest1, TestContext.Encryptor);
                        Assert.NotNull(idCommTest1);

                        // Second Hes Plugin
                        Abstractions.V1.HesPlugin.HesPluginV1 hesPlugin2 = new Abstractions.V1.HesPlugin.HesPluginV1()
                        {
                            Description = "Sample HES Description 2",
                            Kind = MdmHesPluginKind.Terranova.Wrap(TestContext),
                            SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None.Wrap(TestContext),
                            PrimaryAddress = "HesMocked" // "http://172.31.60.70/SACService/"
                        };
                        Abstractions.V1.HesPlugin.InternalHesPluginV1 internalHesPlugin2 = new Abstractions.V1.HesPlugin.InternalHesPluginV1(testCompanyId, hesPlugin2, false);
                        Abstractions.V1.HesPlugin.InternalHesPluginV1 createdPlugin2 = repoPlugin.Create(internalHesPlugin2);

                        var clientMobileRequest2 = new DeviceCommunicationTestRequestV1()
                        {
                            CompanyId = testCompanyId,
                            HesPluginId = createdPlugin2.Id,
                            HesProtocolCode = "ISKRA_IEC62056",
                            RemoteReadingId = "87654321",
                            Mode = MdmOutboundCallCommunicationMode.GSM.Wrap(TestContext),
                            DeviceNetworkAddress = null,
                            DevicePhoneNumber = "0564121212",
                            DeviceSecurityKey = "123",
                            ApplyDeviceClockSynchronizationStrategy = false
                        };

                        DeviceCommunicationSessionStatisticsTestV1Constraints constraintsMobile = new()
                        {
                            Service = MdmServiceKind.Electric,
                            Source = MdmDeviceCommunicationTestSource.Mobile
                        };
                        var reqResult2 = service.EnqueueForApi(constraintsMobile, clientMobileRequest2);
                        // check that the M_COMDT record was created
                        string idCommTest2 = reqResult2?.Data?.Id;
                        M_COMDTKEY mcomdtEnqueued2Key = M_COMDTKEY.FromId<M_COMDTKEY>(idCommTest2, TestContext.Encryptor);
                        Assert.NotNull(idCommTest2);


                        var clientMobileRequest3 = new DeviceCommunicationTestRequestV1()
                        {
                            CompanyId = testCompanyId,
                            HesPluginId = createdPlugin2.Id,
                            HesProtocolCode = "ISKRA_IEC62056",
                            RemoteReadingId = "99999",
                            Mode = MdmOutboundCallCommunicationMode.AccessServer.Wrap(TestContext),
                            DeviceNetworkAddress = null,
                            DevicePhoneNumber = "423423523",
                            DeviceSecurityKey = "123",
                            ApplyDeviceClockSynchronizationStrategy = false
                        };
                        var reqResult3 = service.EnqueueForApi(constraintsMobile, clientMobileRequest3);
                        // check that the M_COMDT record was created
                        string idCommTest3 = reqResult3?.Data?.Id;
                        M_COMDTKEY mcomdtEnqueued3Key = M_COMDTKEY.FromId<M_COMDTKEY>(idCommTest3, TestContext.Encryptor);
                        Assert.NotNull(idCommTest3);


                        // Request the status of the Tests

                        TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();
                        var mcomdDtResponse1 = service.LoadForApi(constraintsTamm, idCommTest1, settings);
                        DeviceCommunicationTestV1 mcomdt1 = mcomdDtResponse1.Data.ConvertTo<DeviceCommunicationTestV1>();
                        Assert.NotNull(mcomdt1);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Pending, mcomdt1.Status.Value);
                        Assert.Equal(MdmDeviceCommunicationTestSource.TammMDM, mcomdt1.Source.Value);
                        Assert.Equal(createdPlugin1.Id, mcomdt1.HesPlugin.Id);
                        Assert.Equal(createdPlugin1.CompanyId, mcomdt1.Company.Id);
                        Assert.Equal(clientWebRequest1.RemoteReadingId, mcomdt1.RemoteReadingId);
                        Assert.Equal(clientWebRequest1.DeviceNetworkAddress, mcomdt1.DeviceContactAddress);
                        Assert.Null(mcomdt1.EndDate);

                        var mcomdDtResponse2 = service.LoadForApi(constraintsMobile, idCommTest2, settings);
                        DeviceCommunicationTestV1 mcomdt2 = mcomdDtResponse2.Data.ConvertTo<DeviceCommunicationTestV1>();
                        Assert.NotNull(mcomdt2);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Pending, mcomdt2.Status.Value);
                        Assert.Equal(MdmDeviceCommunicationTestSource.Mobile, mcomdt2.Source.Value);
                        Assert.Equal(createdPlugin2.Id, mcomdt2.HesPlugin.Id);
                        Assert.Equal(createdPlugin2.CompanyId, mcomdt2.Company.Id);
                        Assert.Equal(clientMobileRequest2.RemoteReadingId, mcomdt2.RemoteReadingId);
                        Assert.Equal(clientMobileRequest2.DevicePhoneNumber, mcomdt2.DeviceContactAddress);
                        Assert.Null(mcomdt2.EndDate);

                        var mcomdDtResponse3 = service.LoadForApi(constraintsMobile, idCommTest3, settings);
                        DeviceCommunicationTestV1 mcomdt3 = mcomdDtResponse3.Data.ConvertTo<DeviceCommunicationTestV1>();
                        Assert.NotNull(mcomdt3);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Pending, mcomdt3.Status.Value);
                        Assert.Equal(MdmDeviceCommunicationTestSource.Mobile, mcomdt3.Source.Value);
                        Assert.Equal(createdPlugin2.Id, mcomdt3.HesPlugin.Id);
                        Assert.Equal(createdPlugin2.CompanyId, mcomdt3.Company.Id);
                        Assert.Equal(clientMobileRequest3.RemoteReadingId, mcomdt3.RemoteReadingId);
                        Assert.Equal(clientMobileRequest3.DevicePhoneNumber, mcomdt3.DeviceContactAddress);
                        Assert.Null(mcomdt3.EndDate);

                        // Simulate the messages from HES with test results

                        // first device
                        List<DeviceCommunicationSessionStatisticsRawDataV1> hesRequest = new List<DeviceCommunicationSessionStatisticsRawDataV1>();
                        var rawData1 = new DeviceCommunicationSessionStatisticsRawDataV1()
                        {
                            Source = "12345678",
                            Date = DateTime.Now,
                            Result = MdmDeviceCommunicationResult.Failed,
                            FailReason = MdmDeviceCommunicationFailReason.HostNotResponding,
                            Mode = MdmDeviceCommunicationMode.Primary,
                            ReceivedPacketsCount = 12,
                            SentPacketsCount = 13,
                            ReceivedBytesCount = 14,
                            SentBytesCount = 15,
                            DurationSecs = 16,
                            LastHesStrategyStep = HesStrategyStepKind.Traces,
                            CommandExternalId = mcomdt1.CommandExternalId
                        };
                        hesRequest.Add(rawData1);
                        var testEndRequestResult = service.CreateForDataSet(hesRequest, new TrnDataItemOutcomeSettings());

                        mcomdDtResponse1 = service.LoadForApi(constraintsTamm, idCommTest1, settings);
                        mcomdt1 = mcomdDtResponse1.Data.ConvertTo<DeviceCommunicationTestV1>();
                        Assert.NotNull(mcomdt1);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Failed, mcomdt1.Status.Value);
                        Assert.Equal(MdmDeviceCommunicationFailReason.HostNotResponding, mcomdt1.DeviceCommunicationInfo.FailReason.Value);
                        Assert.Equal(MdmDeviceCommunicationMode.Primary, mcomdt1.DeviceCommunicationInfo.Mode.Value);
                        Assert.Equal(12, mcomdt1.DeviceCommunicationInfo.ReceivedPacketsCount);
                        Assert.Equal(13, mcomdt1.DeviceCommunicationInfo.SentPacketsCount);
                        Assert.Equal(14, mcomdt1.DeviceCommunicationInfo.ReceivedBytesCount);
                        Assert.Equal(15, mcomdt1.DeviceCommunicationInfo.SentBytesCount);
                        Assert.Equal(16, mcomdt1.DeviceCommunicationInfo.DurationSecs);
                        Assert.Equal(HesStrategyStepKind.Traces, mcomdt1.DeviceCommunicationInfo.LastHesStrategyStep.Value);
                        Assert.Equal(MdmDeviceCommunicationTestSource.TammMDM, mcomdt1.Source.Value);
                        Assert.Equal(createdPlugin1.Id, mcomdt1.HesPlugin.Id);
                        Assert.Equal(createdPlugin1.CompanyId, mcomdt1.Company.Id);
                        Assert.Equal(clientWebRequest1.RemoteReadingId, mcomdt1.RemoteReadingId);
                        Assert.Equal(clientWebRequest1.DeviceNetworkAddress, mcomdt1.DeviceContactAddress);
                        Assert.NotNull(mcomdt1.EndDate);

                        // second device
                        hesRequest.Clear();
                        var rawData2 = new DeviceCommunicationSessionStatisticsRawDataV1()
                        {
                            Source = "87654321",
                            Date = DateTime.Now,
                            Result = MdmDeviceCommunicationResult.Success,
                            Mode = MdmDeviceCommunicationMode.Primary,
                            ReceivedPacketsCount = 21,
                            SentPacketsCount = 22,
                            ReceivedBytesCount = 23,
                            SentBytesCount = 24,
                            DurationSecs = 25,
                            LastHesStrategyStep = HesStrategyStepKind.Configuration,
                            CommandExternalId = mcomdt2.CommandExternalId
                        };
                        hesRequest.Add(rawData2);
                        testEndRequestResult = service.CreateForDataSet(hesRequest, new TrnDataItemOutcomeSettings());

                        mcomdDtResponse2 = service.LoadForApi(constraintsMobile, idCommTest2, settings);
                        mcomdt2 = mcomdDtResponse2.Data.ConvertTo<DeviceCommunicationTestV1>();
                        Assert.NotNull(mcomdt2);
                        M_COMDTKEY mcomdtKey = M_COMDTKEY.FromId<M_COMDTKEY>(mcomdt2.Id, TestContext.Encryptor);
                        Assert.Equal(mcomdtEnqueued2Key.IDN, mcomdtKey.IDN);
                        Assert.Equal(mcomdtEnqueued2Key.KCOMDT, mcomdtKey.KCOMDT);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Completed, mcomdt2.Status.Value);
                        Assert.Equal(MdmDeviceCommunicationMode.Primary, mcomdt2.DeviceCommunicationInfo.Mode.Value);
                        Assert.Equal(21, mcomdt2.DeviceCommunicationInfo.ReceivedPacketsCount);
                        Assert.Equal(22, mcomdt2.DeviceCommunicationInfo.SentPacketsCount);
                        Assert.Equal(23, mcomdt2.DeviceCommunicationInfo.ReceivedBytesCount);
                        Assert.Equal(24, mcomdt2.DeviceCommunicationInfo.SentBytesCount);
                        Assert.Equal(25, mcomdt2.DeviceCommunicationInfo.DurationSecs);
                        Assert.Equal(HesStrategyStepKind.Configuration, mcomdt2.DeviceCommunicationInfo.LastHesStrategyStep.Value);
                        Assert.Equal(MdmDeviceCommunicationTestSource.Mobile, mcomdt2.Source.Value);
                        Assert.Equal(createdPlugin2.Id, mcomdt2.HesPlugin.Id);
                        Assert.Equal(createdPlugin2.CompanyId, mcomdt2.Company.Id);
                        Assert.Equal(clientMobileRequest2.RemoteReadingId, mcomdt2.RemoteReadingId);
                        Assert.Equal(clientMobileRequest2.DevicePhoneNumber, mcomdt2.DeviceContactAddress);
                        Assert.NotNull(mcomdt2.EndDate);


                        mcomdDtResponse3 = service.LoadForApi(constraintsMobile, idCommTest3, settings);
                        mcomdt3 = mcomdDtResponse3.Data.ConvertTo<DeviceCommunicationTestV1>();
                        Assert.NotNull(mcomdt3);
                        M_COMDTKEY mcomdt3Key = M_COMDTKEY.FromId<M_COMDTKEY>(mcomdt3.Id, TestContext.Encryptor);
                        Assert.Equal(mcomdtEnqueued3Key.IDN, mcomdt3Key.IDN);
                        Assert.Equal(mcomdtEnqueued3Key.KCOMDT, mcomdt3Key.KCOMDT);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Pending, mcomdt3.Status.Value);
                        Assert.Equal(MdmDeviceCommunicationTestSource.Mobile, mcomdt3.Source.Value);
                        Assert.Equal(createdPlugin2.Id, mcomdt3.HesPlugin.Id);
                        Assert.Equal(createdPlugin2.CompanyId, mcomdt3.Company.Id);
                        Assert.Equal(clientMobileRequest3.RemoteReadingId, mcomdt3.RemoteReadingId);
                        Assert.Equal(clientMobileRequest3.DevicePhoneNumber, mcomdt3.DeviceContactAddress);
                        Assert.Null(mcomdt3.EndDate);


                        // search
                        DeviceCommunicationSessionStatisticsTestV1Constraints constraintsTestTamm = new()
                        {
                            Service = MdmServiceKind.Electric,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        var filters = new DeviceCommunicationTestV1Filters();
                        filters.DeviceCommunicationInfoFailReason = new TrnEnumArrayFilter<MdmDeviceCommunicationFailReason>(MdmDeviceCommunicationFailReason.HostNotResponding);
                        var searchResult = service.SearchForApi(constraintsTestTamm, filters, settings);
                        Assert.NotNull(searchResult);
                        Assert.Single(searchResult?.Data);
                        DeviceCommunicationTestV1 foundDto = searchResult.Data.ElementAt(0).ConvertTo<DeviceCommunicationTestV1>();
                        M_COMDTKEY foundDtoKey = M_COMDTKEY.FromId<M_COMDTKEY>(foundDto.Id, TestContext.Encryptor);
                        Assert.Equal(mcomdtEnqueued1Key.IDN, foundDtoKey.IDN);
                        Assert.Equal(mcomdtEnqueued1Key.KCOMDT, foundDtoKey.KCOMDT);
                        Assert.Equal(createdPlugin1.Id, foundDto.HesPlugin.Id);

                        filters = new DeviceCommunicationTestV1Filters();
                        filters.Source = new TrnEnumArrayFilter<MdmDeviceCommunicationTestSource>(MdmDeviceCommunicationTestSource.TammMDM);
                        searchResult = service.SearchForApi(constraintsTestTamm, filters, settings);
                        Assert.NotNull(searchResult);
                        Assert.Equal(1, searchResult?.Data.Count);
                        foundDto = searchResult.Data.ElementAt(0).ConvertTo<DeviceCommunicationTestV1>();
                        foundDtoKey = M_COMDTKEY.FromId<M_COMDTKEY>(foundDto.Id, TestContext.Encryptor);
                        Assert.Equal(mcomdtEnqueued1Key.IDN, foundDtoKey.IDN);
                        Assert.Equal(mcomdtEnqueued1Key.KCOMDT, foundDtoKey.KCOMDT);
                        Assert.Equal(createdPlugin1.Id, foundDto.HesPlugin.Id);


                        filters = new DeviceCommunicationTestV1Filters();
                        filters.Source = new TrnEnumArrayFilter<MdmDeviceCommunicationTestSource>(MdmDeviceCommunicationTestSource.Mobile);
                        searchResult = service.SearchForApi(constraintsTestTamm, filters, settings);
                        Assert.NotNull(searchResult);
                        Assert.Equal(2, searchResult?.Data.Count);
                        var foundDto2 = searchResult.Data.ElementAt(0).ConvertTo<DeviceCommunicationTestV1>();
                        var foundDto2Key = M_COMDTKEY.FromId<M_COMDTKEY>(foundDto2.Id, TestContext.Encryptor);
                        Assert.Equal(mcomdtEnqueued2Key.IDN, foundDto2Key.IDN);
                        Assert.Equal(mcomdtEnqueued2Key.KCOMDT, foundDto2Key.KCOMDT);
                        Assert.Equal(createdPlugin2.Id, foundDto2.HesPlugin.Id);

                        var foundDto3 = searchResult.Data.ElementAt(1).ConvertTo<DeviceCommunicationTestV1>();
                        var foundDto3Key = M_COMDTKEY.FromId<M_COMDTKEY>(foundDto3.Id, TestContext.Encryptor);
                        Assert.Equal(mcomdtEnqueued3Key.IDN, foundDto3Key.IDN);
                        Assert.Equal(mcomdtEnqueued3Key.KCOMDT, foundDto3Key.KCOMDT);
                        Assert.Equal(createdPlugin2.Id, foundDto3.HesPlugin.Id);

                        // only EE should support communication tests
                        var notAllowedConstraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                        {
                            Service = MdmServiceKind.Gas,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        Assert.Throws<TrnWrongParameterException>(() => service.EnqueueForApi(notAllowedConstraints, clientWebRequest1));

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #1 - Communication Test not supported for GAS")]
        public void CommunicationFunctionalTest0020_TestCase1()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_PLG", "M_COMDT");

                        string testCompanyId = uow.Context.User.CompanyIdItems.FirstOrDefault();

                        Assert.NotNull(testCompanyId);

                        InternalHesPluginV1 createdPlugin = CreatePlugin(testCompanyId, MdmHesPluginKind.Terranova, repoPlugin);

                        DeviceCommunicationTestRequestV1 clientWebRequest = CreateCommunicationTestRequest(testCompanyId, createdPlugin.Id, MdmOutboundCallCommunicationMode.GPRS, "192.168.0.111:2222", "050123123", false, "xyz", "123456");

                        // only EE should support communication tests
                        var notAllowedConstraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                        {
                            Service = MdmServiceKind.Gas,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        Assert.Throws<TrnWrongParameterException>(() => service.EnqueueForApi(notAllowedConstraints, clientWebRequest));

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #2 - Communication Test not supported by EnelTwoBeat")]
        public void CommunicationFunctionalTest0020_TestCase2()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_PLG", "M_COMDT");

                        string testCompanyId = uow.Context.User.CompanyIdItems.FirstOrDefault();

                        Assert.NotNull(testCompanyId);

                        InternalHesPluginV1 createdPlugin = CreatePlugin(testCompanyId, MdmHesPluginKind.EnelTwoBeat, repoPlugin);

                        var clientWebRequest = CreateCommunicationTestRequest(testCompanyId, createdPlugin.Id, MdmOutboundCallCommunicationMode.GPRS, "192.168.1.1:4001", "3331041222", false, null, "123456");

                        // only EE should support communication tests
                        var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                        {
                            Service = MdmServiceKind.Electric,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        Assert.Throws<NotImplementedException>(() => service.EnqueueForApi(constraints, clientWebRequest));

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #3 - Communication Test failed due to missing network address")]
        public void CommunicationFunctionalTest0020_TestCase3()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_PLG", "M_COMDT");

                        string testCompanyId = uow.Context.User.CompanyIdItems.FirstOrDefault();

                        Assert.NotNull(testCompanyId);

                        InternalHesPluginV1 createdPlugin = CreatePlugin(testCompanyId, MdmHesPluginKind.Terranova, repoPlugin);

                        var clientWebRequest = CreateCommunicationTestRequest(testCompanyId, createdPlugin.Id, MdmOutboundCallCommunicationMode.GPRS, null, "3331041222", false, null, "123456");

                        // only EE should support communication tests
                        var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                        {
                            Service = MdmServiceKind.Electric,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        TrnMissingParameterException exc = Assert.Throws<TrnMissingParameterException>(() => service.EnqueueForApi(constraints, clientWebRequest));
                        Assert.NotNull(exc);
                        Assert.Contains(exc.Properties, prop => prop.Key == MdmProperty.DeviceNetworkAddress);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #4 - Communication Test failed due to missing phone number")]
        public void CommunicationFunctionalTest0020_TestCase4()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_PLG", "M_COMDT");

                        string testCompanyId = uow.Context.User.CompanyIdItems.FirstOrDefault();

                        Assert.NotNull(testCompanyId);

                        InternalHesPluginV1 createdPlugin = CreatePlugin(testCompanyId, MdmHesPluginKind.Terranova, repoPlugin);

                        var clientWebRequest = CreateCommunicationTestRequest(testCompanyId, createdPlugin.Id, MdmOutboundCallCommunicationMode.GSM, "192.168.1.1:4001", null, false, null, "123456");

                        // only EE should support communication tests
                        var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                        {
                            Service = MdmServiceKind.Electric,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        TrnMissingParameterException exc = Assert.Throws<TrnMissingParameterException>(() => service.EnqueueForApi(constraints, clientWebRequest));
                        Assert.NotNull(exc);
                        Assert.Contains(exc.Properties, prop => prop.Key == MdmProperty.DevicePhoneNumber);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #5 - Communication Test completed after Hes success")]
        public void CommunicationFunctionalTest0020_TestCase5()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        ExecuteEndToEndCommunicationTestParameters testParams = new ExecuteEndToEndCommunicationTestParameters()
                        {
                            UnitOfWork = uow,
                            RepoPlugin = repoPlugin,
                            Service = service,
                            Mode = MdmOutboundCallCommunicationMode.GSM,
                            DeviceSecurityKey = null,
                            ApplyClockSync = false,
                            Destination = "3331041222",
                            HesResult = MdmDeviceCommunicationResult.Success,
                            ExpectedStatus = MdmDeviceCommunicationTestStatus.Completed,
                            PhysicalAddress = "123456",
                        };
                        ExecuteEndToEndCommunicationTest(testParams);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #6 - Communication Test completed after Hes partial success")]
        public void CommunicationFunctionalTest0020_TestCase6()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        ExecuteEndToEndCommunicationTestParameters testParams = new ExecuteEndToEndCommunicationTestParameters()
                        {
                            UnitOfWork = uow,
                            RepoPlugin = repoPlugin,
                            Service = service,
                            Mode = MdmOutboundCallCommunicationMode.GPRS,
                            DeviceSecurityKey = "password",
                            ApplyClockSync = true,
                            Destination = "192.168.1.1:4001",
                            HesResult = MdmDeviceCommunicationResult.PartialSuccess,
                            ExpectedStatus = MdmDeviceCommunicationTestStatus.Completed,
                            PhysicalAddress = "123456",
                        };
                        ExecuteEndToEndCommunicationTest(testParams);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #7 - Communication Test failed after Hes failure")]
        public void CommunicationFunctionalTest0020_TestCase7()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        ExecuteEndToEndCommunicationTestParameters testParams = new ExecuteEndToEndCommunicationTestParameters()
                        {
                            UnitOfWork = uow,
                            RepoPlugin = repoPlugin,
                            Service = service,
                            Mode = MdmOutboundCallCommunicationMode.GPRS,
                            DeviceSecurityKey = null,
                            ApplyClockSync = null,
                            Destination = "192.168.1.1:4001",
                            HesResult = MdmDeviceCommunicationResult.Failed,
                            ExpectedStatus = MdmDeviceCommunicationTestStatus.Failed,
                            PhysicalAddress = "123456",
                        };
                        ExecuteEndToEndCommunicationTest(testParams);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #8 - Communication Test failed due to missing phone number")]
        public void CommunicationFunctionalTest0020_TestCase8()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_PLG", "M_COMDT");

                        string testCompanyId = uow.Context.User.CompanyIdItems.FirstOrDefault();

                        Assert.NotNull(testCompanyId);

                        InternalHesPluginV1 createdPlugin = CreatePlugin(testCompanyId, MdmHesPluginKind.Terranova, repoPlugin);

                        var clientWebRequest = CreateCommunicationTestRequest(testCompanyId, createdPlugin.Id, MdmOutboundCallCommunicationMode.AccessServer, "192.168.1.1:4001", null, false, null, "123456");

                        // only EE should support communication tests
                        var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
                        {
                            Service = MdmServiceKind.Electric,
                            Source = MdmDeviceCommunicationTestSource.TammMDM
                        };
                        TrnMissingParameterException exc = Assert.Throws<TrnMissingParameterException>(() => service.EnqueueForApi(constraints, clientWebRequest));
                        Assert.NotNull(exc);
                        Assert.Contains(exc.Properties, prop => prop.Key == MdmProperty.DevicePhoneNumber);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        [Fact(DisplayName = "0020 -  #9 - Communication Test completed after Hes success")]
        public void CommunicationFunctionalTest0020_TestCase9()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    uow.Transactional(inTransaction =>
                    {
                        ExecuteEndToEndCommunicationTestParameters testParams = new ExecuteEndToEndCommunicationTestParameters()
                        {
                            UnitOfWork = uow,
                            RepoPlugin = repoPlugin,
                            Service = service,
                            Mode = MdmOutboundCallCommunicationMode.AccessServer,
                            DeviceSecurityKey = null,
                            ApplyClockSync = false,
                            Destination = "3331041222",
                            HesResult = MdmDeviceCommunicationResult.Success,
                            ExpectedStatus = MdmDeviceCommunicationTestStatus.Completed,
                            PhysicalAddress = "123456",
                        };
                        ExecuteEndToEndCommunicationTest(testParams);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }


        [Fact]
        public void DeviceCommunicationSessionStatisticsService_ForDashboard()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(TestContext))
            {

                var repository = new DeviceCommunicationPeriodInfoV1DBRepository() { UnitOfWork = uow };
                var repoTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                var repoWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                var repoCommunicationStatistic = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };

                var service = new DeviceCommunicationPeriodV1Service(repository, repoTrigger, repoWarehouse, repoCommunicationStatistic) { UnitOfWork = uow };


                var IDNCript = (new SINFOKEY() { IDN = SampleORM.TestIDN }).GetId(TestContext.Encryptor);
                var searched = service.SearchForDashboard(MdmServiceKind.Electric, IDNCript, new TammDeviceCommunicationDashboardV1Filters()
                {
                    ChartType = new TrnEnumArrayFilter<TammDeviceCommunicationChartType>()
                    {
                        Value = new List<TammDeviceCommunicationChartType>() {
                        TammDeviceCommunicationChartType.All,
                        TammDeviceCommunicationChartType.HesProtocolCode}
                    },
                    Timestamp = DateTime.Now
                },
                             new TrnSearchSettingsV1());

                Assert.NotEmpty(searched);

                foreach (var alarm in searched)
                {
                    Assert.True(alarm.Data.Count > 0);
                }

                IDNCript = (new SINFOKEY() { IDN = "IDFAKE" }).GetId(TestContext.Encryptor);
                searched = service.SearchForDashboard(MdmServiceKind.Electric, IDNCript, new TammDeviceCommunicationDashboardV1Filters()
                {
                    ChartType = new TrnEnumArrayFilter<TammDeviceCommunicationChartType>()
                    {
                        Value = new List<TammDeviceCommunicationChartType>() {
                        TammDeviceCommunicationChartType.HesProtocolCode}
                    },
                    Timestamp = DateTime.Now
                },
                             new TrnSearchSettingsV1());

                Assert.NotEmpty(searched);

                foreach (var alarm in searched)
                {
                    Assert.True(alarm.Data.Count == 0);
                }
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async void DeviceCommunicationSessionStatisticsServiceTest_PendingToFailed(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1Mock();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        uint pendingDaysThreshold;

                        CleanUpDbTables(uow, "M_COMDT");

                        var sinfo = SampleORM.BuildSampleSINFO();
                        SINFODB.Create(sinfo, uow);

                        var now = DateTime.Now;

                        M_COMDT mComdt = SampleORM.BuildSampleM_COMDT("kpl", Guid.NewGuid().ToString(), "2022112511223300");
                        mComdt.FST = MdmDeviceCommunicationTestStatus.Pending;
                        mComdt.UCD = now.AddDays(-2);
                        mComdt = M_COMDTDB.Create(mComdt, uow);
                        var ctest1 = mComdt;

                        mComdt = SampleORM.BuildSampleM_COMDT("kpl", Guid.NewGuid().ToString(), "2022112511223300");
                        mComdt.FST = MdmDeviceCommunicationTestStatus.Failed;
                        mComdt.UCD = now.AddDays(-2);
                        _ = M_COMDTDB.Create(mComdt, uow);
                        var ctest2 = mComdt;

                        mComdt = SampleORM.BuildSampleM_COMDT("kpl", Guid.NewGuid().ToString(), "2022112511223300");
                        mComdt.FST = MdmDeviceCommunicationTestStatus.Completed;
                        mComdt.UCD = now.AddDays(-20);
                        _ = M_COMDTDB.Create(mComdt, uow);
                        var ctest3 = mComdt;

                        mComdt = SampleORM.BuildSampleM_COMDT("kpl", Guid.NewGuid().ToString(), "2022112511223300");
                        mComdt.FST = MdmDeviceCommunicationTestStatus.Pending;
                        mComdt.UCD = now.AddDays(-20);
                        _ = M_COMDTDB.Create(mComdt, uow);
                        var ctest4 = mComdt;

                        // Process with threshold = 10 days
                        pendingDaysThreshold = 10;
                        await service.MarkAsFailedPendingCommunicationTestsAsync(1000, 1000, pendingDaysThreshold, cancellationToken);

                        M_COMDTEx mComdtDB;
                        mComdtDB = M_COMDTDB.LoadForExtended(ctest1, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Pending, mComdtDB.FST);
                        mComdtDB = M_COMDTDB.LoadForExtended(ctest2, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Failed, mComdtDB.FST);
                        mComdtDB = M_COMDTDB.LoadForExtended(ctest3, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Completed, mComdtDB.FST);
                        mComdtDB = M_COMDTDB.LoadForExtended(ctest4, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Failed, mComdtDB.FST);

                        // Process with threshold = 1 day
                        pendingDaysThreshold = 1;
                        await service.MarkAsFailedPendingCommunicationTestsAsync(1000, 1000, pendingDaysThreshold, cancellationToken);

                        mComdtDB = M_COMDTDB.LoadForExtended(ctest1, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Failed, mComdtDB.FST);
                        mComdtDB = M_COMDTDB.LoadForExtended(ctest2, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Failed, mComdtDB.FST);
                        mComdtDB = M_COMDTDB.LoadForExtended(ctest3, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Completed, mComdtDB.FST);
                        mComdtDB = M_COMDTDB.LoadForExtended(ctest4, uow);
                        Assert.Equal(MdmDeviceCommunicationTestStatus.Failed, mComdtDB.FST);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        private void ExecuteEndToEndCommunicationTest(ExecuteEndToEndCommunicationTestParameters testParams)
        {
            Func<MdmOutboundCallCommunicationMode, string, string> getNetAddr = (mode, netAddr) => mode == MdmOutboundCallCommunicationMode.GPRS ? netAddr : null;
            Func<MdmOutboundCallCommunicationMode, string, string> getPhone = (mode, phone) => (mode == MdmOutboundCallCommunicationMode.GSM || mode == MdmOutboundCallCommunicationMode.AccessServer) ? phone : null;

            CleanUpDbTables(testParams.UnitOfWork, "M_PLG", "M_COMDT");

            string testCompanyId = testParams.UnitOfWork.Context.User.CompanyIdItems.FirstOrDefault();

            Assert.NotNull(testCompanyId);

            InternalHesPluginV1 createdPlugin = CreatePlugin(testCompanyId, MdmHesPluginKind.Terranova, testParams.RepoPlugin);

            var clientWebRequest = CreateCommunicationTestRequest(testCompanyId, createdPlugin.Id, testParams.Mode, getNetAddr(testParams.Mode, testParams.Destination), getPhone(testParams.Mode, testParams.Destination), false, null, testParams.PhysicalAddress);

            var constraints = new DeviceCommunicationSessionStatisticsTestV1Constraints()
            {
                Service = MdmServiceKind.Electric,
                Source = MdmDeviceCommunicationTestSource.TammMDM
            };
            var reqResult = testParams.Service.EnqueueForApi(constraints, clientWebRequest);
            // check that the M_COMDT record was created
            string idCommTest = reqResult?.Data?.Id;
            M_COMDTKEY mcomdtEnqueuedKey = TrnModelKey.FromId<M_COMDTKEY>(idCommTest, TestContext.Encryptor);
            Assert.NotNull(idCommTest);

            // Request the status of the Test
            TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();
            var mcomdDtResponse = testParams.Service.LoadForApi(constraints, idCommTest, settings);
            DeviceCommunicationTestV1 mcomdt = mcomdDtResponse.Data.ConvertTo<DeviceCommunicationTestV1>();
            Assert.NotNull(mcomdt);
            Assert.Equal(MdmDeviceCommunicationTestStatus.Pending, mcomdt.Status.Value);
            // note: creation date is not nullable, then check that it has a reasonable value
            Assert.True(mcomdt.CreationDate > DateTime.Now.Subtract(new TimeSpan(0, 5, 0)) && mcomdt.CreationDate < DateTime.Now);

            M_COMDTEx mcomdtEx = M_COMDTDB.LoadForExtended(mcomdtEnqueuedKey, testParams.UnitOfWork);
            Assert.StartsWith(mcomdtEx.UCS, testParams.UnitOfWork.Context.User.OperatorDescription);

            CheckMessageToHes(testParams.UnitOfWork, clientWebRequest, mcomdtEx);

            // simulate the HES message with the communication test results
            DeviceCommunicationSessionStatisticsRawDataV1 rawData = SendMessageFromHes(testParams.Service, clientWebRequest, mcomdt, testParams.HesResult);

            // request the communication test status and check that it is completed
            var mcomdDtResponse2 = testParams.Service.LoadForApi(constraints, idCommTest, settings);
            var mcomdt2 = mcomdDtResponse2.Data.ConvertTo<DeviceCommunicationTestV1>();
            Assert.NotNull(mcomdt2);
            M_COMDTKEY mcomdtKey = TrnModelKey.FromId<M_COMDTKEY>(mcomdt2.Id, TestContext.Encryptor);
            Assert.Equal(mcomdtEnqueuedKey.IDN, mcomdtKey.IDN);
            Assert.Equal(mcomdtEnqueuedKey.KCOMDT, mcomdtKey.KCOMDT);
            Assert.Equal(testParams.ExpectedStatus, mcomdt2.Status.Value);
            Assert.Equal(MdmDeviceCommunicationMode.Primary, mcomdt2.DeviceCommunicationInfo.Mode.Value);
            if (MdmDeviceCommunicationTestStatus.Completed == testParams.ExpectedStatus)
            {
                Assert.Equal(rawData.ReceivedPacketsCount, (uint)mcomdt2.DeviceCommunicationInfo.ReceivedPacketsCount);
                Assert.Equal(rawData.SentPacketsCount, (uint)mcomdt2.DeviceCommunicationInfo.SentPacketsCount);
                Assert.Equal(rawData.ReceivedBytesCount, (uint)mcomdt2.DeviceCommunicationInfo.ReceivedBytesCount);
                Assert.Equal(rawData.SentBytesCount, (uint)mcomdt2.DeviceCommunicationInfo.SentBytesCount);
                Assert.Equal(rawData.DurationSecs, (uint)mcomdt2.DeviceCommunicationInfo.DurationSecs);
            }
            Assert.Equal(HesStrategyStepKind.Configuration, mcomdt2.DeviceCommunicationInfo.LastHesStrategyStep.Value);
            Assert.Equal(MdmDeviceCommunicationTestSource.TammMDM, mcomdt2.Source.Value);
            Assert.Equal(createdPlugin.Id, mcomdt2.HesPlugin.Id);
            Assert.Equal(createdPlugin.CompanyId, mcomdt2.Company.Id);
            Assert.Equal(clientWebRequest.RemoteReadingId, mcomdt2.RemoteReadingId);
            switch (testParams.Mode)
            {
                case MdmOutboundCallCommunicationMode.GPRS:
                    Assert.Equal(clientWebRequest.DeviceNetworkAddress, mcomdt2.DeviceContactAddress);
                    break;

                case MdmOutboundCallCommunicationMode.GSM:
                    Assert.Equal(clientWebRequest.DevicePhoneNumber, mcomdt2.DeviceContactAddress);
                    break;

                case MdmOutboundCallCommunicationMode.AccessServer:
                    Assert.Equal(clientWebRequest.DevicePhoneNumber, mcomdt2.DeviceContactAddress);
                    break;

            }
            Assert.NotNull(mcomdt2.EndDate);
        }

        private static DeviceCommunicationSessionStatisticsRawDataV1 SendMessageFromHes(DeviceCommunicationSessionStatisticsV1Service service, DeviceCommunicationTestRequestV1 clientWebRequest, DeviceCommunicationTestV1 mcomdt, MdmDeviceCommunicationResult hesResult)
        {
            List<DeviceCommunicationSessionStatisticsRawDataV1> hesRequest = new List<DeviceCommunicationSessionStatisticsRawDataV1>();
            var rawData = new DeviceCommunicationSessionStatisticsRawDataV1()
            {
                Source = clientWebRequest.RemoteReadingId,
                Date = DateTime.Now,
                Result = hesResult,
                Mode = MdmDeviceCommunicationMode.Primary,
                ReceivedPacketsCount = 101,
                SentPacketsCount = 102,
                ReceivedBytesCount = 103,
                SentBytesCount = 104,
                DurationSecs = 105,
                LastHesStrategyStep = HesStrategyStepKind.Configuration,
                CommandExternalId = mcomdt.CommandExternalId
            };
            hesRequest.Add(rawData);
            var testEndRequestResult = service.CreateForDataSet(hesRequest, new TrnDataItemOutcomeSettings());
            Assert.Equal(clientWebRequest.RemoteReadingId, testEndRequestResult.Data[0].DataItem.Source);

            return rawData;
        }

        private static void CheckMessageToHes(MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow, DeviceCommunicationTestRequestV1 clientWebRequest, M_COMDTEx mcomdtEx)
        {
            Assert.NotNull(mcomdtEx.DAT);
            InternalDeviceCommunicationTestRequestInfoV1 requestInfo = mcomdtEx.DAT.DeserializeJson<InternalDeviceCommunicationTestRequestInfoV1>(uow.Context);
            Assert.NotNull(requestInfo?.HesResponse?.RequestRawContent);
            var requestRawContent = requestInfo?.HesResponse?.RequestRawContent?.DeserializeJson<CommandForUnknownDeviceRequest>(uow.Context);
            Assert.NotNull(requestRawContent);
            Assert.Equal(clientWebRequest.RemoteReadingId, requestRawContent.idtlt);
            Assert.Equal("CALL", requestRawContent.param?.Nome);
            var requestRawValue = requestRawContent.param?.Valore;
            string[] vals = requestRawValue.Split(';');
            Assert.NotNull(vals);
            Assert.Equal(9, vals.Length);
            Assert.Equal(clientWebRequest.RemoteReadingId, vals[0]);
            Assert.Equal(clientWebRequest.HesProtocolCode, vals[1]);

            switch (clientWebRequest.Mode)
            {
                case MdmOutboundCallCommunicationMode.GSM:
                    {
                        Assert.Equal("A", vals[2]);
                        Assert.Equal(clientWebRequest.DevicePhoneNumber, vals[3]);
                        Assert.Equal("", vals[4]);
                    }
                    break;

                case MdmOutboundCallCommunicationMode.GPRS:
                    {
                        Assert.Equal("P", vals[2]);
                        Assert.Equal("", vals[3]);
                        Assert.Equal(clientWebRequest.DeviceNetworkAddress, vals[4]);
                    }
                    break;

                case MdmOutboundCallCommunicationMode.AccessServer:
                    {
                        Assert.Equal("S", vals[2]);
                        Assert.Equal(clientWebRequest.DevicePhoneNumber, vals[3]);
                        Assert.Equal("", vals[4]);
                    }
                    break;

            }

            Assert.Equal(clientWebRequest.DeviceSecurityKey ?? "", vals[5]);
            Assert.Equal((clientWebRequest.ApplyDeviceClockSynchronizationStrategy ?? false) ? "X" : "", vals[6]);
            Assert.Equal(clientWebRequest.PhysicalAddress ?? "", vals[7]);
            Assert.Equal("", vals[8]);
        }

        private InternalHesPluginV1 CreatePlugin(string testCompanyId, MdmHesPluginKind pluginKind, HesPluginV1DbRepository repoPlugin)
        {
            var hesPlugin1 = new HesPluginV1()
            {
                Description = "Sample HES Description",
                Kind = pluginKind.Wrap(TestContext),
                SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None.Wrap(TestContext),
                PrimaryAddress = "http://fakeurl.com/SACService/" // http://localhost:8731/SACService/
            };
            var internalHesPlugin1 = new InternalHesPluginV1(testCompanyId, hesPlugin1, true);
            var createdPlugin = repoPlugin.Create(internalHesPlugin1);

            return createdPlugin;
        }

        private DeviceCommunicationTestRequestV1 CreateCommunicationTestRequest(string testCompanyId, string pluginId, MdmOutboundCallCommunicationMode mode, string netAddr, string phone, bool applySync, string pwd, string phyAddr)
        {
            return new DeviceCommunicationTestRequestV1()
            {
                CompanyId = testCompanyId,
                HesPluginId = pluginId,
                HesProtocolCode = "ACTARIS",
                RemoteReadingId = "32132132121",
                Mode = mode.Wrap(TestContext),
                DeviceNetworkAddress = netAddr,
                DevicePhoneNumber = phone,
                DeviceSecurityKey = pwd,
                ApplyDeviceClockSynchronizationStrategy = applySync,
                PhysicalAddress = phyAddr,
            };
        }
    }

    public class ExecuteEndToEndCommunicationTestParameters
    {
        public MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork UnitOfWork;
        public HesPluginV1DbRepository RepoPlugin;
        public DeviceCommunicationSessionStatisticsV1Service Service;
        public MdmOutboundCallCommunicationMode Mode;
        public string DeviceSecurityKey;
        public bool? ApplyClockSync;
        public string Destination;
        public MdmDeviceCommunicationResult HesResult;
        public MdmDeviceCommunicationTestStatus ExpectedStatus;
        public string PhysicalAddress;
    }
}