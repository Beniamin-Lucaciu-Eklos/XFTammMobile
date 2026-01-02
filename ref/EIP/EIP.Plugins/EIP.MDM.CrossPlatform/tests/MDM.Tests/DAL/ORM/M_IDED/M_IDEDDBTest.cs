using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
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
    public class M_IDEDDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_IDEDCreateLoadSearch()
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

                    M_IDED mided = SampleORM.BuildSampleM_IDED();
                    mided.IDN = mse.IDN;
                    mided.KSE = mse.KSE;

                    M_IDED midedCreated = M_IDEDDB.Create(mided, uow);
                    if (!NotNullAndEquals(mided, midedCreated))
                        throw new InvalidOperationException("Create M_IDED failed!");

                    if (!NotNullAndEquals(mided, M_IDEDDB.Load(mided, uow)))
                        throw new InvalidOperationException("Load M_IDED failed!");

                    if (!NotNullAndEquals(mided, M_IDEDDB.LoadForExtended(service, mided, uow)))
                        throw new InvalidOperationException("Load M_IDEDEx failed!");

                    if (!NotNullAndEquals(mided, M_IDEDDB.SearchForExtended(service, new TrnModelKeyArrayFilter<M_IDEDKEY>(mided, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_IDEDEx failed!");

                    //Check sizeClass filter
                    if (!NotNullAndEquals(mided, M_IDEDDB.SearchForExtended(service, new TrnModelKeyArrayFilter<M_IDEDKEY>(mided, uow.Encryptor), null, null, null, null, null, null, null, null, null, new TrnEnumArrayFilter<MdmSizeClassKind>(MdmSizeClassKind.G10), null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_IDEDEx failed!");

                    if (!NotNullAndEquals(mided, M_IDEDDB.SearchForExtendedExtended(service, new TrnModelKeyArrayFilter<M_IDEDKEY>(mided, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_IDEDEx failed!");

                    //Check sizeClass filter
                    if (!NotNullAndEquals(mided, M_IDEDDB.SearchForExtendedExtended(service, new TrnModelKeyArrayFilter<M_IDEDKEY>(mided, uow.Encryptor), null, null, null, null, null, null, null, null, new TrnEnumArrayFilter<MdmSizeClassKind>(MdmSizeClassKind.G10), null, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_IDEDEx failed!");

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
        public void TestCreateUpdateforChangesUpdate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Gas;

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse = MSEDB.Create(mse, uow);
                    mse.KS = service;

                    // create
                    var mededforCreate = SampleORM.BuildSampleM_EDED_SearchForChanges();

                    _ = CreateFromSearchForChanges(mse.IDN, mse.KSE, mededforCreate, uow);

                    // update
                    var midedforUpdate = SampleORM.BuildSampleM_IDED_ForChangesUpdate();
                    midedforUpdate.IDN = mse.IDN;
                    midedforUpdate.KSE = mse.KSE;

                    _ = M_IDEDDB.UpdateChangeState(midedforUpdate, uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private M_IDED CreateFromSearchForChanges(string idn, string kse, M_EDED_SearchForChanges item, ITrnUnitOfWork uow)
        {
            var mided = new M_IDED();
            mided.IDN = idn;
            mided.KSE = kse;
            mided.CAT = item.CAT;
            mided.CODE = item.CODE;
            mided.DTA = item.DTA;
            mided.DTC = item.DTC;
            mided.DTE = item.DTE;
            mided.DTU = item.DTA;
            mided.RSRC = item.RSRC;
            mided.TSRC = item.TSRC;
            mided.UOM = item.UOM;
            mided.VAL = item.VAL;

            return M_IDEDDB.Create(mided, uow);
        }

        private bool NotNullAndEquals(M_IDED a, M_IDED b)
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

        private bool NotNullAndEquals(M_IDED a, M_IDEDEx b)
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