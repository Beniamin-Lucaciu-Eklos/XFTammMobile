using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.SwNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class SwNotificationV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void SwNotificationV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetSwNotificationV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebFrameworkSwNotificationV1Controller controller = new WebFrameworkSwNotificationV1Controller(uow).SetupForTest();

                    LGNNT lgnnt = SampleORM.CreateSampleLGNNT(uow);
                    SwNotificationV1 sampleItem = SampleDto.BuildSampleSwNotificationV1(lgnnt, uow.Context);

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id, MdmProperty.Value);

                    var resultLoad = controller.Load(sampleItem.Id, settings) as TrnWebApiResult<TrnDto>;

                    HttpResponseMessage responseLoad = resultLoad.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseLoad.StatusCode);

                    SwNotificationV1 loadedItem = resultLoad.Content.Data.ConvertTo<SwNotificationV1>();

                    //We shouldn't check for all the properties, because only part of them are available
                    Assert.Equal(loadedItem.Id, sampleItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}