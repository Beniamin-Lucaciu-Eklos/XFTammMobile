using System;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGXMNUP;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class LGXMNUPDBTest : MdmNonParallelTester
    {
        [Fact]
        public void LGXMNUP_CreateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    LGXMNUP lgxmnup = SampleORM.BuildSampleLGXMNUP();
                    LGXMNUP lgxmnupKey = new LGXMNUP()
                    {
                        IDH = lgxmnup.IDH,
                        KLGN = lgxmnup.KLGN,
                        APPN = lgxmnup.APPN,
                        KMN = lgxmnup.KMN
                    };

                    if (!NotNullAndEquals(lgxmnup, LGXMNUPDB.Create(lgxmnup, uow)))
                        throw new InvalidOperationException("Create LGXMNUP failed");

                    if (LGXMNUPDB.Delete(lgxmnupKey, uow) != 1)
                        throw new InvalidOperationException("Delete LGXMNUP failed");

                    inTransaction.Cancel = true;
                });
            }
        }

        private bool NotNullAndEquals(LGXMNUP a, LGXMNUP b)
        {
            return a != null && b != null &&
                a.IDH.Equals(b.IDH) &&
                a.KLGN.Equals(b.KLGN) &&
                a.KMN == b.KMN;
        }
    }
}