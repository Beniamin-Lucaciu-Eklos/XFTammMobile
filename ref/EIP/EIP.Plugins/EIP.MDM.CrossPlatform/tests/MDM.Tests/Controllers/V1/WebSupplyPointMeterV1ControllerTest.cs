using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.SupplyPointMeters;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebSupplyPointMeterV1ControllerTest : MdmNonParallelTester
    {
        MdmServiceKind defaultService = MdmServiceKind.Gas;

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointMeterV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointMeterV1Controller controller = new WebSupplyPointMeterV1Controller(uow).SetupForTest();

                    SupplyPointMeterV1 sampleItem = SampleDto.CreateSampleSupplyPointMeter(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointMeterV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SupplyPointMeterV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.SupplyPoint.Id, createdItem.SupplyPoint.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointMeterV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointMeterV1Controller controller = new WebSupplyPointMeterV1Controller(uow).SetupForTest();

                    SupplyPointMeterV1 sampleItem = SampleDto.CreateSampleSupplyPointMeter(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointMeterV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(defaultService, sampleItem.Id, settings) as TrnWebApiResult<SupplyPointMeterV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    SupplyPointMeterV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void WebSupplyPointMeterV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointMeterV1Controller controller = new WebSupplyPointMeterV1Controller(uow).SetupForTest();

                    SupplyPointMeterV1 sampleItem = SampleDto.CreateSampleSupplyPointMeter(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointMeterV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new SupplyPointMeterV1Filters() { CompanyId = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(defaultService, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointMeterV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointMeterV1Controller controller = new WebSupplyPointMeterV1Controller(uow).SetupForTest();

                    SupplyPointMeterV1 sampleItem = SampleDto.CreateSampleSupplyPointMeter(defaultService, uow);

                    var result = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointMeterV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem.InstallationDate = DateTime.Now.AddDays(5);

                    result = controller.Update(defaultService, sampleItem) as TrnWebApiResult<SupplyPointMeterV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebSupplyPointMeterV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebSupplyPointMeterV1Controller controller = new WebSupplyPointMeterV1Controller(uow).SetupForTest();

                    SupplyPointMeterV1 sampleItem = SampleDto.CreateSampleSupplyPointMeter(defaultService, uow);

                    var resultCreate = controller.Create(defaultService, sampleItem) as TrnWebApiResult<SupplyPointMeterV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                    SupplyPointMeterV1 createdItem = resultCreate.Content.Data;

                    var deleteResult = controller.Delete(defaultService, createdItem.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}