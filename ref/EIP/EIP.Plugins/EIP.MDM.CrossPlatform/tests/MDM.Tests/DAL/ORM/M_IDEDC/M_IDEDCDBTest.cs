using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_IDEDCDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_IDEDCCreateLoadSearch()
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

                    M_IDEDC midedc = SampleORM.BuildSampleM_IDEDC();
                    midedc.IDN = mse.IDN;
                    midedc.KSE = mse.KSE;

                    M_IDEDC midedCreated = M_IDEDCDB.Create(midedc, uow);
                    if (!NotNullAndEquals(midedc, midedCreated))
                        throw new InvalidOperationException("Create M_IDEDC failed!");

                    if (!NotNullAndEquals(midedc, M_IDEDCDB.Load(midedc, uow)))
                        throw new InvalidOperationException("Load M_IDEDC failed!");

                    if (!NotNullAndEquals(midedc, M_IDEDCDB.LoadforExtended(service, midedc, uow)))
                        throw new InvalidOperationException("Load M_IDEDCEx failed!");

                    if (!NotNullAndEquals(midedc, M_IDEDCDB.SearchforExtended(service, new TrnModelKeyArrayFilter<M_IDEDCKEY>(midedc, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_IDEDCEx failed!");

                    //Check sizeClass filter
                    if (!NotNullAndEquals(midedc, M_IDEDCDB.SearchforExtended(service, new TrnModelKeyArrayFilter<M_IDEDCKEY>(midedc, uow.Encryptor), null, null, null, null, null, null, null, null, new TrnEnumArrayFilter<MdmSizeClassKind>(MdmSizeClassKind.G10), null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_IDEDCEx failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_IDEDC a, M_IDEDC b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KSE == b.KSE &&
                a.CODE == b.CODE &&
                a.DTA.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) == b.DTA.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) &&
                a.RSRC == b.RSRC &&
                a.TSRC == b.TSRC
                );
        }

        private bool NotNullAndEquals(M_IDEDC a, M_IDEDCEx b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KSE == b.KSE &&
                a.CODE == b.CODE &&
                a.DTA.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) == b.DTA.ToString(StringDateMode.yyyyMMddHHmmss.ToString()) &&
                a.RSRC == b.RSRC &&
                a.TSRC == b.TSRC
                );
        }
    }
}