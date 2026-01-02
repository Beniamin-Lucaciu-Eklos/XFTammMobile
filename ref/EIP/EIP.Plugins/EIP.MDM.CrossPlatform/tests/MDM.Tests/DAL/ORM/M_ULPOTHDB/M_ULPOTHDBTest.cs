using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOTH;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_ULPOTHDBTest : MdmNonParallelTester
    {
        [Fact]
        public void M_ULPOTHCreateLoadSearchCleanupTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_ULPOTH");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var dtNow = DateTime.Now;

                    var unknownHourlyLoadProfilesExportedtoCreate = SampleORM.BuildSampleM_ULPOTH(dtNow.AddDays(-2), dtNow.AddDays(-1));

                    // Create
                    M_ULPOTHDB.Create(unknownHourlyLoadProfilesExportedtoCreate, uow);
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ULPOTH");
                    var mdmComTraceCreated = qb.Load<M_ULPOTH>();
                    
                    if (!NotNullAndEquals(unknownHourlyLoadProfilesExportedtoCreate, mdmComTraceCreated, true))
                        throw new InvalidOperationException("Create M_ULPOTH failed!");

                    // Load
                    if (!NotNullAndEquals(mdmComTraceCreated, M_ULPOTHDB.Load(mdmComTraceCreated, uow)))
                        throw new InvalidOperationException("Load M_ULPOTH failed!");

                    // Search
                    if (!NotNullAndEquals(mdmComTraceCreated, M_ULPOTHDB.Search(uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_ULPOTH failed!");

                    // CleanUp
                    Assert.True(M_ULPOTHDB.CleanUp(0, 100, uow) == 1);
                 
                    // Bulk Create
                    Assert.True(M_ULPOTHDB.BulkCreate(new List<M_ULPOTH>() { mdmComTraceCreated }, uow) == 1);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_ULPOTH a, M_ULPOTH b, bool escludeIdCheck = false)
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
                && a.DTO.GetDbValue(StringDateMode.yyyyMMdd) == b.DTO.GetDbValue(StringDateMode.yyyyMMdd)
                && a.TYPO == b.TYPO
                && a.H01 == b.H01
                && a.H02 == b.H02
                && a.H03 == b.H03
                && a.H04 == b.H04
                && a.H05 == b.H05
                && a.H06 == b.H06
                && a.H07 == b.H07
                && a.H08 == b.H08
                && a.H09 == b.H09
                && a.H10 == b.H10
                && a.H11 == b.H11
                && a.H12 == b.H12
                && a.H13 == b.H13
                && a.H14 == b.H14
                && a.H15 == b.H15
                && a.H16 == b.H16
                && a.H17 == b.H17
                && a.H18 == b.H18
                && a.H19 == b.H19
                && a.H20 == b.H20
                && a.H21 == b.H21
                && a.H22 == b.H22
                && a.H23 == b.H23
                && a.H24 == b.H24
                && a.H25 == b.H25
                && a.C01 == b.C01
                && a.C02 == b.C02
                && a.C03 == b.C03
                && a.C04 == b.C04
                && a.C05 == b.C05
                && a.C06 == b.C06
                && a.C07 == b.C07
                && a.C08 == b.C08
                && a.C09 == b.C09
                && a.C10 == b.C10
                && a.C11 == b.C11
                && a.C12 == b.C12
                && a.C13 == b.C13
                && a.C14 == b.C14
                && a.C15 == b.C15
                && a.C16 == b.C16
                && a.C17 == b.C17
                && a.C18 == b.C18
                && a.C19 == b.C19
                && a.C20 == b.C20
                && a.C21 == b.C21
                && a.C22 == b.C22
                && a.C23 == b.C23
                && a.C24 == b.C24
                && a.C25 == b.C25
                && a.DTR.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTR.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.RSRC == b.RSRC;

            return equalsId && equalsData;
        }
    }
}