using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Customers;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebCustomerV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "TODO DAN")]
        public void WebCustomerV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerV1 sampleItem = SampleDto.BuildSampleCustomerV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    CustomerV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Description, createdItem.Description);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCustomerV1Controller_CreateForExtended()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerExtendedEditV1 sampleItem = SampleDto.BuildSampleCustomerExtendedEditV1(uow.Context);
                    var resultCreate = controller.CreateForExtended(sampleItem) as TrnWebApiResult<CustomerExtendedV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    CustomerExtendedV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Description, createdItem.Description);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCustomerV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerV1 sampleItem = SampleDto.BuildSampleCustomerV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                    CustomerV1 createdItem = resultCreate.Content.Data;

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(sampleItem.Id, settings) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    CustomerV1 loadedItem = resultLoad.Content.Data.ConvertTo<CustomerV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCustomerV1Controller_LoadForExtended()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerV1 sampleItem = SampleDto.BuildSampleCustomerV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                    CustomerV1 createdItem = resultCreate.Content.Data;

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.LoadForExtended(sampleItem.Id, settings) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    CustomerV1 loadedItem = resultLoad.Content.Data.ConvertTo<CustomerV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(sampleItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WebCustomerV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerV1 sampleItem = SampleDto.BuildSampleCustomerV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new CustomerV1Filters() { CompanyId = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCustomerV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerV1 item = SampleDto.BuildSampleCustomerV1(uow.Context);
                    var result = controller.Create(item) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    item.Description = "Updated description";

                    result = controller.Update(item) as TrnWebApiResult<CustomerV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCustomerV1Controller_UpdateForExtended()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerExtendedEditV1 item = SampleDto.BuildSampleCustomerExtendedEditV1(uow.Context);
                    var result = controller.CreateForExtended(item) as TrnWebApiResult<CustomerExtendedEditV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    item.Description = "Updated description";

                    result = controller.UpdateForExtended(item) as TrnWebApiResult<CustomerExtendedEditV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebCustomerV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    CustomerV1 item = SampleDto.BuildSampleCustomerV1(uow.Context);
                    var result = controller.Create(item) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    item.Description = "Updated description";

                    var deleteResult = controller.Delete(item.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}