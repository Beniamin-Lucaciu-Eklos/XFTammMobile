using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.SwControlSettings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkControlSettingV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkControlSettingV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetSwControlSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkControlSettingV1Controller controller = new WebFrameworkControlSettingV1Controller(uow).SetupForTest();

                    SwControlSettingV1 sampleItem = SampleDto.BuildSampleSwControlSettingV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SwControlSettingV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Id, createdItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkControlSettingV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetSwControlSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkControlSettingV1Controller controller = new WebFrameworkControlSettingV1Controller(uow).SetupForTest();

                    SwControlSettingV1 sampleItem = SampleDto.BuildSampleSwControlSettingV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(sampleItem.Id, settings) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SwControlSettingV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void WebFrameworkControlSettingV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSwControlSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkControlSettingV1Controller controller = new WebFrameworkControlSettingV1Controller(uow).SetupForTest();

                    SwControlSettingV1 sampleItem = SampleDto.BuildSampleSwControlSettingV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new SwControlSettingV1Filters() { ControlId = new TrnStringArrayFilter(new string[] { SampleORM.SampleKey3Digit }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.ControlId);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkControlSettingV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetSwControlSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkControlSettingV1Controller controller = new WebFrameworkControlSettingV1Controller(uow).SetupForTest();

                    SwControlSettingV1 sampleItem = SampleDto.BuildSampleSwControlSettingV1(uow.Context);

                    var result = controller.Create(sampleItem) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.ElementId = "UPD";

                    result = controller.Update(sampleItem) as TrnWebApiResult<SwControlSettingV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkControlSettingV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetSwControlSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkControlSettingV1Controller controller = new WebFrameworkControlSettingV1Controller(uow).SetupForTest();

                    SwControlSettingV1 sampleItem = SampleDto.BuildSampleSwControlSettingV1(uow.Context);

                    var result = controller.Create(sampleItem) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    var deleteResult = controller.Delete(sampleItem.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}