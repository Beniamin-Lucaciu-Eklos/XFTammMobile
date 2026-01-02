using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_ILPDEDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_ILPDESearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    MdmServiceKind service = MdmServiceKind.Electric;
                    uint version = 1;
                    DateTime to = DateTime.Now;
                    DateTime from = to.AddDays(-6);
                    var typq = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;

                    var groupedHItems = M_ILPDEDB.SearchHourly(service, version, from, to, typq, null, null, null, null, null, null, null, null, null, null, 0, uow);

                    var groupedQHItems = M_ILPDEDB.SearchQuarterHourly(service, version, from, to, typq, null, null, null, null, null, null, null, null, null, null, 0, uow);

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