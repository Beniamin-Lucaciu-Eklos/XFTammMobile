using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
//using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class CompanyRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void CompanyRepositoryV1_Create()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    CompanyV1 sampleCompany = SampleDto.BuildSampleCompanyV1(null, uow.Context);

                    repoCompanies.Create(sampleCompany);
                    CompanyV1 savedCompany = repoCompanies.Load(sampleCompany.Id);

                    AssertObjectsEqual(sampleCompany, savedCompany);
                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void CompanyRepositoryV1_TestMapping()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                CompanyV1 sampleCompany = SampleDto.BuildSampleCompanyV1(null, uow.Context);
                sampleCompany.Code = "Sample Company Code";
                sampleCompany.EndOfElectricDay = new TimeSpan(1, 00, 00);
                sampleCompany.EndOfGasDay = new TimeSpan(2, 00, 00);
                sampleCompany.EndOfWaterDay = new TimeSpan(3, 00, 00);
                sampleCompany.DaylightSavingTime = TrnDaylightSavingTime.Europe.Wrap(uow.Context);
                sampleCompany.TimeZone = TrnTimeZone.UTC.Wrap(uow.Context);
                sampleCompany.Language = TrnLanguage.IT.Wrap(uow.Context);

                SINFO mappedCompanyToSinfo = CompanyV1MappingHelper.MapCompanyV1(sampleCompany, uow.Context);
                CompanyV1 mappedSinfoToCompany = CompanyV1MappingHelper.MapCompanyV1(mappedCompanyToSinfo, uow.Context);

                AssertObjectsEqual(sampleCompany, mappedSinfoToCompany);
            }
        }
    }
}