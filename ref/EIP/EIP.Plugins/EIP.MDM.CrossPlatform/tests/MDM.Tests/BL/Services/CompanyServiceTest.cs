using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class CompanyServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void CompanyServiceV1_CreateLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "sinfo");

                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyV1Service svcCompanies = new CompanyV1Service(repoCompanies) { UnitOfWork = uow };

                    CompanyV1 sampleCompany = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompany.Id = null;
                    sampleCompany.Code = "Sample Company Code A";
                    sampleCompany.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompany.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompany.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompany.EndOfElectricDay = new TimeSpan(23, 0, 0);
                    sampleCompany.EndOfGasDay = new TimeSpan(22, 0, 0);
                    sampleCompany.EndOfWaterDay = new TimeSpan(21, 0, 0);

                    var createdItem = svcCompanies.Create(sampleCompany).Data;


                    Assert.False(string.IsNullOrEmpty(createdItem.Id), "Created company hasn't an ID");

                    sampleCompany.Id = createdItem.Id;
                    AssertObjectsEqual(sampleCompany, createdItem);

                    var settings = new TrnSearchSettingsV1();

                    var load = svcCompanies.LoadForApi(createdItem.Id, settings);
                    CompanyV1 loadedItem = load.Data.ConvertTo<CompanyV1>();
                    AssertObjectsEqual(createdItem, loadedItem);

                    settings.AddProperties(MdmProperty.EndOfElectricDay, MdmProperty.EndOfWaterDay, MdmProperty.EndOfGasDay, MdmProperty.TimeZone);

                    var expectedCompany = new CompanyV1()
                    {
                        EndOfElectricDay = loadedItem.EndOfElectricDay,
                        EndOfGasDay = loadedItem.EndOfGasDay,
                        EndOfWaterDay = loadedItem.EndOfWaterDay,
                        TimeZone = loadedItem.TimeZone
                    };

                    load = svcCompanies.LoadForApi(createdItem.Id, settings);
                    loadedItem = load.Data.ConvertTo<CompanyV1>();
                    AssertObjectsEqual(expectedCompany, loadedItem);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyServiceV1_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "sinfo");

                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyV1Service svcCompanies = new CompanyV1Service(repoCompanies) { UnitOfWork = uow };

                    CompanyV1 sampleCompanyA = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompanyA.Id = null;
                    sampleCompanyA.Code = "Sample Company Code A";
                    sampleCompanyA.Description = "sample company A";
                    sampleCompanyA.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompanyA.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompanyA.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompanyA.EndOfElectricDay = new TimeSpan(23, 0, 0);
                    sampleCompanyA.EndOfGasDay = new TimeSpan(22, 0, 0);
                    sampleCompanyA.EndOfWaterDay = new TimeSpan(21, 0, 0);

                    var createdItemA = svcCompanies.Create(sampleCompanyA).Data;

                    CompanyV1 sampleCompanyB = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompanyB.Id = null;
                    sampleCompanyB.Code = "Sample Company Code B";
                    sampleCompanyB.Description = "sample company B";
                    sampleCompanyB.InternalId = "YYYY";
                    sampleCompanyB.ExternalId = "YYYY";
                    sampleCompanyB.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompanyB.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompanyB.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompanyB.EndOfElectricDay = new TimeSpan(23, 0, 0);
                    sampleCompanyB.EndOfGasDay = new TimeSpan(22, 0, 0);
                    sampleCompanyB.EndOfWaterDay = new TimeSpan(21, 0, 0);

                    var createdItemB = svcCompanies.Create(sampleCompanyB).Data;

                    Assert.False(string.IsNullOrEmpty(createdItemA.Id), "Created company A hasn't an ID");
                    Assert.False(string.IsNullOrEmpty(createdItemB.Id), "Created company B hasn't an ID");

                    sampleCompanyA.Id = createdItemA.Id;
                    AssertObjectsEqual(sampleCompanyA, createdItemA);

                    sampleCompanyB.Id = createdItemB.Id;
                    AssertObjectsEqual(sampleCompanyB, createdItemB);

                    CompanyV1Filters filters = new CompanyV1Filters();
                    TrnSearchSettingsV1 settings = new TrnSearchSettingsV1();

                    var resultSearchCompanies = svcCompanies.Search(false, filters, settings);

                    Assert.True(resultSearchCompanies.Count() == 2, "Search didn't return two companies");

                    AssertObjectsEqual(createdItemA, resultSearchCompanies.First(x => x.Id == createdItemA.Id));
                    AssertObjectsEqual(createdItemB, resultSearchCompanies.First(x => x.Id == createdItemB.Id));

                    filters.CompanyId = new TrnStringArrayFilter(createdItemA.Id);
                    filters.Description = new TrnStringFilter(createdItemA.Description);
                    filters.ExternalId = new TrnStringArrayFilter(createdItemA.ExternalId);
                    filters.Code = new TrnStringArrayFilter(createdItemA.Code);

                    resultSearchCompanies = svcCompanies.Search(false, filters, settings);

                    Assert.True(resultSearchCompanies.Count() == 1, "Search didn't return one company");

                    AssertObjectsEqual(createdItemA, resultSearchCompanies[0]);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyServiceV1_Update()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "sinfo");

                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyV1Service svcCompanies = new CompanyV1Service(repoCompanies) { UnitOfWork = uow };

                    CompanyV1 sampleCompanyA = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompanyA.Id = null;
                    sampleCompanyA.Code = "Sample Company Code A";
                    sampleCompanyA.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompanyA.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompanyA.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompanyA.EndOfElectricDay = new TimeSpan(23, 0, 0);
                    sampleCompanyA.EndOfGasDay = new TimeSpan(22, 0, 0);
                    sampleCompanyA.EndOfWaterDay = new TimeSpan(21, 0, 0);

                    var createdItem = svcCompanies.Create(sampleCompanyA).Data;

                    Assert.False(string.IsNullOrEmpty(createdItem.Id), "Created company hasn't an ID");

                    sampleCompanyA.Id = createdItem.Id;
                    AssertObjectsEqual(sampleCompanyA, createdItem);

                    CompanyV1 sampleCompanyB = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                    sampleCompanyB.Id = createdItem.Id;
                    sampleCompanyB.Code = "Sample Company Code B";
                    sampleCompanyB.Description = "sample company B";
                    sampleCompanyB.ExternalId = "YYYY";
                    sampleCompanyB.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                    sampleCompanyB.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                    sampleCompanyB.Language = TrnLanguage.IT.Wrap(uow.Context);
                    sampleCompanyB.EndOfElectricDay = new TimeSpan(23, 0, 0);
                    sampleCompanyB.EndOfGasDay = new TimeSpan(22, 0, 0);
                    sampleCompanyB.EndOfWaterDay = new TimeSpan(21, 0, 0);

                    svcCompanies.Update(sampleCompanyB);

                    var updatedItem = svcCompanies.LoadForApi(sampleCompanyB.Id, new TrnSearchSettingsV1()).Data.ConvertTo<CompanyV1>();

                    AssertObjectsEqual(sampleCompanyB, updatedItem);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyServiceV1_EnqueueExcelReport()
        {
            CompanyServiceV1_EnqueueReport(TrnWebApiFileKind.Excel);
        }

        [Fact]
        public void CompanyServiceV1_EnqueuePdfReport()
        {
            CompanyServiceV1_EnqueueReport(TrnWebApiFileKind.Pdf);
        }

        [Fact]
        public void CompanyServiceV1_EnqueueXmlReport()
        {
            CompanyServiceV1_EnqueueReport(TrnWebApiFileKind.Xml);
        }

        [Fact]
        public void CompanyServiceV1_EnqueueCsvReport()
        {
            CompanyServiceV1_EnqueueReport(TrnWebApiFileKind.Csv);
        }

        private void CompanyServiceV1_EnqueueReport(TrnWebApiFileKind fileKind)
        {
            using (CompanyV1UnitOfWork uow = DependencyResolverV1.GetCompanyV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var filters = new CompanyV1Filters();

                    var settings = new TrnReportSettingsV1()
                    {
                        FileKind = fileKind,
                        Target = TrnOperationTarget.ReportForDownload,
                        Properties = new TrnPropertyInfo[]
                        {
                                new TrnPropertyInfo(MdmProperty.Id, "Id from Client"),
                                new TrnPropertyInfo(MdmProperty.DaylightSavingTime, "DaylightSavingTime from Client"),
                                new TrnPropertyInfo(MdmProperty.Description, "Description from Client"),
                                new TrnPropertyInfo(MdmProperty.ExternalId, "ExternalId from Client"),
                                new TrnPropertyInfo(MdmProperty.EndOfGasDay, null),
                                new TrnPropertyInfo(MdmProperty.Language, "Language from Client"),
                                new TrnPropertyInfo("Language.Description", "Language Description from Client"),
                                new TrnPropertyInfo("Language.Value", "Language Value from Client"),
                                new TrnPropertyInfo(MdmProperty.TimeZone, null)
                        }
                    };

                    var result = uow.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings, null, null, false);

                    SwMassiveOperationInfoV1 operationInfo = result.Data;
                    Assert.Equal(TrnOperationStatus.ProcessedWithSuccess, operationInfo.Status.Value);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}