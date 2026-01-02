using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class LGNNTDBTest : MdmNonParallelTester
    {
        [Fact]
        public void LGNNTDB_CreateUpdateLoadSearchDeleteLGGNT()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    LGNNT lgnnt = SampleORM.BuildSampleLGNNT(uow.Context);

                    if (!NotNullAndEquals(lgnnt, LGNNTDB.Create(lgnnt, uow)))
                        throw new InvalidOperationException("Create LGNNT failed");

                    lgnnt.FRDNT = true;
                    if (LGNNTDB.Update(lgnnt, lgnnt, uow) == null)
                        throw new InvalidOperationException("Update LGNNT failed");

                    if (!NotNullAndEquals(lgnnt, LGNNTDB.Load(lgnnt, uow)))
                        throw new InvalidOperationException("LGNNT is not equal to LGNNT in DB");

                    bool found = false;
                    LGNNTDB.Search(lgnnt.IDH, lgnnt.KLGN, new TrnStringArrayFilter( lgnnt.PLG), new TrnDateTimeFilter(lgnnt.DTNT), new TrnStringFilter(lgnnt.MSGNT), new TrnEnumArrayFilter<TrnNotificationArea>(lgnnt.TYPNT), new TrnEnumArrayFilter<TrnNotificationDetail>(lgnnt.DETNT), new TrnBooleanFilter(lgnnt.FRDNT), 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(lgnnt, x));
                    if (!found)
                        throw new InvalidOperationException("LGNNT was not found by Search method");

                    if (LGNNTDB.Delete(lgnnt, uow) != 1)
                        throw new InvalidOperationException("Delete LGNNT failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(LGNNT a, LGNNT b)
        {
            return a != null && b != null
                    && a.IDH == b.IDH
                    && a.KLGN == b.KLGN
                    && a.DTNT.GetDbValue(StringDateMode.yyyyMMddHHmmss).Equals(b.DTNT.GetDbValue(StringDateMode.yyyyMMddHHmmss))
                    && a.TYPNT.Equals(b.TYPNT)
                    && a.FRDNT == b.FRDNT
                    && a.MSGNT == b.MSGNT;
        }
    }
}