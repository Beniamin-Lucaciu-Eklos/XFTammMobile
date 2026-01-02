using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_WFODBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_WFOCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_WFO m_wfo = SampleORM.BuildSampleM_WFO(new M_WFO()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkForceOrderStatus.HesCommandSent
                    });

                    M_WFO m_wfoCreated = M_WFODB.Create(m_wfo, uow);

                    if (!NotNullAndEquals(m_wfo, m_wfoCreated))
                        throw new InvalidOperationException("Create M_WFO failed!");

                    if (!NotNullAndEquals(m_wfo, M_WFODB.LoadForExtended(m_wfo, uow)))
                        throw new InvalidOperationException("Load M_WFO failed!");

                    if (!NotNullAndEquals(m_wfo, M_WFODB.Search(new TrnModelKeyArrayFilter<M_WFOKEY>(m_wfo, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_WFO failed!");

                    m_wfo.FST = MdmWorkForceOrderStatus.Completed;
                    if (!NotNullAndEquals(m_wfo, M_WFODB.Update(m_wfo, uow)))
                        throw new InvalidOperationException("Update M_WFO failed!");

                    if (M_WFODB.Delete(m_wfo, uow) != 1)
                        throw new InvalidOperationException("Delete M_WFO failed");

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
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    M_WFO wfo1 = SampleORM.BuildSampleM_WFO(new M_WFO() { IDN = SampleORM.SampleIDN, FST = MdmWorkForceOrderStatus.HesCommandToBeSent, KS = service });
                    wfo1.KWFO = M_WFODB.BuildNewKey(wfo1.IDN, uow).KWFO;

                    M_WFO wfo2 = SampleORM.BuildSampleM_WFO(new M_WFO() { IDN = SampleORM.SampleIDN, FST = MdmWorkForceOrderStatus.Assigned, KS = service });
                    wfo2.KWFO = M_WFODB.BuildNewKey(wfo2.IDN, uow).KWFO;

                    var qb = uow.CreateQueryBuilder();
                    qb.Append("truncate table M_WFO");
                    qb.Execute();

                    wfo1 = M_WFODB.Create(wfo1, uow);
                    wfo2 = M_WFODB.Create(wfo2, uow);

                    int maxItems = 1;
                    string marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var statusFilter = new TrnEnumArrayFilter<MdmWorkForceOrderStatus>() { Value = new List<MdmWorkForceOrderStatus>() { MdmWorkForceOrderStatus.HesCommandToBeSent } };
                    var markedItems = M_WFODB.Mark(marker, statusFilter, maxItems, uow);
                    if (markedItems.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    string mprocId = wfo1.GetId(uow.Context.Encryptor);
                    string proc2Id = wfo2.GetId(uow.Context.Encryptor);
                    List<string> idItems = new List<string>();
                    idItems.Add(mprocId);
                    idItems.Add(proc2Id);
                    var key = new TrnModelKeyArrayFilter<M_WFOKEY>(idItems, uow.Context.Encryptor);

                    var check = M_WFODB.Search(key, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True(check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 1 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().First().KWFO == wfo1.KWFO);

                    check = M_WFODB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, new TrnStringFilter(marker), null, null, 0, uow);
                    Assert.True(check.Count == 1 && check.First().KWFO == wfo1.KWFO);

                    M_WFODB.UnmarkForCleanup(marker, uow);

                    //---------------------------------

                    wfo2.FST = MdmWorkForceOrderStatus.HesCommandToBeSent;
                    wfo2 = M_WFODB.Update(wfo2, uow);

                    maxItems = 2;
                    markedItems = M_WFODB.Mark(marker, statusFilter, maxItems, uow);
                    if (markedItems.Count != maxItems)
                        Assert.True(false, "MarkForProcessing failed");

                    check = M_WFODB.Search(key, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    Assert.True((check.Count == 2 && check.Where(x => !string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 2 && check.Where(x => string.IsNullOrWhiteSpace(x.PTAG)).ToList().Count == 0));

                    M_WFODB.UnmarkForCleanup(marker, uow);

                    check = M_WFODB.Search(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, new TrnStringFilter(marker), null, null, 0, uow);
                    Assert.True(check.Count == 0);

                    wfo1.DTEXW = DateTime.Now;

                    wfo2.DTEXW = wfo1.DTEXW.Value.AddMinutes(-1);
                    wfo1.FST = wfo2.FST = MdmWorkForceOrderStatus.OutcomeReceived;

                    wfo1 = M_WFODB.Update(wfo1, uow);
                    wfo2 = M_WFODB.Update(wfo2, uow);

                    marker = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    statusFilter = new TrnEnumArrayFilter<MdmWorkForceOrderStatus>() { Value = new List<MdmWorkForceOrderStatus>() { MdmWorkForceOrderStatus.OutcomeReceived } };
                    markedItems = M_WFODB.Mark(marker, statusFilter, 2, uow);
                    Assert.True(markedItems.First().KWFO == wfo2.KWFO);

                    M_WFODB.UnmarkForCleanup(marker, uow);

                    statusFilter = new TrnEnumArrayFilter<MdmWorkForceOrderStatus>() { Value = new List<MdmWorkForceOrderStatus>() { MdmWorkForceOrderStatus.OutcomeReceived } };
                    markedItems = M_WFODB.Mark(marker, statusFilter, 0, uow);
                    Assert.True(markedItems.First().KWFO == wfo2.KWFO);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_WFO a, M_WFO b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KWFO == b.KWFO);
        }
    }
}
