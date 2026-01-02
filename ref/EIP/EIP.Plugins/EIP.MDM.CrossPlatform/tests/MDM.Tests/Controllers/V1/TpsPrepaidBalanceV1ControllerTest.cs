using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Tps.Balance;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class TpsPrepaidBalanceV1ControllerTest : MdmNonParallelTester
    {

        [Fact]
        public void TpsPrepaidBalanceV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetPrepaidBalanceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    TpsPrepaidBalanceV1Controller controller = new TpsPrepaidBalanceV1Controller(uow).SetupForTest();

                    var filters = new PrepaidBalanceV1Filters() { SerialNumber = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}