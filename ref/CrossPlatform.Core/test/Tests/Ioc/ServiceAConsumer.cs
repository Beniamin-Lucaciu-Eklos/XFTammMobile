using System;

namespace Terranova.CrossPlatform.Core.Tests.DependencyInjection;

public interface IServiceAConsumer : IDisposable
{
    IServiceA ServiceA { get; }

    bool Disposed { get; }
}

public class ServiceAConsumer : IServiceAConsumer
{
    public ServiceAConsumer(IServiceAFactory factory)
    {
        ServiceA = factory.Create();
    }

    public IServiceA ServiceA { get; }

    public bool Disposed { get; private set; }

    public void Dispose()
    {
        Disposed = true;
    }
}
