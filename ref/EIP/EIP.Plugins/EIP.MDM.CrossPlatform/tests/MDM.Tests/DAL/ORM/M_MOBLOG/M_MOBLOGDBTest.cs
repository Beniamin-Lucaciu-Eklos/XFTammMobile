using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_MOBLOGDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_MOBLOGCreateLoadForLicenseLog()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var moblog = SampleORM.BuildSampleM_MOBLOG();

                    var moblogCreated = M_MOBLOGDB.Create(moblog, uow);
                    if (!NotNullAndEquals(moblog, moblogCreated))
                        throw new InvalidOperationException("Create M_MOBLOG failed!");

                    if (!NotNullAndEquals(moblog, M_MOBLOGDB.Load(moblog, uow)))
                        throw new InvalidOperationException("Load M_MOBLOG failed!");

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
        public void TestM_MOBLOGCreateLoadForDeviceKeysLog()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var moblog = SampleORM.BuildSampleM_MOBLOG();
                    moblog.FST = TammMobileLogResult.Success;
                    moblog.KS = MdmServiceKind.Electric;
                    moblog.TTYP = TammMobileDeviceKind.GdM;
                    moblog.TID = SampleORM.SampleTID;
                    moblog.SRC = TammMobileHandHeldRequestSource.WorkOrder;
                    moblog.CODUTE = SampleORM.SampleCODUTE;
                    moblog.KOP = SampleORM.SampleKOP;
                    moblog.ACTC = MdmInternalWorkOrderCode.DeviceReprogramming;
                    moblog.DAT = "...";

                    var moblogCreated = M_MOBLOGDB.Create(moblog, uow);
                    if (!NotNullAndEquals(moblog, moblogCreated))
                        throw new InvalidOperationException("Create M_MOBLOG failed!");

                    if (!NotNullAndEquals(moblog, M_MOBLOGDB.LoadForExtended(moblog, uow)))
                        throw new InvalidOperationException("Load M_MOBLOGEx failed!");

                    if (!NotNullAndEquals(moblog, M_MOBLOGDB.SearchForExtended(null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_MOBLOGEx failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_MOBLOG a, M_MOBLOG b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.DES == b.DES &&
                a.DEVICEID == b.DEVICEID &&
                a.DTIN == b.DTIN &&
                a.APPV == b.APPV &&
                a.PLATFORM == b.PLATFORM &&
                a.TLOG == b.TLOG &&
                a.TDLOG == b.TDLOG &&
                a.UPS == b.UPS &&
                a.KHHT == b.KHHT &&
                a.FST == b.FST &&
                a.KS == b.KS &&
                a.TTYP == b.TTYP &&
                a.SRC == b.SRC &&
                a.ACTC == b.ACTC &&
                (a.TID.IsNullOrWhiteSpace() ? a.TID.IsNullOrWhiteSpace() == b.TID.IsNullOrWhiteSpace() : a.TID == b.TID) &&
                (a.CODUTE.IsNullOrWhiteSpace() ? a.CODUTE.IsNullOrWhiteSpace() == b.CODUTE.IsNullOrWhiteSpace() : a.CODUTE == b.CODUTE) &&
                (a.KOP.IsNullOrWhiteSpace() ? a.KOP.IsNullOrWhiteSpace() == b.KOP.IsNullOrWhiteSpace() : a.KOP == b.KOP) &&
                (a.DAT.IsNullOrWhiteSpace() ? a.DAT.IsNullOrWhiteSpace() == b.DAT.IsNullOrWhiteSpace() : a.DAT == b.DAT));
        }
    }
}