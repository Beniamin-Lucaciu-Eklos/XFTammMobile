using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Operators;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WfmTammMobileOperatorV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WfmTammMobileOperatorV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetOperatorV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WFMKEY key = new WFMKEY { IDH = SampleORM.SampleIDH, IDN = SampleORM.SampleIDN };

                    WfmTammMobileOperatorV1Controller controller = new WfmTammMobileOperatorV1Controller(uow).SetupForTest();
                    var result = controller.Search(key.GetId()) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
