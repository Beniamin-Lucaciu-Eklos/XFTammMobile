using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Companies;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class CompanyV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void CompanyV1Controller_Load()
        {
            using (var uow = DependencyResolverV1.GetCompanyV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "sinfo");

                    WebFrameworkCompanyV1Controller controller = new WebFrameworkCompanyV1Controller(uow).SetupForTest();

                    CompanyV1 sampleCompany = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompany.Id = null;
                    sampleCompany.Code = "Sample Company Code";
                    sampleCompany.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompany.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompany.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompany.EndOfElectricDay = new TimeSpan(1, 00, 00);
                    sampleCompany.EndOfGasDay = new TimeSpan(2, 00, 00);
                    sampleCompany.EndOfWaterDay = new TimeSpan(3, 00, 00);

                    var resultCreate = controller.Create(sampleCompany) as TrnWebApiResult<CompanyV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    CompanyV1 createdCompany = resultCreate.Content.Data;

                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    Assert.False(string.IsNullOrEmpty(createdCompany.Id), "Created company hasn't an Id");

                    sampleCompany.Id = createdCompany.Id;
                    AssertObjectsEqual(sampleCompany, createdCompany);

                    var settings = new TrnSearchSettingsV1();

                    var resultLoad = controller.Load(createdCompany.Id, settings) as TrnWebApiResult<TrnDto>;
                    HttpResponseMessage response = resultLoad.ExecuteAsync(CancellationToken.None).Result;
                    CompanyV1 loadedItem = resultLoad.Content.Data.ConvertTo<CompanyV1>();

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    AssertObjectsEqual(createdCompany, loadedItem);

                    var expectedCompany = new CompanyV1()
                    {
                        EndOfElectricDay = loadedItem.EndOfElectricDay,
                        EndOfGasDay = loadedItem.EndOfGasDay,
                        EndOfWaterDay = loadedItem.EndOfWaterDay,
                        TimeZone = loadedItem.TimeZone
                    };

                    settings.AddProperties(MdmProperty.EndOfElectricDay, MdmProperty.EndOfWaterDay, MdmProperty.EndOfGasDay, MdmProperty.TimeZone);

                    resultLoad = controller.Load(createdCompany.Id, settings) as TrnWebApiResult<TrnDto>;
                    response = resultLoad.ExecuteAsync(CancellationToken.None).Result;
                    loadedItem = resultLoad.Content.Data.ConvertTo<CompanyV1>();

                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                    AssertObjectsEqual(expectedCompany, loadedItem);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyV1Controller_CreateUpdate()
        {
            using (var uow = DependencyResolverV1.GetCompanyV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "sinfo");

                    WebFrameworkCompanyV1Controller controller = new WebFrameworkCompanyV1Controller(uow).SetupForTest();

                    CompanyV1 sampleCompany = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompany.Id = null;
                    sampleCompany.Code = "Sample Company Code A";
                    sampleCompany.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompany.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompany.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompany.EndOfElectricDay = new TimeSpan(1, 00, 00);
                    sampleCompany.EndOfGasDay = new TimeSpan(2, 00, 00);
                    sampleCompany.EndOfWaterDay = new TimeSpan(3, 00, 00);

                    var resultCreate = controller.Create(sampleCompany) as TrnWebApiResult<CompanyV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);
                    CompanyV1 createdCompany = resultCreate.Content.Data;

                    Assert.False(string.IsNullOrEmpty(createdCompany.Id), "Created company hasn't Id");

                    sampleCompany.Id = createdCompany.Id;
                    AssertObjectsEqual(sampleCompany, createdCompany);

                    createdCompany.Code = "Sample Company Code B";
                    createdCompany.Description = "New Company Description ";
                    createdCompany.DaylightSavingTime = TrnDaylightSavingTime.Disabled.Wrap(uow.Context);
                    createdCompany.TimeZone = TrnTimeZone.CentralStandardTimeMexico.Wrap(uow.Context);
                    createdCompany.Language = TrnLanguage.EN.Wrap(uow.Context);
                    createdCompany.EndOfElectricDay = new TimeSpan(4, 00, 00);
                    createdCompany.EndOfGasDay = new TimeSpan(5, 00, 00);
                    createdCompany.EndOfWaterDay = new TimeSpan(6, 00, 00);

                    var resultUpdate = controller.Update(createdCompany) as TrnWebApiResult<CompanyV1>;
                    HttpResponseMessage responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreate.StatusCode);

                    var updatedItem = resultUpdate.Content.Data;

                    var resultLoad = controller.Load(createdCompany.Id, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDto>;
                    var response = resultLoad.ExecuteAsync(CancellationToken.None).Result;
                    var loadedItem = resultLoad.Content.Data.ConvertTo<CompanyV1>();

                    AssertObjectsEqual(updatedItem, loadedItem);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetCompanyV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "sinfo");

                    WebFrameworkCompanyV1Controller controller = new WebFrameworkCompanyV1Controller(uow).SetupForTest();

                    CompanyV1 sampleCompanyA = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompanyA.Id = null;
                    sampleCompanyA.Code = "Sample Company Code A";
                    sampleCompanyA.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompanyA.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompanyA.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompanyA.EndOfElectricDay = new TimeSpan(1, 00, 00);
                    sampleCompanyA.EndOfGasDay = new TimeSpan(2, 00, 00);
                    sampleCompanyA.EndOfWaterDay = new TimeSpan(3, 00, 00);

                    var resultCreateA = controller.Create(sampleCompanyA) as TrnWebApiResult<CompanyV1>;
                    HttpResponseMessage responseCreateA = resultCreateA.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreateA.StatusCode);
                    CompanyV1 createdCompanyA = resultCreateA.Content.Data;
                    uow.Context.User.CompanyIdItems.Add(createdCompanyA.Id);

                    CompanyV1 sampleCompanyB = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompanyB.Id = null;
                    sampleCompanyB.Code = "Sample Company Code B";
                    sampleCompanyB.Description = "sample company B";
                    sampleCompanyB.InternalId = "YYYY";
                    sampleCompanyB.ExternalId = "YYYY"; ;
                    sampleCompanyB.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompanyB.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompanyB.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompanyB.EndOfElectricDay = new TimeSpan(6, 00, 00);
                    sampleCompanyB.EndOfGasDay = new TimeSpan(8, 00, 00);
                    sampleCompanyB.EndOfWaterDay = new TimeSpan(9, 00, 00);

                    var resultCreateB = controller.Create(sampleCompanyB) as TrnWebApiResult<CompanyV1>;
                    HttpResponseMessage responseCreateB = resultCreateB.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.Created, responseCreateB.StatusCode);

                    CompanyV1 createdCompanyB = resultCreateB.Content.Data;
                    uow.Context.User.CompanyIdItems.Add(createdCompanyB.Id);

                    Assert.False(string.IsNullOrEmpty(createdCompanyA.Id), "Created company A hasn't an Id");
                    Assert.False(string.IsNullOrEmpty(createdCompanyB.Id), "Created company B hasn't an Id");

                    sampleCompanyA.Id = createdCompanyA.Id;
                    AssertObjectsEqual(sampleCompanyA, createdCompanyA);
                    sampleCompanyB.Id = createdCompanyB.Id;
                    AssertObjectsEqual(sampleCompanyB, createdCompanyB);

                    CompanyV1Filters filters = new CompanyV1Filters();
                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    var resultSearch = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);
                    List<CompanyV1> searchedItems = resultSearch.Content.Data.ConvertTo<List<CompanyV1>>();

                    Assert.True(searchedItems.Count() == 2, "Search did not return created companies");

                    AssertObjectsEqual(createdCompanyA, searchedItems.First(x => x.Id == createdCompanyA.Id));
                    AssertObjectsEqual(createdCompanyB, searchedItems.First(x => x.Id == createdCompanyB.Id));

                    filters.CompanyId = new TrnStringArrayFilter(createdCompanyA.Id);
                    filters.Description = new TrnStringFilter(createdCompanyA.Description);
                    filters.ExternalId = new TrnStringArrayFilter(createdCompanyA.ExternalId);
                    filters.Code = new TrnStringArrayFilter(createdCompanyA.Code);

                    resultSearch = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);
                    searchedItems = resultSearch.Content.Data.ConvertTo<List<CompanyV1>>();

                    Assert.True(searchedItems.Count() == 1, "Search did not return a company");

                    var searchedItem = resultSearch.Content.Data.First().ConvertTo<CompanyV1>();
                    AssertObjectsEqual(createdCompanyA, searchedItem);

                    var expectedCompanyA = new CompanyV1()
                    {
                        EndOfElectricDay = createdCompanyA.EndOfElectricDay,
                        EndOfGasDay = createdCompanyA.EndOfGasDay,
                        EndOfWaterDay = createdCompanyA.EndOfWaterDay,
                        TimeZone = createdCompanyA.TimeZone
                    };

                    settings.AddProperties(MdmProperty.EndOfElectricDay, MdmProperty.EndOfWaterDay, MdmProperty.EndOfGasDay, MdmProperty.TimeZone);

                    resultSearch = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;
                    responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;
                    Assert.Equal(HttpStatusCode.OK, resultSearch.StatusCode);
                    searchedItems = resultSearch.Content.Data.ConvertTo<List<CompanyV1>>();

                    AssertObjectsEqual(expectedCompanyA, searchedItems[0]);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}