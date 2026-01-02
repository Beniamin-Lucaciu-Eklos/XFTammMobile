using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.Users;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions;

public interface ITrnContext : ITrnDIDependent<ITrnDataSupport>
{
    ITrnApplication Application { get; }

    ITrnUser User { get; }

    ITrnResourcesService Resources { get; }

    ITrnTextEncryptor Encryptor { get; }

    ITrnLogger Logger { get; }

    ITrnMetricsFactory MetricsFactory { get; }

    ITrnTracesFactory TracesFactory { get; }

    ITrnHealthFactory HealthFactory { get; }

    ITrnDataSupport Data { get; }

    IServiceProvider Services { get; }
}

[ExcludeFromCodeCoverage]
public abstract class TrnContext : ITrnContext
{
    private readonly ITrnDILazy<ITrnUser> _user;
    private readonly ITrnDILazy<ITrnResourcesService> _resources;
    private readonly ITrnDILazy<ITrnTextEncryptor> _encryptor;
    private Lazy<ITrnDataSupport> _dataSupport;

    protected TrnContext(ITrnApplication application,
                            ITrnDILazy<ITrnUser> user,
                            ITrnDILazy<ITrnResourcesService> resources,
                            ITrnDILazy<ITrnTextEncryptor> encryptor,
                            ITrnMetricsFactory metricsFactory,
                            ITrnTracesFactory tracesFactory,
                            ITrnHealthFactory healthFactory,
                            ITrnLogger logger,
                            IServiceProvider serviceProvider)
    {
        Application = application;
        _user = user;
        _resources = resources;
        _encryptor = encryptor;
        MetricsFactory = metricsFactory;
        TracesFactory = tracesFactory;
        HealthFactory = healthFactory;
        Logger = logger;
        Services = serviceProvider;
    }

    public virtual void Use(Lazy<ITrnDataSupport> dependency)
    {
        _dataSupport = dependency;
    }

    public virtual void Use(ITrnDataSupport dependency)
    {
        Use(dependency.AsLazy());
    }

    public ITrnApplication Application { get; }

    public ITrnResourcesService Resources => _resources.Value;

    public ITrnTextEncryptor Encryptor => _encryptor.Value;

    public ITrnDataSupport Data => _dataSupport.Value;

    public ITrnLogger Logger { get; }

    public ITrnMetricsFactory MetricsFactory { get; }

    public ITrnTracesFactory TracesFactory { get; }

    public ITrnHealthFactory HealthFactory { get; }

    public ITrnUser User => _user.Value;

    public IServiceProvider Services { get; }
}