using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTSTA;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class UTSTADBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestUTSTACreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    UTSTA utsta = SampleORM.BuildSampleUTSTA(uow.Context);
                    utsta.IDN = ute.IDN;
                    utsta.KUT = ute.KUT;

                    if (!NotNullAndEquals(utsta, UTSTADB.Create(utsta, uow)))
                        throw new InvalidOperationException("Create UTSTA failed!");

                    if (!NotNullAndEquals(utsta, UTSTADB.Load(utsta, uow)))
                        throw new InvalidOperationException("Load UTSTA failed!");

                    if (!NotNullAndEquals(ute, utsta, UTSTADB.Load(ute.KS, utsta, uow)))
                        throw new InvalidOperationException("Load UTSTAEx failed!");

                    if (!NotNullAndEquals(ute, utsta, UTSTADB.Search(ute.KS, new TrnModelKeyArrayFilter<UTSTAKEY>(utsta, uow.Encryptor), null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTSTAEx failed!");

                    if (UTSTADB.Delete(utsta, uow) != 1)
                        throw new InvalidOperationException("Delete UTSTA failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UTSTA a, UTSTA b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUT == b.KUT &&
                a.FSO == b.FSO &&
                a.DTIN == b.DTIN &&
                a.DTEN == b.DTEN &&
                a.TYP == b.TYP &&
                a.UPS == b.UPS &&
                a.UPD == b.UPD);
        }

        private bool NotNullAndEquals(UTE a, UTSTA b, UTSTAEx ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                a.KUT == ab.KUT &&
                b.FSO == ab.FSO &&
                b.DTIN == ab.DTIN &&
                b.DTEN == ab.DTEN);
        }

        #region (Giacomo) do not delete !!! 
        /* [Fact]
        public void TestoldUTSTACreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CreateSampleCompany(SampleStorage.SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    UTSTA utsta = BuildSampleUTSTA(uow.Context);
                    utsta.IDN = ute.IDN;
                    utsta.KUT = ute.KUT;

                    if (!NotNullAndEquals(utsta, UTSTADB.Create(utsta, uow)))
                        throw new InvalidOperationException("Create UTSTA failed!");

                    if (!NotNullAndEquals(utsta, UTSTADB.Load(utsta, uow)))
                        throw new InvalidOperationException("Load UTSTA failed!");

                    if (!NotNullAndEquals(ute, utsta, UTSTADB.Search(ute.KS, ute, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTEUTSTA failed!");

                    if (!NotNullAndEquals(utsta, UTSTADB.Update(utsta, uow)))
                        throw new InvalidOperationException("Update UTSTA failed!");

                    if (UTSTADB.Delete(utsta, uow) != 1)
                        throw new InvalidOperationException("Delete UTSTA failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UTE a, UTSTA b, UTEUTSTA ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                a.KUT == ab.KUT &&
                b.FSO == ab.FSO &&
                b.DTIN == ab.DTIN &&
                b.DTEN == ab.DTEN);
        }*/
        #endregion
    }
}