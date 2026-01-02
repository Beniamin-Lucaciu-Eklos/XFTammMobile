using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.AccessLogs;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class UserAccessLogV1EIPRepositoryTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only (test EIP.AUTH feature)")]
        public void UserAccessLogV1EIPRepository_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.PerformSampleLogin(uow);

                    uow.Context.User.Token = SampleDto.SampleToken;

                    UserAccessLogV1EIPRepository repoUserAccessLogs = new UserAccessLogV1EIPRepository() { UnitOfWork = uow };

                    var filters = new UserAccessLogV1Filters();

                    filters.LoginDate = new TrnDateTimeFilter()
                    {
                        Mode = TrnFilterMode.Between,
                        FromValue = DateTime.Now.AddDays(-2),
                        ToValue = DateTime.Now
                    };

                    List<UserAccessLogV1> items = repoUserAccessLogs.Search(filters, null);

                    Assert.True(items != null && items.Count > 0);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}