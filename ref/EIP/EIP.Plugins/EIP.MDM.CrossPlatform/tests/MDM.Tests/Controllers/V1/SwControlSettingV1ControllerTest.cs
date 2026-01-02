using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.SwControlSettings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class FrameworkSwControlSettingsV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void FrameworkSwControlSettingsV1Controller_SwControlSetting()
        {
            using (var uow = DependencyResolverV1.GetSwControlSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkControlSettingV1Controller controller = new WebFrameworkControlSettingV1Controller(uow).SetupForTest();

                    //Create
                    SwControlSettingV1 sampleItem = SampleDto.BuildSampleSwControlSettingV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    SwControlSettingV1 createdItem = resultCreate.Content.Data;

                    Assert.Equal(sampleItem.ControlId, createdItem.ControlId);

                    //Update
                    createdItem.Value = SampleORM.SampleValue5Digit;

                    var resultUpdate = controller.Update(createdItem) as TrnWebApiResult<SwControlSettingV1>;
                    HttpResponseMessage responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseUpdate.StatusCode);

                    SwControlSettingV1 updatedItem = resultUpdate.Content.Data;

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id, MdmProperty.Value);

                    var resultLoad = controller.Load(updatedItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    SwControlSettingV1 loadedItem = resultLoad.Content.Data.ConvertTo<SwControlSettingV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(loadedItem.Id, updatedItem.Id);
                    Assert.Equal(SampleORM.SampleValue5Digit, loadedItem.Value);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void FrameworkSwControlSettingsV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetSwControlSettingV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkControlSettingV1Controller controller = new WebFrameworkControlSettingV1Controller(uow).SetupForTest();

                    var filters = new SwControlSettingV1Filters();

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}