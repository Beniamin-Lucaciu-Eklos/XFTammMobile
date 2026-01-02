using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMAINPROP;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class XMAINPROPDBTest : MdmNonParallelTester
    {
        [Fact]
        public void XMAINPROPDB_Load()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                XMAINPROP xmainprop = SampleORM.BuildSampleXMAINPROP();

                Assert.True(NotNullAndEquals(xmainprop, XMAINPROPDB.Load(xmainprop.PARAM, uow)),
                                "Updated XMAINPROP differs from the loaded XMAINPROP");
            }
        }

        private bool NotNullAndEquals(XMAINPROP a, XMAINPROP b)
        {
            return (a != null && b != null &&
                !a.PARAM.IsNullOrWhiteSpace() &&
                !b.PARAM.IsNullOrWhiteSpace() &&
                a.PARAM.Equals(b.PARAM));
        }
    }
}
