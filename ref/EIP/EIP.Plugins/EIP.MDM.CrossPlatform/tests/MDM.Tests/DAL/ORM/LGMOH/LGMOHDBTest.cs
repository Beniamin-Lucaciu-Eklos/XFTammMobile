using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class LGMOHDBTest : MdmNonParallelTester
    {
        [Fact]
        public void LGMOHDB_CreateUpdateSearchDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var lgn = SampleORM.BuildSampleLGN(uow.Context);
                    lgn.IDH = SampleORM.SampleIDH;
                    lgn = LGNDB.Create(lgn, uow);

                    LGMOH lgmoh = SampleORM.BuildSampleLGMOH(uow.Context, lgn.IDH, lgn.KLGN, SampleORM.SampleIDN, DateTime.Now);
                    lgmoh.FSL = TrnOperationStatus.Waiting;

                    if (!NotNullAndEquals(lgmoh, LGMOHDB.Create(lgmoh, uow)))
                        throw new InvalidOperationException("Create LGMOH failed!");

                    lgmoh.FSL = TrnOperationStatus.Processing;
                    if (!NotNullAndEquals(lgmoh, LGMOHDB.Update(lgmoh, lgmoh, uow)))
                        throw new InvalidOperationException("Update LGMOH failed!");

                    bool found = false;

                    LGMOHDB.Search(lgmoh.IDH, lgmoh.KLGN, new TrnEnumArrayFilter<TrnOperationStatus>(TrnOperationStatus.Processing), 0, uow)
                    .ForEach(x => found |= NotNullAndEquals(lgmoh, x));

                    if (!found)
                        throw new InvalidOperationException("LGMOH was not found by Search method");

                    if (LGMOHDB.Delete(lgmoh, uow) != 1)
                        throw new InvalidOperationException("Delete LGMOH failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(LGMOH a, LGMOH b)
        {
            Validate(a.DTC, b.DTC, true);
            return a != null && b != null
                    && a.IDN == b.IDN
                    && a.IDH == b.IDH
                    && a.KLGN == b.KLGN
                    && a.SETTINGS == b.SETTINGS
                    && a.UPS == b.UPS
                    && a.LNG.Equals(b.LNG)
                    && a.ENV.Equals(b.ENV)
                    && a.FMT.Equals(b.FMT)
                    && a.TRGT.Equals(b.TRGT)
                    && a.FSL.Equals(b.FSL);
        }

        [Fact]
        public void LGMOHDB_UPS_Truncate_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    // Arrange
                    var lgn = SampleORM.BuildSampleLGN(uow.Context);
                    lgn.IDH = SampleORM.SampleIDH;
                    lgn = LGNDB.Create(lgn, uow);
                    var sampleLgmoh = SampleORM.BuildSampleLGMOH(uow.Context, lgn.IDH, lgn.KLGN, SampleORM.SampleIDN, DateTime.Now);
                    sampleLgmoh.UPS = "ea18d818-5af3-45b9-9aad-56dae745c0df";

                    // Act
                    LGMOHDB.Create(sampleLgmoh, uow);
                    var loadedLgmoh = LGMOHDB.Load(sampleLgmoh, uow);

                    // Assert
                    var shortUPS = sampleLgmoh.UPS.Substring(0, 16); 
                    Assert.Equal(loadedLgmoh.UPS, shortUPS); 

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
