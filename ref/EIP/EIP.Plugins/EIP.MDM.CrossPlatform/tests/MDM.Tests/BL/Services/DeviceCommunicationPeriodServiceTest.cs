using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories;
using Terranova.WebApi;
using Terranova.WebApi.Data;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceCommunicationPeriodServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void DeviceCommunication_Search()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repository = new Mock<IDeviceCommunicationPeriodInfoV1Repository>();
                    var repositoryTrigger = new Mock<IEventTriggerRepository>();
                    var repowarehouse = new Mock<IWarehouseDeviceV1Repository>();
                    var repoCommunicationStatistic = new Mock<IDeviceCommunicationSessionStatisticsRawDataV1Repository>();
                    var repoData = DeviceCommunicationPeriodRepositoryTest.GetDeviceCommunicationPeriodRepositoryData(uow);

                    var service = new DeviceCommunicationPeriodV1Service(repository.Object, repositoryTrigger.Object, repowarehouse.Object, repoCommunicationStatistic.Object) { UnitOfWork = uow };

                    Func<WebDeviceCommunicationPeriodInfoV1, List<WebDeviceCommunicationPeriodInfoV1>, WebDeviceCommunicationPeriodInfoV1> SelectSearchedPeriod = (searchedPeriod, periods) =>
                    {
                        return periods.Find(elm =>
                        elm.Device.HesProtocol.Code == searchedPeriod.Device.HesProtocol.Code &&
                        elm.SupplyPoint.Code == searchedPeriod.SupplyPoint.Code &&
                        elm.Device.SerialNumber == searchedPeriod.Device.SerialNumber);
                    };

                    repository.Setup(x => x.Search(MdmServiceKind.Electric, It.IsAny<WebDeviceCommunicationPeriodInfoV1Filters>(), It.IsAny<TrnSearchSettingsV1>())).Returns(
                        (MdmServiceKind service, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnSearchSettingsV1 settings) =>
                        {
                            return repoData;
                        });

                    var filters = new WebDeviceCommunicationPeriodInfoV1Filters();
                    filters.DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                    {
                        Mode = TrnFilterMode.Between,
                        FromValue = DateTime.Now.AddDays(-2),
                        ToValue = DateTime.Now
                    };

                    var settings = new TrnSearchSettingsV1();

                    WebDeviceCommunicationPeriodInfoV1Controller controller = new WebDeviceCommunicationPeriodInfoV1Controller(uow).SetupForTest();
                    var resultSearch = controller.Search(MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);

                    var companyId = new SINFOKEY { IDN = SampleORM.SampleIDN }.GetId(uow.Context.Encryptor);
                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(companyId);

                    foreach (var item in repoData)
                    {
                        filters = new WebDeviceCommunicationPeriodInfoV1Filters();
                        settings = new TrnSearchSettingsV1();

                        filters.CompanyId = new TrnStringArrayFilter(companyId);
                        filters.DailyDeviceCommunicationDate = new TrnDateTimeFilter(item.DailyInformations.FirstOrDefault().Date);
                        filters.DeviceSerialNumber = new TrnStringArrayFilter(item.Device.SerialNumber);
                        filters.SupplyPointCode = new TrnStringArrayFilter(item.SupplyPoint.Code);
                        filters.HesProtocolCode = new TrnStringArrayFilter(item.Device.HesProtocol.Code);

                        var items = service.SearchForApi(MdmServiceKind.Electric, filters, settings);
                        var searchedItems = items.Data.ConvertTo<List<WebDeviceCommunicationPeriodInfoV1>>();
                        AssertObjectsEqual(item, SelectSearchedPeriod(item, searchedItems));

                        var expectedResult = new WebDeviceCommunicationPeriodInfoV1()
                        {
                            Device = item.Device,
                            SupplyPoint = item.SupplyPoint,
                        };

                        settings.AddProperties(MdmProperty.Device, MdmProperty.SupplyPoint);
                        items = service.SearchForApi(MdmServiceKind.Electric, filters, settings);
                        searchedItems = items.Data.ConvertTo<List<WebDeviceCommunicationPeriodInfoV1>>();
                        AssertObjectsEqual(expectedResult, SelectSearchedPeriod(expectedResult, searchedItems));
                    }
                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void DeviceCommunication_PhysicalDeliveryPointsCategory_Search()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    List<WebDeviceCommunicationPeriodInfoV1> deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Electric, null, null);

                    string codute = deviceEvents.Where(tt => tt.SupplyPoint.FurtherInfo.PhysicalDeliveryPointsCategory.Value == MdmPhysicalDeliveryPointsCategory.ElectricProduction).First().SupplyPoint.Code;

                    deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Electric, MdmPhysicalDeliveryPointsCategory.ElectricProduction, codute);
                    Assert.Single(deviceEvents);

                    ITrnQueryBuilder qb = null;

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"update PPR SET FCAT = '{MdmOrmElectricPhysicalDeliveryPointsCategory.ProductionPhotovoltaic}' from UTE inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP where  UTE.CODUTE = '{codute}' ");
                    qb.Execute();

                    deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Electric, MdmPhysicalDeliveryPointsCategory.ElectricProduction, codute);
                    Assert.Single(deviceEvents);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"update PPR SET FCAT = '{MdmOrmElectricPhysicalDeliveryPointsCategory.OutputInterconnection}' from UTE inner join PPR on PPR.IDN = UTE.IDN and PPR.KPP = UTE.KPP where  UTE.CODUTE = '{codute}' ");
                    qb.Execute();

                    deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Electric, MdmPhysicalDeliveryPointsCategory.ElectricProduction, codute);
                    Assert.Empty(deviceEvents);

                    deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Electric, MdmPhysicalDeliveryPointsCategory.ElectricOutput, codute);
                    Assert.Empty(deviceEvents);

                    deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Electric, MdmPhysicalDeliveryPointsCategory.ElectricOutput, null);
                    Assert.NotEmpty(deviceEvents);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void DeviceCommunication_PhysicalDeliveryPointsCategory_Water_Search()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    ITrnQueryBuilder qb = null;

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"update UTE SET KS = 'H', RUT = '{MdmOrmWaterPhysicalDeliveryPointsCategory.IndustrialExhaust}';
                                 update MSE SET KS = 'H';  ");
                    qb.Execute();

                    List<WebDeviceCommunicationPeriodInfoV1> deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Water, null, null);

                    string codute = deviceEvents.Where(tt => tt.SupplyPoint.FurtherInfo.PhysicalDeliveryPointsCategory.Value == MdmPhysicalDeliveryPointsCategory.WaterIndustrialExhaust).First().SupplyPoint.Code;

                    deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Water, MdmPhysicalDeliveryPointsCategory.WaterIndustrialExhaust, codute);
                    Assert.Single(deviceEvents);

                    deviceEvents = GetWebDeviceCommunicationPeriodInfoList(uow, MdmServiceKind.Water, MdmPhysicalDeliveryPointsCategory.WaterIndustrialExhaust, null);
                    Assert.NotEmpty(deviceEvents);

                    inTransaction.Cancel = true;
                });
            }
        }

        public List<WebDeviceCommunicationPeriodInfoV1> GetWebDeviceCommunicationPeriodInfoList(IDeviceCommunicationPeriodInfoV1UnitOfWork uow, MdmServiceKind service, MdmPhysicalDeliveryPointsCategory? type, string codute)
        {
            var filters = new WebDeviceCommunicationPeriodInfoV1Filters();

            filters.DailyDeviceCommunicationDate = new TrnDateTimeFilter()
            {
                Mode = TrnFilterMode.Between,
                FromValue = DateTime.Now.AddDays(-2),
                ToValue = DateTime.Now,
            };

            if (!string.IsNullOrEmpty(codute))
                filters.SupplyPointCode = new TrnStringArrayFilter(codute);

            if (type.HasValue)
                filters.PhysicalDeliveryPointsCategory = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>(new MdmPhysicalDeliveryPointsCategory[] { type.Value });

            var settings = new TrnSearchSettingsV1();

            WebDeviceCommunicationPeriodInfoV1Controller controller = new WebDeviceCommunicationPeriodInfoV1Controller(uow).SetupForTest();
            var resultSearch = controller.Search(service, filters, settings) as TrnWebApiResult<TrnDtoCollection>;
            HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
            Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);

            return resultSearch.Content.Data.ConvertTo<List<WebDeviceCommunicationPeriodInfoV1>>();
        }

        [Fact]
        public void DeviceCommunication_SearchForReport()
        {
            using (var uow = DependencyResolverV1.GetDeviceCommunicationPeriodInfoV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);

                    var repo = new DeviceCommunicationPeriodInfoV1DBRepository() { UnitOfWork = uow };
                    var repositoryTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };
                    var repowarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoCommunicationStatistic = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };

                    var service = new DeviceCommunicationPeriodV1Service(repo, repositoryTrigger, repowarehouse, repoCommunicationStatistic) { UnitOfWork = uow };

                    var filters = new WebDeviceCommunicationPeriodInfoV1Filters();

                    filters.CompanyId = new TrnStringArrayFilter(companyId);
                    filters.DailyDeviceCommunicationDate = new TrnDateTimeFilter()
                    {
                        Mode = TrnFilterMode.Between,
                        FromValue = new DateTime(2022, 02, 14),
                        ToValue = new DateTime(2022, 02, 21)
                    };

                    filters.DailyDeviceCommunicationIsExpected = new TrnBooleanFilter(true);
                    filters.DailyDeviceCommunicationOutcomeCriteria = new TrnEnumFilter<MdmDailyDeviceCommunicationOutcomeCriteria>()
                    {
                        Mode = TrnFilterMode.Equal,
                        Value = MdmDailyDeviceCommunicationOutcomeCriteria.InAtLeastOneDay
                    };

                    var items = service.SearchForApi(MdmServiceKind.Electric, filters, new TrnSearchSettingsV1());
                    var searchedItems = items.Data.ConvertTo<List<WebDeviceCommunicationPeriodInfoV1>>();

                    var constraints = new DeviceCommunicationPeriodInfoV1Constraints() { Service = MdmServiceKind.Electric };
                    var reportSettings = new TrnReportSettingsV1()
                    {
                        FileKind = TrnWebApiFileKind.Excel,
                        Target = TrnOperationTarget.ReportForDownload,
                        Properties = new TrnPropertyInfo[]
                        {
                            new TrnPropertyInfo("supplyPoint.code", "PdM"),
                            new TrnPropertyInfo("device.serialNumber", "Matricola"),
                            new TrnPropertyInfo("company.description", "Azienda"),
                            new TrnPropertyInfo("supplyPoint.furtherInfo.physicalDeliveryPointsCategory.description", "Tipo PdM"),
                            new TrnPropertyInfo("device.furtherInfo.electricMeterCategory.description", "Tipo meter"),
                            new TrnPropertyInfo("device.hesProtocol.description", "Protocollo"),
                            new TrnPropertyInfo("isSupplyActive", "Vettoriamento attivo"),
                        }
                    };

                    var TrnDtoReport = service.SearchForReport(constraints, filters, reportSettings);
                    Assert.NotEmpty(TrnDtoReport);

                    foreach (var item in TrnDtoReport)
                    {
                        if (item.TryGetValue("device_SerialNumber", out object value))
                        {
                            var dtoValue = item["device_SerialNumber"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == dtoValue);
                            Assert.True(dtoValue == expectedItem.Device.SerialNumber);
                        };

                        if (item.TryGetValue("device_Id", out value))
                        {
                            var dtoRepoertValue = item["device_Id"].ToString();
                            var searchedItem = searchedItems.Find(el => el.Device.Id == dtoRepoertValue);
                            Assert.True(dtoRepoertValue == searchedItem.Device.Id);
                        };

                        if (item.TryGetValue("device_RemoteReadingId", out value))
                        {
                            var dtoValue = item["device_RemoteReadingId"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.RemoteReadingId == dtoValue);
                            Assert.True(dtoValue == expectedItem.Device.RemoteReadingId);
                        };

                        if (item.TryGetValue("supplyPoint_Id", out value))
                        {
                            var dtoValue = item["supplyPoint_Id"].ToString();
                            var expectedItem = searchedItems.Find(el => el.SupplyPoint.Id == dtoValue);
                            Assert.True(dtoValue == expectedItem.SupplyPoint.Id);
                        };

                        if (item.TryGetValue("supplyPoint_Code", out value))
                        {
                            var dtoValue = item["supplyPoint_Code"].ToString();
                            var expectedItem = searchedItems.Find(el => el.SupplyPoint.Code == dtoValue);
                            Assert.True(dtoValue == expectedItem.SupplyPoint.Code);
                        };

                        if (item.TryGetValue("14 Feb", out value))
                        {
                            var dtoValue = item["14 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 14));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };

                        if (item.TryGetValue("15 Feb", out value))
                        {
                            var dtoValue = item["15 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 15));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };

                        if (item.TryGetValue("16 Feb", out value))
                        {
                            var dtoValue = item["16 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 16));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };

                        if (item.TryGetValue("17 Feb", out value))
                        {
                            var dtoValue = item["17 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 17));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };

                        if (item.TryGetValue("18 Feb", out value))
                        {
                            var dtoValue = item["18 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 18));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };

                        if (item.TryGetValue("19 Feb", out value))
                        {
                            var dtoValue = item["19 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 19));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };

                        if (item.TryGetValue("20 Feb", out value))
                        {
                            var dtoValue = item["20 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 20));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };

                        if (item.TryGetValue("21 Feb", out value))
                        {
                            var dtoValue = item["21 Feb"].ToString();
                            var expectedItem = searchedItems.Find(el => el.Device.SerialNumber == item["device_SerialNumber"].ToString());

                            var DailyInformation = expectedItem.DailyInformations.Find(el => el.Date == new DateTime(2022, 02, 21));
                            var ExpectedCount = DailyInformation.CommunicationsCount + "/" + DailyInformation.ExpectedCommunicationsCount;

                            Assert.True(dtoValue == ExpectedCount);
                        };
                    }

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}