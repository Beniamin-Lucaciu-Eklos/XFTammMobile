using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.CompanyProfiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkCompanyProfileV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WebFrameworkCompanyProfileV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkCompanyProfileV1Controller controller = new WebFrameworkCompanyProfileV1Controller(uow).SetupForTest();

                    CompanyProfileV1 sampleItem = SampleDto.BuildSampleCompanyProfileV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CompanyProfileV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    CompanyProfileV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Description, createdItem.Description);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebFrameworkCompanyProfileV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkCompanyProfileV1Controller controller = new WebFrameworkCompanyProfileV1Controller(uow).SetupForTest();

                    CompanyProfileV1 sampleItem = SampleDto.BuildSampleCompanyProfileV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CompanyProfileV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(sampleItem.Id, settings) as TrnWebApiResult<CompanyProfileV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    CompanyProfileV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void WebFrameworkCompanyProfileV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkCompanyProfileV1Controller controller = new WebFrameworkCompanyProfileV1Controller(uow).SetupForTest();

                    CompanyProfileV1 sampleItem = SampleDto.BuildSampleCompanyProfileV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CompanyProfileV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new CompanyProfileV1Filters() { Id = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WebFrameworkCompanyProfileV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkCompanyProfileV1Controller controller = new WebFrameworkCompanyProfileV1Controller(uow).SetupForTest();

                    CompanyProfileV1 sampleItem = SampleDto.BuildSampleCompanyProfileV1(uow.Context);

                    var result = controller.Create(sampleItem) as TrnWebApiResult<CompanyProfileV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.Description = "Updated description";

                    result = controller.Update(sampleItem) as TrnWebApiResult<CompanyProfileV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}