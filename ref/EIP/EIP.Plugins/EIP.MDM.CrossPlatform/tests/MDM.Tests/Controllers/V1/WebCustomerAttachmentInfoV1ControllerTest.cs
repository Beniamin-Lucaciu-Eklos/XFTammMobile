using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebCustomerAttachmentInfoV1Controller : MdmNonParallelTester
    {


        [Fact]
        public void WebCustomerAttachmentInfoV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    //WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

                    //CustomerV1 sampleItem = SampleDto.BuildSampleCustomerV1(uow.Context);
                    //var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CustomerV1>;
                    //HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    //Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                    //CustomerV1 createdItem = resultCreate.Content.Data;

                    //var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    //var resultLoad = controller.Load(sampleItem.Id, settings) as TrnWebApiResult<TrnDto>;
                    //HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;                    

                    //Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    //CustomerV1 loadedItem = resultLoad.Content.Data.ConvertTo<CustomerV1>();

                    ////We shouldn't check for all the properties, because only part of them are available
                    //Assert.Equal(sampleItem.Id, loadedItem.Id);

                    //inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void WebCustomerAttachmentInfoV1Controller_Search()
        {
            //using (var uow = DependencyResolverV1.GetCustomerV1UnitOfWork(TestContext))
            //{
            //    uow.Transactional(inTransaction =>
            //    {
            //        WebCustomerV1Controller controller = new WebCustomerV1Controller(uow).SetupForTest();

            //        CustomerV1 sampleItem = SampleDto.BuildSampleCustomerV1(uow.Context);
            //        var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<CustomerV1>;
            //        HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

            //        var filters = new CustomerV1Filters() { CompanyId = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };

            //        var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

            //        var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

            //        HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

            //        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            //        inTransaction.Cancel = true;
            //    });
            //}
        }


    }
}