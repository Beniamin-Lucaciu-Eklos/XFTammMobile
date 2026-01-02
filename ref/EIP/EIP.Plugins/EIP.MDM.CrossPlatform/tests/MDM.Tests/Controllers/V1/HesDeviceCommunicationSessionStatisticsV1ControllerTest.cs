using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.DeviceCommunication;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class HesDeviceCommunicationSessionStatisticsV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void CreateSampleDeviceCommunicationSessionRawDataV1()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    List<DeviceCommunicationSessionStatisticsRawDataV1> items = SampleDto.BuildSampleDeviceCommunicationSessionRawDataList(uow.Context);

                    HesDeviceCommunicationSessionStatisticsV1Controller controller = new HesDeviceCommunicationSessionStatisticsV1Controller(uow).SetupForTest();

                    var settings = new TrnDataItemOutcomeSettings();

                    var result = controller.EnqueueForDataSet(items, settings) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>> outcome = result.Content.Data;

                    Assert.True(outcome.Where(x => x.Status == TrnDataOutcomeStatus.Success).Count() == 2);
                    Assert.True(outcome.Where(x => x.Status == TrnDataOutcomeStatus.Error).Count() == 1);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void Regr()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var items = new List<DeviceCommunicationSessionStatisticsRawDataV1>();
                    DateTime dNow = DateTime.Now;

                    items.Add(new DeviceCommunicationSessionStatisticsRawDataV1()
                    {
                        Source = "SMGR034014021276",
                        Date = DateTime.Now.AddMinutes(-95),
                        Mode = MdmDeviceCommunicationMode.Async,
                        Result = MdmDeviceCommunicationResult.Success,
                        LastHesStrategyStep = HesStrategyStepKind.Logout,
                    });
                    items.Add(new DeviceCommunicationSessionStatisticsRawDataV1()
                    {
                        Source = "SMGR034014021276",
                        Date = DateTime.Now.AddMinutes(-93),
                        Mode = MdmDeviceCommunicationMode.Async,
                        Result = MdmDeviceCommunicationResult.Success,
                        LastHesStrategyCompletedStep = HesStrategyStepKind.Network_Read,
                    });

                    HesDeviceCommunicationSessionStatisticsV1Controller controller = new HesDeviceCommunicationSessionStatisticsV1Controller(uow).SetupForTest();

                    var settings = new TrnDataItemOutcomeSettings();

                    var result = controller.EnqueueForDataSet(items, settings) as TrnWebApiResult<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>> outcome = result.Content.Data;

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}