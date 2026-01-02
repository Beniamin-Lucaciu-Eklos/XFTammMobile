using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.Tamm;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class HesTammAmrCommandV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void UpdateSampleTammAmrCommandsV1()
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    List<TammHesCommandActionRequestV1> items = SampleDto.BuildSampleTammAmrCommandActionRequestList(uow.Context);

                    HesTammCommandV1Controller controller = new HesTammCommandV1Controller(uow).SetupForTest();

                    var settings = new TrnDataItemOutcomeSettings();

                    var result = controller.UpdateForDataSet(items, settings) as TrnWebApiResult<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}