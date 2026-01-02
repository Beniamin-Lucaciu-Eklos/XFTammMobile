using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwProfiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkSwProfileV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkSwProfileV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwProfileV1Controller controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SwProfileV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Description, createdItem.Description);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkSwProfileV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwProfileV1Controller controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(sampleItem.Id, settings) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SwProfileV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkSwProfileV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwProfileV1Controller controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new SwProfileV1Filters() { Id = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkSwProfileV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwProfileV1Controller controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);

                    var result = controller.Create(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.Description = "Updated description";

                    result = controller.Update(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkSwProfileV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwProfileV1Controller controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                    SwProfileV1 createdItem = resultCreate.Content.Data;

                    var deleteResult = controller.Delete(createdItem.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}