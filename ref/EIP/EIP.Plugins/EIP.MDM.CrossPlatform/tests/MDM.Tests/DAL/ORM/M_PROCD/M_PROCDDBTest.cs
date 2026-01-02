using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_PROCDDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_PROCDCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_PROC m_proc = SampleORM.BuildSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.New,
                        KS = MdmServiceKind.Gas
                    });

                    m_proc = M_PROCDB.Create(m_proc, uow);

                    var dkey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.DeviceReprogramming);

                    M_PROCD m_procd = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        FST = MdmCommandStatus.Pending,
                        DKEY = dkey,
                        DTRS = DateTime.Now,
                        FPY = true
                    });

                    if (!NotNullAndEquals(m_procd, M_PROCDDB.Create(m_procd, uow)))
                        throw new InvalidOperationException("Create M_PROCD failed!");

                    Assert.True(m_procd.FPY);

                    if (!NotNullAndEquals(m_procd, M_PROCDDB.Load(m_procd, uow)))
                        throw new InvalidOperationException("Load M_PROCD failed!");

                    if (!NotNullAndEquals(m_procd, M_PROCDDB.LoadForInternalCommand(m_proc, m_procd, uow)))
                        throw new InvalidOperationException("Load M_PROCD InternalCommand failed!");

                    if (!NotNullAndEquals(m_procd, M_PROCDDB.LoadForInternalCommandHes(m_proc, m_procd, uow)))
                        throw new InvalidOperationException("Load M_PROCD InternalCommandHes failed!");

                    if (!NotNullAndEquals(m_procd, M_PROCDDB.Search(new TrnModelKeyArrayFilter<M_PROCDKEY>(m_procd, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_PROCD failed!");

                    if (!NotNullAndEquals(m_procd, M_PROCDDB.Search(new TrnModelKeyArrayFilter<M_PROCDKEY>(m_procd, uow.Encryptor), new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_PROCD InternalCommand failed!");

                    if (!NotNullAndEquals(m_procd, M_PROCDDB.SearchForInternalCommandHes(new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_PROCD InternalCommandHes failed!");

                    m_procd.FST = MdmCommandStatus.Completed;
                    m_procd.FPY = false;
                    if (!NotNullAndEquals(m_procd, M_PROCDDB.Update(m_procd, uow)))
                        throw new InvalidOperationException("Update M_PROCD failed!");

                    Assert.False(m_procd.FPY);

                    if (M_PROCDDB.Delete(m_procd, uow) != 1)
                        throw new InvalidOperationException("Delete M_PROCD failed");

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
        public void TestMarkForProcessing()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_PROC proc = SampleORM.BuildSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.New,
                        KS = MdmServiceKind.Gas
                    });

                    M_PROC proc2 = SampleORM.BuildSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.New,
                        KS = MdmServiceKind.Gas
                    });

                    proc = M_PROCDB.Create(proc, uow);
                    proc2 = M_PROCDB.Create(proc2, uow);

                    var dkey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.DeviceReprogramming);

                    M_PROCD procd = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc.IDN,
                        KPROC = proc.KPROC,
                        FST = MdmCommandStatus.New,
                        DKEY = dkey,
                        DTRS = DateTime.Now,
                        DAT = "Dat content",
                    });

                    M_PROCD procd2 = SampleORM.BuildSampleM_PROCD(new M_PROCD()
                    {
                        IDN = proc2.IDN,
                        KPROC = proc2.KPROC,
                        FST = MdmCommandStatus.New,
                        DKEY = dkey,
                        DTRS = DateTime.Now,
                        DTR = DateTime.Now,
                    });

                    procd.FST = MdmCommandStatus.Received;
                    procd2.FST = MdmCommandStatus.Received;

                    procd = M_PROCDDB.Create(procd, uow);
                    procd2 = M_PROCDDB.Create(procd2, uow);

                    int maxItems = 1;
                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var itemsUpdated = M_PROCDDB.Mark(marker, MdmCommandStatus.Received, maxItems, uow);
                    if (itemsUpdated.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    var check = M_PROCDDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1));

                    Assert.Contains(check, x => x.DAT == procd.DAT);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_PROCD a, M_PROCD b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KPROC == b.KPROC &&
                a.DKEY == b.DKEY);
        }

        private bool NotNullAndEquals(M_PROCD a, M_PROCDEx b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KPROC == b.KPROC &&
                a.DKEY == b.DKEY);
        }

        [Fact]
        public void Test_CreateUpdateCustom()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var raw = new WorkOrderDataReadingElectricContentV1() { Code = MdmCommandCode.DataReadingTotalizers, Criteria = MdmDataReadingFilterMode.Billing, BillingPeriod = MdmDataReadingBillingPeriod.Last };

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_PROC m_proc = SampleORM.BuildSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.New,
                        KS = MdmServiceKind.Electric,
                        ACTC = MdmInternalWorkOrderCode.DataReading,
                    });

                    m_proc = M_PROCDB.Create(m_proc, uow);

                    var cmd1 = new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        DKEY = "PROCD1",
                        KSE = m_proc.KSE,
                        DATRS = raw.SerializeAsJson(uow.Context),
                        FST = MdmCommandStatus.New,
                    };

                    var cmd2 = new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        DKEY = "PROCD2",
                        KSE = m_proc.KSE,
                        DATRS = raw.SerializeAsJson(uow.Context),
                        FST = MdmCommandStatus.New,
                        FPY = true
                    };

                    var cmd3 = new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        DKEY = "PROCD3",
                        KSE = m_proc.KSE,
                        DATRS = raw.SerializeAsJson(uow.Context),
                        FST = MdmCommandStatus.New,
                    };

                    List<M_PROCD> items = new List<M_PROCD>();
                    items.Add(cmd1);
                    items.Add(cmd2);
                    items.Add(cmd3);

                    var affectedRows = M_PROCDDB.BulkCreate(items, uow);
                    Assert.True(affectedRows == items.Count());

                    var cmd1SentInfo = new M_PROCD_SENT_INFO_WITHOUT_RESPONSE()
                    {
                        Key = new M_PROCDKEY() { IDN = cmd1.IDN, KPROC = cmd1.KPROC, DKEY = cmd1.DKEY },
                        Hestkt = Guid.NewGuid(),
                        Datrs = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterMeterResponse xmlns:ns2=\"http://twobeat.enel.com/entermeter/types/1.0\" ns2:replyId=\"2423432\" ns2:result=\"2341\"/>",
                        Dtrs = DateTime.Now,
                        Hestktgrp = Guid.NewGuid(),
                    };
                    var cmd2SentInfo = new M_PROCD_SENT_INFO_WITHOUT_RESPONSE()
                    {
                        Key = new M_PROCDKEY() { IDN = cmd2.IDN, KPROC = cmd2.KPROC, DKEY = cmd2.DKEY },
                        Hestkt = Guid.NewGuid(),
                    };
                    var cmd3SentInfo = new M_PROCD_SENT_INFO_WITHOUT_RESPONSE()
                    {
                        Key = new M_PROCDKEY() { IDN = cmd3.IDN, KPROC = cmd3.KPROC, DKEY = cmd3.DKEY },
                        Hestkt = Guid.NewGuid(),
                        Datrs = "contenuto inviato con l'apice",
                    };

                    List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE> sentCommandsInfo = new List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE>();
                    sentCommandsInfo.Add(cmd1SentInfo);
                    sentCommandsInfo.Add(cmd2SentInfo);
                    sentCommandsInfo.Add(cmd3SentInfo);

                    affectedRows = M_PROCDDB.BulkUpdateForSentItemsIfAllowed(sentCommandsInfo,true, uow);
                    Assert.True(affectedRows == sentCommandsInfo.Count());

                    cmd1 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd1.IDN, KPROC = cmd1.KPROC, DKEY = cmd1.DKEY }, uow);
                    Assert.True(cmd1.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd1.HESTKT == cmd1SentInfo.Hestkt);
                    Assert.True(cmd1.HESTKTGRP == cmd1SentInfo.Hestktgrp);

                    cmd2 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd2.IDN, KPROC = cmd2.KPROC, DKEY = cmd2.DKEY }, uow);
                    Assert.True(cmd2.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd2.HESTKT == cmd2SentInfo.Hestkt);

                    cmd3 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd3.IDN, KPROC = cmd3.KPROC, DKEY = cmd3.DKEY }, uow);
                    Assert.True(cmd3.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd3.HESTKT == cmd3SentInfo.Hestkt);
                    Assert.True(cmd3.DATRS == cmd3SentInfo.Datrs);

                    var cmd1AcceptedInfo = new M_PROCD_ACCEPTED_INFO()
                    {
                        Hestkt = cmd1.HESTKT.ToString(),
                        Dtar = DateTime.Now,
                        Datar = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterMeterResponse xmlns:ns2=\"http://twobeat.enel.com/entermeter/types/1.0\" ns2:replyId=\"2423432\" ns2:result=\"2341\"/>",
                    };
                    var cmd2AcceptedInfo = new M_PROCD_ACCEPTED_INFO()
                    {
                        Hestkt = cmd2.HESTKT.ToString(),
                        Dtar = DateTime.Now,
                    };
                    List<M_PROCD_ACCEPTED_INFO> acceptedCommandInfo = new List<M_PROCD_ACCEPTED_INFO>();
                    acceptedCommandInfo.Add(cmd1AcceptedInfo);
                    acceptedCommandInfo.Add(cmd2AcceptedInfo);

                    affectedRows = M_PROCDDB.BulkUpdateForAcceptedItemsIfAllowed(acceptedCommandInfo, uow);
                    Assert.True(affectedRows == acceptedCommandInfo.Count());

                    Func<DateTime, DateTime> CleanDateTimeForTest = (dt) =>
                    {
                        return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
                    };

                    cmd1 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd1.IDN, KPROC = cmd1.KPROC, DKEY = cmd1.DKEY }, uow);
                    Assert.True(cmd1.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd1.HESTKT.ToString() == cmd1AcceptedInfo.Hestkt);
                    Assert.True(CleanDateTimeForTest(cmd1.DTAR.Value) == CleanDateTimeForTest(cmd1AcceptedInfo.Dtar.Value));
                    Assert.True(cmd1.DATAR == cmd1AcceptedInfo.Datar);

                    cmd2 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd2.IDN, KPROC = cmd2.KPROC, DKEY = cmd2.DKEY }, uow);
                    Assert.True(cmd2.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd2.HESTKT.ToString() == cmd2AcceptedInfo.Hestkt);
                    Assert.True(CleanDateTimeForTest(cmd2.DTAR.Value) == CleanDateTimeForTest(cmd2AcceptedInfo.Dtar.Value));


                    affectedRows = M_PROCDDB.UpdateOutcomeReceivedByTicket(cmd1.HESTKT.ToString(), DateTime.Now, "dator1 con l'apice", uow);
                    Assert.True(affectedRows == 1);

                    affectedRows = M_PROCDDB.UpdateOutcomeReceivedByTicket(cmd2.HESTKT.ToString(), DateTime.Now, "dator2 con l'apice", uow);
                    Assert.True(affectedRows == 1);

                    var cmd3RejectedInfo = new M_PROCD_REJECTED_INFO()
                    {
                        Hestkt = cmd3.HESTKT.ToString(),
                        Dtar = DateTime.Now,
                        Datar = "Datar rejected con l'apice",
                        Fstd = "ERR01|Descrizione errore con l'apice",
                    };
                    List<M_PROCD_REJECTED_INFO> rejectedCommandInfo = new List<M_PROCD_REJECTED_INFO>();
                    rejectedCommandInfo.Add(cmd3RejectedInfo);
                    affectedRows = M_PROCDDB.BulkUpdateForRejectedItemsIfAllowed(rejectedCommandInfo,false, uow);
                    Assert.True(affectedRows == rejectedCommandInfo.Count());

                    cmd3 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd3.IDN, KPROC = cmd3.KPROC, DKEY = cmd3.DKEY }, uow);
                    Assert.True(cmd3.FST == MdmCommandStatus.Failed);
                    Assert.True(cmd3.HESTKT.ToString() == cmd3RejectedInfo.Hestkt);
                    Assert.True(CleanDateTimeForTest(cmd3.DTAR.Value) == CleanDateTimeForTest(cmd3RejectedInfo.Dtar.Value));
                    Assert.True(cmd3.DATAR == cmd3RejectedInfo.Datar);
                    Assert.True(cmd3.FSTD == cmd3RejectedInfo.Fstd);

                    var cmd1ProcessedInfo = new M_PROCD_PROCESSED_INFO()
                    {
                        Key = new M_PROCDKEY() { IDN = cmd1.IDN, KPROC = cmd1.KPROC, DKEY = cmd1.DKEY },
                        Fst = MdmCommandStatus.Completed,
                        Dtex = DateTime.Now,
                    };
                    var cmd2ProcessedInfo = new M_PROCD_PROCESSED_INFO()
                    {
                        Key = new M_PROCDKEY() { IDN = cmd2.IDN, KPROC = cmd2.KPROC, DKEY = cmd2.DKEY },
                        Fst = MdmCommandStatus.Failed,
                        Dtex = DateTime.Now,
                        Fstd = "ERR02|Errore in parsing con l'apice"
                    };
                    List<M_PROCD_PROCESSED_INFO> commandsProcessedInfo = new List<M_PROCD_PROCESSED_INFO>();
                    commandsProcessedInfo.Add(cmd1ProcessedInfo);
                    commandsProcessedInfo.Add(cmd2ProcessedInfo);
                    affectedRows = M_PROCDDB.BulkUpdateForProcessedItemsIfAllowed(commandsProcessedInfo, uow);
                    Assert.True(affectedRows == commandsProcessedInfo.Count());

                    cmd1 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd1.IDN, KPROC = cmd1.KPROC, DKEY = cmd1.DKEY }, uow);
                    Assert.True(cmd1.FST == cmd1ProcessedInfo.Fst);
                    Assert.True(CleanDateTimeForTest(cmd1.DTEX.Value) == CleanDateTimeForTest(cmd1ProcessedInfo.Dtex.Value));

                    cmd2 = M_PROCDDB.Load(new M_PROCDKEY() { IDN = cmd2.IDN, KPROC = cmd2.KPROC, DKEY = cmd2.DKEY }, uow);
                    Assert.True(cmd2.FST == cmd2ProcessedInfo.Fst);
                    Assert.True(CleanDateTimeForTest(cmd2.DTEX.Value) == CleanDateTimeForTest(cmd2ProcessedInfo.Dtex.Value));
                    Assert.True(cmd2.FSTD == cmd2ProcessedInfo.Fstd);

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