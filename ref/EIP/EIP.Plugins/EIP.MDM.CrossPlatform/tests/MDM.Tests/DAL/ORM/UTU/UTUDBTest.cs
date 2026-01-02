using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class UTUDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestUTUCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    UTU utu = SampleORM.BuildSampleUTU(uow.Context);
                    utu.IDN = ute.IDN;
                    utu.KUU = null;
                    utu.KUT = ute.KUT;

                    UTU utuCreated = UTUDB.Create(utu, uow);
                    utu.KUU = utuCreated.KUU;
                    if (!NotNullAndEquals(utu, utuCreated))
                        throw new InvalidOperationException("Create UTU failed!");

                    if (!NotNullAndEquals(ute, utu, UTUDB.Load(utu, ute.KS, uow)))
                        throw new InvalidOperationException("Load UTUEx failed!");

                    if (!NotNullAndEquals(ute, utu, UTUDB.Search(ute.KS, new TrnModelKeyArrayFilter<UTUKEY>(utu, uow.Encryptor), null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTUEx failed!");

                    utu.DTEN = DateTime.Now;
                    if (!NotNullAndEquals(utu, UTUDB.Update(utu, uow)))
                        throw new InvalidOperationException("Update UTU failed!");

                    if (UTUDB.Delete(utu, uow) != 1)
                        throw new InvalidOperationException("Delete UTU failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UTU a, UTU b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUU == b.KUU &&
                a.KUT == b.KUT &&
                a.DTIN == b.DTIN &&
                a.DTEN == b.DTEN &&
                a.UPS == b.UPS &&
                a.UPD == b.UPD);
        }

        private bool NotNullAndEquals(UTE a, UTU b, UTUEx ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                a.KUT == ab.KUT &&
                b.KUU == ab.KUU &&
                b.DTIN == ab.DTIN &&
                b.DTEN == ab.DTEN);
        }
    }
}