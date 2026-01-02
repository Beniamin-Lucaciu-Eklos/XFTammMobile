using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwMenuItems;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class SwMenuItemsV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void SwMenuItemsV1Controller_UserFavorites_CreateLoad()
        {
            using (var uow = DependencyResolverV1.GetSwMenuItemV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwMenuItemV1Controller controller = new WebFrameworkSwMenuItemV1Controller(uow).SetupForTest();

                    SwMenuItemV1 sampleItem = SampleDto.BuildSampleSwMenuItemV1(uow.Context);
                    var resultCreate = controller.CreateForUserFavorites(sampleItem) as TrnWebApiResult<SwMenuItemV1>;

                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                    SwMenuItemV1 createdItem = resultCreate.Content.Data;

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id);

                    var resultSearch = controller.LoadForUserFavorites(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);

                    SwMenuItemV1 loadedItem = resultSearch.Content.Data.ConvertTo<SwMenuItemV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(createdItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwMenuItemsV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSwMenuItemV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebFrameworkSwMenuItemV1Controller(uow).SetupForTest();

                    var filters = new SwMenuItemV1Filters();

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}