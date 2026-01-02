using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests.App;

public interface IApplicationStub : ITrnApplication
{
    ITrnConfigurationProvider RootConfigurationProvider { get; }

    new IAppOptionsServiceStub Options { get; }

    new IFileStorageOptionsServiceStub FileStorageOptions { get; }
}

public class ApplicationStub : IApplicationStub
{
    private Lazy<IServiceProvider> _provider = null!;
    private Lazy<ITrnConfiguration> _configuration = null!;
    private readonly Lazy<ITrnConfigurationProvider> _rootProvider;
    private readonly Lazy<IAppOptionsServiceStub> _options;
    private readonly Lazy<IFileStorageOptionsServiceStub> _fileStorageOptions;
    private readonly Lazy<ITrnLogger> _logger;

    public ApplicationStub(ITrnPlatformService platformService)
    {
        PlatformService = platformService;
        IsAppToApp = false;

        _configuration = new Lazy<ITrnConfiguration>(() => _provider.Value.GetRequiredService<ITrnConfiguration>());
        _rootProvider = new Lazy<ITrnConfigurationProvider>(() => Configuration.GetProvider(AppOptionsStub.ApplicationName));
        _options = new Lazy<IAppOptionsServiceStub>(() => Services.GetRequiredService<IAppOptionsServiceStub>());
        _fileStorageOptions = new Lazy<IFileStorageOptionsServiceStub>(() => Services.GetRequiredService<IFileStorageOptionsServiceStub>());
        _logger = new Lazy<ITrnLogger>(() => Services.GetRequiredService<ITrnLogger>());
    }

    public virtual void Use(IServiceProvider dependency)
    {
        Use(dependency.AsLazy());
    }

    public virtual void Use(Lazy<IServiceProvider> dependency)
    {
        _provider = dependency;
    }

    public string Name => nameof(ApplicationStub);

    public string Title => nameof(ApplicationStub);

    public TrnAppVersion Version { get; }

    public ITrnPlatformService PlatformService { get; }

    public ITrnConfiguration Configuration => _configuration.Value;

    public ITrnConfigurationProvider RootConfigurationProvider => _rootProvider.Value;

    public IAppOptionsServiceStub Options => _options.Value;

    ITrnAppOptionsService ITrnApplication.Options => Options;

    public IFileStorageOptionsServiceStub FileStorageOptions => _fileStorageOptions.Value;

    ITrnFileStorageOptionsService ITrnApplication.FileStorageOptions => _fileStorageOptions.Value;

    public ITrnLogger Logger => _logger.Value;

    public IServiceProvider Services => _provider.Value;

    public bool LogTraceEnabled { get; }

    public bool IsAppToApp { get; }

    public bool IsOnline { get; }

    public void Terminate()
    {
    }
}