using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_CMDDBTest : MdmNonParallelTester
    {
        /*
        [Fact]
        public void TestM_CMDCreateLoadSearchUpdateDelete()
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

                    M_CMD m_cmd = SampleORM.BuildSampleM_CMD(new M_CMD()
                    {
                        IDN = m_proc.IDN,
                        KCMD = m_proc.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DeviceReprogramming.GetDbValue(),
                        TSRC = MdmCommandSource.WorkOrder,
                        FST = MdmCommandStatus.Pending,
                        DTRS = DateTime.Now,
                        FPY = true
                    });

                    if (!NotNullAndEquals(m_cmd, M_CMDDB.Create(m_cmd, uow)))
                        throw new InvalidOperationException("Create M_CMD failed!");

                    Assert.True(m_cmd.FPY);

                    if (!NotNullAndEquals(m_cmd, M_CMDDB.Load(m_cmd, uow)))
                        throw new InvalidOperationException("Load M_CMD failed!");

                    if (!NotNullAndEquals(m_cmd, M_CMDDB.LoadForInternalCommand(m_proc, null, m_cmd, uow)))
                        throw new InvalidOperationException("Load M_CMD InternalCommand failed!");

                    if (!NotNullAndEquals(m_cmd, M_CMDDB.LoadForInternalCommandHes(m_proc, null, m_cmd, uow)))
                        throw new InvalidOperationException("Load M_CMD InternalCommandHes failed!");

                    if (!NotNullAndEquals(m_cmd, M_CMDDB.Search(MdmCommandSource.WorkOrder, new TrnModelKeyArrayFilter<M_CMDKEY>(m_cmd, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_CMD failed!");

                    if (!NotNullAndEquals(m_cmd, M_CMDDB.Search(MdmCommandSource.WorkOrder, new TrnModelKeyArrayFilter<M_CMDKEY>(m_cmd, uow.Encryptor), new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_CMD InternalCommand failed!");

                    if (!NotNullAndEquals(m_cmd, M_CMDDB.SearchForInternalCommandHesFromProcess(new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_CMD InternalCommandHes failed!");

                    m_cmd.FST = MdmCommandStatus.Completed;
                    m_cmd.FPY = false;
                    if (!NotNullAndEquals(m_cmd, M_CMDDB.Update(m_cmd, uow)))
                        throw new InvalidOperationException("Update M_CMD failed!");

                    Assert.False(m_cmd.FPY);

                    if (M_CMDDB.Delete(m_cmd, uow) != 1)
                        throw new InvalidOperationException("Delete M_CMD failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }*/

        /*
        [Fact]
        public void TestMarkForProcessing()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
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

                    M_CMD cmd1 = SampleORM.BuildSampleM_CMD(new M_CMD()
                    {
                        IDN = proc.IDN,
                        KCMD = proc.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DeviceReprogramming.GetDbValue(),
                        TSRC = MdmCommandSource.WorkOrder,
                        FST = MdmCommandStatus.New,
                        DTRS = DateTime.Now,
                        DAT = "Dat content",
                    });

                    M_CMD cmd2 = SampleORM.BuildSampleM_CMD(new M_CMD()
                    {
                        IDN = proc2.IDN,
                        KCMD = proc2.KPROC,
                        DKEY = MdmInternalWorkOrderCode.DeviceReprogramming.GetDbValue(),
                        TSRC = MdmCommandSource.WorkOrder,
                        FST = MdmCommandStatus.New,
                        DTRS = DateTime.Now,
                        DTR = DateTime.Now,
                    });

                    cmd1.FST = MdmCommandStatus.Received;
                    cmd2.FST = MdmCommandStatus.Received;

                    cmd1 = M_CMDDB.Create(cmd1, uow);
                    cmd2 = M_CMDDB.Create(cmd2, uow);

                    int maxItems = 1;
                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var itemsUpdated = M_CMDDB.Mark(marker, MdmCommandStatus.Received, maxItems, uow);
                    if (itemsUpdated.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    var check = M_CMDDB.Search(MdmCommandSource.WorkOrder, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1));

                    Assert.Contains(check, x => x.DAT == cmd1.DAT);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }*/

        private bool NotNullAndEquals(M_CMD a, M_CMD b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KCMD == b.KCMD &&
                a.DKEY == b.DKEY &&
                a.TSRC == b.TSRC);
        }

        private bool NotNullAndEquals(M_CMD a, M_CMDEx b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KCMD == b.KCMD &&
                a.DKEY == b.DKEY &&
                a.TSRC == b.TSRC);
        }

        [Fact]
        public void Test_CreateUpdateCustom()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var raw = new WorkOrderDataReadingElectricContentV1() { Code = MdmDataReadingCode.Totalizers, Criteria = MdmDataReadingFilterMode.Billing, BillingPeriod = MdmDataReadingBillingPeriod.Last };

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_PROC m_proc = SampleORM.BuildSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.New,
                        KS = MdmServiceKind.Electric,
                        ACTC = MdmInternalWorkOrderCode.DataReading,
                    });

                    m_proc = M_PROCDB.Create(m_proc, uow);

                    var cmd1 = new M_CMD()
                    {
                        IDN = m_proc.IDN,
                        KCMD = m_proc.KPROC,
                        DKEY = "PROCD1",
                        TSRC = MdmCommandSource.WorkOrder,
                        KSE = m_proc.KSE,
                        DATRS = raw.SerializeAsJson(uow.Context),
                        FST = MdmCommandStatus.New,
                    };

                    var cmd2 = new M_CMD()
                    {
                        IDN = m_proc.IDN,
                        KCMD = m_proc.KPROC,
                        DKEY = "PROCD2",
                        TSRC = MdmCommandSource.WorkOrder,
                        KSE = m_proc.KSE,
                        DATRS = raw.SerializeAsJson(uow.Context),
                        FST = MdmCommandStatus.New,
                        FPY = true
                    };

                    var cmd3 = new M_CMD()
                    {
                        IDN = m_proc.IDN,
                        KCMD = m_proc.KPROC,
                        DKEY = "PROCD3",
                        TSRC = MdmCommandSource.WorkOrder,
                        KSE = m_proc.KSE,
                        DATRS = raw.SerializeAsJson(uow.Context),
                        FST = MdmCommandStatus.New,
                    };

                    List<M_CMD> items = new List<M_CMD>();
                    items.Add(cmd1);
                    items.Add(cmd2);
                    items.Add(cmd3);

                    var affectedRows = M_CMDDB.BulkCreate(items, uow);
                    Assert.True(affectedRows == items.Count());

                    var cmd1SentInfo = new M_CMD_SENT_INFO_WITHOUT_RESPONSE()
                    {
                        Key = new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC },
                        Hestkt = Guid.NewGuid(),
                        Datrs = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterMeterResponse xmlns:ns2=\"http://twobeat.enel.com/entermeter/types/1.0\" ns2:replyId=\"2423432\" ns2:result=\"2341\"/>",
                        Dtrs = DateTime.Now,
                        Hestktgrp = Guid.NewGuid(),
                    };
                    var cmd2SentInfo = new M_CMD_SENT_INFO_WITHOUT_RESPONSE()
                    {
                        Key = new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC },
                        Hestkt = Guid.NewGuid(),
                    };
                    var cmd3SentInfo = new M_CMD_SENT_INFO_WITHOUT_RESPONSE()
                    {
                        Key = new M_CMDKEY() { IDN = cmd3.IDN, KCMD = cmd3.KCMD, DKEY = cmd3.DKEY, TSRC = cmd3.TSRC },
                        Hestkt = Guid.NewGuid(),
                        Datrs = "contenuto inviato con l'apice",
                    };

                    List<M_CMD_SENT_INFO_WITHOUT_RESPONSE> sentCommandsInfo = new List<M_CMD_SENT_INFO_WITHOUT_RESPONSE>();
                    sentCommandsInfo.Add(cmd1SentInfo);
                    sentCommandsInfo.Add(cmd2SentInfo);
                    sentCommandsInfo.Add(cmd3SentInfo);

                    affectedRows = M_CMDDB.BulkUpdateForSentItemsIfAllowed(sentCommandsInfo,true, uow);
                    Assert.True(affectedRows == sentCommandsInfo.Count());

                    cmd1 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC }, uow);
                    Assert.True(cmd1.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd1.HESTKT == cmd1SentInfo.Hestkt);
                    Assert.True(cmd1.HESTKTGRP == cmd1SentInfo.Hestktgrp);

                    cmd2 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC }, uow);
                    Assert.True(cmd2.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd2.HESTKT == cmd2SentInfo.Hestkt);

                    cmd3 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd3.IDN, KCMD = cmd3.KCMD, DKEY = cmd3.DKEY, TSRC = cmd3.TSRC }, uow);
                    Assert.True(cmd3.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd3.HESTKT == cmd3SentInfo.Hestkt);
                    Assert.True(cmd3.DATRS == cmd3SentInfo.Datrs);

                    var cmd1AcceptedInfo = new M_CMD_ACCEPTED_INFO()
                    {
                        Hestkt = cmd1.HESTKT.ToString(),
                        Dtar = DateTime.Now,
                        Datar = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterMeterResponse xmlns:ns2=\"http://twobeat.enel.com/entermeter/types/1.0\" ns2:replyId=\"2423432\" ns2:result=\"2341\"/>",
                    };
                    var cmd2AcceptedInfo = new M_CMD_ACCEPTED_INFO()
                    {
                        Hestkt = cmd2.HESTKT.ToString(),
                        Dtar = DateTime.Now,
                    };
                    List<M_CMD_ACCEPTED_INFO> acceptedCommandInfo = new List<M_CMD_ACCEPTED_INFO>();
                    acceptedCommandInfo.Add(cmd1AcceptedInfo);
                    acceptedCommandInfo.Add(cmd2AcceptedInfo);

                    affectedRows = M_CMDDB.BulkUpdateForAcceptedItemsIfAllowed(acceptedCommandInfo, uow);
                    Assert.True(affectedRows == acceptedCommandInfo.Count());

                    Func<DateTime, DateTime> CleanDateTimeForTest = (dt) =>
                    {
                        return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
                    };

                    cmd1 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC }, uow);
                    Assert.True(cmd1.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd1.HESTKT.ToString() == cmd1AcceptedInfo.Hestkt);
                    Assert.True(CleanDateTimeForTest(cmd1.DTAR.Value) == CleanDateTimeForTest(cmd1AcceptedInfo.Dtar.Value));
                    Assert.True(cmd1.DATAR == cmd1AcceptedInfo.Datar);

                    cmd2 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC }, uow);
                    Assert.True(cmd2.FST == MdmCommandStatus.Pending);
                    Assert.True(cmd2.HESTKT.ToString() == cmd2AcceptedInfo.Hestkt);
                    Assert.True(CleanDateTimeForTest(cmd2.DTAR.Value) == CleanDateTimeForTest(cmd2AcceptedInfo.Dtar.Value));


                    affectedRows = M_CMDDB.UpdateOutcomeReceivedByTicket(cmd1.HESTKT.ToString(), DateTime.Now, "dator1 con l'apice", uow);
                    Assert.True(affectedRows == 1);

                    affectedRows = M_CMDDB.UpdateOutcomeReceivedByTicket(cmd2.HESTKT.ToString(), DateTime.Now, "dator2 con l'apice", uow);
                    Assert.True(affectedRows == 1);

                    var cmd3RejectedInfo = new M_CMD_REJECTED_INFO()
                    {
                        Hestkt = cmd3.HESTKT.ToString(),
                        Dtar = DateTime.Now,
                        Datar = "Datar rejected con l'apice",
                        Fstd = "ERR01|Descrizione errore con l'apice",
                    };
                    List<M_CMD_REJECTED_INFO> rejectedCommandInfo = new List<M_CMD_REJECTED_INFO>();
                    rejectedCommandInfo.Add(cmd3RejectedInfo);
                    affectedRows = M_CMDDB.BulkUpdateForRejectedItemsIfAllowed(rejectedCommandInfo, false, uow);
                    Assert.True(affectedRows == rejectedCommandInfo.Count());

                    cmd3 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd3.IDN, KCMD = cmd3.KCMD, DKEY = cmd3.DKEY, TSRC = cmd3.TSRC }, uow);
                    Assert.True(cmd3.FST == MdmCommandStatus.Failed);
                    Assert.True(cmd3.HESTKT.ToString() == cmd3RejectedInfo.Hestkt);
                    Assert.True(CleanDateTimeForTest(cmd3.DTAR.Value) == CleanDateTimeForTest(cmd3RejectedInfo.Dtar.Value));
                    Assert.True(cmd3.DATAR == cmd3RejectedInfo.Datar);
                    Assert.True(cmd3.FSTD == cmd3RejectedInfo.Fstd);

                    var cmd1ProcessedInfo = new M_CMD_PROCESSED_INFO()
                    {
                        Key = new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC },
                        Fst = MdmCommandStatus.Completed,
                        Dtex = DateTime.Now,
                    };
                    var cmd2ProcessedInfo = new M_CMD_PROCESSED_INFO()
                    {
                        Key = new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC },
                        Fst = MdmCommandStatus.Failed,
                        Dtex = DateTime.Now,
                        Fstd = "ERR02|Errore in parsing con l'apice"
                    };
                    List<M_CMD_PROCESSED_INFO> commandsProcessedInfo = new List<M_CMD_PROCESSED_INFO>();
                    commandsProcessedInfo.Add(cmd1ProcessedInfo);
                    commandsProcessedInfo.Add(cmd2ProcessedInfo);
                    affectedRows = M_CMDDB.BulkUpdateForProcessedItemsIfAllowed(commandsProcessedInfo, uow);
                    Assert.True(affectedRows == commandsProcessedInfo.Count());

                    cmd1 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC }, uow);
                    Assert.True(cmd1.FST == cmd1ProcessedInfo.Fst);
                    Assert.True(CleanDateTimeForTest(cmd1.DTEX.Value) == CleanDateTimeForTest(cmd1ProcessedInfo.Dtex.Value));

                    cmd2 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC }, uow);
                    Assert.True(cmd2.FST == cmd2ProcessedInfo.Fst);
                    Assert.True(CleanDateTimeForTest(cmd2.DTEX.Value) == CleanDateTimeForTest(cmd2ProcessedInfo.Dtex.Value));
                    Assert.True(cmd2.FSTD == cmd2ProcessedInfo.Fstd);

                    var qb = uow.CreateQueryBuilder();

                    var cmdKey = new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC };
                    qb.Append("update M_CMD set FST = @FST where IDN = @IDN and KCMD = @KCMD and DKEY = @DKEY and TSRC = @TSRC");
                    qb.AddParams(cmdKey);
                    qb.AddParam("FST", MdmCommandStatus.Received);
                    Assert.Equal(1, qb.Execute());

                    cmdKey = new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC };
                    qb.Append("update M_CMD set FST = @FST where IDN = @IDN and KCMD = @KCMD and DKEY = @DKEY and TSRC = @TSRC");
                    qb.AddParams(cmdKey);
                    qb.AddParam("FST", MdmCommandStatus.Received);
                    Assert.Equal(1, qb.Execute());

                    cmd1ProcessedInfo = new M_CMD_PROCESSED_INFO()
                    {
                        Key = new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC },
                        Fst = MdmCommandStatus.Completed,
                        Dtex = DateTime.Now,
                    };
                    cmd2ProcessedInfo = new M_CMD_PROCESSED_INFO()
                    {
                        Key = new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC },
                        Fst = MdmCommandStatus.Failed,
                        Dtex = DateTime.Now,
                        Fstd = "ERR02|Errore in parsing con lunghezza oltre 255 caratteri. Errore in parsing con lunghezza oltre 255 caratteri. Errore in parsing con lunghezza oltre 255 caratteri. Errore in parsing con lunghezza oltre 255 caratteri. ERR02|Errore in parsing con lunghezza oltre 255 caratteri. Errore in parsing con lunghezza oltre 255 caratteri. Errore in parsing con lunghezza oltre 255 caratteri. Errore in parsing con lunghezza oltre 255 caratteri."
                    };
                    commandsProcessedInfo = new List<M_CMD_PROCESSED_INFO>();
                    commandsProcessedInfo.Add(cmd1ProcessedInfo);
                    commandsProcessedInfo.Add(cmd2ProcessedInfo);
                    affectedRows = M_CMDDB.BulkUpdateForProcessedItemsIfAllowed(commandsProcessedInfo, uow);
                    Assert.True(affectedRows == commandsProcessedInfo.Count());

                    cmd1 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd1.IDN, KCMD = cmd1.KCMD, DKEY = cmd1.DKEY, TSRC = cmd1.TSRC }, uow);
                    Assert.True(cmd1.FST == cmd1ProcessedInfo.Fst);
                    Assert.True(CleanDateTimeForTest(cmd1.DTEX.Value) == CleanDateTimeForTest(cmd1ProcessedInfo.Dtex.Value));

                    cmd2 = M_CMDDB.Load(new M_CMDKEY() { IDN = cmd2.IDN, KCMD = cmd2.KCMD, DKEY = cmd2.DKEY, TSRC = cmd2.TSRC }, uow);
                    Assert.True(cmd2.FST == cmd2ProcessedInfo.Fst);
                    Assert.True(CleanDateTimeForTest(cmd2.DTEX.Value) == CleanDateTimeForTest(cmd2ProcessedInfo.Dtex.Value));
                    Assert.True(cmd2.FSTD.Substring(0, 252) == cmd2ProcessedInfo.Fstd.Substring(0, 252));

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