using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class QuarterHourLoadProfileV1DbRepositoryTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData(MdmServiceKind.Gas)]
        [InlineData(MdmServiceKind.Electric)]
        public void QuarterHourLoadProfileV1DbRepository_SearchMonthly(MdmServiceKind serviceKind)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                QuarterHourLoadProfileV1DbRepository repoQuarterHourLoadProfile = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };

                var monthlyConstraints = new MonthlyLoadProfileV1Constraints
                {
                    Service = serviceKind,
                    Granularity = MdmLoadProfileGranularity.QuarterHourly,
                    PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export,
                    YearFrom = 2019,
                    YearTo = 2019,
                    MonthFrom = 1,
                    MonthTo = 2,
                };

                var keySinfo = new SINFOKEY() { IDN = SampleORM.SampleIDN };
                var id = keySinfo.GetId(uow.Context.Encryptor);

                var monthlyFilters = new MonthlyLoadProfileV1Filters
                {
                    CompanyId = new TrnStringArrayFilter(id),
                };

                var searchSettings = new WebApi.Query.V1.TrnSearchSettingsV1 { MaxItems = 0 };

                var monthlyLoadProfileV1List = repoQuarterHourLoadProfile.SearchMonthly(monthlyConstraints, monthlyFilters, searchSettings);
            }
        }
    }
}
