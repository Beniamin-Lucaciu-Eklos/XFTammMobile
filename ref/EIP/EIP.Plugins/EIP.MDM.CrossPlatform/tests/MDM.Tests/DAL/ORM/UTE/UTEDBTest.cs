using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class UTEDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestUTECreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "UTE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;

                    UTE uteCreated = UTEDB.Create(ute, uow);
                    ute.KUT = uteCreated.KUT;
                    if (!NotNullAndEquals(ute, uteCreated))
                        throw new InvalidOperationException("Create UTE failed!");

                    if (!NotNullAndEquals(ute, UTEDB.Load(ute, uow)))
                        throw new InvalidOperationException("Load UTE failed!");

                    if (!NotNullAndEqualsReduce(ute, UTEDB.LoadforSupplyPointMainInfoByCode(ute.CODUTE, uow)))
                        throw new InvalidOperationException("Load for Supply Point Main Info UTEEx failed!");

                    if (!NotNullAndEquals(ute, UTEDB.Load(ute, ute.KS, uow)))
                        throw new InvalidOperationException("Load UTEEx failed!");

                    if (!NotNullAndEquals(ute, UTEDB.Search(new TrnEnumFilter<MdmServiceKind>(ute.KS), new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTEEx failed!");

                    ute.DTON = DateTime.Now;
                    if (!NotNullAndEquals(ute, UTEDB.Update(ute, uow)))
                        throw new InvalidOperationException("Update UTE failed!");

                    if (UTEDB.Delete(ute, uow) != 1)
                        throw new InvalidOperationException("Delete UTE failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UTE a, UTE b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUT == b.KUT &&
                a.KS == b.KS &&
                a.CODUTE == b.CODUTE &&
                a.KPP == b.KPP &&
                a.DTON == b.DTON &&
                a.UPS == b.UPS &&
                a.UPD == b.UPD);
        }

        private bool NotNullAndEqualsReduce(UTE a, UTEEx b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUT == b.KUT &&
                a.CODUTE == b.CODUTE);
        }

        private bool NotNullAndEquals(UTE a, UTEEx b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUT == b.KUT &&
                a.KS == b.KS &&
                a.CODUTE == b.CODUTE &&
                a.KPP == b.KPP &&
                a.DTON == b.DTON);
        }

        [Fact(Skip = "For debug use only")]
        public void TestUTESearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var res = UTEDB.Search(new TrnEnumFilter<MdmServiceKind>(MdmServiceKind.Gas), null, new TrnStringArrayFilter("1188") { Mode = TrnFilterMode.Like }, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, new TrnDateTimeFilter(DateTime.Now) { Mode = TrnFilterMode.LesserOrEqual }, null, null, null, null, null, 100, uow);
            }
        }
    }
}