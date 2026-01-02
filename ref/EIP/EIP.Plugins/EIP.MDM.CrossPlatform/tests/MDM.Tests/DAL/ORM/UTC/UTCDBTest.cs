using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class UTCDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestUTCCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    UTC utc = SampleORM.BuildSampleUTC(uow.Context);
                    utc.IDN = ute.IDN;
                    utc.KUC = null;
                    utc.KUT = ute.KUT;

                    UTC utcCreated = UTCDB.Create(utc, uow);
                    utc.KUC = utcCreated.KUC;
                    if (!NotNullAndEquals(utc, utcCreated))
                        throw new InvalidOperationException("Create UTC failed!");

                    if (!NotNullAndEquals(ute, utc, UTCDB.Load(ute.KS, utc, uow)))
                        throw new InvalidOperationException("Load UTCEx failed!");

                    if (!NotNullAndEquals(ute, utc, UTCDB.Search(ute.KS, null, null, null, null, null, new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTCEx failed!");

                    utc.DCOF = DateTime.Now;
                    if (!NotNullAndEquals(utc, UTCDB.Update(utc, uow)))
                        throw new InvalidOperationException("Update UTC failed!");

                    if (UTCDB.Delete(utc, uow) != 1)
                        throw new InvalidOperationException("Delete UTC failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UTC a, UTC b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUC == b.KUC &&
                a.KUT == b.KUT &&
                a.KCLIE == b.KCLIE &&
                a.AMIN == b.AMIN &&
                a.AMEN == b.AMEN &&
                a.DCON == b.DCON &&
                a.DCOF == b.DCOF &&
                a.CIN == b.CIN &&
                a.UPC == b.UPC &&
                a.DTC == b.DTC);

        }

        private bool NotNullAndEquals(UTE a, UTC b, UTCEx ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                b.KUC == ab.KUC &&
                a.KUT == ab.KUT &&
                b.DCON == ab.DCON &&
                b.DCOF == ab.DCOF);
        }
    }
}