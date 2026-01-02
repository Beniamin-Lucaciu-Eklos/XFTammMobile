using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication._0001_MonthlyCommunications;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication
{
    [Collection(NonParallelCollection)]
    public class MonthlyCommunicationsTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> dataSet = MonthlyCommunicationsMemberData.GetTestCaseData();

        [Theory(DisplayName = "0001 - Comunicazioni mensili EE"), MemberData(nameof(dataSet))]
        public void FunctionalTest_001_MonthlyCommunications_Search(MemberData dataSet)
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_LYCOMDSTAT", "M_XLYCOMD", "MSE", "MMU", "UTE", "UTC", "UTU", "MMC", "MMS", "PPR", "UFI");

                    DeviceDataInput.GenerateDataInput(uow);

                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    var settings = new TrnSearchSettingsV1();

                    dataSet.filters.CompanyId = dataSet.filters.CompanyId ?? new TrnStringArrayFilter(companyId);
                    dataSet.filters.DailyDeviceCommunicationDate = dataSet.filters.DailyDeviceCommunicationDate ?? new TrnDateTimeFilter()
                    {
                        Mode = TrnFilterMode.Between,
                        FromValue = new DateTime(2022, 02, 14),
                        ToValue = new DateTime(2022, 02, 28)
                    };
                    dataSet.filters.DailyDeviceCommunicationOutcomeCriteria = dataSet.filters.DailyDeviceCommunicationOutcomeCriteria ?? new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>(MdmDailyDeviceCommunicationOutcomeCriteria.InAtLeastOneDay);

                    Func<WebDeviceCommunicationPeriodInfoV1Filters, TrnSearchSettingsV1, List<WebDeviceCommunicationPeriodInfoV1>> searchCommunications = (filters, settings) =>
                    {
                        WebDeviceCommunicationPeriodInfoV1Controller controller = new WebDeviceCommunicationPeriodInfoV1Controller(uow).SetupForTest();
                        var result = controller.Search(MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                        HttpResponseMessage responseSearch = result.ExecuteAsync(CancellationToken.None).Result;
                        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                        return result.Content.Data.ConvertTo<List<WebDeviceCommunicationPeriodInfoV1>>();
                    };

                    Action<List<ExpectedOutput>, List<WebDeviceCommunicationPeriodInfoV1>, string> validateCommunication = (expecteds, results, testDescription) =>
                    {
                        Assert.True(expecteds.Count() == results.Count());

                        foreach (var expected in expecteds)
                        {
                            var item = results.Where(x => expected.SupplyPointCode.Contains(x.SupplyPoint.Code) &&
                                                         expected.DeviceSerialNumber.Contains(x.Device.SerialNumber)).FirstOrDefault();

                            Assert.True(expected.MdmPhysicalDeliveryPointsCategory == item.SupplyPoint.FurtherInfo.PhysicalDeliveryPointsCategory.Value, $"{testDescription} MdmPhysicalDeliveryPointsCategory condition");
                            Assert.True(expected.MdmMeterCategoryForElectricServiceKind == item.Device.FurtherInfo.ElectricMeterCategory.Value, $"{testDescription} MdmMeterCategoryForElectricServiceKind condition");
                            Assert.True(expected.SupplyPointCode == item.SupplyPoint.Code, $"{testDescription} SupplyPointCode condition");
                            Assert.True(expected.DeviceSerialNumber == item.Device.SerialNumber, $"{testDescription} DeviceSerialNumber condition");
                            Assert.True(companyId == item.Company.Id, $"{testDescription} companyId condition");
                            Assert.True(expected.Protocol == item.Device.HesProtocol.Code, $"{testDescription} Protocol condition");

                            foreach (var dailyInfo in item.DailyInformations)
                            {
                                if (dailyInfo.IsDeviceInstalled)
                                {
                                    var day = dailyInfo.Date.Value.Day;

                                    var expectedDayCommunications = expected.ExpectedDayCommunications.Find(x => x.Key == day);
                                    var actualCommunications = expected.ActualDayCommunicationsCount.Find(x => x.Key == day);

                                    Assert.True(Convert.ToUInt32(expectedDayCommunications.Value) == dailyInfo.ExpectedCommunicationsCount, $"{testDescription} expectedDayCommunications condition");
                                    Assert.True(Convert.ToUInt32(actualCommunications.Value) == dailyInfo.CommunicationsCount, $"{testDescription} actualCommunications condition");
                                }
                            }
                        }
                    };

                    var searchedItems = searchCommunications(dataSet.filters, settings);
                    validateCommunication(dataSet.ExpectedDevicesCommunications, searchedItems, dataSet.description);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}