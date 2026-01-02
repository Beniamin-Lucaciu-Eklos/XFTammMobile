using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.SupplyPointContracts;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebSupplyPointContractV1ControllerTest : MdmNonParallelTester
    {
        MdmServiceKind defaultService = MdmServiceKind.Gas;

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointContractV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointContractsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointContractV1Controller controller = new WebSupplyPointContractV1Controller(uow).SetupForTest();

                    SupplyPointContractV1 sampleItem = SampleDto.BuildSampleSupplyPointContractV1(uow.Context);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointContractV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SupplyPointContractV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Status, createdItem.Status);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointContractV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointContractsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointContractV1Controller controller = new WebSupplyPointContractV1Controller(uow).SetupForTest();

                    SupplyPointContractV1 sampleItem = SampleDto.BuildSampleSupplyPointContractV1(uow.Context);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointContractV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(defaultService, sampleItem.Id, settings) as TrnWebApiResult<SupplyPointContractV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SupplyPointContractV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void WebSupplyPointContractV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointContractsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointContractV1Controller controller = new WebSupplyPointContractV1Controller(uow).SetupForTest();

                    SupplyPointContractV1 sampleItem = SampleDto.BuildSampleSupplyPointContractV1(uow.Context);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointContractV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new SupplyPointContractV1Filters() { CompanyId = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(defaultService, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointContractV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointContractsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointContractV1Controller controller = new WebSupplyPointContractV1Controller(uow).SetupForTest();

                    SupplyPointContractV1 sampleItem = SampleDto.BuildSampleSupplyPointContractV1(uow.Context);

                    var result = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointContractV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.ClosureDate = DateTime.Now.AddDays(5);

                    result = controller.Update(defaultService, sampleItem) as TrnWebApiResult<SupplyPointContractV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointContractV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointContractsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointContractV1Controller controller = new WebSupplyPointContractV1Controller(uow).SetupForTest();

                    SupplyPointContractV1 sampleItem = SampleDto.BuildSampleSupplyPointContractV1(uow.Context);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointContractV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                    SupplyPointContractV1 createdItem = resultCreate.Content.Data;

                    var deleteResult = controller.Delete(defaultService, createdItem.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}