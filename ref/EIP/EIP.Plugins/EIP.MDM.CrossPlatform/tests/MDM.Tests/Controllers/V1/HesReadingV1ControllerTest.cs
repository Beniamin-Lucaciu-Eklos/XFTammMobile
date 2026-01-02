using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.Readings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class HesReadingV1ControllerTest : MdmNonParallelTester
    {
        [Theory(Skip = "Don't run, need to fill sample data on DataBase")]
        [InlineData("8I4E5P2103025153", MdmServiceKind.Electric, false)]
        [InlineData("08I4E5Q2104032727", null, false)]
        [InlineData("8I4E5P2103025154", null, false)]
        [InlineData("8I4E5P2103025156", null, false)]
        [InlineData("216786", null, false)]
        [InlineData("12548", null, false)]
        [InlineData("21156485", null, false)]
        [InlineData("234645", null, false)]
        [InlineData("885214155456", null, false)]
        [InlineData("13545", null, false)]
        [InlineData("3567", null, false)]
        [InlineData("123456", null, false)]
        public void CreateSampleBufferedReadingsV1(string deviceSerialNumber, MdmServiceKind? service = MdmServiceKind.Electric, bool transactionCancel = true)
        {
            using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    List<ReadingRawDataV1> items = SampleDto.BuildSampleValidReadingRawDataList(deviceSerialNumber, service.Value, uow.Context);

                    HesReadingV1Controller controller = new HesReadingV1Controller(uow).SetupForTest();

                    TrnUploadDataSettings settings = new TrnUploadDataSettings(TrnTypeUploadEnums.Scheduler);

                    var result = controller.EnqueueForDataSet(items, settings) as TrnWebApiResult<List<TrnDataItemOutcome<ReadingRawDataV1>>>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = transactionCancel;
                });
            }
        }


        [Fact]
        public void HesReadingV1Controller_EnqueueForDataSet()
        {
            using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    HesReadingV1Controller controller = new HesReadingV1Controller(uow).SetupForTest();

                    TrnDataItemOutcomeSettings settings = new TrnDataItemOutcomeSettings { DataItemIncluded = true, ResultKind = TrnDataItemOutcomeResultKind.All };

                    string deviceSerialNumber = "8I4E5P2103025153";

                    List<ReadingRawDataV1> validReadings = SampleDto.BuildSampleValidReadingRawDataList(deviceSerialNumber, MdmServiceKind.Electric, uow.Context);

                    var result = controller.EnqueueForDataSet(validReadings, settings) as TrnWebApiResult<List<TrnDataItemOutcome<ReadingRawDataV1>>>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    Assert.Equal(result.Content.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count(), validReadings.Count);

                    List<ReadingRawDataV1> wrongReadings = SampleDto.BuildSampleWrongReadingRawDataList(deviceSerialNumber, MdmServiceKind.Electric, uow.Context);

                    result = controller.EnqueueForDataSet(wrongReadings, settings) as TrnWebApiResult<List<TrnDataItemOutcome<ReadingRawDataV1>>>;

                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    Assert.Equal(result.Content.Data.Where(x => x.Status == TrnDataOutcomeStatus.Error).Count(), wrongReadings.Count);

                    List<ReadingRawDataV1> retrocompatibilityReadings = new List<ReadingRawDataV1>();
                    retrocompatibilityReadings.Add(new ReadingRawDataV1()
                    {
                        DeviceSerialNumber = deviceSerialNumber,
                        PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                        ReadingType = (MdmReadingType)1,
                        Timestamp = DateTime.Now,
                        ValidationStatus = MdmReadingValidity.Ok,
                        Value = 10,
                    });
                    retrocompatibilityReadings.Add(new ReadingRawDataV1()
                    {
                        DeviceSerialNumber = deviceSerialNumber,
                        PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                        ReadingType = (MdmReadingType)2,
                        Timestamp = DateTime.Now,
                        ValidationStatus = MdmReadingValidity.Ok,
                        Value = 10,
                    });

                    result = controller.EnqueueForDataSet(retrocompatibilityReadings, new TrnDataItemOutcomeSettings()) as TrnWebApiResult<List<TrnDataItemOutcome<ReadingRawDataV1>>>;

                    response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    Assert.Equal(result.Content.Data.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count(), retrocompatibilityReadings.Count);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}