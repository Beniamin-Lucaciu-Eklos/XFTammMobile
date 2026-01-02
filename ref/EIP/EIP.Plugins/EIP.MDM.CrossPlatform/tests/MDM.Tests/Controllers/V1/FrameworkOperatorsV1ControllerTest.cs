using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Operators;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Operators;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class FrameworkOperatorsV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void FrameworkOperatorsV1Controller_Operator()
        {
            using (var uow = DependencyResolverV1.GetOperatorV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    WebFrameworkOperatorV1Controller controller = new WebFrameworkOperatorV1Controller(uow).SetupForTest();

                    //Create
                    var opc1 = SampleORM.CreateSampleOPC(uow);
                    var swProfile1 = SampleDto.BuildSampleSwProfileV1(opc1, uow.Context);
                    OperatorV1 sampleItem = SampleDto.BuildSampleOperatorV1(swProfile1, uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<OperatorV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    OperatorV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleItem.Address, createdItem.Address);

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    OperatorV1 loadedItem = resultLoad.Content.Data.ConvertTo<OperatorV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(loadedItem.Id, createdItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void FrameworkOperatorsV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetOperatorV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkOperatorV1Controller controller = new WebFrameworkOperatorV1Controller(uow).SetupForTest();

                    var filters = new OperatorV1Filters();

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
        public void FrameworkOperatorsV1Controller_CreateUpdatePatch()
        {
            using (var uow = DependencyResolverV1.GetOperatorV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    WebFrameworkOperatorV1Controller controller = new WebFrameworkOperatorV1Controller(uow).SetupForTest();

                    var opc1 = SampleORM.CreateSampleOPC(uow);
                    var swProfile1 = SampleDto.BuildSampleSwProfileV1(opc1, uow.Context);

                    OperatorV1 sampleItem = SampleDto.BuildSampleOperatorV1(swProfile1, uow.Context);
                    var result = controller.Create(sampleItem) as TrnWebApiResult<OperatorV1>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    sampleItem = result.Content.Data;
                    sampleItem.Description = "Updated description";

                    result = controller.Update(sampleItem) as TrnWebApiResult<OperatorV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    OperatorV1 updatedItem = result.Content.Data;

                    Assert.Equal(sampleItem.Description, updatedItem.Description);

                    WebTammOperatorV1Controller tammController = new WebTammOperatorV1Controller(uow).SetupForTest();

                    var opc2 = SampleORM.CreateSampleOPC(uow);
                    var swProfile2 = SampleDto.BuildSampleSwProfileV1(opc2, uow.Context);

                    sampleItem.Description = "Patch description";
                    sampleItem.SwProfile = swProfile2;
                    MdmServiceKind[] smartMeteringEnabledServices = new MdmServiceKind[] { MdmServiceKind.Water };

                    var editInfo = new OperatorEditV1()
                    {
                        Id = updatedItem.Id,
                        Description = sampleItem.Description,
                        SwProfileId = sampleItem.SwProfile.Id,
                        SmartMeteringEnabledServices = smartMeteringEnabledServices,
                    };

                    result = tammController.Update(editInfo) as TrnWebApiResult<OperatorV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    updatedItem = result.Content.Data;

                    Assert.Equal(sampleItem.Description, updatedItem.Description);
                    Assert.Equal(sampleItem.SwProfile.Id, updatedItem.SwProfile.Id);
                    Assert.True(updatedItem.SmartMeteringEnabledServices.Contains(MdmServiceKind.Water));
                    Assert.False(updatedItem.SmartMeteringEnabledServices.Contains(MdmServiceKind.Gas));
                    Assert.False(updatedItem.SmartMeteringEnabledServices.Contains(MdmServiceKind.Electric));

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}