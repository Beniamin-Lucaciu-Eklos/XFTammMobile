using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class UTPARDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestUTPARCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    UTPAR utpar = SampleORM.BuildSampleUTPAR(uow.Context);
                    utpar.IDN = ute.IDN;
                    utpar.KUT = ute.KUT;
                    utpar.PAR = UTPARConstants.PrepaymentMode;
                    utpar.VAS = MdmBillingSystemKind.PrePaid.GetDbValue();

                    UTPAR utparCreated = UTPARDB.Create(utpar, uow);
                    if (!NotNullAndEquals(utpar, utparCreated))
                        throw new InvalidOperationException("Create UTPAR failed!");

                    if (!NotNullAndEquals(utpar, UTPARDB.Load(utpar, uow)))
                        throw new InvalidOperationException("Load UTPAR failed!");

                    if (!NotNullAndEquals(utpar, UTPARDB.Search(null, new TrnModelKeyArrayFilter<UTEKEY>(ute, uow.Encryptor), null, utpar.PAR, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTPAR failed!");

                    if (!NotNullAndEquals(ute, utpar, UTPARDB.Search(ute.KS, null, null, null, new TrnModelKeyArrayFilter<UTPARKEY>(utpar, uow.Encryptor), null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTPAR failed!");

                    utpar.DTEN = DateTime.Now;
                    if (!NotNullAndEquals(utpar, UTPARDB.Update(utpar, uow)))
                        throw new InvalidOperationException("Update UTPAR failed!");

                    if (UTPARDB.Delete(utpar, uow) != 1)
                        throw new InvalidOperationException("Delete UTPAR failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact]
        public void TestUTPARPrepaidSupplyPointCreateSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    MSE mse = SampleORM.BuildSampleMSE(SampleORM.SampleKSE);
                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);

                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    mse.KSE = null;
                    mse = MSEDB.Create(mse, uow);

                    mmu.IDN = ute.IDN;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu.KMU = null;
                    mmu = MMUDB.Create(mmu, uow);

                    UTPAR utpar = SampleORM.BuildSampleUTPAR(uow.Context);
                    utpar.IDN = ute.IDN;
                    utpar.KUT = ute.KUT;
                    utpar.PAR = UTPARConstants.PrepaymentMode;
                    utpar.VAS = MdmBillingSystemKind.PrePaid.GetDbValue();

                    UTPAR utparCreated = UTPARDB.Create(utpar, uow);
                    if (!NotNullAndEquals(utpar, utparCreated))
                        throw new InvalidOperationException("Create UTPAR failed!");

                    if (!NotNullAndEquals(ute, utpar, UTPARDB.SearchPrepaidSupplyPoint(new TrnStringArrayFilter(utpar.IDN), null, new TrnStringArrayFilter(ute.CODUTE), null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search UTPAR failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(UTPAR a, UTPAR b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KUT == b.KUT &&
                a.PAR == b.PAR &&
                a.VAS == b.VAS &&
                a.DTIN == b.DTIN &&
                a.DTEN == b.DTEN &&
                a.UPS == b.UPS &&
                a.UPD == b.UPD);
        }

        private bool NotNullAndEquals(UTE a, UTPAR b, UTEUTPAR ab)
        {
            return (a != null && b != null && ab != null &&
                a.IDN == ab.IDN &&
                a.KUT == ab.KUT &&
                b.PAR == ab.PAR &&
                b.VAS == ab.VAS &&
                b.DTIN == ab.DTIN &&
                b.DTEN == ab.DTEN);
        }

        private bool NotNullAndEquals(UTE a, UTPAR b, UTPARPrepaidSupplyPoint ab)
        {
            return (a != null && b != null &&
                b.IDN == ab.IDN &&
                b.KUT == ab.KUT &&
                b.PAR == ab.PAR &&
                b.VAS == ab.VAS &&
                b.DTIN == ab.DTIN &&
                b.DTEN == ab.DTEN &&
                a.CODUTE == ab.CODUTE);
        }
    }
}