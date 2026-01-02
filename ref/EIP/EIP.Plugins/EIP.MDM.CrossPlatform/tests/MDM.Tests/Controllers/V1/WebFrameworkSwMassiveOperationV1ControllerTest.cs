using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwMassiveOperation;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkSwMassiveOperationV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WebFrameworkSwMassiveOperationV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoOperations = new SwMassiveOperationV1DbRepository() { UnitOfWork = uow };

                    var internalOperation = SampleDto.BuildSampleInternalSwMassiveOperation(uow.Context);

                    internalOperation = repoOperations.Create(internalOperation);

                    var controller = new WebFrameworkSwMassiveOperationV1Controller(uow).SetupForTest();

                    var filters = new SwMassiveOperationV1Filters()
                    {
                        Id = new TrnStringArrayFilter(internalOperation.Id)
                    };

                    var settings = new TrnSearchSettingsV1();

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
