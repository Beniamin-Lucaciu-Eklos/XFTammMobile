using System;

namespace Terranova.CrossPlatform.Core.Tests.DependencyInjection;

public interface IServiceA : IDisposable
{
    string Id { get; }
    bool Disposed { get; }
}

public class ServiceA : IServiceA
{
    public string Id { get; } = Guid.NewGuid().ToString("N");

    public bool Disposed { get; private set; }

    public void Dispose()
    {
        Disposed = true;
    }
}
