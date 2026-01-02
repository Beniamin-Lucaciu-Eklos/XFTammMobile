using System;
using System.Collections.Generic;
using System.Threading;
using TammMobile.App;
using TammMobile.Core.App;
using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace TammMobile.Tests.Core;

public class Tester
{
    public static IEnumerable<object[]> GetCancellationTokenNone()
    {
        yield return new object[] { CancellationToken.None };
    }

    protected void AssertEquivalent<T>(T first, T second)
    {
        Assert.True(first.Equivalent(second));
    }

    protected void AssertNotEquivalent<T>(T first, T second)
    {
        Assert.False(first.Equivalent(second));
    }
}
