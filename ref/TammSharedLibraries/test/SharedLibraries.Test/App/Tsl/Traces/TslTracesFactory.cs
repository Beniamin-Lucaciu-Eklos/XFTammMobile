using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

public interface ITracesFactoryStub : ITrnTracesFactory
{
}

public class TslTracesFactory : ITracesFactoryStub
{
    private static readonly Lazy<ITracesFactoryStub> _instance = new Lazy<ITracesFactoryStub>(() => new TslTracesFactory());
    public static ITracesFactoryStub Instance => _instance.Value;

    public ITrnTraces Build()
    {
        return new TslTraces(new TrnTracesSettings());
    }

    public void ForceReload()
    {
        throw new NotImplementedException();
    }
}