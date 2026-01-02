using Microsoft.Extensions.DependencyInjection;
using Rg.Plugins.Popup.Contracts;
using System;
using Terranova.CrossPlatform.Mobile.MVVM.AppModel;
using Terranova.CrossPlatform.Mobile.MVVM.Common;
using Terranova.CrossPlatform.Mobile.MVVM.Forms.App;

namespace Terranova.CrossPlatform.Mobile.MVVM.Popups
{
    /// <summary>
    /// Provides support extensions for <see cref="IApplicationLifecycleAware" />
    /// </summary>
    public static class ApplicationLifecycleExtensions
    {
        /// <summary>
        /// Adds support for <see cref="IApplicationLifecycleAware.OnResume" />
        /// </summary>
        /// <remarks>
        /// Do not invoke <c>base.OnResume()</c>.
        /// </remarks>
        /// <param name="app">The <see cref="PrismApplicationBase" /></param>
        public static void PopupPluginOnResume(this MvvmApplication app)
        {
            InvokeLifecyleEvent(app, x => x.OnResume());
        }

        /// <summary>
        /// Adds support for <see cref="IApplicationLifecycleAware.OnSleep" />
        /// </summary>
        /// <remarks>
        /// Do not invoke <c>base.OnResume()</c>.
        /// </remarks>
        /// <param name="app">The <see cref="PrismApplicationBase" /></param>
        public static void PopupPluginOnSleep(this MvvmApplication app)
        {
            InvokeLifecyleEvent(app, x => x.OnSleep());
        }

        private static void InvokeLifecyleEvent(MvvmApplication app, Action<IApplicationLifecycleAware> action)
        {
            if (app.MainPage is not null)
            {
                var popupNavigation = app.Services.GetRequiredService<IPopupNavigation>();
                var appProvider = app.Services.GetRequiredService<IApplicationProvider>();

                var page = PopupUtilities.TopPage(popupNavigation, appProvider);
                PageUtilities.InvokeViewAndViewModelAction(page, action);
            }
        }
    }
}
