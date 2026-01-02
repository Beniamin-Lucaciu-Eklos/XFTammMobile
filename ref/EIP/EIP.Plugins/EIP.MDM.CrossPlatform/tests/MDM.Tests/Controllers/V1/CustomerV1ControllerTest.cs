using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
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
    public class CustomerV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void TestCustomer()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    //Create
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                    CustomerV1 sampleItem = SampleDto.BuildSampleCustomerV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    CustomerV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleItem.Kind.IfNull(() => MdmCustomerKind.PrivateCitizen), createdItem.Kind.IfNull(() => MdmCustomerKind.Company));

                    //Load
                    var settings = new TrnSearchSettingsV1();

                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    CustomerV1 loadedItem = resultLoad.Content.Data.ConvertTo<CustomerV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(loadedItem.Id, createdItem.Id);

                    //Update
                    loadedItem.Kind = MdmCustomerKind.Company.Wrap(uow.Context);
                    var resultUpdate = controller.Update(loadedItem) as TrnWebApiResult<CustomerV1>;
                    HttpResponseMessage responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseUpdate.StatusCode);

                    CustomerV1 updatedItem = resultUpdate.Content.Data;

                    Assert.Equal(loadedItem.Kind.IfNull(() => MdmCustomerKind.PrivateCitizen), updatedItem.Kind.IfNull(() => MdmCustomerKind.Company));

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}