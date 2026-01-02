using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Tps.PrepaymentThresholds;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class PrepaymentThresholdV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void PrepaymentThresholdV1Controller_TpsThresholds()
        {
            using (var uow = DependencyResolverV1.GetPrepaymentThresholdV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    TpsPrepaymentThresholdV1Controller controller = new TpsPrepaymentThresholdV1Controller(uow).SetupForTest();

                    //Create
                    PrepaymentThresholdV1 sampleItem = SampleDto.BuildSamplePrepaymentThresholdV1(null, uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<PrepaymentThresholdV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    PrepaymentThresholdV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleItem.PrepaymentAlarmThreshold, createdItem.PrepaymentAlarmThreshold);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    PrepaymentThresholdV1 loadedItem = resultLoad.Content.Data.ConvertTo<PrepaymentThresholdV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(loadedItem.Id, createdItem.Id);

                    //Update
                    loadedItem.PrepaymentAlarmThreshold = 18;
                    var resultUpdate = controller.Update(loadedItem) as TrnWebApiResult<PrepaymentThresholdV1>;
                    HttpResponseMessage responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseUpdate.StatusCode);

                    PrepaymentThresholdV1 updatedItem = resultUpdate.Content.Data;

                    Assert.Equal(loadedItem.PrepaymentAlarmThreshold, updatedItem.PrepaymentAlarmThreshold);

                    //Update with Create
                    updatedItem.PrepaymentAlarmThreshold = 19;
                    resultUpdate = controller.Create(updatedItem) as TrnWebApiResult<PrepaymentThresholdV1>;
                    responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseUpdate.StatusCode);

                    PrepaymentThresholdV1 updatedItem2 = resultUpdate.Content.Data;

                    Assert.Equal(updatedItem2.PrepaymentAlarmThreshold, updatedItem.PrepaymentAlarmThreshold);


                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void PrepaymentThresholdV1Controller_TpsThresholdsSearch()
        {
            using (var uow = DependencyResolverV1.GetPrepaymentThresholdV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    TpsPrepaymentThresholdV1Controller controller = new TpsPrepaymentThresholdV1Controller(uow).SetupForTest();

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);
                    var filters = new PrepaymentThresholdV1Filters();

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    var items = result.Content.Data.ConvertTo<List<PrepaymentThresholdV1>>();
                    if (items.Count > 0)
                    {
                        var resultLoad = controller.Load(items[0].Id, settings) as TrnWebApiResult<TrnDto>;

                        HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                        Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                        PrepaymentThresholdV1 loadedItem = resultLoad.Content.Data.ConvertTo<PrepaymentThresholdV1>();

                        //We shouldn't check for all the properties, because only part of them are available
                        Assert.Equal(loadedItem.Id, items[0].Id);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}