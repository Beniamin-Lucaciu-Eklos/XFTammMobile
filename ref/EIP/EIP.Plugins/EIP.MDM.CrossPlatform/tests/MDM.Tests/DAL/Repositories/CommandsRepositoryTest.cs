using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class CommandsRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void TestBulkUpdateForSentItemsIfAllowed()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    M_PROCD item1 = new M_PROCD()
                    {
                        IDN = "777",
                        KPROC = "0001",
                        DKEY = "REATOT",
                        FST = MdmCommandStatus.New,
                    };
                    M_PROCD item2 = new M_PROCD()
                    {
                        IDN = "777",
                        KPROC = "0002",
                        DKEY = "REATOT",
                        FST = MdmCommandStatus.New,
                    };

                    M_PROCDDB.Create(item1, uow);
                    M_PROCDDB.Create(item2, uow);

                    List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE> m_proc_Sentinfo = new List<M_PROCD_SENT_INFO_WITHOUT_RESPONSE>();
                    var hestktgrp = Guid.NewGuid();
                    m_proc_Sentinfo.Add(new M_PROCD_SENT_INFO_WITHOUT_RESPONSE() { Key = item1, Datrs = "datrs1", Dtrs = DateTime.Now, Hestkt = Guid.NewGuid(), Hestktgrp = hestktgrp });
                    m_proc_Sentinfo.Add(new M_PROCD_SENT_INFO_WITHOUT_RESPONSE() { Key = item2, Datrs = "datrs2", Dtrs = DateTime.Now.AddHours(2), Hestkt = Guid.NewGuid(), Hestktgrp = hestktgrp });

                    M_PROCDDB.BulkUpdateForSentItemsIfAllowed(m_proc_Sentinfo,true, uow);

                    var updatedItem1 = M_PROCDDB.Load(item1, uow);
                    var updatedItem2 = M_PROCDDB.Load(item2, uow);
                    Assert.Equal(MdmCommandStatus.Pending, updatedItem1.FST);
                    Assert.Equal(m_proc_Sentinfo.ElementAt(0).Hestkt.ToString(), updatedItem1.HESTKT.ToString());
                    Assert.Equal(MdmCommandStatus.Pending, updatedItem2.FST);
                    Assert.Equal(m_proc_Sentinfo.ElementAt(1).Hestkt.ToString(), updatedItem2.HESTKT.ToString());


                    List<M_PROCD_PROCESSED_INFO> m_procd_processed_info = new List<M_PROCD_PROCESSED_INFO>();
                    M_PROCD_PROCESSED_INFO a = new M_PROCD_PROCESSED_INFO()
                    {
                        Key = item1,
                        Fst = MdmCommandStatus.Completed,
                        Fstd = string.Empty,
                        Dtex = DateTime.Now
                    };
                    M_PROCD_PROCESSED_INFO b = new M_PROCD_PROCESSED_INFO()
                    {
                        Key = item2,
                        Fst = MdmCommandStatus.Completed,
                        Fstd = string.Empty,
                        Dtex = DateTime.Now
                    };
                    m_procd_processed_info.Add(a);
                    m_procd_processed_info.Add(b);
                    M_PROCDDB.BulkUpdateForProcessedItemsIfAllowed(m_procd_processed_info, uow);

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

                    var affectedItems = repoCommand.UpdateAnswerReceivedInfoFromHes(sampleCommand.HesTicket.Value.ToString(), true, DateTime.Now, (new CommandAnswerContentV1() { Raw = "00000000000" }).TrySerializeAsJson(uow.Context), null, null, commandFailureInfo);

                    var m_procd = M_PROCDDB.Load(m_procdkey, uow);

                    Assert.True(affectedItems == 1);
                    Assert.True(DateTime.Equals(m_procd?.DTRS, sampleCommand?.RequestSentDate));
                    Assert.True(m_procd?.FST == MdmCommandStatus.Pending);

                    affectedItems = repoCommand.UpdateAnswerReceivedInfoFromHes(sampleCommand.HesTicket.Value.ToString(), false, DateTime.Now, (new CommandAnswerContentV1() { Raw = "00000000000" }).TrySerializeAsJson(uow.Context), DateTime.Now, "11111111111", commandFailureInfo);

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

        [Fact(Skip = "Only for debug")]
        public void TestBulkUpdateForProcessedCommandsIfAllowed()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };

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
                IDN = SampleORM.SampleIDN,
                KPROC = "999999",
                DKEY = "REATOT",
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
    }
}
