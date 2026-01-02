using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx.M_UEVETH;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_UEVETHDBTest : MdmNonParallelTester
    {
        [Fact]
        public void M_UEVETHCreateLoadSearchCleanupTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_UEVETH");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var dtNow = DateTime.Now;

                    var unknownDeviceEventsExportedtoCreate = SampleORM.BuildSampleM_UEVETH(dtNow.AddDays(-2), dtNow.AddDays(-1));

                    // Create
                    M_UEVETHDB.Create(unknownDeviceEventsExportedtoCreate, uow);
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_UEVETH");
                    var mdmComTraceCreated = qb.Load<M_UEVETH>();
                    
                    if (!NotNullAndEquals(unknownDeviceEventsExportedtoCreate, mdmComTraceCreated, true))
                        throw new InvalidOperationException("Create M_UEVETH failed!");

                    // Load
                    if (!NotNullAndEquals(mdmComTraceCreated, M_UEVETHDB.Load(mdmComTraceCreated, uow)))
                        throw new InvalidOperationException("Load M_UEVETH failed!");

                    // Search
                    if (!NotNullAndEquals(mdmComTraceCreated, M_UEVETHDB.Search(uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_UEVETH failed!");

                    // CleanUp
                    Assert.True(M_UEVETHDB.CleanUp(0, 100, uow) == 1);
                 
                    // Bulk Create
                    Assert.True(M_UEVETHDB.BulkCreate(new List<M_UEVETH>() { mdmComTraceCreated }, uow) == 1);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_UEVETH a, M_UEVETH b, bool escludeIdCheck = false)
        {
            var equalsId = true; // default value

            if (!escludeIdCheck)
            {
                equalsId = a.ID == b.ID;
            }

            var equalsData = a != null && b != null
                && a.DTP.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTP.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.TDEST == b.TDEST
                && a.DTS.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTS.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.KS == b.KS
                && a.IDN == b.IDN
                && a.CODMSE == b.CODMSE
                && a.IDTLT == b.IDTLT
                && a.CODUTE == b.CODUTE
                && a.DTE.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTE.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.EGID == b.EGID
                && a.MCODE == b.MCODE
                && a.EQUE == b.EQUE
                && a.MDES == b.MDES
                && a.TMG == b.TMG
                && a.FINFO == b.FINFO
                && a.PROG == b.PROG
                && a.DTR.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTR.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.RSRC == b.RSRC;

            return equalsId && equalsData;
        }
    }
}