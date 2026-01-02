using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class CurrentDeviceDataServiceTest : MdmNonParallelTester
    {
        private ICurrentDeviceDataV1Service BuildCurrentDeviceDataService(CurrentDeviceDataV1UnitOfWork uow)
        {
            var repoDeviceData = new DeviceDataV1DbRepository() { UnitOfWork = uow };

            ICurrentDeviceDataV1Service service = new CurrentDeviceDataV1Service(repoDeviceData) { UnitOfWork = uow };
            return service;
        }

        [Fact(Skip = "For debug use only")]
        public void CurrentDeviceDataServiceTest_SearchForExtended()
        {
            using (var uow = DependencyResolverV1.GetCurrentDeviceDataV1UnitOfWork(TestContext))
            {
                ICurrentDeviceDataV1Service service = BuildCurrentDeviceDataService(uow);

                var outcome = service.SearchForExtended(new CurrentDeviceDataV1Constraints() { Service = MdmServiceKind.Gas }, new CurrentDeviceDataV1Filters(), new TrnSearchSettingsV1());

            }
        }
    }
}