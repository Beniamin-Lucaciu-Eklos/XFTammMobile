using Microsoft.Extensions.DependencyInjection;
using System;

namespace Terranova.CrossPlatform.Core.Tests.DependencyInjection;

public interface IServiceAFactory
{
    IServiceA Create();
}

public class ServiceAFactory : IServiceAFactory
{
    private readonly IServiceProvider _serviceProvider;

    public ServiceAFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IServiceA Create()
    {
        return _serviceProvider.GetRequiredService<IServiceA>();
    }
}