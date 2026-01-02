using System.Collections.Generic;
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
    public class FrameworkSwPreferencesV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void FrameworkSwPreferencesV1Controller_CreateLoad()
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

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SwPreferenceV1 loadedItem = resultLoad.Content.Data.ConvertTo<SwPreferenceV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(createdItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void FrameworkSwPreferencesV1Controller_CreateSearch()
        {
            using (var uow = DependencyResolverV1.GetSwPreferenceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwPreferenceV1Controller controller = new WebFrameworkSwPreferenceV1Controller(uow).SetupForTest();

                    SwPreferenceV1 item = SampleDto.BuildSampleSwPreferenceV1(uow.Context);
                    var resultCreate = controller.Create(item) as TrnWebApiResult<SwPreferenceV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SwPreferenceV1Filters filters = new SwPreferenceV1Filters();
                    filters.Id = new TrnStringArrayFilter(item.Id);

                    var settings = new TrnSearchSettingsV1();

                    var resultSearch = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;

                    var searchedItem = resultSearch.Content.Data.ConvertTo<List<SwPreferenceV1>>();

                    Assert.Equal(searchedItem[0].Id, item.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void FrameworkSwPreferencesV1Controller_CreateUpdate()
        {
            using (var uow = DependencyResolverV1.GetSwPreferenceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwPreferenceV1Controller controller = new WebFrameworkSwPreferenceV1Controller(uow).SetupForTest();

                    SwPreferenceV1 item = SampleDto.BuildSampleSwPreferenceV1(uow.Context);
                    var result = controller.Create(item) as TrnWebApiResult<SwPreferenceV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    item = result.Content.Data;
                    item.Key = "Updated KEY";

                    result = controller.Update(item) as TrnWebApiResult<SwPreferenceV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}