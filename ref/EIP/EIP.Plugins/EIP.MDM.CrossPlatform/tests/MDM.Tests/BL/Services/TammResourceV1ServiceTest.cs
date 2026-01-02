using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammResources;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class TammResourceV1ServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void TammResourceV1Service_SearchForWfm()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoUserResources = new TammResourceV1DbRepository() { UnitOfWork = uow };
                    TammResourceV1EnumRepository repoGeneralResources = new TammResourceV1EnumRepository() { UnitOfWork = uow };

                    TammResourceV1Service svcTammResources = new TammResourceV1Service(repoGeneralResources, repoUserResources)
                    { UnitOfWork = uow };

                    var items = svcTammResources.SearchForWfm(new TrnSearchSettingsV1());
                    Assert.True(items.Info.Count == 1);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
