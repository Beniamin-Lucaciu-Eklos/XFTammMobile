using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WarehouseMeters;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebWarehouseMeterV1ControllerTest : MdmNonParallelTester
    {
        MdmServiceKind defaultService = MdmServiceKind.Gas;

        [Fact(Skip = "TODO DAN")]
        public void WebWarehouseMeterV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebWarehouseMeterV1Controller controller = new WebWarehouseMeterV1Controller(uow).SetupForTest();

                    WarehouseMeterV1 sampleItem = SampleDto.BuildSampleWarehouseMeterV1(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<WarehouseMeterV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    WarehouseMeterV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Description, createdItem.Description);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebWarehouseMeterV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebWarehouseMeterV1Controller controller = new WebWarehouseMeterV1Controller(uow).SetupForTest();

                    WarehouseMeterV1 sampleItem = SampleDto.BuildSampleWarehouseMeterV1(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<WarehouseMeterV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(defaultService, sampleItem.Id, settings) as TrnWebApiResult<WarehouseMeterV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    WarehouseMeterV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebWarehouseMeterV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebWarehouseMeterV1Controller controller = new WebWarehouseMeterV1Controller(uow).SetupForTest();

                    WarehouseMeterV1 sampleItem = SampleDto.BuildSampleWarehouseMeterV1(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<WarehouseMeterV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new WarehouseMeterV1Filters() { Id = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(defaultService, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebWarehouseMeterV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebWarehouseMeterV1Controller controller = new WebWarehouseMeterV1Controller(uow).SetupForTest();

                    WarehouseMeterV1 sampleItem = SampleDto.BuildSampleWarehouseMeterV1(defaultService, uow);

                    var result = controller.Create(defaultService, sampleItem) as TrnWebApiResult<WarehouseMeterV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.Description = "Updated description";

                    result = controller.Update(defaultService, sampleItem) as TrnWebApiResult<WarehouseMeterV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebWarehouseMeterV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetWarehouseMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebWarehouseMeterV1Controller controller = new WebWarehouseMeterV1Controller(uow).SetupForTest();

                    WarehouseMeterV1 sampleItem = SampleDto.BuildSampleWarehouseMeterV1(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<WarehouseMeterV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                    WarehouseMeterV1 createdItem = resultCreate.Content.Data;

                    var deleteResult = controller.Delete(defaultService, createdItem.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}