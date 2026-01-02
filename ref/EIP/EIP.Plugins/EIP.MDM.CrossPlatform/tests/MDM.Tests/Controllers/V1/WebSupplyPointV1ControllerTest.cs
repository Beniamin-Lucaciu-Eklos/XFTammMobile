using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.SupplyPoints;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebSupplyPointV1ControllerTest : MdmNonParallelTester
    {
        MdmServiceKind defaultService = MdmServiceKind.Gas;

        [Fact(Skip = "For debug use only!")]
        public void WebSupplyPointV1ControllerTest_Search()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointV1UnitOfWork(TestContext))
            {
                WebSupplyPointV1Controller controller = new WebSupplyPointV1Controller(uow).SetupForTest();

                SupplyPointV1Filters filters = new SupplyPointV1Filters() { Code = new TrnStringArrayFilter("11889000002065") { Mode = TrnFilterMode.Like }, MeterInstallationDate = new TrnDateTimeFilter(DateTime.Now) { Mode = TrnFilterMode.LesserOrEqual }, CompanyId = new TrnStringArrayFilter("fUl2QBE-MAkqICkkNQ") };
                TrnSearchSettingsV1 settings = new TrnSearchSettingsV1() { MaxItems = 1000 };

                var result = controller.SearchForExtended(MdmServiceKind.Gas, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointV1Controller controller = new WebSupplyPointV1Controller(uow).SetupForTest();

                    SupplyPointV1 sampleItem = SampleDto.BuildSampleSupplyPointV1(defaultService, uow.Context);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SupplyPointV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Code, createdItem.Code);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointV1Controller controller = new WebSupplyPointV1Controller(uow).SetupForTest();

                    SupplyPointV1 sampleItem = SampleDto.BuildSampleSupplyPointV1(defaultService, uow.Context);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(defaultService, sampleItem.Id, settings) as TrnWebApiResult<SupplyPointV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SupplyPointV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointV1Controller controller = new WebSupplyPointV1Controller(uow).SetupForTest();

                    SupplyPointV1 sampleItem = SampleDto.BuildSampleSupplyPointV1(defaultService, uow.Context);

                    var result = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.Code = "Code description";

                    result = controller.Update(defaultService, sampleItem) as TrnWebApiResult<SupplyPointV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointV1Controller controller = new WebSupplyPointV1Controller(uow).SetupForTest();

                    SupplyPointV1 sampleItem = SampleDto.BuildSampleSupplyPointV1(defaultService, uow.Context);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                    SupplyPointV1 createdItem = resultCreate.Content.Data;

                    var deleteResult = controller.Delete(defaultService, createdItem.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }

}
