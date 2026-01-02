using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WorkOrders;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebWorkOrderV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only, authorized Idn list not contains Sample IDN! To be fixed!")]
        public void WebWorkOrderController_Enqueue()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var company = SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                    SampleORM.CreateSampleUTEMMUMSE(MdmServiceKind.Electric, uow);

                    WebWorkOrderV1Controller controller = new WebWorkOrderV1Controller(uow).SetupForTest();

                    //Enqueue
                    WebWorkOrderRequestV1 sampleRequest = SampleDto.BuildSampleWorkForceDisconnectionWebWorkOrderRequest(company.Id, null, null, uow.Context.Data.Settings.Dto);

                    var resultCreate = controller.Enqueue(sampleRequest) as TrnWebApiResult<WebWorkOrderV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    WebWorkOrderV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleRequest.ExternalId, createdItem.ExternalId);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
