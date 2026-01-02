using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.IO;
using Terranova.CrossPlatform.Mobile.MVVM.Forms.App;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.App
{
    public interface ITrnMobileApplication : ITrnApplication, IApplicationBootstrapper
    {
        string InstanceId { get; }

        ResourceDictionary Resources { get; set; }

        new ITrnMobilePlatformService PlatformService { get; }

        new ITrnMobileAppOptionsService Options { get; }

        new ITrnMobileFileStorageOptionsService FileStorageOptions { get; }
    }

    public abstract class TrnMobileApplication : MvvmApplication, ITrnMobileApplication
    {
        private Lazy<IServiceProvider> _provider = null!;
        private Lazy<ITrnConfiguration> _configuration = null!;
        private readonly Lazy<ITrnMobileAppOptionsService> _options;
        private readonly Lazy<ITrnMobileFileStorageOptionsService> _fileStorageOptions;
        private readonly Lazy<ITrnLogger> _logger;

        protected TrnMobileApplication()
            : this(default, false)
        {
        }

        protected TrnMobileApplication(ITrnMobilePlatformService platformService, bool isAppToApp)
            : base(platformService)
        {
            IsAppToApp = isAppToApp;
            InstanceId = Guid.NewGuid().ToString("N");
            _configuration = new Lazy<ITrnConfiguration>(() => _provider.Value.GetRequiredService<ITrnConfiguration>());
            _options = new Lazy<ITrnMobileAppOptionsService>(() => Services.GetRequiredService<ITrnMobileAppOptionsService>());
            _fileStorageOptions = new Lazy<ITrnMobileFileStorageOptionsService>(() => Services.GetRequiredService<ITrnMobileFileStorageOptionsService>());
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

        public new static ITrnMobileApplication Current => (TrnMobileApplication)Application.Current;

        public virtual void Terminate() => PlatformService.Terminate();

        public string InstanceId { get; }

        public string Name => Options.Name;

        public string Title => Options.Description;

        public TrnAppVersion Version => Options.Version;

        public ITrnMobilePlatformService PlatformService => (ITrnMobilePlatformService)base.PlatformInitializer;

        ITrnPlatformService ITrnApplication.PlatformService => PlatformService;

        public ITrnConfiguration Configuration => _configuration.Value;

        public ITrnMobileAppOptionsService Options => _options.Value;

        ITrnAppOptionsService ITrnApplication.Options => Options;

        public ITrnMobileFileStorageOptionsService FileStorageOptions => _fileStorageOptions.Value;

        ITrnFileStorageOptionsService ITrnApplication.FileStorageOptions => FileStorageOptions;

        public ITrnLogger Logger => _logger.Value;

        public override IServiceProvider Services => _provider.Value;

        public virtual bool IsAppToApp { get; }

        public virtual bool IsOnline { get; set; }

        protected override DryIoc.Rules CreateContainerRules()
        {
            if (Device.RuntimePlatform == Device.iOS)
                return base.CreateContainerRules().WithUseInterpretation();

            return base.CreateContainerRules();
        }
    }
}