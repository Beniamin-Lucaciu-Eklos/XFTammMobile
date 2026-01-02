using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.App;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests
{
    public abstract class Tester
    {
        private static readonly Lazy<IApplicationStub> _application = new Lazy<IApplicationStub>(() =>
        {
            var appBuilder = new AppBuilderStub();
            return appBuilder.Build();
        });

        protected IApplicationStub Application => _application.Value;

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
