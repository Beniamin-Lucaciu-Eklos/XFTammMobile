using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

public interface ITracesFactoryStub : ITrnTracesFactory
{
}

public class TracesFactoryStub : ITracesFactoryStub
{
    private static readonly Lazy<ITracesFactoryStub> _instance = new Lazy<ITracesFactoryStub>(() => new TracesFactoryStub());
    public static ITracesFactoryStub Instance => _instance.Value;

    public ITrnTraces Build()
    {
        return new TracesStub(new TrnTracesSettings());
    }

    public void ForceReload()
    {
        throw new NotImplementedException();
    }
}