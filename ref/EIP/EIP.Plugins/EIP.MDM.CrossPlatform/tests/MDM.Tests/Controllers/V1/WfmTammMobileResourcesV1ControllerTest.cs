using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Resources;
using Terranova.WebApi.Data;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WfmTammMobileResourcesV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WfmTammMobileResourcesV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetTammResourceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WfmTammMobileResourceV1Controller controller = new WfmTammMobileResourceV1Controller(uow).SetupForTest();
                    var result = controller.Search() as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
