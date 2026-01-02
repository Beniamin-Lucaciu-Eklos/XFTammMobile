using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Diagnostics;

public interface ITMTracesFactory : ITrnTracesFactory
{
}

public class TMTracesFactory : ITMTracesFactory
{
    private static readonly Lazy<ITMTracesFactory> _instance = new Lazy<ITMTracesFactory>(() => new TMTracesFactory());
    public static ITMTracesFactory Instance => _instance.Value;

    public ITrnTraces Build()
    {
        return new TMTraces(new TrnTracesSettings());
    }

    public void ForceReload()
    {
        throw new NotImplementedException();
    }
}