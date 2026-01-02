using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.LoadProfiles;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class HesQuarterHourLoadProfilesV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void LoadProfileV1Controller_EnqueueForDataSet()
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var items = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(SampleORM.SampleCODMSE, DateTime.Now.AddDays(-3), DateTime.Now, uow);

                    items[0].DeviceSerialNumber = items[0].RemoteReadingId = null;

                    HesQuarterHourLoadProfilesV1Controller controller = new HesQuarterHourLoadProfilesV1Controller(uow).SetupForTest();

                    var settings = new TrnDataItemOutcomeSettings();

                    var result = controller.EnqueueForDataSet(items, settings) as TrnWebApiResult<List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>>>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>> outcome = result.Content.Data;

                    Assert.True(outcome.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == items.Count - 1);
                    Assert.True(outcome.Where(x => x.Status == TrnDataOutcomeStatus.Error).Count() == 1);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
