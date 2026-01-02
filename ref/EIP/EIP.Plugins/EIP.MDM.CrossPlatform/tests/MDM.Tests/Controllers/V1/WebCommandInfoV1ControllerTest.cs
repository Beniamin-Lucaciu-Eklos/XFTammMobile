using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Commands;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebCommandInfoV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "TODO DAN:Create the entity before trying to load it (passing the created Id (not MDMProperty.XXX)")]
        public void WebCommandInfoV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebCommandInfoV1Controller(uow).SetupForTest();

                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    var result = controller.Load(MdmProperty.WorkOrderId, MdmProperty.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;

                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCommandInfoV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebCommandInfoV1Controller(uow).SetupForTest();

                    var filters = new CommandV1Filters();

                    var settings = new TrnSearchSettingsV1();

                    var result = controller.Search(MdmProperty.WorkOrderId, filters, settings) as TrnWebApiResult<CommandInfoV1>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }


    }
}