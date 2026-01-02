using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Abstractions.App;

namespace Terranova.Tamm.SharedLibraries.Test.App
{
    public interface ITslApplicationFake : ITslApplication
    {
        ITrnConfigurationProvider RootConfigurationProvider { get; }

        new ITslAppOptionsService Options { get; }

        new IFileStorageOptionsService FileStorageOptions { get; }
    }

    public class TslApplicationFake : ITslApplicationFake
    {
        private Lazy<IServiceProvider> _provider = null!;
        private Lazy<ITrnConfiguration> _configuration = null!;
        private readonly Lazy<ITrnConfigurationProvider> _rootProvider;
        private readonly Lazy<ITslAppOptionsService> _options;
        private readonly Lazy<IFileStorageOptionsService> _fileStorageOptions;
        private readonly Lazy<ITrnLogger> _logger;

        public TslApplicationFake(ITrnPlatformService platformService)
        {
            PlatformService = platformService;
            IsAppToApp = false;

            _configuration = new Lazy<ITrnConfiguration>(() => _provider.Value.GetRequiredService<ITrnConfiguration>());
            _rootProvider = new Lazy<ITrnConfigurationProvider>(() => Configuration.GetProvider(TslAppOptions.ApplicationName));
            _options = new Lazy<ITslAppOptionsService>(() => Services.GetRequiredService<ITslAppOptionsService>());
            _fileStorageOptions = new Lazy<IFileStorageOptionsService>(() => Services.GetRequiredService<IFileStorageOptionsService>());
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

        public string Name => nameof(TslApplicationFake);

        public string Title => nameof(TslApplicationFake);

        public TrnAppVersion Version { get; }

        public ITrnPlatformService PlatformService { get; }

        public ITrnConfiguration Configuration => _configuration.Value;

        public ITrnConfigurationProvider RootConfigurationProvider => _rootProvider.Value;

        public ITslAppOptionsService Options => _options.Value;

        ITrnAppOptionsService ITrnApplication.Options => Options;

        public IFileStorageOptionsService FileStorageOptions => _fileStorageOptions.Value;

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
}