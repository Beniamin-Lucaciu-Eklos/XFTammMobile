using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_PROCDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_PROCCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_PROC m_proc = SampleORM.BuildSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.Completed,
                        KS = MdmServiceKind.Gas
                    });

                    m_proc = M_PROCDB.Create(m_proc, uow);

                    M_PROC m_procCreated = M_PROCDB.Create(m_proc, uow);

                    if (!NotNullAndEquals(m_proc, m_procCreated))
                        throw new InvalidOperationException("Create M_PROC failed!");

                    if (!NotNullAndEquals(m_proc, M_PROCDB.Load(m_proc, uow)))
                        throw new InvalidOperationException("Load M_PROC failed!");

                    M_PROCD m_procd = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = SampleORM.SampleIDN,
                        KPROC = m_proc.KPROC,
                        DKEY = "DKEY1",
                        FST = MdmCommandStatus.Completed,
                        FPY = true,
                        DTEX = DateTime.Now.AddMinutes(5)
                    });

                    m_procd = M_PROCDDB.Create(m_procd, uow);

                    if (!NotNullAndEquals(m_proc, M_PROCDB.LoadForExtended(m_proc, uow)))
                        throw new InvalidOperationException("Load M_PROC failed!");

                    if (!NotNullAndEquals(m_proc, M_PROCDB.Search(new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_PROC failed!");

                    if (!NotNullAndEquals(m_proc, M_PROCDB.SearchForExtended(new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_PROC failed!");

                    m_proc.FST = MdmWorkOrderStatus.Completed;
                    if (!NotNullAndEquals(m_proc, M_PROCDB.Update(m_proc, uow)))
                        throw new InvalidOperationException("Update M_PROC failed!");

                    if (M_PROCDB.Delete(m_proc, uow) != 1)
                        throw new InvalidOperationException("Delete M_PROC failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_PROC a, M_PROC b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KPROC == b.KPROC);
        }

        private bool NotNullAndEquals(M_PROC a, M_PROCEx b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KPROC == b.KPROC);
        }

        [Fact]
        public void TestMarkForProcessing()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    proc.FSTP1 = proc2.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = proc2.FSTP2 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);

                    int maxItems = 1;
                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var executionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>();
                    var code = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>();
                    var erpCode = new TrnStringArrayFilter();
                    var status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.New);
                    var requestStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
                    var executionStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
                    var communicationPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>();
                    var startDate = new TrnDateTimeFilter();
                    startDate.Value = DateTime.Now.AddDays(1);
                    startDate.Mode = TrnFilterMode.LesserOrEqual;
                    var dueDate = new TrnDateTimeFilter();
                    var itemsUpdated = M_PROCDB.MarkForProcessing(marker, executionMode, code, erpCode, status, requestStatus, executionStatus, communicationPhaseStatus, startDate, dueDate, null, null, maxItems, uow);
                    if (itemsUpdated.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    string mprocId = proc.GetId(uow.Context.Encryptor);
                    string proc2Id = proc2.GetId(uow.Context.Encryptor);
                    List<string> idItems = new List<string>();
                    idItems.Add(mprocId);
                    idItems.Add(proc2Id);
                    var key = new TrnModelKeyArrayFilter<M_PROCKEY>(idItems, uow.Context.Encryptor);

                    var check = M_PROCDB.Search(key, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1));

                    M_PROCDB.UnmarkForCleanup(marker, uow);

                    //---------------------------------

                    proc.FST = proc2.FST = MdmWorkOrderStatus.InProgress;
                    proc.FSTP2 = proc2.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    proc = M_PROCDB.Update(proc, uow);
                    proc2 = M_PROCDB.Update(proc2, uow);

                    executionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>();
                    code = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>();
                    erpCode = new TrnStringArrayFilter();
                    status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InProgress);
                    requestStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
                    executionStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.InProgress);
                    communicationPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>();
                    startDate = new TrnDateTimeFilter();
                    dueDate = new TrnDateTimeFilter();
                    itemsUpdated = M_PROCDB.MarkForProcessing(marker, executionMode, code, erpCode, status, requestStatus, executionStatus, communicationPhaseStatus, startDate, dueDate, null, null, maxItems, uow);
                    if (itemsUpdated.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    check = M_PROCDB.Search(key, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1));

                    M_PROCDB.UnmarkForCleanup(marker, uow);

                    //---------------------------------

                    proc.EXMD = proc2.EXMD = MdmWorkOrderExecutionMode.Remote;
                    proc.ACTC = proc2.ACTC = MdmInternalWorkOrderCode.DataReading;
                    proc.SRC = proc2.SRC = MdmErpCode.TerranovaWorkForce;
                    proc.FST = proc2.FST = MdmWorkOrderStatus.InProgress;
                    proc.FSTP3 = proc2.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc.DTE = proc2.DTE = DateTime.Now;
                    proc = M_PROCDB.Update(proc, uow);
                    proc2 = M_PROCDB.Update(proc2, uow);

                    executionMode = new TrnEnumArrayFilter<MdmWorkOrderExecutionMode>(MdmWorkOrderExecutionMode.Remote);
                    code = new TrnEnumArrayFilter<MdmInternalWorkOrderCode>(MdmInternalWorkOrderCode.DataReading);
                    erpCode = new TrnStringArrayFilter(MdmErpCode.Tamm) { Mode = TrnFilterMode.NotEqual };
                    status = new TrnEnumArrayFilter<MdmWorkOrderStatus>(MdmWorkOrderStatus.InProgress);
                    requestStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Completed);
                    executionStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>();
                    communicationPhaseStatus = new TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus>(MdmWorkOrderMacroPhaseStatus.Disabled);
                    startDate = new TrnDateTimeFilter();
                    dueDate = new TrnDateTimeFilter();
                    dueDate.Value = DateTime.Now.AddDays(1);
                    dueDate.Mode = TrnFilterMode.LesserOrEqual;
                    itemsUpdated = M_PROCDB.MarkForProcessing(marker, executionMode, code, erpCode, status, requestStatus, executionStatus, communicationPhaseStatus, startDate, dueDate, null, null, maxItems, uow);
                    if (itemsUpdated.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    check = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1));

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
        public void TestMarkWorkOrdersInProgressHaveAllCommandsCompleted()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    proc.FST = proc2.FST = MdmWorkOrderStatus.InProgress;
                    proc.FSTP1 = proc2.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = proc2.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);

                    M_PROCD procd10 = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc.IDN,
                        KPROC = proc.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DeviceReprogramming.GetDbValue(),
                        DTRS = DateTime.Now
                    });
                    procd10.FST = MdmCommandStatus.Received;

                    M_PROCD procd11 = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc.IDN,
                        KPROC = proc.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DataReading.GetDbValue(),
                        DTRS = DateTime.Now
                    });

                    M_PROCD procd20 = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc2.IDN,
                        KPROC = proc2.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DeviceReprogramming.GetDbValue(),
                        DTRS = DateTime.Now
                    });

                    M_PROCD procd21 = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc2.IDN,
                        KPROC = proc2.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DataReading.GetDbValue(),
                        DTRS = DateTime.Now
                    });

                    procd10.FST = procd11.FST = procd20.FST = MdmCommandStatus.Completed;
                    procd21.FST = MdmCommandStatus.Pending;

                    procd10 = M_PROCDDB.Create(procd10, uow);
                    procd11 = M_PROCDDB.Create(procd11, uow);
                    procd20 = M_PROCDDB.Create(procd20, uow);
                    procd21 = M_PROCDDB.Create(procd21, uow);

                    int maxItems = 1;
                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var itemsUpdated = M_PROCDB.MarkWorkOrdersInProgressHaveAllCommandsCompleted(marker, maxItems, uow);
                    if (itemsUpdated.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    var check = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1));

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
        public void TestMarkWorkOrdersWithoutProcd()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    proc.FST = proc2.FST = MdmWorkOrderStatus.InProgress;
                    proc.FSTP1 = proc2.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = proc2.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);

                    M_PROCD procd10 = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc.IDN,
                        KPROC = proc.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DeviceReprogramming.GetDbValue(),
                        DTRS = DateTime.Now
                    });
                    procd10.FST = MdmCommandStatus.Received;

                    M_PROCD procd11 = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc.IDN,
                        KPROC = proc.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DataReading.GetDbValue(),
                        DTRS = DateTime.Now
                    });

                    procd10.FST = procd11.FST = MdmCommandStatus.Completed;

                    procd10 = M_PROCDDB.Create(procd10, uow);
                    procd11 = M_PROCDDB.Create(procd11, uow);

                    int maxItems = 1;
                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var itemsUpdated = M_PROCDB.MarkWorkOrdersWithoutProcd(marker, maxItems, uow);
                    if (itemsUpdated.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    var check = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1));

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
        public void TestMarkAndMassiveUpdateKutKseForNewMDMMWorkOrders()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    MSE mse = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context);
                    mse.KSE = null;
                    mse.TYP = null; //MSE.TYP := Meter
                    mse.CODMSE = mse.CODMSE;
                    mse.KS = service;
                    mse = MSEDB.Create(mse, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute.KS = service;
                    ute.CODUTE = ute.CODUTE.Substring(0, 10);
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu.CODMSE = mse.CODMSE;
                    mmu.DMOF = DateTime.MaxValue;
                    mmu = MMUDB.Create(mmu, uow);

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service, });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    M_PROC proc3 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    proc.KUT = proc.KSE = null;
                    proc2.KUT = proc2.KSE = null;
                    proc3.KUT = proc3.KSE = null;
                    proc.SRC = proc2.SRC = proc3.SRC = MdmErpCode.TerranovaReadings;
                    proc.FST = proc2.FST = proc3.FST = MdmWorkOrderStatus.New;
                    proc.FSTP1 = proc2.FSTP1 = proc3.FSTP1 = MdmWorkOrderMacroPhaseStatus.New;

                    proc.CODUTE = ute.CODUTE;
                    proc.CODMSE = mse.CODMSE;
                    proc2.CODUTE = ute.CODUTE + "2";
                    proc2.CODMSE = mse.CODMSE;
                    proc3.CODUTE = ute.CODUTE;
                    proc3.CODMSE = mse.CODMSE + "2";

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);
                    proc3 = M_PROCDB.Create(proc3, uow);

                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    M_PROCDB.MarkKutKseForNewMDMMWorkOrders(marker, 1000, uow);
                    var cnt = M_PROCDB.MassiveUpdateKutKseForNewMDMMWorkOrders(marker, uow);
                    Assert.True(cnt == 3);

                    string mprocId = proc.GetId(uow.Context.Encryptor);
                    string proc2Id = proc2.GetId(uow.Context.Encryptor);
                    string mproc3Id = proc3.GetId(uow.Context.Encryptor);
                    List<string> idItems = new List<string>();
                    idItems.Add(mprocId);
                    idItems.Add(proc2Id);
                    idItems.Add(mproc3Id);
                    var key = new TrnModelKeyArrayFilter<M_PROCKEY>(idItems, uow.Context.Encryptor);
                    var procItems = M_PROCDB.Search(key, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True(procItems.Count == 3 && procItems[0].KUT == ute.KUT && procItems[0].KSE == mse.KSE && string.IsNullOrWhiteSpace(procItems[1].KUT) && string.IsNullOrWhiteSpace(procItems[1].KSE) &&
                        procItems[2].KUT == ute.KUT && string.IsNullOrWhiteSpace(procItems[2].KSE));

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
        public void TestMassiveUpdateExecutionStatusInProgressByCommands()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;
                    var activity = MdmInternalWorkOrderCode.DataReading;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service, });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    proc.KCAM = proc2.KCAM = SampleORM.SampleKey6Numbers;
                    proc.SRC = MdmErpCode.TerranovaWorkForce;
                    proc2.SRC = MdmErpCode.Tamm;
                    proc.ACTC = proc2.ACTC = activity;
                    proc.FST = proc2.FST = MdmWorkOrderStatus.InProgress;
                    proc.FSTP1 = proc2.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = proc2.FSTP2 = MdmWorkOrderMacroPhaseStatus.New;

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);

                    M_PROCD procd = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc.IDN, KPROC = proc.KPROC, DKEY = activity.GetDbValue(), DTRS = DateTime.Now });
                    procd.FST = MdmCommandStatus.Received;

                    M_PROCD procd2 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc2.IDN, KPROC = proc2.KPROC, DKEY = activity.GetDbValue(), DTRS = DateTime.Now });

                    procd = M_PROCDDB.Create(procd, uow);
                    procd2 = M_PROCDDB.Create(procd2, uow);

                    var cnt = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatus(1000, uow);
                    Assert.True(cnt == 1);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True(procItems.Count == 2 && procItems[0].FSTP2 == MdmWorkOrderMacroPhaseStatus.InProgress && procItems[1].FSTP2 == MdmWorkOrderMacroPhaseStatus.New);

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
        public void TestMassiveUpdateCommunicationStatusForExpiredDataReadingWorkOrder()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;
                    var activity = MdmInternalWorkOrderCode.DataReading;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service, });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    proc.KCAM = proc2.KCAM = SampleORM.SampleKey6Numbers;
                    proc.EXMD = proc2.EXMD = MdmWorkOrderExecutionMode.Remote;
                    proc.SRC = MdmErpCode.TerranovaReadings;
                    proc2.SRC = MdmErpCode.Tamm;
                    proc.ACTC = proc2.ACTC = activity;
                    proc.FSTP1 = proc2.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc2.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    proc.FSTP3 = proc2.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc.DTE = proc2.DTE = DateTime.Now.AddDays(-1);

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);

                    var cnt = M_PROCDB.MassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrder(1000, uow);
                    Assert.True(cnt == 2);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True(procItems.Count == 2 && procItems[0].FSTP2 == MdmWorkOrderMacroPhaseStatus.Completed && procItems[1].FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed && procItems[0].FSTP3 == MdmWorkOrderMacroPhaseStatus.New && procItems[1].FSTP3 == MdmWorkOrderMacroPhaseStatus.Disabled);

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
        public void TestMassiveUpdateDataReadingCommunicationStatusNewByExecutionStatus()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;
                    var activity = MdmInternalWorkOrderCode.DataReading;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service, });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    proc.KCAM = proc2.KCAM = SampleORM.SampleKey6Numbers;
                    proc.EXMD = proc2.EXMD = MdmWorkOrderExecutionMode.Remote;
                    proc.SRC = MdmErpCode.TerranovaReadings;
                    proc2.SRC = MdmErpCode.Tamm;
                    proc.ACTC = proc2.ACTC = activity;
                    proc.FSTP1 = proc2.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc2.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    proc.FSTP3 = proc2.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);

                    var cnt = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus(1000, uow);
                    Assert.True(cnt == 1);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True(procItems.Count == 2 && procItems[0].FSTP2 == MdmWorkOrderMacroPhaseStatus.Completed && procItems[1].FSTP2 == MdmWorkOrderMacroPhaseStatus.InProgress && procItems[0].FSTP3 == MdmWorkOrderMacroPhaseStatus.New && procItems[1].FSTP3 == MdmWorkOrderMacroPhaseStatus.Disabled);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }
        public static IEnumerable<object[]> DataReadingProcessWithProcessingRecordsTestData()
        {
            yield return new object[] { new List<MdmReadingStatus>() { }, true };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.Validated }, false };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.New }, false };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.Imported }, true };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.Exported }, true };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.FinalStatus }, true };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.FinalStatus, MdmReadingStatus.New }, false };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.Validated, MdmReadingStatus.New }, false };
            yield return new object[] { new List<MdmReadingStatus>() { MdmReadingStatus.Imported, MdmReadingStatus.FinalStatus }, true };
        }

        // Check that the status update of the data reading processes after the
        // Execution step is performed only if all related M_IREAP records have
        // been imported (i.e. there are no records or there is no record in 
        // New or Validadated status).
        [Theory, MemberData(nameof(DataReadingProcessWithProcessingRecordsTestData))]
        public void TestMassiveUpdateDataReadingCommunicationStatusNewByExecutionStatusCheckReporting(List<MdmReadingStatus> linkedIreapStatus, bool isUpdateExpected)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_IREAP");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;
                    var activity = MdmInternalWorkOrderCode.DataReading;
                    var hesTkt = Guid.NewGuid();
                    var now = DateTime.Now;
                    var startingFSTP2 = MdmWorkOrderMacroPhaseStatus.Completed;
                    var startingFST = MdmCommandStatus.Completed;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(
                        new M_PROC()
                        {
                            IDN = SampleORM.SampleIDN,
                            FST = MdmWorkOrderStatus.InProgress,
                            KS = service
                        });
                    proc.KPROC = SampleORM.SampleKey6Numbers;
                    proc.KCAM = SampleORM.SampleKey6Numbers;
                    proc.EXMD = MdmWorkOrderExecutionMode.Remote;
                    proc.SRC = MdmErpCode.TerranovaReadings;
                    proc.ACTC = activity;
                    proc.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = startingFSTP2;
                    proc.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc = M_PROCDB.Create(proc, uow);

                    M_PROCD procd = SampleORM.BuildSampleM_PROCD(
                        new M_PROCD()
                        {
                            IDN = SampleORM.SampleIDN,
                            KPROC = proc.KPROC,
                            DKEY = MdmCommandCode.TariffReprogramming,
                            FST = startingFST,
                            KSE = proc.KSE,
                            HESTKT = hesTkt
                        });
                    procd = M_PROCDDB.Create(procd, uow);

                    for (int ireapIdx = 0; ireapIdx < linkedIreapStatus.Count; ireapIdx++)
                    {
                        var ireap = new M_IREAP_INSERT()
                        {
                            FST = linkedIreapStatus[ireapIdx],
                            IDN = proc.IDN,
                            KSE = proc.KSE,
                            DTCL = now,
                            TYPL = Abstractions.V1.Readings.MdmReadingMeasureType.MaxFlow_Corrected,
                            TLE = Abstractions.V1.Readings.MdmReadingType.BillingPeriod,
                            TSRC = Abstractions.V1.Readings.MdmReadingOrigin.DataReading,
                            DTE = now,
                            FVAL = Abstractions.V1.Readings.MdmReadingValidity.Ok,
                            RSRC = MdmExternalDataSource.Hes,
                            VTOT = 1.23,
                            REQID = hesTkt,
                            UCD = now
                        };
                        M_IREAPDB.Create(ireap, uow);
                    }
                    
                    var cnt = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus(1000, uow);
                    Assert.Equal(isUpdateExpected ? 1 : 0, cnt);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.Single(procItems);
                    var procItem = procItems.First();

                    Assert.Equal(proc.IDN, procItem.IDN);
                    Assert.Equal(proc.KPROC, procItem.KPROC);
                    Assert.Equal(proc.FSTP2, procItem.FSTP2);
                    Assert.Equal(proc.FST.GetDbValue(), procItem.FST.GetDbValue());
                    Assert.Equal(isUpdateExpected ? MdmWorkOrderMacroPhaseStatus.New : MdmWorkOrderMacroPhaseStatus.Disabled, procItem.FSTP3);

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
        public void TestMassiveUpdateDataReadingExecutionEndedStatusByCommandStatus()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;
                    var activity = MdmInternalWorkOrderCode.DataReading;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service, });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    M_PROC proc3 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    proc.KCAM = proc2.KCAM = SampleORM.SampleKey6Numbers;
                    proc.SRC = MdmErpCode.TerranovaReadings;
                    proc2.SRC = MdmErpCode.TerranovaWorkForce;
                    proc3.SRC = MdmErpCode.Tamm;
                    proc.ACTC = proc2.ACTC = proc3.ACTC = activity;
                    proc.FSTP1 = proc2.FSTP1 = proc3.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = proc2.FSTP2 = proc3.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    proc.FSTP3 = proc2.FSTP3 = proc3.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc.EXMD = proc2.EXMD = proc3.EXMD = MdmWorkOrderExecutionMode.Remote;

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);
                    proc3 = M_PROCDB.Create(proc3, uow);

                    var procd = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc.IDN, KPROC = proc.KPROC, DKEY = activity.GetDbValue(), DTRS = DateTime.Now });
                    procd.FST = MdmCommandStatus.Completed;

                    var procd2 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc2.IDN, KPROC = proc2.KPROC, DKEY = activity.GetDbValue(), DTRS = DateTime.Now });
                    procd2.FST = MdmCommandStatus.Failed;

                    var procd3 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc3.IDN, KPROC = proc3.KPROC, DKEY = activity.GetDbValue(), DTRS = DateTime.Now });
                    procd3.FST = MdmCommandStatus.Pending;

                    procd = M_PROCDDB.Create(procd, uow);
                    procd2 = M_PROCDDB.Create(procd2, uow);
                    procd3 = M_PROCDDB.Create(procd3, uow);

                    var cnt = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(1000, uow);
                    Assert.True(cnt == 2);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True(procItems.Count == 3 && procItems[0].FSTP2 == MdmWorkOrderMacroPhaseStatus.Completed && procItems[1].FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed && procItems[2].FSTP2 == MdmWorkOrderMacroPhaseStatus.InProgress);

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
        public void TestMassiveUpdateExecutionStatusKO()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;
                    var activityRead = MdmInternalWorkOrderCode.DataReading;

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service, });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    M_PROC proc3 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    M_PROC proc4 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.InProgress, KS = service });

                    proc.KCAM = proc2.KCAM = proc3.KCAM = proc4.KCAM = SampleORM.SampleKey6Numbers;
                    proc.SRC = proc2.SRC = MdmErpCode.TerranovaReadings;
                    proc3.SRC = MdmErpCode.TerranovaWorkForce;
                    proc4.SRC = MdmErpCode.Tamm;
                    proc.EXMD = proc3.EXMD = proc4.EXMD = MdmWorkOrderExecutionMode.Remote;
                    proc2.EXMD = MdmWorkOrderExecutionMode.WorkForce;
                    proc.ACTC = proc2.ACTC = activityRead;
                    proc4.ACTC = proc3.ACTC = activityRead;
                    proc.FSTP1 = proc2.FSTP1 = proc3.FSTP1 = proc4.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    proc.FSTP2 = proc2.FSTP2 = proc3.FSTP2 = proc4.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    proc.FSTP3 = proc2.FSTP3 = proc3.FSTP3 = proc4.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc.DTF = proc2.DTF = proc4.DTF = proc3.DTF = null;

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);
                    proc3 = M_PROCDB.Create(proc3, uow);
                    proc4 = M_PROCDB.Create(proc4, uow);

                    M_PROCD procd = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc.IDN, KPROC = proc.KPROC, DKEY = "REATOT", DTRS = DateTime.Now });

                    M_PROCD procd2 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc2.IDN, KPROC = proc2.KPROC, DKEY = "REATOT", DTRS = DateTime.Now });

                    M_PROCD procd3 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc3.IDN, KPROC = proc3.KPROC, DKEY = "REATOT", DTRS = DateTime.Now });

                    M_PROCD procd4 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc4.IDN, KPROC = proc4.KPROC, DKEY = "REATOT", DTRS = DateTime.Now });

                    procd.FST = procd2.FST = procd3.FST = procd4.FST = MdmCommandStatus.Failed;

                    var codeProcdFstd = "G|";
                    var errorMsg1 = "errorMsg1";
                    var errorMsg1ToN = "errorMsg1|errorMsg3|...|errorMsgN";
                    procd.FSTD = null;
                    procd2.FSTD = codeProcdFstd;
                    procd3.FSTD = $"{codeProcdFstd}{errorMsg1}";
                    procd4.FSTD = $"{codeProcdFstd}{errorMsg1ToN}";

                    procd = M_PROCDDB.Create(procd, uow);
                    procd2 = M_PROCDDB.Create(procd2, uow);
                    procd3 = M_PROCDDB.Create(procd3, uow);
                    procd4 = M_PROCDDB.Create(procd4, uow);

                    var cnt = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(100, uow);
                    Assert.True(cnt == 4);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                    var codeProcFstd = "P|";
                    Assert.True(procItems.Count == 4 &&
                        procItems[0].FST == proc.FST &&
                        procItems[1].FST == proc2.FST &&
                        procItems[2].FST == proc3.FST &&
                        procItems[3].FST == proc4.FST &&
                        procItems[0].FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed &&
                        procItems[1].FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed &&
                        procItems[2].FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed &&
                        procItems[3].FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed &&
                        !procItems[0].DTF.HasValue &&
                        !procItems[1].DTF.HasValue &&
                        !procItems[2].DTF.HasValue &&
                        !procItems[3].DTF.HasValue &&
                        procItems[0].FSTD == codeProcFstd &&
                        procItems[1].FSTD == codeProcFstd &&
                        procItems[2].FSTD == $"{codeProcFstd}{errorMsg1}" &&
                        procItems[3].FSTD == $"{codeProcFstd}{errorMsg1ToN}" &&
                        procItems[0].FSTP3 == MdmWorkOrderMacroPhaseStatus.Disabled &&
                        procItems[1].FSTP3 == MdmWorkOrderMacroPhaseStatus.Disabled &&
                        procItems[2].FSTP3 == MdmWorkOrderMacroPhaseStatus.Disabled &&
                        procItems[3].FSTP3 == MdmWorkOrderMacroPhaseStatus.Disabled
                        );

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
        public void MassiveUpdateOfDataReadingWorkOrderExecutionStatusByCommandOutcome_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    var procBase = new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.InProgress,
                        KS = service,
                        FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed,
                        FSTP2 = MdmWorkOrderMacroPhaseStatus.New,
                        FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled,
                        SRC = MdmErpCode.Tamm,
                        ACTC = MdmInternalWorkOrderCode.DataReading,
                        KCAM = SampleORM.SampleKey6Numbers
                    };

                    var proc1 = SampleORM.BuildSampleM_PROC(procBase);
                    var proc2 = SampleORM.BuildSampleM_PROC(procBase);
                    var proc3 = SampleORM.BuildSampleM_PROC(procBase);

                    proc1 = M_PROCDB.Create(proc1, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);
                    proc3 = M_PROCDB.Create(proc3, uow);

                    var dkey = "REATOT";
                    M_PROCD procd1 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc1.IDN, KPROC = proc1.KPROC, DKEY = dkey, DTRS = DateTime.Now, FST = MdmCommandStatus.New });
                    M_PROCD procd2 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc2.IDN, KPROC = proc2.KPROC, DKEY = dkey, DTRS = DateTime.Now, FST = MdmCommandStatus.Completed, FSTD = "Fake" });
                    M_PROCD procd3 = SampleORM.BuildSampleM_PROCD(new M_PROCD() { IDN = proc3.IDN, KPROC = proc3.KPROC, DKEY = dkey, DTRS = DateTime.Now, FST = MdmCommandStatus.Failed, FSTD = "G|Error message" });

                    procd1 = M_PROCDDB.Create(procd1, uow);
                    procd2 = M_PROCDDB.Create(procd2, uow);
                    procd3 = M_PROCDDB.Create(procd3, uow);

                    var cnt = M_PROCDB.MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(100, uow);
                    Assert.True(cnt == 2);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                    Assert.True(procItems.Exists(x => x.FSTP2 == MdmWorkOrderMacroPhaseStatus.Completed));
                    Assert.True(procItems.Exists(x => x.FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed));

                    var procCompleted = procItems.Find(x => x.FSTP2 == MdmWorkOrderMacroPhaseStatus.Completed);
                    Assert.True(procCompleted.FSTD.IsNullOrEmpty());

                    var procFailed = procItems.Find(x => x.FSTP2 == MdmWorkOrderMacroPhaseStatus.Failed);
                    Assert.True(procFailed.FSTD == "P|Error message");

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
        public void TestMassiveUpdateRequestEndedStatusDataReadingByMarker()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;
                    MSE mse = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context);
                    mse.KSE = null;
                    mse.TYP = null; //MSE.TYP := Meter
                    mse.CODMSE = mse.CODMSE;
                    mse.KS = service;
                    mse = MSEDB.Create(mse, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Gas, uow.Context);
                    ute.KUT = null;
                    ute.KS = service;
                    ute.CODUTE = ute.CODUTE.Substring(0, 10);
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu.CODMSE = mse.CODMSE;
                    mmu.DMOF = DateTime.MaxValue;
                    mmu = MMUDB.Create(mmu, uow);

                    var activityRepo = MdmInternalWorkOrderCode.DeviceReprogramming;
                    var activityRead = MdmInternalWorkOrderCode.DataReading;
                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service, });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    M_PROC proc3 = SampleORM.BuildSampleM_PROC(new M_PROC() { IDN = SampleORM.SampleIDN, FST = MdmWorkOrderStatus.New, KS = service });

                    proc.EXMD = proc2.EXMD = proc3.EXMD = MdmWorkOrderExecutionMode.Remote;
                    proc.SRC = proc2.SRC = proc3.SRC = "D";
                    proc.ACTC = proc2.ACTC = activityRead;
                    proc3.ACTC = activityRepo;
                    proc.FSTP1 = proc2.FSTP1 = proc3.FSTP1 = MdmWorkOrderMacroPhaseStatus.New;
                    proc.FSTP2 = proc2.FSTP2 = proc3.FSTP2 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc.FSTP3 = proc2.FSTP3 = proc3.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    proc.CODUTE = proc3.CODUTE = ute.CODUTE;
                    proc2.CODUTE = "999999999999";
                    proc.CODMSE = proc3.CODMSE = mse.CODMSE;
                    proc2.CODMSE = proc3.CODMSE = "999999999999";
                    proc.KUT = proc2.KUT = proc3.KUT = string.Empty;
                    proc.KSE = proc2.KSE = proc3.KSE = string.Empty;

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);
                    proc3 = M_PROCDB.Create(proc3, uow);

                    //update ptag, kut and kse                                                 
                    M_PROCDB.MarkKutKseForNewMDMMWorkOrders(marker, 1000, uow);
                    M_PROCDB.MassiveUpdateKutKseForNewMDMMWorkOrders(marker, uow);

                    var cnt = M_PROCDB.MassiveMarkedMDMMWorkOrdersValidation(marker, uow);
                    Assert.True(cnt == 3);

                    var procItems = M_PROCDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True(procItems.Count == 3 &&
                        procItems[0].FST == MdmWorkOrderStatus.New &&
                        procItems[1].FST == MdmWorkOrderStatus.Failed &&
                        procItems[2].FST == MdmWorkOrderStatus.Failed &&
                        string.IsNullOrWhiteSpace(procItems[0].FSTD) &&
                        !string.IsNullOrWhiteSpace(procItems[1].FSTD) &&
                        !string.IsNullOrWhiteSpace(procItems[2].FSTD) &&
                        !procItems[0].DTF.HasValue &&
                        procItems[1].DTF.HasValue &&
                        procItems[2].DTF.HasValue &&
                        procItems[0].FSTP1 == MdmWorkOrderMacroPhaseStatus.Completed &&
                        procItems[1].FSTP1 == MdmWorkOrderMacroPhaseStatus.Failed &&
                        procItems[2].FSTP1 == MdmWorkOrderMacroPhaseStatus.Failed
                        );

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