using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OCF;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class OCFDBTests : MdmNonParallelTester
    {
        [Fact]
        public void OCFDB_CreateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SINFO sinfo = SampleORM.BuildSampleSINFO();
                    SINFOKEY sinfoKey = new SINFOKEY() { IDN = sinfo.IDN };

                    if (SINFODB.Create(sinfo, uow) != sinfo)
                        throw new InvalidOperationException("Dummy SINFO Create failed");

                    List<OCF> ocfs = SampleORM.BuildSampleOCF();

                    List<OCF> createdOcfs = OCFDB.Create(ocfs, uow);
                    if (!NotNullAndEquals(ocfs[0], createdOcfs[0]))
                        throw new InvalidOperationException("Create OCF failed");

                    OCFKEY ocfKey = new OCFKEY() { IDN = createdOcfs[0].IDN, KOC = createdOcfs[0].KOC, FFU = createdOcfs[0].FFU };

                    if (OCFDB.Delete(ocfKey, uow) != 1)
                        throw new InvalidOperationException("Delete OCF failed");

                    if (SINFODB.Delete(sinfoKey, uow) != 1)
                        throw new InvalidOperationException("Delete SINFO failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(OCF a, OCF b)
        {
            return a != null && b != null
                    && a.IDN == b.IDN
                    && a.KOC == b.KOC
                    && a.FFU == b.FFU
                    && a.FAB.Equals(b.FAB);
        }
    }
}