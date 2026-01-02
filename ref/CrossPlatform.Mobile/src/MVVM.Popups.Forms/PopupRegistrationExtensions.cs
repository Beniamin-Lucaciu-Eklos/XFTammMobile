using Rg.Plugins.Popup.Contracts;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using Terranova.CrossPlatform.Mobile.MVVM.Forms.App;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Popups.Popups;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.MVVM.Popups;

/// <summary>
/// Provides additional extensions to easily register Popup Service Extensions for Prism.
/// </summary>
public static class PopupRegistrationExtensions
{
    /// <summary>
    /// Registers your custom <see cref="PopupPageNavigationService" /> to override the default <see cref="INavigationService" />
    /// provided by Prism. This adds support for navigating to / from <see cref="PopupPage" /> Views as easily as any
    /// other <see cref="Page" />.
    /// </summary>
    /// <typeparam name="TService">Your custom type of <see cref="PopupPageNavigationService " />.</typeparam>
    /// <param name="containerRegistry">The <see cref="IContainerRegistry" />.</param>
    /// <returns>The <see cref="IContainerRegistry" />.</returns>
    public static IContainerRegistry RegisterPopupNavigationService<TService>(this IContainerRegistry containerRegistry)
        where TService : PopupPageNavigationService
    {
        containerRegistry.RegisterPopupNavigation();
        containerRegistry.RegisterSingleton<IPageBehaviorFactory, PopupPageBehaviorFactory>();

        containerRegistry.RegisterScoped<INavigationService, TService>();
        return containerRegistry.Register<INavigationService, TService>(MvvmApplication.DefaultNavigationServiceName);
    }

    /// <summary>
    /// Registers the <see cref="PopupPageNavigationService" /> to override the default <see cref="INavigationService" />
    /// provided by Prism. This adds support for navigating to / from <see cref="PopupPage" /> Views as easily as any
    /// other <see cref="Page" />.
    /// </summary>
    /// <param name="containerRegistry">The <see cref="IContainerRegistry" />.</param>
    /// <returns>The <see cref="IContainerRegistry" />.</returns>
    public static IContainerRegistry RegisterPopupNavigationService(this IContainerRegistry containerRegistry) =>
        containerRegistry.RegisterPopupNavigationService<PopupPageNavigationService>();

    /// <summary>
    /// Updates the <see cref="IDialogService" /> registration to use a <see cref="PopupPage" /> as the root Page container.
    /// </summary>
    /// <param name="containerRegistry">The <see cref="IContainerRegistry" />.</param>
    /// <returns>The <see cref="IContainerRegistry" />.</returns>
    public static IContainerRegistry RegisterPopupDialogService(this IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterPopupNavigation();
        return containerRegistry.RegisterSingleton<IDialogService, PopupDialogService>();
    }

    private static void RegisterPopupNavigation(this IContainerRegistry containerRegistry)
    {
        if (!containerRegistry.IsRegistered<IPopupNavigation>())
        {
            containerRegistry.RegisterInstance<IPopupNavigation>(PopupNavigation.Instance);
        }
    }
}
