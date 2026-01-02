using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGFRMW;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_PLGFRMWDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_PLGFRMWCreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_PLGFRMW plgFrmw = SampleORM.BuildSampleM_PLGFRMW(uow.Context);

                    M_PLGFRMW frmwCreated = M_PLGFRMWDB.Create(plgFrmw, uow);
                    if (!NotNullAndEquals(plgFrmw, frmwCreated))
                        throw new InvalidOperationException("Create M_PLGFRMW failed!");

                    if (!NotNullAndEquals(plgFrmw, M_PLGFRMWDB.Load(plgFrmw, uow)))
                        throw new InvalidOperationException("Load M_PLGFRMW failed!");

                    if (!NotNullAndEquals(plgFrmw, M_PLGFRMWDB.Search(new TrnModelKeyArrayFilter<M_PLGFRMWKEY>(plgFrmw, uow.Encryptor), 0, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_PLGFRMW failed!");

                    if (!NotNullAndEquals(plgFrmw, M_PLGFRMWDB.UpdateforHesAlignment(plgFrmw, uow)))
                        throw new InvalidOperationException("Update M_PLGFRMW failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_PLGFRMW a, M_PLGFRMW b)
        {
            return (a != null && b != null &&
                a.FLN == b.FLN &&
                a.IDN == b.IDN &&
                a.KPL == b.KPL);
        }
    }
}