using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XCHANGELOG;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class XCHANGELOGDBTest : MdmNonParallelTester
    {
        [Fact]
        public void XCHANGELOGDB_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                //Note: table XCHANGELOG has at least one row insereted for TAMM application
                List<XCHANGELOG> changelogList = XCHANGELOGDB.Search(new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Web), null, null, new TrnEnumArrayFilter<TrnLanguage>(TrnLanguage.IT), 1000, uow);
                Assert.True(changelogList != null && changelogList.Count > 0, "Search XCHANGELOG failed");
            }
        }
    }
}
