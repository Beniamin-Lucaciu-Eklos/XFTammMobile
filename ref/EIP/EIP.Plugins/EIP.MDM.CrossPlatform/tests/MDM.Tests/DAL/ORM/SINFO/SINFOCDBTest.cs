using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class SINFOCDBTest : MdmNonParallelTester
    {
        [Fact]
        public void SINFOCDB_Load()
        {
            using (var uow = DependencyResolverV1.GetCompanyProfileV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string sampleCompanyProfileId = SampleDto.CreateSampleCompanyProfile(uow);
                    SINFOCKEY keySinfoc = TrnModelKey.FromId<SINFOCKEY>(sampleCompanyProfileId, uow.Encryptor);

                    var sinfoc = SINFOCDB.Load(keySinfoc, uow);

                    Assert.True(sinfoc != null);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "For debug use only")]
        public void SINFOCDB_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string idhMaster = "00";
                    var sinfoc = SINFOCDB.Search(idhMaster, null, null, null, 10, uow);

                    Assert.True(sinfoc?.Count != 0);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
