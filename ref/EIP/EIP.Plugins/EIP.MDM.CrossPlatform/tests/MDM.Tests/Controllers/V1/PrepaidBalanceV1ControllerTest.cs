using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Tps.Balance;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class PrepaidBalanceV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void PrepaidBalanceV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetPrepaidBalanceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    TpsPrepaidBalanceV1Controller controller = new TpsPrepaidBalanceV1Controller(uow).SetupForTest();

                    PrepaidBalanceV1Filters pre = new PrepaidBalanceV1Filters();
                    var settings = new TrnSearchSettingsV1();
                    var resultSearch = controller.Search(pre, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
                    List<PrepaidBalanceV1> loadedItem = resultSearch.Content.Data.ConvertTo<List<PrepaidBalanceV1>>();
                    Assert.Equal(HttpStatusCode.OK, responseSearch.StatusCode);
                    inTransaction.Cancel = true;
                });
            }
        }
    }
}