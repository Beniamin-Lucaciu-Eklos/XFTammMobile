using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class CompanyProfileServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void CompanyProfileServiceV1_Create()
        {
            using (var uow = new CompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoCompanyProfiles = new CompanyProfileV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyProfileV1Service svcCompanyProfiles = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = uow };
                    CompanyProfileV1 sampleItem = SampleDto.BuildSampleCompanyProfileV1(uow.Context);

                    TrnDataOutcome<CompanyProfileV1> savedItem = svcCompanyProfiles.Create(sampleItem);

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id, MdmProperty.Description);

                    var resultLoad = svcCompanyProfiles.LoadForApi(savedItem.Data.Id, settings) as TrnDataOutcome<TrnDto>;

                    CompanyV1 loadItem = resultLoad.Data.ConvertTo<CompanyV1>();

                    Assert.Equal(sampleItem.Id, loadItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyProfileServiceV1_SearchForApi()
        {
            using (var uow = new CompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyProfileV1DbRepository repoCompanyProfiles = new CompanyProfileV1DbRepository() { UnitOfWork = uow };
                    CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyProfileV1Service svcCompanyProfiles = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = uow };

                    CompanyProfileV1 sampleCompanyProfile = SampleDto.BuildSampleCompanyProfileV1(uow.Context);
                    svcCompanyProfiles.Create(sampleCompanyProfile);

                    var filters = new CompanyProfileV1Filters()
                    {
                        Id = new TrnStringArrayFilter(sampleCompanyProfile.Id)
                    };

                    var settings = new TrnSearchSettingsV1()
                                    .AddProperties(MdmProperty.Id, MdmProperty.Description, $"LinkedCompanies.{MdmProperty.Language}");

                    var resultSearch = svcCompanyProfiles.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;

                    List<CompanyProfileV1> foundItems = resultSearch.Data.ConvertTo<List<CompanyProfileV1>>();

                    foreach (CompanyProfileV1 companyProfile in foundItems)
                        Assert.NotEqual(companyProfile.Id, sampleCompanyProfile.LinkedCompanies.ToList()[0].Id);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyProfileServiceV1_VerifyCompanyProfileHierarchy()
        {
            using (var uow = new CompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    uow.Context.User.CompanyProfileKind = MdmCompanyProfileKind.Owner;

                    CompanyProfileV1DbRepository repoCompanyProfiles = new CompanyProfileV1DbRepository() { UnitOfWork = uow };
                    CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyProfileV1Service svcCompanyProfiles = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = uow };

                    var existingCompanyProfiles = svcCompanyProfiles.Search(true, new CompanyProfileV1Filters(), new TrnSearchSettingsV1());

                    var c1 = new CompanyV1 { InternalId = "AAAA", Description = "Azienda 1" };
                    var c2 = new CompanyV1 { InternalId = "BBBB", Description = "Azienda 2" };
                    var c3 = new CompanyV1 { InternalId = "CCCC", Description = "Azienda 3" };

                    c1 = repoCompanies.Create(c1);
                    c2 = repoCompanies.Create(c2);
                    c3 = repoCompanies.Create(c3);

                    var companyProfile1 = new CompanyProfileV1()
                    {
                        Description = "Holding 1",
                        Kind = MdmCompanyProfileKind.Holding.Wrap(),
                        LinkedCompanies = new List<CompanyV1> { c1 },
                    };

                    var companyProfile2 = new CompanyProfileV1()
                    {
                        Description = "Holding 2",
                        Kind = MdmCompanyProfileKind.Holding.Wrap(),
                        LinkedCompanies = new List<CompanyV1> { c1 },
                    };

                    companyProfile1 = svcCompanyProfiles.Create(companyProfile1).Data;
                    companyProfile2 = svcCompanyProfiles.Create(companyProfile2).Data;

                    Func<List<CompanyProfileV1>, string, bool> Exist = (items, id) =>
                    {
                        return items.Where(x => x.Id == id).Count() == 1;
                    };

                    var resultSearch = svcCompanyProfiles.Search(true, new CompanyProfileV1Filters(), new TrnSearchSettingsV1());

                    AssertTrue(Exist(resultSearch, companyProfile1.Id));
                    AssertTrue(Exist(resultSearch, companyProfile2.Id));
                    AssertTrue(resultSearch.Count() == existingCompanyProfiles.Count() + 5);

                    uow.Context.User.CompanyProfileKind = MdmCompanyProfileKind.Holding;
                    var existingCompanyProfilesForHolding = svcCompanyProfiles.Search(true, new CompanyProfileV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(!Exist(existingCompanyProfilesForHolding, companyProfile1.Id));
                    AssertTrue(!Exist(existingCompanyProfilesForHolding, companyProfile2.Id));
                    AssertTrue(Exist(existingCompanyProfilesForHolding, uow.Context.User.CompanyProfileId));

                    uow.Context.User.CompanyProfileKind = MdmCompanyProfileKind.Holding;
                    uow.Context.User.CompanyProfileId = companyProfile1.Id;

                    resultSearch = svcCompanyProfiles.Search(true, new CompanyProfileV1Filters(), new TrnSearchSettingsV1());
                    AssertTrue(Exist(resultSearch, companyProfile1.Id));
                    AssertTrue(resultSearch.Count() == companyProfile1.LinkedCompanies.Count() + 1);

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void CompanyProfileServiceV1_SearchUnlinked()
        {
            using (var uow = new CompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    uow.Context.User.CompanyProfileKind = MdmCompanyProfileKind.Owner;

                    CompanyProfileV1DbRepository repoCompanyProfiles = new CompanyProfileV1DbRepository() { UnitOfWork = uow };
                    CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyProfileV1Service svcCompanyProfiles = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = uow };

                    int dbCompaniesCount = repoCompanies.Search(new CompanyV1Filters(), new TrnSearchSettingsV1()).Count();

                    var c1 = new CompanyV1 { InternalId = "AAAA", Description = "Azienda 1" };
                    var c2 = new CompanyV1 { InternalId = "BBBB", Description = "Azienda 2" };

                    c1 = repoCompanies.Create(c1);
                    c2 = repoCompanies.Create(c2);

                    var companyProfile = new CompanyProfileV1()
                    {
                        Description = "Test",
                        Kind = MdmCompanyProfileKind.Holding.Wrap(),
                        LinkedCompanies = new List<CompanyV1> { c1 },
                    };

                    companyProfile = svcCompanyProfiles.Create(companyProfile).Data;

                    var filters = new UnlinkedCompanyV1Filters();

                    var resultSearch = svcCompanyProfiles.SearchForUnlinkedForApi(companyProfile.Id, filters, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>;

                    List<CompanyV1> foundItems = resultSearch.Data.ConvertTo<List<CompanyV1>>();

                    AssertTrue(foundItems.Count == 1 + dbCompaniesCount && foundItems.Where(x => x.Id == c2.Id).Count() == 1);

                    filters = new UnlinkedCompanyV1Filters()
                    {
                        Description = new TrnStringFilter(c2.Description)
                    };

                    resultSearch = svcCompanyProfiles.SearchForUnlinkedForApi(companyProfile.Id, filters, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>;

                    foundItems = resultSearch.Data.ConvertTo<List<CompanyV1>>();

                    AssertTrue(foundItems.Count == 1 && foundItems.First().Id == c2.Id);

                    filters = new UnlinkedCompanyV1Filters()
                    {
                        Description = new TrnStringFilter(Guid.NewGuid().ToString())
                    };

                    resultSearch = svcCompanyProfiles.SearchForUnlinkedForApi(companyProfile.Id, filters, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>;

                    foundItems = resultSearch.Data.ConvertTo<List<CompanyV1>>();

                    AssertTrue(foundItems.Count == 0);

                    companyProfile.LinkedCompanies = new List<CompanyV1> { c1, c2 };

                    companyProfile = svcCompanyProfiles.Update(companyProfile).Data;

                    filters = new UnlinkedCompanyV1Filters();

                    resultSearch = svcCompanyProfiles.SearchForUnlinkedForApi(companyProfile.Id, filters, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>;

                    foundItems = resultSearch.Data.ConvertTo<List<CompanyV1>>();

                    AssertTrue(foundItems.Count == dbCompaniesCount);


                    companyProfile.LinkedCompanies = new List<CompanyV1> { c2 };

                    companyProfile = svcCompanyProfiles.Update(companyProfile).Data;

                    resultSearch = svcCompanyProfiles.SearchForUnlinkedForApi(companyProfile.Id, filters, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDtoCollection>;

                    foundItems = resultSearch.Data.ConvertTo<List<CompanyV1>>();

                    AssertTrue(foundItems.Count == 1 + dbCompaniesCount && foundItems.Where(x => x.Id == c1.Id).Count() == 1);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact()]
        public void CompanyProfileServiceV1_Update_Ok()
        {
            using (var uow = new CompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyProfileV1DbRepository repoCompanyProfiles = new CompanyProfileV1DbRepository();
                    CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository();
                    CompanyProfileV1Service svcCompanyProfiles = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = uow };

                    CompanyProfileV1 sampleCompanyProfile = SampleDto.BuildSampleCompanyProfileV1(uow.Context);

                    CompanyV1 company1 = SampleDto.CreateSampleCompany((DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 10).ToString().Substring(5, 4), uow);
                    CompanyV1 company2 = SampleDto.CreateSampleCompany((DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 10).ToString().Substring(5, 4), uow);
                    CompanyV1 sampleCompany = SampleDto.CreateSampleCompany(SampleStorage.SampleORM.SampleIDN, uow);

                    sampleCompanyProfile.LinkedCompanies = new List<CompanyV1>()
                    {
                        sampleCompany,
                        company1,
                        company2
                    };

                    var resultCreate = svcCompanyProfiles.Create(sampleCompanyProfile);

                    CompanyProfileV1 createdItem = resultCreate.Data;

                    SampleDto.CreateSampleAccount(createdItem.Id, uow);
                    SampleDto.CreateSampleOperatorAndLinkToCompanyProfile(sampleCompany.InternalId, createdItem.Id, uow);

                    createdItem.LinkedCompanies = new List<CompanyV1>()
                    {
                        sampleCompany,
                        company1
                    };

                    var resultUpdate = svcCompanyProfiles.Update(createdItem) as TrnDataOutcome<CompanyProfileV1>;

                    CompanyProfileV1 updatedItem = resultUpdate.Data;

                    Assert.True(updatedItem.Id == createdItem.Id);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}