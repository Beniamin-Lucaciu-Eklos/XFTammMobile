using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceFirmware;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebDeviceFirmwareV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "TODO DAN")]
        public void WebDeviceFirmwareV1Controller_Create()
        {
            using (var uow = DependencyResolverV1.GetDeviceFirmwareV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebDeviceFirmwareV1Controller controller = new WebDeviceFirmwareV1Controller(uow).SetupForTest();

                    DeviceFirmwareV1 sampleItem = SampleDto.BuildDeviceFirmwareV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<DeviceFirmwareInfoV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    DeviceFirmwareInfoV1 createdItem = resultCreate.Content.Data;
                    Assert.Equal(sampleItem.Description, createdItem.Description);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebDeviceFirmwareV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetDeviceFirmwareV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebDeviceFirmwareV1Controller controller = new WebDeviceFirmwareV1Controller(uow).SetupForTest();

                    DeviceFirmwareV1 sampleItem = SampleDto.BuildDeviceFirmwareV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<DeviceFirmwareInfoV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    DeviceFirmwareInfoV1 createdItem = resultCreate.Content.Data;

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var resultLoad = controller.Load(createdItem.Id, settings) as TrnWebApiResult<DeviceFirmwareInfoV1>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    DeviceFirmwareInfoV1 loadedItem = resultLoad.Content.Data;
                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(createdItem.Id, loadedItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WebDeviceFirmwareV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetDeviceFirmwareV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebDeviceFirmwareV1Controller controller = new WebDeviceFirmwareV1Controller(uow).SetupForTest();

                    DeviceFirmwareV1 sampleItem = SampleDto.BuildDeviceFirmwareV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<DeviceFirmwareInfoV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    var filters = new DeviceFirmwareInfoV1Filters() { CompanyId = new TrnStringArrayFilter(new string[] { "A2", "A3" }) };
                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.CompanyId);

                    var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebDeviceFirmwareV1Controller_Update()
        {
            using (var uow = DependencyResolverV1.GetDeviceFirmwareV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebDeviceFirmwareV1Controller controller = new WebDeviceFirmwareV1Controller(uow).SetupForTest();

                    DeviceFirmwareV1 sampleItem = SampleDto.BuildDeviceFirmwareV1(uow.Context);

                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<DeviceFirmwareInfoV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                    DeviceFirmwareInfoV1 createdItem = resultCreate.Content.Data;

                    DeviceFirmwareEditV1 editItem = new DeviceFirmwareEditV1()
                    {
                        Id = createdItem.Id,
                        Description = createdItem.Description,
                        HesProtocolCode = createdItem.HesProtocol.Code,
                        AdditionalInfo = createdItem.AdditionalInfo
                    };

                    editItem.Description = "Updated description";

                    var result = controller.Update(editItem) as TrnWebApiResult<DeviceFirmwareEditV1>;
                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "TODO DAN")]
        public void WebDeviceFirmwareV1Controller_Delete()
        {
            using (var uow = DependencyResolverV1.GetDeviceFirmwareV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebDeviceFirmwareV1Controller controller = new WebDeviceFirmwareV1Controller(uow).SetupForTest();

                    DeviceFirmwareV1 sampleItem = SampleDto.BuildDeviceFirmwareV1(uow.Context);
                    var resultCreate = controller.Create(sampleItem) as TrnWebApiResult<DeviceFirmwareInfoV1>;
                    HttpResponseMessage response = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                    DeviceFirmwareInfoV1 createdItem = resultCreate.Content.Data;

                    var deleteResult = controller.Delete(createdItem.Id) as TrnWebApiResult<int>;
                    response = deleteResult.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}