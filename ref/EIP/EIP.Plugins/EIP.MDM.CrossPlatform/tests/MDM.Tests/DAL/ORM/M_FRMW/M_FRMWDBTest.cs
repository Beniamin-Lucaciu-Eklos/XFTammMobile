using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_FRMWDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_FRMWCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_FRMW frmw = SampleORM.BuildSampleM_FRMW(uow.Context);
                    frmw.FST = MdmDeviceFirmwareStatus.Enabled;
                    frmw.PRT = "FIORENTINI_HM";

                    M_FRMW frmwCreated = M_FRMWDB.Create(frmw, uow);
                    if (!NotNullAndEquals(frmw, frmwCreated))
                        throw new InvalidOperationException("Create M_FRMW failed!");

                    if (!NotNullAndEquals(frmw, M_FRMWDB.Load(frmw, uow)))
                        throw new InvalidOperationException("Load M_FRMW failed!");

                    if (!NotNullAndEquals(frmw, M_FRMWDB.LoadforExtended(frmw, uow)))
                        throw new InvalidOperationException("Load M_FRMWEx failed!!");

                    if (!NotNullAndEquals(frmw, M_FRMWDB.Search(new TrnModelKeyArrayFilter<M_FRMWKEY>(frmw, uow.Encryptor), null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_FRMW failed!");

                    if (!NotNullAndEquals(frmw, M_FRMWDB.SearchforExtended(new TrnModelKeyArrayFilter<M_FRMWKEY>(frmw, uow.Encryptor), null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_FRMWEx failed!");

                    frmw.UPD = DateTime.Now;
                    if (!NotNullAndEquals(frmw, M_FRMWDB.UpdateforDeviceFirmwareEdit(frmw, uow)))
                        throw new InvalidOperationException("Update M_FRMW failed!");

                    frmw.FST = MdmDeviceFirmwareStatus.Disabled;
                    if (!NotNullAndEquals(frmw, M_FRMWDB.UpdateStatus(frmw, uow)))
                        throw new InvalidOperationException("Update M_FRMW failed!");

                    if (!NotNullAndEquals(frmw, M_FRMWDB.Load(frmw, uow)))
                        throw new InvalidOperationException("After update, load M_FRMW failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_FRMW a, M_FRMW b)
        {
            return (a != null && b != null &&
                a.FLN == b.FLN &&
                a.FST == b.FST);
        }

        [Fact]
        public void TestM_FRMWCheckQueryScheduler()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_FRMW frmw = SampleORM.BuildSampleM_FRMW(uow.Context);
                    frmw.FST = MdmDeviceFirmwareStatus.Enabled;
                    frmw.PRT = "FIORENTINI_HM";

                    frmw = M_FRMWDB.Create(frmw, uow);

                    string marker = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}100";

                    M_FRMWDB.MarkToAlign(marker, 1000, uow);

                    M_FRMWDB.Unmark(new List<string>() { marker }, uow);

                    M_FRMWDB.UnmarkForCleanup(marker, uow);

                    M_FRMW_ALIGN_INFO info = new M_FRMW_ALIGN_INFO()
                    {
                        IDN = frmw.IDN,
                        FLN = frmw.FLN,
                        UHD = DateTime.Now,
                    };

                    M_FRMWDB.UpdateAfterHesAlignment(info, uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }
    }
}