using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using TUFramework.TerranovaORM.StringDateTimeModes;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_MOBACTDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_MOBACTCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MOBACT");
                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);

                    M_MOBACT mobact = SampleORM.BuildSampleM_MOBACT();
                    mobact.IDN = idn;

                    M_MOBACT M_MOBACTCreated = M_MOBACTDB.Create(mobact, uow);
                    if (!NotNullAndEquals(mobact, M_MOBACTCreated))
                        throw new InvalidOperationException("Create M_MOBACT failed!");

                    if (!NotNullAndEquals(mobact, M_MOBACTDB.Load(mobact, uow)))
                        throw new InvalidOperationException("Load M_MOBACT failed!");

                    if (!NotNullAndEquals(mobact, M_MOBACTDB.LoadForExtended(mobact, uow)))
                        throw new InvalidOperationException("Load for Supply Point Main Info M_MOBACTEx failed!");

                    if (!NotNullAndEquals(mobact, M_MOBACTDB.SearchForWfm(new TrnStringFilter(mobact.IDN), new TrnStringFilter(mobact.DEVICEID), null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search for Wfm failed!");

                    if (!NotNullAndEquals(mobact, M_MOBACTDB.SearchForExtended(null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_MOBACTEx failed!");

                    mobact.PLATFORM = TammMobilePlatform.AndroidXamarin;
                    if (!NotNullAndEquals(mobact, M_MOBACTDB.Update(mobact, uow)))
                        throw new InvalidOperationException("Update M_MOBACT failed!");

                    if (M_MOBACTDB.Delete(mobact, uow) != 1)
                        throw new InvalidOperationException("Delete M_MOBACT failed");

                    var mobactItems = M_MOBACTDB.UpdateExpiredLicenses(0, uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_MOBACT a, M_MOBACT b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.DEVICEID == b.DEVICEID &&
                a.FST == b.FST &&
                a.PLATFORM == b.PLATFORM &&
                a.DES == b.DES &&
                a.ACTID == b.ACTID &&
                a.DTEX == b.DTEX &&
                (string.IsNullOrEmpty(a.NTE) ? string.IsNullOrEmpty(b.NTE) : a.NTE == b.NTE) &&
                new StringDateTime_yyyyMMddHHmmss(a.URD).ToString() == new StringDateTime_yyyyMMddHHmmss(b.URD).ToString() &&
                new StringDateTime_yyyyMMddHHmmss(a.UPD).ToString() == new StringDateTime_yyyyMMddHHmmss(b.UPD).ToString() &&
                a.UPS == b.UPS);
        }
    }
}