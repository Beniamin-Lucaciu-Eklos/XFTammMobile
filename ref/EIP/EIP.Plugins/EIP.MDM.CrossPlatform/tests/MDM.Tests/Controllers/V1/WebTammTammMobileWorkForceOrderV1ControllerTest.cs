using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.WebApi.Query.V1;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage.TammMobile;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebTammTammMobileWorkForceOrderV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WebTammTammMobileWorkForceOrderV1ControllerTest_WrongUpdate()
        {
            using (var uow = DependencyResolverV1.GetWorkForceOrdersV1UnitOfWork(TestContext))
            {
                CleanUpDbTables(uow, "M_WFO");
                WebTammTammMobileWorkForceOrderV1Controller controller = new WebTammTammMobileWorkForceOrderV1Controller(uow).SetupForTest();

                Func<WorkForceOrderActionRequestV1, Tuple<TrnWebApiResult<WebWorkForceOrderV1>, HttpResponseMessage>> sendRequest = request =>
                {
                    var resultUpdate = controller.Update(request) as TrnWebApiResult<WebWorkForceOrderV1>;
                    HttpResponseMessage responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;

                    return new Tuple<TrnWebApiResult<WebWorkForceOrderV1>, HttpResponseMessage>( resultUpdate, responseUpdate);
                };

                var wrongRequest = new WorkForceOrderActionRequestV1();
                var outcome = sendRequest(wrongRequest);

                Assert.Equal(HttpStatusCode.BadRequest, outcome.Item2.StatusCode);

                wrongRequest.Id = "fakeId";
                wrongRequest.Action = MdmWorkForceOrderActionKind.UpdateStatus;
                wrongRequest.Content = new WorkOrderContentV1
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = new WorkForceOrderUpdateStatusActionContentV1
                    {
                        Status = MdmWorkForceOrderRequestedStatus.Cancel
                    }.SerializeAsJson(uow.Context)
                };

                outcome = sendRequest(wrongRequest);

                Assert.Equal(HttpStatusCode.InternalServerError, outcome.Item2.StatusCode);

                var sinfoKey = TrnModelKey.FromId<SINFOKEY>(uow.Context.User.CompanyIdItems.First(), uow.Encryptor);

                wrongRequest.Id = new M_WFOKEY { IDN = sinfoKey.IDN, KWFO = SampleORM.SampleKey6Numbers }.GetId(uow.Encryptor);

                outcome = sendRequest(wrongRequest);

                Assert.Equal(HttpStatusCode.NotFound, outcome.Item2.StatusCode);
            }
        }

    }
}
