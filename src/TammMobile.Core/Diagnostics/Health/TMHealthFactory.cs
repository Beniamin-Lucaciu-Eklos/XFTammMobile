using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Diagnostics;

public interface ITMHealthFactory : ITrnHealthFactory
{
}

public class TMHealthFactory : ITMHealthFactory
{
    private static readonly Lazy<ITMHealthFactory> _instance = new Lazy<ITMHealthFactory>(() => new TMHealthFactory());
    public static ITMHealthFactory Instance => _instance.Value;

    public ITrnHealth Build()
    {
        return new TMHealth(new TrnHealthSettings());
    }

    public void ForceReload()
    {
        throw new NotImplementedException();
    }
}