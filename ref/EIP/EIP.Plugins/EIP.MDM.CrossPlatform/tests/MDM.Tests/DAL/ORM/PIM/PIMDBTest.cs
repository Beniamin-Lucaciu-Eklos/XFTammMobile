using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.PIM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class PIMDBTest : MdmNonParallelTester
    {
        //TODO: WIP
        [Fact]
        public void PIMDBT_LoadSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    PIM pim = SampleORM.BuildSamplePIM();

                    PIMEx pimEx = PIMDB.Load(MdmServiceKind.Gas, new PIMKEY() { IDN = pim.IDN, KIA = pim.KIA, KPP = pim.KPP, AMIN = pim.AMIN }, uow);
                    //if (pimEx == null)
                    //    throw new InvalidOperationException($"Load PIMEx fails with IDN: {pimEx.IDN}, KIA : {pim.KIA}, KPP: {pim.KPP}, AMIN: {pim.AMIN}");

                    PIMEx searchedPIM = PIMDB.Search(MdmServiceKind.Gas, null, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    //if (searchedPIM?.IDN != PIM.IDN && searchedPIM?.KUT != PIM.KUT)
                    //    throw new InvalidOperationException($"Load PIMEx fails with IDN: {PIM.IDN}, KUT: {PIM.KUT}");

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}