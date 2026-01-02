using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwVersion;
using Terranova.WebApi.Data;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkSwVersionV1ControllerTest : MdmNonParallelTester
    {

        [Fact]
        public void GetVersion()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                    var controller = new WebFrameworkSwVersionV1Controller(uow).SetupForTest();

                    var result = controller.Version() as TrnWebApiResult<string>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    Assert.Equal(typeof(WebFrameworkSwVersionV1Controller).Assembly.GetName().Version.ToString(), result.Content.Data);
            }
        }

    }
}