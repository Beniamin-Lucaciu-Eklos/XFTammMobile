using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests
{
    public partial class ExtensionsTester
    {
        [Fact]
        public void TestToCamelCase()
        {
            var pascalCaseText = "ThisIsATypeName";
            var camelCaseText = pascalCaseText.ToCamelCase();
            Assert.Equal("thisIsATypeName", camelCaseText);
        }
    }
}