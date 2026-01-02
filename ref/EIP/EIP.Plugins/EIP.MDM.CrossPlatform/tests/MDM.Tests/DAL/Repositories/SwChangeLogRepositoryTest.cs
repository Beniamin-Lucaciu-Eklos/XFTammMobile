using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwChangeLogs;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class SwChangeLogRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void SwChangeLogV1_Create()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SwChangeLogV1DbRepository repoChangeLog = new SwChangeLogV1DbRepository() { UnitOfWork = uow };

                    var filters = new SwChangeLogV1Filters();

                    var settings = new TrnSearchSettingsV1()
                    {
                        MaxItems = 1000
                    };

                    List<SwChangeLogV1> savedChangeLogIT = repoChangeLog.Search(filters, new TrnEnumArrayFilter<TrnLanguage>(TrnLanguage.IT), settings);

                    List<SwChangeLogV1> savedChangeLogEN = repoChangeLog.Search(filters, new TrnEnumArrayFilter<TrnLanguage>(TrnLanguage.EN), settings);

                    Assert.True(savedChangeLogEN != null && savedChangeLogIT != null && savedChangeLogIT.Count == savedChangeLogEN.Count);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}