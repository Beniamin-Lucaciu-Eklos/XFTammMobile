using System;
using System.Linq;
using System.Text.RegularExpressions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class SINFODBTest : MdmNonParallelTester
    {
        [Fact]
        public void SINFODB_Search()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFO companyA = new SINFO()
                    {
                        IDN = "AAAA",
                        DNE1 = "CompanyAAAA",
                        IDNEX = "AAAA1206",
                        DISCO = "AAAA1206",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.IT,
                        TMZ = CrossPlatform.Core.Abstractions.TrnTimeZone.UTC,
                        LHC = CrossPlatform.Core.Abstractions.TrnDaylightSavingTime.Europe,
                        OFG = 23,
                        OFE = 1,
                        OFH = 2,
                    };

                    SINFOC sinfoc_A = new SINFOC();
                    sinfoc_A.TYCO = MdmCompanyProfileKind.Company;
                    sinfoc_A.DHIE = companyA.DNE1;
                    sinfoc_A.IDH = SampleORM.SampleIDH;
                    sinfoc_A = SINFOCDB.Create(sinfoc_A, uow);

                    SINFOH sinfoh_A = new SINFOH();
                    sinfoh_A.IDN = companyA.IDN;
                    sinfoh_A.IDH = SampleORM.SampleIDH;
                    sinfoh_A = SINFOHDB.Create(sinfoh_A, uow);

                    var createdCompanyA = SINFODB.Create(companyA, uow);

                    SINFO companyB = new SINFO()
                    {
                        IDN = "BBBB",
                        DNE1 = "CompanyBBBB",
                        IDNEX = "BBBB1206",
                        DISCO = "BBBB1206",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.IT,
                        TMZ = CrossPlatform.Core.Abstractions.TrnTimeZone.UTC,
                        LHC = CrossPlatform.Core.Abstractions.TrnDaylightSavingTime.Europe,
                        OFG = 23,
                        OFE = 3,
                        OFH = 4,
                    };

                    SINFOC sinfoc_B = new SINFOC();
                    sinfoc_B.TYCO = MdmCompanyProfileKind.Company;
                    sinfoc_B.DHIE = companyB.DNE1;
                    sinfoc_B.IDH = SampleORM.SampleIDH;
                    sinfoc_B = SINFOCDB.Create(sinfoc_B, uow);

                    SINFOH sinfoh_B = new SINFOH();
                    sinfoh_B.IDN = companyB.IDN;
                    sinfoh_B.IDH = SampleORM.SampleIDH;
                    sinfoh_B = SINFOHDB.Create(sinfoh_B, uow);

                    var createdCompanyB = SINFODB.Create(companyB, uow);

                    var sinfoesSearchCompanies = SINFODB.Search(null, null, null, new TrnStringFilter(SampleORM.SampleIDH), null, 0, uow);

                    foreach (var item in sinfoesSearchCompanies)
                    {
                        if (item.IDN == createdCompanyA.IDN)
                            AssertObjectsEqual(createdCompanyA, item);

                        else if (item.IDN == createdCompanyB.IDN)
                            AssertObjectsEqual(createdCompanyB, item);
                    }

                    var sinfoesSearchCompany = SINFODB.Search(new TrnStringArrayFilter(companyA.IDN), new TrnStringArrayFilter(companyA.IDNEX),
                                                              new TrnStringArrayFilter(companyA.DISCO), new TrnStringFilter(SampleORM.SampleIDH),
                                                              new TrnStringFilter(companyA.DNE1), 0, uow);

                    if (sinfoesSearchCompany.Count() == 1)
                    {
                        var searchedItem = sinfoesSearchCompany.First();
                        AssertObjectsEqual(companyA, createdCompanyA);
                    }
                    else
                    {
                        Assert.True(false, "Search did not return a company");
                    }
                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void SINFODB_GetIDNFilter()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                string idhTest = "03";

                string multiIdnTest = string.Empty;
                string multiIdnExpectedRes = " AND TEST.IDN IN (select distinct SINFO.IDN from SINFO inner join SINFOH on SINFOH.IDN = SINFO.IDN inner join SINFOC on SINFOC.IDH = SINFOH.IDH and SINFOH.IDH = '03') ";
                string idnRes = SINFODB.GetIDNFilter(idhTest, multiIdnTest, "TEST");
                if (!Regex.Replace(idnRes.ToLower(), @"\s+", string.Empty).Equals(Regex.Replace(multiIdnExpectedRes.ToLower(), @"\s+", string.Empty)))
                    throw new InvalidOperationException("GetIDNFilter test #1");

                string singleIdnTest = "0011";
                string singlednExpectedRes = " AND TEST.IDN IN (select distinct SINFO.IDN from SINFO inner join SINFOH on SINFOH.IDN = SINFO.IDN inner join SINFOC on SINFOC.IDH = SINFOH.IDH and SINFOH.IDH = '03' and SINFO.IDN = '0011') ";
                idnRes = SINFODB.GetIDNFilter(idhTest, singleIdnTest, "TEST");
                if (!Regex.Replace(idnRes.ToLower(), @"\s+", string.Empty).Equals(Regex.Replace(singlednExpectedRes.ToLower(), @"\s+", string.Empty)))
                    throw new InvalidOperationException("GetIDNFilter test #2");
            }
        }

        [Fact]
        public void SINFODB_CreateLoadUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFO company = new SINFO()
                    {
                        IDN = "AAAA",
                        DNE1 = "CompanyAAAA",
                        IDNEX = "AAAA1206",
                        DISCO = "AAAA1206",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.IT,
                        TMZ = CrossPlatform.Core.Abstractions.TrnTimeZone.UTC,
                        LHC = CrossPlatform.Core.Abstractions.TrnDaylightSavingTime.Europe,
                        OFG = 23,
                        OFE = 0,
                        OFH = 0,
                    };

                    var createdCompany = SINFODB.Create(company, uow);
                    AssertObjectsEqual(company, createdCompany);

                    var loadedCompany = SINFODB.Load(company, uow);
                    AssertObjectsEqual(company, loadedCompany);

                    company.DNE1 = "CompanyBBBB";
                    company.IDNEX = "BBBB1206";
                    company.DISCO = "BBBB1206";
                    company.LNG = CrossPlatform.Core.Abstractions.TrnLanguage.EN;
                    company.TMZ = CrossPlatform.Core.Abstractions.TrnTimeZone.UTC;
                    company.LHC = CrossPlatform.Core.Abstractions.TrnDaylightSavingTime.Europe;
                    company.OFG = 22;
                    company.OFE = 0;
                    company.OFH = 0;

                    var updatedCompany = SINFODB.Update(company, uow);
                    AssertObjectsEqual(company, updatedCompany);

                    int affectedRowsCount = SINFODB.Delete(company, uow);
                    Assert.Equal(1, affectedRowsCount);

                    var loadedDeletedCompany = SINFODB.Load(company, uow);
                    Assert.Null(loadedDeletedCompany);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}