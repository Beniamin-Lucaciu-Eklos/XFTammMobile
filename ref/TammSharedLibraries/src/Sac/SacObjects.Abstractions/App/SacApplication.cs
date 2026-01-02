using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions.Configuration.AccessServer;
using SACObjects.Abstractions.Configuration.TimeLimits;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using SACObjects.Abstractions.Configuration.WebApiSender;
using SACObjects.Abstractions.IO;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace SACObjects.Abstractions;

public interface ISacApplication : ITrnApplication
{
    ITrnConfigurationProvider RootConfigurationProvider { get; }

    new ISacAppOptionsService Options { get; }

    new ISacFileStorageOptionsService FileStorageOptions { get; }

    IAccessServerOptionsService AccessServerOptions { get; }

    ITimeLimitsOptionsService TimeLimitsOptions { get; }

    IWebApiSenderOptionsServiceFactory WebApiSenderOptions { get; }

    IWebApiLoginClientOptionsService WebApiLoginClientOptions { get; }

    IWebApiClientOptionsService WebApiClientOptions { get; }
}

[ExcludeFromCodeCoverage]
public class SacApplication : ISacApplication
{
    private static Lazy<IServiceProvider> _provider = null!;
    private Lazy<ITrnConfiguration> _configuration = null!;
    private readonly Lazy<ITrnConfigurationProvider> _rootProvider;
    private readonly Lazy<ISacAppOptionsService> _options;
    private readonly Lazy<ISacFileStorageOptionsService> _fileStorageOptions;
    private readonly Lazy<IAccessServerOptionsService> _accessServerOptions;
    private readonly Lazy<ITimeLimitsOptionsService> _timeLimitsOptions;
    private readonly Lazy<IWebApiSenderOptionsServiceFactory> _webApiSenderOptions;
    private readonly Lazy<IWebApiLoginClientOptionsService> _webApiLoginClientOptions;
    private readonly Lazy<IWebApiClientOptionsService> _webApiClientOptions;
    private readonly Lazy<ITrnLogger> _logger;

    public SacApplication(ITrnPlatformService platformService, bool isAppToApp)
    {
        PlatformService = platformService;
        IsAppToApp = isAppToApp;

        _configuration = new Lazy<ITrnConfiguration>(() => Services.GetRequiredService<ITrnConfiguration>());
        _rootProvider = new Lazy<ITrnConfigurationProvider>(() => Configuration.GetProvider(SacAppOptions.ApplicationName));
        _options = new Lazy<ISacAppOptionsService>(() => Services.GetRequiredService<ISacAppOptionsService>());
        _fileStorageOptions = new Lazy<ISacFileStorageOptionsService>(() => Services.GetRequiredService<ISacFileStorageOptionsService>());
        _accessServerOptions = new Lazy<IAccessServerOptionsService>(() => Services.GetRequiredService<IAccessServerOptionsService>());
        _timeLimitsOptions = new Lazy<ITimeLimitsOptionsService>(() => Services.GetRequiredService<ITimeLimitsOptionsService>());
        _webApiSenderOptions = new Lazy<IWebApiSenderOptionsServiceFactory>(() => Services.GetRequiredService<IWebApiSenderOptionsServiceFactory>());
        _webApiLoginClientOptions = new Lazy<IWebApiLoginClientOptionsService>(() => Services.GetRequiredService<IWebApiLoginClientOptionsService>());
        _webApiClientOptions = new Lazy<IWebApiClientOptionsService>(() => Services.GetRequiredService<IWebApiClientOptionsService>());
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

    public static ISacApplication Current => _provider.Value.GetRequiredService<ISacApplication>();

    public void Terminate()
    {
    }

    public string Name => Options.Name;

    public string Title => Options.Description;

    public TrnAppVersion Version => Options.Version;

    public ITrnPlatformService PlatformService { get; }

    public ITrnConfiguration Configuration => _configuration.Value;

    public ITrnConfigurationProvider RootConfigurationProvider => _rootProvider.Value;

    public ISacAppOptionsService Options => _options.Value;

    ITrnAppOptionsService ITrnApplication.Options => Options;

    public ISacFileStorageOptionsService FileStorageOptions => _fileStorageOptions.Value;

    ITrnFileStorageOptionsService ITrnApplication.FileStorageOptions => FileStorageOptions;

    public IAccessServerOptionsService AccessServerOptions => _accessServerOptions.Value;

    public ITimeLimitsOptionsService TimeLimitsOptions => _timeLimitsOptions.Value;

    public IWebApiSenderOptionsServiceFactory WebApiSenderOptions => _webApiSenderOptions.Value;

    public IWebApiLoginClientOptionsService WebApiLoginClientOptions => _webApiLoginClientOptions.Value;

    public IWebApiClientOptionsService WebApiClientOptions => _webApiClientOptions.Value;

    public ITrnLogger Logger => _logger.Value;

    public IServiceProvider Services => _provider.Value;

    public bool IsAppToApp { get; }

    public bool IsOnline { get; }
}