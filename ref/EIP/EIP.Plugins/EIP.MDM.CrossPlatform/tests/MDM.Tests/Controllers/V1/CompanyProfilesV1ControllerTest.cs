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
    public class CompanyProfilesV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void CompanyProfilesV1Controller_Load()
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

                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);
                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    CompanyProfileV1 loadedItem = resultLoad.Content.Data.ConvertTo<CompanyProfileV1>();
                    Assert.Equal(createdItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyProfilesV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebFrameworkCompanyProfileV1Controller(uow).SetupForTest();

                    var filters = new CompanyProfileV1Filters();

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyProfilesV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkCompanyProfileV1Controller controller = new WebFrameworkCompanyProfileV1Controller(uow).SetupForTest();

                    CompanyProfileV1 item = SampleDto.BuildSampleCompanyProfileV1(uow.Context);
                    var result = controller.Create(item) as TrnWebApiResult<CompanyProfileV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    item.Description = "Updated description";

                    result = controller.Update(item) as TrnWebApiResult<CompanyProfileV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}