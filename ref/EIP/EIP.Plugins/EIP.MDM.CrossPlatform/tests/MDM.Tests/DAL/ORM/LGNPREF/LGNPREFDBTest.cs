using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNPREF;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class LGNPREFDBTest : MdmNonParallelTester
    {
        [Fact]
        public void LGNPREFDB_CreateUpdateLoadExistsSearchDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var keyLgn = SampleORM.GetContextUserLGNKEY(uow.Context);

                    LGNPREF lgnpref = SampleORM.BuildSampleLGNPREF(uow.Context);

                    if (!NotNullAndEquals(lgnpref, LGNPREFDB.Create(lgnpref, uow)))
                        throw new InvalidOperationException("Create LGNPREF failed");

                    lgnpref.VPREF = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
                    if (!NotNullAndEquals(lgnpref, LGNPREFDB.Update(lgnpref, lgnpref, uow)))
                        throw new InvalidOperationException("Update LGNPREF failed");

                    LGNPREF select = LGNPREFDB.Load(lgnpref, uow);
                    if (!NotNullAndEquals(lgnpref, select))
                        throw new InvalidOperationException("LGNPREF is not equal to LGNPREF in DB");

                    if (!LGNPREFDB.Exists(lgnpref, uow))
                        throw new InvalidOperationException("LGNPREF not exists in DB");

                    bool found = false;

                    LGNPREFDB.Search(lgnpref.IDH, lgnpref.KLGN, null, null, null, new TrnStringFilter(lgnpref.TPREF), 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(lgnpref, x));
                    if (!found)
                        throw new InvalidOperationException("LGNPREF was not found by Search method");

                    found = false;
                    LGNPREFDB.Search(lgnpref.IDH, lgnpref.KLGN, new TrnModelKeyArrayFilter<LGNPREFKEY>(lgnpref, uow.Encryptor), null, null, null, 0, uow)
                        .ForEach(x => found |= NotNullAndEquals(lgnpref, x));
                    if (!found)
                        throw new InvalidOperationException("LGNPREF was not found by Search method");

                    found = false;
                    LGNPREFDB.Search(lgnpref.IDH, lgnpref.KLGN, new TrnModelKeyArrayFilter<LGNPREFKEY>(lgnpref, uow.Encryptor), null, null, new TrnStringFilter(lgnpref.TPREF), 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(lgnpref, x));
                    if (!found)
                        throw new InvalidOperationException("LGNPREF was not found by Search method");

                    if (LGNPREFDB.Delete(lgnpref, uow) != 1)
                        throw new InvalidOperationException("Delete LGNPREF failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(LGNPREF a, LGNPREF b)
        {
            return (a != null && b != null &&
                a.IDH.Equals(b.IDH) &&
                a.KLGN.Equals(b.KLGN) &&
                a.TPREF.Equals(b.TPREF) &&
                a.VPREF.Equals(b.VPREF));
        }
    }
}
