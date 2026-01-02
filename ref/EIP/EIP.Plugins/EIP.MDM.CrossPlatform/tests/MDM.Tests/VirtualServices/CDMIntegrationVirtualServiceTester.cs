using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class CDMIntegrationVirtualServiceTester : MdmNonParallelTester
    {
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestMCDMIntegrationVirtualServiceAsync(CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var configuration = VirtualServiceConfigurationFactory.DefaultCdmIntegrationVirtualServiceConfiguration();
                        configuration.SendQuarterlyHourLoadProfiles.Enabled = true;

                        var loadProfileUnitOfWork = new QuarterHourLoadProfileV1UnitOfWork(uow);

                        var mock = MockUtils.CreateVirtualServiceMock<McdmIntegrationVirtualService, McdmIntegrationVirtualServiceConfiguration>(loadProfileUnitOfWork, configuration, cancellationToken);

                        mock.Setup(x => x.BuildQuarterHourLoadProfileV1UnitOfWork()).Returns(loadProfileUnitOfWork);

                        var virtualService = mock.Object;
                        virtualService.Start();

                        Task.WaitAll(virtualService.ShowVirtualServices);

                        return Task.CompletedTask;
                    });
                }

                using (var uow = DependencyResolverV1.GetSupplyPointDataV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var configuration = VirtualServiceConfigurationFactory.DefaultCdmIntegrationVirtualServiceConfiguration();
                        configuration.SendSupplyPointChange.Enabled = true;

                        var supplyPointDataUnitOfWork = new SupplyPointDataV1UnitOfWork(uow);

                        var mock = MockUtils.CreateVirtualServiceMock<McdmIntegrationVirtualService, McdmIntegrationVirtualServiceConfiguration>(supplyPointDataUnitOfWork, configuration, cancellationToken);

                        mock.Setup(x => x.BuildSupplyPointDataV1UnitOfWork()).Returns(supplyPointDataUnitOfWork);
                        var virtualService = mock.Object;
                        virtualService.Start();

                        Task.WaitAll(virtualService.ShowVirtualServices);

                        return Task.CompletedTask;
                    });
                }

                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(inTransaction =>
                    {
                        var configuration = VirtualServiceConfigurationFactory.DefaultCdmIntegrationVirtualServiceConfiguration();
                        configuration.SendToValidationAndReconstructionModule.Enabled = true;

                        var readingsV1UnitOfWork = new ReadingV1UnitOfWork(uow);

                        var mock = MockUtils.CreateVirtualServiceMock<McdmIntegrationVirtualService, McdmIntegrationVirtualServiceConfiguration>(readingsV1UnitOfWork, configuration, cancellationToken);

                        mock.Setup(x => x.BuildReadingsV1UnitOfWork()).Returns(readingsV1UnitOfWork);
                        var virtualService = mock.Object;
                        virtualService.Start();

                        Task.WaitAll(virtualService.ShowVirtualServices);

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
