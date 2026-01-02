using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebReadingV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void WebReadingV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    MMU mmu = SampleORM.CreateSampleUTEMMUMSE(MdmServiceKind.Gas, uow).Item1;
                    MdmReadingOrigin readingOrigin = MdmReadingOrigin.Spontaneous;
                    SampleDto.CreateSampleReading(mmu.KSE, MdmServiceKind.Gas, MdmReadingType.Daily, DateTime.Now.AddDays(-1), uow, readingOrigin);

                    WebReadingV1Controller controller = new WebReadingV1Controller(uow).SetupForTest();
                    var filters = new ReadingV1Filters() { DeviceSerialNumber = new TrnStringArrayFilter("12301391"), CompanyId = new TrnStringArrayFilter(new string[] { "A2", "A3" }), SupplyPointCustomer = new TrnStringFilter("PASPASP"), Origin = new TrnEnumArrayFilter<MdmReadingOrigin>(readingOrigin) };

                    var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Id);

                    var result = controller.Search(MdmServiceKind.Gas, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "For debug use only")]
        public void WebReadingV1Controller_ElectricSearch()
        {
            using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    WebReadingV1Controller controller = new WebReadingV1Controller(uow).SetupForTest();
                    var filters = new ReadingV1Filters()
                    {
                        DeviceSerialNumber = new TrnStringArrayFilter("8I4E5P2103025156") { Mode = TrnFilterMode.Like },
                        Timestamp = new TrnDateTimeFilter() { Mode = TrnFilterMode.Between, FromValue = new System.DateTime(2019, 7, 25), ToValue = new System.DateTime(2019, 7, 26) }
                    };

                    var settings = new TrnSearchSettingsV1() { MaxItems = 100 };

                    var result = controller.Search(MdmServiceKind.Electric, filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}