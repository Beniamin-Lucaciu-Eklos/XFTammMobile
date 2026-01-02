using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class MMCDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestMMCCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    MMC mmc = SampleORM.BuildSampleMMC(uow.Context);
                    mmc.IDN = ute.IDN;
                    mmc.KMC = null;
                    mmc.KUT = ute.KUT;

                    MMC mmcCreated = MMCDB.Create(mmc, uow);
                    mmc.KMC = mmcCreated.KMC;
                    if (!NotNullAndEquals(mmc, mmcCreated))
                        throw new InvalidOperationException("Create MMC failed!");

                    if (!NotNullAndEquals(mmc, MMCDB.Load(mmc, uow)))
                        throw new InvalidOperationException("Load MMC failed!");

                    if (!NotNullAndEquals(ute, mmc, MMCDB.Load(ute.KS, mmc, uow)))
                        throw new InvalidOperationException("Load MMCEx failed!");

                    if (!NotNullAndEquals(mmc, MMCDB.Search(null, new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMC failed!");

                    if (!NotNullAndEquals(ute, mmc, MMCDB.Search(ute.KS, null, null, null, null, null, null, null, null, new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search MMCEx failed!");

                    mmc.DCOF = DateTime.Now;
                    if (!NotNullAndEquals(mmc, MMCDB.Update(mmc, uow)))
                        throw new InvalidOperationException("Update MMC failed!");

                    if (MMCDB.Delete(mmc, uow) != 1)
                        throw new InvalidOperationException("Delete MMC failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(MMC a, MMC b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KMC == b.KMC &&
                a.KMU == b.KMU &&
                a.KSE == b.KSE &&
                a.KUT == b.KUT &&
                a.CODMMC == b.CODMMC &&
                a.TYC == b.TYC &&
                a.DCON == b.DCON &&
                a.DCOF == b.DCOF &&
                a.UPS == b.UPS &&
                a.UPD == b.UPD);
        }

        private bool NotNullAndEquals(UTE a, MMC b, MMCEx ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                a.KUT == ab.KUT &&
                b.KMU == ab.KMU &&
                b.KSE == ab.KSE &&
                b.CODMMC == ab.CODMMC &&
                b.TYC == ab.TYC);
        }
    }
}