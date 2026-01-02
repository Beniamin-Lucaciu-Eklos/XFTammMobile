using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebTammTammMobileSettingV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WebTammTammMobileSettingV1ControllerTest_WfmId()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebTammTammMobileSettingV1Controller controller = new WebTammTammMobileSettingV1Controller(uow).SetupForTest();

                    string idn = SampleORM.SampleIDN;
                    string idh = SampleORM.SampleIDH;

                    var filters = new CommandV1Filters();

                    var result = controller.BuildWfmId(new SINFOCKEY { IDH = idh }.GetId(uow.Encryptor), new SINFOKEY { IDN = idn }.GetId(uow.Encryptor)) as TrnWebApiResult<string>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    var wfmId = result.Content.Data;

                    var wfmKey = WFMKEY.FromId(wfmId);

                    Assert.Equal(wfmKey.IDH, idh);
                    Assert.Equal(wfmKey.IDN, idn);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
