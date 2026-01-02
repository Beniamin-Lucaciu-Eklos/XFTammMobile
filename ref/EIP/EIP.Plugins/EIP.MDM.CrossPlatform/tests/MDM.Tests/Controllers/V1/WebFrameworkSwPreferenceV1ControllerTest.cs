using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.SwPreferences;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkSwPreferenceV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WebFrameworkSwPreferenceV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetSwPreferenceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwPreferenceV1Controller controller = new WebFrameworkSwPreferenceV1Controller(uow).SetupForTest();

                    SwPreferenceV1 sampleItem = SampleDto.BuildSampleSwPreferenceV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwPreferenceV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SwPreferenceV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Id, createdItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkSwPreferenceV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetSwPreferenceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwPreferenceV1Controller controller = new WebFrameworkSwPreferenceV1Controller(uow).SetupForTest();

                    SwPreferenceV1 sampleItem = SampleDto.BuildSampleSwPreferenceV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwPreferenceV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(sampleItem.Id, settings) as TrnWebApiResult<SwPreferenceV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SwPreferenceV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkSwPreferenceV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSwPreferenceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwPreferenceV1Controller controller = new WebFrameworkSwPreferenceV1Controller(uow).SetupForTest();

                    SwPreferenceV1 sampleItem = SampleDto.BuildSampleSwPreferenceV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwPreferenceV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new SwPreferenceV1Filters() { Id = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WebFrameworkSwPreferenceV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetSwPreferenceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwPreferenceV1Controller controller = new WebFrameworkSwPreferenceV1Controller(uow).SetupForTest();

                    SwPreferenceV1 sampleItem = SampleDto.BuildSampleSwPreferenceV1(uow.Context);

                    var result = controller.Create(sampleItem) as TrnWebApiResult<SwPreferenceV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.Key = "UPD";

                    result = controller.Update(sampleItem) as TrnWebApiResult<SwPreferenceV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}