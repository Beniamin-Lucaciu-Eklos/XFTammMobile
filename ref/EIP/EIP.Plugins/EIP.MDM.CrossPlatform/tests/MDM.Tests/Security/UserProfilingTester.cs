using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Security
{
    [Collection(NonParallelCollection)]
    public class UserProfilingTester : MdmNonParallelTester
    {
        [Fact]
        public void TestApplyAllowedCompanies()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var allowedComanies = new List<string> { "Company1", "Company2" };

                uow.Context.User.CompanyIdItems.Clear();
                uow.Context.User.CompanyIdItems.AddRange(allowedComanies);

                Func<TrnStringArrayFilter, bool> HasNotAllowedCompanies = (filter) =>
                {
                    return filter.Value.Where(x => !allowedComanies.Contains(x)).Count() > 0;
                };

                string companyValue = allowedComanies.First();
                var companyId = new TrnStringArrayFilter(companyValue);
                companyId = MdmV1Service<IMdmUnitOfWork>.ApplyAllowedCompanies(companyId, uow.Context);

                AssertTrue(companyId.IsApplicable());
                Assert.False(HasNotAllowedCompanies(companyId));
                AssertTrue(companyId.Value.Count == 1 && companyId.Value.First() == companyValue);

                companyValue = "notallowed";
                companyId = new TrnStringArrayFilter(companyValue);
                companyId = MdmV1Service<IMdmUnitOfWork>.ApplyAllowedCompanies(companyId, uow.Context);

                AssertTrue(companyId.IsApplicable());
                Assert.False(HasNotAllowedCompanies(companyId));
                AssertTrue(companyId.Value.Count == allowedComanies.Count);

                companyValue = allowedComanies.First();
                companyId = new TrnStringArrayFilter(companyValue, "notallowed");
                companyId = MdmV1Service<IMdmUnitOfWork>.ApplyAllowedCompanies(companyId, uow.Context);

                AssertTrue(companyId.IsApplicable());
                Assert.False(HasNotAllowedCompanies(companyId));
                AssertTrue(companyId.Value.Count == 1 && companyId.Value.First() == companyValue);

                companyId = null;
                companyId = MdmV1Service<IMdmUnitOfWork>.ApplyAllowedCompanies(companyId, uow.Context);
                AssertTrue(companyId.IsApplicable());
                Assert.False(HasNotAllowedCompanies(companyId));
                AssertTrue(companyId.Value.Count == allowedComanies.Count);
            }
        }
    }
}