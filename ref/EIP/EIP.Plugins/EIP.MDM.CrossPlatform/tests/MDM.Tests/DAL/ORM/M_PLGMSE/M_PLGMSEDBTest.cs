using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_PLGMSEDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_PLGMSECreateLoad()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);

                    M_PLG m_plg = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn);
                    m_plg.KPL = SampleORM.SampleKey3Digit;
                    M_PLGMSE m_plgmse = SampleORM.BuildSampleM_PLGMSE(m_plg, idn);

                    M_PLGMSE m_plgmseCreated = M_PLGMSEDB.Create(m_plgmse, uow);
                    m_plgmse.KSE = m_plgmseCreated.KSE;
                    if (!NotNullAndEquals(m_plgmse, m_plgmseCreated))
                        throw new InvalidOperationException("Create M_PLGMSE failed!");

                    if (!NotNullAndEquals(m_plgmse, M_PLGMSEDB.Load(m_plgmse, uow)))
                        throw new InvalidOperationException("Load M_PLGMSE failed!");

                    if (M_PLGMSEDB.Delete(m_plgmse, uow) != 1)
                        throw new InvalidOperationException("Delete M_PLGMSE failed");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_PLGMSE a, M_PLGMSE b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KPL == b.KPL &&
                a.KSE == b.KSE);
        }
    }
}