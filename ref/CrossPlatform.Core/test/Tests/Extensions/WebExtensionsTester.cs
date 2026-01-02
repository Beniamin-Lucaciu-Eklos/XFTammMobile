using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Extensions
{
    public class WebExtensionsTester
    {
        [Fact]
        public void IsHttp_Should_Work()
        {
            Assert.False(((string)null).IsHttps());
            Assert.False(string.Empty.IsHttps());
            Assert.False("http:".IsHttps());
            Assert.True("https:".IsHttps());
        }
    }
}
