using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Resources;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebTammResourceV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WebTammResourceV1Controller_SearchForGeneralResource()
        {
            using (var uow = DependencyResolverV1.GetTammResourceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebTammResourceV1Controller(uow).SetupForTest();

                    var filters = new TammResourceV1Filters()
                    {
                        Kind = new TrnEnumArrayFilter<TammResourceSetKind>(TammResourceSetKind.MdmWorkOrderCode),
                        Services = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Gas)
                    };

                    var settings = new TrnSearchSettingsV1();

                    var result = controller.SearchForGeneralResources(MdmEnvironmentKind.SmartMetering, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);


                    filters = new TammResourceV1Filters()
                    {
                        Kind = new TrnEnumArrayFilter<TammResourceSetKind>(TammResourceSetKind.MdmDeviceDataCode),
                    };
                    result = controller.SearchForGeneralResources(MdmEnvironmentKind.SmartMetering, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WebTammResourceV1Controller_SearchForCompanyResource()
        {
            using (var uow = DependencyResolverV1.GetTammResourceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                    var controller = new WebTammResourceV1Controller(uow).SetupForTest();

                    var filters = new TammResourceV1Filters()
                    {
                        Kind = new TrnEnumArrayFilter<TammResourceSetKind>(TammResourceSetKind.Plant),
                        Services = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Gas, MdmServiceKind.Electric)
                    };

                    var settings = new TrnSearchSettingsV1();

                    string companyId = uow.Context.User.CompanyIdItems.First();

                    var result = controller.SearchForCompanyResources(MdmEnvironmentKind.SmartMetering, companyId, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WebTammResourceV1Controller_SearchForCompanyProfileResource()
        {
            using (var uow = DependencyResolverV1.GetTammResourceV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var controller = new WebTammResourceV1Controller(uow).SetupForTest();

                    var filters = new TammResourceV1Filters()
                    {
                        Kind = new TrnEnumArrayFilter<TammResourceSetKind>(TammResourceSetKind.Company),
                        Services = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Gas, MdmServiceKind.Electric)
                    };

                    var settings = new TrnSearchSettingsV1();

                    SINFOCKEY sinfocKey = TrnModelKey.FromId<SINFOCKEY>(uow.Context.User.Id, uow.Encryptor);
                    string companyProfileId = sinfocKey.GetId(uow.Encryptor);

                    var result = controller.SearchForCompanyProfileResources(MdmEnvironmentKind.SmartMetering, sinfocKey.GetId(uow.Encryptor), filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "For debug use only")]
        public void WebTammResourceV1Controller_DebugSearchForCompanyResource()
        {
            using (var uow = DependencyResolverV1.GetTammResourceV1UnitOfWork(TestContext))
            {
                var controller = new WebTammResourceV1Controller(uow).SetupForTest();

                var filters = new TammResourceV1Filters()
                {
                    Kind = new TrnEnumArrayFilter<TammResourceSetKind>(TammResourceSetKind.Plugin),
                    Services = new TrnEnumArrayFilter<MdmServiceKind>(MdmServiceKind.Gas, MdmServiceKind.Electric)
                };

                var settings = new TrnSearchSettingsV1();

                string companyId = uow.Context.User.CompanyIdItems.First();

                var result = controller.SearchForCompanyResources(MdmEnvironmentKind.SmartMetering, companyId, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            }
        }
    }
}