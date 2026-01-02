using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.CurrentDeviceData;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebCurrentDeviceDataV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "TODO DAN")]
        public void WebCurrentDeviceDataV1Controller_LoadForExtended()
        {
            using (var uow = DependencyResolverV1.GetCurrentDeviceDataV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebCurrentDeviceDataV1Controller(uow).SetupForTest();

                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    var result = controller.LoadForExtended(MdmServiceKind.Electric, uow.Id, settings) as TrnWebApiResult<DeviceDataExtendedV1>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;

                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCurrentDeviceDataV1Controller_SearchForExtended()
        {
            using (var uow = DependencyResolverV1.GetCurrentDeviceDataV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebCurrentDeviceDataV1Controller(uow).SetupForTest();

                    var filters = new CurrentDeviceDataV1Filters();

                    var settings = new TrnSearchSettingsV1();

                    var result = controller.SearchForExtended(MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<DeviceDataExtendedV1>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }


    }
}