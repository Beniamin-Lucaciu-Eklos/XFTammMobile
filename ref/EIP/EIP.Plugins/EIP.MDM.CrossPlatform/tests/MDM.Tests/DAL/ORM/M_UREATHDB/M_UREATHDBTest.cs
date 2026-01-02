using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_UREATHDBTest : MdmNonParallelTester
    {
        [Fact]
        public void M_UREATHCreateLoadSearchCleanupTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_UREATH");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var dtNow = DateTime.Now;

                    var unknownReadingsExportedtoCreate = SampleORM.BuildSampleM_UREATH(dtNow.AddDays(-2), dtNow.AddDays(-1));

                    // Create
                    M_UREATHDB.Create(unknownReadingsExportedtoCreate, uow);
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_UREATH");
                    var mdmComTraceCreated = qb.Load<M_UREATH>();
                    
                    if (!NotNullAndEquals(unknownReadingsExportedtoCreate, mdmComTraceCreated, true))
                        throw new InvalidOperationException("Create M_UREATH failed!");

                    // Load
                    if (!NotNullAndEquals(mdmComTraceCreated, M_UREATHDB.Load(mdmComTraceCreated, uow)))
                        throw new InvalidOperationException("Load M_UREATH failed!");

                    // Search
                    if (!NotNullAndEquals(mdmComTraceCreated, M_UREATHDB.Search(uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_UREATH failed!");

                    // CleanUp
                    Assert.True(M_UREATHDB.CleanUp(0, 100, uow) == 1);
                 
                    // Bulk Create
                    Assert.True(M_UREATHDB.BulkCreate(new List<M_UREATH>() { mdmComTraceCreated }, uow) == 1);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_UREATH a, M_UREATH b, bool escludeIdCheck = false)
        {
            var equalsId = true; // default value

            if (!escludeIdCheck)
            {
                equalsId = a.ID == b.ID;
            }

            var equalsData = a != null && b != null
                && a.DTP.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTP.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.TDEST == b.TDEST
                && a.DTS.GetDbValue(StringDateMode.yyyyMMddHHmm) == b.DTS.GetDbValue(StringDateMode.yyyyMMddHHmm)
                && a.KS == b.KS
                && a.IDN == b.IDN
                && a.CODMSE == b.CODMSE
                && a.IDTLT == b.IDTLT
                && a.CODUTE == b.CODUTE
                && a.DTCL.GetDbValue(StringDateMode.yyyyMMddHHmm) == b.DTCL.GetDbValue(StringDateMode.yyyyMMddHHmm)
                && a.TYPL == b.TYPL
                && a.TLE == b.TLE
                && a.FVAL == b.FVAL
                && a.FVALD == b.FVALD
                && a.VTOT == b.VTOT
                && a.VR1 == b.VR1
                && a.VR2 == b.VR2
                && a.VR3 == b.VR3
                && a.VR4 == b.VR4
                && a.VR5 == b.VR5
                && a.VR6 == b.VR6
                && a.DTR.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTR.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.RSRC == b.RSRC;

            return equalsId && equalsData;
        }
    }
}