using Rg.Plugins.Popup.Contracts;
using Rg.Plugins.Popup.Pages;
using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using Terranova.CrossPlatform.Mobile.MVVM.Common;

namespace Terranova.CrossPlatform.Mobile.MVVM.Popups;

/// <summary>
/// Provides an implementation of the <see cref="IPageBehaviorFactory" /> to add the 
/// <see cref="BackgroundPopupDismissalBehavior" /> on <see cref="PopupPage" />.
/// </summary>
public class PopupPageBehaviorFactory : PageBehaviorFactory
{
    IPopupNavigation _popupNavigation { get; }
    IApplicationProvider _applicationProvider { get; }

    /// <summary>
    /// Creates a new <see cref="IPageBehaviorFactory" /> for use with <see cref="PopupPage" />.
    /// </summary>
    /// <param name="popupNavigation">The <see cref="IPopupNavigation" /> service.</param>
    /// <param name="applicationProvider">The <see cref="IApplicationProvider" />.</param>
    public PopupPageBehaviorFactory(IPopupNavigation popupNavigation, IApplicationProvider applicationProvider)
    {
        _popupNavigation = popupNavigation;
        _applicationProvider = applicationProvider;
    }

    /// <inheritdoc />
    protected override void ApplyPageBehaviors(Xamarin.Forms.Page page)
    {
        base.ApplyPageBehaviors(page);
        if (page is PopupPage popupPage)
        {
            popupPage.Behaviors.Add(new BackgroundPopupDismissalBehavior(_popupNavigation, _applicationProvider));
        }
    }
}
