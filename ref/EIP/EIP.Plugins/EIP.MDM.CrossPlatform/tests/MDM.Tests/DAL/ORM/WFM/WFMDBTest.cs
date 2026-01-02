using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM.WFM
{
    [Collection(NonParallelCollection)]
    public class WFMDBTest : MdmNonParallelTester
    {
        [Fact]
        public void WFMDB_WFMKEY()
        {
            WFMKEY key = new WFMKEY() { IDH = "00", IDN = "00D4" };

            string id = key.GetId();
            Assert.Equal(WFMKEY.IdLength, id.Length);

            var reconstructedKey = WFMKEY.FromId(id);

            Assert.Equal(key.IDH, reconstructedKey.IDH);
            Assert.Equal(key.IDN, reconstructedKey.IDN);
        }
    }
}