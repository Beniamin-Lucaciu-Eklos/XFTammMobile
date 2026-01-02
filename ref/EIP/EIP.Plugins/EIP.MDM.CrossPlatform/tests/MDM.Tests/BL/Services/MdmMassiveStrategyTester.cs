using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class MdmMassiveStrategyTester : MdmNonParallelTester
    {
        [Fact]
        public void MarkedData_Test()
        {
            var markedData = new MarkedData<CompanyMainInfoV1>();
            Assert.False(markedData.IsNumericMarker);
            markedData.Marker = "stringmarker";
            Assert.False(markedData.IsNumericMarker);

            markedData.NumericMarker = 12121;
            Assert.True(markedData.IsNumericMarker);

            markedData.Items = new[] { new CompanyMainInfoV1(), new CompanyMainInfoV1() };
            Assert.True(markedData.MarkedCount == 2);

            markedData.MarkedCount = 5;
            Assert.True(markedData.MarkedCount == 5);

            markedData = new MarkedData<CompanyMainInfoV1>();
            Assert.True(markedData.MarkedCount == 0);

            markedData.MarkedCount = 5;
            Assert.True(markedData.MarkedCount == 5);

            markedData.Items = new[] { new CompanyMainInfoV1(), new CompanyMainInfoV1() };
            Assert.True(markedData.MarkedCount == 5);
        }
    }
}