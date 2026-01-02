using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_CAMDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_CAMCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_CAM cam = SampleORM.BuildSampleM_CAM();
                    cam.KCAM = null;
                    cam.UCD = DateTime.Now;
                    cam.UPD = DateTime.Now;

                    if (!NotNullAndEquals(cam, M_CAMDB.Create(cam, uow)))
                        throw new InvalidOperationException("Create M_CAM failed!");

                    cam.NPDM = 2;
                    cam.NFSTO = 1;
                    cam.NFSTK = 1;
                    cam.NFSTA = 0;
                    cam.NFSTP1O = 2;
                    cam.NFSTP1K = 2;
                    cam.NFSTP2O = 2;
                    cam.NFSTP2P = 2;
                    cam.NFSTP2K = 2;
                    cam.NFSTP3O = 1;
                    cam.NFSTP3K = 1;
                    cam.UPS = "test";
                    cam.UPD = DateTime.Now;
                    if (!NotNullAndEquals(cam, M_CAMDB.UpdateStatistics(cam, uow)))
                        throw new InvalidOperationException("Update M_CAM failed!");

                    if (!NotNullAndEquals(cam, M_CAMDB.Load(cam, uow)))
                        throw new InvalidOperationException("Load M_CAM failed!");

                    if (!NotNullAndEquals(cam, M_CAMDB.LoadForExtended(cam, uow)))
                        throw new InvalidOperationException("Load M_CAM failed!");

                    if (!NotNullAndEquals(cam, M_CAMDB.SearchForExtended(new TrnModelKeyArrayFilter<M_CAMKEY>(cam, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_CAM failed!");

                    if (!NotNullAndEquals(cam, M_CAMDB.SearchForExtended(new TrnModelKeyArrayFilter<M_CAMKEY>(cam, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, new TrnIntFilter(50), null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_CAM failed!");

                    //M_CAMDB.SearchforExtended(new TrnModelKeyArrayFilter<M_CAMKEY>(cam, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, new TrnStringArrayFilter("coduteTest"), null, null, null, null, 0, uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_CAM a, M_CAM b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KCAM == b.KCAM &&
                a.NPDM == b.NPDM &&
                a.NFSTO == b.NFSTO &&
                a.NFSTK == b.NFSTK &&
                a.NFSTA == b.NFSTA &&
                a.NFSTP1O == b.NFSTP1O &&
                a.NFSTP1K == b.NFSTP1K &&
                a.NFSTP2O == b.NFSTP2O &&
                a.NFSTP2P == b.NFSTP2P &&
                a.NFSTP2K == b.NFSTP2K &&
                a.NFSTP3O == b.NFSTP3O &&
                a.NFSTP3K == b.NFSTP3K);
        }

        private bool NotNullAndEquals(M_CAM a, M_CAMEx b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KCAM == b.KCAM &&
                a.NPDM == b.NPDM &&
                a.NFSTO == b.NFSTO &&
                a.NFSTK == b.NFSTK &&
                a.NFSTA == b.NFSTA &&
                a.NFSTP1O == b.NFSTP1O &&
                a.NFSTP1K == b.NFSTP1K &&
                a.NFSTP2O == b.NFSTP2O &&
                a.NFSTP2P == b.NFSTP2P &&
                a.NFSTP2K == b.NFSTP2K &&
                a.NFSTP3O == b.NFSTP3O &&
                a.NFSTP3K == b.NFSTP3K);
        }
    }
}