using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.MVVM.AppModel;
using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using Terranova.CrossPlatform.Mobile.MVVM.Common;
using Terranova.CrossPlatform.Mobile.MVVM.Events;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Terranova.CrossPlatform.Mobile.MVVM.Modularity;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Popups;
using Terranova.CrossPlatform.Mobile.MVVM.Services;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.App;

public abstract class TrnMobileAppBuilder<TPlatformService, TApplication, TOptions, TBuilder>
                : TrnAppBuilder<TPlatformService, TApplication, TOptions, TBuilder>
    where TPlatformService : ITrnMobilePlatformService
    where TApplication : ITrnMobileApplication
    where TOptions : TrnAppOptions, new()
    where TBuilder : TrnAppBuilder<TPlatformService, TApplication, TOptions, TBuilder>
{
    private TApplication _application;

    public TrnMobileAppBuilder(TPlatformService platformService, bool isAppToApp)
        : base(new ServiceCollection(), platformService, true)
    {
        IsAppToApp = isAppToApp;
    }

    /// <summary>
    /// Registers all types that are required by Prism to function with the container.
    /// </summary>
    /// <param name="application.ContainerRegistry"></param>

    private void ConfigureRequiredServices(TApplication application)
    {
        application.ContainerRegistry.TryRegisterSingleton<IApplicationProvider, ApplicationProvider>();
        application.ContainerRegistry.TryRegisterSingleton<IApplicationStore, ApplicationStore>();
        application.ContainerRegistry.TryRegisterSingleton<IEventAggregator, EventAggregator>();
        application.ContainerRegistry.TryRegisterSingleton<IKeyboardMapper, KeyboardMapper>();
        application.ContainerRegistry.TryRegisterSingleton<IPageDialogService, PageDialogService>();
        application.ContainerRegistry.TryRegisterSingleton<IDialogService, DialogService>();
        application.ContainerRegistry.TryRegisterSingleton<IDeviceService, DeviceService>();
        application.ContainerRegistry.TryRegisterSingleton<IPageBehaviorFactory, PageBehaviorFactory>();
        application.ContainerRegistry.TryRegisterSingleton<IModuleCatalog, ModuleCatalog>();
        application.ContainerRegistry.TryRegisterSingleton<IModuleManager, ModuleManager>();
        application.ContainerRegistry.TryRegisterSingleton<IModuleInitializer, ModuleInitializer>();
        application.ContainerRegistry.TryRegisterScoped<INavigationService, PageNavigationService>();
        application.ContainerRegistry.Register<INavigationService, PageNavigationService>(application.NavigationServiceName);
        application.ContainerRegistry.Register<ITrnNavigationService, TrnNavigationService>();
    }

    protected sealed override void Configure(TApplication application)
    {
        _application = application;

        ConfigureRequiredServices(application);

        ConfigureServices(application, Services);

        application.ServiceCollectionAware.Populate(Services);

        application.ContainerRegistry.RegisterPopupNavigationService();
        application.ContainerRegistry.RegisterPopupDialogService();

        application.ContainerRegistry.RegisterDialog<TrnMessageBoxDialog, TrnMessageBoxViewModel>();
        application.ContainerRegistry.RegisterDialog<TrnProgressDialog, TrnProgressViewModel>();
        application.ContainerRegistry.RegisterForNavigation<NavigationPage>();

        ConfigureRegistry(application, application.ContainerRegistry);

        application.FinalizeExtensionAndModuleCatalog();

        ConfigureResources(application.Resources);
    }

    protected abstract void ConfigureServices(TApplication application, IServiceCollection services);

    public abstract void ConfigureRegistry(TApplication application, IContainerRegistry containerRegistry);

    protected virtual void ConfigureResources(ResourceDictionary resources)
    {
        resources.Add(Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.Instance);
        resources.Add(Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Converters.Instance);
        resources.Add(Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Strings.Instance);
        resources.Add(Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Margins.Instance);
        resources.Add(Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Fonts.Instance);
        resources.Add(Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Styles.Instance);
    }

    protected override IServiceProvider BuildServiceProvider()
    {
        var serviceProvider = _application.ServiceCollectionAware.CreateServiceProvider();

        _application.ContainerExtension.RegisterSingleton<IServiceProvider>(() => serviceProvider);

        return serviceProvider;
    }

    protected bool IsAppToApp { get; }
}
