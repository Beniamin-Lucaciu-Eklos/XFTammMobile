using Moq;
using Moq.Protected;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualServices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.VirtualServiceConfiguration;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class GenericTestsVirtualServiceTester : MdmNonParallelTester
    {
        [Fact]
        public async Task TestSetDefaultConfigurationVirtualServiceAsync()
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetEventTriggerV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var masterfile = new MasterfilesManagementVirtualServiceConfiguration();

                        masterfile.SupplyPointMeterSynchronization_UpdateTresholdInHours = 20000000;
                        masterfile.MasterfileSynchronization = new TaskVirtualServiceConfiguration() { Delay = 20, Enabled = false, MaxItemsPerIteration = null, MaxIterations = null };
                        masterfile.TriggerHesConfiguration = new TaskVirtualServiceConfiguration() { Delay = 1, Enabled = false, MaxItemsPerIteration = 1, MaxIterations = 1 };
                        var defaultC = (MasterfilesManagementVirtualServiceConfiguration)masterfile.GetDefault();
                        UtilsService.SetDefaultValue(masterfile, defaultC);

                        Assert.Equal(20000000, masterfile.SupplyPointMeterSynchronization_UpdateTresholdInHours);
                        Assert.Equal(20, masterfile.MasterfileSynchronization.Delay);
                        Assert.Equal(defaultC.MasterfileSynchronization.MaxIterations, masterfile.MasterfileSynchronization.MaxIterations);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestHealthAsync(CancellationToken cancellationToken)
        {
            try
            {
                var prov = new Model.Common.ECDataProvider();
                var log = new TUFramework.Logging.LoggerManager();

                var context = TestContext;
                using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(context))
                using (var uowWarehouse = DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMVSM");

                        try
                        {
                            var mock0 = new Mock<DeviceDiagnosticVirtualService>(prov, log) { CallBase = true };
                            mock0.Protected().Setup<IVirtualServiceLongRunningTask>("BuildVirtualServiceLongRunningTask", ItExpr.IsAny<int>()).Returns((int delay) => new VirtualServiceLongRunningTaskMock(delay, cancellationToken));
                            var VS1 = mock0.Object;
                            VS1.Start();
                            Task.WaitAll(VS1.ShowVirtualServices);
                        }
                        catch (Exception)
                        {
                        }
                        try
                        {
                            var mock2 = new Mock<McdmIntegrationVirtualService>(prov, log) { CallBase = true };
                            mock2.Protected().Setup<IVirtualServiceLongRunningTask>("BuildVirtualServiceLongRunningTask", ItExpr.IsAny<int>()).Returns((int delay) => new VirtualServiceLongRunningTaskMock(delay, cancellationToken));
                            var VS2 = mock2.Object;
                            VS2.Start();
                            VS2.Close();
                        }
                        catch (Exception)
                        {
                        }

                        var health = new HealthVirtualServiceSingleton();
                        var list = health.GetHealths();

                        var configuration = VirtualServiceConfigurationFactory.DefaultMdmServicesHealthCollectorVirtualServiceConfiguration();
                        configuration.MonitoringVirtualService.Enabled = true;

                        var settingsUow = new MdmSettingV1UnitOfWork(uow);
                        var mock = MockUtils.CreateVirtualServiceMock<MdmServicesHealthCollectorVirtualService, MdmServicesHealthCollectorVirtualServiceConfiguration>(settingsUow, configuration, cancellationToken);

                        mock.Setup(x => x.BuildMdmSettingV1UnitOfWork()).Returns(settingsUow);
                        var virtualService = mock.Object;
                        virtualService.Start();

                        Task.WaitAll(virtualService.ShowVirtualServices);

                        var diasgList = uow.MdmSettingV1Service.SearchActiveVirtualServiceConfiguration("DIAGOPVS");
                        var mcdmList = uow.MdmSettingV1Service.SearchActiveVirtualServiceConfiguration("MCDOPEVS");

                        var first = diasgList.First(tt => tt.TaskName == MdmConstants.AllTasksName);
                        Assert.True(first.Status == HealthItemVirtualService.HealthItemStatus.Running);

                        first = mcdmList.First(tt => tt.TaskName == MdmConstants.AllTasksName);
                        Assert.True(first.Status == HealthItemVirtualService.HealthItemStatus.Stopped);

                        inTransaction.Cancel = true;
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}


//public static async Task<Task> getVirtualserviceLongDelayNotWork()
//{
//    // il metodo Task.WhenAll(list.ToArray()); non si mette in attesa
//    return await Task.Factory.StartNew(async () =>
//    {
//        while (true)
//            await Task.Delay(1000).ConfigureAwait(false);
//    }, TaskCreationOptions.LongRunning);
//}

//public static Task getVirtualserviceLongDelayWorkAsync()
//{
//    // il metodo Task.WhenAll(list.ToArray()); funziona e si mette in attesa
//    return (Task.Factory.StartNew(async () =>
//    {
//        while (true)
//            await Task.Delay(1000).ConfigureAwait(false);
//    }, TaskCreationOptions.LongRunning)).Unwrap();
//}
//public static Task getVirtualserviceLongWithoutAwaitAsync()
//{
//    // il metodo Task.WhenAll(list.ToArray()); funziona e si mette in attesa
//    return (Task.Factory.StartNew(() =>
//    {
//        while (true)
//            Task.Delay(1000).ConfigureAwait(false);
//    }, TaskCreationOptions.LongRunning));
//}
//List<Task> list = new List<Task>();
//list.Add(getVirtualserviceLongDelayNotWork());
//list.Add(getVirtualserviceLongDelayNotWork());
////Task.WaitAll(list.ToArray());
//await Task.WhenAll(list.ToArray());


//list = new List<Task>();
//list.Add(getVirtualserviceLongWithoutAwait());
//list.Add(getVirtualserviceLongWithoutAwait());
////Task.WaitAll(list.ToArray());
//await Task.WhenAll(list.ToArray());

//list = new List<Task>();
//list.Add(getVirtualserviceLongDelayWork());
//list.Add(getVirtualserviceLongDelayWork());
////Task.WaitAll(list.ToArray());
//await Task.WhenAll(list.ToArray());