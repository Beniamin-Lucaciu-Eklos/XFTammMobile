using SACObjects.Abstractions;
using System;
using Terranova.Tamm.SharedLibraries.Test.App;

namespace Terranova.Tamm.SharedLibraries.Test;

public abstract class SacTester : BaseTester
{
    protected const string NonParallelCollection = "NonParallelCollection";

    private static readonly Lazy<ISacApplication> _application = new Lazy<ISacApplication>(() =>
    {
        var appBuilder = new SacAppBuilderFake();
        return appBuilder.Build();
    });

    protected ISacApplication Application => _application.Value;
}
