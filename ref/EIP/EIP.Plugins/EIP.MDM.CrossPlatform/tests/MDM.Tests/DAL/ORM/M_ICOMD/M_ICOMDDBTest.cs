using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_ICOMDDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_ICOMDCreateLoadSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Gas;

                    UTE ute = SampleORM.BuildSampleUTE(service, uow.Context);
                    ute = UTEDB.Create(ute, uow);

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.IDN = ute.IDN;
                    mse.CLM = 10;
                    mse = MSEDB.Create(mse, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu = MMUDB.Create(mmu, uow);

                    M_ICOMD micomdMeter = SampleORM.BuildSampleM_ICOMD();
                    micomdMeter.IDN = mse.IDN;
                    micomdMeter.KSE = mse.KSE;

                    M_ICOMD micomdCreated = M_ICOMDDB.Create(micomdMeter, uow);
                    if (!NotNullAndEquals(micomdMeter, micomdCreated))
                        throw new InvalidOperationException("Create M_ICOMD failed!");

                    if (!NotNullAndEquals(micomdMeter, M_ICOMDDB.Load(micomdMeter, uow)))
                        throw new InvalidOperationException("Load M_ICOMD failed!");

                    if (!NotNullAndEquals(micomdMeter, M_ICOMDDB.LoadforExtended(micomdMeter, uow)))
                        throw new InvalidOperationException("Load M_ICOMDEx failed!");

                    if (!NotNullAndEquals(ute, micomdMeter, M_ICOMDDB.LoadforExtendedExtended(micomdMeter, uow)))
                        throw new InvalidOperationException("Load M_ICOMDEx failed!");

                    if (!NotNullAndEquals(micomdMeter, M_ICOMDDB.SearchforExtended(new TrnModelKeyArrayFilter<M_ICOMDKEY>(micomdMeter, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_ICOMDEx failed!");

                    if (!NotNullAndEquals(ute, micomdMeter, M_ICOMDDB.SearchforExtendedExtended(new TrnModelKeyArrayFilter<M_ICOMDKEY>(micomdMeter, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_ICOMDEx failed!");

                    //Check sizeClass filter
                    if (!NotNullAndEquals(ute, micomdMeter, M_ICOMDDB.SearchforExtendedExtended(new TrnModelKeyArrayFilter<M_ICOMDKEY>(micomdMeter, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, new TrnEnumArrayFilter<MdmSizeClassKind>(MdmSizeClassKind.G10), null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_ICOMDEx failed!");

                    M_ICOMD micomdNoMeter = SampleORM.BuildSampleM_ICOMD();
                    micomdNoMeter.SRC = "Fake";
                    micomdNoMeter.IDN = "####";
                    micomdNoMeter.KSE = "######";
                    micomdNoMeter = M_ICOMDDB.Create(micomdNoMeter, uow);

                    if (!NotNullAndEquals(micomdNoMeter, M_ICOMDDB.LoadforExtended(micomdNoMeter, uow), true))
                        throw new InvalidOperationException("Load M_ICOMD failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_ICOMD a, M_ICOMD b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KSE == b.KSE &&
                a.SRC == b.SRC &&
                a.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) == b.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString()));
        }

        private bool NotNullAndEquals(M_ICOMD a, M_ICOMDEx b, bool noMeter = false)
        {
            if (noMeter)
            {
                return (a != null && b != null &&
                    a.IDN == b.IDN &&
                    b.KSE.IsNullOrWhiteSpace() &&
                    a.SRC == b.SRC &&
                    a.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) == b.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString()));
            }
            else
            {
                return (a != null && b != null &&
                    a.IDN == b.IDN &&
                    a.KSE == b.KSE &&
                    a.SRC == b.SRC &&
                    a.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) == b.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString()));
            }
        }

        private bool NotNullAndEquals(UTE a, M_ICOMD b, M_ICOMDExEx c)
        {
            return (b != null && c != null &&
                b.IDN == c.IDN &&
                b.KSE == c.KSE &&
                b.SRC == c.SRC &&
                b.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) == c.DTC.ToString(StringDateMode.yyyyMMddHHmmss.ToString())) &&
                a.CODUTE == c.CODUTE;
        }
    }
}