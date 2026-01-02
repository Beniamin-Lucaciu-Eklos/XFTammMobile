using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.DeviceData;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class HesDeviceDataV1ControllerTest : MdmNonParallelTester
    {
        [Theory(Skip = "Don't run, need to fill sample data on DataBase")]
        [InlineData("8I4E5P2103025153", null, false)]
        [InlineData(null, "08I4E5Q2104032727", false)]
        public void CreateSampleDeviceRawDataV1(string deviceSerialNumber, string remoteReadingId, bool transactionCancel = true)
        {
            using (var uow = DependencyResolverV1.GetDeviceDataV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    List<DeviceRawDataV1> items = SampleDto.BuildSampleDeviceRawDataList(deviceSerialNumber, remoteReadingId, uow.Context);

                    HesDeviceDataV1Controller controller = new HesDeviceDataV1Controller(uow).SetupForTest();

                    var settings = new TrnDataItemOutcomeSettings();

                    var result = controller.EnqueueForDataSet(items, settings) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceRawDataV1>>>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = transactionCancel;
                });
            }
        }
    }
}