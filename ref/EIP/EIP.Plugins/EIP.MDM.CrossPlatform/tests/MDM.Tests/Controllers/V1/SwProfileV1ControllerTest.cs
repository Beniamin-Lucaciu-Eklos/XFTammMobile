using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwProfiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class SwProfileV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void SwProfileV1Controller_CreateLoad()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    using (var uowCompanyProfile = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(uow))
                        SampleDto.CreateSampleCompanyProfile(uowCompanyProfile);

                    WebFrameworkSwProfileV1Controller controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    SwProfileV1 createdItem = resultCreate.Content.Data;

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    SwProfileV1 loadedItem = resultLoad.Content.Data.ConvertTo<SwProfileV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(createdItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwProfileV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    var filters = new SwProfileV1Filters();

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SwProfileV1Controller_CreateUpdate()
        {
            using (var uow = DependencyResolverV1.GetSwProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    using (var uowCompanyProfile = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(uow))
                        SampleDto.CreateSampleCompanyProfile(uowCompanyProfile);

                    WebFrameworkSwProfileV1Controller controller = new WebFrameworkSwProfileV1Controller(uow).SetupForTest();

                    SwProfileV1 sampleItem = SampleDto.BuildSampleSwProfileV1(uow.Context);

                    var result = controller.Create(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem = result.Content.Data;
                    sampleItem.Description = "Updated description";

                    // TODO(Gabriele): don't have XMNU data, fill SwMenuItems just to pass validation
                    sampleItem.SwMenuItems = SampleDto.BuildSampleSwMenuItems(uow.Context).Select(x => (SwMenuItemV1)x)?.ToList();

                    result = controller.Update(sampleItem) as TrnWebApiResult<SwProfileV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SwProfileV1 updatedItem = result.Content.Data;

                    Assert.Equal(sampleItem.Description, updatedItem.Description);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}