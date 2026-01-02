using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class XMNUDBTest : MdmNonParallelTester
    {
        [Fact]
        public void XMNUDB_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    XMNUEx xmnuExt = SampleORM.BuildSampleXMNUExt();

                    XMNUEx searchedXmnuExt = XMNUDB.SearchForEx(new TrnStringFilter(xmnuExt.DES), new TrnEnumArrayFilter<TrnApplicationKind>(new TrnApplicationKind[] { xmnuExt.APPN }), null, null, null, null, null, null, null, 1, uow).FirstOrDefault();
                    if (NotNullAndEquals(searchedXmnuExt, xmnuExt) == false)
                        throw new InvalidOperationException($"Load XMNUExt fails with APPN: {xmnuExt.APPN}, KMN: {xmnuExt.KMN}");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(XMNUEx a, XMNUEx b)
        {
            return (a != null && b != null &&
                a.APPN == b.APPN &&
                a.KMN == b.KMN &&
                a.KMNP.IsNullOrWhiteSpace() == b.KMNP.IsNullOrWhiteSpace() &&
                a.DES.IsNullOrWhiteSpace() == b.DES.IsNullOrWhiteSpace() &&
                a.URL.IsNullOrWhiteSpace() == b.URL.IsNullOrWhiteSpace() &&
                a.LKSSM.IsNullOrWhiteSpace() == b.LKSSM.IsNullOrWhiteSpace() &&
                a.LKSSG.IsNullOrWhiteSpace() == b.LKSSG.IsNullOrWhiteSpace() &&
                a.LKSST.IsNullOrWhiteSpace() == b.LKSST.IsNullOrWhiteSpace() &&
                a.LKSSL.IsNullOrWhiteSpace() == b.LKSSL.IsNullOrWhiteSpace() &&
                a.LKSSN.IsNullOrWhiteSpace() == b.LKSSN.IsNullOrWhiteSpace() &&
                a.LMO.IsNullOrWhiteSpace() == b.LMO.IsNullOrWhiteSpace() &&
                a.FAB == b.FAB);
        }
    }
}
