using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Tps.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class PrepaidSupplyPointV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "TODO LUIGI")]
        public void PrepaidSupplyPointV1Controller_UpdateLoadUpdate()
        {
            using (var uow = DependencyResolverV1.GetPrepaidSupplyPointV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    TpsPrepaidSupplyPointV1Controller controller = new TpsPrepaidSupplyPointV1Controller(uow).SetupForTest();

                    MMU mmu = SampleORM.CreateSampleUTEMMUMSE(MdmServiceKind.Gas, uow).Item1;

                    //Create with Update
                    PrepaidSupplyPointV1 sampleItem = SampleDto.BuildSamplePrepaidSupplyPointV1(mmu.KUT, uow.Context);
                    var resultCreate = controller.Update(sampleItem) as TrnWebApiResult<PrepaidSupplyPointV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    PrepaidSupplyPointV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleItem.TariffKind.IfNull(() => MdmBillingSystemKind.PostPaid), createdItem.TariffKind.IfNull(() => MdmBillingSystemKind.PostPaid));

                    var settings = new TrnSearchSettingsV1();

                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    PrepaidSupplyPointV1 loadedItem = resultLoad.Content.Data.ConvertTo<PrepaidSupplyPointV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(loadedItem.Id, createdItem.Id);

                    //Update
                    loadedItem.TariffKind = MdmBillingSystemKind.PostPaid.Wrap(uow.Context);
                    var resultUpdate = controller.Update(loadedItem) as TrnWebApiResult<PrepaidSupplyPointV1>;
                    HttpResponseMessage responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseUpdate.StatusCode);

                    PrepaidSupplyPointV1 updatedItem = resultUpdate.Content.Data;

                    Assert.Equal(loadedItem.TariffKind.IfNull(() => MdmBillingSystemKind.PostPaid), updatedItem.TariffKind.IfNull(() => MdmBillingSystemKind.PostPaid));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void PrepaidSupplyPointV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetPrepaidSupplyPointV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    TpsPrepaidSupplyPointV1Controller controller = new TpsPrepaidSupplyPointV1Controller(uow).SetupForTest();

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);
                    var filters = new PrepaidSupplyPointV1Filters();
                    //filters.SupplyPointCode = new WebApi.Query.TrnStringArrayFilter("00880000162201");
                    //filters.ExternalCompanyId = new WebApi.Query.ITrnStringFilter("00AG");

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}