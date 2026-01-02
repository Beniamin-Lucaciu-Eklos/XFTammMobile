using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class CommandV1DbRepositoryTest : MdmNonParallelTester
    {
        private const int MAX_ITEMS = 99999;

        [Fact]
        public void TestBulkUpdatesIfAllowed()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    M_PROCD item1 = new M_PROCD()
                    {
                        IDN = "777",
                        KPROC = "0001",
                        DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.TotalizersReading),
                        FST = MdmCommandStatus.New,
                    };
                    M_PROCD item2 = new M_PROCD()
                    {
                        IDN = "777",
                        KPROC = "0002",
                        DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.TotalizersReading),
                        FST = MdmCommandStatus.New,
                    };

                    M_PROCDDB.Create(item1, uow);
                    M_PROCDDB.Create(item2, uow);

                    List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE> m_proc_Sentinfo = new List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE>();
                    var hestktgrp = Guid.NewGuid();
                    m_proc_Sentinfo.Add(new M_PROCD_SENT_INFO_WITHOUT_RESPONSE() { Key = item1, Datrs = "datrs1", Dtrs = DateTime.Now, Hestkt = Guid.NewGuid(), Hestktgrp = hestktgrp });
                    m_proc_Sentinfo.Add(new M_PROCD_SENT_INFO_WITHOUT_RESPONSE() { Key = item2, Datrs = "datrs2", Dtrs = DateTime.Now.AddHours(2), Hestkt = Guid.NewGuid(), Hestktgrp = hestktgrp });

                    M_PROCDDB.BulkUpdateForSentItemsIfAllowed(m_proc_Sentinfo, true, uow);

                    var updatedItem1 = M_PROCDDB.Load(item1, uow);
                    var updatedItem2 = M_PROCDDB.Load(item2, uow);
                    Assert.Equal(MdmCommandStatus.Pending, updatedItem1.FST);
                    Assert.Equal(m_proc_Sentinfo.ElementAt(0).Hestkt.ToString(), updatedItem1.HESTKT.ToString());
                    Assert.Equal(MdmCommandStatus.Pending, updatedItem2.FST);
                    Assert.Equal(m_proc_Sentinfo.ElementAt(1).Hestkt.ToString(), updatedItem2.HESTKT.ToString());

                    M_PROCDDB.UpdateOutcomeReceivedIfAllowed(item1, DateTime.Now.AddMinutes(5), "dator", uow);
                    updatedItem1 = M_PROCDDB.Load(item1, uow);
                    Assert.Equal(MdmCommandStatus.Received, updatedItem1.FST);

                    DateTime executionDate = DateTime.Now.AddMinutes(3);

                    List<M_PROCD_PROCESSED_INFO> m_procd_processed_info = new List<M_PROCD_PROCESSED_INFO>();
                    M_PROCD_PROCESSED_INFO a = new M_PROCD_PROCESSED_INFO()
                    {
                        Key = item1,
                        Fst = MdmCommandStatus.Completed,
                        Fstd = string.Empty,
                        Dtex = executionDate
                    };
                    M_PROCD_PROCESSED_INFO b = new M_PROCD_PROCESSED_INFO()
                    {
                        Key = item2,
                        Fst = MdmCommandStatus.Completed,
                        Fstd = string.Empty,
                        Dtex = executionDate
                    };
                    m_procd_processed_info.Add(a);
                    m_procd_processed_info.Add(b);
                    M_PROCDDB.BulkUpdateForProcessedItemsIfAllowed(m_procd_processed_info, uow);

                    updatedItem1 = M_PROCDDB.Load(item1, uow);
                    Assert.Equal(executionDate.ToString("yyyyMMddHHmmss"), updatedItem1.DTEX?.ToString("yyyyMMddHHmmss"));

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void TestCommandsMapping()
        {
            Assert.Equal("SUPMNGMT", CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyManagement));
            Assert.Equal(MdmCommandCode.SupplyManagement, CommandV1MappingHelper.MapInternalCodeToMdmCommandCode("SUPMNGMT"));
        }

        [Fact]
        public void TestCreateAndUpdateAnswerReceivedInfo()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                    var m_procdkey = BuildSampleM_PROCDKEY();

                    var sampleCommand = BuildSampleInternalCommandV1(m_procdkey);

                    var commandFailureInfo = BuildSampleCommandFailureInfoV1();

                    sampleCommand = repoCommand.Create(sampleCommand);

                    var affectedItems = repoCommand.UpdateAnswerReceivedInfoFromHes(sampleCommand.HesTicket.Value.ToString(), true, DateTime.Now, "00000000000", null, null, commandFailureInfo);

                    var m_procd = M_PROCDDB.Load(m_procdkey, uow);

                    Assert.True(affectedItems == 1);
                    Assert.True(DateTime.Equals(m_procd?.DTRS, sampleCommand?.RequestSentDate));
                    Assert.True(m_procd?.FST == MdmCommandStatus.Pending);

                    affectedItems = repoCommand.UpdateAnswerReceivedInfoFromHes(sampleCommand.HesTicket.Value.ToString(), false, DateTime.Now, "00000000000", DateTime.Now, "11111111111", commandFailureInfo);

                    m_procd = M_PROCDDB.Load(m_procdkey, uow);

                    Assert.True(affectedItems == 1);
                    Assert.True(DateTime.Equals(m_procd?.DTRS, sampleCommand?.RequestSentDate) == false);
                    Assert.True(m_procd?.FST == MdmCommandStatus.Failed);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void TestCreateAndUpdateOutcomeReceivedInfo()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                    var m_procdkey = BuildSampleM_PROCDKEY();

                    var sampleCommand = BuildSampleInternalCommandV1(m_procdkey);

                    var sampleOutcomeContent = BuildSampleCommandOutcomeContentV1();

                    sampleCommand = repoCommand.Create(sampleCommand);

                    var affectedItems = repoCommand.UpdateOutcomeReceivedInfoFromHes(sampleCommand.HesTicket.Value.ToString(), DateTime.Now, sampleOutcomeContent);

                    Assert.True(affectedItems == 1);

                    var m_procd = M_PROCDDB.Load(m_procdkey, uow);

                    Assert.True(DateTime.Equals(m_procd?.DTOR, sampleCommand?.ExecutionDate) == false);

                    var outcomeContent = CommandV1MappingHelper.MapCommandOutcomeContentV1(sampleCommand.OutcomeContent, uow.Context);

                    Assert.True(m_procd?.DATOR != outcomeContent);

                    m_procd.FST = MdmCommandStatus.Completed;

                    m_procd = M_PROCDDB.Update(m_procd, uow);

                    affectedItems = repoCommand.UpdateOutcomeReceivedInfoFromHes(sampleCommand.HesTicket.Value.ToString(), DateTime.Now, sampleOutcomeContent);

                    Assert.True(affectedItems == 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void MarkStandAloneCommandsToSend()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                    Assert.Throws<TrnMissingParameterException>(() => repoCommand.MarkStandAloneCommandsToSend(null, MdmHesPluginKind.EnelTwoBeat, null, 1000));

                    int index = 0;
                    Func<string> getNewMarker = () => { return $"{DateTime.Now.PackDateTimeyyyyMMddHHmmss()}{++index}"; };

                    AssertTrue(repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, 1000).Count() == 0);

                    var scmdSANew = SampleORM.BuildSampleM_SCMD();
                    scmdSANew.FST = MdmStandAloneCommandStatus.New;
                    scmdSANew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyActivation);
                    scmdSANew = SampleORM.CreateSampleM_SCMD(scmdSANew, uow);

                    var scmdSDToSend = SampleORM.BuildSampleM_SCMD();
                    scmdSDToSend.FST = MdmStandAloneCommandStatus.Created;
                    scmdSDToSend.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyDisconnection);
                    scmdSDToSend = SampleORM.CreateSampleM_SCMD(scmdSDToSend, uow);

                    var scmdADSent = SampleORM.BuildSampleM_SCMD();
                    scmdADSent.FST = MdmStandAloneCommandStatus.Pending;
                    scmdADSent.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.AddDeviceToHes);
                    scmdADSent = SampleORM.CreateSampleM_SCMD(scmdADSent, uow);

                    var markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    var cmdSANew = SampleORM.BuildSampleM_CMD();
                    cmdSANew.IDN = scmdSANew.IDN;
                    cmdSANew.KCMD = scmdSANew.KSCMD;
                    cmdSANew.DKEY = scmdSANew.DKEY;
                    cmdSANew.TSRC = MdmCommandSource.Standalone;
                    cmdSANew.FST = MdmCommandStatus.New;
                    cmdSANew.KSE = SampleORM.SampleKSE;
                    cmdSANew = SampleORM.CreateSampleM_CMD(cmdSANew, uow);

                    var cmdSDNew = SampleORM.BuildSampleM_CMD();
                    cmdSDNew.IDN = scmdSDToSend.IDN;
                    cmdSDNew.KCMD = scmdSDToSend.KSCMD;
                    cmdSDNew.DKEY = scmdSDToSend.DKEY;
                    cmdSDNew.TSRC = MdmCommandSource.Standalone;
                    cmdSDNew.FST = MdmCommandStatus.New;
                    cmdSDNew.KSE = SampleORM.SampleKSE;
                    cmdSDNew = SampleORM.CreateSampleM_CMD(cmdSDNew, uow);

                    var cmdADNew = SampleORM.BuildSampleM_CMD();
                    cmdADNew.IDN = scmdADSent.IDN;
                    cmdADNew.KCMD = scmdADSent.KSCMD;
                    cmdADNew.DKEY = scmdADSent.DKEY;
                    cmdADNew.TSRC = MdmCommandSource.Standalone;
                    cmdADNew.FST = MdmCommandStatus.New;
                    cmdADNew.KSE = SampleORM.SampleKSE;
                    cmdADNew = SampleORM.CreateSampleM_CMD(cmdADNew, uow);

                    var m_plg = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url", "urlkws", uow, SampleORM.SampleIDN, false);


                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    m_plg.FPY = true;
                    M_PLGDB.Update(m_plg, uow);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    cmdSDNew.PTAG = null;
                    M_CMDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.AddTransformerToHes), 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    var m_plgSecondaryTrn = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Terranova, "url", "urlkws", uow, SampleORM.SampleIDN, false);

                    M_PLGMSEDB.Create(new M_PLGMSE() { IDN = cmdSDNew.IDN, KSE = cmdSDNew.KSE, KPL = m_plgSecondaryTrn.KPL }, uow);

                    cmdSDNew.PTAG = null;
                    M_CMDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));


                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.Pending;
                    M_CMDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.New;
                    M_CMDDB.Update(cmdSDNew, uow);

                    scmdSDToSend.FST = MdmStandAloneCommandStatus.Pending;
                    M_SCMDDB.Update(scmdSDToSend, uow);

                    markedItems = repoCommand.MarkStandAloneCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void MarkWorkForceOrderCommandsToSend()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_WFO", "M_CMD");

                    var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                    Assert.Throws<TrnMissingParameterException>(() => repoCommand.MarkWorkForceOrderCommandsToSend(null, 1000));

                    int index = 0;
                    Func<string> getNewMarker = () => { return $"{DateTime.Now.PackDateTimeyyyyMMddHHmmss()}{++index}"; };

                    AssertTrue(repoCommand.MarkWorkForceOrderCommandsToSend(getNewMarker(), 1000).Count() == 0);

                    var qb = uow.CreateQueryBuilder();

                    var wfoSANew = SampleORM.BuildSampleM_WFO();
                    wfoSANew.FST = MdmWorkForceOrderStatus.Assigned;
                    wfoSANew.ACTC = MdmInternalWorkOrderCode.SupplyActivation;
                    wfoSANew.KWFO = qb.NewId(x => x.Idn(wfoSANew.IDN).Sequence("M_WFO").Size(6));
                    wfoSANew = M_WFODB.Create(wfoSANew, uow);

                    var wfoSDToSend = SampleORM.BuildSampleM_WFO();
                    wfoSDToSend.FST = MdmWorkForceOrderStatus.HesCommandToBeSent;
                    wfoSDToSend.ACTC = MdmInternalWorkOrderCode.SupplyDisconnection;
                    wfoSDToSend.KWFO = qb.NewId(x => x.Idn(wfoSDToSend.IDN).Sequence("M_WFO").Size(6));
                    wfoSDToSend = M_WFODB.Create(wfoSDToSend, uow);

                    var wfoDVSent = SampleORM.BuildSampleM_WFO();
                    wfoDVSent.FST = MdmWorkForceOrderStatus.HesCommandSent;
                    wfoDVSent.ACTC = MdmInternalWorkOrderCode.ContractDataVariations;
                    wfoDVSent.KWFO = qb.NewId(x => x.Idn(wfoDVSent.IDN).Sequence("M_WFO").Size(6));
                    wfoDVSent = M_WFODB.Create(wfoDVSent, uow);

                    var markedItems = repoCommand.MarkWorkForceOrderCommandsToSend(getNewMarker(), 1000);

                    AssertTrue(markedItems.Count() == 0);

                    var cmdSANew = SampleORM.BuildSampleM_CMD();
                    cmdSANew.IDN = wfoSANew.IDN;
                    cmdSANew.KCMD = wfoSANew.KWFO;
                    cmdSANew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyActivation);
                    cmdSANew.TSRC = MdmCommandSource.WorkForceOrder;
                    cmdSANew.FST = MdmCommandStatus.New;
                    cmdSANew = SampleORM.CreateSampleM_CMD(cmdSANew, uow);

                    var cmdSDNew = SampleORM.BuildSampleM_CMD();
                    cmdSDNew.IDN = wfoSDToSend.IDN;
                    cmdSDNew.KCMD = wfoSDToSend.KWFO;
                    cmdSDNew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyDisconnection);
                    cmdSDNew.TSRC = MdmCommandSource.WorkForceOrder;
                    cmdSDNew.FST = MdmCommandStatus.New;
                    cmdSDNew = SampleORM.CreateSampleM_CMD(cmdSDNew, uow);

                    var cmdADNew = SampleORM.BuildSampleM_CMD();
                    cmdADNew.IDN = wfoDVSent.IDN;
                    cmdADNew.KCMD = wfoDVSent.KWFO;
                    cmdADNew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.ContractDataVariations);
                    cmdADNew.TSRC = MdmCommandSource.WorkForceOrder;
                    cmdADNew.FST = MdmCommandStatus.New;
                    cmdADNew = SampleORM.CreateSampleM_CMD(cmdADNew, uow);

                    markedItems = repoCommand.MarkWorkForceOrderCommandsToSend(getNewMarker(), 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    markedItems = repoCommand.MarkWorkForceOrderCommandsToSend(getNewMarker(), 1000);
                    AssertTrue(markedItems.Count() == 0);


                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.Pending;
                    M_CMDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkForceOrderCommandsToSend(getNewMarker(), 1000);
                    AssertTrue(markedItems.Count() == 0);

                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.New;
                    M_CMDDB.Update(cmdSDNew, uow);

                    wfoSDToSend.FST = MdmWorkForceOrderStatus.HesCommandSent;
                    M_WFODB.Update(wfoSDToSend, uow);

                    markedItems = repoCommand.MarkWorkForceOrderCommandsToSend(getNewMarker(), 1000);
                    AssertTrue(markedItems.Count() == 0);

                    wfoSDToSend.FST = MdmWorkForceOrderStatus.HesCommandToBeSent;
                    M_WFODB.Update(wfoSDToSend, uow);

                    markedItems = repoCommand.MarkWorkForceOrderCommandsToSend(getNewMarker(), 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));


                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void MarkWorkOrderCommandsToSend()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD");

                    var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                    Assert.Throws<TrnMissingParameterException>(() => repoCommand.MarkWorkOrderCommandsToSend(null, MdmHesPluginKind.EnelTwoBeat, null, null, null, null, false, 1000));

                    int index = 0;
                    Func<string> getNewMarker = () => { return $"{DateTime.Now.PackDateTimeyyyyMMddHHmmss()}{++index}"; };

                    AssertTrue(repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, null, false, 1000).Count() == 0);

                    var procSANew = SampleORM.BuildSampleM_PROC();
                    procSANew.FST = MdmWorkOrderStatus.New;
                    procSANew.FSTP1 = MdmWorkOrderMacroPhaseStatus.New;
                    procSANew.FSTP2 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    procSANew.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    procSANew.ACTC = MdmInternalWorkOrderCode.SupplyActivation;
                    procSANew.KCAM = null;
                    procSANew = SampleORM.CreateSampleM_PROC(procSANew, uow);

                    var procSDToSend = SampleORM.BuildSampleM_PROC();
                    procSDToSend.FST = MdmWorkOrderStatus.InProgress;
                    procSDToSend.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    procSDToSend.FSTP2 = MdmWorkOrderMacroPhaseStatus.New;
                    procSDToSend.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    procSDToSend.ACTC = MdmInternalWorkOrderCode.SupplyDisconnection;
                    procSDToSend.KCAM = null;
                    procSDToSend = SampleORM.CreateSampleM_PROC(procSDToSend, uow);

                    var procDVSent = SampleORM.BuildSampleM_PROC();
                    procDVSent.FST = MdmWorkOrderStatus.InProgress;
                    procDVSent.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    procDVSent.FSTP2 = MdmWorkOrderMacroPhaseStatus.Completed;
                    procDVSent.FSTP3 = MdmWorkOrderMacroPhaseStatus.New;
                    procDVSent.ACTC = MdmInternalWorkOrderCode.ContractDataVariations;
                    procDVSent.KCAM = null;
                    procDVSent = SampleORM.CreateSampleM_PROC(procDVSent, uow);

                    var markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    var cmdSANew = SampleORM.BuildSampleM_PROCD();
                    cmdSANew.IDN = procSANew.IDN;
                    cmdSANew.KPROC = procSANew.KPROC;
                    cmdSANew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyActivation);
                    cmdSANew.FST = MdmCommandStatus.New;
                    cmdSANew.KSE = procSANew.KSE;
                    cmdSANew = SampleORM.CreateSampleM_PROCD(cmdSANew, uow);

                    var cmdSDNew = SampleORM.BuildSampleM_PROCD();
                    cmdSDNew.IDN = procSDToSend.IDN;
                    cmdSDNew.KPROC = procSDToSend.KPROC;
                    cmdSDNew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyDisconnection);
                    cmdSDNew.FST = MdmCommandStatus.New;
                    cmdSDNew.KSE = procSDToSend.KSE;
                    cmdSDNew = SampleORM.CreateSampleM_PROCD(cmdSDNew, uow);

                    var cmdADNew = SampleORM.BuildSampleM_PROCD();
                    cmdADNew.IDN = procDVSent.IDN;
                    cmdADNew.KPROC = procDVSent.KPROC;
                    cmdADNew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.ContractDataVariations);
                    cmdADNew.FST = MdmCommandStatus.New;
                    cmdADNew.KSE = procDVSent.KSE;
                    cmdADNew = SampleORM.CreateSampleM_PROCD(cmdADNew, uow);

                    var m_plg = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url", "urlkws", uow, SampleORM.SampleIDN, false);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    m_plg.FPY = true;
                    M_PLGDB.Update(m_plg, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmWorkOrderCode.SupplyDisconnection), null, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmWorkOrderCode.SupplyDisconnection), new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, new TrnStringArrayFilter(MdmCommandCode.EmergencyInstallation), null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmWorkOrderCode.SupplyDisconnection), new TrnStringArrayFilter(MdmCommandCode.EmergencyInstallation), null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);                   

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, new TrnBooleanFilter(true), false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, new TrnBooleanFilter(false), false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);


                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.DataReadingTotalizers), null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.DataReadingTotalizers, MdmCommandCode.SupplyDisconnection), null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, null, new TrnBooleanFilter(false), false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    procSDToSend.KCAM = SampleORM.SampleKCAM;
                    M_PROCDB.Update(procSDToSend, uow);


                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, null, new TrnBooleanFilter(true), false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, new TrnStringFilter(new M_CAMKEY() { IDN = procSDToSend.IDN, KCAM = procSDToSend.KCAM }.GetId(uow.Encryptor)), null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    var m_plgSecondaryTrn = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Terranova, "url", "urlkws", uow, SampleORM.SampleIDN, false);

                    M_PLGMSEDB.Create(new M_PLGMSE() { IDN = cmdSDNew.IDN, KSE = cmdSDNew.KSE, KPL = m_plgSecondaryTrn.KPL }, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));


                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.Pending;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.New;
                    M_PROCDDB.Update(cmdSDNew, uow);

                    procSDToSend.FST = MdmWorkOrderStatus.Completed;
                    procSDToSend.FSTP2 = MdmWorkOrderMacroPhaseStatus.Completed;
                    M_PROCDB.Update(procSDToSend, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    procSDToSend.FST = MdmWorkOrderStatus.InProgress;
                    procSDToSend.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    M_PROCDB.Update(procSDToSend, uow);

                    markedItems = repoCommand.MarkWorkOrderCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    inTransaction.Cancel = true;
                });
            }
        }


        [Fact]
        public void MarkWorkOrderAdditionalCommandsToSend()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCDADD");

                    var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                    Assert.Throws<TrnMissingParameterException>(() => repoCommand.MarkWorkOrderAdditionalCommandsToSend(null, MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000));

                    int index = 0;
                    Func<string> getNewMarker = () => { return $"{DateTime.Now.PackDateTimeyyyyMMddHHmmss()}{++index}"; };

                    AssertTrue(repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000).Count() == 0);

                    var procSANew = SampleORM.BuildSampleM_PROC();
                    procSANew.FST = MdmWorkOrderStatus.New;
                    procSANew.FSTP1 = MdmWorkOrderMacroPhaseStatus.New;
                    procSANew.FSTP2 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    procSANew.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    procSANew.ACTC = MdmInternalWorkOrderCode.SupplyActivation;
                    procSANew.KCAM = null;
                    procSANew = SampleORM.CreateSampleM_PROC(procSANew, uow);

                    var procSDToSend = SampleORM.BuildSampleM_PROC();
                    procSDToSend.FST = MdmWorkOrderStatus.InProgress;
                    procSDToSend.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    procSDToSend.FSTP2 = MdmWorkOrderMacroPhaseStatus.New;
                    procSDToSend.FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled;
                    procSDToSend.ACTC = MdmInternalWorkOrderCode.SupplyDisconnection;
                    procSDToSend.KCAM = null;
                    procSDToSend = SampleORM.CreateSampleM_PROC(procSDToSend, uow);

                    var procDVSent = SampleORM.BuildSampleM_PROC();
                    procDVSent.FST = MdmWorkOrderStatus.InProgress;
                    procDVSent.FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed;
                    procDVSent.FSTP2 = MdmWorkOrderMacroPhaseStatus.Completed;
                    procDVSent.FSTP3 = MdmWorkOrderMacroPhaseStatus.New;
                    procDVSent.ACTC = MdmInternalWorkOrderCode.ContractDataVariations;
                    procDVSent.KCAM = null;
                    procDVSent = SampleORM.CreateSampleM_PROC(procDVSent, uow);

                    var markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    var cmdSANew = SampleORM.BuildSampleM_PROCDADD();
                    cmdSANew.IDN = procSANew.IDN;
                    cmdSANew.KPROC = procSANew.KPROC;
                    cmdSANew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyActivation);
                    cmdSANew.DTR = DateTime.Now;
                    cmdSANew.FST = MdmCommandStatus.New;
                    cmdSANew.KSE = procSANew.KSE;
                    cmdSANew = SampleORM.CreateSampleM_PROCDADD(cmdSANew, uow);

                    var cmdSDNew = SampleORM.BuildSampleM_PROCDADD();
                    cmdSDNew.IDN = procSDToSend.IDN;
                    cmdSDNew.KPROC = procSDToSend.KPROC;
                    cmdSDNew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.SupplyDisconnection);
                    cmdSANew.DTR = DateTime.Now;
                    cmdSDNew.FST = MdmCommandStatus.New;
                    cmdSDNew.KSE = procSDToSend.KSE;
                    cmdSDNew = SampleORM.CreateSampleM_PROCDADD(cmdSDNew, uow);

                    var cmdADNew = SampleORM.BuildSampleM_PROCDADD();
                    cmdADNew.IDN = procDVSent.IDN;
                    cmdADNew.KPROC = procDVSent.KPROC;
                    cmdADNew.DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.ContractDataVariations);
                    cmdSANew.DTR = DateTime.Now;
                    cmdADNew.FST = MdmCommandStatus.New;
                    cmdADNew.KSE = procDVSent.KSE;
                    cmdADNew = SampleORM.CreateSampleM_PROCDADD(cmdADNew, uow);

                    var m_plg = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url", "urlkws", uow, SampleORM.SampleIDN, false);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, false, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 0);

                    m_plg.FPY = true;
                    M_PLGDB.Update(m_plg, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    procSDToSend.FST = MdmWorkOrderStatus.InCancellation;
                    M_PROCDB.Update(procSDToSend, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000);

                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);


                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, new TrnBooleanFilter(true), false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, new TrnBooleanFilter(false), false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);


                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.DataReadingTotalizers), null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.DataReadingTotalizers, MdmCommandCode.SupplyDisconnection), null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, false, null, new TrnBooleanFilter(false), false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    procSDToSend.KCAM = SampleORM.SampleKCAM;
                    M_PROCDB.Update(procSDToSend, uow);


                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, false, null, new TrnBooleanFilter(true), false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, new TrnStringArrayFilter(MdmCommandCode.SupplyDisconnection), null, false, new TrnStringFilter(new M_CAMKEY() { IDN = procSDToSend.IDN, KCAM = procSDToSend.KCAM }.GetId(uow.Encryptor)), null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    var m_plgSecondaryTrn = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.Terranova, "url", "urlkws", uow, SampleORM.SampleIDN, false);

                    M_PLGMSEDB.Create(new M_PLGMSE() { IDN = cmdSDNew.IDN, KSE = cmdSDNew.KSE, KPL = m_plgSecondaryTrn.KPL }, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.EnelTwoBeat, null, null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));


                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.Pending;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    cmdSDNew.PTAG = null;
                    cmdSDNew.FST = MdmCommandStatus.New;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    procSDToSend.FST = MdmWorkOrderStatus.Completed;
                    procSDToSend.FSTP2 = MdmWorkOrderMacroPhaseStatus.Completed;
                    M_PROCDB.Update(procSDToSend, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    procSDToSend.FST = MdmWorkOrderStatus.InProgress;
                    procSDToSend.FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress;
                    M_PROCDB.Update(procSDToSend, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    var linkedProcdForCmdSD = SampleORM.BuildSampleM_PROCD();
                    linkedProcdForCmdSD.IDN = cmdSDNew.IDN;
                    linkedProcdForCmdSD.KPROC = cmdSDNew.KPROC;
                    linkedProcdForCmdSD.FST = MdmCommandStatus.Pending;
                    M_PROCDDB.Create(linkedProcdForCmdSD, uow);

                    cmdSDNew.DKEYL = linkedProcdForCmdSD.DKEY;
                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.New), false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.Pending), false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.Pending), true, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    cmdSDNew.DKEYL = null;
                    cmdSDNew.PTAG = null;
                    M_PROCDADDDB.Update(cmdSDNew, uow);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, true, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 0);

                    markedItems = repoCommand.MarkWorkOrderAdditionalCommandsToSend(getNewMarker(), MdmHesPluginKind.Terranova, null, null, false, null, null, false, 1000);
                    AssertTrue(markedItems.Count() == 1);
                    AssertTrue(markedItems.First().Id == cmdSDNew.GetId(uow.Encryptor));

                    inTransaction.Cancel = true;
                });
            }
        }



        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task BulkUpdateForUndeliverableCommandsIfAllowedAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "M_PROCDADD", "SINFOH");

                        var fi = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.TemporaryHesFailure,
                            Message = "FI Message"
                        };
                        var rc = new CommandRequestContentV1() { Address = "address", Raw = "raw", Target = MdmCommandRequestTarget.TerranovaHes };

                        var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(null) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(new List<InternalUndeliverableCommandInfoV1>()) == 0);

                        var fakeItem = new InternalUndeliverableCommandInfoV1()
                        {
                            Id = "fakeId",
                            FailureInfo = fi,
                            RequestContent = rc,
                            RequestDate = DateTime.Now
                        };

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(new InternalUndeliverableCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        fakeItem.Id = new M_PROCKEY() { IDN = SampleORM.SampleIDN, KPROC = SampleORM.SampleKey6Numbers }.GetId(uow.Encryptor);

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(new InternalUndeliverableCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        int maxItems = 1000;

                        await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.EnelTwoBeat);
                        BuildWorkForceOrderCommands(uow, MdmHesPluginKind.EnelTwoBeat, maxItems);
                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);
                        await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);


                        List<M_PROCDEx> procds = null;
                        List<M_CMDEx> cmdSas = null;
                        List<M_CMDEx> cmdWfos = null;

                        Action SearchCmds = () =>
                        {
                            procds = M_PROCDDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdSas = M_CMDDB.Search(MdmCommandSource.Standalone, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdWfos = M_CMDDB.Search(MdmCommandSource.WorkForceOrder, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        };

                        Action<M_PROCD> ValidateUndeliverableProcd = (procd) =>
                        {
                            AssertTrue(procd.FST == MdmCommandStatus.Failed);
                            AssertTrue(!procd.DATRS.IsNullOrEmpty());
                            AssertTrue(procd.DTRS.HasValue);
                            AssertTrue(!procd.FSTD.IsNullOrEmpty());
                            AssertTrue(procd.PTAG.IsNullOrEmpty());
                        };

                        Action<M_CMD> ValidateUndeliverableCmd = (cmd) =>
                        {
                            AssertTrue(cmd.FST == MdmCommandStatus.Failed);
                            AssertTrue(!cmd.DATRS.IsNullOrEmpty());
                            AssertTrue(cmd.DTRS.HasValue);
                            AssertTrue(!cmd.FSTD.IsNullOrEmpty());
                            AssertTrue(cmd.PTAG.IsNullOrEmpty());
                        };

                        SearchCmds();

                        AssertTrue(procds.Count == maxItems * 2);
                        AssertTrue(cmdSas.Count == maxItems);
                        AssertTrue(cmdWfos.Count == maxItems);

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(new InternalUndeliverableCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        var procdU1 = new InternalUndeliverableCommandInfoV1()
                        {
                            Id = procds.First().GetId(uow.Encryptor),
                            FailureInfo = fi,
                            RequestContent = rc,
                            RequestDate = DateTime.Now
                        };

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(new InternalUndeliverableCommandInfoV1[] { procdU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliverableProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 0);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 0);

                        var cmdSaU1 = new InternalUndeliverableCommandInfoV1()
                        {
                            Id = cmdSas.First().GetId(uow.Encryptor),
                            FailureInfo = fi,
                            RequestContent = rc,
                            RequestDate = DateTime.Now
                        };

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(new InternalUndeliverableCommandInfoV1[] { cmdSaU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliverableProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliverableCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSaU1.Id));
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 0);

                        var cmdWfoU1 = new InternalUndeliverableCommandInfoV1()
                        {
                            Id = cmdWfos.First().GetId(uow.Encryptor),
                            FailureInfo = fi,
                            RequestContent = rc,
                            RequestDate = DateTime.Now
                        };

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(new InternalUndeliverableCommandInfoV1[] { cmdWfoU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliverableProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliverableCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSaU1.Id));
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliverableCmd(cmdWfos.First(x => x.GetId(uow.Encryptor) == cmdWfoU1.Id));

                        var procdUs = procds.Select(x => new InternalUndeliverableCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                            FailureInfo = fi,
                            RequestContent = rc,
                            RequestDate = DateTime.Now
                        }).ToList();

                        var cmdSaUs = cmdSas.Select(x => new InternalUndeliverableCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                            FailureInfo = fi,
                            RequestContent = rc,
                            RequestDate = DateTime.Now
                        }).ToList();

                        var cmdWfoUs = cmdWfos.Select(x => new InternalUndeliverableCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                            FailureInfo = fi,
                            RequestContent = rc,
                            RequestDate = DateTime.Now
                        }).ToList();

                        var bulkItems = new List<InternalUndeliverableCommandInfoV1>();
                        bulkItems.AddRange(procdUs);
                        bulkItems.AddRange(cmdSaUs);
                        bulkItems.AddRange(cmdWfoUs);

                        AssertTrue(repoCommand.BulkUpdateForUndeliverableCommandsIfAllowed(bulkItems) == (maxItems * 4) - 3);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems * 2);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }


        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task BulkUpdateForUndeliveredCommandsIfAllowedAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "M_PROCDADD", "SINFOH");

                        var fi = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.TemporaryHesFailure,
                            Message = "FI Message"
                        };
                        var rc = new CommandRequestContentV1() { Address = "address", Raw = "raw", Target = MdmCommandRequestTarget.TerranovaHes };
                        var ac = new CommandAnswerContentV1() { Address = "address", Raw = "raw", Source = MdmCommandAnswerSource.EnelTwoBeatEnterLPResponse };

                        Action<InternalUndeliveredCommandInfoV1> Fill = (ui) =>
                        {
                            ui.FailureInfo = fi;
                            ui.RequestContent = rc;
                            ui.ResponseContent = ac;
                            ui.RequestDate = DateTime.Now;
                            ui.ResponseDate = DateTime.Now;
                        };

                        var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, null) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, null) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, null) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new List<InternalUndeliveredCommandInfoV1>()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new List<InternalUndeliveredCommandInfoV1>()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new List<InternalUndeliveredCommandInfoV1>()) == 0);

                        var fakeItem = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = "fakeId",
                        };
                        Fill(fakeItem);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        fakeItem.Id = new M_PROCKEY() { IDN = SampleORM.SampleIDN, KPROC = SampleORM.SampleKey6Numbers }.GetId(uow.Encryptor);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        int maxItems = 1000;

                        await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.EnelTwoBeat);
                        BuildWorkForceOrderCommands(uow, MdmHesPluginKind.EnelTwoBeat, maxItems);
                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);
                        await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);


                        List<M_PROCDEx> procds = null;
                        List<M_CMDEx> cmdSas = null;
                        List<M_CMDEx> cmdWfos = null;

                        Action SearchCmds = () =>
                        {
                            procds = M_PROCDDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdSas = M_CMDDB.Search(MdmCommandSource.Standalone, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdWfos = M_CMDDB.Search(MdmCommandSource.WorkForceOrder, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        };

                        Action<M_PROCD> ValidateUndeliveredProcd = (procd) =>
                        {
                            AssertTrue(procd.FST == MdmCommandStatus.New);
                            AssertTrue(!procd.DATRS.IsNullOrEmpty());
                            AssertTrue(procd.DTRS.HasValue);
                            AssertTrue(!procd.DATAR.IsNullOrEmpty());
                            AssertTrue(procd.DTAR.HasValue);
                            AssertTrue(!procd.FSTD.IsNullOrEmpty());
                            AssertTrue(procd.PTAG.IsNullOrEmpty());
                        };

                        Action<M_CMD> ValidateUndeliveredCmd = (cmd) =>
                        {
                            AssertTrue(cmd.FST == MdmCommandStatus.New);
                            AssertTrue(!cmd.DATRS.IsNullOrEmpty());
                            AssertTrue(cmd.DTRS.HasValue);
                            AssertTrue(!cmd.DATAR.IsNullOrEmpty());
                            AssertTrue(cmd.DTAR.HasValue);
                            AssertTrue(!cmd.FSTD.IsNullOrEmpty());
                            AssertTrue(cmd.PTAG.IsNullOrEmpty());
                        };

                        SearchCmds();

                        AssertTrue(procds.Count == maxItems * 2);
                        AssertTrue(cmdSas.Count == maxItems);
                        AssertTrue(cmdWfos.Count == maxItems);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new InternalUndeliveredCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        var procdU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = procds.First().GetId(uow.Encryptor),
                        };
                        Fill(procdU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new InternalUndeliveredCommandInfoV1[] { procdU1 }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new InternalUndeliveredCommandInfoV1[] { procdU1 }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { procdU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliveredProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 0);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 0);

                        var cmdSaU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = cmdSas.First().GetId(uow.Encryptor),
                        };
                        Fill(cmdSaU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { cmdSaU1 }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new InternalUndeliveredCommandInfoV1[] { cmdSaU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliveredProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliveredCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSaU1.Id));
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 0);

                        var cmdWfoU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = cmdWfos.First().GetId(uow.Encryptor),
                        };
                        Fill(cmdWfoU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { cmdWfoU1 }.ToList()) == 0);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new InternalUndeliveredCommandInfoV1[] { cmdWfoU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliveredProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliveredCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSaU1.Id));
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == 1);
                        ValidateUndeliveredCmd(cmdWfos.First(x => x.GetId(uow.Encryptor) == cmdWfoU1.Id));

                        var procdUs = procds.Select(x => new InternalUndeliveredCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                        }).ToList().Each(y => Fill(y)).ToList();

                        var cmdSaUs = cmdSas.Select(x => new InternalUndeliveredCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                        }).ToList().Each(y => Fill(y)).ToList();

                        var cmdWfoUs = cmdWfos.Select(x => new InternalUndeliveredCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                        }).ToList().Each(y => Fill(y)).ToList();

                        var bulkItems = new List<InternalUndeliveredCommandInfoV1>();
                        bulkItems.AddRange(procdUs);
                        bulkItems.AddRange(cmdSaUs);
                        bulkItems.AddRange(cmdWfoUs);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, bulkItems) == maxItems * 2);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, bulkItems) == maxItems * 2);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems * 2);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.New && !x.DATRS.IsNullOrEmpty() && x.DTRS.HasValue && !x.FSTD.IsNullOrEmpty() && x.PTAG.IsNullOrEmpty()) == maxItems);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, bulkItems) == maxItems * 2);
                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, bulkItems) == maxItems * 2);

                        var pendingProcd = procds.First();
                        pendingProcd.FST = MdmCommandStatus.Pending;
                        M_PROCDDB.Update(pendingProcd, uow);

                        procdU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = pendingProcd.GetId(uow.Encryptor),
                        };
                        Fill(procdU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { procdU1 }.ToList()) == 0);

                        pendingProcd = procds.First();
                        pendingProcd.FST = MdmCommandStatus.New;
                        M_PROCDDB.Update(pendingProcd, uow);

                        procdU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = pendingProcd.GetId(uow.Encryptor),
                        };
                        Fill(procdU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkOrder, new InternalUndeliveredCommandInfoV1[] { procdU1 }.ToList()) == 1);

                        var pendingSaCmd = cmdSas.First();
                        pendingSaCmd.FST = MdmCommandStatus.Pending;
                        M_CMDDB.Update(pendingSaCmd, uow);

                        cmdSaU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = pendingSaCmd.GetId(uow.Encryptor),
                        };
                        Fill(cmdSaU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new InternalUndeliveredCommandInfoV1[] { cmdSaU1 }.ToList()) == 0);

                        pendingSaCmd = cmdSas.First();
                        pendingSaCmd.FST = MdmCommandStatus.New;
                        M_CMDDB.Update(pendingSaCmd, uow);

                        cmdSaU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = pendingSaCmd.GetId(uow.Encryptor),
                        };
                        Fill(cmdSaU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.Standalone, new InternalUndeliveredCommandInfoV1[] { cmdSaU1 }.ToList()) == 1);

                        var pendingWfoCmd = cmdWfos.First();
                        pendingWfoCmd.FST = MdmCommandStatus.Pending;
                        M_CMDDB.Update(pendingWfoCmd, uow);

                        cmdWfoU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = pendingWfoCmd.GetId(uow.Encryptor),
                        };
                        Fill(cmdWfoU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new InternalUndeliveredCommandInfoV1[] { cmdWfoU1 }.ToList()) == 0);

                        pendingWfoCmd = cmdWfos.First();
                        pendingWfoCmd.FST = MdmCommandStatus.New;
                        M_CMDDB.Update(pendingWfoCmd, uow);

                        cmdWfoU1 = new InternalUndeliveredCommandInfoV1()
                        {
                            Id = pendingWfoCmd.GetId(uow.Encryptor),
                        };
                        Fill(cmdWfoU1);

                        AssertTrue(repoCommand.BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource.WorkForceOrder, new InternalUndeliveredCommandInfoV1[] { cmdWfoU1 }.ToList()) == 1);


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }


        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task BulkUpdateForSentCommandsIfAllowedAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "M_PROCDADD", "SINFOH");

                        var rc = new CommandRequestContentV1() { Address = "address", Raw = "raw", Target = MdmCommandRequestTarget.TerranovaHes };

                        var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(null) == 0);
                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(new List<InternalSentWithoutResponseCommandInfoV1>()) == 0);

                        var fakeItem = new InternalSentWithoutResponseCommandInfoV1()
                        {
                            Id = "fakeId",
                            Date = DateTime.Now,
                            RawContent = "raw",
                            Ticket = Guid.NewGuid(),
                            TicketGroup = Guid.NewGuid(),
                        };

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(new InternalSentWithoutResponseCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        fakeItem.Id = new M_PROCKEY() { IDN = SampleORM.SampleIDN, KPROC = SampleORM.SampleKey6Numbers }.GetId(uow.Encryptor);

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(new InternalSentWithoutResponseCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        int maxItems = 1000;

                        await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.EnelTwoBeat);
                        BuildWorkForceOrderCommands(uow, MdmHesPluginKind.EnelTwoBeat, maxItems);
                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);
                        await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);


                        List<M_PROCDEx> procds = null;
                        List<M_CMDEx> cmdSas = null;
                        List<M_CMDEx> cmdWfos = null;

                        Action SearchCmds = () =>
                        {
                            procds = M_PROCDDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdSas = M_CMDDB.Search(MdmCommandSource.Standalone, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdWfos = M_CMDDB.Search(MdmCommandSource.WorkForceOrder, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        };

                        Action<M_PROCD> ValidateSentProcd = (procd) =>
                        {
                            AssertTrue(procd.FST == MdmCommandStatus.Pending);
                            AssertTrue(!procd.DATRS.IsNullOrEmpty());
                            AssertTrue(procd.DTRS.HasValue);
                            AssertTrue(procd.PTAG.IsNullOrEmpty());
                            AssertTrue(procd.HESTKT.HasValue);
                            AssertTrue(procd.HESTKTGRP.HasValue);
                        };

                        Action<M_CMD> ValidateSentCmd = (cmd) =>
                        {
                            AssertTrue(cmd.FST == MdmCommandStatus.Pending);
                            AssertTrue(!cmd.DATRS.IsNullOrEmpty());
                            AssertTrue(cmd.DTRS.HasValue);
                            AssertTrue(cmd.PTAG.IsNullOrEmpty());
                            AssertTrue(cmd.HESTKT.HasValue);
                            AssertTrue(cmd.HESTKTGRP.HasValue);
                        };

                        SearchCmds();

                        AssertTrue(procds.Count == maxItems * 2);
                        AssertTrue(cmdSas.Count == maxItems);
                        AssertTrue(cmdWfos.Count == maxItems);

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(new InternalSentWithoutResponseCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        var procdU1 = new InternalSentWithoutResponseCommandInfoV1()
                        {
                            Id = procds.First().GetId(uow.Encryptor),
                            Date = DateTime.Now,
                            RawContent = "raw",
                            Ticket = Guid.NewGuid(),
                            TicketGroup = Guid.NewGuid(),
                        };

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(new InternalSentWithoutResponseCommandInfoV1[] { procdU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Pending) == 1);
                        ValidateSentProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Pending) == 0);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Pending) == 0);

                        var cmdSaU1 = new InternalSentWithoutResponseCommandInfoV1()
                        {
                            Id = cmdSas.First().GetId(uow.Encryptor),
                            Date = DateTime.Now,
                            RawContent = "raw",
                            Ticket = Guid.NewGuid(),
                            TicketGroup = Guid.NewGuid(),
                        };

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(new InternalSentWithoutResponseCommandInfoV1[] { cmdSaU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Pending) == 1);
                        ValidateSentProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Pending) == 1);
                        ValidateSentCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSaU1.Id));
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Pending) == 0);

                        var cmdWfoU1 = new InternalSentWithoutResponseCommandInfoV1()
                        {
                            Id = cmdWfos.First().GetId(uow.Encryptor),
                            Date = DateTime.Now,
                            RawContent = "raw",
                            Ticket = Guid.NewGuid(),
                            TicketGroup = Guid.NewGuid(),
                        };

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(new InternalSentWithoutResponseCommandInfoV1[] { cmdWfoU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Pending) == 1);
                        ValidateSentProcd(procds.First(x => x.GetId(uow.Encryptor) == procdU1.Id));
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Pending) == 1);
                        ValidateSentCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSaU1.Id));
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Pending) == 1);
                        ValidateSentCmd(cmdWfos.First(x => x.GetId(uow.Encryptor) == cmdWfoU1.Id));

                        var procdUs = procds.Select(x => new InternalSentWithoutResponseCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                            Date = DateTime.Now,
                            RawContent = "raw",
                            Ticket = Guid.NewGuid(),
                            TicketGroup = Guid.NewGuid(),
                        }).ToList();

                        var cmdSaUs = cmdSas.Select(x => new InternalSentWithoutResponseCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                            Date = DateTime.Now,
                            RawContent = "raw",
                            Ticket = Guid.NewGuid(),
                            TicketGroup = Guid.NewGuid(),
                        }).ToList();

                        var cmdWfoUs = cmdWfos.Select(x => new InternalSentWithoutResponseCommandInfoV1()
                        {
                            Id = x.GetId(uow.Encryptor),
                            Date = DateTime.Now,
                            RawContent = "raw",
                            Ticket = Guid.NewGuid(),
                            TicketGroup = Guid.NewGuid(),
                        }).ToList();

                        var bulkItems = new List<InternalSentWithoutResponseCommandInfoV1>();
                        bulkItems.AddRange(procdUs);
                        bulkItems.AddRange(cmdSaUs);
                        bulkItems.AddRange(cmdWfoUs);

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(bulkItems) == maxItems * 4);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Pending) == maxItems * 2);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Pending) == maxItems);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Pending) == maxItems);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append("update m_procd set FST = 'O'");
                        AssertTrue(qb.Execute() == maxItems * 2);
                        qb.Append("update m_cmd set FST = 'O'");
                        AssertTrue(qb.Execute() == maxItems * 2);

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(bulkItems) == 0);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Completed) == maxItems * 2);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Completed) == maxItems);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Completed) == maxItems);

                        qb.Append("update m_procd set FST = 'N'");
                        AssertTrue(qb.Execute() == maxItems * 2);
                        qb.Append("update m_cmd set FST = 'N'");
                        AssertTrue(qb.Execute() == maxItems * 2);

                        AssertTrue(repoCommand.BulkUpdateForSentCommandsIfAllowed(bulkItems) == maxItems * 4);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Pending) == maxItems * 2);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Pending) == maxItems);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Pending) == maxItems);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }


        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task BulkUpdateForRejectedCommandsIfAllowedAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_CAM", "M_PROC", "M_PROCD", "M_EPROCD", "M_PROCLOG", "M_WFO", "M_SCMD", "M_CMD", "M_PROCDADD", "SINFOH");

                        string ptag = "20202020220";

                        var fi = new CommandFailureInfoV1()
                        {
                            Code = MdmCommandErrorCode.TemporaryHesFailure,
                            Message = "FI Message"
                        };
                        var rc = new CommandAnswerContentV1() { Address = "address", Raw = "raw", Source = MdmCommandAnswerSource.EnelTwoBeatEnterLPResponse }.TrySerializeAsJson(uow.Context);

                        var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(null) == 0);
                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(new List<InternalRejectedCommandInfoV1>()) == 0);

                        var fakeItem = new InternalRejectedCommandInfoV1()
                        {
                            FailureInfo = fi,
                            ResponseRawContent = rc,
                            Date = DateTime.Now,
                            Hestkt = "fakeguid",
                        };

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(new InternalRejectedCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        fakeItem.Hestkt = Guid.NewGuid().ToString();

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(new InternalRejectedCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        int maxItems = 1000;

                        await BuildMassiveDataReadingWorkOrderAsync(uow, maxItems, true, cancellationToken, MdmHesPluginKind.EnelTwoBeat);
                        BuildWorkForceOrderCommands(uow, MdmHesPluginKind.EnelTwoBeat, maxItems);
                        await BuildStandAloneCommandsAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);
                        await BuildStandardWorkOrderAsync(uow, MdmHesPluginKind.EnelTwoBeat, maxItems, true, cancellationToken);


                        List<M_PROCDEx> procds = null;
                        List<M_CMDEx> cmdSas = null;
                        List<M_CMDEx> cmdWfos = null;

                        Action SearchCmds = () =>
                        {
                            procds = M_PROCDDB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdSas = M_CMDDB.Search(MdmCommandSource.Standalone, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                            cmdWfos = M_CMDDB.Search(MdmCommandSource.WorkForceOrder, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                        };

                        Action<M_PROCD, bool> ValidateRejectedProcd = (procd, cleanPtag) =>
                        {
                            AssertTrue(procd.FST == MdmCommandStatus.Failed);
                            AssertTrue(!procd.DATAR.IsNullOrEmpty());
                            AssertTrue(procd.DTAR.HasValue);
                            AssertTrue(!procd.FSTD.IsNullOrEmpty());
                            if (cleanPtag)
                                AssertTrue(procd.PTAG.IsNullOrEmpty());
                            else
                                AssertTrue(procd.PTAG == ptag);
                        };

                        Action<M_CMD, bool> ValidateRejectedCmd = (cmd, cleanPtag) =>
                        {
                            AssertTrue(cmd.FST == MdmCommandStatus.Failed);
                            AssertTrue(!cmd.DATAR.IsNullOrEmpty());
                            AssertTrue(cmd.DTAR.HasValue);
                            AssertTrue(!cmd.FSTD.IsNullOrEmpty());
                            if (cleanPtag)
                                AssertTrue(cmd.PTAG.IsNullOrEmpty());
                            else
                                AssertTrue(cmd.PTAG == ptag);
                        };

                        SearchCmds();

                        AssertTrue(procds.Count == maxItems * 2);
                        AssertTrue(cmdSas.Count == maxItems);
                        AssertTrue(cmdWfos.Count == maxItems);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($"update m_procd set PTAG = '{ptag}'");
                        AssertTrue(qb.Execute() == maxItems * 2);
                        qb.Append($"update m_cmd set PTAG = '{ptag}'");
                        AssertTrue(qb.Execute() == maxItems * 2);

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(new InternalRejectedCommandInfoV1[] { fakeItem }.ToList()) == 0);

                        var procd1 = procds.First();
                        var procdR1 = new InternalRejectedCommandInfoV1()
                        {
                            FailureInfo = fi,
                            ResponseRawContent = rc,
                            Date = DateTime.Now,
                            Hestkt = procd1.HESTKT.Value.ToString(),
                        };

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(new InternalRejectedCommandInfoV1[] { procdR1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed) == 1);
                        ValidateRejectedProcd(procds.First(x => x.GetId(uow.Encryptor) == procd1.GetId(uow.Encryptor)), false);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed) == 0);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed) == 0);

                        var cmdSa1 = cmdSas.First();
                        var cmdSaR1 = new InternalRejectedCommandInfoV1()
                        {
                            FailureInfo = fi,
                            ResponseRawContent = rc,
                            Date = DateTime.Now,
                            Hestkt = cmdSa1.HESTKT.Value.ToString(),
                        };

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(new InternalRejectedCommandInfoV1[] { cmdSaR1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed) == 1);
                        ValidateRejectedProcd(procds.First(x => x.GetId(uow.Encryptor) == procd1.GetId(uow.Encryptor)), false);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed) == 1);
                        ValidateRejectedCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSa1.GetId(uow.Encryptor)), false);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed) == 0);

                        var cmdWfo1 = cmdWfos.First();
                        var cmdWfoU1 = new InternalRejectedCommandInfoV1()
                        {
                            FailureInfo = fi,
                            ResponseRawContent = rc,
                            Date = DateTime.Now,
                            Hestkt = cmdWfo1.HESTKT.Value.ToString(),
                        };

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(new InternalRejectedCommandInfoV1[] { cmdWfoU1 }.ToList()) == 1);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed) == 1);
                        ValidateRejectedProcd(procds.First(x => x.GetId(uow.Encryptor) == procd1.GetId(uow.Encryptor)), false);
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed) == 1);
                        ValidateRejectedCmd(cmdSas.First(x => x.GetId(uow.Encryptor) == cmdSa1.GetId(uow.Encryptor)), false);
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed) == 1);
                        ValidateRejectedCmd(cmdWfos.First(x => x.GetId(uow.Encryptor) == cmdWfo1.GetId(uow.Encryptor)), false);

                        var procdUs = procds.Select(x => new InternalRejectedCommandInfoV1()
                        {
                            FailureInfo = fi,
                            ResponseRawContent = rc,
                            Date = DateTime.Now,
                            Hestkt = x.HESTKT.Value.ToString(),
                        }).ToList();

                        var cmdSaUs = cmdSas.Select(x => new InternalRejectedCommandInfoV1()
                        {
                            FailureInfo = fi,
                            ResponseRawContent = rc,
                            Date = DateTime.Now,
                            Hestkt = x.HESTKT.Value.ToString(),
                        }).ToList();

                        var cmdWfoUs = cmdWfos.Select(x => new InternalRejectedCommandInfoV1()
                        {
                            FailureInfo = fi,
                            ResponseRawContent = rc,
                            Date = DateTime.Now,
                            Hestkt = x.HESTKT.Value.ToString(),
                        }).ToList();

                        var bulkItems = new List<InternalRejectedCommandInfoV1>();
                        bulkItems.AddRange(procdUs);
                        bulkItems.AddRange(cmdSaUs);
                        bulkItems.AddRange(cmdWfoUs);

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(bulkItems) == (maxItems * 4) - 3);

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed) == maxItems * 2);
                        procds.ForEach(x => { ValidateRejectedProcd(x, false); });
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed) == maxItems);
                        cmdSas.ForEach(x => { ValidateRejectedCmd(x, false); });
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed) == maxItems);
                        cmdWfos.ForEach(x => { ValidateRejectedCmd(x, false); });

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(bulkItems) == 0);

                        qb = uow.CreateQueryBuilder();
                        qb.Append("update m_procd set FST = 'P', PTAG = 'ptag'");
                        AssertTrue(qb.Execute() == maxItems * 2);
                        qb.Append("update m_cmd set FST = 'P', PTAG = 'ptag'");
                        AssertTrue(qb.Execute() == maxItems * 2);

                        AssertTrue(repoCommand.BulkUpdateForRejectedCommandsIfAllowed(bulkItems, true) == (maxItems * 4));

                        SearchCmds();

                        AssertTrue(procds.Count(x => x.FST == MdmCommandStatus.Failed) == maxItems * 2);
                        procds.ForEach(x => { ValidateRejectedProcd(x, true); });
                        AssertTrue(cmdSas.Count(x => x.FST == MdmCommandStatus.Failed) == maxItems);
                        cmdSas.ForEach(x => { ValidateRejectedCmd(x, true); });
                        AssertTrue(cmdWfos.Count(x => x.FST == MdmCommandStatus.Failed) == maxItems);
                        cmdWfos.ForEach(x => { ValidateRejectedCmd(x, true); });


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }


        [Fact(Skip = "Only for debug")]
        public void TestBulkUpdateForProcessedCommandsIfAllowed()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoCommand = new CommandV1DbRepository();

                    var m_procdkey = BuildSampleM_PROCDKEY();

                    var filters = new InternalCommandV1Filters
                    {
                        Status = new TrnEnumArrayFilter<MdmCommandStatus>(MdmCommandStatus.Received),
                        HesTicket = new TrnStringArrayFilter("6b8d29f5-da74-437c-bab0-61249fd8ae69", "f0ec9a61-06e0-45a1-bcd8-5fe5a0075cad", "921894e6-7883-4542-9bf6-666cc0c28bc9"),
                    };

                    var commands = repoCommand.Search(filters, new WebApi.Query.V1.TrnSearchSettingsV1());

                    var processedCommands = new List<InternalProcessedCommandInfoV1>();

                    foreach (var command in commands)
                    {
                        var failureInfo = new FailureInfoV1
                        {
                            Code = "Code",
                            Message = "Message"
                        };

                        var processedCommand = new InternalProcessedCommandInfoV1
                        {
                            Id = command.Id,
                            ExecutionDate = DateTime.Now,
                            FailureInfo = new CommandFailureInfoV1(failureInfo),
                            Status = MdmCommandStatus.Completed
                        };

                        processedCommands.Add(processedCommand);
                    }

                    var affectedItems = repoCommand.BulkUpdateForProcessedCommandsIfAllowed(processedCommands);

                    if (affectedItems != commands.Count)
                        throw new InvalidOperationException("InternalProcessedCommandInfoV1 bulk updated failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Theory(Skip = "Only for test performance")]
        [InlineData(10)]
        public void CreateSampleEnvironmentForCommands(int commandsToCreate)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                string idn = SampleStorage.SampleORM.SampleIDN;

                // create SINFO, M_PLG
                CompanyV1 sampleCompany = SampleStorage.SampleDto.CreateSampleCompany(idn, uow);

                M_PLG sampleMPLGEnelTwoBeat = SampleStorage.SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleStorage.SampleEnelTwoBeat.SERVER_URL_2BUR.Replace("edyna", "testMethods"), SampleORM.SampleUrlWsSecurityKeysInternalFake, uow);

                StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, commandsToCreate, uow);

                FillDBWithCommandsData(idn, commandsToCreate, null, uow);
            }
        }

        private CommandOutcomeContentV1 BuildSampleCommandOutcomeContentV1()
        {
            return new CommandOutcomeContentV1
            {
                Raw = "11111111111",
                Source = MdmCommandOutcomeSource.EnelTwoBeatEnterLPResponse
            };
        }

        private M_PROCDKEY BuildSampleM_PROCDKEY()
        {
            return new M_PROCDKEY
            {
                IDN = SampleStorage.SampleORM.SampleIDN,
                KPROC = "999999",
                DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.TotalizersReading),
            };
        }

        private InternalCommandV1 BuildSampleInternalCommandV1(M_PROCDKEY m_procdkey)
        {


            return new InternalCommandV1
            {
                Id = m_procdkey.GetId(TestContext.Encryptor),
                HesTicket = Guid.NewGuid(),
            };
        }

        private CommandFailureInfoV1 BuildSampleCommandFailureInfoV1()
        {
            return new CommandFailureInfoV1
            {
                Code = "99998855",
                Message = "Message"
            };
        }

        private void FillDBWithCommandsData()
        {
            List<Task> tasks = new List<Task>();

            for (int i = 0; i < 20; i++)
            {
                Task t = Task.Run(() =>
                {
                    FillDBWithCommandsData(SampleStorage.SampleORM.SampleIDN, 1000, null, null);
                });
                tasks.Add(t);
            }

            Task.WaitAll(tasks.ToArray());
        }

        private void FillDBWithCommandsData(string idn, int commandsToCreate, MdmInternalWorkOrderCode? commandCode, ITrnUnitOfWork iUow)
        {
            try
            {
                IMdmUnitOfWork uow;

                if (iUow == null)
                    uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);
                else
                    uow = iUow as IMdmUnitOfWork;

                DateTime dtNow = DateTime.Now;

                SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };

                List<MMUEx> mmuItems = MMUDB.Search(MdmServiceKind.Electric, null, new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, commandsToCreate, uow);

                for (int i = 0; i < commandsToCreate; i++)
                {
                    int index = TrnRandom.Next(0, mmuItems.Count - 1);

                    MMUEx mmuEx = mmuItems[index];

                    M_PROC mproc = new M_PROC()
                    {
                        IDN = idn,
                        KPROC = null,
                        REQID = Guid.NewGuid().ToString(),
                        EXMD = MdmWorkOrderExecutionMode.Remote,
                        SRC = MdmErpCode.Tamm,
                        ACTC = GetInternalWorkOrderCode(i, commandCode),
                        KSE = mmuEx.KSE,
                        CODMSE = mmuEx.CODMSE,
                        KUT = mmuEx.KUT,
                        CODUTE = mmuEx.CODUTE,
                        DTS = DateTime.Now.AddDays(-TrnRandom.Next(2, 10)),
                        DTE = DateTime.Now.AddDays(TrnRandom.Next(1, 7)),
                        PRTY = 2,
                        FST = MdmWorkOrderStatus.InProgress,
                        FSTP1 = MdmWorkOrderMacroPhaseStatus.Completed,
                        FSTP2 = MdmWorkOrderMacroPhaseStatus.InProgress,
                        FSTP3 = MdmWorkOrderMacroPhaseStatus.Disabled,
                        DAT = "{ \"Id\": \"JustADummyContent\" }",
                        UCD = dtNow,
                        UPS = SampleStorage.SampleORM.SampleUPS,
                        UPD = DateTime.Now
                    };

                    mproc = SampleStorage.SampleORM.CreateSampleM_PROC(mproc, uow);

                    M_PROCD mprocd = new M_PROCD()
                    {
                        IDN = idn,
                        KPROC = mproc.KPROC,
                        DKEY = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(mproc.ACTC.GetDbDescription()),
                        KSE = mmuEx.KSE,
                        FST = MdmCommandStatus.New,
                        DATRS = "{ \"Id\": \"JustADummyContent\" }"
                    };

                    M_PROCDDB.Create(mprocd, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        private static MdmInternalWorkOrderCode GetInternalWorkOrderCode(int index, MdmInternalWorkOrderCode? commandCode)
        {
            if (!commandCode.HasValue)
            {
                Array values = Enum.GetValues(typeof(MdmInternalWorkOrderCode));
                MdmInternalWorkOrderCode randomCode = (MdmInternalWorkOrderCode)values.GetValue(TrnRandom.Next(values.Length));

                return index % 2 == 0 ? MdmInternalWorkOrderCode.DataReading : randomCode;
            }
            else
            {
                return commandCode.Value;
            }
        }

        protected string GetNewProcessingMarker()
        {
            string marker = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}{TrnRandom.Next(100, 999)}";

            return marker;
        }
    }
}
