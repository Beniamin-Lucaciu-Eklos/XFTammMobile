using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.App
{
    public class BaseTester
    {
        protected void AssertEquivalent<T>(T first, T second)
        {
            Assert.True(first.Equivalent(second));
        }

        protected void AssertNotEquivalent<T>(T first, T second)
        {
            Assert.False(first.Equivalent(second));
        }
    }
}
