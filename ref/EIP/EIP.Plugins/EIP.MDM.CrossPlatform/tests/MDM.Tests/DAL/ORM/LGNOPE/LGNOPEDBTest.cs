using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class LGNOPEDBTest : MdmNonParallelTester
    {
        [Fact]
        public void LGNOPEDB_LoadSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    LGNOPE lgnope = SampleORM.BuildSampleLGNOPE();

                    if (!NotNullAndEquals(lgnope, LGNOPEDB.Create(lgnope, uow)))
                        throw new InvalidOperationException("Create LGNOPE failed!");

                    if (!NotNullAndEquals(lgnope, LGNOPEDB.Load(lgnope, uow)))
                        throw new InvalidOperationException($"No LGNOPE found for IDH: {lgnope.IDH}, IDN: {lgnope.IDN}, KLGN: {lgnope.KLGN}");

                    bool found = false;
                    LGNOPEDB.Search(new TrnStringFilter(lgnope.IDH), new TrnStringFilter(lgnope.KLGN), null, null, 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(lgnope, x));
                    if (!found)
                        throw new InvalidOperationException("LGNOPE was not found by Search method");

                    if (LGNOPEDB.Delete(lgnope, uow) != 1)
                        throw new InvalidOperationException("Delete LGNOPE failed");

                    if (!NotNullAndEquals(lgnope, LGNOPEDB.Create(lgnope, uow)))
                        throw new InvalidOperationException("Create LGNOPE failed!");

                    if (LGNOPEDB.DeleteByUser(new LGNKEY { IDH = lgnope.IDH, KLGN = lgnope.KLGN, KAUTH = SampleORM.SampleKAUTH }, uow) == 0)
                        throw new InvalidOperationException("Delete LGNOPE failed");

                    inTransaction.Cancel = true;
                });
            }
        }

        private bool NotNullAndEquals(LGNOPE a, LGNOPE b)
        {
            return a != null && b != null
                    && a.IDH == b.IDH
                    && a.KLGN == b.KLGN
                    && a.IDN == b.IDN
                    && a.KOP == b.KOP;
        }
    }
}