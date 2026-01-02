using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGCTLP;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class LGCTLPDBTest : MdmNonParallelTester
    {
        [Fact]
        public void LGCTLPDB_CreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    LGCTLP lgctlp = SampleORM.BuildSampleLGCTLP(uow.Context);

                    if (!NotNullAndEquals(lgctlp, LGCTLPDB.Create(lgctlp, uow)))
                        throw new InvalidOperationException("Create LGCTLP failed!");

                    if (!NotNullAndEquals(lgctlp, LGCTLPDB.Load(lgctlp, uow)))
                        throw new InvalidOperationException("LGCTLP is not equal to LGCTLP in DB");

                    bool found = false;
                    LGCTLPDB.Search(lgctlp.IDH, lgctlp.KLGN, new TrnStringArrayFilter(new string[] { lgctlp.IDCTL }), 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(lgctlp, x));
                    if (!found)
                        throw new InvalidOperationException("LGCTLP was not found by Search method");

                    lgctlp.VALP = "Updated VALP";
                    if (!NotNullAndEquals(lgctlp, LGCTLPDB.Update(lgctlp, lgctlp, uow)))
                        throw new InvalidOperationException("Update LGCTLP failed!");

                    if (LGCTLPDB.Delete(lgctlp, uow) != 1)
                        throw new InvalidOperationException("Delete LGCTLP failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(LGCTLP a, LGCTLP b)
        {
            return (a != null && b != null &&
                a.IDH.Equals(b.IDH) &&
                a.KLGN.Equals(b.KLGN) &&
                a.IDCTL.Equals(b.IDCTL) &&
                a.IDEL.Equals(b.IDEL) &&
                a.TYPP.Equals(b.TYPP) &&
                a.VALP.Equals(b.VALP));
        }
    }
}